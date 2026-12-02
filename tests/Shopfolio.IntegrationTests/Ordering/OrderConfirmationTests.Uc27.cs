using Shopfolio.Infrastructure;
using Shopfolio.Modules.Ordering;
using Shopfolio.Modules.Ordering.Contracts;
using Shopfolio.Modules.Payment.Contracts;

namespace Shopfolio.IntegrationTests.Ordering;

/// <summary>
/// T605 P0-2 (DEMO_E2E_F6 step 33; 05 7.3.5; UC-27): the confirmation that cancels the cart's earlier unpaid order frees its reservation and reserves the new order's units in one
/// counter write - the variant locks of both by id, the coupon last - whether the earlier order's variant id is larger or smaller than the new one's.
/// </summary>
public sealed partial class OrderConfirmationTests
{
    [Fact]
    public async Task ANewOrderFromTheSameCart_WhoseVariantIdIsSmallerThanTheEarlierUnpaidOrders_IsPlaced_P02()
    {
        (Guid small, Guid large) = await SeedTwoVariantsByIdAsync();
        OrderConfirmationResult placed = await ReorderAsync(earlierVariant: large, newVariant: small, coupon: null);
        Assert.False(placed.IsRejected);
    }

    [Fact]
    public async Task ANewOrderFromTheSameCart_WhoseVariantIdIsLargerThanTheEarlierUnpaidOrders_IsPlaced_P02()
    {
        (Guid small, Guid large) = await SeedTwoVariantsByIdAsync();
        OrderConfirmationResult placed = await ReorderAsync(earlierVariant: small, newVariant: large, coupon: null);
        Assert.False(placed.IsRejected);
    }

    [Fact]
    public async Task ANewOrderFromTheSameCart_WithTheEarlierUnpaidOrdersCoupon_TakesTheCouponLast_P02()
    {
        (Guid small, Guid large) = await SeedTwoVariantsByIdAsync();
        Guid couponId = await SeedCouponAsync("T605K", 10m);
        OrderConfirmationResult placed = await ReorderAsync(earlierVariant: small, newVariant: large, coupon: "T605K");
        Assert.False(placed.IsRejected);
        Assert.Equal(1, await ScalarAsync($"SELECT reserved_count FROM coupons WHERE id = '{couponId}'"));
    }

    // The earlier unpaid order holds one variant; the cart then holds the other variant beside it, and the new confirmation cancels the earlier order and reserves both.
    private async Task<OrderConfirmationResult> ReorderAsync(Guid earlierVariant, Guid newVariant, string? coupon)
    {
        CartOwner owner = CartOwner.ForMember(await SeedCustomerAsync());
        Guid cartId = await SeedCartAsync(owner, (earlierVariant, 1));
        OrderSummaryInput input = Input(owner, PaymentMethod.Card, coupon);
        OrderConfirmationResult first = await ConfirmAsync(input, (await SummarizeAsync(input))!);
        Assert.False(first.IsRejected);

        await SaveAsync(c => c.CartItems.Add(CartItem.Create(cartId, newVariant, 1, 100m, Now)));

        OrderConfirmationResult second = await ConfirmAsync(input, (await SummarizeAsync(input))!);

        Assert.False(second.IsRejected);
        Assert.Equal(OrderStatus.Cancelled, (await ReadOrderAsync(first.OrderId!.Value)).OrderStatus);
        Assert.Equal(0, await ScalarAsync($"SELECT count(*) FROM stock_reservations WHERE order_id = '{first.OrderId}'"));
        Assert.Equal(1, await ScalarAsync($"SELECT reserved_quantity FROM variants WHERE id = '{earlierVariant}'"));
        Assert.Equal(1, await ScalarAsync($"SELECT reserved_quantity FROM variants WHERE id = '{newVariant}'"));
        return second;
    }

    // Two variants and which of them PostgreSQL's uuid order (05 7.3.5: "by id") puts first.
    private async Task<(Guid Small, Guid Large)> SeedTwoVariantsByIdAsync()
    {
        Guid a = await SeedVariantAsync("Tabak", 100m, stock: 5);
        Guid b = await SeedVariantAsync("Kupa", 100m, stock: 5);
        return LockSequence.CompareKeys(a, b) < 0 ? (a, b) : (b, a);
    }
}
