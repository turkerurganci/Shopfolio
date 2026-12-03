using Microsoft.EntityFrameworkCore;

using Shopfolio.Infrastructure;
using Shopfolio.Modules.AfterSales.Contracts;
using Shopfolio.Modules.Catalog.Contracts;
using Shopfolio.Modules.Ordering.Contracts;

namespace Shopfolio.Modules.Ordering;

/// <summary>
/// The delivery periods read from an order's own records (03 4.1.10-4.1.13; 06 4.17): <see cref="DeliveryPeriodRules"/> over the payment's approval,
/// the order's frozen shipping promise, the items' fulfilment periods, delivery dates and open quantities. The payment's approval is not stored - it is
/// the moment of the order's last Ö1 record that no correction took back, so a transfer mark corrected and given again counts from the new mark
/// (03 4.1.10; K-685). Plain reads: nothing here writes, locks or acts when a period runs out, and the instant is the caller's.
/// </summary>
internal sealed class OrderPeriods
{
    private readonly AppDbContext _db;
    private readonly IAfterSalesModule _afterSales;

    public OrderPeriods(AppDbContext db, IAfterSalesModule afterSales)
    {
        _db = db;
        _afterSales = afterSales;
    }

    /// <summary>
    /// The payment's approval: the moment of the last Ö1 record of the order that no correction record points to - the card's success notice or the
    /// transfer's "paid" mark; null while the payment is not approved (none written, or the transfer mark corrected and not given again).
    /// </summary>
    public async Task<DateTimeOffset?> PaymentApprovedAtAsync(Guid orderId, CancellationToken ct)
    {
        return await PaymentApprovals(_db)
            .Where(t => t.OrderId == orderId)
            .MaxAsync(t => (DateTimeOffset?)t.CreatedAt, ct);
    }

    /// <summary>
    /// The payment approvals of every order: the Ö1 records no correction record points to. The one definition of the approval; its moment is the latest of these per order.
    /// </summary>
    public static IQueryable<TransitionRecord> PaymentApprovals(AppDbContext db) =>
        db.TransitionRecords.Where(t => t.TransitionCode == TransitionCode.O1
            && !db.TransitionRecords.Any(c => c.TransitionCode == TransitionCode.Correction && c.CorrectedTransitionRecordId == t.Id));

    /// <summary>
    /// The shipments of every order: the S5 and S8 records no correction record points to - a shipment mark that was corrected sent nothing (03 1.6.2.3). The moment the order was
    /// shipped is the latest of these per order (06 4.17: read, not stored).
    /// </summary>
    public static IQueryable<TransitionRecord> Shipments(AppDbContext db) =>
        db.TransitionRecords.Where(t => (t.TransitionCode == TransitionCode.S5 || t.TransitionCode == TransitionCode.S8)
            && !db.TransitionRecords.Any(c => c.TransitionCode == TransitionCode.Correction && c.CorrectedTransitionRecordId == t.Id));

    /// <summary>The moment the carrier first took the order (02 7.2.9, 7.4.6): its first standing S5 record; null when it never did. The shipping fee rule's one reading of it.</summary>
    public static async Task<DateTimeOffset?> HandedToCarrierAtAsync(AppDbContext db, Guid orderId, CancellationToken ct) =>
        await Shipments(db)
            .Where(t => t.OrderId == orderId && t.TransitionCode == TransitionCode.S5)
            .OrderBy(t => t.CreatedAt)
            .Select(t => (DateTimeOffset?)t.CreatedAt)
            .FirstOrDefaultAsync(ct);

    /// <summary>The order's physical items as the shipping fee rule reads them: id, units and delivery date.</summary>
    public static async Task<List<ShippedItem>> ShippedItemsAsync(AppDbContext db, Guid orderId, CancellationToken ct) =>
        await db.OrderItems
            .Where(i => i.OrderId == orderId && i.ProductType == ProductType.Physical)
            .Select(i => new ShippedItem(i.Id, i.Quantity, i.DeliveryDate))
            .ToListAsync(ct);

    /// <summary>
    /// Z-10 - where the order's shipping promise stands at <paramref name="now"/> while the order waits to be shipped (Preparing; 03 4.1.10): null when
    /// the order has no physical item, its payment is not approved, or it is no longer preparing - the period ends when the order is shipped.
    /// </summary>
    public async Task<PeriodStanding?> ShippingStandingAsync(Guid orderId, DateTimeOffset now, CancellationToken ct)
    {
        Order order = await _db.Orders.AsNoTracking().SingleAsync(o => o.Id == orderId, ct);
        if (order.OrderStatus != OrderStatus.Preparing || order.ShippingPeriod is not { } businessDays
            || await PaymentApprovedAtAsync(orderId, ct) is not { } approvedAt)
        {
            return null;
        }

        return DeliveryPeriodRules.ShippingStanding(approvedAt, businessDays, now, BusinessCalendar.Product);
    }

    /// <summary>
    /// The firm's running delivery periods of many orders at once (T527; 04 9.8.5, 9.8.7): Z-10 of each preparing order with a physical item whose payment is approved, and Z-39 of each
    /// service item that waits to be completed - the same conditions as <see cref="ShippingStandingAsync"/> and <see cref="FulfilmentStandingAsync"/>, read in four queries whatever the
    /// number of orders (09 20 item 4). The last day is given; the caller places it against its own instant.
    /// </summary>
    public async Task<IReadOnlyList<OrderRunningPeriod>> RunningPeriodsAsync(IReadOnlyCollection<Guid> orderIds, CancellationToken ct)
    {
        ArgumentNullException.ThrowIfNull(orderIds);
        if (orderIds.Count == 0)
        {
            return [];
        }

        Guid[] ids = [.. orderIds.Distinct()];
        var orders = await _db.Orders.AsNoTracking()
            .Where(o => ids.Contains(o.Id))
            .Select(o => new { o.Id, o.OrderStatus, o.ShippingPeriod })
            .ToListAsync(ct);
        Dictionary<Guid, DateTimeOffset> approvals = (await PaymentApprovals(_db)
            .Where(t => ids.Contains(t.OrderId))
            .GroupBy(t => t.OrderId)
            .Select(g => new { OrderId = g.Key, At = g.Max(t => t.CreatedAt) })
            .ToListAsync(ct)).ToDictionary(a => a.OrderId, a => a.At);
        var items = await _db.OrderItems.AsNoTracking()
            .Where(i => ids.Contains(i.OrderId) && (i.ProductType == ProductType.Physical || (i.ProductType == ProductType.Service && i.DeliveryMarkedAt == null)))
            .Select(i => new { i.Id, i.OrderId, i.ProductType, i.Quantity, i.FulfilmentPeriod })
            .ToListAsync(ct);
        // The records' closed units of the service and the physical items: a physical item whose units a termination, a cancellation or a removal closed has nothing left to ship (T609 P2-2).
        Guid[] counted = [.. items.Select(i => i.Id)];
        IReadOnlyDictionary<Guid, int> closed = counted.Length == 0 ? new Dictionary<Guid, int>() : await _afterSales.ClosedQuantitiesAsync(counted, ct);

        List<OrderRunningPeriod> periods = [];
        foreach (var order in orders)
        {
            if (!approvals.TryGetValue(order.Id, out DateTimeOffset approvedAt))
            {
                continue;
            }

            if (order.ShippingPeriod is { } businessDays
                && ShippingPromise.IsDue(order.OrderStatus, items.Any(i => i.OrderId == order.Id && i.ProductType == ProductType.Physical && i.Quantity - closed.GetValueOrDefault(i.Id) > 0)))
            {
                periods.Add(new OrderRunningPeriod(order.Id, CountedPeriod.ShippingPeriod, DeliveryPeriodRules.ShippingLastDay(approvedAt, businessDays, BusinessCalendar.Product)));
            }

            foreach (var item in items.Where(i => i.OrderId == order.Id && i.ProductType == ProductType.Service))
            {
                if (item.FulfilmentPeriod is { } days && item.Quantity - closed.GetValueOrDefault(item.Id) > 0)
                {
                    DateOnly lastDay = PeriodCounting.LastDay(CountedPeriod.ServiceFulfilmentPeriod, TurkeyTime.DateOf(approvedAt), days, BusinessCalendar.Product);
                    periods.Add(new OrderRunningPeriod(order.Id, CountedPeriod.ServiceFulfilmentPeriod, lastDay));
                }
            }
        }

        return periods;
    }

    /// <summary>
    /// Z-39 - where a service item's fulfilment period stands at <paramref name="now"/> while it waits to be completed (03 4.1.13): null for another type,
    /// a completed item (the "tamamlandı" mark), an item closed by its records, or an order whose payment is not approved.
    /// </summary>
    public async Task<PeriodStanding?> FulfilmentStandingAsync(Guid orderItemId, DateTimeOffset now, CancellationToken ct)
    {
        OrderItem item = await _db.OrderItems.AsNoTracking().SingleAsync(i => i.Id == orderItemId, ct);
        if (item.ProductType != ProductType.Service || item.FulfilmentPeriod is not { } days || item.DeliveryMarkedAt is not null
            || await OpenQuantityAsync(item, ct) <= 0 || await PaymentApprovedAtAsync(item.OrderId, ct) is not { } approvedAt)
        {
            return null;
        }

        return DeliveryPeriodRules.FulfilmentStanding(approvedAt, days, now);
    }

    /// <summary>Z-11 - whether the order's late delivery termination is open at <paramref name="now"/> (<see cref="DeliveryPeriodRules.IsLateDeliveryTerminationOpen"/>).</summary>
    public async Task<bool> IsLateDeliveryTerminationOpenAsync(Guid orderId, DateTimeOffset now, CancellationToken ct)
    {
        Order order = await _db.Orders.AsNoTracking().SingleAsync(o => o.Id == orderId, ct);
        List<OrderItem> items = await _db.OrderItems.AsNoTracking().Where(i => i.OrderId == orderId).ToListAsync(ct);
        IReadOnlyDictionary<Guid, int> closed = await _afterSales.UnavailableQuantitiesAsync([.. items.Select(i => i.Id)], ct);
        IEnumerable<ItemDeliveryState> states = items.Select(i => new ItemDeliveryState(i.ProductType, i.Quantity - closed.GetValueOrDefault(i.Id), i.DeliveryDate));
        return DeliveryPeriodRules.IsLateDeliveryTerminationOpen(order.OrderStatus, order.PaymentStatus, order.CreatedAt, states, now);
    }

    /// <summary>
    /// Whether the item's cancellation at <paramref name="cancelledAt"/> carries the legal interest warning (03 4.1.10, 4.1.13): the order's shipping
    /// promise or the service item's fulfilment period had run out (<see cref="DeliveryPeriodRules.IsLegalInterestWarningDue"/>).
    /// </summary>
    public async Task<bool> IsLegalInterestWarningDueAsync(Guid orderItemId, DateTimeOffset cancelledAt, CancellationToken ct)
    {
        OrderItem item = await _db.OrderItems.AsNoTracking().SingleAsync(i => i.Id == orderItemId, ct);
        int? shippingPeriod = await _db.Orders.Where(o => o.Id == item.OrderId).Select(o => o.ShippingPeriod).SingleAsync(ct);
        DateTimeOffset? approvedAt = await PaymentApprovedAtAsync(item.OrderId, ct);
        DateTimeOffset? firstShippedAt = await FirstShippedAtAsync(item.OrderId, ct);
        return DeliveryPeriodRules.IsLegalInterestWarningDue(item.ProductType, approvedAt, shippingPeriod, item.FulfilmentPeriod, cancelledAt, firstShippedAt);
    }

    /// <summary>
    /// The order's items whose cancellation at <paramref name="at"/> would carry the legal interest warning (T528; 04 9.9.19; 03 8.3.1.1; K-798 (2)): the same rule as
    /// <see cref="IsLegalInterestWarningDueAsync"/>, read once for the whole order - the firm's cancellation form shows the warning before the window opens.
    /// </summary>
    public async Task<IReadOnlySet<Guid>> LegalInterestDueItemsAsync(Guid orderId, DateTimeOffset at, CancellationToken ct)
    {
        int? shippingPeriod = await _db.Orders.AsNoTracking().Where(o => o.Id == orderId).Select(o => o.ShippingPeriod).SingleAsync(ct);
        var items = await _db.OrderItems.AsNoTracking().Where(i => i.OrderId == orderId).Select(i => new { i.Id, i.ProductType, i.FulfilmentPeriod }).ToListAsync(ct);
        DateTimeOffset? approvedAt = await PaymentApprovedAtAsync(orderId, ct);
        DateTimeOffset? firstShippedAt = await FirstShippedAtAsync(orderId, ct);
        return items
            .Where(i => DeliveryPeriodRules.IsLegalInterestWarningDue(i.ProductType, approvedAt, shippingPeriod, i.FulfilmentPeriod, at, firstShippedAt))
            .Select(i => i.Id)
            .ToHashSet();
    }

    /// <summary>
    /// The panel's legal interest warning on the order's item records (T368; 02 7.2.3; 03 4.1.10, 4.1.13): every late delivery termination carries it - "gecikme feshi -
    /// kanuni faiz yükümlülüğü" - and a cancellation (the customer's or the firm's) carries it when it came after the item's promise ran out
    /// (<see cref="DeliveryPeriodRules.IsLegalInterestWarningDue"/>). The product computes no interest; the result is the set of the records that show the warning.
    /// </summary>
    public async Task<IReadOnlySet<Guid>> LegalInterestWarningsAsync(Guid orderId, CancellationToken ct)
    {
        Order order = await _db.Orders.AsNoTracking().SingleAsync(o => o.Id == orderId, ct);
        Dictionary<Guid, OrderItem> items = await _db.OrderItems.AsNoTracking().Where(i => i.OrderId == orderId).ToDictionaryAsync(i => i.Id, ct);
        IReadOnlyList<ClosingRecordMoment> records = await _afterSales.ClosingRecordMomentsAsync(items.Keys, ct);
        DateTimeOffset? approvedAt = await PaymentApprovedAtAsync(orderId, ct);
        DateTimeOffset? firstShippedAt = await FirstShippedAtAsync(orderId, ct);
        // A removal is the firm's correction, not a cancellation (02 10.4.3): it carries no legal interest warning.
        return records
            .Where(r => !r.IsRemoval)
            .Where(r => r.IsTermination
                || DeliveryPeriodRules.IsLegalInterestWarningDue(
                    items[r.OrderItemId].ProductType, approvedAt, order.ShippingPeriod, items[r.OrderItemId].FulfilmentPeriod, r.At, firstShippedAt))
            .Select(r => r.RecordId)
            .ToHashSet();
    }

    /// <summary>The order's first shipment: the earliest S5 no correction took back (03 1.6.2.3); the shipping promise ends with it. A re-sending (S8) is not the first.</summary>
    private async Task<DateTimeOffset?> FirstShippedAtAsync(Guid orderId, CancellationToken ct)
    {
        return await Shipments(_db)
            .Where(t => t.OrderId == orderId && t.TransitionCode == TransitionCode.S5)
            .MinAsync(t => (DateTimeOffset?)t.CreatedAt, ct);
    }

    private async Task<int> OpenQuantityAsync(OrderItem item, CancellationToken ct)
    {
        IReadOnlyDictionary<Guid, int> closed = await _afterSales.ClosedQuantitiesAsync([item.Id], ct);
        return item.Quantity - closed.GetValueOrDefault(item.Id);
    }
}
