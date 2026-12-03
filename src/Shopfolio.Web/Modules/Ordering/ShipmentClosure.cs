using Microsoft.EntityFrameworkCore;

using Shopfolio.Infrastructure;
using Shopfolio.Modules.Catalog.Contracts;
using Shopfolio.Modules.Ordering.Contracts;

namespace Shopfolio.Modules.Ordering;

/// <summary>
/// The one rule of an order that closed without its physical goods ever going out (T605 P2-11; DEMO_E2E_F6 step 37; K-1647 (4)): the order is Teslim edildi by the closure from Hazırlanıyor
/// (03 S10 - its physical items cancelled, removed or terminated before shipping, its digital or service items delivered), it carries a physical item, no shipment info (S5 never wrote one) and
/// no delivered physical item. Such an order shows "Kargolanmadan kapandı" on the shipment axis, and the panel offers neither the shipping info correction nor the return's receipt for it.
/// </summary>
internal static class ShipmentClosure
{
    /// <summary>The rule on plain values: the order's status, whether it has the shipment's info, a physical item, and a physical item with the delivery mark.</summary>
    public static bool ClosedWithoutShipping(OrderStatus status, bool hasShippingInfo, bool hasPhysicalItem, bool anyPhysicalDelivered) =>
        status == OrderStatus.Delivered && hasPhysicalItem && !hasShippingInfo && !anyPhysicalDelivered;

    /// <summary>
    /// Whether the order's physical goods never went out, so none of its units can come back (T605 P2-11; T609 Y1, DEMO_E2E_F6_2 step 39): the one rule behind the termination's
    /// stock, the panel's "İade malını teslim al" and "İade malı bekleniyor", and the "Stoğa ekle" step. It is the units' own fact, not the order's closing: S5 never wrote the
    /// shipment's info, the order never stood on the carrier's axis (Kargoda, Teslim edilemedi) and no physical item carries the delivery mark (04 2.5.1; T605 CI fix 1) - so
    /// a physical unit terminated (or cancelled) before the shipment left the firm never, whether the order is still Hazırlanıyor with an open service or digital item, closed
    /// to Teslim edildi or İptal edildi. A termination after the shipment leaves the shipment's info, so its goods stay receivable. Its units went back to the stock with the
    /// termination itself (03 1.4.4.5), so they are never received nor added again.
    /// </summary>
    public static bool GoodsNeverWentOut(OrderStatus status, bool hasShippingInfo, bool hasPhysicalItem, bool anyPhysicalDelivered) =>
        hasPhysicalItem && !hasShippingInfo && !anyPhysicalDelivered && status is not (OrderStatus.Shipped or OrderStatus.DeliveryFailed);

    /// <summary>The rule on a stored order and its items (<see cref="GoodsNeverWentOut(OrderStatus, bool, bool, bool)"/>).</summary>
    public static bool GoodsNeverWentOut(Order order, IEnumerable<OrderItem> items)
    {
        ArgumentNullException.ThrowIfNull(order);
        ArgumentNullException.ThrowIfNull(items);
        List<OrderItem> physical = [.. items.Where(i => i.ProductType == ProductType.Physical)];
        return GoodsNeverWentOut(order.OrderStatus, HasShippingInfo(order), physical.Count > 0, physical.Any(i => i.DeliveryMarkedAt is not null));
    }

    /// <summary>Whether the order carries the shipment's info (06 4.17 <c>Carrier</c>, <c>OtherCarrierName</c>, <c>IsOwnVehicleDelivery</c>).</summary>
    public static bool HasShippingInfo(Order order)
    {
        ArgumentNullException.ThrowIfNull(order);
        return HasShippingInfo(order.Carrier, order.OtherCarrierName, order.IsOwnVehicleDelivery);
    }

    /// <inheritdoc cref="HasShippingInfo(Order)"/>
    public static bool HasShippingInfo(string? carrier, string? otherCarrierName, bool isOwnVehicleDelivery) =>
        carrier is not null || otherCarrierName is not null || isOwnVehicleDelivery;

    /// <summary>The orders among <paramref name="orders"/> that closed without shipping; one query for the candidates' items. A plain read.</summary>
    public static Task<IReadOnlySet<Guid>> FindAsync(AppDbContext db, IEnumerable<Order> orders, CancellationToken ct)
    {
        ArgumentNullException.ThrowIfNull(orders);
        return FindAsync(db, orders.Select(o => new ShipmentStanding(o.Id, o.OrderStatus, HasShippingInfo(o))), ct);
    }

    /// <summary>The orders among <paramref name="orders"/> that closed without shipping; one query for the candidates' items. A plain read.</summary>
    public static async Task<IReadOnlySet<Guid>> FindAsync(AppDbContext db, IEnumerable<ShipmentStanding> orders, CancellationToken ct)
    {
        ArgumentNullException.ThrowIfNull(db);
        ArgumentNullException.ThrowIfNull(orders);
        Guid[] candidates = [.. orders.Where(o => o.Status == OrderStatus.Delivered && !o.HasShippingInfo).Select(o => o.OrderId)];
        if (candidates.Length == 0)
        {
            return new HashSet<Guid>();
        }

        var physical = await db.OrderItems.AsNoTracking()
            .Where(i => candidates.Contains(i.OrderId) && i.ProductType == ProductType.Physical)
            .GroupBy(i => i.OrderId)
            .Select(g => new { OrderId = g.Key, AnyDelivered = g.Any(i => i.DeliveryMarkedAt != null) })
            .ToListAsync(ct);
        return physical.Where(p => ClosedWithoutShipping(OrderStatus.Delivered, false, true, p.AnyDelivered)).Select(p => p.OrderId).ToHashSet();
    }

    /// <summary>An order's shipment axis and whether it carries the shipment's info.</summary>
    internal sealed record ShipmentStanding(Guid OrderId, OrderStatus Status, bool HasShippingInfo);
}
