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
    private static async Task<string> NewProductAsync(FlowRun run, string name, string type, string price, string stock, string categoryId)
    {
        IPage p = P(run);
        await GoToAsync(run.App, run.Page, "/panel/urunler/yeni");
        await p.Locator("[name='Input.Name']").FillAsync(name);
        await p.Locator("select[name='Input.ProductType']").SelectOptionAsync(new SelectOptionValue { Value = type });
        await p.Locator("[name='Input.VatRate']").FillAsync("20");
        ILocator origin = p.Locator("select[name='Input.OriginCountryId']");
        if (await origin.CountAsync() > 0)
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
        foreach ((string name, string price, string stock) in new[] { ("Kupa", "150", "10"), ("Tabak", "100", "20") })
        {
            string id = await NewProductAsync(run, name, "Physical", price, stock, seramik);
            string errors = await ErrorTextAsync(run.Page);
            bool saved = Guid.TryParse(id, out _);
            await ObserveAsync("E2E-13", run.Path, run.Engine, run.Page, $"yeni ürün: {name} (seçeneksiz)", "ürün kaydedilir ve düzenleme sayfasına gider; hata özeti yoktur", $"adres {new Uri(P(run).Url).AbsolutePath}; hata [{errors}]", saved && errors.Length == 0);
            string status = saved ? await PublishProductAsync(run, id) : "kayıt yok";
            await ObserveAsync("E2E-15", run.Path, run.Engine, run.Page, $"{name} yayına alınır", "ürün yayında", $"yayın durumu {status}; hata [{await ErrorTextAsync(run.Page)}]", status == "Published");
        }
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
        await GoToAsync(run.App, run.Page, "/panel/yasal-metinler");
        await p.Locator("#cookie-policy-text").FillAsync("Sitemiz yalnız oturum için zorunlu çerezleri kullanır.");
        await SendAsync(run.Page, "#cookie-policy form", "button.button--primary");
        string cookieErrors = await ErrorTextAsync(run.Page);
        run.RawNames.AddRange(RawNamesIn(cookieErrors));
        long cookiePublished = await DataRecord.CountAsync(run.App.Dsn, "SELECT count(*) FROM legal_text_versions WHERE legal_text_type = 'CookiePolicy' AND published_at IS NOT NULL");
        await GoToAsync(run.App, run.Page, "/panel");
        string panelText = await p.Locator("body").InnerTextAsync();
        await ObserveAsync("E2E-09", run.Path, run.Engine, run.Page, "çerez politikasını yayına al; satış kendiliğinden açılır", "politika yayında; panelde \"Satış kapalı\" yazmaz", $"yayında sürüm {cookiePublished}; panelde 'Satış kapalı' {panelText.Contains("Satış kapalı", StringComparison.Ordinal)}; hata [{cookieErrors}]", cookiePublished >= 1 && !cookieErrors.Contains("Hata:", StringComparison.Ordinal) && !panelText.Contains("Satış kapalı", StringComparison.Ordinal));
    }
}
