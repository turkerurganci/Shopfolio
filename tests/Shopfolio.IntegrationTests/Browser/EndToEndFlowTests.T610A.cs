using Microsoft.Playwright;

using Shopfolio.Pages.Panel;

namespace Shopfolio.IntegrationTests.Browser;

/// <summary>
/// T610 part A, the third demo's scenarios (<c>DEMO_E2E_F6_3</c> Y2-kalan, steps 15 and 18; KK10, KK11; K-1656, K-1658), run inside the main flow on the data the flow made from the empty installation:
/// (a) a new product - a picture uploaded to the gallery, no "Kaydet", the variant's "Yayına al" first (the order a new product needs), then the product's - the storefront shows the picture;
/// (b) the about page - a picture uploaded to its gallery, no "Kaydet", "Yayına al" - the storefront shows the picture, the form said that the move saves first and the move said its success (P3-1).
/// </summary>
public sealed partial class EndToEndFlowTests
{
    /// <summary>The product the scenario (a) makes.</summary>
    private const string UnsavedVariantPictureProduct = "Kase";

    /// <summary>Scenarios (a) and (b) of T610; called once by the main flow after T609's scenario (a).</summary>
    private async Task UnsavedPictureOnEveryMoveAsync(FlowRun run)
    {
        await UnsavedPictureVariantFirstAsync(run);
        await UnsavedPictureOnContentAsync(run);
    }

    /// <summary>Scenario (a), step 15: the variant's move is pressed while the uploaded picture is unsaved, then the product's.</summary>
    private async Task UnsavedPictureVariantFirstAsync(FlowRun run)
    {
        IPage p = P(run);
        string seramik = await DataRecord.ScalarAsync(run.App.Dsn, "SELECT id FROM categories WHERE name = 'Seramik'");
        string id = await NewProductAsync(run, UnsavedVariantPictureProduct, "Physical", "180", "4", seramik);
        await GoToAsync(run.App, run.Page, "/panel/urunler/" + id);
        await p.Locator("#product-image-file").SetInputFilesAsync(new FilePayload { Name = "kase.png", MimeType = "image/png", Buffer = BrowserSeed.LargePictureBytes() });
        await PaceAsync(run.Page);
        await NavigateAsync(run.Page, () => p.Locator("#product-images button[name='Input.ImageTarget']").ClickAsync(), 60000);
        int thumbnails = await p.Locator("#product-images img").CountAsync();

        // The buttons by their visible words, as the demo pressed them - whichever form the page draws them in.
        await SendAsync(run.Page, "#product-variants", "button:text-is('Yayına al')");
        string variantErrors = await ErrorTextAsync(run.Page);
        long picturesAfterVariant = await DataRecord.CountAsync(run.App.Dsn, "SELECT count(*) FROM product_images WHERE product_id = @id", ("id", Guid.Parse(id)));
        await SendAsync(run.Page, ".product-form__side", "button:text-is('Yayına al')");
        string productErrors = await ErrorTextAsync(run.Page);
        run.RawNames.AddRange(RawNamesIn(variantErrors + productErrors));
        string status = await DataRecord.ScalarAsync(run.App.Dsn, "SELECT publish_status FROM products WHERE id = @id", ("id", Guid.Parse(id)));
        string variantStatus = await DataRecord.ScalarAsync(run.App.Dsn, "SELECT publish_status FROM variants WHERE product_id = @id", ("id", Guid.Parse(id)));
        long pictures = await DataRecord.CountAsync(run.App.Dsn, "SELECT count(*) FROM product_images WHERE product_id = @id", ("id", Guid.Parse(id)));
        string slug = await DataRecord.ScalarAsync(run.App.Dsn, "SELECT slug FROM products WHERE id = @id", ("id", Guid.Parse(id)));
        await GoToAsync(run.App, run.Page, "/urun/" + slug);
        int shownPictures = await p.Locator("main img[src*='/gorsel/']").CountAsync();
        await ObserveAsync(
            "E2E-15",
            run.Path,
            run.Engine,
            run.Page,
            "yeni ürün: görsel yüklenir, Kaydet'e basılmadan varyant \"Yayına al\", sonra ürün \"Yayına al\" (Y2-kalan, KK1, KK10)",
            "varyant yayına alınırken görsel ürüne bağlanır; varyant ve ürün yayında; görsel vitrinde ürün sayfasında görünür",
            $"yüklemeden sonra küçük resim {thumbnails}; varyant yayınından sonra görsel kaydı {picturesAfterVariant}; varyant {variantStatus}; ürün {status}; görsel kaydı {pictures}; vitrinde görsel {shownPictures}; hata [{variantErrors}{productErrors}]",
            thumbnails >= 1 && picturesAfterVariant == 1 && variantStatus == "Published" && status == "Published" && pictures == 1 && shownPictures >= 1 && variantErrors.Length == 0 && productErrors.Length == 0);
    }

    /// <summary>
    /// Scenario (b), step 18: the flow's about page (step 18 published it) is taken to draft as it stands, a picture is uploaded to its gallery and "Yayına al" is pressed - no "Kaydet" in between.
    /// </summary>
    private async Task UnsavedPictureOnContentAsync(FlowRun run)
    {
        IPage p = P(run);
        string about = await DataRecord.ScalarAsync(run.App.Dsn, "SELECT id FROM about_pages LIMIT 1");
        string path = "/panel/kurumsal-icerik/hakkimizda/" + about;
        await GoToAsync(run.App, run.Page, path);
        if (await p.Locator("#content-side button:text-is('Taslağa al')").CountAsync() > 0)
        {
            await SendAsync(run.Page, "#content-side", "button:text-is('Taslağa al')");
        }

        await GoToAsync(run.App, run.Page, path);
        await p.Locator("#content-image-file").SetInputFilesAsync(new FilePayload { Name = "atolye.png", MimeType = "image/png", Buffer = BrowserSeed.LargePictureBytes() });
        await PaceAsync(run.Page);
        await NavigateAsync(run.Page, () => p.Locator("#content-images button[name='Input.ImageTarget']").ClickAsync(), 60000);
        int thumbnails = await p.Locator("#content-images img").CountAsync();
        string side = Flat(await p.Locator("#content-side").InnerTextAsync());
        bool unsavedNote = side.Contains(PublishMoveButton.UnsavedEntriesText, StringComparison.Ordinal);
        await SendAsync(run.Page, "#content-side", "button:text-is('Yayına al')");
        string publishErrors = await ErrorTextAsync(run.Page);
        run.RawNames.AddRange(RawNamesIn(publishErrors));
        string success = Flat(string.Join(" | ", await p.Locator(".message__text").AllInnerTextsAsync()));
        string status = await DataRecord.ScalarAsync(run.App.Dsn, "SELECT publish_status FROM about_pages WHERE id = @id", ("id", Guid.Parse(about)));
        long pictures = await DataRecord.CountAsync(run.App.Dsn, "SELECT count(*) FROM about_page_images WHERE about_page_id = @id", ("id", Guid.Parse(about)));
        await GoToAsync(run.App, run.Page, "/hakkimizda");
        int shownPictures = await p.Locator("main img.content-gallery__image").CountAsync();
        await ObserveAsync(
            "E2E-18",
            run.Path,
            run.Engine,
            run.Page,
            "Hakkımızda: görsel yüklenir, Kaydet'e basılmadan \"Yayına al\" (Y2-kalan, P3-1, KK1, KK2, KK11)",
            "formda kaydedilmemiş değişiklik notu vardır; kayıt yayına alınır, görsel kayda bağlanır ve vitrinde Hakkımızda sayfasında görünür; \"Kaydedildi\" çıkar",
            $"yüklemeden sonra küçük resim {thumbnails}; not {unsavedNote}; durum {status}; görsel kaydı {pictures}; vitrinde görsel {shownPictures}; mesaj [{success}]; hata [{publishErrors}]",
            thumbnails >= 1 && unsavedNote && status == "Published" && pictures >= 1 && shownPictures >= 1 && success.Contains("Kaydedildi", StringComparison.Ordinal) && publishErrors.Length == 0);
    }
}
