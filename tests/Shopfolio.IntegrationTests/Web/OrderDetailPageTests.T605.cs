using System.Globalization;
using System.Net;

using Microsoft.AspNetCore.Mvc.Testing;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Storage;

using Npgsql;

using Shopfolio.Infrastructure;
using Shopfolio.Modules.AfterSales;
using Shopfolio.Modules.AfterSales.Contracts;
using Shopfolio.Modules.Catalog.Contracts;
using Shopfolio.Modules.Ordering;
using Shopfolio.Modules.Payment;
using Shopfolio.Modules.Payment.Contracts;
using Shopfolio.Pages.Components;
using Shopfolio.Pages.Panel;

namespace Shopfolio.IntegrationTests.Web;

/// <summary>
/// T605 P0-1 (DEMO_E2E_F6 steps 42, 58; 06 4.33; 02 7.4.1; K-1078): one withdrawn unit owes one refund - the panel's lines and ProcessRefund give no second one, the database refuses a
/// second refund row beyond the withdrawn units, and a refund that would pass the paid total is refused.
/// </summary>
public sealed partial class OrderDetailPageTests
{
    [Fact]
    public async Task ProcessRefund_TheDemosPageDeclarationOnTheDeliveryDay_OwesAtItsReceiptOnly_AfterTheCustomersIban_TheSecondIsRefused422_P01_KK1()
    {
        (string key, Guid adminId) = await TestSessions.AdminAsync(_database.Dsn);
        Seeded seeded = await SeedPaidAsync(PaymentMethod.BankTransfer, withIban: true, withdrawal: true);
        DateTimeOffset now = DateTimeOffset.UtcNow;
        DateOnly today = DateOnly.FromDateTime(now.UtcDateTime);

        // The demo's order (steps 38, 42, 58): the customer declared on the page on the delivery day, after the mark - after the delivery (06 4.31) -, and the goods came back.
        await ExecuteAsync($"UPDATE order_items SET delivery_marked_at = now() - interval '1 hour', delivery_date = '{today:yyyy-MM-dd}' WHERE id = '{seeded.ItemId}'");
        Return receipt = Return.ForWithdrawal(seeded.ItemId, seeded.CauseId, 1, today, adminId, "Yönetici", now.AddMinutes(1));
        await using (AppDbContext db = NewContext())
        {
            db.Returns.Add(receipt);
            await db.SaveChangesAsync(Ct);
        }

        await using WebApplicationFactory<Program> factory = Open();
        using HttpClient client = ForgeryTokenHandler.CreateClient(factory);
        (_, string screen) = await GetAsync(client, Path(seeded), key);

        // One line: the receipt's; the declaration owes nothing after the delivery.
        Assert.Contains($"id=\"geri-odeme-{receipt.Id:D}\"", screen, StringComparison.Ordinal);
        Assert.DoesNotContain($"id=\"geri-odeme-{seeded.CauseId:D}\"", screen, StringComparison.Ordinal);

        (HttpStatusCode done, _) = await PostForLocationAsync(
            client, Path(seeded, "ProcessRefund"), [("Input.ReturnId", receipt.Id.ToString("D")), ("Input.Version", "1"), ("Input.Confirmed", "true"), ("Input.ShownIban", ValidRefundIban)], key);
        Assert.Equal(HttpStatusCode.SeeOther, done);

        // Step 58: the customer then enters an IBAN for the item (a fulfilled request); the second processing of the same withdrawn unit is the rule's 422 - a record of the order that owes nothing.
        await using (AppDbContext db = NewContext())
        {
            RefundIban entered = RefundIban.Create(seeded.OrderId, "TR320010009999901234567890", now.AddMinutes(2));
            RefundIbanRequest request = RefundIbanRequest.ForItem(seeded.ItemId, RefundIbanRequestReason.AdminRequest, null, adminId, "Yönetici", now.AddMinutes(2));
            request.FulfilledAt = now.AddMinutes(3);
            request.RefundIbanId = entered.Id;
            db.RefundIbans.Add(entered);
            db.RefundIbanRequests.Add(request);
            await db.SaveChangesAsync(Ct);
        }

        int version;
        await using (AppDbContext db = NewContext())
        {
            version = (await db.Orders.AsNoTracking().SingleAsync(o => o.Id == seeded.OrderId, Ct)).Version;
        }

        (HttpStatusCode second, _) = await PostAsync(
            client, Path(seeded, "ProcessRefund"), [("Input.WithdrawalId", seeded.CauseId.ToString("D")), ("Input.Version", version.ToString(CultureInfo.InvariantCulture)), ("Input.Confirmed", "true")], key);
        (HttpStatusCode stranger, _) = await PostAsync(
            client, Path(seeded, "ProcessRefund"), [("Input.WithdrawalId", Guid.NewGuid().ToString("D")), ("Input.Version", version.ToString(CultureInfo.InvariantCulture)), ("Input.Confirmed", "true")], key);
        (_, string after) = await GetAsync(client, Path(seeded), key);

        Assert.Equal(HttpStatusCode.UnprocessableEntity, second);
        Assert.Equal(HttpStatusCode.NotFound, stranger);
        Assert.DoesNotContain($"id=\"geri-odeme-{seeded.CauseId:D}\"", after, StringComparison.Ordinal);
        await using AppDbContext check = NewContext();
        Refund only = await check.Refunds.AsNoTracking().SingleAsync(r => r.OrderId == seeded.OrderId, Ct);
        Assert.Equal((seeded.CauseId, (Guid?)receipt.Id, 1), (only.WithdrawalId!.Value, only.ReturnId, only.Quantity!.Value));

        // Nothing asks the customer for a second IBAN: no request of the item is open.
        Assert.False(await check.RefundIbanRequests.AnyAsync(r => r.OrderItemId == seeded.ItemId && r.FulfilledAt == null && r.ClosedAt == null, Ct));
    }

    [Fact]
    public async Task ProcessRefund_AWithdrawalTheFirmSaysCameBeforeTheDeliveryOfItsDay_AndItsReceipt_OweOneRefund_TheReceiptsSecondIs422_P01()
    {
        (string key, Guid adminId) = await TestSessions.AdminAsync(_database.Dsn);
        Seeded seeded = await SeedPaidAsync(PaymentMethod.BankTransfer, withIban: true, withdrawal: true);
        DateTimeOffset now = DateTimeOffset.UtcNow;
        DateOnly today = DateOnly.FromDateTime(now.UtcDateTime);

        // Delivered on the declaration's day; the firm's answer (K-608) says the delivery came after the declaration - a withdrawal before the delivery, owed at its declaration.
        await ExecuteAsync($"UPDATE order_items SET delivery_marked_at = now(), delivery_date = '{today:yyyy-MM-dd}' WHERE id = '{seeded.ItemId}'");
        await ExecuteAsync($"UPDATE withdrawals SET is_delivered_before_declaration = false WHERE id = '{seeded.CauseId}'");
        Return receipt = Return.ForWithdrawal(seeded.ItemId, seeded.CauseId, 1, today, adminId, "Yönetici", now.AddMinutes(1));
        await using (AppDbContext db = NewContext())
        {
            db.Returns.Add(receipt);
            await db.SaveChangesAsync(Ct);
        }

        await using WebApplicationFactory<Program> factory = Open();
        using HttpClient client = ForgeryTokenHandler.CreateClient(factory);
        (_, string screen) = await GetAsync(client, Path(seeded), key);

        Assert.Contains($"id=\"geri-odeme-{seeded.CauseId:D}\"", screen, StringComparison.Ordinal);
        Assert.DoesNotContain($"id=\"geri-odeme-{receipt.Id:D}\"", screen, StringComparison.Ordinal);

        (HttpStatusCode done, _) = await PostForLocationAsync(
            client, Path(seeded, "ProcessRefund"), [("Input.WithdrawalId", seeded.CauseId.ToString("D")), ("Input.Version", "1"), ("Input.Confirmed", "true"), ("Input.ShownIban", ValidRefundIban)], key);
        Assert.Equal(HttpStatusCode.SeeOther, done);

        int version;
        await using (AppDbContext db = NewContext())
        {
            version = (await db.Orders.AsNoTracking().SingleAsync(o => o.Id == seeded.OrderId, Ct)).Version;
        }

        (HttpStatusCode second, _) = await PostAsync(
            client, Path(seeded, "ProcessRefund"), [("Input.ReturnId", receipt.Id.ToString("D")), ("Input.Version", version.ToString(CultureInfo.InvariantCulture)), ("Input.Confirmed", "true")], key);
        (_, string after) = await GetAsync(client, Path(seeded), key);

        Assert.Equal(HttpStatusCode.UnprocessableEntity, second);
        Assert.DoesNotContain($"id=\"geri-odeme-{receipt.Id:D}\"", after, StringComparison.Ordinal);
        await using AppDbContext check = NewContext();
        Refund only = await check.Refunds.AsNoTracking().SingleAsync(r => r.OrderId == seeded.OrderId, Ct);
        Assert.Equal((seeded.CauseId, (Guid?)null, 1), (only.WithdrawalId!.Value, only.ReturnId, only.Quantity!.Value));
    }

    [Fact]
    public async Task ProcessRefund_AWithdrawalAfterTheDelivery_OwesAtItsReceiptOnly_P01()
    {
        (string key, Guid adminId) = await TestSessions.AdminAsync(_database.Dsn);
        Seeded seeded = await SeedPaidAsync(PaymentMethod.BankTransfer, withIban: true, withdrawal: true);
        DateTimeOffset now = DateTimeOffset.UtcNow;
        DateOnly today = DateOnly.FromDateTime(now.UtcDateTime);
        await ExecuteAsync($"UPDATE order_items SET delivery_marked_at = now(), delivery_date = '{today.AddDays(-1):yyyy-MM-dd}' WHERE id = '{seeded.ItemId}'");
        Return receipt = Return.ForWithdrawal(seeded.ItemId, seeded.CauseId, 1, today, adminId, "Yönetici", now.AddMinutes(1));
        await using (AppDbContext db = NewContext())
        {
            db.Returns.Add(receipt);
            await db.SaveChangesAsync(Ct);
        }

        await using WebApplicationFactory<Program> factory = Open();
        using HttpClient client = ForgeryTokenHandler.CreateClient(factory);
        (_, string screen) = await GetAsync(client, Path(seeded), key);

        Assert.Contains($"id=\"geri-odeme-{receipt.Id:D}\"", screen, StringComparison.Ordinal);
        Assert.DoesNotContain($"id=\"geri-odeme-{seeded.CauseId:D}\"", screen, StringComparison.Ordinal);
    }

    [Fact]
    public async Task ARefundRowBeyondTheWithdrawnUnits_IsRefusedByTheDatabase_P01()
    {
        (_, Guid adminId) = await TestSessions.AdminAsync(_database.Dsn);
        Seeded seeded = await SeedPaidAsync(PaymentMethod.BankTransfer, withIban: false, withdrawal: true);
        DateTimeOffset now = DateTimeOffset.UtcNow;
        Return receipt = Return.ForWithdrawal(seeded.ItemId, seeded.CauseId, 1, DateOnly.FromDateTime(now.UtcDateTime), adminId, "Yönetici", now);
        await using (AppDbContext db = NewContext())
        {
            db.Returns.Add(receipt);
            db.Refunds.Add(WithdrawalRefund(seeded, adminId, null, now));
            await db.SaveChangesAsync(Ct);
        }

        await using AppDbContext second = NewContext();
        second.Refunds.Add(WithdrawalRefund(seeded, adminId, receipt.Id, now));
        DbUpdateException refused = await Assert.ThrowsAsync<DbUpdateException>(() => second.SaveChangesAsync(Ct));

        PostgresException database = Assert.IsType<PostgresException>(refused.InnerException);
        Assert.Equal((PostgresErrorCodes.CheckViolation, "refunds_withdrawal_quantity"), (database.SqlState, database.ConstraintName));
    }

    /// <summary>
    /// D-1900 (T605 validation round 1, K1): the rule holds for two open transactions that skip the order's lock - each writes one refund of the same withdrawn unit. The trigger
    /// locks the withdrawal's row before it sums, so the second waits for the first, sees its row once it commits and is refused; without the lock both committed (2 units of 1).
    /// </summary>
    [Fact]
    public async Task TwoOpenTransactions_EachWritingARefundOfTheSameWithdrawnUnit_TheSecondWaitsAndIsRefused_D1900()
    {
        (_, Guid adminId) = await TestSessions.AdminAsync(_database.Dsn);
        Seeded seeded = await SeedPaidAsync(PaymentMethod.BankTransfer, withIban: false, withdrawal: true);
        DateTimeOffset now = DateTimeOffset.UtcNow;
        Return receipt = Return.ForWithdrawal(seeded.ItemId, seeded.CauseId, 1, DateOnly.FromDateTime(now.UtcDateTime), adminId, "Yönetici", now);
        await using (AppDbContext db = NewContext())
        {
            db.Returns.Add(receipt);
            await db.SaveChangesAsync(Ct);
        }

        await using AppDbContext first = NewContext();
        await using AppDbContext second = NewContext();
        await using IDbContextTransaction firstTransaction = await first.Database.BeginTransactionAsync(Ct);
        await using IDbContextTransaction secondTransaction = await second.Database.BeginTransactionAsync(Ct);
        first.Refunds.Add(WithdrawalRefund(seeded, adminId, null, now));
        await first.SaveChangesAsync(Ct);

        // The second insert's trigger waits on the withdrawal's row the first transaction holds; it goes on only when the first commits.
        second.Refunds.Add(WithdrawalRefund(seeded, adminId, receipt.Id, now));
        Task secondWrite = second.SaveChangesAsync(Ct);
        await Task.WhenAny(secondWrite, Task.Delay(TimeSpan.FromSeconds(1), Ct));
        await firstTransaction.CommitAsync(Ct);

        DbUpdateException refused = await Assert.ThrowsAsync<DbUpdateException>(() => secondWrite);
        PostgresException database = Assert.IsType<PostgresException>(refused.InnerException);
        Assert.Equal((PostgresErrorCodes.CheckViolation, "refunds_withdrawal_quantity"), (database.SqlState, database.ConstraintName));
        await secondTransaction.RollbackAsync(Ct);

        await using AppDbContext check = NewContext();
        Assert.Equal(1, await check.Refunds.AsNoTracking().CountAsync(r => r.WithdrawalId == seeded.CauseId, Ct));
    }

    [Fact]
    public async Task ProcessRefund_ARefundThatWouldPassThePaidTotal_Is422_AndWritesNothing_P01()
    {
        (string key, Guid adminId) = await TestSessions.AdminAsync(_database.Dsn);
        Seeded seeded = await SeedPaidAsync(PaymentMethod.BankTransfer, withIban: true, withdrawal: true);
        DateTimeOffset now = DateTimeOffset.UtcNow;
        await using (AppDbContext db = NewContext())
        {
            // An earlier amount based refund left 10 of the paid total; the withdrawal's 50 would pass it (02 7.4.1; K-1078).
            decimal total = (await db.Orders.AsNoTracking().SingleAsync(o => o.Id == seeded.OrderId, Ct)).Total;
            Refund earlier = Refund.ByAdmin(seeded.OrderId, RefundType.AmountBased, PaymentMethod.BankTransfer, total - 10m, adminId, "Yönetici", now);
            earlier.SentAt = now;
            db.Refunds.Add(earlier);
            await db.SaveChangesAsync(Ct);
        }

        await using WebApplicationFactory<Program> factory = Open();
        using HttpClient client = ForgeryTokenHandler.CreateClient(factory);
        (HttpStatusCode refused, _) = await PostAsync(
            client, Path(seeded, "ProcessRefund"), [("Input.WithdrawalId", seeded.CauseId.ToString("D")), ("Input.Version", "1"), ("Input.Confirmed", "true"), ("Input.ShownIban", ValidRefundIban)], key);

        Assert.Equal(HttpStatusCode.UnprocessableEntity, refused);
        await using AppDbContext check = NewContext();
        Assert.Equal(1, await check.Refunds.CountAsync(r => r.OrderId == seeded.OrderId, Ct));
    }

    [Fact]
    public async Task ThePanel_OfAnOrderThatClosedWithoutShipping_OffersNoReturnReceiptNorCarrierCorrection_AndDoesNotSayDelivered_P211_KK6()
    {
        (string key, _) = await TestSessions.AdminAsync(_database.Dsn);
        Seeded seeded = await SeedPaidAsync(PaymentMethod.BankTransfer, withIban: true, withCancellation: false);
        DateTimeOffset now = DateTimeOffset.UtcNow;

        // DEMO_E2E_F6 step 37: the physical item terminated for the late delivery before it shipped, the digital item delivered with the payment - S10 closed the order to Teslim edildi.
        await using (AppDbContext db = NewContext())
        {
            OrderItem digital = OrderItem.Create(seeded.OrderId, null, null, ProductType.Digital, "E-kitap", 1, 40m, 20m, 6.67m, now);
            digital.DownloadAllowance = 3;
            digital.DeliveryMarkedAt = now;
            digital.DeliveryDate = DateOnly.FromDateTime(now.UtcDateTime);
            db.OrderItems.Add(digital);
            db.LateDeliveryTerminations.Add(LateDeliveryTermination.ByBuyer(seeded.ItemId, 2, DateOnly.FromDateTime(now.UtcDateTime), new ItemAmounts(100m, 0m, 16.67m), null, now));
            await db.SaveChangesAsync(Ct);
        }

        await ExecuteAsync($"UPDATE orders SET order_status = 'Delivered' WHERE id = '{seeded.OrderId}'");

        await using WebApplicationFactory<Program> factory = Open();
        using HttpClient client = ForgeryTokenHandler.CreateClient(factory);
        (HttpStatusCode status, string screen) = await GetAsync(client, Path(seeded), key);

        Assert.Equal(HttpStatusCode.OK, status);
        Assert.DoesNotContain(OrderDetailModel.ReceiveReturnLabel, screen, StringComparison.Ordinal);
        Assert.DoesNotContain(OrderDetailModel.CarrierFormId, screen, StringComparison.Ordinal);
        Assert.Contains(StatusBadges.ClosedWithoutShipping.Text, WebUtility.HtmlDecode(screen), StringComparison.Ordinal);
    }

    private static Refund WithdrawalRefund(Seeded seeded, Guid adminId, Guid? receiptId, DateTimeOffset now)
    {
        Refund refund = Refund.ByAdmin(seeded.OrderId, RefundType.Withdrawal, PaymentMethod.BankTransfer, 50m, adminId, "Yönetici", now);
        refund.WithdrawalId = seeded.CauseId;
        refund.ReturnId = receiptId;
        refund.OrderItemId = seeded.ItemId;
        refund.Quantity = 1;
        refund.SentAt = now;
        return refund;
    }
}
