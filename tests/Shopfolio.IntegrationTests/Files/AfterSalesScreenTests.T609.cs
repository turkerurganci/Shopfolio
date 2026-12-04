using System.Net;

using Shopfolio.Infrastructure.Notices;
using Shopfolio.Infrastructure.Routing;

namespace Shopfolio.IntegrationTests.Files;

/// <summary>
/// T609 (P2-10; DEMO_E2E_F6_2 steps 41, 43): the withdrawal declaration and the customer's refund IBAN say their success on the order page - the demo saw no message after either. The declaration comes
/// back with "Kaydedildi" (07 6.3.1: UC-43 -> UC-33, UC-34; K-1655), and the order page draws the code the IBAN's save (UC-35) and the declaration send.
/// </summary>
public sealed partial class AfterSalesScreenTests
{
    private const string SavedMessage = "<span class=\"message__text\">Kaydedildi</span>";

    [Fact]
    public async Task TheConfirmedWithdrawal_ComesBackWithSaved_AndTheOrderPageDrawsIt_P2_10()
    {
        await using FileEndpointsHost host = new(_database.Dsn);
        (_, string key, Guid itemId, _) = await SeedAsync(host, "Shipped", 1);

        using HttpResponseMessage confirmed = await PostAsync(host, Withdrawal(key), "SubmitWithdrawal", [.. Row(0, itemId, "1", 1), new("Iban", ValidIban), new("Confirmed", "true")]);
        using HttpResponseMessage page = await host.Client.GetAsync(At(confirmed.Headers.Location!.OriginalString), Ct);
        string html = WebUtility.HtmlDecode(await page.Content.ReadAsStringAsync(Ct));
        using HttpResponseMessage plain = await host.Client.GetAsync(At(OrderRoutes.AccessPath(key)), Ct);

        Assert.Equal(NoticeParameter.Address(OrderRoutes.AccessPath(key), NoticeCode.Saved), confirmed.Headers.Location!.OriginalString);
        Assert.Equal(HttpStatusCode.OK, page.StatusCode);
        Assert.Contains(SavedMessage, html, StringComparison.Ordinal);
        Assert.DoesNotContain(SavedMessage, WebUtility.HtmlDecode(await plain.Content.ReadAsStringAsync(Ct)), StringComparison.Ordinal);
    }
}
