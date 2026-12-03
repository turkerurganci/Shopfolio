using System.Globalization;
using System.Net;

using Microsoft.AspNetCore.Mvc.Testing;
using Microsoft.EntityFrameworkCore;

using Shopfolio.Infrastructure;
using Shopfolio.Modules.AfterSales;
using Shopfolio.Modules.AfterSales.Contracts;
using Shopfolio.Modules.Catalog.Contracts;
using Shopfolio.Modules.Notifications.Contracts;
using Shopfolio.Modules.Ordering;
using Shopfolio.Modules.Ordering.Contracts;
using Shopfolio.Modules.Payment;
using Shopfolio.Modules.Payment.Contracts;
using Shopfolio.Pages.Panel;

namespace Shopfolio.IntegrationTests.Web;

/// <summary>
/// T609 part A on the panel's order page (DEMO_E2E_F6_2): Y1 - the goods of a physical item terminated before any shipment are never received, on an order an open service keeps
/// Hazırlanıyor (step 39); P2-1 - the IBAN request on an item whose refund is over is refused and sends nothing (step 43); P2-4 - the amount based refund's refusal names the most
/// left (step 44); P2-5 - a cancelled order keeps no hint without an operation (step 46); P2-2 - no stale shipping promise after the termination and the service period once
/// (step 39); P2-6 - the telephone grouped (step 34).
/// </summary>
public sealed partial class OrderDetailPageTests
{
    [Fact]
    public async Task ThePanel_OfAMixedPreparingOrder_AfterTheTerminationBeforeShipping_OffersNoReturnReceipt_AndThePostIsRefused_T609_Y1_KK1()
    {
        (string key, _) = await TestSessions.AdminAsync(_database.Dsn);
        Seeded seeded = await SeedTerminatedMixedAsync();
        await using WebApplicationFactory<Program> factory = Open();
        using HttpClient client = ForgeryTokenHandler.CreateClient(factory);

        (HttpStatusCode status, string screen) = await GetAsync(client, Path(seeded), key);
        string today = DateOnly.FromDateTime(DateTime.UtcNow).ToString("yyyy-MM-dd", CultureInfo.InvariantCulture);
        (HttpStatusCode refused, _) = await PostAsync(
            client, Path(seeded, "ReceiveReturn"), [("Input.OrderItemId", seeded.ItemId.ToString("D")), ("Input.ArrivalDate", today), ("Input.Version", "1")], key);

        Assert.Equal(HttpStatusCode.OK, status);
        Assert.DoesNotContain(OrderDetailModel.ReceiveReturnLabel, screen, StringComparison.Ordinal);
        Assert.DoesNotContain("İade malı bekleniyor", WebUtility.HtmlDecode(screen), StringComparison.Ordinal);
        Assert.Equal(HttpStatusCode.UnprocessableEntity, refused);
        await using AppDbContext db = NewContext();
        Assert.False(await db.Returns.AnyAsync(r => r.OrderItemId == seeded.ItemId, Ct));
    }

    [Fact]
    public async Task ThePanel_AfterTheTerminationBeforeShipping_SaysNoShippingPromise_AndTheServicePeriodOnce_T609_P22_KK8()
    {
        (string key, _) = await TestSessions.AdminAsync(_database.Dsn);
        Seeded seeded = await SeedTerminatedMixedAsync();
        await using WebApplicationFactory<Program> factory = Open();
        using HttpClient client = ForgeryTokenHandler.CreateClient(factory);

        (HttpStatusCode status, string screen) = await GetAsync(client, Path(seeded), key);
        string text = WebUtility.HtmlDecode(screen);

        Assert.Equal(HttpStatusCode.OK, status);
        Assert.DoesNotContain("Kargoya verme sözü", text, StringComparison.Ordinal);
        Assert.DoesNotContain("kargoya verilir", text, StringComparison.Ordinal);
        Assert.Equal(1, Occurrences(text, "Hizmetin ifa süresi"));
    }

    [Fact]
    public async Task RequestRefundIban_OnAnItemWhoseRefundIsOver_Is422_WritesNoRequest_AndSendsNoB14_AndTheFormDoesNotOfferIt_T609_P21_KK7()
    {
        (string key, Guid adminId) = await TestSessions.AdminAsync(_database.Dsn);
        Seeded seeded = await SeedPaidAsync(PaymentMethod.BankTransfer, withIban: false, withCancellation: true);
        DateTimeOffset now = DateTimeOffset.UtcNow;

        // DEMO_E2E_F6_2 step 43: the cancellation's refund was sent; nothing more is owed on the item, though money of the order is still unrefunded.
        Refund sent = Refund.ByAdmin(seeded.OrderId, RefundType.Cancellation, PaymentMethod.BankTransfer, 50m, adminId, "Yönetici", now);
        sent.CancellationId = seeded.CauseId;
        sent.OrderItemId = seeded.ItemId;
        sent.Quantity = 1;
        sent.SentAt = now;
        await using (AppDbContext db = NewContext())
        {
            db.Refunds.Add(sent);
            await db.SaveChangesAsync(Ct);
        }

        await using WebApplicationFactory<Program> factory = Open();
        using HttpClient client = ForgeryTokenHandler.CreateClient(factory);
        (_, string screen) = await GetAsync(client, Path(seeded), key);
        (HttpStatusCode refused, _) = await PostAsync(
            client, Path(seeded, "RequestRefundIban"), [("Input.OrderItemId", seeded.ItemId.ToString("D")), ("Input.Version", "1")], key);

        int form = screen.IndexOf("id=\"request-refund-iban-form\"", StringComparison.Ordinal);
        if (form >= 0)
        {
            string ibanForm = screen[form..screen.IndexOf("</form>", form, StringComparison.Ordinal)];
            Assert.DoesNotContain(seeded.ItemId.ToString("D"), ibanForm, StringComparison.Ordinal);
        }

        Assert.Equal(HttpStatusCode.UnprocessableEntity, refused);
        await using AppDbContext check = NewContext();
        Assert.False(await check.RefundIbanRequests.AnyAsync(r => r.OrderItemId == seeded.ItemId, Ct));
        Assert.Equal(0, await check.DispatchRecords.CountAsync(d => d.OrderId == seeded.OrderId && d.DispatchType == DispatchType.B14, Ct));
    }

    [Fact]
    public async Task TheAmountBasedRefundsRefusal_NamesTheMostThatIsLeft_T609_P24_KK7()
    {
        (string key, _) = await TestSessions.AdminAsync(_database.Dsn);
        Seeded seeded = await SeedPaidAsync(PaymentMethod.BankTransfer, withIban: true);
        await using WebApplicationFactory<Program> factory = Open();
        using HttpClient client = ForgeryTokenHandler.CreateClient(factory);

        // Paid 100, the cancellation's 50 is owed: 50 is left (DEMO_E2E_F6_2 step 44: "en çok 531 TL" in the demo's order).
        (HttpStatusCode status, string html) = await PostAsync(
            client, Path(seeded, "ProcessAmountBasedRefund"), [("Input.Amount", "600"), ("Input.Version", "1"), ("Input.Confirmed", "true")], key);

        Assert.Equal(HttpStatusCode.UnprocessableEntity, status);
        Assert.Contains($"{OrderDetailModel.AmountLeftLead} {DisplayFormat.Amount(50m)}.", WebUtility.HtmlDecode(html), StringComparison.Ordinal);
    }

    [Fact]
    public async Task ThePanel_OfAnUnpaidOrderTheFirmCancelled_KeepsNoNotShippedHint_T609_P25_KK7()
    {
        (string key, _) = await TestSessions.AdminAsync(_database.Dsn);
        (Guid orderId, _, _) = await TestSessions.OrderAsync(_database.Dsn, null);
        OrderItem item = OrderItem.Create(orderId, null, null, ProductType.Physical, "Kupa", 1, 89.9m, 20m, 14.98m, DateTimeOffset.UtcNow);
        await using (AppDbContext db = NewContext())
        {
            db.OrderItems.Add(item);
            await db.SaveChangesAsync(Ct);
        }

        await ExecuteAsync($"UPDATE orders SET payment_status = 'Failed', order_status = 'Cancelled' WHERE id = '{orderId}'");
        await using WebApplicationFactory<Program> factory = Open();
        using HttpClient client = ForgeryTokenHandler.CreateClient(factory);

        (HttpStatusCode status, string screen) = await GetAsync(client, Path(new Seeded(orderId, item.Id, Guid.Empty)), key);

        Assert.Equal(HttpStatusCode.OK, status);
        Assert.DoesNotContain(OrderDetailModel.NotShippedItemText, WebUtility.HtmlDecode(screen), StringComparison.Ordinal);
    }

    [Fact]
    public async Task ThePanel_WritesTheDeliveryTelephoneGrouped_T609_P26_KK9()
    {
        (string key, _) = await TestSessions.AdminAsync(_database.Dsn);
        Seeded seeded = await SeedPaidAsync(PaymentMethod.BankTransfer, withIban: true, withCancellation: false);
        await ExecuteAsync(
            "UPDATE orders SET shipping_recipient_name = 'Ayşe Yılmaz', shipping_phone = '5325551122', shipping_province_id = billing_province_id, shipping_district = 'Kadıköy', "
            + $"shipping_address_line = 'Gül Sokak 1' WHERE id = '{seeded.OrderId}'");
        await using WebApplicationFactory<Program> factory = Open();
        using HttpClient client = ForgeryTokenHandler.CreateClient(factory);

        (HttpStatusCode status, string screen) = await GetAsync(client, Path(seeded), key);

        Assert.Equal(HttpStatusCode.OK, status);
        Assert.Contains("Ayşe Yılmaz · 0532 555 11 22 · Gül Sokak 1", WebUtility.HtmlDecode(screen), StringComparison.Ordinal);
    }

    /// <summary>
    /// The demo's order of step 39 in small: a paid transfer order Hazırlanıyor with two physical units and an open service item (its period running), its promise frozen and its
    /// payment approved; the physical units terminated for the late delivery before any shipment.
    /// </summary>
    private async Task<Seeded> SeedTerminatedMixedAsync()
    {
        Seeded seeded = await SeedPaidAsync(PaymentMethod.BankTransfer, withIban: true, withCancellation: false);
        DateTimeOffset now = DateTimeOffset.UtcNow;
        await using (AppDbContext db = NewContext())
        {
            OrderItem service = OrderItem.Create(seeded.OrderId, null, null, ProductType.Service, "Atölye dersi", 1, 40m, 20m, 6.67m, now);
            service.FulfilmentPeriod = 30;
            db.OrderItems.Add(service);
            db.LateDeliveryTerminations.Add(LateDeliveryTermination.ByBuyer(seeded.ItemId, 2, DateOnly.FromDateTime(now.UtcDateTime), new ItemAmounts(100m, 0m, 16.67m), null, now));
            db.TransitionRecords.Add(TransitionRecord.Create(seeded.OrderId, TransitionCode.O1, ActorKind.System, null, null, null, null, null, null, null, now.AddDays(-1)));
            await db.SaveChangesAsync(Ct);
        }

        await ExecuteAsync($"UPDATE orders SET shipping_period = 2 WHERE id = '{seeded.OrderId}'");
        return seeded;
    }
}
