using Microsoft.Playwright;

namespace Shopfolio.IntegrationTests.Browser;

/// <summary>
/// T609 part B, the second demo's scenarios (<c>DEMO_E2E_F6_2</c>; K-1651): (b) the picture uploaded to the gallery and the product published without "Kaydet" - the storefront shows it (Y2, step 23);
/// (c) the paying step opened by a member with a saved address - the form's and the contract's previews carry the recipient and the address before anything is done (Y3, step 30). With them the
/// product form's small findings of step 13: the origin's requirement word (P2-15) and, with the script, the option choice of a row "Varyant ekle" adds (P2-14). The group needs a category
/// "Seramik" and open sales and makes its own product and member; it runs in a run of its own, so the main flow's later steps (reports, closing) keep their counts.
/// </summary>
public sealed partial class EndToEndFlowTests
{
    private const string SecondDemoMember = "zeynep.uye@example.com";

    private const string SecondDemoPassword = "Uzun-Sifre-2026";

    /// <summary>Scenarios (b) and (c) of T609 with the product form's findings of step 13 (P2-14, P2-15).</summary>
    private async Task UnsavedPictureAndFirstPreviewAsync(FlowRun run)
    {
        IPage p = P(run);
        string seramik = await DataRecord.ScalarAsync(run.App.Dsn, "SELECT id FROM categories WHERE name = 'Seramik'");

        // Step 13 (P2-15, P2-14): the empty form of a physical product marks the origin required; with the script, a row "Varyant ekle" adds chooses among the typed option values.
        await GoToAsync(run.App, run.Page, "/panel/urunler/yeni");
        await p.Locator("select[name='Input.ProductType']").SelectOptionAsync(new SelectOptionValue { Value = "Physical" });
        string originLabel = Flat(await p.Locator("label[for='Input_OriginCountryId']").InnerTextAsync());
        await ObserveAsync("E2E-13", run.Path, run.Engine, run.Page, "fiziksel ürün formu, üretim yeri etiketi (P2-15)", "\"Üretim yeri (zorunlu)\" yazar, \"(isteğe bağlı)\" yazmaz", $"etiket [{originLabel}]", originLabel.Contains("(zorunlu)", StringComparison.Ordinal) && !originLabel.Contains("isteğe bağlı", StringComparison.Ordinal));
        if (run.Path == ScriptPath.Scripted)
        {
            await p.Locator("select[name='Input.ProductType']").SelectOptionAsync(new SelectOptionValue { Value = "Digital" });
            string digitalLabel = Flat(await p.Locator("label[for='Input_OriginCountryId']").InnerTextAsync());
            await p.Locator("select[name='Input.ProductType']").SelectOptionAsync(new SelectOptionValue { Value = "Physical" });
            await p.Locator("[name='Input.Options[0].Name']").FillAsync("Renk");
            await p.Locator("[name='Input.Options[0].Values[0].Value']").FillAsync("Mavi");
            await p.Locator("button[data-js=row-add][data-template=product-variant-template]").ClickAsync();
            await p.Locator("[name='Input.Variants[1].SKU']").WaitForAsync(new LocatorWaitForOptions { State = WaitForSelectorState.Attached });
            int addedChoice = await p.Locator("select[name='Input.Variants[1].FirstOptionValueId'] option", new PageLocatorOptions { HasText = "Mavi" }).CountAsync();
            int firstChoice = await p.Locator("select[name='Input.Variants[0].FirstOptionValueId'] option", new PageLocatorOptions { HasText = "Mavi" }).CountAsync();
            await ObserveAsync("E2E-13", run.Path, run.Engine, run.Page, "tip Dijital seçilince üretim yeri etiketi (P2-15)", "\"(isteğe bağlı)\" yazar", $"etiket [{digitalLabel}]", digitalLabel.Contains("isteğe bağlı", StringComparison.Ordinal));
            await ObserveAsync("E2E-13", run.Path, run.Engine, run.Page, "\"Varyant ekle\" ile eklenen satır (P2-14)", "eklenen satırda da seçenek değeri kutusu vardır ve yazılan değeri (Mavi) sunar; seçenek alanı yeniden değiştirilmez", $"ilk satırda Mavi {firstChoice}; eklenen satırda Mavi {addedChoice}", firstChoice == 1 && addedChoice == 1);
        }

        // Scenario (b), step 23 (Y2): the product's variant is published, a picture is uploaded to the gallery and the product is published at once - no "Kaydet" in between.
        string id = await NewProductAsync(run, "Vazo", "Physical", "320", "5", seramik);
        await GoToAsync(run.App, run.Page, "/panel/urunler/" + id);
        await SendAsync(run.Page, "#product-variants form:has(input[name='Input.PublishStatus'][value='Published'])", "button[type=submit]");
        await GoToAsync(run.App, run.Page, "/panel/urunler/" + id);
        await p.Locator("#product-image-file").SetInputFilesAsync(new FilePayload { Name = "vazo.png", MimeType = "image/png", Buffer = BrowserSeed.LargePictureBytes() });
        await PaceAsync(run.Page);
        await NavigateAsync(run.Page, () => p.Locator("#product-images button[name='Input.ImageTarget']").ClickAsync(), 60000);
        int thumbnails = await p.Locator("#product-images img").CountAsync();
        string unsavedNote = Flat(await p.Locator(".product-form__side").InnerTextAsync());
        await SendAsync(run.Page, ".product-form__side", "button[name='Input.PublishStatus'][value='Published']");
        string publishErrors = await ErrorTextAsync(run.Page);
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

        // Scenario (c), step 30 (Y3): a member with a saved address opens the paying step and does nothing - the previews carry the recipient and the address of the chosen entry.
        await BrowserSeed.NewCustomerWithPasswordAsync(run.App.Dsn, SecondDemoMember, SecondDemoPassword);
        await using IBrowserContext context = await run.App.ContextAsync(run.Engine, run.Path);
        WatchedPage member = await NewPageAsync(context);
        FlowRun m = run with { Page = member };
        IPage mp = P(m);
        await GoToAsync(m.App, m.Page, "/giris");
        await mp.Locator("[name='Input.Email']").FillAsync(SecondDemoMember);
        await mp.Locator("[name='Input.Password']").FillAsync(SecondDemoPassword);
        await NavigateAsync(m.Page, () => mp.Locator("form:has([name='Input.Email']) button.button--primary").First.ClickAsync());
        await GoToAsync(m.App, m.Page, "/hesap/adresler?create=true");
        ILocator inputs = mp.Locator("#address-form input[type=text], #address-form input[type=tel], #address-form input:not([type])");
        for (int i = 0; i < await inputs.CountAsync(); i++)
        {
            string name = await inputs.Nth(i).GetAttributeAsync("name") ?? string.Empty;
            string value = name.Contains("Phone", StringComparison.Ordinal) ? "05325551122"
                : name.Contains("District", StringComparison.Ordinal) ? "Kadıköy"
                : name.Contains("AddressLine", StringComparison.Ordinal) ? "Moda Cad. 12"
                : name.Contains("Recipient", StringComparison.Ordinal) ? "Zeynep Üye"
                : "Ev";
            await inputs.Nth(i).FillAsync(value);
        }

        if (await mp.Locator("#address-form textarea").CountAsync() > 0)
        {
            await mp.Locator("#address-form textarea").First.FillAsync("Moda Cad. 12");
        }

        await PickProvinceAsync(mp.Locator("#address-form select").First);
        await SaveAsync(m, "#address-form", "button.button--primary");
        await AddToCartAsync(m, "Vazo");
        await GoToAsync(m.App, m.Page, "/odeme");
        long chosen = await mp.Locator("input[type=radio][name=AddressBookId]:checked:not([value=''])").CountAsync();
        string preInformation = Flat(await mp.Locator("[aria-labelledby=checkout-pre-information] pre").InnerTextAsync());
        string contract = Flat(await mp.Locator("[aria-labelledby=checkout-distance-sales] pre").InnerTextAsync());
        bool formFilled = preInformation.Contains("Zeynep Üye", StringComparison.Ordinal) && preInformation.Contains("Moda Cad. 12", StringComparison.Ordinal) && !preInformation.Contains("Teslimat bilgileri: ,", StringComparison.Ordinal);
        bool contractFilled = contract.Contains("Zeynep Üye", StringComparison.Ordinal);
        await ObserveAsync(
            "E2E-30",
            m.Path,
            m.Engine,
            m.Page,
            "kayıtlı adresli üye ödeme adımını açar, hiçbir işlem yapmaz (Y3, KK5, KK6)",
            "kayıtlı adres seçili gelir; Ön Bilgilendirme Formu ve Mesafeli Satış Sözleşmesi önizlemesinde alıcının adı ve adresi yazar (\"Teslimat bilgileri: , , , /\" yok)",
            $"seçili kayıtlı adres {chosen}; ÖBF dolu {formFilled}; MSS dolu {contractFilled}; ÖBF parçası [{Around(preInformation, "Teslimat bilgileri")}]",
            chosen == 1 && formFilled && contractFilled);
    }

    private static string Around(string text, string marker)
    {
        int at = text.IndexOf(marker, StringComparison.Ordinal);
        return at < 0 ? string.Empty : text[at..Math.Min(text.Length, at + 120)];
    }

    /// <summary>T609 (b) and (c) in a run of their own (KK4, KK6): an empty installation set up for sale (the main flow's steps 4-9), the category, then the scenarios.</summary>
    [Theory]
    [MemberData(nameof(Ways))]
    public async Task ThePictureWithoutSave_AndTheFirstPreview_SecondDemo_Steps23And30(string engine, ScriptPath path)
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
        await GoToAsync(app, page, "/panel/kategoriler");
        await page.Page.Locator("#category-new-name").FillAsync("Seramik");
        await NavigateAsync(page, () => page.Page.Locator("form.category-new button[type=submit]").ClickAsync());
        await UnsavedPictureAndFirstPreviewAsync(run);
        Assert.True(Failures.Count == 0, string.Join(" || ", Failures));
    }
}
