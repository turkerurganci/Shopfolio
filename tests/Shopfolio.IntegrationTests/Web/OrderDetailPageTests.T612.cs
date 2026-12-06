using System.Net;

using Microsoft.AspNetCore.Mvc.Testing;

using Shopfolio.Infrastructure;
using Shopfolio.Modules.Catalog.Contracts;
using Shopfolio.Modules.Ordering.Contracts;
using Shopfolio.Modules.Payment.Contracts;
using Shopfolio.Pages.Panel;

namespace Shopfolio.IntegrationTests.Web;

/// <summary>
/// T612 on E-37 (DEMO_E2E_F6_5): P5-9 (KK13, step 44) - the coupon's row of "Tutar ve ödeme kaydı" is a deducted amount and carries the minus sign as the storefront's order page does
/// (04 8.2.4); P5-10 (KK14, step 37) - the delivery date correction names the items the date belongs to and opens with their date; an order whose only delivered items are digital or
/// service ones (no shipment) draws no empty delivery date form, as UC-148 corrects only a delivered physical item's date (03 1.11.25 "teslim işaretinden sonra"; 02 3.20.11).
/// </summary>
public sealed partial class OrderDetailPageTests
{
    [Fact]
    public async Task TheCouponRow_CarriesTheMinusSign_AsTheStorefrontDoes_T612_P59_KK13()
    {
        (string key, _) = await TestSessions.AdminAsync(_database.Dsn);
        (Guid orderId, Guid[] items) = await StepOrderAsync(OrderStatus.Preparing, PaymentStatus.Paid, (ProductType.Physical, false));
        Guid couponId = Guid.NewGuid();
        await ExecuteAsync(
            "INSERT INTO coupons (id, created_at, code, normalized_code, percentage, start_date, end_date, total_usage_limit, used_count, reserved_count, version) " +
            $"VALUES ('{couponId}', now(), 'T612K{couponId.ToString("N")[..8]}', 'T612K{couponId.ToString("N")[..8]}', 20, DATE '2026-01-01', DATE '2030-12-31', 10, 1, 0, 1); " +
            $"UPDATE order_items SET coupon_share = 20 WHERE id = '{items[0]}'; UPDATE orders SET coupon_id = '{couponId}', coupon_code = 'T612KUPON' WHERE id = '{orderId}'");
        await using WebApplicationFactory<Program> factory = Open();
        using HttpClient client = ForgeryTokenHandler.CreateClient(factory);

        (HttpStatusCode status, string html) = await GetAsync(client, $"{OrdersPath}/{orderId:D}", key);

        // DEMO_E2E_F6_5 step 44: the panel wrote "102 TL", the storefront "-102 TL".
        Assert.Equal(HttpStatusCode.OK, status);
        Assert.Matches(@"<dt>Kupon \(T612KUPON\)</dt>\s*<dd>-20 TL</dd>", WebUtility.HtmlDecode(html));
    }

    [Fact]
    public async Task AnOrderWithoutADeliveredPhysicalItem_DrawsNoEmptyDeliveryDateForm_T612_P510_KK14()
    {
        (string key, _) = await TestSessions.AdminAsync(_database.Dsn);
        (Guid orderId, _) = await StepOrderAsync(OrderStatus.Cancelled, PaymentStatus.Paid, (ProductType.Digital, true), (ProductType.Service, true), (ProductType.Physical, false));
        await using WebApplicationFactory<Program> factory = Open();
        using HttpClient client = ForgeryTokenHandler.CreateClient(factory);

        (HttpStatusCode status, string html) = await GetAsync(client, $"{OrdersPath}/{orderId:D}", key);

        // DEMO_E2E_F6_5 step 37 (ZYKEQF, closed without a shipment): the form opened empty, for no item the correction could change.
        Assert.Equal(HttpStatusCode.OK, status);
        Assert.DoesNotContain($"id=\"{OrderDetailModel.DeliveryDateFormId}\"", html, StringComparison.Ordinal);
    }

    [Fact]
    public async Task TheDeliveryDateField_NamesThePhysicalItems_AndOpensWithTheirDate_T612_P510_KK14()
    {
        (string key, _) = await TestSessions.AdminAsync(_database.Dsn);
        (Guid orderId, Guid[] items) = await StepOrderAsync(OrderStatus.Delivered, PaymentStatus.Paid, (ProductType.Physical, true), (ProductType.Digital, true));
        await ExecuteAsync($"UPDATE order_items SET product_name = 'Kupa T612' WHERE id = '{items[0]}'; UPDATE order_items SET product_name = 'Desen T612' WHERE id = '{items[1]}'");
        await using WebApplicationFactory<Program> factory = Open();
        using HttpClient client = ForgeryTokenHandler.CreateClient(factory);

        (HttpStatusCode status, string html) = await GetAsync(client, $"{OrdersPath}/{orderId:D}", key);

        Assert.Equal(HttpStatusCode.OK, status);
        string form = WebUtility.HtmlDecode(FormOf(html, OrderDetailModel.DeliveryDateFormId));
        Assert.Contains("<label for=\"correct-delivery-date\">Teslim tarihi (Kupa T612)</label>", form, StringComparison.Ordinal);
        Assert.Contains($"name=\"Input.DeliveryDate\" value=\"{DateText(TurkeyTime.DateOf(DateTimeOffset.UtcNow))}\"", form, StringComparison.Ordinal);
    }
}
