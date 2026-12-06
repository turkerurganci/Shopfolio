using Microsoft.Playwright;

using Shopfolio.Modules.Catalog.Contracts;

namespace Shopfolio.IntegrationTests.Browser;

/// <summary>
/// T610 (K-1660, D-1950; KK1): the Enter key in the two panel forms that carry more than one submit button. Enter saves the form and leaves the publish status as it is - on a published and on a draft
/// record, after a refused save, after a product search and after an uploaded picture - and in the product search's field it searches. The form keeps one "Kaydet" for the keyboard and the screen reader.
/// </summary>
public sealed class EnterKeyTests(BrowserHost host) : BrowserTestBase(host)
{
    private readonly List<string> _wrong = [];

    [Theory]
    [MemberData(nameof(Ways))]
    public async Task OnTheContentForm_EnterSaves_AndTheStatusStays_K1660(string engine, ScriptPath path)
    {
        await using IBrowserContext context = await Host.ContextAsync(engine, path, Actor.Admin);
        WatchedPage page = await NewPageAsync(context);
        IPage p = page.Page;
        foreach (string status in new[] { "Published", "Draft" })
        {
            foreach (string before in new[] { "open", "refused", "searched", "uploaded" })
            {
                (Guid id, string label) = await OpenOfferingAsync(page, status);
                string typed = $"Yeni ad {label}";
                switch (before)
                {
                    case "refused":
                        await p.Locator("[name='Input.Name']").FillAsync(string.Empty);
                        await EnterAsync(page, "[name='Input.Name']");
                        break;
                    case "searched":
                        await p.Locator("#content-product-search").FillAsync("Ürün");
                        await NavigateAsync(page, () => p.Locator("#content-products button:text-is('Ara')").ClickAsync());
                        break;
                    case "uploaded":
                        await UploadAsync(page, "#content-image-file", "#content-images button[name='Input.ImageTarget']");
                        break;
                }

                bool noted = await p.Locator("#content-unsaved").CountAsync() == 1;
                await p.Locator("[name='Input.Name']").FillAsync(typed);
                await EnterAsync(page, "[name='Input.Name']");
                string row = await OfferingAsync(id);
                Expect($"içerik {status}, {before}", $"not {before != "open"}; {typed} {status}", $"not {noted}; {row}");
            }
        }

        Assert.True(_wrong.Count == 0, string.Join(Environment.NewLine, _wrong));
    }

    /// <summary>The search's field: Enter is "Ara", before and after a search; the same word again is "Ara" too where the script runs.</summary>
    [Theory]
    [MemberData(nameof(Ways))]
    public async Task InTheProductSearch_EnterSearches_AndWritesNothing_K1660(string engine, ScriptPath path)
    {
        await using IBrowserContext context = await Host.ContextAsync(engine, path, Actor.Admin);
        WatchedPage page = await NewPageAsync(context);
        IPage p = page.Page;
        foreach (string status in new[] { "Published", "Draft" })
        {
            (Guid id, string label) = await OpenOfferingAsync(page, status);
            string kept = $"Bakım hizmeti {label} {status}";
            await p.Locator("[name='Input.Name']").FillAsync($"Yeni ad {label}");
            foreach (string word in path == ScriptPath.Scripted ? new[] { "Ürün", "yok böyle", "yok böyle" } : ["Ürün", "yok böyle"])
            {
                await p.Locator("#content-product-search").FillAsync(word);
                await EnterAsync(page, "#content-product-search");
                int answers = await p.Locator("#content-product-hits, #content-product-no-hit").CountAsync();
                string name = await p.Locator("[name='Input.Name']").InputValueAsync();
                Expect($"arama {status}, {word}", $"sonuç 1; Yeni ad {label}; {kept}", $"sonuç {answers}; {name}; {await OfferingAsync(id)}");
            }
        }

        // With the script the key's field decides, not the word: Enter in another field saves with an unsearched word standing in the search's field.
        if (path == ScriptPath.Scripted)
        {
            (Guid id, string label) = await OpenOfferingAsync(page, "Published");
            await p.Locator("#content-product-search").FillAsync("Ürün");
            await p.Locator("[name='Input.Name']").FillAsync($"Yeni ad {label}");
            await EnterAsync(page, "[name='Input.Name']");
            Expect("aranmamış sözcük dururken ad alanında Enter", $"Yeni ad {label} Published", await OfferingAsync(id));
        }

        Assert.True(_wrong.Count == 0, string.Join(Environment.NewLine, _wrong));
    }

    [Theory]
    [MemberData(nameof(Ways))]
    public async Task OnTheProductForm_EnterSaves_AndTheStatusesStay_K1660(string engine, ScriptPath path)
    {
        await using IBrowserContext context = await Host.ContextAsync(engine, path, Actor.Admin);
        WatchedPage page = await NewPageAsync(context);
        IPage p = page.Page;
        foreach (string status in new[] { "Published", "Draft" })
        {
            foreach (string before in new[] { "open", "refused", "uploaded" })
            {
                string label = "e" + Guid.NewGuid().ToString("N")[..8];
                SeededProduct product = await BrowserSeed.NewShowcaseProductAsync(Host.Dsn, label, new BrowserSeed.ShowcaseSpec(ImageCount: 1, InCategory: true));
                await DataRecord.ScalarAsync(Host.Dsn, "UPDATE products SET publish_status = @s WHERE id = @i RETURNING publish_status", ("s", status), ("i", product.ProductId));
                await DataRecord.ScalarAsync(Host.Dsn, "UPDATE variants SET publish_status = @s WHERE product_id = @i RETURNING publish_status", ("s", status), ("i", product.ProductId));
                await GoAsync(page, $"/panel/urunler/{product.ProductId}");
                string statuses = await ProductAsync(product.ProductId);
                switch (before)
                {
                    case "refused":
                        await p.Locator("#product-variant-0-price").FillAsync("yüz seksen");
                        await EnterAsync(page, "#product-variant-0-price");
                        break;
                    case "uploaded":
                        await UploadAsync(page, "#product-image-file", "#product-images button[name='Input.ImageTarget']");
                        break;
                }

                bool noted = await p.Locator("#product-unsaved").CountAsync() == 1;
                await p.Locator("#product-variant-0-price").FillAsync("75");
                await EnterAsync(page, "#product-variant-0-price");
                string expected = $"not {before != "open"}; {statuses.Replace("100.00", "75.00", StringComparison.Ordinal)}";
                Expect($"ürün {status}, {before}", expected, $"not {noted}; {await ProductAsync(product.ProductId)}");
            }
        }

        Assert.True(_wrong.Count == 0, string.Join(Environment.NewLine, _wrong));
    }

    /// <summary>
    /// T611 P4-1 (DEMO_E2E_F6_4 steps 10-11; D-1951): on the brand form Enter in the name or the colour field is "Kaydet", not "Logoyu yükle" - the form's first submit button in the page's order.
    /// </summary>
    [Theory]
    [MemberData(nameof(Ways))]
    public async Task OnTheBrandForm_EnterSaves_AndUploadsNothing_D1951(string engine, ScriptPath path)
    {
        await using IBrowserContext context = await Host.ContextAsync(engine, path, Actor.Admin);
        WatchedPage page = await NewPageAsync(context);
        IPage p = page.Page;

        // The other browser tests read the storefront's name and colour: the row is put back as it was.
        await using BrandRestore restore = await BrandRestore.TakeAsync(Host.Dsn);
        foreach (string field in new[] { "Input.BrandName", "Input.BrandColor" })
        {
            string label = "Marka " + Guid.NewGuid().ToString("N")[..8];
            await GoAsync(page, "/panel/marka");
            await p.Locator("[name='Input.BrandName']").FillAsync(label);
            await p.Locator("[name='Input.BrandColor']").FillAsync("#336699");
            await EnterAsync(page, $"[name='{field}']");
            int refusals = await p.Locator("#brand-logo .message, #brand-favicon .message").CountAsync();
            string row = await DataRecord.ScalarAsync(Host.Dsn, "SELECT brand_name || ' ' || brand_color FROM brandings");
            Expect($"marka, {field}", $"{label} #336699; ret 0", $"{row}; ret {refusals}");
        }

        Assert.True(_wrong.Count == 0, string.Join(Environment.NewLine, _wrong));
    }

    /// <summary>The form's default button is for the key only: Tab does not stop at it, the accessibility tree has one "Kaydet", and it takes no room on the page.</summary>
    [Theory]
    [MemberData(nameof(Ways))]
    public async Task TheDefaultButton_IsNeitherFocusedNorReadNorSeen_K1660(string engine, ScriptPath path)
    {
        SeededProduct product = await BrowserSeed.NewProductAsync(Host.Dsn, "e" + Guid.NewGuid().ToString("N")[..8], ProductType.Physical);
        Guid offering = await BrowserSeed.NewOfferingAsync(Host.Dsn, "e" + Guid.NewGuid().ToString("N")[..8]);
        foreach (int width in new[] { 360, 768, BrowserHost.DesktopWidth })
        {
            await using IBrowserContext context = await Host.ContextAsync(engine, path, Actor.Admin, width);
            WatchedPage page = await NewPageAsync(context);
            foreach ((string address, string form) in new[] { ($"/panel/urunler/{product.ProductId}", "product-save"), ($"/panel/kurumsal-icerik/hizmet/{offering}", "content-save"), ("/panel/marka", "brand-save") })
            {
                await GoAsync(page, address);
                ILocator button = page.Page.Locator($"button[form='{form}'][aria-hidden='true']");
                LocatorBoundingBoxResult? box = await button.BoundingBoxAsync();
                int saves = await page.Page.GetByRole(AriaRole.Button, new PageGetByRoleOptions { Name = "Kaydet", Exact = true }).CountAsync();
                string? tab = await button.GetAttributeAsync("tabindex");
                Expect($"{form} {width}", "Kaydet 1; tabindex -1; 1 x 1", $"Kaydet {saves}; tabindex {tab}; {box?.Width} x {box?.Height}");
            }
        }

        Assert.True(_wrong.Count == 0, string.Join(Environment.NewLine, _wrong));
    }

    private static Task EnterAsync(WatchedPage page, string selector) => NavigateAsync(page, () => page.Page.Locator(selector).PressAsync("Enter"));

    private static async Task UploadAsync(WatchedPage page, string file, string button)
    {
        await page.Page.Locator(file).SetInputFilesAsync(new FilePayload { Name = "gorsel.png", MimeType = "image/png", Buffer = BrowserSeed.LargePictureBytes() });
        await NavigateAsync(page, () => page.Page.Locator(button).ClickAsync(), 60000);
    }

    private async Task<(Guid Id, string Label)> OpenOfferingAsync(WatchedPage page, string status)
    {
        string label = "e" + Guid.NewGuid().ToString("N")[..8];
        Guid id = await BrowserSeed.NewOfferingAsync(Host.Dsn, label);
        await DataRecord.ScalarAsync(Host.Dsn, "UPDATE offerings SET publish_status = @s WHERE id = @i RETURNING publish_status", ("s", status), ("i", id));
        await GoAsync(page, $"/panel/kurumsal-icerik/hizmet/{id}");
        return (id, label);
    }

    private Task<string> OfferingAsync(Guid id) => DataRecord.ScalarAsync(Host.Dsn, "SELECT name || ' ' || publish_status FROM offerings WHERE id = @i", ("i", id));

    private Task<string> ProductAsync(Guid id) =>
        DataRecord.ScalarAsync(Host.Dsn, "SELECT p.publish_status || ' ' || v.publish_status || ' ' || v.price FROM products p JOIN variants v ON v.product_id = p.id WHERE p.id = @i", ("i", id));

    private sealed class BrandRestore(string dsn, string row) : IAsyncDisposable
    {
        public static async Task<BrandRestore> TakeAsync(string dsn) =>
            new(dsn, await DataRecord.ScalarAsync(dsn, "SELECT coalesce(brand_name, '') || '|' || coalesce(brand_color, '') FROM brandings"));

        public async ValueTask DisposeAsync()
        {
            string[] parts = row.Split('|');
            await DataRecord.ScalarAsync(
                dsn,
                "UPDATE brandings SET brand_name = nullif(@n, ''), brand_color = nullif(@c, '') RETURNING 'ok'",
                ("n", parts[0]),
                ("c", parts[1]));
        }
    }

    private void Expect(string step, string expected, string observed)
    {
        if (expected != observed)
        {
            _wrong.Add($"{step}: beklenen [{expected}], görülen [{observed}]");
        }
    }
}
