using System.Text.RegularExpressions;

using Microsoft.Playwright;

namespace Shopfolio.IntegrationTests.Browser;

/// <summary>
/// The end-to-end flow of the demo (T608; DEMO_E2E_F6 part B): it starts from an installation with no record at all (<see cref="BrowserHost.FreshEmptyAsync"/>: one empty database, one application) and goes
/// through the screens the way the firm's owner and its customers do - typing into the forms, pressing the buttons - with no ready-made record in between (KK1). Every step is one observation row named
/// "E2E-NN" after the step of the demo log; every error summary and message the flow meets is scanned for a raw field name (KK2; P1-1), the colour the browser computes for the brand is read (KK3; P1-2).
/// The class runs the main flow on every engine and both ways; the CI's blocking job runs it on Chromium alone (<c>SHOPFOLIO_BROWSER_ENGINES=chromium</c>), the advisory job on the three.
/// </summary>
public sealed partial class EndToEndFlowTests(BrowserHost host) : BrowserTestBase(host)
{
    private const string AdminEmail = "sahip@example.com";

    private const string AdminPassword = "Dogru-Sifre-2026";

    private const string TestIban = "TR33 0006 1005 1978 6457 8413 26";

    private const string BrandName = "Demo Atölye";

    private const string BrandColour = "#B5452F";

    /// <summary>A raw field name as the code writes it (P1-1): a capitalised word followed by another capitalised word, no space, as in "OriginCountryId" or "AcceptDistanceSales".</summary>
    [GeneratedRegex(@"[A-Z][a-z]+[A-Z]\w*", RegexOptions.None, 2000)]
    private static partial Regex RawFieldName();

    /// <summary>The raw field names a text carries (KK2); the text of a page is read as the user reads it, so the brand's own name and the product's words are not in the list - the pattern needs two joined capitals.</summary>
    internal static IReadOnlyList<string> RawNamesIn(string text) => [.. RawFieldName().Matches(text).Select(m => m.Value).Distinct()];

    /// <summary>The text of every error summary and every error message the page shows now.</summary>
    private static async Task<string> ErrorTextAsync(WatchedPage page)
    {
        IReadOnlyList<string> texts = await page.Page.Locator(".error-summary, .message--error, .field__error, [role=alert]").AllInnerTextsAsync();
        return string.Join(" | ", texts.Select(t => Regex.Replace(t, @"\s+", " ").Trim()).Where(t => !t.Contains("Uyarı:", StringComparison.Ordinal)));
    }

    private static async Task GoToAsync(BrowserHost app, WatchedPage page, string path)
    {
        await PaceAsync(page);
        await page.Page.GotoAsync(app.BaseUrl + path, new PageGotoOptions { WaitUntil = WaitUntilState.Load, Timeout = 30000 });
    }

    /// <summary>
    /// Sends the form by its button and, when the answer is the server's confirmation window (07 2.2.4), presses the window's button of the same name; the page it ends on has loaded. Without the script the
    /// window is the page's own state, so the same press works on both ways.
    /// </summary>
    private static async Task SendAsync(WatchedPage page, string formSelector, string buttonSelector)
    {
        await PaceAsync(page);
        await NavigateAsync(page, () => page.Page.Locator($"{formSelector} {buttonSelector}").First.ClickAsync());
        ILocator confirm = page.Page.Locator("main dialog[open] form button[type=submit]:not([data-cancel]), main .confirm form button.button--primary");
        if (await confirm.CountAsync() > 0)
        {
            await NavigateAsync(page, () => confirm.First.ClickAsync());
        }
    }

    [Theory]
    [MemberData(nameof(Ways))]
    public async Task TheFlow_FromAnEmptyInstallation_ThroughSetupCatalogueAndTheBrand_Steps2To12(string engine, ScriptPath path)
    {
        await using BrowserHost app = await Host.FreshEmptyAsync();
        await BrowserSeed.NewAdminWithPasswordAsync(app.Dsn, AdminEmail, AdminPassword);
        await using IBrowserContext context = await app.ContextAsync(engine, path);
        WatchedPage page = await NewPageAsync(context);
        List<string> rawNames = [];

        // Step 1 - the storefront of an empty installation answers.
        await GoToAsync(app, page, "/");
        string home = await page.Page.Locator("body").InnerTextAsync();
        await ObserveAsync("E2E-01", path, engine, page, "boş kurulumda vitrin", "vitrin açılır; ürün ve içerik yoktur, ham alan adı görünmez", $"vitrin metni {home.Length} karakter; ham ad {string.Join(",", RawNamesIn(home))}", home.Length > 0 && RawNamesIn(home).Count == 0);

        // Step 2 - the panel sign-in: a wrong password, then the right one.
        await GoToAsync(app, page, "/panel/giris");
        await page.Page.Locator("[name='Input.Email']").FillAsync(AdminEmail);
        await page.Page.Locator("[name='Input.Password']").FillAsync("yanlis-sifre-1");
        await NavigateAsync(page, () => page.Page.Locator("form button.button--primary[type=submit]").ClickAsync());
        string refused = await page.Page.Locator("#sign-in-refused").InnerTextAsync();
        string kept = await page.Page.Locator("[name='Input.Email']").InputValueAsync();
        string wiped = await page.Page.Locator("[name='Input.Password']").InputValueAsync();
        await ObserveAsync("E2E-02", path, engine, page, "yanlış şifre", "\"E-posta adresi ya da şifre hatalı.\"; e-posta kalır, şifre silinir", $"mesaj [{refused.Trim()}]; e-posta korundu {kept == AdminEmail}; şifre alanı boş {wiped.Length == 0}", refused.Contains("E-posta adresi ya da şifre hatalı.", StringComparison.Ordinal) && kept == AdminEmail && wiped.Length == 0);
        await page.Page.Locator("[name='Input.Password']").FillAsync(AdminPassword);
        await NavigateAsync(page, () => page.Page.Locator("form button.button--primary[type=submit]").ClickAsync());
        await ObserveAsync("E2E-02", path, engine, page, "doğru şifre", "panelin ana sayfasına gider", $"adres {new Uri(page.Page.Url).AbsolutePath}", new Uri(page.Page.Url).AbsolutePath == "/panel");

        // Step 3 - the panel's first look: the counters are zero.
        string panel = await page.Page.Locator("main").InnerTextAsync();
        await ObserveAsync("E2E-03", path, engine, page, "panelin ilk bakışı", "panel açılır, ham alan adı yok", $"ana bölüm {panel.Length} karakter; ham ad {string.Join(",", RawNamesIn(panel))}", panel.Length > 0 && RawNamesIn(panel).Count == 0);

        // Step 5 - the payment methods: the bank transfer with no IBAN, with a wrong IBAN, with a right one.
        await GoToAsync(app, page, "/panel/odeme-yontemleri");
        await page.Page.Locator("#transfer-switch").CheckAsync();
        await SendAsync(page, "main form", "button[type=submit]:not([formaction])");
        string noIban = await ErrorTextAsync(page);
        rawNames.AddRange(RawNamesIn(noIban));
        await ObserveAsync("E2E-05", path, engine, page, "havale açık, IBAN boş", "\"Havaleyi açmak için IBAN girin.\"", $"hata metni [{noIban}]", noIban.Contains("Havaleyi açmak için IBAN girin.", StringComparison.Ordinal));
        await page.Page.Locator("[name='Input.BankTransferIban']").FillAsync("TR00 1234");
        await SendAsync(page, "main form", "button[type=submit]:not([formaction])");
        string badIban = await ErrorTextAsync(page);
        rawNames.AddRange(RawNamesIn(badIban));
        bool stillOpen = await page.Page.Locator("#transfer-switch").IsCheckedAsync();
        await ObserveAsync("E2E-05", path, engine, page, "havale açık, geçersiz IBAN (P2-1)", "\"IBAN geçerli bir IBAN olmalıdır.\"; \"Havale/EFT açık\" kutusu işaretli kalır", $"hata metni [{badIban}]; kutu işaretli {stillOpen}", badIban.Contains("geçerli bir IBAN", StringComparison.Ordinal) && stillOpen);
        await page.Page.Locator("[name='Input.BankTransferIban']").FillAsync(TestIban);
        await SendAsync(page, "main form", "button[type=submit]:not([formaction])");
        long saved = await DataRecord.CountAsync(app.Dsn, "SELECT count(*) FROM company_settings WHERE bank_transfer_iban IS NOT NULL");
        await ObserveAsync("E2E-05", path, engine, page, "havale açık, geçerli IBAN", "kayıt yazılır; sayfada hata özeti yoktur", $"IBAN'lı ayar satırı {saved}; hata metni [{await ErrorTextAsync(page)}]", saved == 1 && (await ErrorTextAsync(page)).Length == 0);

        // Step 11 - the brand: the name and the colour; step 21 reads the colour the storefront computes (KK3; P1-2).
        await GoToAsync(app, page, "/panel/marka");
        await page.Page.Locator("[name='Input.BrandName']").FillAsync(BrandName);
        await page.Page.Locator("[name='Input.BrandColor']").FillAsync(BrandColour);
        await SendAsync(page, "#brand-save", "button[type=submit]:not([formaction])");
        string brandErrors = await ErrorTextAsync(page);
        rawNames.AddRange(RawNamesIn(brandErrors));
        string savedColour = await DataRecord.ScalarAsync(app.Dsn, "SELECT brand_color FROM brandings LIMIT 1");
        await ObserveAsync("E2E-11", path, engine, page, "marka adı ve rengi", "marka kaydedilir", $"kayıtlı renk {savedColour}; hata metni [{brandErrors}]", string.Equals(savedColour, BrandColour, StringComparison.OrdinalIgnoreCase) && brandErrors.Length == 0);

        await GoToAsync(app, page, "/");
        string variable = (await page.Page.EvaluateAsync<string>("() => getComputedStyle(document.documentElement).getPropertyValue('--brand-color')")).Trim();
        string shownName = await page.Page.Locator("header").First.InnerTextAsync();
        await ObserveAsync("E2E-21", path, engine, page, "vitrin, marka ayarlı (KK3, P1-2)", "kök öğenin hesaplanan --brand-color değeri marka ayarına eşittir; marka adı görünür", $"hesaplanan --brand-color \"{variable}\"; üst bölümde marka adı {shownName.Contains(BrandName, StringComparison.Ordinal)}", string.Equals(variable, BrandColour, StringComparison.OrdinalIgnoreCase) && shownName.Contains(BrandName, StringComparison.Ordinal));

        // Step 12 - the categories: two parents, two children.
        await GoToAsync(app, page, "/panel/kategoriler");
        foreach (string name in new[] { "Seramik", "Ev Tekstili" })
        {
            await page.Page.Locator("#category-new-name").FillAsync(name);
            await NavigateAsync(page, () => page.Page.Locator("form.category-new button[type=submit]").ClickAsync());
        }

        long parents = await DataRecord.CountAsync(app.Dsn, "SELECT count(*) FROM categories WHERE parent_category_id IS NULL");
        await ObserveAsync("E2E-12", path, engine, page, "iki ana kategori", "Seramik ve Ev Tekstili yazılır", $"ana kategori sayısı {parents}", parents == 2);
        string seramikId = await DataRecord.ScalarAsync(app.Dsn, "SELECT id FROM categories WHERE name = 'Seramik'");
        foreach (string child in new[] { "Kupalar", "Tabaklar" })
        {
            // The actions of a category sit in a closed <details> (every action closes it again, demo step 12): its summary is pressed, with or without the script.
            if (!await page.Page.Locator($"#category-child-{seramikId}").IsVisibleAsync())
            {
                await page.Page.Locator($"details:has(#category-child-{seramikId}) > summary").ClickAsync();
            }

            await page.Page.Locator($"#category-child-{seramikId}").FillAsync(child);
            await NavigateAsync(page, () => page.Page.Locator($"form:has(#category-child-{seramikId}) button[type=submit]").ClickAsync());
        }

        long children = await DataRecord.CountAsync(app.Dsn, "SELECT count(*) FROM categories c JOIN categories p ON p.id = c.parent_category_id WHERE p.name = 'Seramik'");
        await ObserveAsync("E2E-12", path, engine, page, "Seramik'in iki alt kategorisi", "Kupalar ve Tabaklar Seramik'in altına yazılır", $"alt kategori sayısı {children}", children == 2);

        FlowRun run = new(app, page, engine, path, rawNames);
        await SetupSalesAsync(run);
        await CatalogueAsync(run);
        await CouponsAsync(run);
        await CustomersAsync(run);
        await AfterSalesAsync(run);
        await AccountAndReportsAsync(run);
        await CatalogueExtrasAsync(run);
        await UnsavedPictureAndFirstPreviewAsync(run);
        await CustomerAfterSalesAsync(run);
        await MixedOrderLateTerminationAsync(run); // T609 (a)
        await UnsavedPictureOnEveryMoveAsync(run); // T610 (a), (b)
        await AccountLifecycleAsync(run);
        await ClosingAsync(run);
        await ManagementAsync(run);

        // KK2 - no error text of the whole run carried a raw field name.
        await ObserveAsync("E2E-KK2", path, engine, page, "akışın bütün hata metinleri (KK2, P1-1)", "hiçbir hata özetinde ham alan adı kalıbı yoktur", $"ham ad {string.Join(",", rawNames)}", rawNames.Count == 0);

        Assert.True(Failures.Count == 0, string.Join(" || ", Failures));
    }

    [Fact]
    public void TheRawNamePattern_FindsTheNamesOfTheDemo_AndNotTheWordsOfTheScreens_KK2()
    {
        Assert.Equal(["OriginCountryId"], RawNamesIn("OriginCountryId boş olamaz"));
        Assert.Equal(["FirstOptionValueId"], RawNamesIn("FirstOptionValueId boş olamaz."));
        Assert.Equal(["AcceptDistanceSales", "AcceptPreInformation"], RawNamesIn("AcceptDistanceSales onaylanmalıdır. AcceptPreInformation onaylanmalıdır."));
        Assert.Empty(RawNamesIn("Havaleyi açmak için IBAN girin. IBAN geçerli bir IBAN olmalıdır. Marka adı boş olamaz."));
        Assert.Empty(RawNamesIn("Mesaj: Üretim yeri seçin."));
    }
}
