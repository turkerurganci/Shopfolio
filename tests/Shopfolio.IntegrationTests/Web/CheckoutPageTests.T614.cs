using System.Text.RegularExpressions;

using Microsoft.AspNetCore.Mvc.Testing;

namespace Shopfolio.IntegrationTests.Web;

/// <summary>
/// T614 (K-1678, note 3): the payment step's section title and the box title under it said the same words one right after the other. The section's heading stays; the box's own title is for readers
/// only, so the group's accessible name is kept and the words are on the screen once.
/// </summary>
public sealed partial class CheckoutPageTests
{
    [Fact]
    public async Task ThePaymentMethodBoxTitle_IsForReadersOnly_AndTheSectionHeadingIsTheOneOnTheScreen_T614()
    {
        (string memberKey, Guid memberId) = await TestSessions.CustomerAsync(_database.Dsn);
        await SeedMemberCartAsync(memberId);
        await using WebApplicationFactory<Program> factory = Open(salesOpen: true);

        string html = (await GetAsync(factory, Customer(memberKey))).Html;

        Assert.Contains("<h2 id=\"checkout-method\">Ödeme yöntemi</h2>", html, StringComparison.Ordinal);
        Assert.Single(Regex.Matches(html, "<legend[^>]*>Ödeme yöntemi</legend>", RegexOptions.CultureInvariant, TimeSpan.FromSeconds(2)));
        Assert.Contains("<legend class=\"u-visually-hidden\">Ödeme yöntemi</legend>", html, StringComparison.Ordinal);
    }
}
