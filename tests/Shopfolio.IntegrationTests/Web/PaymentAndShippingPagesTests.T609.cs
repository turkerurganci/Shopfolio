using System.Net;

using Microsoft.AspNetCore.Mvc.Testing;

namespace Shopfolio.IntegrationTests.Web;

/// <summary>
/// T609 düzeltme 1, B2 (P2-16; DEMO_E2E_F6_2 step 7): the shipping section's amounts are drawn back with their kuruş digits after a save - the page's own call, not only the format function, is measured.
/// </summary>
public sealed partial class PaymentAndShippingPagesTests
{
    [Fact]
    public async Task TheSavedShippingAmounts_AreDrawnWithTheirKurusDigits_AfterTheSave_T609_P216()
    {
        await using WebApplicationFactory<Program> factory = Open();
        using HttpClient client = ClientOf(factory);

        using HttpResponseMessage saved = await client.PostAsync(ShippingPath + "?handler=SaveShippingFee", Form(("Input.ShippingFee", "89,90"), ("Input.FreeShippingThreshold", "750,50"), ("Input.MinimumOrderAmount", "120,10"), ("Input.ShippingFeeVersion", "1")), Ct);
        (HttpStatusCode status, string html) = await GetAsync(client, ShippingPath);

        Assert.Equal(HttpStatusCode.SeeOther, saved.StatusCode);
        Assert.Equal(HttpStatusCode.OK, status);
        Assert.Equal("89,90", FieldValue(html, "Input.ShippingFee"));
        Assert.Equal("750,50", FieldValue(html, "Input.FreeShippingThreshold"));
        Assert.Equal("120,10", FieldValue(html, "Input.MinimumOrderAmount"));
    }
}
