using System.Text.RegularExpressions;

using Microsoft.Playwright;

namespace Shopfolio.IntegrationTests.Browser;

/// <summary>The after-sales steps of the flow (T608 continuation 2A): the order list, the guest's tracking, the owner's work on the order, the withdrawal, the return and the refund.</summary>
public sealed partial class EndToEndFlowTests
{
    private static string Flat(string text) => Regex.Replace(text, @"\s+", " ").Trim();

    /// <summary>
    /// Steps 32, 34, 35, 42, 58: the guest looks his order up (a wrong e-mail first); the owner reads the order list and works the open order - paid, shipped, delivered - then records the withdrawal of
    /// one item and takes the return in; the refund the return makes is one (P0-1: the demo had two pending refunds for the one returned piece), it is processed once, and nothing is left pending (KK5,
    /// the second refund).
    /// </summary>
    private async Task AfterSalesAsync(FlowRun run)
    {
        IPage p = P(run);
        const string guestEmail = "mehmet.misafir@example.com";
        string today = BrowserSeed.TurkeyToday.ToString("yyyy-MM-dd", System.Globalization.CultureInfo.InvariantCulture);
        string orderId = await DataRecord.ScalarAsync(run.App.Dsn, "SELECT id FROM orders WHERE contact_email = @e ORDER BY created_at DESC LIMIT 1", ("e", guestEmail));
        string orderNumber = await DataRecord.ScalarAsync(run.App.Dsn, "SELECT order_number FROM orders WHERE id = @id", ("id", Guid.Parse(orderId)));
        string orderPath = "/panel/siparisler/" + orderId;

        // Step 32 - the guest's tracking: a wrong e-mail is turned away alike, the right one opens the order.
        await GoToAsync(run.App, run.Page, "/siparis-takibi");
        await p.Locator("[name='Input.OrderNumber']").FillAsync(orderNumber);
        await p.Locator("[name='Input.ContactEmail']").FillAsync("baska.kisi@example.com");
        await NavigateAsync(run.Page, () => p.Locator("form.form button.button--primary").First.ClickAsync());
        string notMatched = Flat(await p.Locator("main").InnerTextAsync());
        run.RawNames.AddRange(RawNamesIn(await ErrorTextAsync(run.Page)));
        bool turnedAway = new Uri(p.Url).AbsolutePath == "/siparis-takibi";
        await p.Locator("[name='Input.OrderNumber']").FillAsync(orderNumber);
        await p.Locator("[name='Input.ContactEmail']").FillAsync(guestEmail);
        await NavigateAsync(run.Page, () => p.Locator("form.form button.button--primary").First.ClickAsync());
        string found = Flat(await p.Locator("main").InnerTextAsync());
        await ObserveAsync("E2E-32", run.Path, run.Engine, run.Page, "misafir sipariş takibi: yanlış e-posta, sonra doğrusu", "yanlış e-posta siparişi açmaz, anlaşılır bir ileti verir; doğru e-posta siparişi gösterir", $"yanlış e-postadan sonra adres takip sayfası {turnedAway}; doğrudan sonra adres {new Uri(p.Url).AbsolutePath}; sipariş numarası görünür {found.Contains(orderNumber, StringComparison.Ordinal)}", turnedAway && found.Contains(orderNumber, StringComparison.Ordinal) && notMatched.Length > 0);

        // Step 34 - the owner's order list.
        await GoToAsync(run.App, run.Page, "/panel/siparisler");
        string list = Flat(await p.Locator("main").InnerTextAsync());
        await ObserveAsync("E2E-34", run.Path, run.Engine, run.Page, "panel sipariş listesi", "iki misafir siparişi listede; ham alan adı yok", $"liste metni {list.Length} karakter; sipariş numarası görünür {list.Contains(orderNumber, StringComparison.Ordinal)}; ham ad {string.Join(",", RawNamesIn(list))}", list.Contains(orderNumber, StringComparison.Ordinal) && RawNamesIn(list).Count == 0);

        await GoToAsync(run.App, run.Page, orderPath);
        string paidErrors = await SaveAsync(run, "#mark-paid-form", "button[type=submit]");
        await GoToAsync(run.App, run.Page, orderPath);
        await p.Locator("#ship-other-carrier").FillAsync("Yerel Kurye");
        await p.Locator("#ship-tracking").FillAsync("TRK123456");
        string shipErrors = await SaveAsync(run, "#mark-shipped-form", "button[type=submit]");
        await GoToAsync(run.App, run.Page, orderPath);
        await p.Locator("#delivery-date").FillAsync(today);
        string deliverErrors = await SaveAsync(run, "#mark-delivered-form", "button[type=submit]");
        string state = await DataRecord.RowAsync(run.App.Dsn, "SELECT order_status, payment_status FROM orders WHERE id = @id", ("id", Guid.Parse(orderId)));
        await ObserveAsync("E2E-35", run.Path, run.Engine, run.Page, "ödendi, kargoya verildi, teslim edildi", "sipariş teslim edilmiş ve ödenmiş görünür; hata yok", $"durum [{state}]; hata [{paidErrors}] [{shipErrors}] [{deliverErrors}]", state.Contains("Delivered", StringComparison.Ordinal) && state.Contains("Paid", StringComparison.Ordinal));

        // Step 42 - the withdrawal of one item, noted by the owner; the same day as the delivery, so the screen asks which came first and the answer goes with the second sending.
        await GoToAsync(run.App, run.Page, orderPath);
        await p.Locator("#record-withdrawal-form input[name$='OrderItemId']").First.CheckAsync();
        await p.Locator("#record-withdrawal-form input[name$='Quantity']").First.FillAsync("1");
        await p.Locator("#withdrawal-date").FillAsync(today);
        await p.Locator("#record-withdrawal-form input[name='Input.IsFromContactEmail']").CheckAsync();
        await p.Locator("#withdrawal-iban").FillAsync(TestIban);
        string withdrawErrors = await SaveAsync(run, "#record-withdrawal-form", "button[type=submit]");
        ILocator deliveryOrder = p.Locator("#record-withdrawal-form input[name='Input.IsDeliveredBeforeDeclaration'][value='true']");
        if (await deliveryOrder.CountAsync() > 0)
        {
            await deliveryOrder.CheckAsync();
            withdrawErrors = await SaveAsync(run, "#record-withdrawal-form", "button[type=submit]");
        }

        long withdrawals = await DataRecord.CountAsync(run.App.Dsn, "SELECT count(*) FROM withdrawals w JOIN order_items i ON i.id = w.order_item_id WHERE i.order_id = @id", ("id", Guid.Parse(orderId)));
        long refundsAfterWithdrawal = await DataRecord.CountAsync(run.App.Dsn, "SELECT count(*) FROM refunds WHERE order_id = @id", ("id", Guid.Parse(orderId)));
        await ObserveAsync("E2E-42", run.Path, run.Engine, run.Page, "cayma kaydı", "cayma kaydedilir", $"cayma kaydı {withdrawals}; geri ödeme kaydı {refundsAfterWithdrawal}; hata [{withdrawErrors}]", withdrawals == 1);

        await GoToAsync(run.App, run.Page, orderPath);
        long forms = await p.Locator("[id^='arrival-date-']").CountAsync();
        if (forms == 0)
        {
            await ObserveAsync("E2E-42", run.Path, run.Engine, run.Page, "iade malı teslim alma formu", "cayma sonrası iade malı formu açılır", $"form yok; sayfa [{Flat(await p.Locator("main").InnerTextAsync())[..Math.Min(300, Flat(await p.Locator("main").InnerTextAsync()).Length)]}]", false);
            return;
        }

        await p.Locator("[id^='arrival-date-']").First.FillAsync(today);
        string receiveErrors = await SaveAsync(run, "form[id^='receive-return-form-']", "button[type=submit]:not([formaction])");
        Guid id = Guid.Parse(orderId);
        long lines = await p.Locator(".order-detail__refund").CountAsync();
        long offered = await p.Locator("form[action*='handler=ProcessRefund']").CountAsync();
        long recordsBefore = await DataRecord.CountAsync(run.App.Dsn, "SELECT count(*) FROM refunds WHERE order_id = @id AND voided_at IS NULL", ("id", id));
        await ObserveAsync("E2E-42", run.Path, run.Engine, run.Page, "iade malı teslim alınır (P0-1, KK5)", "panelde bu iade için tek bir bekleyen geri ödeme satırı vardır (aynı adet için ikinci kayıt yok), tek işleme düğmesi", $"geri ödeme satırı {lines}; işleme düğmesi {offered}; kayıtlı geri ödeme {recordsBefore}; hata [{receiveErrors}]", lines == 1 && offered == 1 && recordsBefore == 0);

        // Step 58 - the refund is processed once; a second press of the same button (a page opened before) is turned away, no second refund is made, none is left on the screen.
        WatchedPage stale = await NewPageAsync(p.Context);
        await GoToAsync(run.App, stale, orderPath);
        string processErrors = await SaveAsync(run, "form[action*='handler=ProcessRefund']", "button[type=submit]");
        await PaceAsync(stale);
        await NavigateAsync(stale, () => stale.Page.Locator("form[action*='handler=ProcessRefund'] button[type=submit]").First.ClickAsync());
        string secondText = Flat(await ErrorTextAsync(stale) + " " + await stale.Page.Locator("main").InnerTextAsync());
        await GoToAsync(run.App, run.Page, orderPath);
        long sent = await DataRecord.CountAsync(run.App.Dsn, "SELECT count(*) FROM refunds WHERE order_id = @id AND voided_at IS NULL AND sent_at IS NOT NULL", ("id", id));
        long total = await DataRecord.CountAsync(run.App.Dsn, "SELECT count(*) FROM refunds WHERE order_id = @id AND voided_at IS NULL", ("id", id));
        long stillOffered = await p.Locator("form[action*='handler=ProcessRefund']").CountAsync();
        long awaitingIban = await p.Locator(".order-detail__iban-awaited").CountAsync();
        await ObserveAsync("E2E-58", run.Path, run.Engine, run.Page, "geri ödeme işlenir, ikinci geri ödeme olmaz (P0-1, KK5)", "bir geri ödeme işlenir; eski sayfadan ikinci basış yeni kayıt açmaz; panelde bekleyen satır yoktur", $"gönderilmiş {sent}; toplam {total}; panelde sunulan {stillOffered}; IBAN bekleyen satır {awaitingIban}; hata [{processErrors}]; eski sayfa [{secondText[..Math.Min(200, secondText.Length)]}]", total == 1 && sent == 1 && stillOffered == 0 && awaitingIban == 0);
    }
}
