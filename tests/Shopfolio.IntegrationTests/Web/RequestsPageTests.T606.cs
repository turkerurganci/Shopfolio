using System.Net;

using Microsoft.AspNetCore.Mvc.Testing;

using Shopfolio.Modules.CorporateContent;
using Shopfolio.Modules.CorporateContent.Contracts;
using Shopfolio.Pages.Panel;

namespace Shopfolio.IntegrationTests.Web;

/// <summary>T606 (P2-18; DEMO_E2E_F6 step 41; 04 E-45): the request's detail carries a link that opens the reply e-mail to the sender with the topic as the subject.</summary>
public sealed partial class RequestsPageTests
{
    [Fact]
    public async Task TheDetail_CarriesTheReplyLink_ToTheSendersAddress_WithTheTopicAsTheSubject_T606_P218()
    {
        ContactRequest request = await AddAsync("Ayşe Yılmaz", "ayse@example.com", ContactTopic.PersonalDataRequest, "Merhaba", new DateTimeOffset(2026, 11, 3, 10, 30, 0, TimeSpan.Zero));
        await using WebApplicationFactory<Program> factory = Open();
        using HttpClient client = ClientOf(factory);

        (HttpStatusCode status, string html) = await GetAsync(client, $"{ListPath}/{request.Id:D}");

        Assert.Equal(HttpStatusCode.OK, status);
        Assert.Contains($"<a href=\"mailto:ayse%40example.com?subject={Uri.EscapeDataString("KVKK talebi")}\" class=\"request-detail__reply\">{RequestDetailModel.ReplyLabel}</a>", html, StringComparison.Ordinal);
    }
}
