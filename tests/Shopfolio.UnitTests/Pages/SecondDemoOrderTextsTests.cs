using Shopfolio.Modules.Catalog.Contracts;
using Shopfolio.Modules.Notifications.Contracts;
using Shopfolio.Modules.Ordering;
using Shopfolio.Modules.Ordering.Contracts;
using Shopfolio.Pages.Orders;
using Shopfolio.Pages.Panel;
using Shopfolio.Pages.Storefront;

namespace Shopfolio.UnitTests.Pages;

/// <summary>
/// T609 part A (DEMO_E2E_F6_2): the order page's and the panel's words - P2-2 the shipping promise only while it is still to be kept and never while the sales are closed (steps 39-41,
/// 56), P2-3 the delivery date once and no "açık: 0 adet" (step 37), P2-17 the e-mail history's readable notice names (step 34) - and Y1's one rule of goods that never went out (step 39).
/// </summary>
public sealed class SecondDemoOrderTextsTests
{
    private static readonly DateTimeOffset Marked = new(2026, 12, 3, 9, 0, 0, TimeSpan.Zero);

    [Theory]
    [InlineData(OrderStatus.Placed, true, true)]
    [InlineData(OrderStatus.Preparing, true, true)]
    [InlineData(OrderStatus.Preparing, false, false)] // every physical unit terminated, cancelled or removed: a service item keeps the order Hazırlanıyor
    [InlineData(OrderStatus.Shipped, true, false)]
    [InlineData(OrderStatus.Delivered, true, false)]
    [InlineData(OrderStatus.DeliveryFailed, true, false)]
    [InlineData(OrderStatus.Cancelled, true, false)]
    public void TheShippingPromise_IsDue_OnlyBeforeTheCarrier_WithAPhysicalUnitStillOpen_P22(OrderStatus status, bool hasOpenPhysicalUnit, bool expected)
    {
        Assert.Equal(expected, ShippingPromise.IsDue(status, hasOpenPhysicalUnit));
    }

    [Theory]
    [InlineData(BuyMode.Form, false, true)]
    [InlineData(BuyMode.Form, true, false)]
    [InlineData(BuyMode.SoldOut, false, false)]
    [InlineData(BuyMode.SalesClosed, false, false)]
    public void TheProductPage_PromisesShipping_OnlyWhileTheProductCanBeBought_P22(BuyMode mode, bool shownSoldOut, bool expected)
    {
        Assert.Equal(expected, ProductViews.PromisesShipping(mode, shownSoldOut));
    }

    [Fact]
    public void TheDeliveryDate_IsNotWrittenTwice_WhenTheMarksRecordShowsTheSameDay_P23()
    {
        OrderPageItem digital = Item(ProductType.Digital, 1, 0, Marked, new DateOnly(2026, 12, 3));
        OrderPageItem physical = Item(ProductType.Physical, 1, 0, Marked, new DateOnly(2026, 12, 1));

        Assert.Null(OrderPageModel.DeliveryDateText(digital));
        Assert.NotNull(OrderPageModel.DeliveryDateText(physical));
        Assert.Null(OrderPageModel.DeliveryDateText(Item(ProductType.Physical, 1, 1, null, null)));
    }

    [Fact]
    public void TheOpenUnits_AreWrittenOnlyWhileSomeAreClosedAndSomeAreOpen_NeverAsAcikZero_P23()
    {
        Assert.Null(OrderPageModel.OpenUnitsText(Item(ProductType.Service, 1, 0, Marked, new DateOnly(2026, 12, 3))));
        Assert.Null(OrderPageModel.OpenUnitsText(Item(ProductType.Physical, 2, 0, null, null)));
        Assert.Null(OrderPageModel.OpenUnitsText(Item(ProductType.Physical, 2, 2, null, null)));
        Assert.Equal("(1 adet sürüyor)", OrderPageModel.OpenUnitsText(Item(ProductType.Physical, 2, 1, null, null)));
    }

    // T609 düzeltme 2 (madde 4): the customer's order page draws the open units and the shipping promise through the two rules above - the rules' own tests stay green when the page
    // goes back to its old expression, this one does not.
    [Fact]
    public void TheCustomersOrderPage_DrawsTheOpenUnitsAndThePromise_ThroughTheirRules_P22_P23()
    {
        string view = File.ReadAllText(Path.Combine(Shopfolio.UnitTests.Support.RepositoryRoot.Find(), "src", "Shopfolio.Web", "Pages", "Orders", "_OrderPage.cshtml"));

        Assert.Contains("@if (OrderPageModel.OpenUnitsText(item) is string openUnits)", view, StringComparison.Ordinal);
        Assert.DoesNotContain("item.OpenQuantity != item.Quantity", view, StringComparison.Ordinal);
        Assert.DoesNotContain("açık:", view, StringComparison.Ordinal);
        Assert.Contains("@if (OrderPageModel.DeliveryDateText(item) is string deliveredOn)", view, StringComparison.Ordinal);
        Assert.Contains("@if (Model.PromiseText is string promise)", view, StringComparison.Ordinal);
        Assert.DoesNotContain("Shipping?.PromiseText", view, StringComparison.Ordinal);
    }

    [Fact]
    public void TheEmailHistory_NamesEveryCustomerNotice_WithItsCodeBeside_P217()
    {
        Assert.Equal("Sipariş alındı (B-1)", OrderDetailModel.NoticeNameOf(DispatchType.B1));
        Assert.Equal("Havale/EFT seçildi (B-2)", OrderDetailModel.NoticeNameOf(DispatchType.B2));
        foreach (DispatchType type in Enum.GetValues<DispatchType>().Where(t => t.ToString().StartsWith('B')))
        {
            string code = $"B-{type.ToString()[1..]}";
            string name = OrderDetailModel.NoticeNameOf(type);
            Assert.EndsWith($" ({code})", name, StringComparison.Ordinal);
            Assert.NotEqual(code, name);
        }
    }

    [Theory]
    [InlineData(OrderStatus.Preparing, false, false, true)] // T609 Y1: an open service keeps the order Hazırlanıyor; the terminated units never left
    [InlineData(OrderStatus.Delivered, false, false, true)]
    [InlineData(OrderStatus.Cancelled, false, false, true)]
    [InlineData(OrderStatus.Preparing, true, false, false)]
    [InlineData(OrderStatus.Shipped, false, false, false)] // the carrier's axis follows S5's info
    [InlineData(OrderStatus.DeliveryFailed, false, false, false)]
    [InlineData(OrderStatus.Delivered, false, true, false)] // a physical item with the delivery mark went out
    public void GoodsNeverWentOut_IsTheUnitsFact_NotTheOrdersClosing_Y1(OrderStatus status, bool hasShippingInfo, bool anyPhysicalDelivered, bool expected)
    {
        Assert.Equal(expected, ShipmentClosure.GoodsNeverWentOut(status, hasShippingInfo, hasPhysicalItem: true, anyPhysicalDelivered));
        Assert.False(ShipmentClosure.GoodsNeverWentOut(status, hasShippingInfo, hasPhysicalItem: false, anyPhysicalDelivered));
    }

    private static OrderPageItem Item(ProductType type, int quantity, int open, DateTimeOffset? markedAt, DateOnly? deliveryDate) =>
        new(Guid.NewGuid(), "Kalem", null, type, quantity, open, 10m, 10m * quantity, null, markedAt, deliveryDate);
}
