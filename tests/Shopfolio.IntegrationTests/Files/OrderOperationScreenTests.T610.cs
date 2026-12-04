using System.Net;

using Microsoft.EntityFrameworkCore;

using Shopfolio.Infrastructure;
using Shopfolio.Infrastructure.Notices;
using Shopfolio.Infrastructure.Routing;
using Shopfolio.Modules.Ordering;
using Shopfolio.Modules.Ordering.Contracts;

namespace Shopfolio.IntegrationTests.Files;

/// <summary>
/// T610 part B (P3-1; DEMO_E2E_F6_3 step 38): the customer's late delivery termination comes back with "Kaydedildi" as the withdrawal does (07 6.3.1: UC-41 -> UC-33, UC-34; K-1659), and the order page
/// draws it; the page without the code draws none.
/// </summary>
public sealed partial class OrderOperationScreenTests
{
    private const string SavedNotice = "<span class=\"message__text\">Kaydedildi</span>";

    [Fact]
    public async Task TheConfirmedTermination_ComesBackWithSaved_AndTheOrderPageDrawsIt_T610_P31_KK2()
    {
        await using FileEndpointsHost host = new(_database.Dsn);
        (Guid orderId, string key, _) = await SeedAsync(host, PaymentStatus.Paid, 2);
        DateTimeOffset createdAt;
        await using (AppDbContext db = host.NewContext())
        {
            createdAt = (await db.Orders.SingleAsync(o => o.Id == orderId, Ct)).CreatedAt;
        }

        host.Time.SetUtcNow(DeliveryPeriodRules.LegalDeliveryLimitEnd(createdAt).AddHours(1));
        string root = OrderRoutes.AccessPath(key);

        using HttpResponseMessage applied = await PostAsync(host, OrderRoutes.ScreenPath(root, "gecikme-feshi"), "SubmitLateDeliveryTermination", [new("Iban", ValidIban), new("Confirmed", "true")]);
        using HttpResponseMessage page = await host.Client.GetAsync(At(applied.Headers.Location!.OriginalString), Ct);
        using HttpResponseMessage plain = await host.Client.GetAsync(At(root), Ct);

        Assert.Equal((HttpStatusCode.SeeOther, NoticeParameter.Address(root, NoticeCode.Saved)), (applied.StatusCode, applied.Headers.Location!.OriginalString));
        Assert.Equal(HttpStatusCode.OK, page.StatusCode);
        Assert.Contains(SavedNotice, WebUtility.HtmlDecode(await page.Content.ReadAsStringAsync(Ct)), StringComparison.Ordinal);
        Assert.DoesNotContain(SavedNotice, WebUtility.HtmlDecode(await plain.Content.ReadAsStringAsync(Ct)), StringComparison.Ordinal);
    }

    [Fact]
    public async Task TheOrderPage_AfterTheTerminationTookThePromise_DrawsNoEmptyDeliveryHeading_ButBeforeItDoes_T610_P33_KK4()
    {
        await using FileEndpointsHost host = new(_database.Dsn);
        (Guid orderId, string key, _) = await SeedAsync(host, PaymentStatus.Paid, 2);
        DateTimeOffset createdAt;
        await using (AppDbContext db = host.NewContext())
        {
            createdAt = (await db.Orders.SingleAsync(o => o.Id == orderId, Ct)).CreatedAt;
            await db.Orders.Where(o => o.Id == orderId).ExecuteUpdateAsync(s => s.SetProperty(o => o.ShippingPeriod, 2), Ct);
        }

        string root = OrderRoutes.AccessPath(key);
        using HttpResponseMessage before = await host.Client.GetAsync(At(root), Ct);
        string beforeHtml = await before.Content.ReadAsStringAsync(Ct);
        host.Time.SetUtcNow(DeliveryPeriodRules.LegalDeliveryLimitEnd(createdAt).AddHours(1));
        using HttpResponseMessage applied = await PostAsync(host, OrderRoutes.ScreenPath(root, "gecikme-feshi"), "SubmitLateDeliveryTermination", [new("Iban", ValidIban), new("Confirmed", "true")]);
        using HttpResponseMessage after = await host.Client.GetAsync(At(root), Ct);
        string afterHtml = await after.Content.ReadAsStringAsync(Ct);

        // DEMO_E2E_F6_3 step 39/50: the termination took the shipping promise and nothing was shipped - the "Teslimat" heading stood alone on the customer's page.
        Assert.Equal(HttpStatusCode.SeeOther, applied.StatusCode);
        Assert.Equal(HttpStatusCode.OK, after.StatusCode);
        Assert.DoesNotContain("id=\"order-delivery-title\"", afterHtml, StringComparison.Ordinal);
        Assert.Contains("id=\"order-delivery-title\"", beforeHtml, StringComparison.Ordinal);
    }

    /// <summary>T610 P3-3, the other way: a shipped order has no promise left to keep, and its delivery section stays with the tracking number.</summary>
    [Fact]
    public async Task TheOrderPage_OfAShippedOrder_KeepsTheDeliverySectionWithTheTrackingNumber_T610_P33_KK4()
    {
        await using FileEndpointsHost host = new(_database.Dsn);
        (Guid orderId, string key, _) = await SeedAsync(host, PaymentStatus.Paid, 2);
        string carrier = CarrierCatalog.Default.Active[0].Code;
        await using (AppDbContext db = host.NewContext())
        {
            await db.Orders.Where(o => o.Id == orderId).ExecuteUpdateAsync(
                s => s.SetProperty(o => o.OrderStatus, OrderStatus.Shipped).SetProperty(o => o.Carrier, carrier).SetProperty(o => o.TrackingNumber, "123456789"), Ct);
            db.TransitionRecords.Add(TransitionRecord.Create(orderId, TransitionCode.S5, ActorKind.System, null, null, null, null, null, null, null, host.Time.GetUtcNow()));
            await db.SaveChangesAsync(Ct);
        }

        using HttpResponseMessage page = await host.Client.GetAsync(At(OrderRoutes.AccessPath(key)), Ct);
        string html = await page.Content.ReadAsStringAsync(Ct);

        Assert.Equal(HttpStatusCode.OK, page.StatusCode);
        Assert.Contains("id=\"order-delivery-title\"", html, StringComparison.Ordinal);
        Assert.Contains("123456789", html, StringComparison.Ordinal);
    }
}
