using System.Net;

using Microsoft.AspNetCore.Mvc.Testing;

using Shopfolio.Modules.Catalog.Contracts;

namespace Shopfolio.IntegrationTests.Web;

/// <summary>T606 (P1-1; DEMO_E2E_F6 step 13): the product form's refusal names the field by its visible name, never by its property's name.</summary>
public sealed partial class ProductFormPageTests
{
    [Fact]
    public async Task SaveProduct_WithoutTheOrigin_RefusesWithTheVisibleName_AndTheSummaryHoldsNoRawFieldName_T606_P11()
    {
        (Guid productId, Guid[] variants) = await AddProductAsync("Kupa", PublishStatus.Draft, PublishStatus.Draft, (10m, 7));
        await using WebApplicationFactory<Program> factory = Open();
        using HttpClient client = ClientOf(factory);
        (string Name, string Value)[] fields = [.. (await SaveFieldsAsync(productId, variants[0])).Where(f => f.Name != "Input.OriginCountryId"), ("Input.OriginCountryId", string.Empty)];

        using HttpResponseMessage response = await PostAsync(client, productId, "SaveProduct", fields);
        string html = WebUtility.HtmlDecode(await response.Content.ReadAsStringAsync(Ct));

        Assert.Equal(HttpStatusCode.UnprocessableEntity, response.StatusCode);
        Assert.Contains("Üretim yeri boş olamaz.", html, StringComparison.Ordinal);
        Assert.DoesNotContain("OriginCountryId boş olamaz", html, StringComparison.Ordinal);
        Assert.Empty(RawFieldNameScan.In(html));
    }
}
