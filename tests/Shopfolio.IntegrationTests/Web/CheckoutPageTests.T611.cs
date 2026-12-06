using System.Text.RegularExpressions;

using Microsoft.AspNetCore.Mvc.Testing;

namespace Shopfolio.IntegrationTests.Web;

/// <summary>
/// T611 part B (DEMO_E2E_F6_4). P4-5 (steps 29-33): a summary line said "El Yapımı Kupa × 2 500 TL" - the quantity and the amount ran together; each is a cell of its own now. P4-1 (steps 10-11; K-1660):
/// the form's first submit button - the one Enter sends - is the confirmation's own send (no formaction), not the sign-in link nor "Uygula".
/// </summary>
public sealed partial class CheckoutPageTests
{
    [Fact]
    public async Task TheSummaryLine_SaysTheQuantityAndTheAmountApart_T611_P45()
    {
        (string memberKey, Guid memberId) = await TestSessions.CustomerAsync(_database.Dsn);
        await SeedMemberCartAsync(memberId);
        await using WebApplicationFactory<Program> factory = Open(salesOpen: true);

        string html = (await GetAsync(factory, Customer(memberKey))).Html;
        Assert.DoesNotContain("<span>× ", html, StringComparison.Ordinal);
        Assert.Matches(new Regex("<li class=\"checkout__line\"><span class=\"checkout__line-name\">[^<]+</span> <span class=\"checkout__line-quantity\">\\d+ adet</span> <span class=\"checkout__line-amount\">[^<]+ TL</span></li>", RegexOptions.CultureInvariant, TimeSpan.FromSeconds(1)), html);
    }

    [Fact]
    public async Task TheHowTheOrderIsPlacedText_IsABulletedListOfItsFourItems_T611()
    {
        (string memberKey, Guid memberId) = await TestSessions.CustomerAsync(_database.Dsn);
        await SeedMemberCartAsync(memberId);
        await using WebApplicationFactory<Program> factory = Open(salesOpen: true);

        string html = (await GetAsync(factory, Customer(memberKey))).Html;
        Match list = Regex.Match(html, "<ul class=\"checkout__guide\">(.*?)</ul>", RegexOptions.CultureInvariant | RegexOptions.Singleline, TimeSpan.FromSeconds(1));
        Assert.True(list.Success, "işlem rehberi madde işaretli liste değil");
        MatchCollection items = Regex.Matches(list.Groups[1].Value, "<li[^>]*>(.*?)</li>", RegexOptions.CultureInvariant | RegexOptions.Singleline, TimeSpan.FromSeconds(1));
        Assert.Equal(Shopfolio.Modules.Settings.Contracts.ProcessGuide.Sections.Count, items.Count);
        for (int i = 0; i < items.Count; i++)
        {
            Shopfolio.Modules.Settings.Contracts.ProcessGuideSection section = Shopfolio.Modules.Settings.Contracts.ProcessGuide.Sections[i];
            Assert.Equal($"{i + 1}. {section.Title}\n{section.Text}", System.Net.WebUtility.HtmlDecode(items[i].Groups[1].Value));
        }
    }

    [Theory]
    [InlineData(true)]
    [InlineData(false)]
    public async Task TheFormsFirstSubmitButton_IsTheConfirmationsSend_T611_P41(bool member)
    {
        string? memberKey = null;
        string? guestKey = null;
        if (member)
        {
            (string key, Guid memberId) = await TestSessions.CustomerAsync(_database.Dsn);
            await SeedMemberCartAsync(memberId);
            memberKey = key;
        }
        else
        {
            guestKey = await SeedGuestCartAsync(Shopfolio.Modules.Catalog.Contracts.ProductType.Physical);
        }

        await using WebApplicationFactory<Program> factory = Open(salesOpen: true);
        string html = (await GetAsync(factory, member ? Customer(memberKey!) : GuestCart(guestKey!))).Html;
        int formStart = html.IndexOf("id=\"checkout-form\"", StringComparison.Ordinal);
        Assert.True(formStart > 0);
        Match first = Regex.Match(html[formStart..], "<button [^>]*type=\"submit\"[^>]*>", RegexOptions.CultureInvariant, TimeSpan.FromSeconds(1));
        Assert.True(first.Success);
        Assert.DoesNotContain("formaction", first.Value, StringComparison.Ordinal);
        Assert.Contains("form=\"checkout-form\"", first.Value, StringComparison.Ordinal);
    }

    // G1 E-13 (04 5.13.32; K-1668): the summary is the wide class's right column, so in the markup - the Tab order - it comes after the sections and before the confirmation; the narrow class's
    // folded row (the item count and the total) heads the sections and leads to it. One summary, one coupon field.
    [Fact]
    public async Task TheSummary_FollowsTheSections_AndTheFoldedRowHeadsThem_T611_G1()
    {
        (string memberKey, Guid memberId) = await TestSessions.CustomerAsync(_database.Dsn);
        await SeedMemberCartAsync(memberId);
        await using WebApplicationFactory<Program> factory = Open(salesOpen: true);

        string html = (await GetAsync(factory, Customer(memberKey))).Html;
        int fold = html.IndexOf("class=\"checkout__fold-row\" href=\"#checkout-summary\"", StringComparison.Ordinal);
        int contact = html.IndexOf("aria-labelledby=\"checkout-contact\"", StringComparison.Ordinal);
        int method = html.IndexOf("aria-labelledby=\"checkout-method\"", StringComparison.Ordinal);
        int summary = html.IndexOf("<aside class=\"checkout__summary\"", StringComparison.Ordinal);
        int confirm = html.IndexOf("aria-labelledby=\"checkout-confirm\"", StringComparison.Ordinal);
        Assert.True(fold >= 0 && fold < contact, "katlanmış özet satırı bölümlerin başında değil");
        Assert.True(method >= 0 && method < summary && summary < confirm, $"özet bölümlerden sonra, onaydan önce değil (yöntem {method}, özet {summary}, onay {confirm})");
        Assert.Equal(1, Regex.Count(html, "<aside class=\"checkout__summary\""));
        Assert.Equal(1, Regex.Count(html, "id=\"coupon-field\""));
    }
}
