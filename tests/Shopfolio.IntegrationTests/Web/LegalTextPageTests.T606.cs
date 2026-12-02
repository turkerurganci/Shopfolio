using System.Net;

using Microsoft.AspNetCore.Mvc.Testing;

namespace Shopfolio.IntegrationTests.Web;

/// <summary>T606 (P1-4; DEMO_E2E_F6 step 8; 02 3.33.2; 04 9.19.7, 9.19.11; K-1648): the hosting location is written in its place, and a square-bracketed placeholder left in a text is not published.</summary>
public sealed partial class LegalTextPageTests
{
    private const string TemplateWithLocationSentence =
        "<p>{{LegalName}} aydınlatma metni</p>\n<h3>Barındırma ve e-posta altyapısının konumu</h3>\n<p>[Barındırma sağlayıcısının ve konumunun adını buraya yazın.]</p>";

    [Fact]
    public async Task ThePublicNotice_CarriesTheHostingLocationInItsSection_AndNoSquareBracketLeft_T606_P14()
    {
        await InsertPublishedAsync("PrivacyNotice", 1, TemplateWithLocationSentence, "Frankfurt, Almanya");
        await using WebApplicationFactory<Program> factory = Open();
        using HttpClient client = ClientOf(factory, panel: false);

        (HttpStatusCode status, string notice) = await GetAsync(client, "/aydinlatma-metni");

        Assert.Equal(HttpStatusCode.OK, status);
        Assert.Contains("Frankfurt, Almanya", notice, StringComparison.Ordinal);
        Assert.DoesNotContain("[Barındırma sağlayıcısının", notice, StringComparison.Ordinal);
        Assert.DoesNotContain("buraya yazın", notice, StringComparison.Ordinal);
    }

    [Theory]
    [InlineData("PrivacyNotice", "<p>{{LegalName}} metni [İletişim bilgisi]</p>")]
    [InlineData("CookiePolicy", "<p>çerez politikası [barındırma sağlayıcısı]</p>")]
    public async Task APublication_OfATextThatStillHoldsAPlaceholder_Is422_WithTheCodeNamed_AndOpensNoVersion_T606_P14(string type, string text)
    {
        await using WebApplicationFactory<Program> factory = Open();
        using HttpClient client = ClientOf(factory, panel: true);

        using HttpResponseMessage response = await client.PostAsync(
            PanelPath + "?handler=PublishLegalText",
            Form(("Input.LegalTextType", type), ("Input.Text", text), ("Input.HostingLocation", "Avrupa"), ("Input.Version", "1")),
            Ct);
        string html = WebUtility.HtmlDecode(await response.Content.ReadAsStringAsync(Ct));

        Assert.Equal(HttpStatusCode.UnprocessableEntity, response.StatusCode);
        Assert.Contains("doldurulmamış köşeli parantezli yer tutucu", html, StringComparison.Ordinal);
        Assert.Empty(await NumbersAsync(type));
    }

    [Fact]
    public async Task APublication_OfAPrivacyNoticeWhoseOnlyBracketIsTheHostingSentence_IsAccepted_BecauseTheLocationFillsIt_T606_P14()
    {
        await using WebApplicationFactory<Program> factory = Open();
        using HttpClient client = ClientOf(factory, panel: true);

        using HttpResponseMessage response = await client.PostAsync(
            PanelPath + "?handler=PublishLegalText",
            Form(("Input.LegalTextType", "PrivacyNotice"), ("Input.Text", TemplateWithLocationSentence), ("Input.HostingLocation", "Frankfurt, Almanya"), ("Input.Version", "1")),
            Ct);

        Assert.Equal(HttpStatusCode.SeeOther, response.StatusCode);
        Assert.Equal([1], await NumbersAsync("PrivacyNotice"));
    }
}
