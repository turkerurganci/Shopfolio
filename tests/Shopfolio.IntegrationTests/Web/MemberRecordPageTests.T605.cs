using System.Net;

using Microsoft.AspNetCore.Mvc.Testing;

using Shopfolio.Infrastructure;
using Shopfolio.Modules.Catalog.Contracts;
using Shopfolio.Modules.Ordering;
using Shopfolio.Modules.Ordering.Contracts;
using Shopfolio.Pages.Components;

namespace Shopfolio.IntegrationTests.Web;

/// <summary>
/// T605 fix 1 (validation round 1, finding 3; 04 2.5.1; K-1647 (4)): the member record's order list draws the shipment badge from the order module's one rule, like every other surface
/// that shows an order's two badges.
/// </summary>
public sealed partial class MemberRecordPageTests
{
    [Fact]
    public async Task TheBoundOrders_OfAnOrderThatClosedWithoutShipping_ShowItsBadge_AndAShippedOneStaysDelivered_KK6_P211()
    {
        Guid id = await SeedCustomerAsync("kapanan@example.com", "Ali Veli", verified: true);
        Guid closed = (await TestSessions.OrderAsync(_database.Dsn, id)).OrderId;
        Guid shipped = (await TestSessions.OrderAsync(_database.Dsn, id)).OrderId;
        await using (AppDbContext db = NewContext())
        {
            // The closed order's physical item never went out (03 S10: no shipment info, no delivery mark); the other one went out by a carrier and was marked delivered (S5, S6).
            db.OrderItems.Add(OrderItem.Create(closed, null, null, ProductType.Physical, "Kapı", 1, 50m, 20m, 8.33m, Now));
            OrderItem delivered = OrderItem.Create(shipped, null, null, ProductType.Physical, "Pencere", 1, 50m, 20m, 8.33m, Now);
            delivered.DeliveryMarkedAt = Now;
            delivered.DeliveryDate = DateOnly.FromDateTime(Now.UtcDateTime);
            db.OrderItems.Add(delivered);
            await db.SaveChangesAsync(Ct);
        }

        await ExecuteAsync($"UPDATE orders SET order_status = 'Delivered', payment_status = 'Paid' WHERE customer_id = '{id}'");
        await ExecuteAsync($"UPDATE orders SET carrier = 'YurticiKargo', tracking_number = 'YK 123' WHERE id = '{shipped}'");
        await using WebApplicationFactory<Program> factory = Open();
        using HttpClient client = ClientOf(factory);

        (HttpStatusCode status, string html) = await GetAsync(client, $"{PanelPath}?search=kapanan@example.com");
        string text = WebUtility.HtmlDecode(html);

        Assert.Equal(HttpStatusCode.OK, status);
        Assert.Equal(2, OrderRow().Count(html));
        Assert.Equal(1, Occurrences(text, StatusBadges.ClosedWithoutShipping.Text));
        Assert.Equal(1, Occurrences(text, StatusBadges.For(OrderStatus.Delivered).Text));
    }

    private static int Occurrences(string text, string value)
    {
        int count = 0;
        for (int at = text.IndexOf(value, StringComparison.Ordinal); at >= 0; at = text.IndexOf(value, at + value.Length, StringComparison.Ordinal))
        {
            count++;
        }

        return count;
    }
}
