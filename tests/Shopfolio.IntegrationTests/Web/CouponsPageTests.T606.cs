using System.Net;

using Microsoft.AspNetCore.Mvc.Testing;

namespace Shopfolio.IntegrationTests.Web;

/// <summary>T606 (P2-5; DEMO_E2E_F6 step 17): the minimum basket amount's label does not say "zorunlu" and "isteğe bağlı" together; the condition is the hint's.</summary>
public sealed partial class CouponsPageTests
{
    [Fact]
    public async Task TheCouponForm_MinimumBasketLabel_IsOneWord_AndTheConditionIsTheHint_T606_P25()
    {
        await using WebApplicationFactory<Program> factory = Open();
        using HttpClient client = ClientOf(factory);

        (HttpStatusCode status, string html) = await GetAsync(client, $"{Path}/yeni");
        string text = WebUtility.HtmlDecode(html);

        Assert.Equal(HttpStatusCode.OK, status);
        Assert.Contains("Asgari sepet tutarı", text, StringComparison.Ordinal);
        Assert.DoesNotContain("sabit tutarlı kuponda zorunlu (isteğe bağlı)", text, StringComparison.Ordinal);
        Assert.DoesNotContain("kuponda zorunlu — ", text, StringComparison.Ordinal);
        Assert.DoesNotContain("Asgari sepet tutarı —", text, StringComparison.Ordinal);
        Assert.DoesNotContain("Yüzde —", text, StringComparison.Ordinal);
        Assert.DoesNotContain("Tutar —", text, StringComparison.Ordinal);
        Assert.Contains("Sabit tutarlı kuponda zorunludur; yüzdesel kuponda boş bırakılabilir.", text, StringComparison.Ordinal);
    }
}
