using Shopfolio.Modules.Ordering;
using Shopfolio.Modules.Ordering.Contracts;
using Shopfolio.Pages.Components;

namespace Shopfolio.UnitTests.Pages;

/// <summary>
/// T605 P2-10, P2-11 (DEMO_E2E_F6 steps 37, 40; K-1647 (3), (4)): the badges of an order cancelled before it was paid and of an order that closed without shipping, and the order
/// module's one rule of the latter.
/// </summary>
public sealed class StatusBadgesT605Tests
{
    [Fact]
    public void AnOrderCancelledBeforeItWasPaid_ShowsNotPaid_AndEveryOtherFailedPairKeepsItsName_P210()
    {
        Assert.Equal(StatusBadges.NotPaid, StatusBadges.ForOrder(OrderStatus.Cancelled, PaymentStatus.Failed, closedWithoutShipping: false).Payment);
        Assert.Equal("Ödenmedi", StatusBadges.NotPaid.Text);
        Assert.Equal(StatusBadges.For(PaymentStatus.Paid), StatusBadges.ForOrder(OrderStatus.Cancelled, PaymentStatus.Paid, closedWithoutShipping: false).Payment);
        Assert.Equal(StatusBadges.For(PaymentStatus.Pending), StatusBadges.ForOrder(OrderStatus.Placed, PaymentStatus.Pending, closedWithoutShipping: false).Payment);
    }

    [Fact]
    public void AnOrderThatClosedWithoutShipping_ShowsItOnTheShipmentAxis_OnlyWhenItIsDelivered_P211()
    {
        Assert.Equal(StatusBadges.ClosedWithoutShipping, StatusBadges.ForOrder(OrderStatus.Delivered, PaymentStatus.Paid, closedWithoutShipping: true).Shipping);
        Assert.Equal(StatusBadges.For(OrderStatus.Delivered), StatusBadges.ForOrder(OrderStatus.Delivered, PaymentStatus.Paid, closedWithoutShipping: false).Shipping);
        Assert.Equal(StatusBadges.For(OrderStatus.Cancelled), StatusBadges.ForOrder(OrderStatus.Cancelled, PaymentStatus.Paid, closedWithoutShipping: true).Shipping);
    }

    [Theory]
    [InlineData(OrderStatus.Delivered, false, true, false, true)]
    [InlineData(OrderStatus.Delivered, true, true, false, false)]
    [InlineData(OrderStatus.Delivered, false, true, true, false)]
    [InlineData(OrderStatus.Delivered, false, false, false, false)]
    [InlineData(OrderStatus.Shipped, false, true, false, false)]
    [InlineData(OrderStatus.Cancelled, false, true, false, false)]
    public void ClosedWithoutShipping_IsADeliveredOrderWithAPhysicalItem_NoShipmentInfo_AndNoDeliveredPhysicalItem_P211(
        OrderStatus status, bool hasShippingInfo, bool hasPhysicalItem, bool anyPhysicalDelivered, bool expected)
    {
        Assert.Equal(expected, ShipmentClosure.ClosedWithoutShipping(status, hasShippingInfo, hasPhysicalItem, anyPhysicalDelivered));
    }
}
