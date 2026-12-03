using System.Text.RegularExpressions;

using Microsoft.Extensions.Options;
using Microsoft.Playwright;

using Shopfolio.Infrastructure.EmailComposition;
using Shopfolio.Infrastructure.InstallationSettings;
using Shopfolio.Infrastructure.SearchEngine;
using Shopfolio.Modules.Notifications;
using Shopfolio.Modules.Notifications.Contracts;

namespace Shopfolio.IntegrationTests.Browser;

/// <summary>
/// The catalogue, content and storefront steps of the flow (T608, second half; DEMO_E2E_F6 steps 6, 14, 16, 22, 25, 26): the e-mail the IBAN makes, the product with an option made on the panel's form (D-1887),
/// the product type changed on the form (D-1888, P1-3), the hosting location the privacy notice carries (P1-4), the picture uploaded through the panel and shown on the customer's order page as a thumbnail (KK4; P1-6),
/// and the visitor's storefront. The group runs after the customers' orders, so the products it makes never reach the cart of an earlier step.
/// </summary>
public sealed partial class EndToEndFlowTests
{
    /// <summary>The thumbnail's side is 4rem = 64 px (T607, P1-6); the bound leaves room for the root font size of the observed browser.</summary>
    private const double ThumbnailLargestSide = 96;

    private const string GuestEmail = "mehmet.misafir@example.com";

    private static string Spaced(string text) => Regex.Replace(text, @"\s+", " ").Trim();

    /// <summary>Uploads the 600 x 400 picture on the product's own form (the gallery's button) and saves the form, so the product carries the picture (KK4).</summary>
    private static async Task<(long Pictures, int RowsBefore, int RowsAfter)> AttachPictureAsync(FlowRun run, string productId)
    {
        IPage p = P(run);
        await GoToAsync(run.App, run.Page, "/panel/urunler/" + productId);
        const string optionRows = "[name^='Input.Options['][name$='.Name']";
        int rowsBefore = await p.Locator(optionRows).CountAsync();
        await p.Locator("#product-image-file").SetInputFilesAsync(new FilePayload { Name = "urun.png", MimeType = "image/png", Buffer = BrowserSeed.LargePictureBytes() });
        await PaceAsync(run.Page);
        await NavigateAsync(run.Page, () => p.Locator("#product-images button[name='Input.ImageTarget']").ClickAsync(), 60000);
        int rowsAfter = await p.Locator(optionRows).CountAsync();
        ILocator alt = p.Locator("[name='Input.Images[0].AltText']");
        if (await alt.CountAsync() > 0 && (await alt.InputValueAsync()).Length == 0)
        {
            await alt.FillAsync("Ürün görseli");
        }

        await SaveAsync(run, "#product-save", "button[type=submit]:not([formaction])");
        return (await DataRecord.CountAsync(run.App.Dsn, "SELECT count(*) FROM product_images WHERE product_id = @id", ("id", Guid.Parse(productId))), rowsBefore, rowsAfter);
    }

    /// <summary>Step 6: the e-mail the first IBAN makes - every administrator is told, with the last four digits (the mail is queued as a F-5 dispatch; the outbox sends it a few seconds later).</summary>
    private async Task IbanMailAsync(FlowRun run)
    {
        long queued = await DataRecord.CountAsync(run.App.Dsn, "SELECT count(*) FROM dispatch_records WHERE dispatch_type::text = 'F5' AND recipient_email = @e AND event_values::text LIKE '%1326%'", ("e", AdminEmail));
        await ObserveAsync("E2E-06", run.Path, run.Engine, run.Page, "IBAN bildirimi", "yöneticiye \"IBAN girildi, son dört hane 1326\" bildirimi kuyruğa yazılır", $"F-5 kaydı {queued}", queued >= 1);

        // P2-2: the mail is composed from the stored row the way the sender does; the subject and the body tell the same verb (the demo's subject said "değiştirildi" over a body that said "girildi").
        string values = await DataRecord.ScalarAsync(run.App.Dsn, "SELECT event_values::text FROM dispatch_records WHERE dispatch_type::text = 'F5' AND recipient_email = @e AND event_values::text LIKE '%1326%' LIMIT 1", ("e", AdminEmail));
        EmailLinks links = new(new SiteAddress(Options.Create(new SiteOptions { Domain = "magaza.example.com" })));
        EmailContent? content = CompanyNoticeTemplates.Compose(DispatchType.F5, values, links);
        string subject = content?.Title ?? string.Empty;
        string body = string.Join(" ", content?.Blocks.OfType<EmailParagraph>().Select(b => b.Text) ?? []);
        bool agree = subject.Contains("girildi", StringComparison.Ordinal) && body.Contains("girildi", StringComparison.Ordinal) && !subject.Contains("değiştirildi", StringComparison.Ordinal) && !body.Contains("değiştirildi", StringComparison.Ordinal);
        await ObserveAsync("E2E-06", run.Path, run.Engine, run.Page, "IBAN bildirimi, konu ve gövde (P2-2)", "ilk girişte konu da gövde de \"girildi\" der; hiçbiri \"değiştirildi\" demez", $"konu [{subject}]; gövde [{body[..Math.Min(160, body.Length)]}]", agree);
    }

    /// <summary>Step 14 (D-1887): the product with an option, made on the empty form - the option and its value typed, the variant's choice made; the second value comes on the edit page.</summary>
    private async Task OptionProductAsync(FlowRun run, string categoryId)
    {
        IPage p = P(run);
        await GoToAsync(run.App, run.Page, "/panel/urunler/yeni");
        await p.Locator("[name='Input.Name']").FillAsync("Vazo");
        await p.Locator("select[name='Input.ProductType']").SelectOptionAsync(new SelectOptionValue { Value = "Physical" });
        await p.Locator("[name='Input.VatRate']").FillAsync("20");
        ILocator origin = p.Locator("select[name='Input.OriginCountryId']");
        if (await origin.CountAsync() > 0)
        {
            await origin.SelectOptionAsync(new SelectOptionValue { Index = 1 });
        }

        await p.Locator("[name='Input.Options[0].Name']").FillAsync("Renk");
        await p.Locator("[name='Input.Options[0].Values[0].Value']").FillAsync("Kırmızı");
        await p.Locator("[name='Input.Variants[0].SKU']").FillAsync("SKU-VAZO");
        await p.Locator("[name='Input.Variants[0].Price']").FillAsync("120");
        await p.Locator("[name='Input.Variants[0].StockQuantity']").FillAsync("5");
        await p.Locator($"#product-categories input[type=checkbox][value='{categoryId}']").CheckAsync();
        await p.Locator($"#product-categories .product-form__category:has(input[value='{categoryId}']) input[name$='IsPrimaryCategory']").CheckAsync();

        // The choice box of the variant row is drawn by the script when the value is typed; without the script it comes after the first sending (D-1887).
        ILocator choice = p.Locator("select[name='Input.Variants[0].FirstOptionValueId']");
        if (run.Path == ScriptPath.Scripted)
        {
            await choice.WaitForAsync(new LocatorWaitForOptions { Timeout = 10000 });
        }

        bool choiceBefore = await choice.CountAsync() > 0;
        if (choiceBefore)
        {
            await choice.SelectOptionAsync(new SelectOptionValue { Index = 1 });
        }

        string firstErrors = await SaveAsync(run, "#product-save");
        bool saved = Guid.TryParse(new Uri(p.Url).AbsolutePath.Split('/')[^1], out _);
        if (!saved)
        {
            choice = p.Locator("select[name='Input.Variants[0].FirstOptionValueId']");
            if (await choice.CountAsync() == 0)
            {
                string shown = Spaced(await p.Locator("main").InnerTextAsync());
                throw new InvalidOperationException($"seçenekli ürün reddedildi, seçim kutusu yok: adres {p.Url}; hata [{firstErrors}]; metin {shown[..Math.Min(600, shown.Length)]}");
            }

            await choice.SelectOptionAsync(new SelectOptionValue { Index = 1 });
            firstErrors += " >> " + await SaveAsync(run, "#product-save");
        }

        string id = new Uri(p.Url).AbsolutePath.Split('/')[^1];
        long chosen = Guid.TryParse(id, out Guid productId)
            ? await DataRecord.CountAsync(run.App.Dsn, "SELECT count(*) FROM variants WHERE product_id = @id AND first_option_value_id IS NOT NULL", ("id", productId))
            : 0;
        bool path1 = run.Path == ScriptPath.Scripted ? choiceBefore && saved : !choiceBefore;
        await ObserveAsync("E2E-14", run.Path, run.Engine, run.Page, "seçenekli ürün panelden (D-1887, P1-3)", "betikli yolda seçim kutusu yazılan değerle çizilir ve ürün tek kayıtla açılır; betiksizde kutu ilk açılışta yoktur, ikinci gönderimde ürün kaydolur; varyantın seçeneği yazılır", $"ilk açılışta kutu {choiceBefore}; ilk gönderimde kayıt {saved}; seçenekli varyant {chosen}; hata [{firstErrors}]", path1 && chosen == 1 && Guid.TryParse(id, out _));

        if (Guid.TryParse(id, out _))
        {
            await GoToAsync(run.App, run.Page, "/panel/urunler/" + id);
            await p.Locator("[name='Input.Options[0].Values[1].Value']").FillAsync("Mavi");
            string secondErrors = await SaveAsync(run, "#product-save");
            long values = await DataRecord.CountAsync(run.App.Dsn, "SELECT count(*) FROM option_values v JOIN options o ON o.id = v.option_id WHERE o.product_id = @id", ("id", Guid.Parse(id)));
            await ObserveAsync("E2E-14", run.Path, run.Engine, run.Page, "seçeneğe ikinci değer eklenir", "iki değer kayıtlıdır; hata yok", $"değer sayısı {values}; hata [{secondErrors}]", values == 2 && secondErrors.Length == 0);
            string status = await PublishProductAsync(run, id);
            await ObserveAsync("E2E-15", run.Path, run.Engine, run.Page, "Vazo yayına alınır", "ürün yayında", $"yayın durumu {status}", status == "Published");
        }
    }

    /// <summary>Step 16 (D-1888; P1-3): the type chosen on the form changes its fields with no sending (script) - the file field of the digital type, the capacity label of the service - and the sending shows them without the script.</summary>
    private async Task TypeChangeAsync(FlowRun run, string categoryId)
    {
        IPage p = P(run);
        foreach ((string name, string type, string price) in new[] { ("Desen Paketi", "Digital", "90"), ("Atölye Dersi", "Service", "300") })
        {
            string id = await NewProductAsync(run, name, type, price, type == "Digital" ? string.Empty : "8", categoryId, async () =>
            {
                bool fileShown = await p.Locator("#product-file").IsVisibleAsync();
                bool stockShown = await p.Locator(".product-form__stock").First.IsVisibleAsync();
                string label = (await p.Locator("[data-js=stock-label]").First.InnerTextAsync()).Trim();
                bool changed = type == "Digital" ? fileShown && !stockShown : label == "Kontenjan";
                bool expected = run.Path == ScriptPath.Scripted ? changed : !changed;
                await ObserveAsync("E2E-16", run.Path, run.Engine, run.Page, $"{name}: tip seçilince form (D-1888, P1-3)", run.Path == ScriptPath.Scripted ? "tip seçilince gönderimsiz alanlar değişir (Dijital: dosya alanı görünür, stok gizli; Hizmet: etiket Kontenjan)" : "betiksizde alanlar gönderimden sonra değişir", $"dosya alanı görünür {fileShown}; stok görünür {stockShown}; stok etiketi \"{label}\"", expected);
            });
            string errors = await ErrorTextAsync(run.Page);
            bool saved = Guid.TryParse(id, out _);
            bool fileAfter = await p.Locator("#product-file").IsVisibleAsync();
            IReadOnlyList<string> labelsAfter = await p.Locator("[data-js=stock-label]").AllInnerTextsAsync();
            string labelAfter = labelsAfter.Count > 0 ? labelsAfter[0].Trim() : "etiket yok";
            bool afterOk = type == "Digital" ? fileAfter : labelAfter == "Kontenjan";
            await ObserveAsync("E2E-16", run.Path, run.Engine, run.Page, $"{name}: kayıttan sonra", "ürün kaydedilir; kayıtlı formda tipin alanları görünür", $"adres {new Uri(p.Url).AbsolutePath}; dosya alanı {fileAfter}; etiket \"{labelAfter}\"; hata [{errors}]", saved && afterOk && errors.Length == 0);
        }
    }

    /// <summary>P1-4 (step 8): the hosting location typed on the panel is the one the published privacy notice shows to the visitor.</summary>
    private async Task PrivacyLocationAsync(FlowRun run)
    {
        IResponse? response = await P(run).GotoAsync(run.App.BaseUrl + "/aydinlatma-metni", new PageGotoOptions { WaitUntil = WaitUntilState.Load, Timeout = 30000 });
        string text = Spaced(await P(run).Locator("main").InnerTextAsync());
        await ObserveAsync("E2E-08", run.Path, run.Engine, run.Page, "aydınlatma metni, barındırma konumu (P1-4)", "yayındaki metin panelde yazılan konumu taşır; \"[...]\" boşluk imi yoktur", $"yanıt {response?.Status}; konum metinde {text.Contains("Veriler Türkiye'deki sunucularda tutulur.", StringComparison.Ordinal)}; boşluk imi {text.Contains("[...]", StringComparison.Ordinal)}", response?.Status == 200 && text.Contains("Veriler Türkiye'deki sunucularda tutulur.", StringComparison.Ordinal) && !text.Contains("[...]", StringComparison.Ordinal));
    }

    /// <summary>KK4 (step 31; P1-6): the picture uploaded through the panel is the one the guest's order page shows as the line's thumbnail - every picture of the page measures no more than the thumbnail's side.</summary>
    private async Task OrderPageThumbnailAsync(FlowRun run)
    {
        string key = await DataRecord.ScalarAsync(run.App.Dsn, "SELECT order_access_key FROM orders WHERE contact_email = @e ORDER BY created_at LIMIT 1", ("e", GuestEmail));
        IResponse? response = await P(run).GotoAsync(run.App.BaseUrl + "/siparis/erisim/" + Uri.EscapeDataString(key), new PageGotoOptions { WaitUntil = WaitUntilState.Load, Timeout = 30000 });
        await P(run).WaitForFunctionAsync("() => { const i = document.querySelector('.order-items__image'); return !!i && i.complete && i.naturalWidth > 0; }");
        double[][] sizes = await P(run).EvaluateAsync<double[][]>("() => [...document.querySelectorAll('.order-items__image')].map((i) => { const r = i.getBoundingClientRect(); return [r.width, r.height, i.naturalWidth]; })");
        bool thumbnails = sizes.Length > 0 && sizes.All(s => s[0] is > 0 and <= ThumbnailLargestSide && s[1] is > 0 and <= ThumbnailLargestSide);
        await ObserveAsync("E2E-31", run.Path, run.Engine, run.Page, "müşteri sipariş sayfası, panelden yüklenen görsel (KK4, P1-6)", $"kalem görselleri küçük resimdir (kenarı en çok {ThumbnailLargestSide} px)", $"yanıt {response?.Status}; görsel sayısı {sizes.Length}; boyutlar {string.Join(", ", sizes.Select(s => $"{s[0]}x{s[1]} (kendi {s[2]})"))}", response?.Status == 200 && thumbnails);
    }

    /// <summary>The visitor's storefront (steps 22, 25, 26): the price filter, a search with no result, the contact form, the 404 page.</summary>
    private async Task StorefrontAsync(FlowRun run)
    {
        await using IBrowserContext context = await run.App.ContextAsync(run.Engine, run.Path);
        WatchedPage visitor = await NewPageAsync(context);
        FlowRun v = run with { Page = visitor };
        IPage p = P(v);

        IResponse? category = await p.GotoAsync(v.App.BaseUrl + "/kategori/seramik?maxPrice=170", new PageGotoOptions { WaitUntil = WaitUntilState.Load, Timeout = 30000 });
        string filtered = Spaced(await p.Locator("main").InnerTextAsync());
        await ObserveAsync("E2E-22", v.Path, v.Engine, v.Page, "kategori, fiyat süzgeci", "170 TL'ye kadar süzgeçte Kupa görünür, Tabak (200 TL) görünmez", $"yanıt {category?.Status}; Kupa {filtered.Contains("Kupa", StringComparison.Ordinal)}; Tabak {filtered.Contains("Tabak", StringComparison.Ordinal)}", category?.Status == 200 && filtered.Contains("Kupa", StringComparison.Ordinal) && !filtered.Contains("Tabak", StringComparison.Ordinal));

        IResponse? search = await p.GotoAsync(v.App.BaseUrl + "/arama?q=zzzyyyxxx", new PageGotoOptions { WaitUntil = WaitUntilState.Load, Timeout = 30000 });
        string none = Spaced(await p.Locator("main").InnerTextAsync());
        await ObserveAsync("E2E-22", v.Path, v.Engine, v.Page, "sonuçsuz arama", "sayfa açılır, sonuç yoktur ve ham alan adı görünmez", $"yanıt {search?.Status}; metin [{none[..Math.Min(120, none.Length)]}]", search?.Status == 200 && none.Length > 0 && RawNamesIn(none).Count == 0);

        await GoToAsync(v.App, v.Page, "/iletisim");
        await p.Locator("[name='Input.Name']").FillAsync("Ayşe Müşteri");
        await p.Locator("[name='Input.Email']").FillAsync("ayse.musteri@example.com");
        await p.Locator("[name='Input.Phone']").FillAsync("05321234567");
        ILocator topic = p.Locator("select[name='Input.ContactTopic']");
        if (await topic.CountAsync() > 0)
        {
            await topic.SelectOptionAsync(new SelectOptionValue { Index = 1 });
        }
        else if (await p.Locator("[name='Input.ContactTopic']").CountAsync() > 0)
        {
            await p.Locator("[name='Input.ContactTopic']").FillAsync("Sipariş");
        }

        await p.Locator("[name='Input.Message']").FillAsync("Merhaba, kupanın ölçüsünü öğrenmek istiyorum.");
        string contactBefore = Spaced(await p.Locator("main").InnerTextAsync());
        await PaceAsync(v.Page);
        await NavigateAsync(v.Page, () => p.Locator("form.contact-form button[type=submit]").ClickAsync());
        string sent = Spaced(await p.Locator("#contact-sent").InnerTextAsync());
        await ObserveAsync("E2E-25", v.Path, v.Engine, v.Page, "iletişim formu", "\"Mesajınız firmaya iletildi\" der; firma telefonu 0 ile başlayan biçimli yazılır", $"onay [{sent}]; firma telefonu biçimli {contactBefore.Contains("0212 555 00 00", StringComparison.Ordinal)}", sent.Contains("Mesajınız firmaya iletildi", StringComparison.Ordinal) && contactBefore.Contains("0212 555 00 00", StringComparison.Ordinal));

        IResponse? missing = await p.GotoAsync(v.App.BaseUrl + "/olmayan-sayfa-xyz", new PageGotoOptions { WaitUntil = WaitUntilState.Load, Timeout = 30000 });
        string notFound = Spaced(await p.Locator("main").InnerTextAsync());
        await ObserveAsync("E2E-26", v.Path, v.Engine, v.Page, "404 sayfası", "404 döner; dönüş yolları ve kategoriler görünür", $"yanıt {missing?.Status}; Seramik {notFound.Contains("Seramik", StringComparison.Ordinal)}", missing?.Status == 404 && notFound.Contains("Seramik", StringComparison.Ordinal));
    }

    /// <summary>The catalogue, content and storefront group that follows the customers' orders (steps 6, 14, 16, 8 P1-4, 22, 25, 26 and KK4).</summary>
    private async Task CatalogueExtrasAsync(FlowRun run)
    {
        string seramik = await DataRecord.ScalarAsync(run.App.Dsn, "SELECT id FROM categories WHERE name = 'Seramik'");
        await IbanMailAsync(run);
        await PrivacyLocationAsync(run);
        await OrderPageThumbnailAsync(run);
        await OptionProductAsync(run, seramik);
        await TypeChangeAsync(run, seramik);
        await ExemptProductAsync(run, seramik);
        await CorporateContentAsync(run);
        await HomeAndMenuAsync(run);
        await VisitorPagesAsync(run);
        await StorefrontAsync(run);
    }

    private static string Day(int offset) => BrowserSeed.TurkeyToday.AddDays(offset).ToString("yyyy-MM-dd", System.Globalization.CultureInfo.InvariantCulture);

    /// <summary>Step 10 (P2-4): with no brand name typed yet, the storefront's top-left shows the firm's business name from the identity, not the domain name. A run of its own: the main flow types the brand first.</summary>
    [Theory]
    [MemberData(nameof(Ways))]
    public async Task TheStorefront_WithNoBrandName_ShowsTheBusinessName_Step10(string engine, ScriptPath path)
    {
        await using BrowserHost app = await Host.FreshEmptyAsync();
        await BrowserSeed.NewAdminWithPasswordAsync(app.Dsn, AdminEmail, AdminPassword);
        await using IBrowserContext context = await app.ContextAsync(engine, path);
        WatchedPage page = await NewPageAsync(context);
        await GoToAsync(app, page, "/panel/giris");
        await page.Page.Locator("[name='Input.Email']").FillAsync(AdminEmail);
        await page.Page.Locator("[name='Input.Password']").FillAsync(AdminPassword);
        await NavigateAsync(page, () => page.Page.Locator("form button.button--primary[type=submit]").ClickAsync());
        FlowRun run = new(app, page, engine, path, []);
        await SetupSalesAsync(run);
        IPage p = P(run);
        await GoToAsync(app, page, "/");
        string header = Spaced(await p.Locator("header").First.InnerTextAsync());
        await ObserveAsync("E2E-10", path, engine, page, "marka adı yokken vitrin (P2-4)", "üst bölümde firma kimliğindeki işletme adı \"Demo Atölye\" yazar", $"üst bölüm [{header[..Math.Min(120, header.Length)]}]", header.Contains("Demo Atölye", StringComparison.Ordinal));
        Assert.True(Failures.Count == 0, string.Join(" || ", Failures));
    }

    /// <summary>Step 23 (P1-5): a product with a withdrawal exemption, made on the form, shows the exemption and its reason on its page; a product without one shows no such line.</summary>
    private async Task ExemptProductAsync(FlowRun run, string categoryId)
    {
        IPage p = P(run);
        string id = await NewProductAsync(run, "Isimli Kupa", "Physical", "180", "10", categoryId, async () =>
        {
            await p.Locator("select[name='Input.WithdrawalExemptionReason']").SelectOptionAsync(new SelectOptionValue { Value = "MadeToOrder" });
            await p.Locator("[name='Input.ShippingPeriod']").FillAsync("7");
        });
        string errors = await ErrorTextAsync(run.Page);
        bool saved = Guid.TryParse(id, out _);
        string status = saved ? await PublishProductAsync(run, id) : "kayıt yok";
        string reason = saved ? await DataRecord.ScalarAsync(run.App.Dsn, "SELECT withdrawal_exemption_reason FROM products WHERE id = @id", ("id", Guid.Parse(id))) : string.Empty;
        await ObserveAsync("E2E-16", run.Path, run.Engine, run.Page, "Isimli Kupa: cayma istisnası panelden", "ürün istisnalı kaydedilir ve yayına alınır", $"istisna {reason}; yayın {status}; hata [{errors}]", saved && reason == "MadeToOrder" && status == "Published" && errors.Length == 0);
    }

    /// <summary>Step 17: the coupons - a percentage coupon, a fixed one with no minimum basket amount (refused in words), then with one.</summary>
    private async Task CouponsAsync(FlowRun run)
    {
        IPage p = P(run);
        await GoToAsync(run.App, run.Page, "/panel/kuponlar/yeni");
        string formText = Spaced(await p.Locator("main").InnerTextAsync());
        await ObserveAsync("E2E-17", run.Path, run.Engine, run.Page, "kupon formu, asgari tutar etiketi (P2-5)", "etiket \"Asgari sepet tutarı\"dır, \"zorunlu (isteğe bağlı)\" çelişkisi yoktur; koşul ipucu olarak yazılır", $"etiket {formText.Contains("Asgari sepet tutarı", StringComparison.Ordinal)}; çelişki {formText.Contains("zorunlu (isteğe bağlı)", StringComparison.Ordinal)}; ipucu {formText.Contains("Sabit tutarlı kuponda zorunludur; yüzdesel kuponda boş bırakılabilir.", StringComparison.Ordinal)}", formText.Contains("Asgari sepet tutarı", StringComparison.Ordinal) && !formText.Contains("zorunlu (isteğe bağlı)", StringComparison.Ordinal) && !formText.Contains("Asgari sepet tutarı —", StringComparison.Ordinal) && formText.Contains("Sabit tutarlı kuponda zorunludur; yüzdesel kuponda boş bırakılabilir.", StringComparison.Ordinal));
        await p.Locator("[name='Input.Code']").FillAsync("HOSGELDIN10");
        await p.Locator("[name='Input.CouponType']").SelectOptionAsync(new SelectOptionValue { Value = "Percentage" });
        await p.Locator("[name='Input.Percentage']").FillAsync("10");
        await p.Locator("[name='Input.StartDate']").FillAsync(Day(-1));
        await p.Locator("[name='Input.EndDate']").FillAsync(Day(30));
        await p.Locator("[name='Input.TotalUsageLimit']").FillAsync("100");
        string percentErrors = await SaveAsync(run, "#coupon-form form");

        await GoToAsync(run.App, run.Page, "/panel/kuponlar/yeni");
        await p.Locator("[name='Input.Code']").FillAsync("SABIT50");
        await p.Locator("[name='Input.CouponType']").SelectOptionAsync(new SelectOptionValue { Value = "Amount" });
        await p.Locator("[name='Input.Amount']").FillAsync("50");
        await p.Locator("[name='Input.StartDate']").FillAsync(Day(-1));
        await p.Locator("[name='Input.EndDate']").FillAsync(Day(30));
        await p.Locator("[name='Input.TotalUsageLimit']").FillAsync("100");
        string noMinimum = await SaveAsync(run, "#coupon-form form");
        long afterRefusal = await DataRecord.CountAsync(run.App.Dsn, "SELECT count(*) FROM coupons WHERE code = 'SABIT50'");
        await ObserveAsync("E2E-17", run.Path, run.Engine, run.Page, "sabit tutarlı kupon, asgari tutarsız", "\"Asgari sepet tutarı\" hatası görünen etiketle; kupon yazılmaz; ham alan adı yok", $"hata [{noMinimum}]; SABIT50 kaydı {afterRefusal}", noMinimum.Contains("Asgari sepet tutarı", StringComparison.Ordinal) && afterRefusal == 0 && RawNamesIn(noMinimum).Count == 0);
        await p.Locator("[name='Input.MinimumBasketAmount']").FillAsync("500");
        string withMinimum = await SaveAsync(run, "#coupon-form form");
        long coupons = await DataRecord.CountAsync(run.App.Dsn, "SELECT count(*) FROM coupons");
        await GoToAsync(run.App, run.Page, "/panel/kuponlar");
        string list = Spaced(await p.Locator("#coupon-list").InnerTextAsync());
        await ObserveAsync("E2E-17", run.Path, run.Engine, run.Page, "iki kupon kaydedilir, listede görünür", "HOSGELDIN10 ve SABIT50 yazılır; listede iki kod; hata yok", $"kupon {coupons}; hata [{percentErrors}] [{withMinimum}]; liste [{list[..Math.Min(160, list.Length)]}]", coupons == 2 && list.Contains("HOSGELDIN10", StringComparison.Ordinal) && list.Contains("SABIT50", StringComparison.Ordinal) && percentErrors.Length == 0 && withMinimum.Length == 0);
    }

    /// <summary>Saves a new content record's form (the caller has filled it), returns the record's id; throws with the page's error text when the save stays on the empty form.</summary>
    private static async Task<string> SaveContentAsync(FlowRun run)
    {
        string errors = await SaveAsync(run, "#content-save");
        string id = new Uri(P(run).Url).AbsolutePath.Split('/')[^1];
        if (!Guid.TryParse(id, out _))
        {
            throw new InvalidOperationException($"içerik kaydı yazılmadı: adres {P(run).Url}; hata [{errors}]");
        }

        return id;
    }

    private static async Task PublishContentAsync(FlowRun run) => await SendAsync(run.Page, "#content-move", "button[type=submit]");

    /// <summary>Step 18 and 24: the corporate content - About, two services (one on the home page, one linked to a product), a reference, two questions, a branch, a general page in the menu, the announcement; each saved, then published.</summary>
    private async Task CorporateContentAsync(FlowRun run)
    {
        IPage p = P(run);
        const string twoParagraphs = "Birinci paragraf metni burada.\n\nİkinci paragraf metni burada.";

        await GoToAsync(run.App, run.Page, "/panel/kurumsal-icerik/hakkimizda/yeni");
        await p.Locator("[name='Input.ShortIntroduction']").FillAsync("Demo Atölye, el yapımı seramik üretir.");
        await p.Locator("[name='Input.LongText']").FillAsync(twoParagraphs);
        await SaveContentAsync(run);
        await PublishContentAsync(run);

        string offeringId = string.Empty;
        foreach ((string name, bool home) in new[] { ("Özel Sipariş Atölyesi", true), ("Tamir Hizmeti", false) })
        {
            await GoToAsync(run.App, run.Page, "/panel/kurumsal-icerik/hizmet/yeni");
            await p.Locator("[name='Input.Name']").FillAsync(name);
            await p.Locator("[name='Input.ShortDescription']").FillAsync(name + " kısa açıklaması.");
            await p.Locator("[name='Input.Text']").FillAsync(twoParagraphs);
            if (home)
            {
                await p.Locator("#content-homepage-mark").CheckAsync();
            }

            string id = await SaveContentAsync(run);
            if (home)
            {
                offeringId = id;
                await p.Locator("#content-product-search").FillAsync("Kupa");
                await PaceAsync(run.Page);
                await NavigateAsync(run.Page, () => p.Locator("#content-products button[formaction*='SearchProducts']").ClickAsync());
                ILocator hit = p.Locator("#content-product-hits input[name='Input.AddProducts']");
                if (await hit.CountAsync() > 0)
                {
                    await hit.First.CheckAsync();
                }

                await SaveAsync(run, "#content-save");
            }

            await PublishContentAsync(run);
        }

        await GoToAsync(run.App, run.Page, "/panel/kurumsal-icerik/referans/yeni");
        await p.Locator("[name='Input.Title']").FillAsync("Otel Seti Projesi");
        await p.Locator("[name='Input.Text']").FillAsync("Bir otel için üretilen tabak seti.");
        await SaveContentAsync(run);
        await PublishContentAsync(run);

        foreach ((string q, string a) in new[] { ("Kargo ne kadar sürer?", "Siparişler iki iş gününde kargoya verilir."), ("İade nasıl yapılır?", "Cayma hakkınızı sipariş sayfasından kullanabilirsiniz.") })
        {
            await GoToAsync(run.App, run.Page, "/panel/kurumsal-icerik/sss/yeni");
            await p.Locator("[name='Input.Question']").FillAsync(q);
            await p.Locator("[name='Input.Answer']").FillAsync(a);
            await SaveContentAsync(run);
            await PublishContentAsync(run);
        }

        await GoToAsync(run.App, run.Page, "/panel/kurumsal-icerik/sube/yeni");
        await p.Locator("[name='Input.Name']").FillAsync("Çankaya Şubesi");
        await PickProvinceAsync(p.Locator("select[name='Input.ProvinceId']"));
        await p.Locator("[name='Input.District']").FillAsync("Çankaya");
        await p.Locator("[name='Input.AddressLine']").FillAsync("Atölye Sok. 5");
        await p.Locator("[name='Input.Phone']").FillAsync("02125550001");
        await p.Locator("[name='Input.WorkingHours']").FillAsync("Hafta içi 09:00-18:00");
        await p.Locator("[name='Input.MapUrl']").FillAsync("https://maps.example.com/demo");
        await SaveContentAsync(run);
        await PublishContentAsync(run);

        await GoToAsync(run.App, run.Page, "/panel/kurumsal-icerik/sayfa/yeni");
        await p.Locator("[name='Input.Title']").FillAsync("Bakım Rehberi");
        await p.Locator("[name='Input.Text']").FillAsync(twoParagraphs);
        await p.Locator("#content-menu-mark").CheckAsync();
        await SaveContentAsync(run);
        await PublishContentAsync(run);

        await GoToAsync(run.App, run.Page, "/panel/kurumsal-icerik/duyuru/yeni");
        await p.Locator("[name='Input.Text']").FillAsync("Aralık kampanyası başladı.");
        await p.Locator("[name='Input.LinkUrl']").FillAsync("https://example.com/kampanya");
        await p.Locator("[name='Input.StartDate']").FillAsync(Day(-1));
        await p.Locator("[name='Input.EndDate']").FillAsync(Day(30));
        await SaveContentAsync(run);
        await PublishContentAsync(run);

        long Published(string table) => DataRecord.CountAsync(run.App.Dsn, $"SELECT count(*) FROM {table} WHERE publish_status = 'Published'").GetAwaiter().GetResult();
        long linked = await DataRecord.CountAsync(run.App.Dsn, "SELECT count(*) FROM offering_products WHERE offering_id = @id", ("id", Guid.Parse(offeringId)));
        string counts = $"hakkımızda {Published("about_pages")}; hizmet {Published("offerings")}; referans {Published("portfolio_items")}; sss {Published("faq_items")}; şube {Published("branches")}; sayfa {Published("custom_pages")}; duyuru {Published("announcements")}; ürün bağı {linked}";
        bool all = Published("about_pages") == 1 && Published("offerings") == 2 && Published("portfolio_items") == 1 && Published("faq_items") == 2 && Published("branches") == 1 && Published("custom_pages") == 1 && Published("announcements") == 1 && linked >= 1;
        await ObserveAsync("E2E-18", run.Path, run.Engine, run.Page, "kurumsal içerik panelden yazılır ve yayına alınır (adım 18)", "hakkımızda, iki hizmet (biri ürüne bağlı), referans, iki soru, şube, genel sayfa ve duyuru yayında", counts, all);
    }

    /// <summary>Steps 19 and 20: the home page and menu - the layout, an address with no scheme refused in words with the entries kept, then the links; the panel's home then has no warning and no setup list.</summary>
    private async Task HomeAndMenuAsync(FlowRun run)
    {
        IPage p = P(run);
        await GoToAsync(run.App, run.Page, "/panel/ana-sayfa-ve-menu");
        await p.Locator("#layout-store-first").CheckAsync();
        await p.Locator("[name='Input.SocialLinks[0].Url']").FillAsync("instagram.com/demoatolye");
        await p.Locator("[name='Input.WhatsAppNumber']").FillAsync("05321234567");
        string refused = await SaveAsync(run, "main form.form");
        string kept = await p.Locator("[name='Input.SocialLinks[0].Url']").InputValueAsync();
        await ObserveAsync("E2E-19", run.Path, run.Engine, run.Page, "şemasız bağlantı (adım 19)", "\"http:// ya da https://\" hatası; yazılan adres korunur; ham alan adı yok", $"hata [{refused}]; korunan [{kept}]", refused.Contains("https://", StringComparison.Ordinal) && kept == "instagram.com/demoatolye" && RawNamesIn(refused).Count == 0);
        await p.Locator("[name='Input.SocialLinks[0].Url']").FillAsync("https://instagram.com/demoatolye");
        string saved = await SaveAsync(run, "main form.form");
        long links = await DataRecord.CountAsync(run.App.Dsn, "SELECT count(*) FROM social_links WHERE url = 'https://instagram.com/demoatolye'");
        string layout = await DataRecord.ScalarAsync(run.App.Dsn, "SELECT count(*)::text FROM social_links");
        await ObserveAsync("E2E-19", run.Path, run.Engine, run.Page, "ana sayfa ve menü kaydedilir", "Instagram bağlantısı yazılır; hata yok", $"bağlantı {links}; toplam {layout}; hata [{saved}]", links == 1 && saved.Length == 0);

        await GoToAsync(run.App, run.Page, "/panel");
        long warnings = await p.Locator("#home-warnings").CountAsync();
        long checklist = await p.Locator("#setup-checklist").CountAsync();
        string home = Spaced(await p.Locator("main").InnerTextAsync());
        await ObserveAsync("E2E-20", run.Path, run.Engine, run.Page, "kurulum sonrası panel (adım 20)", "uyarı bölümü ve kurulum listesi yoktur", $"uyarı {warnings}; liste {checklist}; metin [{home[..Math.Min(200, home.Length)]}]", warnings == 0 && checklist == 0);
    }

    /// <summary>Steps 21 (announcement, social links), 23 (the exemption on the product page) and 24 (paragraphs of the content pages), read by a visitor.</summary>
    private async Task VisitorPagesAsync(FlowRun run)
    {
        await using IBrowserContext context = await run.App.ContextAsync(run.Engine, run.Path);
        WatchedPage visitor = await NewPageAsync(context);
        FlowRun v = run with { Page = visitor };
        IPage p = P(v);

        await GoToAsync(v.App, v.Page, "/");
        string band = Spaced(await p.Locator(".announcement").First.InnerTextAsync());
        string bandLink = await p.Locator(".announcement a").First.GetAttributeAsync("href") ?? string.Empty;
        long instagram = await p.Locator(".social-list a[href='https://instagram.com/demoatolye']").CountAsync();
        long whatsApp = await p.Locator(".social-list a[href*='wa.me']").CountAsync();
        await ObserveAsync("E2E-21", v.Path, v.Engine, v.Page, "ziyaretçi ana sayfası: duyuru ve sosyal bağlantılar (adım 21)", "duyuru bandı metni ve bağlantısıyla görünür; Instagram ve WhatsApp bağlantıları var", $"bant [{band}]; bağlantı {bandLink}; Instagram {instagram}; WhatsApp {whatsApp}", band.Contains("Aralık kampanyası", StringComparison.Ordinal) && bandLink == "https://example.com/kampanya" && instagram >= 1 && whatsApp >= 1);

        string exempt = await DataRecord.ScalarAsync(v.App.Dsn, "SELECT slug FROM products WHERE name = 'Isimli Kupa'");
        await GoToAsync(v.App, v.Page, "/urun/" + exempt);
        string line = Spaced(await p.Locator(".delivery__exemption").First.InnerTextAsync());
        string plain = await DataRecord.ScalarAsync(v.App.Dsn, "SELECT slug FROM products WHERE name = 'Kupa'");
        await GoToAsync(v.App, v.Page, "/urun/" + plain);
        long plainLines = await p.Locator(".delivery__exemption").CountAsync();
        await ObserveAsync("E2E-23", v.Path, v.Engine, v.Page, "ürün sayfasında cayma istisnası (P1-5, adım 23)", "istisnalı üründe \"Cayma hakkı yoktur\" ve sebebi yazar; istisnasız üründe satır yoktur", $"satır [{line}]; istisnasız üründe satır {plainLines}", line.Contains("Cayma hakkı yoktur", StringComparison.Ordinal) && line.Contains("tüketicinin istekleri", StringComparison.Ordinal) && plainLines == 0);

        string service = await DataRecord.ScalarAsync(v.App.Dsn, "SELECT slug FROM offerings WHERE name = 'Özel Sipariş Atölyesi'");
        foreach ((string path, string title) in new[] { ("/hakkimizda", "Hakkımızda"), ("/hizmet/" + service, "Hizmet"), ("/sayfa/" + await DataRecord.ScalarAsync(v.App.Dsn, "SELECT slug FROM custom_pages LIMIT 1"), "Genel sayfa") })
        {
            IResponse? response = await p.GotoAsync(v.App.BaseUrl + path, new PageGotoOptions { WaitUntil = WaitUntilState.Load, Timeout = 30000 });
            IReadOnlyList<string> paragraphs = await p.Locator(".content-page__body p").AllInnerTextsAsync();
            bool split = paragraphs.Any(t => t.Contains("Birinci paragraf", StringComparison.Ordinal) && !t.Contains("İkinci paragraf", StringComparison.Ordinal)) && paragraphs.Any(t => t.Contains("İkinci paragraf", StringComparison.Ordinal) && !t.Contains("Birinci paragraf", StringComparison.Ordinal));
            await ObserveAsync("E2E-24", v.Path, v.Engine, v.Page, $"{title} sayfası, paragraflar (P1-7, adım 24)", "iki paragraf ayrı paragraf öğeleridir", $"yanıt {response?.Status}; paragraf sayısı {paragraphs.Count}", response?.Status == 200 && split);
        }

        string serviceSlug = service;
        await p.GotoAsync(v.App.BaseUrl + "/hizmet/" + serviceSlug, new PageGotoOptions { WaitUntil = WaitUntilState.Load, Timeout = 30000 });
        string related = Spaced(await p.Locator("main").InnerTextAsync());
        await ObserveAsync("E2E-24", v.Path, v.Engine, v.Page, "hizmet sayfasında bağlı ürün (adım 24)", "\"İlgili ürünler\" bölümünde Kupa görünür", $"bölüm {related.Contains("İlgili ürünler", StringComparison.Ordinal)}; Kupa {related.Contains("Kupa", StringComparison.Ordinal)}", related.Contains("İlgili ürünler", StringComparison.Ordinal) && related.Contains("Kupa", StringComparison.Ordinal));
    }
}
