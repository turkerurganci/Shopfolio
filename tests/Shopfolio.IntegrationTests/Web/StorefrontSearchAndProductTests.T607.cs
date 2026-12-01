using System.Net;

using Microsoft.AspNetCore.Mvc.Testing;
using Microsoft.EntityFrameworkCore;

using Shopfolio.Infrastructure;
using Shopfolio.Infrastructure.Security;
using Shopfolio.Modules.AfterSales.Contracts;
using Shopfolio.Modules.Catalog.Contracts;
using Shopfolio.Pages.Storefront;

namespace Shopfolio.IntegrationTests.Web;

/// <summary>
/// T607 on the product page (DEMO_E2E_F6 steps 23 and 56; 04 5.4.5, 5.4.8; K-1645): the withdrawal exemption and its reason - the condition for a conditional reason - stand under the delivery
/// information in the words of the Preliminary Information Form's template, a product without an exemption has no such line, and a sold-out product does not promise to be shipped.
/// </summary>
public sealed partial class StorefrontSearchAndProductTests
{
    private async Task SetExemptionAsync(Guid productId, WithdrawalExemptionReason? reason)
    {
        await using AppDbContext db = NewContext();
        await db.Products.Where(p => p.Id == productId).ExecuteUpdateAsync(s => s.SetProperty(p => p.WithdrawalExemptionReason, reason), Ct);
    }

    [Theory]
    [InlineData(WithdrawalExemptionReason.HygieneSensitive)]
    [InlineData(WithdrawalExemptionReason.MadeToOrder)]
    public async Task AProductWithAnExemption_ShowsItAndItsReason_InTheTemplatesWords_OnItsPage_P15(WithdrawalExemptionReason reason)
    {
        SeededProduct product = await SeedAsync("İstisnalı kupa");
        await SetExemptionAsync(product.ProductId, reason);
        await using WebApplicationFactory<Program> factory = Open();
        using HttpClient client = ForgeryTokenHandler.CreateClient(factory);

        Reply page = await GetAsync(client, $"/urun/{product.Slug}");

        Assert.Equal(HttpStatusCode.OK, page.Status);
        Assert.Contains($"<p class=\"delivery__exemption\">{WithdrawalExemptions.ExemptionNote(reason)}</p>", page.Text, StringComparison.Ordinal);
        Assert.Equal(1, System.Text.RegularExpressions.Regex.Count(page.Text, "delivery__exemption", System.Text.RegularExpressions.RegexOptions.CultureInvariant, TimeSpan.FromSeconds(2)));
    }

    [Fact]
    public async Task AProductWithoutAnExemption_HasNoExemptionLine_OnItsPage_P15()
    {
        SeededProduct product = await SeedAsync("İstisnasız kupa");
        await using WebApplicationFactory<Program> factory = Open();
        using HttpClient client = ForgeryTokenHandler.CreateClient(factory);

        Reply page = await GetAsync(client, $"/urun/{product.Slug}");

        Assert.Equal(HttpStatusCode.OK, page.Status);
        Assert.DoesNotContain("delivery__exemption", page.Text, StringComparison.Ordinal);
        Assert.DoesNotContain("Cayma hakkı", MainOf(page), StringComparison.Ordinal);
    }

    [Fact]
    public async Task ASoldOutProduct_DoesNotPromiseToBeShipped_AndOneOnSaleDoes_P214()
    {
        SeededProduct onSale = await SeedAsync("Stoklu kupa", variants: new VariantSpec(Stock: 5));
        SeededProduct soldOut = await SeedAsync("Tükenmiş kupa", variants: new VariantSpec(Stock: 0));
        await using WebApplicationFactory<Program> factory = Open();
        using HttpClient client = ForgeryTokenHandler.CreateClient(factory);

        Reply selling = await GetAsync(client, $"/urun/{onSale.Slug}");
        Reply gone = await GetAsync(client, $"/urun/{soldOut.Slug}");

        Assert.Contains("iş günü içinde kargoya verilir", selling.Text, StringComparison.Ordinal);
        Assert.Contains(ProductView.SoldOutText, gone.Text, StringComparison.Ordinal);
        Assert.DoesNotContain("kargoya verilir", MainOf(gone), StringComparison.Ordinal);
    }
}
