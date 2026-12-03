using System.Net;
using System.Text.RegularExpressions;

using Microsoft.AspNetCore.Mvc.Testing;

using Shopfolio.Modules.Catalog;

namespace Shopfolio.IntegrationTests.Web;

/// <summary>
/// T609 düzeltme 1, B2 (P2-16; DEMO_E2E_F6_2 step 17): a fixed-amount coupon's form draws its amount and its minimum basket with their kuruş digits - the page's own calls are measured, each on its own.
/// </summary>
public sealed partial class CouponsPageTests
{
    [Fact]
    public async Task AnAmountCouponsForm_DrawsTheAmountAndTheMinimumBasket_WithTheirKurusDigits_T609_P216()
    {
        Coupon coupon = await SeedAsync(Coupon.CreateAmount("KURUSKOD", 89.90m, 150.50m, Today.AddDays(-1), Today.AddDays(10), 5, DateTimeOffset.UtcNow));
        using HttpClient client = ClientOf(Open());

        (HttpStatusCode status, string html) = await GetAsync(client, $"{Path}/{coupon.Id:D}");

        Assert.Equal(HttpStatusCode.OK, status);
        Assert.Equal("89,90", DrawnValue(html, "Input.Amount"));
        Assert.Equal("150,50", DrawnValue(html, "Input.MinimumBasketAmount"));
    }

    /// <summary>The value attribute of the input tag named <paramref name="name"/>, as the page draws it; null when no such tag.</summary>
    private static string? DrawnValue(string html, string name)
    {
        foreach (Match tag in Regex.Matches(html, "<input[^>]*>", RegexOptions.None, TimeSpan.FromSeconds(5)))
        {
            if (tag.Value.Contains($"name=\"{name}\"", StringComparison.Ordinal))
            {
                Match value = Regex.Match(tag.Value, "value=\"([^\"]*)\"", RegexOptions.None, TimeSpan.FromSeconds(5));
                return value.Success ? WebUtility.HtmlDecode(value.Groups[1].Value) : string.Empty;
            }
        }

        return null;
    }
}
