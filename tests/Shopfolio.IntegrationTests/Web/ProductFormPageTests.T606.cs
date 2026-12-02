using System.Net;

using Microsoft.AspNetCore.Mvc.Testing;
using Microsoft.EntityFrameworkCore;

using Shopfolio.Infrastructure;
using Shopfolio.IntegrationTests.Database;
using Shopfolio.IntegrationTests.Pages;
using Shopfolio.Modules.Catalog;
using Shopfolio.Modules.Catalog.Contracts;
using Shopfolio.Pages.Panel;
using Shopfolio.UnitTests.Imaging;

namespace Shopfolio.IntegrationTests.Web;

/// <summary>T606 (P1-1; DEMO_E2E_F6 step 13): the product form's refusal names the field by its visible name, never by its property's name.</summary>
public sealed partial class ProductFormPageTests
{
    private static (string Name, string Value)[] NewColourProductFields(string secondPrice) =>
    [
        ("Input.ProductType", nameof(ProductType.Physical)),
        ("Input.Name", "Renkli kupa"),
        ("Input.VatRate", "20"),
        ("Input.OriginCountryId", SeededCountry.Turkey.ToString("D")),
        ("Input.Options[0].Name", "Renk"),
        ("Input.Options[0].Values[0].Value", "Mavi"),
        ("Input.Options[0].Values[1].Value", "Yeşil"),
        ("Input.Options[0].Values[2].Value", string.Empty),
        ("Input.Options[1].Name", string.Empty),
        ("Input.Variants[0].FirstOptionValueId", PendingOptionValueKey.For(0, 0).ToString("D")),
        ("Input.Variants[0].SKU", "RK-MAVI"),
        ("Input.Variants[0].Price", "10"),
        ("Input.Variants[0].StockQuantity", "5"),
        ("Input.Variants[1].FirstOptionValueId", PendingOptionValueKey.For(0, 1).ToString("D")),
        ("Input.Variants[1].SKU", "RK-YESIL"),
        ("Input.Variants[1].Price", secondPrice),
        ("Input.Variants[1].StockQuantity", "6"),
    ];

    [Fact]
    public async Task SaveNewProduct_WithTwoColoursTypedOnTheSameForm_WritesOneProductWithItsOptionAndBothVariants_T606_P13()
    {
        await using WebApplicationFactory<Program> factory = Open();
        using HttpClient client = ClientOf(factory);

        using HttpResponseMessage response = await client.PostAsync(
            new Uri(ProductFormModel.NewPath + "?handler=SaveProduct", UriKind.Relative),
            new FormUrlEncodedContent(NewColourProductFields("12").Select(f => new KeyValuePair<string, string>(f.Name, f.Value))),
            Ct);

        Assert.Equal(HttpStatusCode.SeeOther, response.StatusCode);
        await using AppDbContext check = ListSeed.Open(_database.Dsn);
        Product product = await check.Products.AsNoTracking().SingleAsync(Ct);
        Assert.Equal("Renkli kupa", product.Name);
        Option option = await check.Options.AsNoTracking().SingleAsync(o => o.ProductId == product.Id, Ct);
        Dictionary<string, Guid> values = await check.OptionValues.AsNoTracking().Where(v => v.OptionId == option.Id).ToDictionaryAsync(v => v.Value, v => v.Id, Ct);
        Assert.Equal(["Mavi", "Yeşil"], values.Keys.Order(StringComparer.Ordinal));
        Dictionary<string, Guid?> bound = await check.Variants.AsNoTracking().Where(v => v.ProductId == product.Id).ToDictionaryAsync(v => v.SKU, v => v.FirstOptionValueId, Ct);
        Assert.Equal(values["Mavi"], bound["RK-MAVI"]);
        Assert.Equal(values["Yeşil"], bound["RK-YESIL"]);
    }

    [Fact]
    public async Task SaveNewProduct_Refused_DrawsTheTypedValuesAsTheVariantRowsChoices_AndNoBlankOptionRowGrows_T606_P13()
    {
        await using WebApplicationFactory<Program> factory = Open();
        using HttpClient client = ClientOf(factory);

        using HttpResponseMessage response = await client.PostAsync(
            new Uri(ProductFormModel.NewPath + "?handler=SaveProduct", UriKind.Relative),
            new FormUrlEncodedContent(NewColourProductFields(string.Empty).Select(f => new KeyValuePair<string, string>(f.Name, f.Value))),
            Ct);
        string html = WebUtility.HtmlDecode(await response.Content.ReadAsStringAsync(Ct));

        Assert.Equal(HttpStatusCode.UnprocessableEntity, response.StatusCode);
        Assert.Contains($"<option value=\"{PendingOptionValueKey.For(0, 1):D}\" selected", html, StringComparison.Ordinal);
        Assert.Contains($"<option value=\"{PendingOptionValueKey.For(0, 0):D}\"", html, StringComparison.Ordinal);

        // The blank value row the form sent (Values[2]) is not kept: the two typed values and the one spare slot are drawn, no fourth row (a kept blank row would push the spare slot to number 3).
        Assert.Contains("name=\"Input.Options[0].Values[2].Value\"", html, StringComparison.Ordinal);
        Assert.DoesNotContain("name=\"Input.Options[0].Values[3].Value\"", html, StringComparison.Ordinal);
        Assert.Equal(0, await ProductCountAsync());
    }

    [Fact]
    public async Task SaveNewProduct_Refused_WithTheOptionNameBlank_LabelsTheVariantRowsSelectWithTheScriptsFallback_T606_D1()
    {
        await using WebApplicationFactory<Program> factory = Open();
        using HttpClient client = ClientOf(factory);
        IEnumerable<KeyValuePair<string, string>> fields = NewColourProductFields(string.Empty).Select(f => new KeyValuePair<string, string>(f.Name, f.Name == "Input.Options[0].Name" ? string.Empty : f.Value));

        using HttpResponseMessage response = await client.PostAsync(new Uri(ProductFormModel.NewPath + "?handler=SaveProduct", UriKind.Relative), new FormUrlEncodedContent(fields), Ct);
        string html = WebUtility.HtmlDecode(await response.Content.ReadAsStringAsync(Ct));

        Assert.Equal(HttpStatusCode.UnprocessableEntity, response.StatusCode);
        Assert.Contains($"<label for=\"product-variant-0-option-0\">{ProductFormModel.UnnamedOptionLabel}</label>", html, StringComparison.Ordinal);
        Assert.DoesNotContain("<label for=\"product-variant-0-option-0\"></label>", html, StringComparison.Ordinal);
        Assert.Contains($"data-unnamed-option=\"{ProductFormModel.UnnamedOptionLabel}\"", html, StringComparison.Ordinal);
    }

    [Theory]
    [InlineData(null, "Seçenek")]
    [InlineData("", "Seçenek")]
    [InlineData("   ", "Seçenek")]
    [InlineData(" Renk ", "Renk")]
    public void TheOptionLabel_IsTheNameOrTheOneFallback_T606_D1(string? name, string expected)
    {
        Assert.Equal(expected, ProductFormModel.OptionLabel(name));
    }

    [Fact]
    public async Task TheProductFormHtml_DrawsTheStockAndFileFieldsForEveryType_HiddenForTheTypesTheyAreNotFor_T606_P13()
    {
        await using WebApplicationFactory<Program> factory = Open();
        using HttpClient client = ClientOf(factory);

        (_, string html) = await GetAsync(client, ProductFormModel.NewPath);

        Assert.Contains("data-js=\"type-only\" data-product-types=\"Physical Service\"", html, StringComparison.Ordinal);
        Assert.Contains("data-js=\"type-only\" data-product-types=\"Digital\" hidden", html, StringComparison.Ordinal);
        Assert.Contains("data-js=\"stock-label\"", html, StringComparison.Ordinal);
    }

    private async Task<int> ProductCountAsync()
    {
        await using AppDbContext db = ListSeed.Open(_database.Dsn);
        return await db.Products.AsNoTracking().CountAsync(Ct);
    }

    [Fact]
    public void TheGatesVariantCondition_SaysVariant_NotOption_T606_P13()
    {
        Assert.Equal("en az bir yayındaki varyant", ProductFormModel.ConditionName(PublishCondition.PublishedVariant));
        Assert.Equal("yayındaki her varyantın dosyası", ProductFormModel.ConditionName(PublishCondition.DigitalFile));
    }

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

    [Fact]
    public async Task UploadImage_OnTheNewForm_DrawsTheThumbnailAsAnImage_AndLeavesNoBlankOptionRow_T606_P13()
    {
        await using WebApplicationFactory<Program> factory = Open();
        using HttpClient client = ClientOf(factory);

        using HttpResponseMessage response = await UploadAsync(
            client,
            ProductFormModel.NewPath,
            ImageFixtures.Png(120, 80),
            ProductFormModel.GalleryTarget,
            ("Input.ProductType", nameof(ProductType.Physical)),
            ("Input.Name", "Renkli kupa"),
            ("Input.Options[0].Name", "Renk"),
            ("Input.Options[0].Values[0].Value", "Mavi"),
            ("Input.Options[0].Values[1].Value", string.Empty),
            ("Input.Options[1].Name", string.Empty),
            ("Input.Options[1].Values[0].Value", string.Empty));
        string html = WebUtility.HtmlDecode(await response.Content.ReadAsStringAsync(Ct));

        Assert.Equal(HttpStatusCode.OK, response.StatusCode);
        Guid imageId = await NewestImageAsync();
        Assert.Contains($"<img class=\"product-form__thumb\" src=\"/gorsel/{imageId:D}\"", html, StringComparison.Ordinal);


        // The blank rows the browser sent are dropped: the filled option holds its one value and the form's one spare value slot (Values[1]), no third slot (the kept blank value row would push the spare slot to number 2).
        Assert.Contains("name=\"Input.Options[0].Name\" value=\"Renk\"", html, StringComparison.Ordinal);
        Assert.Contains("name=\"Input.Options[0].Values[1].Value\"", html, StringComparison.Ordinal);
        Assert.DoesNotContain("name=\"Input.Options[0].Values[2].Value\"", html, StringComparison.Ordinal);
    }
}
