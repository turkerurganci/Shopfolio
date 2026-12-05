using System.Net;
using System.Text.RegularExpressions;

using Microsoft.AspNetCore.Mvc.Testing;

using Shopfolio.Infrastructure.Notices;
using Shopfolio.Pages.Panel;

namespace Shopfolio.IntegrationTests.Web;

/// <summary>
/// T611 on E-47 (DEMO_E2E_F6_4 steps 8-9): P4-3 (KK23) - the publication comes back with "Kaydedildi" as the draft's save does (07 6.3.1: UC-174 -> UC-102); P4-12 (KK32) - a text that has no
/// published version says so once in its section (04 9.19.3: the published line), not again in the completion line.
/// </summary>
public sealed partial class LegalTextPageTests
{
    [Fact]
    public async Task APublication_ComesBackWithSaved_AndThePageDrawsIt_T611_P43_KK23()
    {
        await using WebApplicationFactory<Program> factory = Open();
        using HttpClient client = ClientOf(factory, panel: true);

        using HttpResponseMessage response = await client.PostAsync(
            PanelPath + "?handler=PublishLegalText",
            Form(("Input.LegalTextType", "CookiePolicy"), ("Input.Text", "<p>çerez politikası</p>"), ("Input.Version", "1")),
            Ct);
        string? location = response.Headers.Location?.OriginalString;
        (HttpStatusCode status, string html) = await GetAsync(client, location ?? PanelPath);

        Assert.Equal((HttpStatusCode.SeeOther, NoticeParameter.Address(PanelPath, NoticeCode.Saved)), (response.StatusCode, location));
        Assert.Equal(HttpStatusCode.OK, status);
        Assert.Single(Regex.Matches(WebUtility.HtmlDecode(html), "<span class=\"message__text\">Kaydedildi</span>"));
    }

    [Fact]
    public async Task ATextWithoutAPublishedVersion_SaysItOnceInItsSection_T611_P412_KK32()
    {
        await using WebApplicationFactory<Program> factory = Open();
        using HttpClient client = ClientOf(factory, panel: true);

        (HttpStatusCode status, string html) = await GetAsync(client, PanelPath);
        string text = WebUtility.HtmlDecode(html);

        // DEMO_E2E_F6_4 steps 8-9: "Henüz yayına alınmadı" stood on the published line and again in the completion line of the same section.
        Assert.Equal(HttpStatusCode.OK, status);
        foreach (string section in new[] { "privacy-notice", "cookie-policy" })
        {
            Assert.Single(Regex.Matches(SectionOf(text, section), LegalTextsModel.NotPublishedText));
        }
    }
}
