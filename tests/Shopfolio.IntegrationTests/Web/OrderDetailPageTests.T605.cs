using System.Globalization;
using System.Net;

using Microsoft.AspNetCore.Mvc.Testing;
using Microsoft.EntityFrameworkCore;

using Npgsql;

using Shopfolio.Infrastructure;
using Shopfolio.Modules.AfterSales;
using Shopfolio.Modules.Payment;
using Shopfolio.Modules.Payment.Contracts;

namespace Shopfolio.IntegrationTests.Web;

/// <summary>
/// T605 P0-1 (DEMO_E2E_F6 steps 42, 58; 06 4.33; 02 7.4.1; K-1078): one withdrawn unit owes one refund - the panel's lines and ProcessRefund give no second one, the database refuses a
/// second refund row beyond the withdrawn units, and a refund that would pass the paid total is refused.
/// </summary>
public sealed partial class OrderDetailPageTests
{
    [Fact]
    public async Task ProcessRefund_AWithdrawalDeclaredOnTheDeliveryDayAndItsReceipt_OweOneRefund_TheReceiptsSecondIsRefused_P01()
    {
        (string key, Guid adminId) = await TestSessions.AdminAsync(_database.Dsn);
        Seeded seeded = await SeedPaidAsync(PaymentMethod.BankTransfer, withIban: true, withdrawal: true);
        DateTimeOffset now = DateTimeOffset.UtcNow;
        DateOnly today = DateOnly.FromDateTime(now.UtcDateTime);

        // The demo's order (step 42): delivered on the day the customer declared - the customer's declaration counts the delivery day as before it - and the goods came back.
        await ExecuteAsync($"UPDATE order_items SET delivery_marked_at = now(), delivery_date = '{today:yyyy-MM-dd}' WHERE id = '{seeded.ItemId}'");
        Return receipt = Return.ForWithdrawal(seeded.ItemId, seeded.CauseId, 1, today, adminId, "Yönetici", now.AddMinutes(1));
        await using (AppDbContext db = NewContext())
        {
            db.Returns.Add(receipt);
            await db.SaveChangesAsync(Ct);
        }

        await using WebApplicationFactory<Program> factory = Open();
        using HttpClient client = ForgeryTokenHandler.CreateClient(factory);
        (_, string screen) = await GetAsync(client, Path(seeded), key);

        Assert.Contains($"name=\"Input.WithdrawalId\" value=\"{seeded.CauseId:D}\"", screen, StringComparison.Ordinal);
        Assert.DoesNotContain($"value=\"{receipt.Id:D}\"", screen, StringComparison.Ordinal);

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

        Assert.NotEqual(HttpStatusCode.SeeOther, second);
        Assert.DoesNotContain($"value=\"{receipt.Id:D}\"", after, StringComparison.Ordinal);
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

        Assert.Contains($"name=\"Input.ReturnId\" value=\"{receipt.Id:D}\"", screen, StringComparison.Ordinal);
        Assert.DoesNotContain($"name=\"Input.WithdrawalId\" value=\"{seeded.CauseId:D}\"", screen, StringComparison.Ordinal);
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
