using System.Net;

using Microsoft.AspNetCore.Mvc.Testing;
using Microsoft.EntityFrameworkCore;

using Shopfolio.Infrastructure;
using Shopfolio.Infrastructure.Notices;
using Shopfolio.Modules.Catalog.Contracts;
using Shopfolio.Modules.Ordering.Contracts;
using Shopfolio.Modules.Payment.Contracts;
using Shopfolio.Pages.Panel;

namespace Shopfolio.IntegrationTests.Web;

/// <summary>
/// T611 P4-3 (KK23; DEMO_E2E_F6_4 steps 34-44) on the panel's order page: the shipment, the delivery and the internal note - operations that came back without a word - now say "Kaydedildi"
/// as every success of the screen does (07 6.3.1: UC-123 ... UC-154 -> UC-92); a refused operation draws no notice. The rule's full list is the consistency test PanelSuccessNoticeTests.
/// </summary>
public sealed partial class OrderDetailPageTests
{
    [Fact]
    public async Task MarkShipped_ThenMarkDelivered_EachComesBackWithSaved_T611_P43_KK23()
    {
        (string key, _) = await TestSessions.AdminAsync(_database.Dsn);
        (Guid orderId, _) = await StepOrderAsync(OrderStatus.Preparing, PaymentStatus.Paid, (ProductType.Physical, false));
        await using WebApplicationFactory<Program> factory = Open();
        using HttpClient client = ForgeryTokenHandler.CreateClient(factory);
        string page = $"{OrdersPath}/{orderId:D}";

        (HttpStatusCode shipped, string? shippedAt) = await PostForLocationAsync(
            client, page + "?handler=MarkShipped", [("Input.Version", "1"), ("Input.Carrier", "YurticiKargo"), ("Input.TrackingNumber", "TR-1001"), ("Input.Confirmed", "true")], key);
        int version;
        await using (AppDbContext db = NewContext())
        {
            version = await db.Orders.Where(o => o.Id == orderId).Select(o => o.Version).SingleAsync(Ct);
        }

        (HttpStatusCode delivered, string? deliveredAt) = await PostForLocationAsync(
            client, page + "?handler=MarkDelivered", [("Input.Version", version.ToString(System.Globalization.CultureInfo.InvariantCulture)), ("Input.DeliveryDate", DateText(TurkeyTime.DateOf(DateTimeOffset.UtcNow)))], key);

        string expected = NoticeParameter.Address(page, NoticeCode.Saved);
        Assert.Equal((HttpStatusCode.SeeOther, expected, HttpStatusCode.SeeOther, expected), (shipped, shippedAt, delivered, deliveredAt));
        Assert.Equal((HttpStatusCode.OK, 1, false), await SavedShownAsync(client, key, page, deliveredAt!));
    }

    [Fact]
    public async Task TheCarrierAndDeliveryDateCorrections_OpenWithTheRecordedValues_T611_P46_KK26()
    {
        (string key, _) = await TestSessions.AdminAsync(_database.Dsn);
        (Guid orderId, _) = await StepOrderAsync(OrderStatus.Preparing, PaymentStatus.Paid, (ProductType.Physical, false));
        await using WebApplicationFactory<Program> factory = Open();
        using HttpClient client = ForgeryTokenHandler.CreateClient(factory);
        string page = $"{OrdersPath}/{orderId:D}";
        string today = DateText(TurkeyTime.DateOf(DateTimeOffset.UtcNow));
        await PostForLocationAsync(client, page + "?handler=MarkShipped", [("Input.Version", "1"), ("Input.Carrier", "ArasKargo"), ("Input.TrackingNumber", "AR-778"), ("Input.Confirmed", "true")], key);
        (_, string shipped) = await GetAsync(client, page, key);
        int version;
        await using (AppDbContext db = NewContext())
        {
            version = await db.Orders.Where(o => o.Id == orderId).Select(o => o.Version).SingleAsync(Ct);
        }

        await PostForLocationAsync(client, page + "?handler=MarkDelivered", [("Input.Version", version.ToString(System.Globalization.CultureInfo.InvariantCulture)), ("Input.DeliveryDate", today)], key);
        (HttpStatusCode status, string delivered) = await GetAsync(client, page, key);

        // DEMO_E2E_F6_4 steps 34-37: the two forms opened empty while the address correction opened filled.
        Assert.Equal(HttpStatusCode.OK, status);
        string carrierForm = FormOf(shipped, OrderDetailModel.CarrierFormId);
        Assert.Contains("<option value=\"ArasKargo\" selected=\"selected\">", carrierForm, StringComparison.Ordinal);
        Assert.Contains("id=\"correct-tracking\" name=\"Input.TrackingNumber\" maxlength=\"64\" value=\"AR-778\"", carrierForm, StringComparison.Ordinal);
        Assert.Contains($"id=\"correct-delivery-date\" type=\"date\" name=\"Input.DeliveryDate\" value=\"{today}\"", FormOf(delivered, OrderDetailModel.DeliveryDateFormId), StringComparison.Ordinal);
    }

    [Fact]
    public async Task SaveInternalNote_ComesBackWithSaved_T611_P43_KK23()
    {
        (string key, _) = await TestSessions.AdminAsync(_database.Dsn);
        (Guid orderId, _, _) = await TestSessions.OrderAsync(_database.Dsn, null);
        await using WebApplicationFactory<Program> factory = Open();
        using HttpClient client = ForgeryTokenHandler.CreateClient(factory);
        string page = $"{OrdersPath}/{orderId:D}";

        (HttpStatusCode written, string? location) = await PostForLocationAsync(client, page + "?handler=SaveInternalNote", [("Input.Text", "Müşteri aranacak"), ("Input.OriginalText", "")], key);

        Assert.Equal((HttpStatusCode.SeeOther, NoticeParameter.Address(page, NoticeCode.Saved)), (written, location));
        Assert.Equal((HttpStatusCode.OK, 1, false), await SavedShownAsync(client, key, page, location!));
    }

    [Fact]
    public async Task ARefusedOperation_DrawsNoSavedNotice_T611_P43_KK23()
    {
        (string key, _) = await TestSessions.AdminAsync(_database.Dsn);
        (Guid orderId, _) = await StepOrderAsync(OrderStatus.Preparing, PaymentStatus.Paid, (ProductType.Physical, false));
        await using WebApplicationFactory<Program> factory = Open();
        using HttpClient client = ForgeryTokenHandler.CreateClient(factory);

        // The carrier missing: 422 on the order's page, the refusal in the form and no "Kaydedildi".
        (HttpStatusCode status, string html) = await PostAsync(client, $"{OrdersPath}/{orderId:D}?handler=MarkShipped", [("Input.Version", "1")], key);

        Assert.Equal(HttpStatusCode.UnprocessableEntity, status);
        Assert.DoesNotContain(SavedNotice, WebUtility.HtmlDecode(html), StringComparison.Ordinal);
    }
}
