using System.Net;

using Shopfolio.Infrastructure.Notices;
using Shopfolio.Infrastructure.Routing;

namespace Shopfolio.IntegrationTests.Files;

/// <summary>
/// T610 part B (P3-1; DEMO_E2E_F6_3 step 42): the customer's defect claim comes back with "Kaydedildi" as the withdrawal does (07 6.3.1: UC-45 -> UC-33, UC-34; K-1659), and the order page draws it;
/// the page without the code draws none.
/// </summary>
public sealed partial class AfterSalesScreenTests
{
    [Fact]
    public async Task TheSubmittedDefectClaim_ComesBackWithSaved_AndTheOrderPageDrawsIt_T610_P31_KK2()
    {
        await using FileEndpointsHost host = new(_database.Dsn);
        (_, string key, Guid itemId, _) = await SeedAsync(host, "Shipped", 1);
        string root = OrderRoutes.AccessPath(key);

        using HttpResponseMessage submitted = await PostAsync(host, ClaimScreen(key), "SubmitDefectClaim", [new("OrderItemId", itemId.ToString()), new("Quantity", "1"), new("Description", "Çatlak")]);
        using HttpResponseMessage page = await host.Client.GetAsync(At(submitted.Headers.Location!.OriginalString), Ct);
        using HttpResponseMessage plain = await host.Client.GetAsync(At(root), Ct);

        Assert.Equal((HttpStatusCode.SeeOther, NoticeParameter.Address(root, NoticeCode.Saved)), (submitted.StatusCode, submitted.Headers.Location!.OriginalString));
        Assert.Equal(HttpStatusCode.OK, page.StatusCode);
        Assert.Contains(SavedMessage, WebUtility.HtmlDecode(await page.Content.ReadAsStringAsync(Ct)), StringComparison.Ordinal);
        Assert.DoesNotContain(SavedMessage, WebUtility.HtmlDecode(await plain.Content.ReadAsStringAsync(Ct)), StringComparison.Ordinal);
    }
}
