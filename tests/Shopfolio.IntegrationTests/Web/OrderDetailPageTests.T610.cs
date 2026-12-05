using System.Net;

using Microsoft.AspNetCore.Mvc.Testing;

using Shopfolio.Infrastructure.Notices;
using Shopfolio.Modules.AfterSales.Contracts;
using Shopfolio.Modules.Catalog.Contracts;
using Shopfolio.Modules.Ordering.Contracts;
using Shopfolio.Modules.Payment.Contracts;

namespace Shopfolio.IntegrationTests.Web;

/// <summary>
/// T610 part B on the panel's order page (DEMO_E2E_F6_3): P3-1 - "Ödendi işaretle" (step 34), "Müşteriden IBAN iste" (step 40) and the firm's cancellation (step 46) come back with
/// "Kaydedildi" as the other saves do (07 6.3.1: UC-123, UC-129, UC-134 -> UC-92; K-1659); the page draws it once and not without the code.
/// </summary>
public sealed partial class OrderDetailPageTests
{
    private const string SavedNotice = "<span class=\"message__text\">Kaydedildi</span>";

    [Fact]
    public async Task MarkPaid_Confirmed_ComesBackWithSaved_AndThePageDrawsIt_T610_P31_KK2()
    {
        (string key, _) = await TestSessions.AdminAsync(_database.Dsn);
        (Guid orderId, _, _) = await TestSessions.OrderAsync(_database.Dsn, null);
        await using WebApplicationFactory<Program> factory = Open();
        using HttpClient client = ForgeryTokenHandler.CreateClient(factory);

        (HttpStatusCode done, string? location) = await PostForLocationAsync(client, $"{OrdersPath}/{orderId:D}?handler=MarkPaid", [("Input.Version", "1"), ("Input.Confirmed", "true")], key);

        Assert.Equal((HttpStatusCode.SeeOther, NoticeParameter.Address($"{OrdersPath}/{orderId:D}", NoticeCode.Saved)), (done, location));
        Assert.Equal((HttpStatusCode.OK, 1, false), await SavedShownAsync(client, key, $"{OrdersPath}/{orderId:D}", location!));
    }

    [Fact]
    public async Task RequestRefundIban_ComesBackWithSaved_AndThePageDrawsIt_T610_P31_KK2()
    {
        (string key, _) = await TestSessions.AdminAsync(_database.Dsn);
        Seeded seeded = await SeedPaidAsync(PaymentMethod.BankTransfer, withIban: false, withCancellation: false);
        await using WebApplicationFactory<Program> factory = Open();
        using HttpClient client = ForgeryTokenHandler.CreateClient(factory);

        (HttpStatusCode done, string? location) = await PostForLocationAsync(
            client, Path(seeded, "RequestRefundIban"), [("Input.OrderItemId", seeded.ItemId.ToString("D")), ("Input.Version", "1")], key);

        Assert.Equal((HttpStatusCode.SeeOther, NoticeParameter.Address(Path(seeded), NoticeCode.Saved)), (done, location));
        Assert.Equal((HttpStatusCode.OK, 1, false), await SavedShownAsync(client, key, Path(seeded), location!));
    }

    [Fact]
    public async Task FirmCancellation_Confirmed_ComesBackWithSaved_AndThePageDrawsIt_T610_P31_KK2()
    {
        (string key, _) = await TestSessions.AdminAsync(_database.Dsn);
        (Guid orderId, Guid[] items) = await StepOrderAsync(OrderStatus.Preparing, PaymentStatus.Paid, (ProductType.Physical, false));
        await ApprovedAsync(orderId, DateTimeOffset.UtcNow);
        await using WebApplicationFactory<Program> factory = Open();
        using HttpClient client = ForgeryTokenHandler.CreateClient(factory);

        (HttpStatusCode done, string? location) = await PostForLocationAsync(
            client,
            $"{OrdersPath}/{orderId:D}?handler=CancelOrderByCompany",
            [
                ("Input.Items[0].OrderItemId", items[0].ToString("D")), ("Input.Items[0].Quantity", "1"),
                ("Input.CancellationReason", nameof(CancellationReason.DamagedOrUnsellable)), ("Input.Version", "1"), ("Input.Confirmed", "true"),
            ],
            key);

        Assert.Equal((HttpStatusCode.SeeOther, NoticeParameter.Address($"{OrdersPath}/{orderId:D}", NoticeCode.Saved)), (done, location));
        Assert.Equal((HttpStatusCode.OK, 1, false), await SavedShownAsync(client, key, $"{OrdersPath}/{orderId:D}", location!));
    }

    [Fact]
    public async Task TheAmountSection_NamesTheTotal_OrderTotalWhileNoPaymentIsRecorded_AndPaidTotalAfterThePayment_T610_P32_KK3()
    {
        (string key, _) = await TestSessions.AdminAsync(_database.Dsn);
        (Guid orderId, _, _) = await TestSessions.OrderAsync(_database.Dsn, null);
        await using WebApplicationFactory<Program> factory = Open();
        using HttpClient client = ForgeryTokenHandler.CreateClient(factory);

        (_, string awaited) = await GetAsync(client, $"{OrdersPath}/{orderId:D}", key);
        await PostForLocationAsync(client, $"{OrdersPath}/{orderId:D}?handler=MarkPaid", [("Input.Version", "1"), ("Input.Confirmed", "true")], key);
        (_, string paid) = await GetAsync(client, $"{OrdersPath}/{orderId:D}", key);

        // DEMO_E2E_F6_3 step 34: "Ödenen toplam: 918 TL" while the transfer was still awaited. The amount is the same frozen total; only the line's name follows the payment.
        Assert.Contains("<dt>Sipariş toplamı</dt>", WebUtility.HtmlDecode(awaited), StringComparison.Ordinal);
        Assert.DoesNotContain("Ödenen toplam", WebUtility.HtmlDecode(awaited), StringComparison.Ordinal);
        Assert.Contains("<dt>Ödenen toplam</dt>", WebUtility.HtmlDecode(paid), StringComparison.Ordinal);
        Assert.DoesNotContain("Sipariş toplamı", WebUtility.HtmlDecode(paid), StringComparison.Ordinal);
    }

    [Fact]
    public async Task ThePanel_AfterThePromiseIsGone_WithNothingToTellOfTheDelivery_DrawsNoEmptyDeliveryHeading_T610_P33_KK4()
    {
        (string key, _) = await TestSessions.AdminAsync(_database.Dsn);
        Seeded terminated = await SeedTerminatedMixedAsync();
        (Guid preparingId, _) = await StepOrderAsync(OrderStatus.Preparing, PaymentStatus.Paid, (ProductType.Physical, false));
        await ExecuteAsync($"UPDATE orders SET shipping_period = 2 WHERE id = '{preparingId}'");
        await using WebApplicationFactory<Program> factory = Open();
        using HttpClient client = ForgeryTokenHandler.CreateClient(factory);

        (HttpStatusCode status, string screen) = await GetAsync(client, Path(terminated), key);
        (_, string promised) = await GetAsync(client, $"{OrdersPath}/{preparingId:D}", key);

        // DEMO_E2E_F6_3 step 39: the promise went with the termination and nothing was shipped - the "Teslimat" heading stood alone. An order that still has the promise keeps the section.
        Assert.Equal(HttpStatusCode.OK, status);
        Assert.DoesNotContain("id=\"order-delivery-heading\"", screen, StringComparison.Ordinal);
        Assert.Contains("id=\"order-delivery-heading\"", promised, StringComparison.Ordinal);
        Assert.Contains("Kargoya verme sözü", WebUtility.HtmlDecode(promised), StringComparison.Ordinal);
    }

    [Fact]
    public async Task TheItem_AwaitingReturnedGoods_SaysItOnce_WithTheUnits_T610_P34_KK5()
    {
        (string key, _) = await TestSessions.AdminAsync(_database.Dsn);
        Seeded seeded = await SeedPaidAsync(PaymentMethod.BankTransfer, withIban: true, withdrawal: true);
        string delivered = DateOnly.FromDateTime(DateTime.UtcNow).AddDays(-2).ToString("yyyy-MM-dd", System.Globalization.CultureInfo.InvariantCulture);
        await ExecuteAsync($"UPDATE orders SET order_status = 'Delivered' WHERE id = '{seeded.OrderId}'");
        await ExecuteAsync($"UPDATE order_items SET delivery_date = '{delivered}', delivery_marked_at = now() WHERE id = '{seeded.ItemId}'");
        await using WebApplicationFactory<Program> factory = Open();
        using HttpClient client = ForgeryTokenHandler.CreateClient(factory);

        (HttpStatusCode status, string screen) = await GetAsync(client, Path(seeded), key);
        string text = WebUtility.HtmlDecode(screen);

        // DEMO_E2E_F6_3 step 43: the mark "İade malı bekleniyor" and right under it "İade malı bekleniyor: 1 adet" - one line now, the mark with its units.
        Assert.Equal(HttpStatusCode.OK, status);
        Assert.Equal(1, Occurrences(text, "İade malı bekleniyor"));
        Assert.Contains("<li class=\"panel-marks__item\">İade malı bekleniyor: 1 adet</li>", text, StringComparison.Ordinal);
    }

    // The page the step's 303 leads to (07 6.3.1): its status, how many times it draws "Kaydedildi", and whether the page without the code draws it too.
    private static async Task<(HttpStatusCode Status, int Saved, bool PlainShowsSaved)> SavedShownAsync(HttpClient client, string key, string page, string location)
    {
        (HttpStatusCode status, string html) = await GetAsync(client, location, key);
        (_, string plain) = await GetAsync(client, page, key);
        return (status, Occurrences(WebUtility.HtmlDecode(html), SavedNotice), WebUtility.HtmlDecode(plain).Contains(SavedNotice, StringComparison.Ordinal));
    }
}
