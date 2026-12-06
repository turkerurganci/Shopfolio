using System.Net;

using Microsoft.AspNetCore.Mvc.Testing;

using Shopfolio.Modules.Catalog.Contracts;
using Shopfolio.Pages.Panel;

namespace Shopfolio.IntegrationTests.Web;

/// <summary>
/// T612 P5-5 (DEMO_E2E_F6_5 step 16; 04 9.5, 2.3.2): the error summary of a refused save came after the publish state's side column; it is the head of the form, before the side column and the
/// fields, and it names the wrong fields in the form's order (the shared check of KK11).
/// </summary>
public sealed partial class ProductFormPageTests
{
    [Fact]
    public async Task ARefusedSave_ShowsTheErrorSummaryAtTheHeadOfTheForm_BeforeThePublishState_P5_5()
    {
        (Guid productId, Guid[] variants) = await AddProductAsync("Kupa", PublishStatus.Draft, PublishStatus.Draft, (10m, 7));
        await using WebApplicationFactory<Program> factory = Open();
        using HttpClient client = ClientOf(factory);
        (string Name, string Value)[] fields = await SaveFieldsAsync(productId, variants[0], price: "yuz seksen", stock: "yedi", shownStock: "7");

        (HttpStatusCode status, string refused) = await AnswerOfAsync(PostToAsync(client, $"{ProductFormModel.PathOf(productId)}?handler=SaveProduct", fields));

        Assert.Equal(HttpStatusCode.UnprocessableEntity, status);
        IReadOnlyList<string> ids = ErrorSummaryOrder.AssertAtHeadInFieldOrder(refused, 2, "class=\"product-form__side\"", "id=\"product-save\"");
        Assert.Equal(["product-variant-0-price", "product-variant-0-stock"], ids);
    }
}
