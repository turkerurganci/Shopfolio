using System.Net;

using Microsoft.AspNetCore.Mvc.Testing;
using Microsoft.EntityFrameworkCore;

using Shopfolio.Infrastructure;
using Shopfolio.Modules.Catalog;
using Shopfolio.Modules.Catalog.Contracts;
using Shopfolio.Pages.Panel;
using Shopfolio.UnitTests.Imaging;

namespace Shopfolio.IntegrationTests.Web;

/// <summary>
/// T610 Y2-kalan (K-1658; DEMO_E2E_F6_3 step 15): the variant row's publish moves keep the unsaved gallery image as the side column's do (K-1654) - the demo's new product lost its image when the
/// variant's "Yayına al" was pressed first, the order a new product needs.
/// </summary>
public sealed partial class ProductFormPageTests
{
    [Fact]
    public async Task AnUploadedImage_ThenTheVariantsMoveAndTheProductsMove_WithoutSave_IsKeptOnTheProduct_Y2Remaining()
    {
        (Guid productId, Guid[] variants) = await AddProductAsync("Kupa", PublishStatus.Draft, PublishStatus.Draft, (10m, 7));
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
        (string Name, string Value)[] entries = [.. DrawnForms.FieldsOf(shown, "product-save").Where(f => f.Name is not "Input.ImageTarget")];

        using HttpResponseMessage uploaded = await UploadAsync(client, ProductFormModel.PathOf(productId), ImageFixtures.Png(120, 80), ProductFormModel.GalleryTarget, entries);
        string answer = WebUtility.HtmlDecode(await uploaded.Content.ReadAsStringAsync(Ct));
        (string variantAddress, (string Name, string Value)[] variantFields) = DrawnForms.MoveOf(answer, VariantRowOf(answer, variants[0]), ProductFormModel.MoveLabel(PublishStatus.Published));
        using HttpResponseMessage variantMoved = await PostToAsync(client, variantAddress, variantFields);
        int galleryAfterVariantMove = await GalleryCountAsync(productId);
        (_, string afterVariant) = await GetAsync(client, variantMoved.Headers.Location!.OriginalString);
        (string productAddress, (string Name, string Value)[] productFields) = DrawnForms.MoveOf(afterVariant, SideColumnOf(afterVariant), ProductFormModel.MoveLabel(PublishStatus.Published));
        using HttpResponseMessage productMoved = await PostToAsync(client, productAddress, productFields);

        Assert.Equal(HttpStatusCode.OK, uploaded.StatusCode);
        Assert.Contains(ProductFormModel.UnsavedEntriesText, answer, StringComparison.Ordinal);
        Assert.Equal(HttpStatusCode.SeeOther, variantMoved.StatusCode);
        Assert.Equal(1, galleryAfterVariantMove);
        Assert.Equal(PublishStatus.Published, await VariantStatusOfAsync(variants[0]));
        Assert.Equal(HttpStatusCode.SeeOther, productMoved.StatusCode);
        Assert.Equal(1, await GalleryCountAsync(productId));
        Assert.Equal(PublishStatus.Published, await StatusOfAsync(productId));
    }

    /// <summary>T610 Y2-kalan: a variant move sent with the save form names a variant of another product - the save is the form's, the move is 404 and the other product's variant stays.</summary>
    [Fact]
    public async Task TheSaveFormsVariantMove_ForAVariantOfAnotherProduct_MovesNothing_Y2Remaining()
    {
        (Guid productId, Guid[] variants) = await AddProductAsync("Kupa", PublishStatus.Draft, PublishStatus.Draft, (10m, 7));
        (Guid otherId, Guid[] others) = await AddProductAsync("Tabak", PublishStatus.Draft, PublishStatus.Draft, (12m, 3));
        await using (AppDbContext seed = ListSeed.Open(_database.Dsn))
        {
            // The save moves the form's product one version on: the other product stands at that version, so only the ownership check - not a version that differs by chance - answers 404.
            await seed.Products.Where(p => p.Id == otherId).ExecuteUpdateAsync(s => s.SetProperty(p => p.Version, p => p.Version + 1), Ct);
        }

        await using WebApplicationFactory<Program> factory = Open();
        using HttpClient client = ClientOf(factory);
        (_, string shown) = await GetAsync(client, ProductFormModel.PathOf(productId));
        (string Name, string Value)[] entries = [.. DrawnForms.FieldsOf(shown, "product-save"), ("Input.PublishStatus", nameof(PublishStatus.Published))];

        using HttpResponseMessage moved = await PostToAsync(client, $"{ProductFormModel.PathOf(productId)}?handler=SaveProduct&Input.VariantId={others[0]:D}", entries);

        Assert.Equal(HttpStatusCode.NotFound, moved.StatusCode);
        Assert.Equal(PublishStatus.Draft, await VariantStatusOfAsync(others[0]));
        Assert.Equal(PublishStatus.Draft, await VariantStatusOfAsync(variants[0]));
    }

    private static string VariantRowOf(string html, Guid variantId)
    {
        int start = html.IndexOf($"<tr data-variant=\"{variantId:D}\">", StringComparison.Ordinal);
        Assert.True(start >= 0, "The variant table draws the variant's row.");
        return html[start..html.IndexOf("</tr>", start, StringComparison.Ordinal)];
    }

    private static string SideColumnOf(string html)
    {
        int start = html.IndexOf("<aside class=\"product-form__side\"", StringComparison.Ordinal);
        return html[start..html.IndexOf("</aside>", start, StringComparison.Ordinal)];
    }

    private static Task<HttpResponseMessage> PostToAsync(HttpClient client, string address, (string Name, string Value)[] fields) =>
        client.PostAsync(new Uri(address, UriKind.Relative), new FormUrlEncodedContent(fields.Select(f => new KeyValuePair<string, string>(f.Name, f.Value))), Ct);

    private async Task<PublishStatus> VariantStatusOfAsync(Guid variantId)
    {
        await using AppDbContext db = ListSeed.Open(_database.Dsn);
        return await db.Variants.AsNoTracking().Where(v => v.Id == variantId).Select(v => v.PublishStatus).SingleAsync(Ct);
    }
}
