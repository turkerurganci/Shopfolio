using System.Net;

using Microsoft.AspNetCore.Mvc.Testing;
using Microsoft.EntityFrameworkCore;

using Shopfolio.Infrastructure;
using Shopfolio.Modules.Catalog.Contracts;
using Shopfolio.Modules.CorporateContent;
using Shopfolio.Modules.CorporateContent.Contracts;
using Shopfolio.Pages.Panel;
using Shopfolio.UnitTests.Imaging;

namespace Shopfolio.IntegrationTests.Web;

/// <summary>
/// T610 Y2-kalan (K-1658; DEMO_E2E_F6_3 step 18): the corporate content's publish move keeps the unsaved gallery image as the product form's moves do (K-1654), the form says so, and the move says its
/// success (P3-1, the content part) - the demo's about page lost its image with no word, and its "Yayına al" came back with no message.
/// </summary>
public sealed partial class ContentPanelPageTests
{
    private const string SavedMessage = "<span class=\"message__text\">Kaydedildi</span>";

    [Fact]
    public async Task AnUploadedImage_PublishedWithoutSave_IsKeptOnTheAboutPage_TheFormSaysSo_AndTheMoveSaysItsSuccess_Y2Remaining()
    {
        AboutPage about = AboutPage.Create(Base);
        about.ShortIntroduction = "Atölyemiz 2010'dan beri.";
        await SaveAsync(c => c.AboutPages.Add(about));
        await using WebApplicationFactory<Program> factory = Open();
        using HttpClient client = ClientOf(factory);
        string path = ContentRoutes.FormPath(PanelContentType.AboutPage, about.Id);
        (_, string shown) = await GetAsync(client, path);
        (string Name, string Value)[] entries = [.. DrawnForms.FieldsOf(shown, "content-save").Where(f => f.Name is not "Input.ImageTarget")];

        using HttpResponseMessage uploaded = await UploadAsync(client, path, ImageFixtures.Png(120, 80), ContentFormModel.GalleryTarget, entries);
        string answer = WebUtility.HtmlDecode(await uploaded.Content.ReadAsStringAsync(Ct));
        (string address, (string Name, string Value)[] fields) = DrawnForms.MoveOf(answer, ContentSideOf(answer), ContentFormModel.MoveOf(PublishStatus.Draft).Label);
        using HttpResponseMessage moved = await client.PostAsync(
            new Uri(address, UriKind.Relative), new FormUrlEncodedContent(fields.Select(f => new KeyValuePair<string, string>(f.Name, f.Value))), Ct);
        (_, string after) = await GetAsync(client, moved.Headers.Location!.OriginalString);

        Assert.Equal(HttpStatusCode.OK, uploaded.StatusCode);
        Assert.Contains(ProductFormModel.UnsavedEntriesText, answer, StringComparison.Ordinal);
        Assert.Equal(HttpStatusCode.SeeOther, moved.StatusCode);
        Assert.Equal(1, await AboutGalleryCountAsync(about.Id));
        Assert.Equal("Published", await ScalarAsync<string>($"SELECT publish_status FROM about_pages WHERE id = '{about.Id}'"));
        Assert.Contains(SavedMessage, after, StringComparison.Ordinal);
    }

    /// <summary>T610 P3-1 (the content part; DEMO_E2E_F6_3 step 18): the plain move - no unsaved entries - comes back with "Kaydedildi" too.</summary>
    [Fact]
    public async Task ThePlainPublishMove_ComesBackWithSaved_P3_1()
    {
        Guid faq = await SeedFaqAsync("Kargo ne kadar sürer?", "<p>İki gün.</p>", 1);
        await using WebApplicationFactory<Program> factory = Open();
        using HttpClient client = ClientOf(factory);
        string path = ContentRoutes.FormPath(PanelContentType.FaqItem, faq);

        using HttpResponseMessage moved = await PostAsync(client, path, "ChangePublishStatus", ("Input.PublishStatus", "Published"));
        (_, string after) = await GetAsync(client, moved.Headers.Location!.OriginalString);
        (_, string plain) = await GetAsync(client, path);

        Assert.Equal(HttpStatusCode.SeeOther, moved.StatusCode);
        Assert.Contains(SavedMessage, after, StringComparison.Ordinal);
        Assert.DoesNotContain(ProductFormModel.UnsavedEntriesText, plain, StringComparison.Ordinal);
    }

    private static string ContentSideOf(string html)
    {
        int start = html.IndexOf("<aside class=\"content-form__side\"", StringComparison.Ordinal);
        Assert.True(start >= 0, "The record's form draws its side column.");
        return html[start..html.IndexOf("</aside>", start, StringComparison.Ordinal)];
    }

    private static Task<HttpResponseMessage> UploadAsync(HttpClient client, string formPath, byte[] file, string target, params (string Name, string Value)[] fields)
    {
        MultipartFormDataContent content = new();
        foreach ((string name, string value) in fields)
        {
            content.Add(new StringContent(value), name);
        }

        content.Add(new StringContent(target), "Input.ImageTarget");
        content.Add(new ByteArrayContent(file), ContentFormModel.ImageFileName, "gorsel.png");
        return client.PostAsync(new Uri($"{formPath}?handler=UploadImage", UriKind.Relative), content, Ct);
    }

    private async Task<int> AboutGalleryCountAsync(Guid aboutId)
    {
        await using AppDbContext db = ListSeed.Open(_database.Dsn);
        return await db.AboutPageImages.CountAsync(i => i.AboutPageId == aboutId, Ct);
    }
}
