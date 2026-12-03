using System.Globalization;
using System.Net;

using Microsoft.AspNetCore.Mvc.Testing;

using Shopfolio.Infrastructure.Notices;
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
}
