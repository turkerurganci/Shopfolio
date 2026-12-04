using Microsoft.Playwright;

namespace Shopfolio.IntegrationTests.Browser;

/// <summary>
/// T609 part B, the second demo's scenarios (<c>DEMO_E2E_F6_2</c>; K-1651 "the main flow's browser test gets three scenarios"), run inside the main flow on the data the flow made from the empty installation:
/// (b) a picture uploaded to the gallery and the product published without "Kaydet" - the storefront shows it (Y2, step 23); (c) the paying step opened by the member of step 28, whose address is saved -
/// the form's and the contract's previews carry the recipient and the address before anything is done (Y3, step 30). With them the product form's small findings of step 13: the origin's requirement
/// word (P2-15) and, with the script, the option choice of a row "Varyant ekle" adds to the flow's option product (P2-14).
/// </summary>
public sealed partial class EndToEndFlowTests
{
    /// <summary>The product the scenario (b) makes; the flow's option product of step 14 is "Vazo".</summary>
    private const string UnsavedPictureProduct = "Sürahi";

    /// <summary>Scenarios (b) and (c) of T609 with the product form's findings of step 13 (P2-14, P2-15); called once by the main flow after the catalogue group.</summary>
    private async Task UnsavedPictureAndFirstPreviewAsync(FlowRun run)
    {
        await ProductFormRowsAsync(run);
        await UnsavedPictureAsync(run);
        await FirstPreviewAsync(run);
    }

    /// <summary>Step 13 (P2-15, P2-14): the origin's requirement word follows the type; with the script, "Varyant ekle" on a form whose option fields are filled adds a row that offers the option values.</summary>
    private async Task ProductFormRowsAsync(FlowRun run)
    {
        IPage p = P(run);
        await GoToAsync(run.App, run.Page, "/panel/urunler/yeni");
        await p.Locator("select[name='Input.ProductType']").SelectOptionAsync(new SelectOptionValue { Value = "Physical" });
        string originLabel = Flat(await p.Locator("label[for='Input_OriginCountryId']").InnerTextAsync());
        await ObserveAsync("E2E-13", run.Path, run.Engine, run.Page, "fiziksel ürün formu, üretim yeri etiketi (P2-15)", "\"Üretim yeri (zorunlu)\" yazar, \"(isteğe bağlı)\" yazmaz", $"etiket [{originLabel}]", originLabel.Contains("(zorunlu)", StringComparison.Ordinal) && !originLabel.Contains("isteğe bağlı", StringComparison.Ordinal));
        if (run.Path != ScriptPath.Scripted)
        {
            return;
        }

        await p.Locator("select[name='Input.ProductType']").SelectOptionAsync(new SelectOptionValue { Value = "Digital" });
        string digitalLabel = Flat(await p.Locator("label[for='Input_OriginCountryId']").InnerTextAsync());
        await ObserveAsync("E2E-13", run.Path, run.Engine, run.Page, "tip Dijital seçilince üretim yeri etiketi (P2-15)", "\"(isteğe bağlı)\" yazar", $"etiket [{digitalLabel}]", digitalLabel.Contains("isteğe bağlı", StringComparison.Ordinal));

        // A new product: the option typed, then "Varyant ekle".
        await p.Locator("select[name='Input.ProductType']").SelectOptionAsync(new SelectOptionValue { Value = "Physical" });
        await p.Locator("[name='Input.Options[0].Name']").FillAsync("Renk");
        await p.Locator("[name='Input.Options[0].Values[0].Value']").FillAsync("Mavi");
        (int newFirst, int newAdded) = await AddVariantRowAsync(p, "Mavi");
        await ObserveAsync("E2E-13", run.Path, run.Engine, run.Page, "yeni ürün, seçenek yazılı, \"Varyant ekle\" (P2-14)", "eklenen satırda da seçenek değeri kutusu vardır ve yazılan değeri (Mavi) sunar; seçenek alanı yeniden değiştirilmez", $"ilk satırda Mavi {newFirst}; eklenen satırda Mavi {newAdded}", newFirst == 1 && newAdded == 1);

        // The flow's option product of step 14 (saved options Kırmızı and Mavi): its form opens with the option fields filled, then "Varyant ekle" - the demo's step.
        string vazo = await DataRecord.ScalarAsync(run.App.Dsn, "SELECT id FROM products WHERE name = 'Vazo'");
        await GoToAsync(run.App, run.Page, "/panel/urunler/" + vazo);
        (int savedFirst, int savedAdded) = await AddVariantRowAsync(p, "Mavi");
        await ObserveAsync("E2E-13", run.Path, run.Engine, run.Page, "seçenekli kayıtlı ürün (Vazo), \"Varyant ekle\" (P2-14)", "eklenen satırda seçenek değeri kutusu vardır ve kayıtlı değerleri (Mavi) sunar", $"ilk satırda Mavi {savedFirst}; eklenen satırda Mavi {savedAdded}", savedFirst == 1 && savedAdded == 1);
    }

    /// <summary>Presses "Varyant ekle" once and counts the option <paramref name="value"/> in the choice box of the first row and of the added (last) row.</summary>
    private static async Task<(int First, int Added)> AddVariantRowAsync(IPage p, string value)
    {
        int rowsBefore = await p.Locator("#product-variant-entries > [data-js='row']").CountAsync();
        await p.Locator("button[data-js=row-add][data-template=product-variant-template]").ClickAsync();
        await p.Locator($"[name='Input.Variants[{rowsBefore}].SKU']").WaitForAsync(new LocatorWaitForOptions { State = WaitForSelectorState.Attached });
        // The script fills the added row's choice after the press (product-form.js syncVariantChoices): wait until the row offers as many choices as the first row. A row that never does
        // (the finding) is observed as it stands, so the wait ends and the observation below records it.
        try
        {
            await p.WaitForFunctionAsync(
                "index => { const choices = i => document.querySelector(`select[name='Input.Variants[${i}].FirstOptionValueId']`)?.options.length ?? 0; return choices(index) > 0 && choices(index) === choices(0); }",
                rowsBefore,
                new PageWaitForFunctionOptions { Timeout = 5000 });
        }
        catch (TimeoutException)
        {
            // The row did not get the choices; the counts below show what it offers.
        }

        int added = await p.Locator($"select[name='Input.Variants[{rowsBefore}].FirstOptionValueId'] option", new PageLocatorOptions { HasText = value }).CountAsync();
        int first = await p.Locator("select[name='Input.Variants[0].FirstOptionValueId'] option", new PageLocatorOptions { HasText = value }).CountAsync();
        return (first, added);
    }

    /// <summary>Scenario (b), step 23 (Y2): the product's variant is published, a picture is uploaded to the gallery and the product is published at once - no "Kaydet" in between.</summary>
    private async Task UnsavedPictureAsync(FlowRun run)
    {
        IPage p = P(run);
        string seramik = await DataRecord.ScalarAsync(run.App.Dsn, "SELECT id FROM categories WHERE name = 'Seramik'");
        string id = await NewProductAsync(run, UnsavedPictureProduct, "Physical", "320", "5", seramik);
        await GoToAsync(run.App, run.Page, "/panel/urunler/" + id);
        await SendAsync(run.Page, "#product-variants form:has(input[name='Input.PublishStatus'][value='Published'])", "button[type=submit]");
        await GoToAsync(run.App, run.Page, "/panel/urunler/" + id);
        await p.Locator("#product-image-file").SetInputFilesAsync(new FilePayload { Name = "surahi.png", MimeType = "image/png", Buffer = BrowserSeed.LargePictureBytes() });
        await PaceAsync(run.Page);
        await NavigateAsync(run.Page, () => p.Locator("#product-images button[name='Input.ImageTarget']").ClickAsync(), 60000);
        int thumbnails = await p.Locator("#product-images img").CountAsync();
        string unsavedNote = Flat(await p.Locator(".product-form__side").InnerTextAsync());
        // The button by its visible words, as the demo pressed it - whichever form the page draws it in (the save form's button with unsaved entries, its own form without).
        await SendAsync(run.Page, ".product-form__side", "button:text-is('Yayına al')");
        string publishErrors = await ErrorTextAsync(run.Page);
        run.RawNames.AddRange(RawNamesIn(publishErrors));
        string status = await DataRecord.ScalarAsync(run.App.Dsn, "SELECT publish_status FROM products WHERE id = @id", ("id", Guid.Parse(id)));
        long pictures = await DataRecord.CountAsync(run.App.Dsn, "SELECT count(*) FROM product_images WHERE product_id = @id", ("id", Guid.Parse(id)));
        string slug = await DataRecord.ScalarAsync(run.App.Dsn, "SELECT slug FROM products WHERE id = @id", ("id", Guid.Parse(id)));
        await GoToAsync(run.App, run.Page, "/urun/" + slug);
        int shownPictures = await p.Locator("main img[src*='/gorsel/']").CountAsync();
        await ObserveAsync(
            "E2E-23",
            run.Path,
            run.Engine,
            run.Page,
            "görsel yüklenir, Kaydet'e basılmadan \"Yayına al\" (Y2, KK3, KK4)",
            "ürün yayına alınır, görsel ürüne bağlanır ve vitrinde ürün sayfasında görünür; formda kaydedilmemiş değişiklik notu vardır",
            $"yüklemeden sonra küçük resim {thumbnails}; not {unsavedNote.Contains("kaydedilmemiş", StringComparison.Ordinal)}; durum {status}; ürünün görsel kaydı {pictures}; vitrinde görsel {shownPictures}; hata [{publishErrors}]",
            thumbnails >= 1 && status == "Published" && pictures == 1 && shownPictures >= 1 && publishErrors.Length == 0);
    }

    /// <summary>
    /// Scenario (c), step 30 (Y3): the member of step 28 (her address saved in the book) signs in again, puts the product of (b) in the cart and opens the paying step - and does nothing: the previews carry
    /// the recipient and the address of the chosen entry - the delivery line, the billing line and the contract's buyer. Then she ticks the consents only and confirms: the order's page shows the same
    /// buyer block the preview she confirmed showed (T609 düzeltme 1, B1: the confirmed text is the kept text).
    /// </summary>
    private async Task FirstPreviewAsync(FlowRun run)
    {
        await using IBrowserContext context = await run.App.ContextAsync(run.Engine, run.Path);
        WatchedPage member = await NewPageAsync(context);
        FlowRun m = run with { Page = member };
        IPage mp = P(m);
        await GoToAsync(m.App, m.Page, "/giris");
        await mp.Locator("[name='Input.Email']").FillAsync(MemberEmail);
        await mp.Locator("[name='Input.Password']").FillAsync("Uzun-Sifre-2026");
        await NavigateAsync(m.Page, () => mp.Locator("form:has([name='Input.Email']) button.button--primary").First.ClickAsync());
        await AddToCartAsync(m, UnsavedPictureProduct);
        await GoToAsync(m.App, m.Page, "/odeme");
        long chosen = await mp.Locator("input[type=radio][name=AddressBookId]:checked:not([value=''])").CountAsync();
        string preInformation = Flat(await mp.Locator("[aria-labelledby=checkout-pre-information] pre").InnerTextAsync());
        string contract = Flat(await mp.Locator("[aria-labelledby=checkout-distance-sales] pre").InnerTextAsync());
        string delivery = Between(preInformation, "Teslimat bilgileri:", "Fatura bilgileri:");
        string billing = Between(preInformation, "Fatura bilgileri:", "E-posta:");
        string buyer = Between(contract, "ALICI:", "Teslimat:");
        bool deliveryFilled = delivery.Contains("Ayşe Müşteri", StringComparison.Ordinal) && delivery.Contains("Atatürk Cad. 5", StringComparison.Ordinal);
        bool billingFilled = billing.Contains("Ayşe Müşteri", StringComparison.Ordinal) && billing.Contains("Atatürk Cad. 5", StringComparison.Ordinal);
        bool buyerFilled = buyer == "Ayşe Müşteri";
        bool contractFilled = contract.Contains("Atatürk Cad. 5", StringComparison.Ordinal);
        await ObserveAsync(
            "E2E-30",
            m.Path,
            m.Engine,
            m.Page,
            "kayıtlı adresli üye ödeme adımını açar, hiçbir işlem yapmaz (Y3, KK5, KK6)",
            "kayıtlı adres seçili gelir; Ön Bilgilendirme Formu önizlemesinde teslimat ve fatura satırı alıcının adı ve adresiyle dolu, Mesafeli Satış Sözleşmesinde \"ALICI: Ayşe Müşteri\" (\"Fatura bilgileri: , , /\" ve boş \"ALICI:\" yok)",
            $"seçili kayıtlı adres {chosen}; teslimat [{delivery}]; fatura [{billing}]; MSS ALICI [{buyer}]; MSS adres {contractFilled}",
            chosen == 1 && deliveryFilled && billingFilled && buyerFilled && contractFilled);

        // The same member ticks the consents only and confirms: the order's page shows the buyer block of the form and the buyer of the contract as the preview she confirmed showed them.
        ILocator boxes = mp.Locator(".consents input[type=checkbox]");
        for (int i = 0; i < await boxes.CountAsync(); i++)
        {
            await boxes.Nth(i).CheckAsync();
        }

        await ConfirmOrderAsync(m);
        string number = await DataRecord.ScalarAsync(m.App.Dsn, "SELECT o.order_number FROM orders o JOIN customers c ON c.id = o.customer_id WHERE c.email = @e ORDER BY o.created_at DESC LIMIT 1", ("e", MemberEmail));
        string keptForm = string.Empty;
        string keptContract = string.Empty;
        if (number.Length > 0)
        {
            await GoToAsync(m.App, m.Page, "/siparis/" + number);
            keptForm = Flat(await mp.Locator("#order-document-pre-information .order-document__text").TextContentAsync() ?? string.Empty);
            keptContract = Flat(await mp.Locator("#order-document-contract .order-document__text").TextContentAsync() ?? string.Empty);
        }

        string confirmedBlock = Between(preInformation, "Teslimat bilgileri:", "E-posta:");
        string keptBlock = Between(keptForm, "Teslimat bilgileri:", "E-posta:");
        string keptBuyer = Between(keptContract, "ALICI:", "Teslimat:");
        await ObserveAsync(
            "E2E-30",
            m.Path,
            m.Engine,
            m.Page,
            "üye yalnız onay kutularını işaretler ve onaylar; sipariş sayfasındaki belgeler (Y3, KK5, KK6)",
            "sipariş sayfasındaki Ön Bilgilendirme Formunun alıcı bölümü ve sözleşmenin ALICI satırı onaylanan önizlemeyle aynıdır",
            $"sipariş {number}; onaylanan [{confirmedBlock}]; saklanan [{keptBlock}]; saklanan ALICI [{keptBuyer}]",
            number.Length > 0 && confirmedBlock.Length > 0 && confirmedBlock == keptBlock && keptBuyer == buyer);
    }

    /// <summary>
    /// T609 düzeltme 2 (B1; KK5), once the service of step 16 is published (step 39's set-up): the member of step 28 (her address saved in the book) puts only the service in the cart and opens the paying
    /// step. A basket without a physical item asks no shipping address - no address book, no "same" box - and the previews carry nothing of the saved address the page does not show. The service leaves
    /// the cart again.
    /// </summary>
    private async Task ServiceOnlyPreviewAsync(FlowRun run)
    {
        await using IBrowserContext context = await run.App.ContextAsync(run.Engine, run.Path);
        WatchedPage member = await NewPageAsync(context);
        FlowRun m = run with { Page = member };
        IPage mp = P(m);
        await GoToAsync(m.App, m.Page, "/giris");
        await mp.Locator("[name='Input.Email']").FillAsync(MemberEmail);
        await mp.Locator("[name='Input.Password']").FillAsync("Uzun-Sifre-2026");
        await NavigateAsync(m.Page, () => mp.Locator("form:has([name='Input.Email']) button.button--primary").First.ClickAsync());

        // Her cart still holds the lines of step 30: they are taken out for the measure and put back after it, one unit at a time, so the later steps find the cart as it was.
        string keptUnits = await DataRecord.ScalarAsync(
            m.App.Dsn,
            "SELECT coalesce(string_agg(p.name, '|' ORDER BY p.name), '') FROM cart_items ci JOIN carts c ON c.id = ci.cart_id JOIN customers u ON u.id = c.customer_id "
            + "JOIN variants v ON v.id = ci.variant_id JOIN products p ON p.id = v.product_id CROSS JOIN LATERAL generate_series(1, ci.quantity) WHERE u.email = @e",
            ("e", MemberEmail));
        await EmptyCartAsync(m);
        await AddToCartAsync(m, "Atölye Dersi");
        await GoToAsync(m.App, m.Page, "/odeme");
        long radios = await mp.Locator("input[type=radio][name=AddressBookId]").CountAsync();
        long sameBox = await mp.Locator("input[name=IsBillingSameAsShipping]").CountAsync();
        string form = Flat(await mp.Locator("[aria-labelledby=checkout-pre-information] pre").InnerTextAsync());
        string contract = Flat(await mp.Locator("[aria-labelledby=checkout-distance-sales] pre").InnerTextAsync());
        string delivery = Between(form, "Teslimat bilgileri:", "Fatura bilgileri:");
        string billing = Between(form, "Fatura bilgileri:", "E-posta:");
        string buyer = Between(contract, "ALICI:", "Teslimat:");
        bool savedAddressHidden = !form.Contains("Atatürk Cad. 5", StringComparison.Ordinal) && !contract.Contains("Atatürk Cad. 5", StringComparison.Ordinal)
            && !delivery.Contains("Ayşe Müşteri", StringComparison.Ordinal) && !billing.Contains("Ayşe Müşteri", StringComparison.Ordinal)
            && !buyer.Contains("Ayşe Müşteri", StringComparison.Ordinal);
        await ObserveAsync(
            "E2E-30",
            m.Path,
            m.Engine,
            m.Page,
            "kayıtlı adresli üye yalnız hizmetli sepetle ödeme adımını açar (Y3, KK5)",
            "adres defteri ve \"aynı\" kutusu yoktur; önizlemelerde sayfada görünmeyen kayıtlı adres (Ayşe Müşteri, Atatürk Cad. 5) yoktur",
            $"adres seçenekleri {radios}; aynı kutusu {sameBox}; teslimat [{delivery}]; fatura [{billing}]; MSS ALICI [{buyer}]",
            radios == 0 && sameBox == 0 && savedAddressHidden);
        await EmptyCartAsync(m);
        foreach (string unit in keptUnits.Split('|', StringSplitOptions.RemoveEmptyEntries))
        {
            await AddToCartAsync(m, unit);
        }
    }

    // Takes every line out of the cart by its "Çıkar" button.
    private static async Task EmptyCartAsync(FlowRun run)
    {
        await GoToAsync(run.App, run.Page, "/sepet");
        ILocator remove = P(run).Locator("form.cart-line__remove button[type=submit]");
        while (await remove.CountAsync() > 0)
        {
            await NavigateAsync(run.Page, () => remove.First.ClickAsync());
        }
    }

    /// <summary>The text between <paramref name="start"/> and the next <paramref name="end"/>, trimmed; empty when <paramref name="start"/> is not in the text.</summary>
    private static string Between(string text, string start, string end)
    {
        int at = text.IndexOf(start, StringComparison.Ordinal);
        if (at < 0)
        {
            return string.Empty;
        }

        at += start.Length;
        int stop = text.IndexOf(end, at, StringComparison.Ordinal);
        return (stop < 0 ? text[at..] : text[at..stop]).Trim();
    }
}
