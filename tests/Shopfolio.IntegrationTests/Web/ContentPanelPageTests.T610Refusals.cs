using System.Net;

using Microsoft.AspNetCore.Mvc.Testing;

using Shopfolio.Infrastructure;
using Shopfolio.Infrastructure.Forms;
using Shopfolio.Modules.Catalog.Contracts;
using Shopfolio.Modules.CorporateContent;
using Shopfolio.Modules.CorporateContent.Contracts;
using Shopfolio.Pages.Panel;
using Shopfolio.UnitTests.Imaging;

namespace Shopfolio.IntegrationTests.Web;

/// <summary>
/// T610 Y2-kalan (K-1658): every way the corporate content's form is drawn again with the sent entries - the validation filter's 422, the module's 422, the published gate's 422, a refused upload, the
/// product search, the forgery check's 400 - keeps them through the publish move; the version conflict keeps "Yine de kaydet" as its one submit button (07 2.4.5).
/// </summary>
public sealed partial class ContentPanelPageTests
{
    private const string NameField = "Input.Name";

    [Theory]
    [InlineData("module", false, HttpStatusCode.UnprocessableEntity)]
    [InlineData("gate", true, HttpStatusCode.UnprocessableEntity)]
    [InlineData("upload", false, HttpStatusCode.UnprocessableEntity)]
    [InlineData("search", false, HttpStatusCode.OK)]
    [InlineData("forgery", false, HttpStatusCode.BadRequest)]
    public async Task AFormDrawnAgainWithTheSentEntries_SaysTheyAreUnsaved_AndTheCorrectedMoveKeepsTheImage_K1658(string drawnBy, bool published, HttpStatusCode expected)
    {
        Guid offering = await SeedOfferingAsync("Montaj", 1);
        PublishStatus before = published ? PublishStatus.Published : PublishStatus.Draft;
        await ExecuteAsync($"UPDATE offerings SET publish_status = '{before}' WHERE id = '{offering}'");
        await using WebApplicationFactory<Program> factory = Open();
        using HttpClient client = ClientOf(factory);
        string path = ContentRoutes.FormPath(PanelContentType.Offering, offering);
        (string Name, string Value)[] entries = await EntriesWithAnUploadedImageAsync(client, path);

        (HttpStatusCode status, string drawn) = drawnBy switch
        {
            "module" => await AnswerOfAsync(PostAsync(client, path, "SaveContent", With(entries, NameField, new string('a', ProductConstants.ProductNameMaxLength + 1)))),
            "gate" => await AnswerOfAsync(PostAsync(client, path, "SaveContent", With(entries, NameField, string.Empty))),
            "upload" => await AnswerOfAsync(UploadAsync(client, path, "metin"u8.ToArray(), ContentFormModel.GalleryTarget, entries)),
            "search" => await AnswerOfAsync(PostAsync(client, path, "SearchProducts", With(entries, "Input.Search", "Aranan"))),
            "forgery" => await ForgedPosts.SendAsync(client, $"{path}?handler=SaveContent", entries),
            _ => throw new ArgumentOutOfRangeException(nameof(drawnBy), drawnBy, "Unknown way."),
        };
        (PublishStatus target, string label) = ContentFormModel.MoveOf(before);
        (string address, (string Name, string Value)[] fields) = DrawnForms.MoveOf(drawn, ContentSideOf(drawn), label);
        using HttpResponseMessage moved = await client.PostAsync(
            new Uri(address, UriKind.Relative), new FormUrlEncodedContent(With(fields, NameField, "Montaj ve kurulum").Select(f => new KeyValuePair<string, string>(f.Name, f.Value))), Ct);

        Assert.Equal(expected, status);
        Assert.Contains("id=\"content-unsaved\"", drawn, StringComparison.Ordinal);
        Assert.Equal(HttpStatusCode.SeeOther, moved.StatusCode);
        Assert.Equal(1L, await ScalarAsync<long>($"SELECT count(*) FROM offering_images WHERE offering_id = '{offering}'"));
        Assert.Equal($"Montaj ve kurulum {target}", await ScalarAsync<string>($"SELECT name || ' ' || publish_status FROM offerings WHERE id = '{offering}'"));
    }

    /// <summary>The validation filter's 422 - the announcement's dates are the fields it reads: the move keeps the typed text once the date is right, and moves nothing while it is wrong.</summary>
    [Fact]
    public async Task AnInvalidDate_KeepsTheTypedText_AndTheMoveWaitsForTheDate_K1658()
    {
        Announcement announcement = Announcement.Create(Base);
        announcement.Text = "Eski duyuru";
        await SaveAsync(c => c.Announcements.Add(announcement));
        await using WebApplicationFactory<Program> factory = Open();
        using HttpClient client = ClientOf(factory);
        string path = ContentRoutes.FormPath(PanelContentType.Announcement, announcement.Id);
        (_, string shown) = await GetAsync(client, path);
        (string Name, string Value)[] entries = With(With([.. DrawnForms.FieldsOf(shown, "content-save")], "Input.Text", "Yeni duyuru"), "Input.StartDate", "otuz şubat");
        string state = $"SELECT text || ' ' || publish_status FROM announcements WHERE id = '{announcement.Id}'";

        (HttpStatusCode status, string refused) = await AnswerOfAsync(PostAsync(client, path, "SaveContent", entries));
        (string address, (string Name, string Value)[] fields) = DrawnForms.MoveOf(refused, ContentSideOf(refused), ContentFormModel.MoveOf(PublishStatus.Draft).Label);
        (HttpStatusCode againStatus, string again) = await AnswerOfAsync(SendAsync(client, address, With(fields, "Input.StartDate", "otuz şubat")));
        string afterInvalid = await ScalarAsync<string>(state);
        using HttpResponseMessage moved = await SendAsync(client, address, With(fields, "Input.StartDate", string.Empty));

        Assert.Equal(HttpStatusCode.UnprocessableEntity, status);
        Assert.Contains("id=\"content-unsaved\"", refused, StringComparison.Ordinal);
        Assert.Equal(HttpStatusCode.UnprocessableEntity, againStatus);
        Assert.Contains(DrawnForms.FieldsOf(again, "content-save"), f => f == ("Input.Text", "Yeni duyuru"));
        Assert.Equal("Eski duyuru Draft", afterInvalid);
        Assert.Equal(HttpStatusCode.SeeOther, moved.StatusCode);
        Assert.Equal("Yeni duyuru Published", await ScalarAsync<string>(state));
    }

    /// <summary>07 2.4.5, K-1654: after a version conflict "Yine de kaydet" is the one button that writes the typed entries over the other administrator's; the publish move does not.</summary>
    [Fact]
    public async Task AfterAVersionConflict_ThePublishMoveDoesNotSaveTheForm_K1654()
    {
        Guid offering = await SeedOfferingAsync("Montaj", 1);
        await using WebApplicationFactory<Program> factory = Open();
        using HttpClient client = ClientOf(factory);
        string path = ContentRoutes.FormPath(PanelContentType.Offering, offering);
        (string Name, string Value)[] entries = await EntriesWithAnUploadedImageAsync(client, path);

        (HttpStatusCode status, string conflicted) = await AnswerOfAsync(PostAsync(client, path, "SaveContent", With(entries, "Input.Version", "99")));
        (string address, _) = DrawnForms.MoveOf(conflicted, ContentSideOf(conflicted), ContentFormModel.MoveOf(PublishStatus.Draft).Label);

        Assert.Equal(HttpStatusCode.Conflict, status);
        Assert.Contains(ConflictControls.OverwriteLabel, conflicted, StringComparison.Ordinal);
        Assert.DoesNotContain("id=\"content-unsaved\"", conflicted, StringComparison.Ordinal);
        Assert.EndsWith("?handler=ChangePublishStatus", address, StringComparison.Ordinal);
    }

    private static async Task<(string Name, string Value)[]> EntriesWithAnUploadedImageAsync(HttpClient client, string path)
    {
        (_, string shown) = await GetAsync(client, path);
        (HttpStatusCode status, string uploaded) = await AnswerOfAsync(
            UploadAsync(client, path, ImageFixtures.Png(120, 80), ContentFormModel.GalleryTarget, [.. DrawnForms.FieldsOf(shown, "content-save").Where(f => f.Name is not "Input.ImageTarget")]));
        Assert.Equal(HttpStatusCode.OK, status);
        return [.. DrawnForms.FieldsOf(uploaded, "content-save").Where(f => f.Name is not "Input.ImageTarget")];
    }

    private static async Task<(HttpStatusCode Status, string Html)> AnswerOfAsync(Task<HttpResponseMessage> sent)
    {
        using HttpResponseMessage response = await sent;
        return (response.StatusCode, WebUtility.HtmlDecode(await response.Content.ReadAsStringAsync(Ct)));
    }

    private static Task<HttpResponseMessage> SendAsync(HttpClient client, string address, (string Name, string Value)[] fields) =>
        client.PostAsync(new Uri(address, UriKind.Relative), new FormUrlEncodedContent(fields.Select(f => new KeyValuePair<string, string>(f.Name, f.Value))), Ct);

    // The drawn form carries the field once: the typed value takes its place.
    private static (string Name, string Value)[] With((string Name, string Value)[] fields, string name, string value)
    {
        Assert.Single(fields, f => f.Name == name);
        return [.. fields.Select(f => f.Name == name ? (name, value) : f)];
    }
}
