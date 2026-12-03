using Microsoft.Playwright;

namespace Shopfolio.IntegrationTests.Browser;

/// <summary>
/// The customer-side after-sales steps of the flow (T608 continuation 4B): the digital download (36), the termination for a late delivery with and without a shipping fee (37, K-1646), the member's
/// withdrawal, defect claim and cancellation of an unpaid order (38-40) and the change of the member's e-mail address with its revert (43, 44). Every order is placed in the storefront, every owner action
/// is made on the panel; the only direct write is the age of the order the late termination needs (the demo did the same, "backdate-order.sql").
/// </summary>
public sealed partial class EndToEndFlowTests
{
    private const string VeliEmail = "veli.uye@example.com";

    private const string VeliNewEmail = "veli.yeni@example.com";

    private const string VeliPassword = "Uzun-Sifre-2026";

    /// <summary>Adds one product to the cart with the quantity the buy form carries (when it has the field).</summary>
    private static async Task AddLineAsync(FlowRun run, string productName, string quantity)
    {
        IPage p = P(run);
        string slug = await DataRecord.ScalarAsync(run.App.Dsn, "SELECT slug FROM products WHERE name = @n", ("n", productName));
        await GoToAsync(run.App, run.Page, "/urun/" + slug);
        ILocator box = p.Locator("form.buy-form input[name=Quantity]");
        if (quantity != "1" && await box.CountAsync() > 0)
        {
            await box.FillAsync(quantity);
        }

        await NavigateAsync(run.Page, () => p.Locator("form.buy-form button[type=submit]").First.ClickAsync());
        run.RawNames.AddRange(RawNamesIn(await ErrorTextAsync(run.Page)));
    }

    /// <summary>The paying step for a guest or a member: only the fields the screen shows are filled, the consents are ticked.</summary>
    private static async Task FillCheckoutOfAnyAsync(FlowRun run, string email, string recipient)
    {
        IPage p = P(run);
        if (await p.Locator("[name=ContactEmail]").CountAsync() > 0)
        {
            await p.Locator("[name=ContactEmail]").FillAsync(email);
        }

        foreach (string prefix in new[] { "Shipping", "Billing" })
        {
            ILocator province = p.Locator($"select[name={prefix}ProvinceId]");
            if (await province.CountAsync() == 0 || !await province.First.IsVisibleAsync())
            {
                continue;
            }

            await PickProvinceAsync(province.First);
            await p.Locator($"[name={prefix}RecipientName]").FillAsync(recipient);
            await p.Locator($"[name={prefix}District]").FillAsync("Çankaya");
            await p.Locator($"[name={prefix}AddressLine]").FillAsync("Kızılay Mah. 2");
            ILocator phone = p.Locator($"[name={prefix}Phone]");
            if (await phone.CountAsync() > 0)
            {
                await phone.FillAsync("5321234567");
            }
        }

        ILocator transfer = p.Locator("#method-banktransfer");
        if (await transfer.CountAsync() > 0 && !await transfer.IsCheckedAsync())
        {
            await transfer.CheckAsync();
        }

        ILocator boxes = p.Locator(".consents input[type=checkbox]");
        for (int i = 0; i < await boxes.CountAsync(); i++)
        {
            await boxes.Nth(i).CheckAsync();
        }
    }

    /// <summary>Places one order from the storefront (the lines are product name and quantity); returns the order number and the id.</summary>
    private static async Task<(string Number, string Id)> PlaceOrderOfAsync(FlowRun v, string email, string recipient, params (string Product, string Quantity)[] lines)
    {
        foreach ((string product, string quantity) in lines)
        {
            await AddLineAsync(v, product, quantity);
        }

        await GoToAsync(v.App, v.Page, "/odeme");
        await FillCheckoutOfAnyAsync(v, email, recipient);
        await ConfirmOrderAsync(v);
        string number = await DataRecord.ScalarAsync(v.App.Dsn, "SELECT order_number FROM orders WHERE contact_email = @e ORDER BY created_at DESC LIMIT 1", ("e", email));
        string id = number.Length == 0 ? string.Empty : await DataRecord.ScalarAsync(v.App.Dsn, "SELECT id FROM orders WHERE order_number = @n", ("n", number));
        return (number, id);
    }

    /// <summary>The owner marks the order paid on the panel.</summary>
    private static async Task OwnerMarksPaidAsync(FlowRun run, string orderId)
    {
        await GoToAsync(run.App, run.Page, "/panel/siparisler/" + orderId);
        await SaveAsync(run, "#mark-paid-form", "button[type=submit]");
    }

    /// <summary>The owner ships (a local courier) and delivers (today) the paid order on the panel.</summary>
    private static async Task OwnerShipsAndDeliversAsync(FlowRun run, string orderId)
    {
        IPage p = P(run);
        string today = BrowserSeed.TurkeyToday.ToString("yyyy-MM-dd", System.Globalization.CultureInfo.InvariantCulture);
        await GoToAsync(run.App, run.Page, "/panel/siparisler/" + orderId);
        await p.Locator("#ship-other-carrier").FillAsync("Yerel Kurye");
        await p.Locator("#ship-tracking").FillAsync("TRK-" + orderId[..6]);
        await SaveAsync(run, "#mark-shipped-form", "button[type=submit]");
        await GoToAsync(run.App, run.Page, "/panel/siparisler/" + orderId);
        await p.Locator("#delivery-date").FillAsync(today);
        await SaveAsync(run, "#mark-delivered-form", "button[type=submit]");
    }

    /// <summary>The guest opens the order by the tracking screen; returns the access path the order page stands on.</summary>
    private static async Task<string> OpenByTrackingAsync(FlowRun v, string number, string email)
    {
        IPage p = P(v);
        await GoToAsync(v.App, v.Page, "/siparis-takibi");
        await p.Locator("[name='Input.OrderNumber']").FillAsync(number);
        await p.Locator("[name='Input.ContactEmail']").FillAsync(email);
        await NavigateAsync(v.Page, () => p.Locator("form.form button.button--primary").First.ClickAsync());
        return new Uri(p.Url).AbsolutePath;
    }

    private async Task CustomerAfterSalesAsync(FlowRun run)
    {
        await DigitalDownloadAsync(run);
        await LateTerminationAsync(run);
        await MemberOperationsAsync(run);
        await IbanRequestRefundAsync(run);
    }

    /// <summary>Step 36: the digital file is uploaded on the panel (the script's chunked upload; the script-free path has no upload, VAL-B112), the product is published and bought, and the paid order's page offers the download.</summary>
    private async Task DigitalDownloadAsync(FlowRun run)
    {
        if (run.Path != ScriptPath.Scripted)
        {
            return;
        }

        IPage owner = P(run);
        const string email = "dijital.alici@example.com";
        string id = await DataRecord.ScalarAsync(run.App.Dsn, "SELECT id FROM products WHERE name = 'Desen Paketi'");
        await GoToAsync(run.App, run.Page, "/panel/urunler/" + id);
        await owner.Locator("#product-file-upload").First.SetInputFilesAsync(new FilePayload { Name = "desen.zip", MimeType = "application/zip", Buffer = new byte[4096] });
        await owner.WaitForFunctionAsync("() => (document.querySelector('#product-file-id')?.value ?? '').length > 0", null, new PageWaitForFunctionOptions { Timeout = 25000 });
        string saveErrors = await SaveAsync(run, "#product-save", "button[type=submit]:not([formaction])");
        string status = await PublishProductAsync(run, id);
        await ObserveAsync("E2E-36", run.Path, run.Engine, run.Page, "dijital ürün: dosya yüklenir, ürün yayına alınır", "dosya yüklenir, kayıt hatasız, ürün yayında", $"yayın durumu {status}; hata [{saveErrors}]", status == "Published" && saveErrors.Length == 0);

        await using IBrowserContext context = await run.App.ContextAsync(run.Engine, run.Path);
        WatchedPage buyer = await NewPageAsync(context);
        FlowRun v = run with { Page = buyer };
        IPage p = P(v);
        (string number, string orderId) = await PlaceOrderOfAsync(v, email, "Dijital Alıcı", ("Desen Paketi", "1"), ("Tabak", "1"));
        await OwnerMarksPaidAsync(run, orderId);
        await OpenByTrackingAsync(v, number, email);
        string before = Flat(await p.Locator(".order-items__downloads-left").First.InnerTextAsync());
        await PaceAsync(v.Page);
        IDownload download = await p.RunAndWaitForDownloadAsync(() => p.Locator(".order-items__download button").First.ClickAsync());
        long size = new FileInfo(await download.PathAsync()).Length;
        await GoToAsync(v.App, v.Page, new Uri(p.Url).AbsolutePath);
        string after = Flat(await p.Locator(".order-items__downloads-left").First.InnerTextAsync());
        await ObserveAsync("E2E-36", v.Path, v.Engine, v.Page, "ödenmiş siparişte dijital kalem: İndir, kalan hak (P2-13)", "İndir düğmesi dosyayı verir; kalan indirme hakkı gösterilir ve indirmeden sonra bir azalır", $"önce [{before}]; sonra [{after}]; indirilen {size} bayt; dosya adı {download.SuggestedFilename}", size > 0 && before != after && before.Contains("Kalan indirme hakkı", StringComparison.Ordinal));
    }

    /// <summary>Step 37 (K-1646, P1-5, P2-11): two paid, unshipped orders pass the legal delivery limit; the buyer terminates them from the access link; the fee sentence stands only on the order that paid a fee.</summary>
    private async Task LateTerminationAsync(FlowRun run)
    {
        await using IBrowserContext context = await run.App.ContextAsync(run.Engine, run.Path);
        WatchedPage buyer = await NewPageAsync(context);
        FlowRun v = run with { Page = buyer };
        IPage p = P(v);
        foreach ((string email, string product, string quantity, bool fee) in new[] { ("gecikme.ucretli@example.com", "Kupa", "1", true), ("gecikme.ucretsiz@example.com", "Tabak", "4", false) })
        {
            (string number, string orderId) = await PlaceOrderOfAsync(v, email, "Gecikme Alıcı", (product, quantity));
            await OwnerMarksPaidAsync(run, orderId);
            await DataRecord.ScalarAsync(run.App.Dsn, "UPDATE orders SET created_at = created_at - interval '31 days' WHERE id = @id", ("id", Guid.Parse(orderId)));
            string access = await OpenByTrackingAsync(v, number, email);
            await GoToAsync(v.App, v.Page, access + "/gecikme-feshi");
            long feeSentences = await p.Locator("#termination-fee").CountAsync();
            await p.Locator("[name=Iban]").FillAsync(TestIban);
            string errors = await SaveAsync(v, ".operation-screen__form", "button.button--primary");
            string outcome = Flat(await p.Locator("main").InnerTextAsync());
            await GoToAsync(v.App, v.Page, access);
            string orderPage = Flat(await p.Locator("main").InnerTextAsync());
            long terminations = await DataRecord.CountAsync(run.App.Dsn, "SELECT count(*) FROM late_delivery_terminations t JOIN order_items i ON i.id = t.order_item_id WHERE i.order_id = @id", ("id", Guid.Parse(orderId)));
            await GoToAsync(run.App, run.Page, "/panel/siparisler/" + orderId);
            long arrivals = await P(run).Locator("[id^='arrival-date-']").CountAsync();
            await ObserveAsync("E2E-37", v.Path, v.Engine, v.Page, fee ? "gecikme feshi, kargo ücreti alınmış sipariş (K-1646)" : "gecikme feshi, ücretsiz kargolu sipariş (K-1646)", fee ? "fesih ekranı \"Kargo ücreti de geri ödenir\" der; fesih kaydı yazılır; sipariş sayfası \"Teslim edildi\" demez; panelde iade malı formu yoktur" : "fesih ekranı kargo ücreti cümlesini taşımaz; fesih kaydı yazılır; sipariş sayfası \"Teslim edildi\" demez; panelde iade malı formu yoktur", $"ücret cümlesi {feeSentences}; fesih kaydı {terminations}; hata [{errors}]; sipariş sayfası \"Teslim edildi\" {orderPage.Contains("Teslim edildi", StringComparison.Ordinal)}; panelde iade malı formu {arrivals}; son adım [{outcome[..Math.Min(160, outcome.Length)]}]", (feeSentences == 1) == fee && terminations == 1 && errors.Length == 0 && !orderPage.Contains("Teslim edildi", StringComparison.Ordinal) && arrivals == 0);
        }
    }

    /// <summary>Steps 38-40, 43, 44: one member orders, takes the goods, withdraws from one unit, claims a defect, cancels an unpaid order, changes the e-mail address and reverts it.</summary>
    private async Task MemberOperationsAsync(FlowRun run)
    {
        await using IBrowserContext context = await run.App.ContextAsync(run.Engine, run.Path);
        WatchedPage member = await NewPageAsync(context);
        FlowRun v = run with { Page = member };
        IPage p = P(v);

        await GoToAsync(v.App, v.Page, "/kayit");
        await p.Locator("[name=Name]").FillAsync("Veli Üye");
        await p.Locator("[name=Email]").FillAsync(VeliEmail);
        await p.Locator("[name=Password]").FillAsync(VeliPassword);
        await NavigateAsync(v.Page, () => p.Locator("#registration-form button.button--primary").ClickAsync());
        string verifyKey = await LinkKeyOfAsync(v, VeliEmail, "EmailVerification");
        await GoToAsync(v.App, v.Page, "/dogrulama/" + Uri.EscapeDataString(verifyKey));
        await NavigateAsync(v.Page, () => p.Locator("main form button.button--primary").ClickAsync());
        await GoToAsync(v.App, v.Page, "/giris");
        await p.Locator("[name='Input.Email']").FillAsync(VeliEmail);
        await p.Locator("[name='Input.Password']").FillAsync(VeliPassword);
        await NavigateAsync(v.Page, () => p.Locator("form:has([name='Input.Email']) button.button--primary").First.ClickAsync());

        (string number, string orderId) = await PlaceOrderOfAsync(v, VeliEmail, "Veli Üye", ("Kupa", "2"), ("Tabak", "1"));
        await OwnerMarksPaidAsync(run, orderId);
        await OwnerShipsAndDeliversAsync(run, orderId);

        // Step 38 - the member's withdrawal from one of the two cups; the refund starts from the goods' arrival (the screen and the notice agree).
        await GoToAsync(v.App, v.Page, $"/siparis/{number}/cayma");
        ILocator cupRow = p.Locator(".operation-screen__item:has-text('Kupa')");
        await cupRow.Locator("input[type=checkbox]").CheckAsync();
        await cupRow.Locator("input[name$='.Quantity']:not([type=hidden])").FillAsync("1");
        await p.Locator("[name=Iban]").FillAsync(TestIban);
        string refundText = Flat(await p.Locator("#withdrawal-refund").InnerTextAsync());
        string withdrawErrors = await SaveAsync(v, ".operation-screen__form", "button.button--primary");
        long withdrawals = await DataRecord.CountAsync(v.App.Dsn, "SELECT count(*) FROM withdrawals w JOIN order_items i ON i.id = w.order_item_id WHERE i.order_id = @id", ("id", Guid.Parse(orderId)));
        await ObserveAsync("E2E-38", v.Path, v.Engine, v.Page, "üye cayma: iki kupadan biri, IBAN", "teslimden sonraki caymada ekran geri ödemeyi \"malın firmaya ulaşmasından\" başlatır (ÖBF ile aynı); cayma kaydı yazılır", $"geri ödeme cümlesi [{refundText[..Math.Min(220, refundText.Length)]}]; cayma kaydı {withdrawals}; hata [{withdrawErrors}]", refundText.Contains("malın firmaya ulaşmasından", StringComparison.Ordinal) && !refundText.Contains("Geri ödeme beyanınızdan", StringComparison.Ordinal) && withdrawals == 1 && withdrawErrors.Length == 0);

        // Step 38 -> 40 (P0-1, KK5): the declaration came from the page on the day of the delivery, with no answer of the firm; when the owner takes the goods back, the panel shows ONE pending refund for the unit
        // (the demo showed two: one tied to the declaration, one to the receipt) and offers ONE processing button.
        IPage owner = P(run);
        string memberOrderPath = "/panel/siparisler/" + orderId;
        await GoToAsync(run.App, run.Page, memberOrderPath);
        if (await owner.Locator("[id^='arrival-date-']").CountAsync() > 0)
        {
            await owner.Locator("[id^='arrival-date-']").First.FillAsync(BrowserSeed.TurkeyToday.ToString("yyyy-MM-dd", System.Globalization.CultureInfo.InvariantCulture));
            await SaveAsync(run, "form[id^='receive-return-form-']", "button[type=submit]:not([formaction])");
        }

        long memberLines = await owner.Locator(".order-detail__refund").CountAsync();
        long memberOffered = await owner.Locator("form[action*='handler=ProcessRefund']").CountAsync();
        await ObserveAsync("E2E-38", run.Path, run.Engine, run.Page, "üye caymasında iade malı alınır: tek bekleyen geri ödeme (P0-1, adım 38-40)", "panelde bu birim için tek bekleyen geri ödeme satırı ve tek işleme düğmesi vardır", $"geri ödeme satırı {memberLines}; işleme düğmesi {memberOffered}", memberLines == 1 && memberOffered == 1);

        // Step 39 - the defect claim for the plate (one unit: no quantity field, the row says the unit).
        await GoToAsync(v.App, v.Page, $"/siparis/{number}/ayip-talebi");
        ILocator plateRow = p.Locator(".operation-screen__item:has-text('Tabak')");
        await plateRow.Locator("input[type=radio]").CheckAsync();
        string unitsLine = Flat(await plateRow.InnerTextAsync());
        await p.Locator("[name=Description]").FillAsync("Tabağın kenarında çatlak var.");
        string claimErrors = await SaveAsync(v, ".operation-screen__form", "button.button--primary");
        await GoToAsync(v.App, v.Page, $"/siparis/{number}");
        string orderText = Flat(await p.Locator("main").InnerTextAsync());
        await ObserveAsync("E2E-39", v.Path, v.Engine, v.Page, "üye ayıp talebi: tek adetli tabak (P2-12)", "tek adetli kalemde adet alanı yok, satır \"Ayıplı adet: 1\" der; talep kaydedilir, kalemde \"Ayıp talebi\" görünür", $"satır [{unitsLine}]; hata [{claimErrors}]; sipariş sayfasında \"Ayıp talebi\" {orderText.Contains("Ayıp talebi", StringComparison.Ordinal)}", unitsLine.Contains("Ayıplı adet: 1", StringComparison.Ordinal) && claimErrors.Length == 0 && orderText.Contains("Ayıp talebi", StringComparison.Ordinal));

        // Step 40 - an unpaid order of the member is cancelled; the payment line does not say "Başarısız" (P2-10).
        (string unpaidNumber, string unpaidId) = await PlaceOrderOfAsync(v, VeliEmail, "Veli Üye", ("Kupa", "1"));
        await GoToAsync(v.App, v.Page, $"/siparis/{unpaidNumber}/iptal");
        string cancelErrors = await SaveAsync(v, ".operation-screen__form", "button.button--primary");
        await GoToAsync(v.App, v.Page, $"/siparis/{unpaidNumber}");
        string cancelledText = Flat(await p.Locator("main").InnerTextAsync());
        string state = await DataRecord.ScalarAsync(v.App.Dsn, "SELECT order_status FROM orders WHERE id = @id", ("id", Guid.Parse(unpaidId)));
        await ObserveAsync("E2E-40", v.Path, v.Engine, v.Page, "ödenmemiş üye siparişini iptal (P2-10)", "sipariş iptal edilir; ödeme durumu \"Başarısız\" yazmaz", $"sipariş durumu {state}; hata [{cancelErrors}]; sayfada \"Başarısız\" {cancelledText.Contains("Başarısız", StringComparison.Ordinal)}", state == "Cancelled" && cancelErrors.Length == 0 && !cancelledText.Contains("Başarısız", StringComparison.Ordinal));

        // Step 43 - the e-mail change: the password re-check, then the new address; the page says the new address waits for its confirmation.
        await GoToAsync(v.App, v.Page, "/hesap");
        await NavigateAsync(v.Page, () => p.Locator("#account-email-change").ClickAsync());
        await p.Locator("[name='Input.Password']").FillAsync(VeliPassword);
        await SaveAsync(v, "#reauth-form", "button.button--primary");
        await p.Locator("[name='Input.NewEmail']").FillAsync(VeliNewEmail);
        string changeErrors = await SaveAsync(v, "#account-email-form", "button[type=submit]");
        string pending = (await p.Locator("#account-email-pending").CountAsync()) > 0 ? Flat(await p.Locator("#account-email-pending").InnerTextAsync()) : string.Empty;
        await ObserveAsync("E2E-43", v.Path, v.Engine, v.Page, "e-posta değiştir: şifreyle yeniden doğrulama, yeni adres", "yeni adres doğrulama bekler; hesabın adresi henüz eskisidir", $"bekleyen satır [{pending}]; hata [{changeErrors}]", pending.Contains(VeliNewEmail, StringComparison.Ordinal) && changeErrors.Length == 0);

        // Step 44 - the new address is verified; the link sent to the old address reverts the change (sessions close, a reset link goes out).
        string customerId = await DataRecord.ScalarAsync(v.App.Dsn, "SELECT id FROM customers WHERE email = @e", ("e", VeliEmail));
        string newKey = v.App.LinkKeys.Derive(Guid.Parse(await DataRecord.ScalarAsync(v.App.Dsn, "SELECT id FROM link_records WHERE customer_id = @c AND link_type = 'NewEmailVerification' AND used_at IS NULL ORDER BY created_at DESC LIMIT 1", ("c", Guid.Parse(customerId)))));
        await GoToAsync(v.App, v.Page, "/dogrulama/" + Uri.EscapeDataString(newKey));
        await NavigateAsync(v.Page, () => p.Locator("main form button.button--primary").ClickAsync());
        string changedTo = await DataRecord.ScalarAsync(v.App.Dsn, "SELECT email FROM customers WHERE id = @c", ("c", Guid.Parse(customerId)));
        string revertKey = v.App.LinkKeys.Derive(Guid.Parse(await DataRecord.ScalarAsync(v.App.Dsn, "SELECT id FROM link_records WHERE customer_id = @c AND link_type = 'EmailChangeRevert' AND used_at IS NULL ORDER BY created_at DESC LIMIT 1", ("c", Guid.Parse(customerId)))));
        await GoToAsync(v.App, v.Page, "/geri-al/" + Uri.EscapeDataString(revertKey));
        await NavigateAsync(v.Page, () => p.Locator("main form button.button--primary").ClickAsync());
        string restored = await DataRecord.ScalarAsync(v.App.Dsn, "SELECT email FROM customers WHERE id = @c", ("c", Guid.Parse(customerId)));
        long resetLinks = await DataRecord.CountAsync(v.App.Dsn, "SELECT count(*) FROM link_records WHERE customer_id = @c AND link_type = 'PasswordReset'", ("c", Guid.Parse(customerId)));
        await GoToAsync(v.App, v.Page, "/hesap");
        string afterRevert = new Uri(p.Url).AbsolutePath;
        await ObserveAsync("E2E-44", v.Path, v.Engine, v.Page, "yeni adres doğrulanır; eski adresin geri alma bağlantısı", "doğrulamadan sonra hesabın adresi yenidir; geri alınca eski adrese döner, oturum kapanır, şifre sıfırlama bağlantısı üretilir", $"doğrulamadan sonra adres {changedTo}; geri almadan sonra {restored}; sıfırlama bağlantısı {resetLinks}; /hesap adresi {afterRevert}", changedTo == VeliNewEmail && restored == VeliEmail && resetLinks >= 1 && afterRevert != "/hesap");
    }
}
