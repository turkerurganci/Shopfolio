using System.Text.RegularExpressions;

using Microsoft.Playwright;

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
    private static async Task<long> AttachPictureAsync(FlowRun run, string productId)
    {
        IPage p = P(run);
        await GoToAsync(run.App, run.Page, "/panel/urunler/" + productId);
        await p.Locator("#product-image-file").SetInputFilesAsync(new FilePayload { Name = "urun.png", MimeType = "image/png", Buffer = BrowserSeed.LargePictureBytes() });
        await PaceAsync(run.Page);
        await NavigateAsync(run.Page, () => p.Locator("#product-images button[name='Input.ImageTarget']").ClickAsync(), 60000);
        ILocator alt = p.Locator("[name='Input.Images[0].AltText']");
        if (await alt.CountAsync() > 0 && (await alt.InputValueAsync()).Length == 0)
        {
            await alt.FillAsync("Ürün görseli");
        }

        await SaveAsync(run, "#product-save", "button[type=submit]:not([formaction])");
        return await DataRecord.CountAsync(run.App.Dsn, "SELECT count(*) FROM product_images WHERE product_id = @id", ("id", Guid.Parse(productId)));
    }

    /// <summary>Step 6: the e-mail the first IBAN makes - every administrator is told, with the last four digits (the mail is queued as a F-5 dispatch; the outbox sends it a few seconds later).</summary>
    private async Task IbanMailAsync(FlowRun run)
    {
        long queued = await DataRecord.CountAsync(run.App.Dsn, "SELECT count(*) FROM dispatch_records WHERE dispatch_type::text = 'F5' AND recipient_email = @e AND event_values::text LIKE '%1326%'", ("e", AdminEmail));
        await ObserveAsync("E2E-06", run.Path, run.Engine, run.Page, "IBAN bildirimi", "yöneticiye \"IBAN girildi, son dört hane 1326\" bildirimi kuyruğa yazılır", $"F-5 kaydı {queued}", queued >= 1);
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
        await StorefrontAsync(run);
    }
}
