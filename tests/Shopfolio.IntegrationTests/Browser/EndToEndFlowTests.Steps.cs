using System.Text.RegularExpressions;

using Microsoft.Playwright;

namespace Shopfolio.IntegrationTests.Browser;

/// <summary>What one run of the flow carries from step to step: the application, the owner's page, the engine and the way, and the raw field names the run has met (KK2).</summary>
internal sealed record FlowRun(BrowserHost App, WatchedPage Page, string Engine, ScriptPath Path, List<string> RawNames);

/// <summary>The step groups of the flow (T608): every group is one private method with the demo's step numbers in its rows; the test calls them in the demo's order, with no ready-made record in between.</summary>
public sealed partial class EndToEndFlowTests
{
    private static IPage P(FlowRun run) => run.Page.Page;

    /// <summary>Picks the option of a province list: Ankara when the list has it, else the first real option.</summary>
    private static async Task PickProvinceAsync(ILocator select)
    {
        if (await select.Locator("option", new LocatorLocatorOptions { HasTextString = "Ankara" }).CountAsync() > 0)
        {
            await select.SelectOptionAsync(new SelectOptionValue { Label = "Ankara" });
            return;
        }

        await select.SelectOptionAsync(new SelectOptionValue { Index = 1 });
    }

    /// <summary>Presses the form's save button and records the raw names its error text carries (KK2); returns the error text.</summary>
    private static async Task<string> SaveAsync(FlowRun run, string formSelector, string buttonSelector = "button[type=submit]:not([formaction])")
    {
        await SendAsync(run.Page, formSelector, buttonSelector);
        string errors = await ErrorTextAsync(run.Page);
        run.RawNames.AddRange(RawNamesIn(errors));
        return errors;
    }

    /// <summary>Makes one product the way the owner does (steps 13-16): the empty form, one variant row, the category ticked; returns the product's id after the first saving.</summary>
    private static async Task<string> NewProductAsync(FlowRun run, string name, string type, string price, string stock, string categoryId, Func<Task>? afterType = null)
    {
        IPage p = P(run);
        await GoToAsync(run.App, run.Page, "/panel/urunler/yeni");
        await p.Locator("[name='Input.Name']").FillAsync(name);
        await p.Locator("select[name='Input.ProductType']").SelectOptionAsync(new SelectOptionValue { Value = type });
        if (afterType is not null)
        {
            await afterType();
        }

        await p.Locator("[name='Input.VatRate']").FillAsync("20");
        ILocator origin = p.Locator("select[name='Input.OriginCountryId']");
        if (type == "Physical" && await origin.CountAsync() > 0)
        {
            await origin.SelectOptionAsync(new SelectOptionValue { Index = 1 });
        }

        await p.Locator("[name='Input.Variants[0].SKU']").FillAsync("SKU-" + name.ToUpperInvariant().Replace(' ', '-'));
        await p.Locator("[name='Input.Variants[0].Price']").FillAsync(price);
        ILocator stockBox = p.Locator("[name='Input.Variants[0].StockQuantity']");
        if (await stockBox.CountAsync() > 0 && await stockBox.IsEnabledAsync())
        {
            await stockBox.FillAsync(stock);
        }

        ILocator category = p.Locator($"#product-categories input[type=checkbox][value='{categoryId}']");
        await category.CheckAsync();
        await p.Locator($"#product-categories .product-form__category:has(input[value='{categoryId}']) input[name$='IsPrimaryCategory']").CheckAsync();
        await SaveAsync(run, "#product-save", "button[type=submit]:not([formaction])");
        return new Uri(p.Url).AbsolutePath.Split('/')[^1];
    }

    /// <summary>The product's publishing: the side form whose button moves the product to Published.</summary>
    private static async Task<string> PublishProductAsync(FlowRun run, string id)
    {
        await GoToAsync(run.App, run.Page, "/panel/urunler/" + id);
        await SendAsync(run.Page, "#product-variants form:has(input[name='Input.PublishStatus'][value='Published'])", "button[type=submit]");
        await GoToAsync(run.App, run.Page, "/panel/urunler/" + id);
        await SendAsync(run.Page, "form.product-form__move:has(input[name='Input.PublishStatus'][value='Published'])", "button[type=submit]");
        return await DataRecord.ScalarAsync(run.App.Dsn, "SELECT publish_status FROM products WHERE id = @id", ("id", Guid.Parse(id)));
    }

    /// <summary>Steps 13-16: the products, made on the panel's form with no ready-made record, then published (steps 22-23 read them on the storefront).</summary>
    private async Task CatalogueAsync(FlowRun run)
    {
        string seramik = await DataRecord.ScalarAsync(run.App.Dsn, "SELECT id FROM categories WHERE name = 'Seramik'");
        foreach ((string name, string price, string stock) in new[] { ("Kupa", "150", "10"), ("Tabak", "200", "20") })
        {
            string id = await NewProductAsync(run, name, "Physical", price, stock, seramik);
            string errors = await ErrorTextAsync(run.Page);
            bool saved = Guid.TryParse(id, out _);
            await ObserveAsync("E2E-13", run.Path, run.Engine, run.Page, $"yeni ürün: {name} (seçeneksiz)", "ürün kaydedilir ve düzenleme sayfasına gider; hata özeti yoktur", $"adres {new Uri(P(run).Url).AbsolutePath}; hata [{errors}]", saved && errors.Length == 0);
            (long pictures, int rowsBefore, int rowsAfter) = saved ? await AttachPictureAsync(run, id) : (0, 0, 0);
            await ObserveAsync("E2E-14", run.Path, run.Engine, run.Page, $"{name}: görsel panelden yüklenir (KK4)", "görsel yüklenir ve kayıtlı ürün formunda küçük resmi görünür", $"ürünün görsel kaydı {pictures}; formda küçük resim {await P(run).Locator("#product-images img").CountAsync()}; hata [{await ErrorTextAsync(run.Page)}]", pictures == 1 && await P(run).Locator("#product-images img").CountAsync() >= 1);
            await ObserveAsync("E2E-14", run.Path, run.Engine, run.Page, $"{name}: görsel yüklemeden sonra boş seçenek satırı çıkmaz (P1-3)", "görsel yükleme formu yeniden çizince seçenek satırı sayısı artmaz", $"seçenek satırı önce {rowsBefore}; sonra {rowsAfter}", saved && rowsAfter == rowsBefore);
            if (saved && name == "Kupa")
            {
                // P1-3, the term: a draft product's own publishing is refused while no variant is published, and the refusal names the missing condition with the word "varyant" (the demo said "seçenek").
                await GoToAsync(run.App, run.Page, "/panel/urunler/" + id);
                await SendAsync(run.Page, "form.product-form__move:has(input[name='Input.PublishStatus'][value='Published'])", "button[type=submit]");
                string refusal = Flat(await P(run).Locator("main").InnerTextAsync());
                string refusedStatus = await DataRecord.ScalarAsync(run.App.Dsn, "SELECT publish_status FROM products WHERE id = @id", ("id", Guid.Parse(id)));
                await ObserveAsync("E2E-15", run.Path, run.Engine, run.Page, "yayın koşulu eksik: terim (P1-3)", "yayınlanmamış varyantlı ürünü yayına alma reddedilir; eksik koşul \"en az bir yayındaki varyant\" diye yazılır, \"yayındaki seçenek\" yazılmaz", $"ürün durumu {refusedStatus}; \"varyant\" koşulu {refusal.Contains("en az bir yayındaki varyant", StringComparison.Ordinal)}; \"seçenek\" koşulu {refusal.Contains("yayındaki seçenek", StringComparison.Ordinal)}", refusedStatus != "Published" && refusal.Contains("en az bir yayındaki varyant", StringComparison.Ordinal) && !refusal.Contains("yayındaki seçenek", StringComparison.Ordinal));
            }

            string status = saved ? await PublishProductAsync(run, id) : "kayıt yok";
            await ObserveAsync("E2E-15", run.Path, run.Engine, run.Page, $"{name} yayına alınır", "ürün yayında", $"yayın durumu {status}; hata [{await ErrorTextAsync(run.Page)}]", status == "Published");
        }
    }

    /// <summary>The paying step's fields of a guest (07 4.13): the contact, the delivery address, the bank transfer; the consents are ticked by the caller.</summary>
    private static async Task FillGuestCheckoutAsync(FlowRun run, string email)
    {
        IPage p = P(run);
        if (await p.Locator("[name=ContactEmail]").CountAsync() == 0)
        {
            throw new InvalidOperationException($"ödeme adımı açılmadı: adres {p.Url}; metin {Regex.Replace(await p.Locator("main").InnerTextAsync(), @"s+", " ")}");
        }

        await p.Locator("[name=ContactEmail]").FillAsync(email);
        await PickProvinceAsync(p.Locator("select[name=ShippingProvinceId]"));
        await p.Locator("[name=ShippingRecipientName]").FillAsync("Mehmet Misafir");
        await p.Locator("[name=ShippingDistrict]").FillAsync("Çankaya");
        await p.Locator("[name=ShippingAddressLine]").FillAsync("Kızılay Mah. 2");
        await p.Locator("[name=ShippingPhone]").FillAsync("5321234567");
        ILocator same = p.Locator("input[type=checkbox][name=IsBillingSameAsShipping]");
        if (await same.CountAsync() > 0 && !await same.IsCheckedAsync())
        {
            await same.CheckAsync();
        }

        ILocator transfer = p.Locator("#method-banktransfer");
        if (await transfer.CountAsync() > 0 && !await transfer.IsCheckedAsync())
        {
            await transfer.CheckAsync();
        }
    }

    private static async Task AddToCartAsync(FlowRun run, string productName)
    {
        string slug = await DataRecord.ScalarAsync(run.App.Dsn, "SELECT slug FROM products WHERE name = @n", ("n", productName));
        await GoToAsync(run.App, run.Page, "/urun/" + slug);
        await NavigateAsync(run.Page, () => P(run).Locator("form.buy-form button[type=submit]").First.ClickAsync());
        run.RawNames.AddRange(RawNamesIn(await ErrorTextAsync(run.Page)));
    }

    /// <summary>Presses the paying step's confirm button; the page it ends on has loaded.</summary>
    private static async Task ConfirmOrderAsync(FlowRun run)
    {
        await PaceAsync(run.Page);
        await NavigateAsync(run.Page, () => P(run).Locator(".checkout__confirm button.button--primary").ClickAsync());
    }

    /// <summary>
    /// The customers' steps (27, 29, 30, 33): in a context of its own, a visitor registers (a short secret first), verifies by the link of the mail and opens the same link a second time (KK5, the second verification);
    /// then, as a guest, orders without the consents (the screen must not name a field raw; P1-1), orders, and orders again with the first order still unpaid - the second order takes the variant whose id is
    /// smaller than the first's, so the locks of the old order and of the new one come in the order that broke the demo (P0-2; KK5, the second order).
    /// </summary>
    private async Task CustomersAsync(FlowRun run)
    {
        await using IBrowserContext context = await run.App.ContextAsync(run.Engine, run.Path);
        WatchedPage visitor = await NewPageAsync(context);
        FlowRun v = run with { Page = visitor };
        IPage p = P(v);

        // Step 27 - the registration: a short secret, then a right one; the link of the mail; the link opened a second time.
        const string customerEmail = "ayse.musteri@example.com";
        await GoToAsync(v.App, v.Page, "/kayit");
        await p.Locator("[name=Name]").FillAsync("Ayşe Müşteri");
        await p.Locator("[name=Email]").FillAsync(customerEmail);
        await p.Locator("[name=Password]").FillAsync("kisa");
        await NavigateAsync(v.Page, () => p.Locator("#registration-form button.button--primary").ClickAsync());
        string shortText = await ErrorTextAsync(v.Page);
        v.RawNames.AddRange(RawNamesIn(shortText));
        await ObserveAsync("E2E-27", v.Path, v.Engine, v.Page, "kayıt, kısa şifre", "\"Şifre en az 10 karakter…\" hatası; ham alan adı yok", $"hata metni [{shortText}]", shortText.Contains("en az 10", StringComparison.Ordinal));
        await p.Locator("[name=Name]").FillAsync("Ayşe Müşteri");
        await p.Locator("[name=Email]").FillAsync(customerEmail);
        await p.Locator("[name=Password]").FillAsync("Uzun-Sifre-2026");
        await NavigateAsync(v.Page, () => p.Locator("#registration-form button.button--primary").ClickAsync());
        long registered = await DataRecord.CountAsync(v.App.Dsn, "SELECT count(*) FROM customers WHERE email = @e AND email_verified_at IS NULL", ("e", customerEmail));
        string linkId = await DataRecord.ScalarAsync(v.App.Dsn, "SELECT l.id FROM link_records l JOIN customers c ON c.id = l.customer_id WHERE c.email = @e AND l.link_type = 'EmailVerification' AND l.used_at IS NULL", ("e", customerEmail));
        string key = v.App.LinkKeys.Derive(Guid.Parse(linkId));
        await GoToAsync(v.App, v.Page, "/dogrulama/" + Uri.EscapeDataString(key));
        await NavigateAsync(v.Page, () => p.Locator("main form button.button--primary").ClickAsync());
        long verified = await DataRecord.CountAsync(v.App.Dsn, "SELECT count(*) FROM customers WHERE email = @e AND email_verified_at IS NOT NULL", ("e", customerEmail));
        await GoToAsync(v.App, v.Page, "/dogrulama/" + Uri.EscapeDataString(key));
        string again = await p.Locator("main").InnerTextAsync();
        await ObserveAsync("E2E-27", v.Path, v.Engine, v.Page, "kayıt, bağlantı, ikinci doğrulama (KK5)", "hesap açılır, bağlantıyla doğrulanır; aynı bağlantı ikinci kez açılınca \"zaten doğrulandı\" der, düğme yok", $"kayıtlı {registered}; doğrulanmış {verified}; ikinci açılış [{Regex.Replace(again, @"\s+", " ").Trim()}]", registered == 1 && verified == 1 && again.Contains("zaten doğrulandı", StringComparison.Ordinal));

        // Steps 29, 30, 33 - the guest's cart and orders.
        string first = await DataRecord.ScalarAsync(v.App.Dsn, "SELECT p.name FROM variants x JOIN products p ON p.id = x.product_id ORDER BY x.id DESC LIMIT 1");
        string second = first == "Kupa" ? "Tabak" : "Kupa";
        const string guestEmail = "mehmet.misafir@example.com";
        await AddToCartAsync(v, first);
        await GoToAsync(v.App, v.Page, "/sepet");
        string cart = await p.Locator("main").InnerTextAsync();
        await ObserveAsync("E2E-29", v.Path, v.Engine, v.Page, "sepet", $"{first} sepette", $"sepet metni [{Regex.Replace(cart, @"\s+", " ").Trim()[..Math.Min(160, Regex.Replace(cart, @"\s+", " ").Trim().Length)]}]", cart.Contains(first, StringComparison.Ordinal));
        await GoToAsync(v.App, v.Page, "/odeme");
        await FillGuestCheckoutAsync(v, guestEmail);
        await ConfirmOrderAsync(v);
        string unconsented = await ErrorTextAsync(v.Page);
        v.RawNames.AddRange(RawNamesIn(unconsented));
        await ObserveAsync("E2E-30", v.Path, v.Engine, v.Page, "ödeme, onay kutusuz gönderim (P1-1)", "siparişi açmaz; hata görünen etiketle yazılır, ham alan adı yok", $"adres {new Uri(p.Url).AbsolutePath}; hata metni [{unconsented}]", !new Uri(p.Url).AbsolutePath.EndsWith("/teyit", StringComparison.Ordinal) && unconsented.Length > 0 && RawNamesIn(unconsented).Count == 0);
        await FillGuestCheckoutAsync(v, guestEmail);
        ILocator boxes = p.Locator(".consents input[type=checkbox]");
        for (int i = 0; i < await boxes.CountAsync(); i++)
        {
            await boxes.Nth(i).CheckAsync();
        }

        await ConfirmOrderAsync(v);
        string firstNumber = await DataRecord.ScalarAsync(v.App.Dsn, "SELECT order_number FROM orders WHERE contact_email = @e ORDER BY created_at LIMIT 1", ("e", guestEmail));
        await ObserveAsync("E2E-31", v.Path, v.Engine, v.Page, "ödeme, onay kutularıyla gönderim", "sipariş açılır, teyit ekranına gider", $"adres {new Uri(p.Url).AbsolutePath}; hata [{await ErrorTextAsync(v.Page)}]", new Uri(p.Url).AbsolutePath.EndsWith("/teyit", StringComparison.Ordinal) && firstNumber.Length > 0);

        // Step 33 - a new order while the first one is unpaid.
        await AddToCartAsync(v, second);

        // P2-9 and P2-8: the cart stays full after the bank transfer order and says why - with the sentence of the code, not the demo's - and its quantity forms carry one notice, not one per line.
        await GoToAsync(v.App, v.Page, "/sepet");
        string cartAfter = Regex.Replace(await p.Locator("main").InnerTextAsync(), @"\s+", " ").Trim();
        string linkedSentence = Shopfolio.Pages.Components.CartTexts.LinkedToUnpaidOrders([firstNumber]);
        long cartNotices = await p.Locator(".change-notice").CountAsync();
        await ObserveAsync("E2E-33", v.Path, v.Engine, v.Page, "ödenmemiş siparişten sonra sepet (P2-9, P2-8)", "sepet dolu kalır; \"…numaralı siparişe bağlı; yeni bir sipariş onayladığında o sipariş iptal edilir.\" yazar; adet formlarının notu sayfada bir kez yazılır", $"sepette {first} {cartAfter.Contains(first, StringComparison.Ordinal)}; {second} {cartAfter.Contains(second, StringComparison.Ordinal)}; bağlı sipariş cümlesi {cartAfter.Contains(linkedSentence, StringComparison.Ordinal)}; değişiklik notu {cartNotices}", cartAfter.Contains(first, StringComparison.Ordinal) && cartAfter.Contains(second, StringComparison.Ordinal) && cartAfter.Contains(linkedSentence, StringComparison.Ordinal) && cartNotices == 1);
        await GoToAsync(v.App, v.Page, "/odeme");
        await FillGuestCheckoutAsync(v, guestEmail);
        boxes = p.Locator(".consents input[type=checkbox]");
        for (int i = 0; i < await boxes.CountAsync(); i++)
        {
            await boxes.Nth(i).CheckAsync();
        }

        string beforeSecond = await p.Locator("main").InnerTextAsync();
        string payingSentence = $"Bu sepet, ödemesi beklenen {firstNumber} numaralı siparişinize bağlı; bu onay o siparişi iptal edecek.";
        bool payingTold = Regex.Replace(beforeSecond, @"\s+", " ").Contains(payingSentence, StringComparison.Ordinal);
        await ObserveAsync("E2E-33", v.Path, v.Engine, v.Page, "ödeme adımı, bağlı sipariş (P2-9)", "ödeme adımı bekleyen siparişi ve onayın onu iptal edeceğini söyler", $"ödeme adımı cümlesi {payingTold}", payingTold);
        await ConfirmOrderAsync(v);
        long guestOrders = await DataRecord.CountAsync(v.App.Dsn, "SELECT count(*) FROM orders WHERE contact_email = @e", ("e", guestEmail));
        string secondErrors = await ErrorTextAsync(v.Page);
        v.RawNames.AddRange(RawNamesIn(secondErrors));
        await ObserveAsync("E2E-33", v.Path, v.Engine, v.Page, "ödenmemiş siparişle ikinci sipariş (P0-2, KK5)", "ikinci sipariş açılır (kilit sırası bozulmaz); teyit ekranına gider; birincisi iptal edilir ya da açık kalır ama kayıt yazılır", $"adres {new Uri(p.Url).AbsolutePath}; misafirin sipariş sayısı {guestOrders}; hata [{secondErrors}]", new Uri(p.Url).AbsolutePath.EndsWith("/teyit", StringComparison.Ordinal) && guestOrders == 2);
    }

    /// <summary>Step 4: the company identity (a legal entity), step 7: the return address and the shipping fee, steps 8 and 9: the two legal texts published; the sales open by themselves (demo step 9).</summary>
    private async Task SetupSalesAsync(FlowRun run)
    {
        IPage p = P(run);
        await GoToAsync(run.App, run.Page, "/panel/firma-kimligi-ve-satis");
        await p.Locator("select[name='Input.CompanyType']").SelectOptionAsync(new SelectOptionValue { Value = "LegalEntity" });
        if (await p.Locator("[name='Input.LegalName']").GetAttributeAsync("readonly") is not null)
        {
            // Without the script the type's fields open after the first sending.
            await SaveAsync(run, "form:has([name='Input.CompanyType'])");
        }

        await p.Locator("[name='Input.LegalName']").FillAsync("Demo Atölye Anonim Şirketi");
        await p.Locator("[name='Input.TaxIdNumber']").FillAsync("1234567890");
        await p.Locator("[name='Input.MersisNumber']").FillAsync("0123456789012345");
        await p.Locator("[name='Input.TradeRegistryNumber']").FillAsync("123456");
        await PickProvinceAsync(p.Locator("select[name='Input.ProvinceId']"));
        await p.Locator("[name='Input.District']").FillAsync("Çankaya");
        await p.Locator("[name='Input.AddressLine']").FillAsync("Atölye Sok. 5");
        await p.Locator("[name='Input.Phone']").FillAsync("02125550000");
        await p.Locator("[name='Input.Email']").FillAsync("firma@example.com");
        await p.Locator("[name='Input.KepAddress']").FillAsync("demo@hs01.kep.tr");
        await p.Locator("[name='Input.BusinessName']").FillAsync("Demo Atölye");
        await p.Locator("[name='Input.ChamberName']").FillAsync("İstanbul Ticaret Odası");
        await p.Locator("[name='Input.ProfessionalConductRules']").FillAsync("Meslek kuralları: https://example.com/kurallar");
        string identityErrors = await SaveAsync(run, "form:has([name='Input.CompanyType'])");
        string identityState = await DataRecord.ScalarAsync(run.App.Dsn, "SELECT count(*)::text FROM companies WHERE legal_name IS NOT NULL");
        await ObserveAsync("E2E-04", run.Path, run.Engine, run.Page, "tüzel kişi kimliği", "kimlik kaydedilir; hata özeti yoktur", $"kimlikli firma satırı {identityState}; hata [{identityErrors}]", identityState == "1" && identityErrors.Length == 0);

        await GoToAsync(run.App, run.Page, "/panel/kargo-sureler-ve-varsayilanlar");
        await p.Locator("[name='Input.ShippingFee']").FillAsync("89,90");
        await p.Locator("[name='Input.FreeShippingThreshold']").FillAsync("750");
        await p.Locator("[name='Input.MinimumOrderAmount']").FillAsync("150");
        string feeErrors = await SaveAsync(run, "form:has([name='Input.ShippingFee'])");
        await p.Locator("[name='Input.ReturnRecipientName']").FillAsync("Demo Atölye İade");
        await PickProvinceAsync(p.Locator("select[name='Input.ReturnProvinceId']"));
        await p.Locator("[name='Input.ReturnDistrict']").FillAsync("Çankaya");
        await p.Locator("[name='Input.ReturnAddressLine']").FillAsync("İade Sok. 9");
        string returnErrors = await SaveAsync(run, "form:has([name='Input.ReturnRecipientName'])");
        string fee = await DataRecord.ScalarAsync(run.App.Dsn, "SELECT shipping_fee::text FROM company_settings LIMIT 1");
        long returnRows = await DataRecord.CountAsync(run.App.Dsn, "SELECT count(*) FROM company_settings WHERE return_recipient_name IS NOT NULL");
        await ObserveAsync("E2E-07", run.Path, run.Engine, run.Page, "kargo ücreti ve iade adresi", "ücret 89,90, eşik 750; iade adresi kaydedilir", $"ücret {fee}; iade adresi satırı {returnRows}; hata [{feeErrors}] [{returnErrors}]", fee.StartsWith("89.9", StringComparison.Ordinal) && returnRows == 1 && feeErrors.Length == 0 && returnErrors.Length == 0);

        // Step 8, the gates (P1-4): a text that still holds a square-bracketed placeholder is not published, and neither is a text with no hosting location.
        await GoToAsync(run.App, run.Page, "/panel/yasal-metinler");
        await p.Locator("#privacy-notice-text").FillAsync("Kişisel verileriniz firmamız tarafından işlenir. [İletişim bilgisi]");
        await p.Locator("#privacy-notice-hosting-location").FillAsync("Veriler Türkiye'deki sunucularda tutulur.");
        await SendAsync(run.Page, "#privacy-notice form", "button.button--primary");
        string bracketRefusal = Flat(await ErrorTextAsync(run.Page));
        long bracketPublished = await DataRecord.CountAsync(run.App.Dsn, "SELECT count(*) FROM legal_text_versions WHERE legal_text_type = 'PrivacyNotice' AND published_at IS NOT NULL");
        await ObserveAsync("E2E-08", run.Path, run.Engine, run.Page, "aydınlatma metni, köşeli parantezli yer tutucu (P1-4)", "yer tutucu kalmış metin yayına alınmaz; hata \"doldurulmamış köşeli parantezli yer tutucu\" der", $"hata [{bracketRefusal}]; yayında sürüm {bracketPublished}", bracketRefusal.Contains("doldurulmamış köşeli parantezli yer tutucu", StringComparison.Ordinal) && bracketPublished == 0);
        await GoToAsync(run.App, run.Page, "/panel/yasal-metinler");
        await p.Locator("#privacy-notice-text").FillAsync("Kişisel verileriniz firmamız tarafından sipariş ve hesap işlemleri için işlenir.");
        await p.Locator("#privacy-notice-hosting-location").FillAsync(string.Empty);
        await SendAsync(run.Page, "#privacy-notice form", "button.button--primary");
        string noLocationRefusal = Flat(await ErrorTextAsync(run.Page));
        long noLocationPublished = await DataRecord.CountAsync(run.App.Dsn, "SELECT count(*) FROM legal_text_versions WHERE legal_text_type = 'PrivacyNotice' AND published_at IS NOT NULL");
        run.RawNames.AddRange(RawNamesIn(bracketRefusal + " " + noLocationRefusal));
        await ObserveAsync("E2E-08", run.Path, run.Engine, run.Page, "aydınlatma metni, konumsuz yayın (P1-4, adım 8)", "konumsuz metin yayına alınmaz; hata görünür", $"hata [{noLocationRefusal}]; yayında sürüm {noLocationPublished}", noLocationRefusal.Length > 0 && noLocationPublished == 0);

        await GoToAsync(run.App, run.Page, "/panel/yasal-metinler");
        await p.Locator("#privacy-notice-text").FillAsync("Kişisel verileriniz firmamız tarafından sipariş ve hesap işlemleri için işlenir.");
        await p.Locator("#privacy-notice-hosting-location").FillAsync("Veriler Türkiye'deki sunucularda tutulur.");
        await SendAsync(run.Page, "#privacy-notice form", "button.button--secondary");
        await GoToAsync(run.App, run.Page, "/panel/yasal-metinler");
        await SendAsync(run.Page, "#privacy-notice form", "button.button--primary");
        string privacyErrors = await ErrorTextAsync(run.Page);
        run.RawNames.AddRange(RawNamesIn(privacyErrors));
        long privacyPublished = await DataRecord.CountAsync(run.App.Dsn, "SELECT count(*) FROM legal_text_versions WHERE legal_text_type = 'PrivacyNotice' AND published_at IS NOT NULL");
        await ObserveAsync("E2E-08", run.Path, run.Engine, run.Page, "aydınlatma metnini yayına al", "metin yayında; hata özeti yoktur", $"yayında sürüm {privacyPublished}; hata [{privacyErrors}]; eksikler [{string.Join(" / ", await p.Locator(".legal-section__completion").AllInnerTextsAsync())}]", privacyPublished >= 1 && !privacyErrors.Contains("Hata:", StringComparison.Ordinal));
        // The gate is the real one in this flow (no test double): a run that did not do step 5 opens the bank transfer here, so the cookie policy is the last condition.
        if (await DataRecord.CountAsync(run.App.Dsn, "SELECT count(*) FROM company_settings WHERE is_bank_transfer_enabled AND bank_transfer_iban IS NOT NULL") == 0)
        {
            await GoToAsync(run.App, run.Page, "/panel/odeme-yontemleri");
            await p.Locator("#transfer-switch").CheckAsync();
            await p.Locator("[name='Input.BankTransferIban']").FillAsync(TestIban);
            await SaveAsync(run, "main form");
        }

        await GoToAsync(run.App, run.Page, "/panel/yasal-metinler");
        await p.Locator("#cookie-policy-text").FillAsync("Sitemiz yalnız oturum için zorunlu çerezleri kullanır.");
        await SendAsync(run.Page, "#cookie-policy form", "button.button--primary");
        string cookieErrors = await ErrorTextAsync(run.Page);
        run.RawNames.AddRange(RawNamesIn(cookieErrors));
        long cookiePublished = await DataRecord.CountAsync(run.App.Dsn, "SELECT count(*) FROM legal_text_versions WHERE legal_text_type = 'CookiePolicy' AND published_at IS NOT NULL");
        await GoToAsync(run.App, run.Page, "/panel");
        string panelText = await p.Locator("body").InnerTextAsync();
        await GoToAsync(run.App, run.Page, "/panel/firma-kimligi-ve-satis");
        string gateConditions = Regex.Replace(await p.Locator("#sales-conditions").InnerTextAsync(), @"s+", " ").Trim();
        await ObserveAsync("E2E-09", run.Path, run.Engine, run.Page, "çerez politikasını yayına al; satış kendiliğinden açılır", "politika yayında; panelde \"Satış kapalı\" yazmaz", $"yayında sürüm {cookiePublished}; panelde 'Satış kapalı' {panelText.Contains("Satış kapalı", StringComparison.Ordinal)}; koşullar [{gateConditions}]; hata [{cookieErrors}]", cookiePublished >= 1 && !cookieErrors.Contains("Hata:", StringComparison.Ordinal) && !panelText.Contains("Satış kapalı", StringComparison.Ordinal));
    }
}
