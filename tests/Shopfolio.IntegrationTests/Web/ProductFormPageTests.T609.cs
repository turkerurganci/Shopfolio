using System.Globalization;
using System.Net;

using Microsoft.AspNetCore.Mvc.Testing;

using Shopfolio.Infrastructure;
using Shopfolio.Infrastructure.Notices;
using Shopfolio.Modules.Catalog;
using Shopfolio.Modules.Catalog.Contracts;
using Shopfolio.Pages.Panel;
using Shopfolio.UnitTests.Imaging;

namespace Shopfolio.IntegrationTests.Web;

/// <summary>
/// T609 (P2-10; DEMO_E2E_F6_2 steps 23, 55): the product's save, its archive and an image upload say their success - the demo saw none: the save and the publish move came back to the form with no
/// notice, and the upload answered in place with no word (07 6.3.1: UC-114, UC-115 -> UC-88; K-1655; 04 2.12.1.5).
/// </summary>
public sealed partial class ProductFormPageTests
{
    private const string SavedMessage = "<span class=\"message__text\">Kaydedildi</span>";

    [Fact]
    public async Task TheSave_ComesBackWithSaved_AndTheFormDrawsIt_P2_10()
    {
        (Guid productId, Guid[] variants) = await AddProductAsync("Kupa", PublishStatus.Draft, PublishStatus.Draft, (10m, 7));
        await using WebApplicationFactory<Program> factory = Open();
        using HttpClient client = ClientOf(factory);

        using HttpResponseMessage saved = await PostAsync(client, productId, "SaveProduct", await SaveFieldsAsync(productId, variants[0], name: "Kupa yeni ad", stock: "9"));
        (HttpStatusCode status, string html) = await GetAsync(client, saved.Headers.Location!.OriginalString);
        (_, string plain) = await GetAsync(client, ProductFormModel.PathOf(productId));

        Assert.Equal(NoticeParameter.Address(ProductFormModel.PathOf(productId), NoticeCode.Saved), saved.Headers.Location!.OriginalString);
        Assert.Equal(HttpStatusCode.OK, status);
        Assert.Contains(SavedMessage, html, StringComparison.Ordinal);
        Assert.Contains("message--short-lived", html, StringComparison.Ordinal);
        Assert.DoesNotContain(SavedMessage, plain, StringComparison.Ordinal);
    }

    [Fact]
    public async Task TheArchive_ComesBackWithSaved_AndTheFormDrawsIt_P2_10()
    {
        (Guid productId, _) = await AddProductAsync("Kupa", PublishStatus.Published, PublishStatus.Published, (10m, 5));
        await using WebApplicationFactory<Program> factory = Open();
        using HttpClient client = ClientOf(factory);

        using HttpResponseMessage archived = await PostAsync(client, productId, "ChangeProductPublishStatus", ("Input.PublishStatus", nameof(PublishStatus.Archived)));
        (_, string html) = await GetAsync(client, archived.Headers.Location!.OriginalString);

        Assert.Equal(HttpStatusCode.SeeOther, archived.StatusCode);
        Assert.Equal(PublishStatus.Archived, await StatusOfAsync(productId));
        Assert.Contains(SavedMessage, html, StringComparison.Ordinal);
    }

    [Fact]
    public async Task AnUpload_SaysThatTheImageIsUploaded_InTheSameAnswer_P2_10()
    {
        (Guid productId, _) = await AddProductAsync("Kupa", PublishStatus.Draft, PublishStatus.Draft, (10m, 7));
        int version = await VersionOfAsync(productId);
        await using WebApplicationFactory<Program> factory = Open();
        using HttpClient client = ClientOf(factory);

        using HttpResponseMessage response = await UploadAsync(client, ProductFormModel.PathOf(productId), ImageFixtures.Png(120, 80), ProductFormModel.GalleryTarget, ("Input.Name", "Kupa"), ("Input.Version", version.ToString(CultureInfo.InvariantCulture)));
        string html = WebUtility.HtmlDecode(await response.Content.ReadAsStringAsync(Ct));
        using HttpResponseMessage refused = await UploadAsync(client, ProductFormModel.PathOf(productId), "bu bir görsel değil"u8.ToArray(), ProductFormModel.GalleryTarget, ("Input.Name", "Kupa"));
        string refusedHtml = WebUtility.HtmlDecode(await refused.Content.ReadAsStringAsync(Ct));

        Assert.Equal(HttpStatusCode.OK, response.StatusCode);
        Assert.Contains($"<span class=\"message__text\">{ProductFormModel.ImageUploadedText}</span>", html, StringComparison.Ordinal);
        Assert.DoesNotContain(ProductFormModel.ImageUploadedText, refusedHtml, StringComparison.Ordinal);
    }

    /// <summary>
    /// T609 Y2 (K-1654; DEMO_E2E_F6_2 Y2): an image uploaded to the gallery and the "Yayına al" pressed without "Kaydet" - the demo's product went live with no image. The move is sent as the
    /// upload's answer draws it (the button and the form it belongs to), so the test follows the page, not a handler chosen by the test.
    /// </summary>
    [Fact]
    public async Task AnUploadedImage_PublishedWithoutSave_IsKeptOnTheProduct_Y2()
    {
        (Guid productId, _) = await AddProductAsync("Kupa", PublishStatus.Draft, PublishStatus.Published, (10m, 7));
        Category category = Category.Create("Mutfak", $"mutfak-{Guid.NewGuid():N}"[..20], null, 1, Base);
        await using (AppDbContext seed = ListSeed.Open(_database.Dsn))
        {
            seed.Categories.Add(category);
            seed.ProductCategories.Add(ProductCategory.Create(productId, category.Id, true, Base));
            await seed.SaveChangesAsync(Ct);
        }

        await using WebApplicationFactory<Program> factory = Open();
        using HttpClient client = ClientOf(factory);
        (_, string shown) = await GetAsync(client, ProductFormModel.PathOf(productId));
        (string Name, string Value)[] entries = [.. SaveFormFieldsOf(shown).Where(f => f.Name is not ("Input.ImageTarget" or "Input.ImageFile"))];

        using HttpResponseMessage uploaded = await UploadAsync(client, ProductFormModel.PathOf(productId), ImageFixtures.Png(120, 80), ProductFormModel.GalleryTarget, entries);
        string answer = WebUtility.HtmlDecode(await uploaded.Content.ReadAsStringAsync(Ct));
        (string handler, bool sendsTheForm) = PublishMoveOf(answer, PublishStatus.Published);
        (string Name, string Value)[] sent = sendsTheForm
            ? [.. SaveFormFieldsOf(answer), ("Input.PublishStatus", nameof(PublishStatus.Published))]
            : [("Input.PublishStatus", nameof(PublishStatus.Published))];
        using HttpResponseMessage moved = await PostAsync(client, productId, handler, sent);

        Assert.Equal(HttpStatusCode.OK, uploaded.StatusCode);
        Assert.Equal(HttpStatusCode.SeeOther, moved.StatusCode);
        Assert.Equal(1, await GalleryCountAsync(productId));
        Assert.Equal(PublishStatus.Published, await StatusOfAsync(productId));
    }

    /// <summary>The handler a publish move of the drawn form posts to and whether it sends the save form's entries (a button of <c>product-save</c>) or only the move (its own form).</summary>
    private static (string Handler, bool SendsTheForm) PublishMoveOf(string html, PublishStatus target)
    {
        System.Text.RegularExpressions.Match button = System.Text.RegularExpressions.Regex.Match(
            html, $"<button[^>]*form=\"product-save\"[^>]*formaction=\"[^\"]*handler=(?<h>\\w+)\"[^>]*name=\"Input.PublishStatus\" value=\"{target}\"", System.Text.RegularExpressions.RegexOptions.None, TimeSpan.FromSeconds(5));
        if (button.Success)
        {
            return (button.Groups["h"].Value, true);
        }

        System.Text.RegularExpressions.Match form = System.Text.RegularExpressions.Regex.Match(
            html, $"<form[^>]*action=\"[^\"]*handler=(?<h>\\w+)\"[^>]*>\\s*<input[^>]*name=\"Input.PublishStatus\" value=\"{target}\"", System.Text.RegularExpressions.RegexOptions.None, TimeSpan.FromSeconds(5));
        Assert.True(form.Success, $"The form draws no move to {target}.");
        return (form.Groups["h"].Value, false);
    }

    /// <summary>T609 düzeltme 1, B2 (P2-16): the variant row's price field draws a saved price with its kuruş digits - the partial's own call is measured, not only the format function.</summary>
    [Fact]
    public async Task TheVariantPrice_IsDrawnWithItsKurusDigits_P2_16()
    {
        (Guid productId, _) = await AddProductAsync("Kupa", PublishStatus.Draft, PublishStatus.Draft, (89.90m, 7));
        await using WebApplicationFactory<Program> factory = Open();
        using HttpClient client = ClientOf(factory);

        (HttpStatusCode status, string html) = await GetAsync(client, ProductFormModel.PathOf(productId));

        Assert.Equal(HttpStatusCode.OK, status);
        Assert.Contains("name=\"Input.Variants[0].Price\" value=\"89,90\"", html, StringComparison.Ordinal);
    }
}
