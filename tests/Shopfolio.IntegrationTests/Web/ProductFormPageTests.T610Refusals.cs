using System.Net;

using Microsoft.AspNetCore.Mvc.Testing;

using Shopfolio.Infrastructure;
using Shopfolio.Infrastructure.Forms;
using Shopfolio.Modules.Catalog;
using Shopfolio.Modules.Catalog.Contracts;
using Shopfolio.Pages.Panel;
using Shopfolio.UnitTests.Imaging;

namespace Shopfolio.IntegrationTests.Web;

/// <summary>
/// T610 Y2-kalan (K-1654, K-1658): every way the product form is drawn again with the sent entries - the validation filter's 422, the page's and the module's own 422, a refused upload, the forgery
/// check's 400 - keeps the unsaved gallery image through a publish move; the version conflict keeps "Yine de kaydet" as its one submit button (07 2.4.5).
/// </summary>
public sealed partial class ProductFormPageTests
{
    private const string PriceField = "Input.Variants[0].Price";
    private const string StockField = "Input.Variants[0].StockQuantity";

    [Theory]
    [InlineData("filter", HttpStatusCode.UnprocessableEntity)]
    [InlineData("page", HttpStatusCode.UnprocessableEntity)]
    [InlineData("module", HttpStatusCode.UnprocessableEntity)]
    [InlineData("upload", HttpStatusCode.UnprocessableEntity)]
    [InlineData("forgery", HttpStatusCode.BadRequest)]
    public async Task AFormDrawnAgainWithTheSentEntries_SaysTheyAreUnsaved_AndTheCorrectedMoveKeepsTheImage_K1658(string refusedBy, HttpStatusCode expected)
    {
        (Guid productId, Guid[] variants) = await AddProductAsync("Kupa", PublishStatus.Draft, PublishStatus.Draft, (10m, 7));
        await ReserveAsync(variants[0], 3);
        Guid[] categories = await AddTwoCategoriesAsync();
        await using WebApplicationFactory<Program> factory = Open();
        using HttpClient client = ClientOf(factory);
        string path = ProductFormModel.PathOf(productId);
        (string Name, string Value)[] entries = await EntriesWithAnUploadedImageAsync(client, productId);

        (HttpStatusCode status, string refused) = refusedBy switch
        {
            "filter" => await AnswerOfAsync(PostToAsync(client, $"{path}?handler=SaveProduct", With(entries, PriceField, "yuz seksen"))),
            "page" => await AnswerOfAsync(PostToAsync(client, $"{path}?handler=SaveProduct", [.. entries, .. TwoMainCategories(categories)])),
            "module" => await AnswerOfAsync(PostToAsync(client, $"{path}?handler=SaveProduct", With(entries, StockField, "1"))),
            "upload" => await AnswerOfAsync(UploadAsync(client, path, "metin"u8.ToArray(), ProductFormModel.GalleryTarget, entries)),
            "forgery" => await ForgedPosts.SendAsync(client, $"{path}?handler=SaveProduct", entries),
            _ => throw new ArgumentOutOfRangeException(nameof(refusedBy), refusedBy, "Unknown refusal."),
        };
        string publish = ProductFormModel.MoveLabel(PublishStatus.Published);
        (string productAddress, _) = DrawnForms.MoveOf(refused, SideColumnOf(refused), publish);
        (string address, (string Name, string Value)[] fields) = DrawnForms.MoveOf(refused, VariantRowOf(refused, variants[0]), publish);
        string? secondMainCategory = fields.LastOrDefault(f => f.Name.EndsWith("].IsPrimaryCategory", StringComparison.Ordinal)).Name;
        fields = [.. With(With(fields, PriceField, "12"), StockField, "7").Where(f => f.Name != secondMainCategory)];
        using HttpResponseMessage moved = await PostToAsync(client, address, fields);

        Assert.Equal(expected, status);
        Assert.Contains("id=\"product-unsaved\"", refused, StringComparison.Ordinal);
        Assert.Equal($"{path}?handler=SaveProduct", productAddress);
        Assert.Equal(HttpStatusCode.SeeOther, moved.StatusCode);
        Assert.Equal(1, await GalleryCountAsync(productId));
        Assert.Equal(PublishStatus.Published, await VariantStatusOfAsync(variants[0]));
    }

    /// <summary>A move pressed while the invalid value still stands: the save is refused again, no status changes and the image stays on the form.</summary>
    [Fact]
    public async Task AMovePressedWhileAnInvalidValueStands_IsRefused_MovesNothing_AndTheImageStaysOnTheForm_K1658()
    {
        (Guid productId, Guid[] variants) = await AddProductAsync("Kupa", PublishStatus.Draft, PublishStatus.Draft, (10m, 7));
        await using WebApplicationFactory<Program> factory = Open();
        using HttpClient client = ClientOf(factory);
        (string Name, string Value)[] entries = await EntriesWithAnUploadedImageAsync(client, productId);
        string imageId = Assert.Single(entries, f => f.Name == "Input.Images[0].ImageId").Value;
        (_, string refused) = await AnswerOfAsync(PostToAsync(client, $"{ProductFormModel.PathOf(productId)}?handler=SaveProduct", With(entries, PriceField, "yuz seksen")));
        string publish = ProductFormModel.MoveLabel(PublishStatus.Published);

        foreach (string scope in new[] { SideColumnOf(refused), VariantRowOf(refused, variants[0]) })
        {
            (string address, (string Name, string Value)[] fields) = DrawnForms.MoveOf(refused, scope, publish);
            (HttpStatusCode status, string again) = await AnswerOfAsync(PostToAsync(client, address, With(fields, PriceField, "yuz seksen")));

            Assert.Equal(HttpStatusCode.UnprocessableEntity, status);
            Assert.Contains(DrawnForms.FieldsOf(again, "product-save"), f => f == ("Input.Images[0].ImageId", imageId));
            Assert.Contains("id=\"product-unsaved\"", again, StringComparison.Ordinal);
            Assert.Equal(PublishStatus.Draft, await StatusOfAsync(productId));
            Assert.Equal(PublishStatus.Draft, await VariantStatusOfAsync(variants[0]));
        }
    }

    /// <summary>07 2.4.5, K-1654: after a version conflict "Yine de kaydet" is the one button that writes the typed entries over the other administrator's; a publish move does not.</summary>
    [Fact]
    public async Task AfterAVersionConflict_ThePublishMovesDoNotSaveTheForm_K1654()
    {
        (Guid productId, Guid[] variants) = await AddProductAsync("Kupa", PublishStatus.Draft, PublishStatus.Draft, (10m, 7));
        await using WebApplicationFactory<Program> factory = Open();
        using HttpClient client = ClientOf(factory);
        (string Name, string Value)[] entries = await EntriesWithAnUploadedImageAsync(client, productId);

        (HttpStatusCode status, string conflicted) = await AnswerOfAsync(PostToAsync(client, $"{ProductFormModel.PathOf(productId)}?handler=SaveProduct", With(entries, "Input.Version", "99")));
        (string address, _) = DrawnForms.MoveOf(conflicted, VariantRowOf(conflicted, variants[0]), ProductFormModel.MoveLabel(PublishStatus.Published));

        Assert.Equal(HttpStatusCode.Conflict, status);
        Assert.Contains(ConflictControls.OverwriteLabel, conflicted, StringComparison.Ordinal);
        Assert.DoesNotContain("id=\"product-unsaved\"", conflicted, StringComparison.Ordinal);
        Assert.EndsWith("?handler=ChangeVariantPublishStatus", address, StringComparison.Ordinal);
    }

    private static async Task<(string Name, string Value)[]> EntriesWithAnUploadedImageAsync(HttpClient client, Guid productId)
    {
        string path = ProductFormModel.PathOf(productId);
        (_, string shown) = await GetAsync(client, path);
        (HttpStatusCode status, string uploaded) = await AnswerOfAsync(
            UploadAsync(client, path, ImageFixtures.Png(120, 80), ProductFormModel.GalleryTarget, [.. DrawnForms.FieldsOf(shown, "product-save").Where(f => f.Name is not "Input.ImageTarget")]));
        Assert.Equal(HttpStatusCode.OK, status);
        return [.. DrawnForms.FieldsOf(uploaded, "product-save").Where(f => f.Name is not "Input.ImageTarget")];
    }

    private static async Task<(HttpStatusCode Status, string Html)> AnswerOfAsync(Task<HttpResponseMessage> sent)
    {
        using HttpResponseMessage response = await sent;
        return (response.StatusCode, WebUtility.HtmlDecode(await response.Content.ReadAsStringAsync(Ct)));
    }

    // The drawn form carries the field once: the typed value takes its place.
    private static (string Name, string Value)[] With((string Name, string Value)[] fields, string name, string value)
    {
        Assert.Single(fields, f => f.Name == name);
        return [.. fields.Select(f => f.Name == name ? (name, value) : f)];
    }

    private static IEnumerable<(string Name, string Value)> TwoMainCategories(Guid[] categories) => categories.SelectMany(id => new[]
    {
        ("Input.Categories.Index", id.ToString("D")),
        ($"Input.Categories[{id:D}].CategoryId", id.ToString("D")),
        ($"Input.Categories[{id:D}].IsPrimaryCategory", "true"),
    });

    private async Task<Guid[]> AddTwoCategoriesAsync()
    {
        Category[] categories = [.. Enumerable.Range(1, 2).Select(i => Category.Create($"Mutfak {i}", $"mutfak-{Guid.NewGuid():N}"[..20], null, 1, Base))];
        await using AppDbContext seed = ListSeed.Open(_database.Dsn);
        seed.Categories.AddRange(categories);
        await seed.SaveChangesAsync(Ct);
        return [.. categories.Select(c => c.Id)];
    }
}
