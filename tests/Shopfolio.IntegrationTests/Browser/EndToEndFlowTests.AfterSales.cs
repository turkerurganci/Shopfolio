using System.Text.RegularExpressions;

using Microsoft.Playwright;

using Shopfolio.Pages.Panel;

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
        // Step 35: the owner's internal note, then the shipping with a tracking number that is not one ("abc", P2-6: refused in words, no mail with a link), then the right one.
        await GoToAsync(run.App, run.Page, orderPath);
        await p.Locator("#internal-note-text").FillAsync("Müşteri kapıda teslim istedi.");
        string noteErrors = await SaveAsync(run, "#internal-note-form", "button[type=submit]");
        string noteSaved = await DataRecord.ScalarAsync(run.App.Dsn, "SELECT count(*)::text FROM internal_notes WHERE order_id = @id", ("id", Guid.Parse(orderId)));
        await ObserveAsync("E2E-35", run.Path, run.Engine, run.Page, "iç not yazılır", "iç not kaydedilir", $"not satırı {noteSaved}; sayfa uyarısı [{noteErrors}]", noteSaved == "1");
        await GoToAsync(run.App, run.Page, orderPath);
        await p.Locator("#ship-other-carrier").FillAsync("Yerel Kurye");
        long mailsBeforeAbc = await DataRecord.CountAsync(run.App.Dsn, "SELECT count(*) FROM dispatch_records WHERE order_id = @id", ("id", Guid.Parse(orderId)));
        await p.Locator("#ship-tracking").FillAsync("abc");
        string trackingRefused = await SaveAsync(run, "#mark-shipped-form", "button[type=submit]");
        string stateAfterAbc = await DataRecord.ScalarAsync(run.App.Dsn, "SELECT order_status FROM orders WHERE id = @id", ("id", Guid.Parse(orderId)));
        long linkMails = await DataRecord.CountAsync(run.App.Dsn, "SELECT count(*) FROM dispatch_records WHERE order_id = @id", ("id", Guid.Parse(orderId))) - mailsBeforeAbc;
        await ObserveAsync("E2E-35", run.Path, run.Engine, run.Page, "kargoya ver, takip numarası \"abc\" (P2-6)", "takip numarası reddedilir (hata cümlesi yazılır); sipariş kargolanmaz; müşteriye bağlantı gitmez", $"hata [{trackingRefused}]; sipariş durumu {stateAfterAbc}; müşteri bildirimi {linkMails}", trackingRefused.Contains(OrderDetailModel.TrackingNumberInvalidText, StringComparison.Ordinal) && !stateAfterAbc.Contains("Shipped", StringComparison.Ordinal) && linkMails == 0);
        await GoToAsync(run.App, run.Page, orderPath);
        await p.Locator("#ship-other-carrier").FillAsync("Yerel Kurye");
        await p.Locator("#ship-tracking").FillAsync("TRK123456");
        string shipErrors = await SaveAsync(run, "#mark-shipped-form", "button[type=submit]");
        await GoToAsync(run.App, run.Page, orderPath);
        await p.Locator("#delivery-date").FillAsync(BrowserSeed.TurkeyToday.AddDays(3).ToString("yyyy-MM-dd", System.Globalization.CultureInfo.InvariantCulture));
        string futureRefused = await SaveAsync(run, "#mark-delivered-form", "button[type=submit]");
        string stateAfterFuture = await DataRecord.ScalarAsync(run.App.Dsn, "SELECT order_status FROM orders WHERE id = @id", ("id", Guid.Parse(orderId)));
        await ObserveAsync("E2E-35", run.Path, run.Engine, run.Page, "ileri tarihli teslim", "\"Teslim tarihi ileri bir tarih olamaz.\" hatası; sipariş teslim edilmiş olmaz", $"hata [{futureRefused}]; sipariş durumu {stateAfterFuture}", futureRefused.Contains(OrderDetailModel.DeliveryDateFutureText, StringComparison.Ordinal) && !stateAfterFuture.Contains("Delivered", StringComparison.Ordinal));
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

    /// <summary>
    /// Step 58, the demo's own path (P0-1): the owner records the withdrawal on the panel with no IBAN, takes the goods in, the customer is asked for the IBAN and types it on his order page, and the owner processes
    /// the refund. The demo showed two refunds for the one unit here ("2 x 224,91 TL", both of type Withdrawal): one tied to the declaration, one to the receipt.
    /// </summary>
    private async Task IbanRequestRefundAsync(FlowRun run)
    {
        IPage owner = P(run);
        const string email = "iban.iste@example.com";
        string today = BrowserSeed.TurkeyToday.ToString("yyyy-MM-dd", System.Globalization.CultureInfo.InvariantCulture);
        await using IBrowserContext context = await run.App.ContextAsync(run.Engine, run.Path);
        WatchedPage buyer = await NewPageAsync(context);
        FlowRun v = run with { Page = buyer };
        IPage p = P(v);
        (string number, string orderId) = await PlaceOrderOfAsync(v, email, "Iban Alıcı", ("Kupa", "1"));
        await OwnerMarksPaidAsync(run, orderId);
        await OwnerShipsAndDeliversAsync(run, orderId);
        Guid id = Guid.Parse(orderId);
        string orderPath = "/panel/siparisler/" + orderId;

        await GoToAsync(run.App, run.Page, orderPath);
        await owner.Locator("#record-withdrawal-form input[name$='OrderItemId']").First.CheckAsync();
        await owner.Locator("#record-withdrawal-form input[name$='Quantity']").First.FillAsync("1");
        await owner.Locator("#withdrawal-date").FillAsync(today);
        await owner.Locator("#record-withdrawal-form input[name='Input.IsFromContactEmail']").CheckAsync();
        string declareErrors = await SaveAsync(run, "#record-withdrawal-form", "button[type=submit]");
        ILocator deliveryOrder = owner.Locator("#record-withdrawal-form input[name='Input.IsDeliveredBeforeDeclaration'][value='true']");
        if (await deliveryOrder.CountAsync() > 0)
        {
            await deliveryOrder.CheckAsync();
            declareErrors = await SaveAsync(run, "#record-withdrawal-form", "button[type=submit]");
        }

        await GoToAsync(run.App, run.Page, orderPath);
        if (await owner.Locator("[id^='arrival-date-']").CountAsync() > 0)
        {
            await owner.Locator("[id^='arrival-date-']").First.FillAsync(today);
            await SaveAsync(run, "form[id^='receive-return-form-']", "button[type=submit]:not([formaction])");
        }

        long waitingLines = await owner.Locator(".order-detail__refund").CountAsync();
        long waitingButtons = await owner.Locator("form[action*='handler=ProcessRefund']").CountAsync();
        long waitingNotes = await owner.Locator(".order-detail__iban-awaited").CountAsync();
        await ObserveAsync("E2E-58", run.Path, run.Engine, run.Page, "cayma IBAN'sız yazılır, iade malı alınır: IBAN beklenir (P0-1, adım 58)", "panelde bu birim için tek bekleyen geri ödeme satırı vardır, işleme düğmesi yoktur, \"Müşterinin IBAN'ı bekleniyor\" yazar", $"geri ödeme satırı {waitingLines}; işleme düğmesi {waitingButtons}; IBAN bekleniyor notu {waitingNotes}; hata [{declareErrors}]", waitingLines == 1 && waitingButtons == 0 && waitingNotes == 1);

        string access = await OpenByTrackingAsync(v, number, email);
        string asked = Flat(await p.Locator("form.order-iban").First.InnerTextAsync());
        await p.Locator("form.order-iban [name=Iban]").First.FillAsync(TestIban);
        string ibanErrors = await SaveAsync(v, "form.order-iban", "button[type=submit]");
        _ = access;

        await GoToAsync(run.App, run.Page, orderPath);
        long typedLines = await owner.Locator(".order-detail__refund").CountAsync();
        long typedButtons = await owner.Locator("form[action*='handler=ProcessRefund']").CountAsync();
        string processErrors = typedButtons == 1 ? await SaveAsync(run, "form[action*='handler=ProcessRefund']", "button[type=submit]") : "işleme düğmesi yok";
        long total = await DataRecord.CountAsync(run.App.Dsn, "SELECT count(*) FROM refunds WHERE order_id = @id AND voided_at IS NULL", ("id", id));
        long sent = await DataRecord.CountAsync(run.App.Dsn, "SELECT count(*) FROM refunds WHERE order_id = @id AND voided_at IS NULL AND sent_at IS NOT NULL", ("id", id));
        await GoToAsync(run.App, run.Page, orderPath);
        long left = await owner.Locator("form[action*='handler=ProcessRefund']").CountAsync() + await owner.Locator(".order-detail__iban-awaited").CountAsync();
        await ObserveAsync("E2E-58", run.Path, run.Engine, run.Page, "müşteri IBAN girer, panel işler: tek geri ödeme (P0-1, adım 58)", "müşteri sayfası \"Bu ürünün geri ödemesi için IBAN'ınızı girin\" der; IBAN girilince panelde tek satır ve tek işleme düğmesi çıkar; işlenince toplam bir geri ödeme, bekleyen satır yok", $"müşteri sorusu [{asked[..Math.Min(120, asked.Length)]}]; IBAN hatası [{ibanErrors}]; satır {typedLines}; düğme {typedButtons}; işleme hatası [{processErrors}]; toplam {total}; gönderilmiş {sent}; kalan bekleyen {left}", asked.Contains("Bu ürünün geri ödemesi için IBAN'ınızı girin", StringComparison.Ordinal) && ibanErrors.Length == 0 && typedLines == 1 && typedButtons == 1 && total == 1 && sent == 1 && left == 0);
    }
}
