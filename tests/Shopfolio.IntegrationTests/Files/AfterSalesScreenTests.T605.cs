using System.Net;

using Microsoft.EntityFrameworkCore;

using Shopfolio.Infrastructure;
using Shopfolio.Infrastructure.Routing;
using Shopfolio.Infrastructure.Values;
using Shopfolio.IntegrationTests.Web;
using Shopfolio.Modules.AfterSales;
using Shopfolio.Modules.Catalog.Contracts;
using Shopfolio.Modules.Ordering;
using Shopfolio.Modules.Ordering.Contracts;
using Shopfolio.Modules.Payment;
using Shopfolio.Modules.Payment.Contracts;
using Shopfolio.Pages.Components;
using Shopfolio.Pages.Orders;

namespace Shopfolio.IntegrationTests.Files;

/// <summary>
/// T605 on the customer's screens (DEMO_E2E_F6 steps 36-40, 42; K-1646, K-1647): the withdrawal's refund period after the delivery (P1-5), the termination's fee sentence (P1-5), the
/// badges of an order cancelled before it was paid (P2-10) and of an order that closed without shipping (P2-11), the defect claim's units (P2-12), and the order page's refunds and
/// download right left (P2-13).
/// </summary>
public sealed partial class AfterSalesScreenTests
{
    // ---- KK4 (P1-5; step 38): the page declaration of the delivery day runs its refund from the goods' arrival ----

    [Fact]
    public async Task TheWithdrawalScreen_OnTheDeliveryDay_SaysTheRefundRunsFromTheGoodsArrival_KK4_P15()
    {
        await using FileEndpointsHost host = new(_database.Dsn);
        DateOnly today = TurkeyTime.DateOf(host.Time.GetUtcNow());
        (_, string key, _, _) = await SeedAsync(host, "Delivered", 2, today);

        using HttpResponseMessage page = await host.Client.GetAsync(At(Withdrawal(key)), Ct);
        string html = WebUtility.HtmlDecode(await page.Content.ReadAsStringAsync(Ct));

        Assert.Equal(HttpStatusCode.OK, page.StatusCode);
        Assert.Contains(OrderScreenTexts.Refund(PaymentMethod.BankTransfer, true, AfterSalesPeriodRules.RefundPeriodDays), html, StringComparison.Ordinal);
        Assert.DoesNotContain(OrderScreenTexts.Refund(PaymentMethod.BankTransfer, false, AfterSalesPeriodRules.RefundPeriodDays), html, StringComparison.Ordinal);
    }

    // ---- KK5 (P1-5; step 37): the termination's fee sentence only when a fee was charged ----

    [Theory]
    [InlineData(0, false)]
    [InlineData(30, true)]
    public async Task TheTerminationScreen_AndItsLastStep_NameTheShippingFee_OnlyWhenTheOrderWasChargedOne_KK5_P15(int fee, bool named)
    {
        await using FileEndpointsHost host = new(_database.Dsn);
        (Guid orderId, string key, _, _) = await SeedAsync(host, "Preparing", 2);
        await using (AppDbContext db = host.NewContext())
        {
            if (fee > 0)
            {
                await db.Database.ExecuteSqlAsync($"UPDATE orders SET shipping_fee = {fee}, shipping_fee_vat_breakdown = '[]' WHERE id = {orderId}", Ct);
            }

            host.Time.SetUtcNow(DeliveryPeriodRules.LegalDeliveryLimitEnd((await db.Orders.SingleAsync(o => o.Id == orderId, Ct)).CreatedAt).AddHours(1));
        }

        string screen = OrderRoutes.ScreenPath(OrderRoutes.AccessPath(key), "gecikme-feshi");
        using HttpResponseMessage page = await host.Client.GetAsync(At(screen), Ct);
        using HttpResponseMessage lastStep = await PostAsync(host, screen, "SubmitLateDeliveryTermination", [new("Iban", ValidIban)]);
        string html = WebUtility.HtmlDecode(await page.Content.ReadAsStringAsync(Ct));
        string step = WebUtility.HtmlDecode(await lastStep.Content.ReadAsStringAsync(Ct));

        Assert.Equal((HttpStatusCode.OK, HttpStatusCode.OK), (page.StatusCode, lastStep.StatusCode));
        Assert.Equal(named, html.Contains("id=\"termination-fee\"", StringComparison.Ordinal));
        Assert.Equal(named, html.Contains(OrderScreenTexts.ShippingFeeRefundedText, StringComparison.Ordinal));
        Assert.Equal(named, step.Contains("bu ürünlerin bedeli ve kargo ücreti", StringComparison.Ordinal));
        Assert.Contains("bu ürünlerin bedeli", step, StringComparison.Ordinal);
    }

    // ---- KK6 (P2-10; step 40): the order cancelled before it was paid is not "Başarısız" ----

    [Fact]
    public async Task TheOrderPage_OfAnOrderCancelledBeforeItWasPaid_ShowsNotPaid_NotFailed_KK6_P210()
    {
        await using FileEndpointsHost host = new(_database.Dsn);
        (Guid orderId, string key, _, _) = await SeedAsync(host, "Placed", 1);
        await using (AppDbContext db = host.NewContext())
        {
            await db.Database.ExecuteSqlAsync($"UPDATE orders SET order_status = 'Cancelled', payment_status = 'Failed' WHERE id = {orderId}", Ct);
        }

        using HttpResponseMessage page = await host.Client.GetAsync(At(OrderRoutes.AccessPath(key)), Ct);
        string html = WebUtility.HtmlDecode(await page.Content.ReadAsStringAsync(Ct));

        Assert.Equal(HttpStatusCode.OK, page.StatusCode);
        Assert.Contains(StatusBadges.NotPaid.Text, html, StringComparison.Ordinal);
        Assert.DoesNotContain(StatusBadges.For(PaymentStatus.Failed).Text, html, StringComparison.Ordinal);
    }

    // ---- KK6 (P2-11; step 37): the order that closed without shipping is not "Teslim edildi" ----

    [Fact]
    public async Task TheOrderPage_OfAnOrderThatClosedWithoutShipping_DoesNotSayDelivered_KK6_P211()
    {
        await using FileEndpointsHost host = new(_database.Dsn);
        (Guid orderId, string key, Guid physicalId) = await SeedClosedWithoutShippingAsync(host);

        using HttpResponseMessage page = await host.Client.GetAsync(At(OrderRoutes.AccessPath(key)), Ct);
        string html = WebUtility.HtmlDecode(await page.Content.ReadAsStringAsync(Ct));

        Assert.Equal(HttpStatusCode.OK, page.StatusCode);
        Assert.Contains(StatusBadges.ClosedWithoutShipping.Text, html, StringComparison.Ordinal);
        Assert.DoesNotContain(">" + StatusBadges.For(OrderStatus.Delivered).Text + "<", html, StringComparison.Ordinal);
        Assert.NotEqual(Guid.Empty, physicalId);
        Assert.NotEqual(Guid.Empty, orderId);
    }

    // ---- KK7 (P2-12; step 39): the claim of a one-unit item says its defective unit ----

    [Fact]
    public async Task TheDefectClaimScreen_OfAOneUnitItem_SaysTheDefectiveUnits_AndOfAMultiUnitItemAsksThem_KK7_P212()
    {
        await using FileEndpointsHost host = new(_database.Dsn);
        DateOnly today = TurkeyTime.DateOf(host.Time.GetUtcNow());
        (_, string single, _, _) = await SeedAsync(host, "Delivered", 1, today);
        (_, string several, _, _) = await SeedAsync(host, "Delivered", 3, today);

        using HttpResponseMessage one = await host.Client.GetAsync(At(ClaimScreen(single)), Ct);
        using HttpResponseMessage three = await host.Client.GetAsync(At(ClaimScreen(several)), Ct);
        string oneHtml = WebUtility.HtmlDecode(await one.Content.ReadAsStringAsync(Ct));
        string threeHtml = WebUtility.HtmlDecode(await three.Content.ReadAsStringAsync(Ct));

        Assert.Contains($"{OrderScreenTexts.DefectClaimQuantityLabel}: 1", oneHtml, StringComparison.Ordinal);
        Assert.DoesNotContain("name=\"Quantity\"", oneHtml, StringComparison.Ordinal);
        Assert.Contains("name=\"Quantity\"", threeHtml, StringComparison.Ordinal);
        Assert.Contains(OrderScreenTexts.DefectClaimQuantityLabel, threeHtml, StringComparison.Ordinal);
    }

    // ---- KK8 (P2-13; steps 36, 42): the order page shows the refund made and the download right left ----

    [Fact]
    public async Task TheOrderPage_ShowsTheRefundMade_AndTheDownloadRightLeft_KK8_P213()
    {
        await using FileEndpointsHost host = new(_database.Dsn);
        (Guid orderId, string key, _, _) = await SeedAsync(host, "Delivered", 1, TurkeyTime.DateOf(host.Time.GetUtcNow()));
        (_, Guid adminId) = await TestSessions.AdminAsync(host.Dsn);
        DateTimeOffset now = host.Time.GetUtcNow();
        Guid digitalId;
        await using (AppDbContext db = host.NewContext())
        {
            OrderItem digital = OrderItem.Create(orderId, null, null, ProductType.Digital, "E-kitap", 1, 40m, 20m, 6.67m, now);
            digital.DownloadAllowance = 3;
            db.OrderItems.Add(digital);
            Refund refund = Refund.ByAdmin(orderId, RefundType.AmountBased, PaymentMethod.BankTransfer, 25m, adminId, "Yönetici", now);
            refund.SentAt = now;
            db.Refunds.Add(refund);
            await db.SaveChangesAsync(Ct);
            digitalId = digital.Id;
            await db.Database.ExecuteSqlAsync($"UPDATE order_items SET download_count = 1 WHERE id = {digitalId}", Ct);
        }

        using HttpResponseMessage page = await host.Client.GetAsync(At(OrderRoutes.AccessPath(key)), Ct);
        string html = WebUtility.HtmlDecode(await page.Content.ReadAsStringAsync(Ct));

        Assert.Equal(HttpStatusCode.OK, page.StatusCode);
        Assert.Contains("Geri ödemeler", html, StringComparison.Ordinal);
        Assert.Contains(DisplayFormat.Amount(25m), html, StringComparison.Ordinal);
        Assert.Contains($"id=\"downloads-left-{digitalId}\">Kalan indirme hakkı: 2<", html, StringComparison.Ordinal);
        Assert.DoesNotContain(OrderPageModel.AllowanceUsedText, html, StringComparison.Ordinal);
    }

    // ---- KK8 (04 5.16.13, 6.2.16.16): once the right is used up the lasting notice stands in the button's place, not a count of zero ----

    [Fact]
    public async Task TheOrderPage_OfAUsedUpRight_ShowsTheLastingNotice_InTheButtonsPlace_KK8_P213()
    {
        await using FileEndpointsHost host = new(_database.Dsn);
        (Guid orderId, string key, _, _) = await SeedAsync(host, "Delivered", 1, TurkeyTime.DateOf(host.Time.GetUtcNow()));
        DateTimeOffset now = host.Time.GetUtcNow();
        Guid digitalId;
        await using (AppDbContext db = host.NewContext())
        {
            OrderItem digital = OrderItem.Create(orderId, null, null, ProductType.Digital, "E-kitap", 1, 40m, 20m, 6.67m, now);
            digital.DownloadAllowance = 3;
            db.OrderItems.Add(digital);
            await db.SaveChangesAsync(Ct);
            digitalId = digital.Id;
            await db.Database.ExecuteSqlAsync($"UPDATE order_items SET download_count = 3 WHERE id = {digitalId}", Ct);
        }

        using HttpResponseMessage page = await host.Client.GetAsync(At(OrderRoutes.AccessPath(key)), Ct);
        string html = WebUtility.HtmlDecode(await page.Content.ReadAsStringAsync(Ct));

        Assert.Equal(HttpStatusCode.OK, page.StatusCode);
        Assert.Contains(OrderPageModel.AllowanceUsedText, html, StringComparison.Ordinal);
        Assert.DoesNotContain("handler=DownloadDigitalFile", html, StringComparison.Ordinal);
        Assert.DoesNotContain($"id=\"downloads-left-{digitalId}\"", html, StringComparison.Ordinal);
    }

    /// <summary>
    /// The demo's order of step 37: a digital item delivered with the payment and a physical item terminated for the late delivery before it shipped - the closure took the order from
    /// Hazırlanıyor to Teslim edildi (03 S10) without a carrier.
    /// </summary>
    private static async Task<(Guid OrderId, string Key, Guid PhysicalId)> SeedClosedWithoutShippingAsync(FileEndpointsHost host)
    {
        (Guid orderId, string key, Guid physicalId, _) = await SeedAsync(host, "Delivered", 1);
        DateTimeOffset now = host.Time.GetUtcNow();
        await using AppDbContext db = host.NewContext();
        OrderItem digital = OrderItem.Create(orderId, null, null, ProductType.Digital, "E-kitap", 1, 40m, 20m, 6.67m, now);
        digital.DownloadAllowance = 3;
        digital.DeliveryMarkedAt = now;
        digital.DeliveryDate = TurkeyTime.DateOf(now);
        db.OrderItems.Add(digital);
        db.LateDeliveryTerminations.Add(LateDeliveryTermination.ByBuyer(physicalId, 1, TurkeyTime.DateOf(now), new ItemAmounts(100m, 0m, 16.67m), null, now));
        await db.SaveChangesAsync(Ct);
        return (orderId, key, physicalId);
    }
}
