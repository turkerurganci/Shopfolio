using System.Net;

using Microsoft.AspNetCore.Mvc.Testing;

using Shopfolio.Infrastructure.Forms;
using Shopfolio.Modules.Catalog.Contracts;
using Shopfolio.Pages.Panel;

namespace Shopfolio.IntegrationTests.Web;

/// <summary>
/// T610 (K-1660, D-1950): Enter in the product's form is "Kaydet" - for a new product, a saved one, one with unsaved entries and after a version conflict; the gallery's, the variants' and the publish moves'
/// buttons are pressed, never sent by Enter. The key itself is pressed in <c>EnterKeyTests</c>.
/// </summary>
public sealed partial class ProductFormPageTests
{
    [Fact]
    public async Task EnterIsTheSave_InEveryStateOfTheForm_K1660()
    {
        (Guid productId, _) = await AddProductAsync("Kupa", PublishStatus.Draft, PublishStatus.Draft, (10m, 7));
        await using WebApplicationFactory<Program> factory = Open();
        using HttpClient client = ClientOf(factory);
        string path = ProductFormModel.PathOf(productId);
        (_, string empty) = await GetAsync(client, ProductFormModel.NewPath);
        (_, string refusedNew) = await ForgedPosts.SendAsync(client, $"{ProductFormModel.NewPath}?handler=SaveProduct", [.. DrawnForms.FieldsOf(empty, "product-save")]);
        (_, string saved) = await GetAsync(client, path);
        (string Name, string Value)[] entries = await EntriesWithAnUploadedImageAsync(client, productId);
        (_, string unsaved) = await AnswerOfAsync(PostToAsync(client, $"{path}?handler=SaveProduct", With(entries, PriceField, "yuz seksen")));
        (HttpStatusCode conflict, string conflicted) = await AnswerOfAsync(PostToAsync(client, $"{path}?handler=SaveProduct", With(entries, "Input.Version", "99")));

        Assert.Contains("id=\"product-unsaved\"", unsaved, StringComparison.Ordinal);
        Assert.Equal(HttpStatusCode.Conflict, conflict);
        Assert.Contains(ConflictControls.OverwriteLabel, conflicted, StringComparison.Ordinal);
        foreach ((string html, string formPath) in new[] { (empty, ProductFormModel.NewPath), (refusedNew, ProductFormModel.NewPath), (saved, path), (unsaved, path), (conflicted, path) })
        {
            Assert.Equal(($"{formPath}?handler=SaveProduct", null), DrawnForms.EnterOf(html, "product-save"));
        }
    }
}
