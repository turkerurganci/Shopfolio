using System.Net;

using Microsoft.AspNetCore.Mvc.Testing;
using Microsoft.EntityFrameworkCore;

using Shopfolio.Infrastructure;
using Shopfolio.Modules.Catalog.Contracts;
using Shopfolio.Modules.Ordering;
using Shopfolio.Modules.Ordering.Contracts;
using Shopfolio.Pages.Panel;

namespace Shopfolio.IntegrationTests.Web;

/// <summary>T606 (P2-6; DEMO_E2E_F6 step 35; 04 7.3.2.20; 07 6.2.2; K-1648): a tracking number that is not one is refused, and the customer is sent nothing.</summary>
public sealed partial class OrderDetailPageTests
{
    [Theory]
    [InlineData("abc")]
    [InlineData("---")]
    [InlineData("TR#1001")]
    public async Task MarkShipped_WithATrackingNumberThatIsNotOne_Is422_WritesNothing_AndSendsTheCustomerNoLink_T606_P26(string trackingNumber)
    {
        (string key, _) = await TestSessions.AdminAsync(_database.Dsn);
        (Guid orderId, _) = await StepOrderAsync(OrderStatus.Preparing, PaymentStatus.Paid, (ProductType.Physical, false));
        await using WebApplicationFactory<Program> factory = Open();
        using HttpClient client = ForgeryTokenHandler.CreateClient(factory);
        (string, string)[] shipment = [("Input.Version", "1"), ("Input.Carrier", "YurticiKargo"), ("Input.TrackingNumber", trackingNumber), ("Input.Confirmed", "true")];

        (HttpStatusCode status, string html) = await PostAsync(client, $"{OrdersPath}/{orderId:D}?handler=MarkShipped", shipment, key);

        Assert.Equal(HttpStatusCode.UnprocessableEntity, status);
        Assert.Contains(OrderDetailModel.TrackingNumberInvalidText, html, StringComparison.Ordinal);
        await using AppDbContext db = NewContext();
        Order order = await db.Orders.AsNoTracking().SingleAsync(o => o.Id == orderId, Ct);
        Assert.Equal((OrderStatus.Preparing, 1, (string?)null), (order.OrderStatus, order.Version, order.TrackingNumber));
        Assert.Equal(0, await db.DispatchRecords.CountAsync(d => d.OrderId == orderId, Ct));
    }
}
