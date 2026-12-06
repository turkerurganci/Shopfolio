using Shopfolio.Infrastructure.Operations;
using Shopfolio.Modules.AfterSales.Contracts;
using Shopfolio.Modules.Catalog.Contracts;
using Shopfolio.Modules.Ordering;
using Shopfolio.Modules.Ordering.Contracts;
using Shopfolio.Modules.Payment.Contracts;

namespace Shopfolio.UnitTests.Ordering;

/// <summary>
/// The decision table of the forty-one operations (T323 criteria 1-8, KK1-KK8; 03 1.11): the rows themselves, the interval of the item-type rules (physical, digital, service),
/// the server-side check of a forged request, the sides (no role model) and the closed state of anything the table does not list. The equality with the document is
/// <c>OperationTableConsistencyTests</c>; the reading of the records is in the integration tests.
/// </summary>
public sealed class OrderOperationCatalogTests
{
    private static readonly DateTimeOffset Now = new(2026, 11, 8, 12, 0, 0, TimeSpan.Zero);

    private static ItemPeriodState NoPeriod() => new(0, false, null, false, null, null, false, false, 0, 0, 0, false);

    private static OperationItemFacts Item(ProductType type, int open = 1, bool marked = false, ItemPeriodState? period = null, int downloads = 0, DateOnly? delivery = null) =>
        new(Guid.NewGuid(), type, open, open, delivery, marked, downloads, period ?? NoPeriod());

    private static OrderOperationFacts Order(
        OrderStatus status,
        PaymentStatus payment,
        PaymentMethod method,
        params OperationItemFacts[] items) =>
        new(Guid.NewGuid(), 1, status, payment, method, Now.AddDays(-1), Now, false, false, false, false, false, false, false, false, 0m, false, items);

    /// <summary>
    /// What the POST does: the request names a quantity when the operation carries one (the field rule makes it required), so an operation with a quantity is asked with one unit
    /// unless the test chooses another; the gate refuses a missing quantity as a programming error.
    /// </summary>
    private static OperationVerdict Ask(OrderOperationFacts facts, OrderOperation operation, Guid? itemId, int? quantity)
    {
        if (quantity is null && OrderOperationCatalog.Find(operation) is { } row)
        {
            OperationItemFacts? item = itemId is { } id ? facts.Items.FirstOrDefault(i => i.ItemId == id) : null;
            if (row.Rule.Evaluate(new OperationInput(facts, item)).HasQuantity)
            {
                quantity = 1;
            }
        }

        return OrderOperationCatalog.Check(facts, operation, itemId, quantity);
    }

    private static bool IsOpen(OrderOperationFacts facts, OrderOperation operation, Guid? itemId = null, int? quantity = null) => Ask(facts, operation, itemId, quantity).IsAllowed;

    [Fact]
    public void Rows_AreTheFortyOne_WithTheDocumentsIdentities_AndTheMembersOfTheEnum()
    {
        Assert.Equal(41, OrderOperationCatalog.Rows.Count);
        Assert.Equal(Enumerable.Range(1, 41).Select(n => "1.11." + n), OrderOperationCatalog.Rows.Select(r => r.Id));
        Assert.Equal(Enum.GetValues<OrderOperation>().Order(), OrderOperationCatalog.Rows.Select(r => r.Operation).Order());
        Assert.Equal(14, OrderOperationCatalog.Rows.Count(r => r.Actor == ActorKind.Buyer));
        Assert.Equal(27, OrderOperationCatalog.Rows.Count(r => r.Actor == ActorKind.Admin));
        Assert.Equal(41, OrderOperationCatalog.Rows.Select(r => r.Operation).Distinct().Count());
    }

    [Fact]
    public void ThereIsNoRoleModel_TheSidesNeverMix()
    {
        OperationItemFacts physical = Item(ProductType.Physical);
        OrderOperationFacts facts = Order(OrderStatus.Preparing, PaymentStatus.Paid, PaymentMethod.Card, physical);

        IReadOnlyList<OrderOperationEntry> buyer = OrderOperationCatalog.Decide(facts, ActorKind.Buyer);
        IReadOnlyList<OrderOperationEntry> admin = OrderOperationCatalog.Decide(facts, ActorKind.Admin);

        Assert.All(buyer, e => Assert.True((int)e.Operation < 14));
        Assert.All(admin, e => Assert.True((int)e.Operation >= 14));
        Assert.Empty(OrderOperationCatalog.Decide(facts, ActorKind.System));
        Assert.Contains(admin, e => e.Operation == OrderOperation.ShipOrder);
    }

    [Fact]
    public void AnOperationNotInTheTable_IsClosed()
    {
        OrderOperationFacts facts = Order(OrderStatus.Placed, PaymentStatus.Pending, PaymentMethod.BankTransfer, Item(ProductType.Physical));

        Assert.Null(OrderOperationCatalog.Find((OrderOperation)99));
        Assert.Null(OrderOperationCatalog.Find((OrderOperation)(-1)));
        Assert.Equal(OperationDecision.Closed, OrderOperationCatalog.Check(facts, (OrderOperation)99, null, null).Decision);
        Assert.Equal(OperationDecision.Closed, OrderOperationCatalog.Check(facts, (OrderOperation)(-1), null, 1).Decision);
    }

    [Fact]
    public void CancelOrder_IsOpenOnlyWhilePlacedAndPending()
    {
        Assert.True(IsOpen(Order(OrderStatus.Placed, PaymentStatus.Pending, PaymentMethod.Card, Item(ProductType.Physical)), OrderOperation.CancelOrder));
        Assert.False(IsOpen(Order(OrderStatus.Placed, PaymentStatus.Paid, PaymentMethod.Card, Item(ProductType.Physical)), OrderOperation.CancelOrder));
        Assert.False(IsOpen(Order(OrderStatus.Preparing, PaymentStatus.Pending, PaymentMethod.Card, Item(ProductType.Physical)), OrderOperation.CancelOrder));
    }

    [Fact]
    public void DigitalItem_HasNoCancellationAndNoWithdrawal_AtAnyState()
    {
        OperationItemFacts digital = Item(ProductType.Digital, downloads: 3);
        foreach (OrderStatus status in Enum.GetValues<OrderStatus>())
        {
            foreach (PaymentStatus payment in Enum.GetValues<PaymentStatus>())
            {
                OrderOperationFacts facts = Order(status, payment, PaymentMethod.Card, digital);
                foreach (OrderOperation operation in new[] { OrderOperation.CancelDigitalItem, OrderOperation.WithdrawDigitalItem, OrderOperation.CancelPhysicalItem, OrderOperation.CancelServiceItem, OrderOperation.WithdrawPhysicalItem, OrderOperation.WithdrawServiceItem })
                {
                    Assert.False(IsOpen(facts, operation, digital.ItemId), $"{operation} {status} {payment}");
                }
            }
        }
    }

    [Fact]
    public void PhysicalItem_CancelsUntilShipped_AfterThePaymentIsConfirmed()
    {
        OperationItemFacts item = Item(ProductType.Physical, open: 3);
        Assert.False(IsOpen(Order(OrderStatus.Placed, PaymentStatus.Pending, PaymentMethod.Card, item), OrderOperation.CancelPhysicalItem, item.ItemId));
        Assert.True(IsOpen(Order(OrderStatus.Placed, PaymentStatus.Paid, PaymentMethod.Card, item), OrderOperation.CancelPhysicalItem, item.ItemId, 3));
        Assert.True(IsOpen(Order(OrderStatus.Preparing, PaymentStatus.Paid, PaymentMethod.Card, item), OrderOperation.CancelPhysicalItem, item.ItemId, 1));
        Assert.False(IsOpen(Order(OrderStatus.Shipped, PaymentStatus.Paid, PaymentMethod.Card, item), OrderOperation.CancelPhysicalItem, item.ItemId));
        Assert.False(IsOpen(Order(OrderStatus.DeliveryFailed, PaymentStatus.Paid, PaymentMethod.Card, item), OrderOperation.CancelPhysicalItem, item.ItemId));
        Assert.False(IsOpen(Order(OrderStatus.Delivered, PaymentStatus.Paid, PaymentMethod.Card, item), OrderOperation.CancelPhysicalItem, item.ItemId));
    }

    [Fact]
    public void ServiceItemCancellation_ClosesAtTheCompletedMark_WhateverTheShipmentStatusIs()
    {
        OperationItemFacts open = Item(ProductType.Service);
        OperationItemFacts done = Item(ProductType.Service, marked: true);
        foreach (OrderStatus status in new[] { OrderStatus.Placed, OrderStatus.Preparing, OrderStatus.Shipped, OrderStatus.Delivered })
        {
            Assert.True(IsOpen(Order(status, PaymentStatus.Paid, PaymentMethod.Card, open), OrderOperation.CancelServiceItem, open.ItemId), status.ToString());
            Assert.False(IsOpen(Order(status, PaymentStatus.Paid, PaymentMethod.Card, done), OrderOperation.CancelServiceItem, done.ItemId), status.ToString());
        }

        Assert.False(IsOpen(Order(OrderStatus.Placed, PaymentStatus.Pending, PaymentMethod.Card, open), OrderOperation.CancelServiceItem, open.ItemId));
    }

    [Fact]
    public void PhysicalWithdrawal_IsClosedBeforeTheShipment_AndOpenInsideTheWindow()
    {
        ItemPeriodState window = NoPeriod() with { WithdrawalWindowOpen = true, WithdrawalLastDay = new DateOnly(2026, 11, 20) };
        OperationItemFacts item = Item(ProductType.Physical, open: 2, period: window);

        Assert.False(IsOpen(Order(OrderStatus.Preparing, PaymentStatus.Paid, PaymentMethod.Card, item), OrderOperation.WithdrawPhysicalItem, item.ItemId));
        Assert.False(IsOpen(Order(OrderStatus.Placed, PaymentStatus.Paid, PaymentMethod.Card, item), OrderOperation.WithdrawPhysicalItem, item.ItemId));
        foreach (OrderStatus status in new[] { OrderStatus.Shipped, OrderStatus.DeliveryFailed, OrderStatus.Delivered })
        {
            OperationVerdict verdict = OrderOperationCatalog.Check(Order(status, PaymentStatus.Paid, PaymentMethod.Card, item), OrderOperation.WithdrawPhysicalItem, item.ItemId, 2);
            Assert.True(verdict.IsAllowed, status.ToString());
            Assert.Equal(new DateOnly(2026, 11, 20), verdict.Availability.LastDay);
        }

        OperationItemFacts closedWindow = Item(ProductType.Physical, period: window with { WithdrawalWindowOpen = false });
        Assert.False(IsOpen(Order(OrderStatus.Delivered, PaymentStatus.Paid, PaymentMethod.Card, closedWindow), OrderOperation.WithdrawPhysicalItem, closedWindow.ItemId));
    }

    [Fact]
    public void PhysicalWithdrawal_AbsoluteExemptionHasNone_ConditionalExemptionIsOpen()
    {
        ItemPeriodState window = NoPeriod() with { WithdrawalWindowOpen = true };
        OperationItemFacts absolute = Item(ProductType.Physical, period: window with { IsExempt = true });
        OperationItemFacts conditional = Item(ProductType.Physical, period: window with { IsExempt = true, IsConditionallyExempt = true });

        Assert.False(IsOpen(Order(OrderStatus.Shipped, PaymentStatus.Paid, PaymentMethod.Card, absolute), OrderOperation.WithdrawPhysicalItem, absolute.ItemId));
        Assert.True(IsOpen(Order(OrderStatus.Shipped, PaymentStatus.Paid, PaymentMethod.Card, conditional), OrderOperation.WithdrawPhysicalItem, conditional.ItemId));
    }

    [Fact]
    public void DefectClaim_PhysicalItemOnlyOnceShipped_OneClaimPerItem()
    {
        ItemPeriodState channel = NoPeriod() with { DefectChannelOpen = true, DefectLastDay = new DateOnly(2027, 11, 8) };
        OperationItemFacts physical = Item(ProductType.Physical, open: 4, period: channel);
        OperationItemFacts withClaim = Item(ProductType.Physical, period: channel with { DefectClaim = DefectClaimStatus.Open });

        // The period state is the AfterSales module's (it reads "shipped" for a physical item); the decision adds nothing but the claim and the open quantity.
        OperationVerdict verdict = OrderOperationCatalog.Check(Order(OrderStatus.Delivered, PaymentStatus.Paid, PaymentMethod.Card, physical), OrderOperation.OpenDefectClaim, physical.ItemId, 4);
        Assert.True(verdict.IsAllowed);
        Assert.Equal(1, verdict.Availability.DefaultQuantity);
        Assert.Equal(4, verdict.Availability.MaxQuantity);
        Assert.False(IsOpen(Order(OrderStatus.Delivered, PaymentStatus.Paid, PaymentMethod.Card, withClaim), OrderOperation.OpenDefectClaim, withClaim.ItemId));
        Assert.False(IsOpen(Order(OrderStatus.Delivered, PaymentStatus.Paid, PaymentMethod.Card, Item(ProductType.Physical)), OrderOperation.OpenDefectClaim, Guid.NewGuid()));
    }

    [Fact]
    public void LateTermination_FollowsZ11_AndTheFirmsRecordingHasTheSameInterval()
    {
        OrderOperationFacts late = Order(OrderStatus.Preparing, PaymentStatus.Paid, PaymentMethod.Card, Item(ProductType.Physical)) with { CreatedAt = Now.AddDays(-40) };
        OrderOperationFacts soon = late with { CreatedAt = Now.AddDays(-2) };
        OrderOperationFacts dated = late with { Items = [Item(ProductType.Physical, delivery: new DateOnly(2026, 11, 20))] };
        OrderOperationFacts digitalOnly = late with { Items = [Item(ProductType.Digital)] };

        Assert.True(IsOpen(late, OrderOperation.TerminateForLateDelivery));
        Assert.True(IsOpen(late, OrderOperation.RecordLateTerminationFromOtherChannel));
        Assert.False(IsOpen(soon, OrderOperation.TerminateForLateDelivery));
        Assert.False(IsOpen(soon, OrderOperation.RecordLateTerminationFromOtherChannel));
        Assert.False(IsOpen(dated, OrderOperation.TerminateForLateDelivery));
        Assert.False(IsOpen(digitalOnly, OrderOperation.TerminateForLateDelivery));
        Assert.False(IsOpen(late with { OrderStatus = OrderStatus.Delivered }, OrderOperation.TerminateForLateDelivery));
    }

    [Fact]
    public void Download_NeedsAConfirmedPayment_AndDownloadsLeft()
    {
        OperationItemFacts item = Item(ProductType.Digital, downloads: 2);
        OperationItemFacts spent = Item(ProductType.Digital, downloads: 0);

        Assert.True(IsOpen(Order(OrderStatus.Delivered, PaymentStatus.Paid, PaymentMethod.Card, item), OrderOperation.DownloadDigitalFile, item.ItemId));
        Assert.False(IsOpen(Order(OrderStatus.Placed, PaymentStatus.Pending, PaymentMethod.Card, item), OrderOperation.DownloadDigitalFile, item.ItemId));
        Assert.False(IsOpen(Order(OrderStatus.Delivered, PaymentStatus.Paid, PaymentMethod.Card, spent), OrderOperation.DownloadDigitalFile, spent.ItemId));
        Assert.True(IsOpen(Order(OrderStatus.Delivered, PaymentStatus.Paid, PaymentMethod.Card, spent), OrderOperation.RenewDownloadAllowance, spent.ItemId));
    }

    [Fact]
    public void ShippingOperations_FollowTheStatus()
    {
        OperationItemFacts physical = Item(ProductType.Physical);
        Assert.True(IsOpen(Order(OrderStatus.Preparing, PaymentStatus.Paid, PaymentMethod.Card, physical), OrderOperation.ShipOrder));
        Assert.False(IsOpen(Order(OrderStatus.Placed, PaymentStatus.Paid, PaymentMethod.Card, physical), OrderOperation.ShipOrder));
        Assert.False(IsOpen(Order(OrderStatus.Preparing, PaymentStatus.Paid, PaymentMethod.Card, Item(ProductType.Digital)), OrderOperation.ShipOrder));
        Assert.True(IsOpen(Order(OrderStatus.Shipped, PaymentStatus.Paid, PaymentMethod.Card, physical), OrderOperation.MarkDelivered));
        Assert.True(IsOpen(Order(OrderStatus.Shipped, PaymentStatus.Paid, PaymentMethod.Card, physical), OrderOperation.MarkDeliveryFailed));
        Assert.False(IsOpen(Order(OrderStatus.Delivered, PaymentStatus.Paid, PaymentMethod.Card, physical), OrderOperation.MarkDelivered));
        Assert.True(IsOpen(Order(OrderStatus.DeliveryFailed, PaymentStatus.Paid, PaymentMethod.Card, physical), OrderOperation.ResendOrder));
        Assert.False(IsOpen(Order(OrderStatus.Shipped, PaymentStatus.Paid, PaymentMethod.Card, physical), OrderOperation.ResendOrder));
    }

    [Fact]
    public void MarkDelivered_OnAShippedOrder_NeedsAnOpenPhysicalItem_AsTheWriterDoes()
    {
        // 02 5.8; 03 1.4.3: the physical items all closed (withdrawal, late delivery termination) leave no item to mark; the delivery failure stays the way on.
        OperationItemFacts closed = Item(ProductType.Physical, open: 0);
        OrderOperationFacts facts = Order(OrderStatus.Shipped, PaymentStatus.Paid, PaymentMethod.Card, closed, Item(ProductType.Digital, marked: true));

        Assert.False(IsOpen(facts, OrderOperation.MarkDelivered));
        Assert.True(IsOpen(facts, OrderOperation.MarkDeliveryFailed));
        Assert.True(IsOpen(Order(OrderStatus.Shipped, PaymentStatus.Paid, PaymentMethod.Card, Item(ProductType.Physical, open: 1), closed), OrderOperation.MarkDelivered));
    }

    [Fact]
    public void MarkTransferPaid_OnlyOnAPlacedPendingTransferOrder()
    {
        OperationItemFacts item = Item(ProductType.Physical);
        Assert.True(IsOpen(Order(OrderStatus.Placed, PaymentStatus.Pending, PaymentMethod.BankTransfer, item), OrderOperation.MarkTransferPaid));
        Assert.False(IsOpen(Order(OrderStatus.Placed, PaymentStatus.Pending, PaymentMethod.Card, item), OrderOperation.MarkTransferPaid));
        Assert.False(IsOpen(Order(OrderStatus.Cancelled, PaymentStatus.Pending, PaymentMethod.BankTransfer, item), OrderOperation.MarkTransferPaid));
    }

    [Fact]
    public void MarkServiceCompleted_NeedsAConfirmedPayment_AndAnOpenUnmarkedItem()
    {
        OperationItemFacts item = Item(ProductType.Service);
        OperationItemFacts marked = Item(ProductType.Service, marked: true);
        Assert.True(IsOpen(Order(OrderStatus.Placed, PaymentStatus.Paid, PaymentMethod.Card, item), OrderOperation.MarkServiceCompleted, item.ItemId));
        Assert.False(IsOpen(Order(OrderStatus.Placed, PaymentStatus.Pending, PaymentMethod.Card, item), OrderOperation.MarkServiceCompleted, item.ItemId));
        Assert.False(IsOpen(Order(OrderStatus.Placed, PaymentStatus.Failed, PaymentMethod.Card, item), OrderOperation.MarkServiceCompleted, item.ItemId));
        Assert.False(IsOpen(Order(OrderStatus.Placed, PaymentStatus.Paid, PaymentMethod.Card, marked), OrderOperation.MarkServiceCompleted, marked.ItemId));
    }

    [Fact]
    public void FirmCancellation_IsWholeOrderBeforePayment_AndItemAfter()
    {
        OperationItemFacts item = Item(ProductType.Physical, open: 2);
        OrderOperationFacts unpaid = Order(OrderStatus.Placed, PaymentStatus.Pending, PaymentMethod.BankTransfer, item);
        OrderOperationFacts paid = Order(OrderStatus.Preparing, PaymentStatus.Paid, PaymentMethod.Card, item);
        OrderOperationFacts returned = Order(OrderStatus.DeliveryFailed, PaymentStatus.Paid, PaymentMethod.Card, item);

        Assert.True(IsOpen(unpaid, OrderOperation.CancelByFirm));
        Assert.False(IsOpen(unpaid, OrderOperation.CancelByFirm, item.ItemId));
        Assert.False(IsOpen(paid, OrderOperation.CancelByFirm));
        Assert.True(IsOpen(paid, OrderOperation.CancelByFirm, item.ItemId, 2));
        Assert.True(IsOpen(returned, OrderOperation.CancelByFirm, item.ItemId));
    }

    [Fact]
    public void InternalNote_IsOpenAtEveryStatus_UntilThePersonalDataIsDisposed()
    {
        foreach (OrderStatus status in Enum.GetValues<OrderStatus>())
        {
            OrderOperationFacts facts = Order(status, PaymentStatus.Paid, PaymentMethod.Card, Item(ProductType.Physical));
            Assert.True(IsOpen(facts, OrderOperation.WriteInternalNote), status.ToString());
            Assert.False(IsOpen(facts with { PersonalDataDisposed = true }, OrderOperation.WriteInternalNote), status.ToString());
        }
    }

    [Fact]
    public void CorrectArrivalDate_NeedsAReceiptOnFile_NotGoodsStillAwaited_1_11_25()
    {
        OperationItemFacts awaiting = Item(ProductType.Physical, period: NoPeriod() with { ReceivableUnits = 1 });
        OperationItemFacts received = Item(ProductType.Physical, period: NoPeriod() with { HasArrivalRecord = true });
        OperationItemFacts delivered = Item(ProductType.Physical, delivery: new DateOnly(2026, 11, 7));

        Assert.False(IsOpen(Order(OrderStatus.Shipped, PaymentStatus.Paid, PaymentMethod.Card, awaiting), OrderOperation.CorrectDeliveryOrArrivalDate));
        Assert.True(IsOpen(Order(OrderStatus.Shipped, PaymentStatus.Paid, PaymentMethod.Card, received), OrderOperation.CorrectDeliveryOrArrivalDate));
        Assert.True(IsOpen(Order(OrderStatus.Delivered, PaymentStatus.Paid, PaymentMethod.Card, delivered), OrderOperation.CorrectDeliveryOrArrivalDate));
    }

    // T612 P5-10 (DEMO_E2E_F6_5 step 37): a digital or a service item's delivery is no delivery mark (03 1.11.25 "teslim işaretinden sonra"); the writer corrects only a delivered physical
    // item's date (UC-148, 02 3.20.11), so an order whose only delivered items are digital or service ones offers no date correction - the panel drew an empty form the writer refused.
    [Fact]
    public void CorrectDeliveryDate_NeedsADeliveredPhysicalItem_NotADigitalOrServiceOne_1_11_25_T612()
    {
        DateOnly day = new(2026, 11, 7);
        OrderOperationFacts digitalAndService = Order(
            OrderStatus.Cancelled, PaymentStatus.Paid, PaymentMethod.Card, Item(ProductType.Digital, delivery: day), Item(ProductType.Service, delivery: day), Item(ProductType.Physical, open: 0));
        OrderOperationFacts withPhysical = Order(OrderStatus.Delivered, PaymentStatus.Paid, PaymentMethod.Card, Item(ProductType.Digital, delivery: day), Item(ProductType.Physical, delivery: day));

        Assert.False(IsOpen(digitalAndService, OrderOperation.CorrectDeliveryOrArrivalDate));
        Assert.True(IsOpen(withPhysical, OrderOperation.CorrectDeliveryOrArrivalDate));
    }

    [Fact]
    public void CardRefund_WhileTheOutcomeIsAwaited_OnlyTheNotRealizedMarkIsOpen_1_11_32()
    {
        OrderOperationFacts none = Order(OrderStatus.Cancelled, PaymentStatus.Paid, PaymentMethod.Card, Item(ProductType.Physical));
        OrderOperationFacts notRealized = none with { CardRefundNotRealized = true };
        OrderOperationFacts withIban = notRealized with { HasRefundIban = true };
        OrderOperationFacts pending = none with { CardRefundOutcomePending = true };
        OrderOperationFacts transfer = notRealized with { PaymentMethod = PaymentMethod.BankTransfer };

        Assert.False(OrderOperationCatalog.IsCardRefundStepOpen(none, CardRefundOperationStep.RetryOrRedirect));
        Assert.False(OrderOperationCatalog.IsCardRefundStepOpen(none, CardRefundOperationStep.MarkNotRealized));
        Assert.True(OrderOperationCatalog.IsCardRefundStepOpen(notRealized, CardRefundOperationStep.RetryOrRedirect));
        Assert.False(OrderOperationCatalog.IsCardRefundStepOpen(notRealized, CardRefundOperationStep.MarkNotRealized));
        Assert.False(OrderOperationCatalog.IsCardRefundStepOpen(withIban, CardRefundOperationStep.RetryOrRedirect));
        Assert.False(OrderOperationCatalog.IsCardRefundStepOpen(pending, CardRefundOperationStep.RetryOrRedirect));
        Assert.True(OrderOperationCatalog.IsCardRefundStepOpen(pending, CardRefundOperationStep.MarkNotRealized));
        Assert.False(OrderOperationCatalog.IsCardRefundStepOpen(transfer, CardRefundOperationStep.RetryOrRedirect));

        // The row stays open for the order while either step is, and the POST's step check agrees with the steps.
        Assert.True(IsOpen(notRealized, OrderOperation.RetryOrRedirectCardRefund));
        Assert.True(IsOpen(pending, OrderOperation.RetryOrRedirectCardRefund));
        Assert.False(IsOpen(none, OrderOperation.RetryOrRedirectCardRefund));
        Assert.Equal(OperationDecision.Closed, OrderOperationCatalog.CheckCardRefundStep(pending, CardRefundOperationStep.RetryOrRedirect).Decision);
        Assert.Equal(OperationDecision.Allowed, OrderOperationCatalog.CheckCardRefundStep(pending, CardRefundOperationStep.MarkNotRealized).Decision);
        Assert.Equal(OperationDecision.Allowed, OrderOperationCatalog.CheckCardRefundStep(notRealized, CardRefundOperationStep.RetryOrRedirect).Decision);
        Assert.Equal(OperationDecision.Closed, OrderOperationCatalog.CheckCardRefundStep(notRealized, CardRefundOperationStep.MarkNotRealized).Decision);
    }

    [Fact]
    public void ReceivingReturnedGoods_FollowsTheUnitsTheAfterSalesReadSays_BeforeAndAfterTheDelivery_1_11_28()
    {
        OperationItemFacts item = Item(ProductType.Physical, open: 0, period: NoPeriod() with { ReceivableUnits = 2, RejectableUnits = 1 });
        OrderOperationFacts facts = Order(OrderStatus.Shipped, PaymentStatus.Paid, PaymentMethod.Card, item);

        Assert.Equal(2, OrderOperationCatalog.Check(facts, OrderOperation.ReceiveReturnedGoods, item.ItemId, 2).Availability.MaxQuantity);
        Assert.Equal(OperationDecision.QuantityExceedsOpen, OrderOperationCatalog.Check(facts, OrderOperation.ReceiveReturnedGoods, item.ItemId, 3).Decision);
        Assert.True(IsOpen(facts, OrderOperation.RejectReturnedGoods, item.ItemId, 1));
    }

    [Theory]
    [InlineData(OrderStatus.Cancelled, false, false)]
    [InlineData(OrderStatus.Cancelled, true, true)]
    [InlineData(OrderStatus.Delivered, false, false)]
    [InlineData(OrderStatus.Delivered, true, true)]
    [InlineData(OrderStatus.Preparing, false, false)] // T609 Y1 (DEMO_E2E_F6_2 step 39): an open service or digital item keeps the order Hazırlanıyor; the units still never went out
    [InlineData(OrderStatus.Preparing, true, true)]
    public void ReceivingReturnedGoods_IsClosed_WhenTheOrdersGoodsNeverWentOut_EvenWithTerminatedUnits_P211_KK6(OrderStatus status, bool hasShippingInfo, bool expectedOpen)
    {
        // T605 P2-11 (DEMO_E2E_F6 step 37): terminated units of goods that never left the firm are no goods on their way back - on an order closed to Teslim edildi and on one
        // cancelled whole before S5 wrote the shipment's info; a termination after the shipment keeps the info and its receipt.
        OperationItemFacts item = Item(ProductType.Physical, open: 0, period: NoPeriod() with { ReceivableUnits = 2, RejectableUnits = 1 });
        OrderOperationFacts facts = Order(status, PaymentStatus.Paid, PaymentMethod.Card, item) with { HasShippingInfo = hasShippingInfo };

        Assert.Equal(expectedOpen, IsOpen(facts, OrderOperation.ReceiveReturnedGoods, item.ItemId, 2));

        // T605 CI fix 1: the rejection is chosen in the receipt's form (04 9.9.27), so it is open exactly when the receipt is - never a form for the rejection alone.
        Assert.Equal(expectedOpen, IsOpen(facts, OrderOperation.RejectReturnedGoods, item.ItemId, 1));
    }

    [Theory]
    [InlineData(OrderStatus.Cancelled)]
    [InlineData(OrderStatus.Delivered)]
    public void ReceivingReturnedGoods_StaysOpen_WhenAPhysicalItemCarriesTheDeliveryMark_EvenWithoutShippingInfo_P211_KK6(OrderStatus status)
    {
        // T605 CI fix 1 (04 2.5.1 "teslim işaretli fiziksel kalemi yok"): a physical item with the delivery mark went out, so its withdrawn units are on their way back on either axis.
        OperationItemFacts item = Item(ProductType.Physical, open: 0, marked: true, period: NoPeriod() with { ReceivableUnits = 1, RejectableUnits = 1 });
        OrderOperationFacts facts = Order(status, PaymentStatus.Paid, PaymentMethod.Card, item) with { HasShippingInfo = false };

        Assert.False(facts.GoodsNeverWentOut);
        Assert.True(IsOpen(facts, OrderOperation.ReceiveReturnedGoods, item.ItemId, 1));
        Assert.True(IsOpen(facts, OrderOperation.RejectReturnedGoods, item.ItemId, 1));
    }

    [Fact]
    public void ARequest_ForAnItemOfAnotherOrder_OrAnItemOnAnOrderOperation_OrNoItemOnAnItemOperation_IsClosed()
    {
        OperationItemFacts item = Item(ProductType.Physical);
        OrderOperationFacts facts = Order(OrderStatus.Preparing, PaymentStatus.Paid, PaymentMethod.Card, item);

        Assert.True(IsOpen(facts, OrderOperation.CancelPhysicalItem, item.ItemId));
        Assert.False(IsOpen(facts, OrderOperation.CancelPhysicalItem, Guid.NewGuid()));
        Assert.False(IsOpen(facts, OrderOperation.CancelPhysicalItem, null));
        Assert.True(IsOpen(facts, OrderOperation.ShipOrder));
        Assert.False(IsOpen(facts, OrderOperation.ShipOrder, item.ItemId));
    }

    [Fact]
    public void AQuantityAboveTheOpenQuantity_IsRefusedWhole()
    {
        OperationItemFacts item = Item(ProductType.Physical, open: 2);
        OrderOperationFacts facts = Order(OrderStatus.Preparing, PaymentStatus.Paid, PaymentMethod.Card, item);

        Assert.Equal(OperationDecision.Allowed, OrderOperationCatalog.Check(facts, OrderOperation.CancelPhysicalItem, item.ItemId, 2).Decision);
        Assert.Equal(OperationDecision.QuantityExceedsOpen, OrderOperationCatalog.Check(facts, OrderOperation.CancelPhysicalItem, item.ItemId, 3).Decision);
    }

    [Fact]
    public void ADecisionRead_AndACheck_AgreeOnEveryOperationOfEveryState()
    {
        // KK2: the screen draws from Decide, the POST asks Check - for every status pair, item type and side they must say the same thing.
        foreach (OrderStatus status in Enum.GetValues<OrderStatus>())
        {
            foreach (PaymentStatus payment in Enum.GetValues<PaymentStatus>())
            {
                foreach (ProductType type in Enum.GetValues<ProductType>())
                {
                    OperationItemFacts item = Item(type, open: 2, downloads: 1);
                    OrderOperationFacts facts = Order(status, payment, PaymentMethod.BankTransfer, item);
                    foreach (ActorKind actor in new[] { ActorKind.Buyer, ActorKind.Admin })
                    {
                        IReadOnlyList<OrderOperationEntry> open = OrderOperationCatalog.Decide(facts, actor);
                        foreach (OperationRow row in OrderOperationCatalog.Rows.Where(r => r.Actor == actor))
                        {
                            foreach (Guid? itemId in new Guid?[] { null, item.ItemId })
                            {
                                bool listed = open.Any(e => e.Operation == row.Operation && e.OrderItemId == itemId);
                                bool allowed = Ask(facts, row.Operation, itemId, null).IsAllowed;
                                Assert.Equal(listed, allowed);
                            }
                        }
                    }
                }
            }
        }
    }
}
