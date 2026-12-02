using System.Net;

using Microsoft.AspNetCore.Mvc.Testing;

using Shopfolio.Infrastructure;

namespace Shopfolio.IntegrationTests.Web;

/// <summary>T606 (P2-16; DEMO_E2E_F6 step 49; 02 9.3.4; 07 6.3.1; 08 2.2.7; K-1648): the removal says it was done, and the accepted invitation is told to every administrator.</summary>
public sealed partial class AdminAccountsPageTests
{
    [Fact]
    public async Task Removing_AnotherAdministrator_AnswersWithTheRemovedNotice_T606_P216()
    {
        Guid target = await AddAdminIdAsync("Çıkarılacak", "cikarilacak@example.com");
        using HttpClient client = ClientOf(Open());

        using HttpResponseMessage response = await PostAsync(client, "RemoveAdmin", ("Input.AdminId", target.ToString("D")), ("Input.Confirmed", "true"));
        (_, string html) = await GetAsync(client, response.Headers.Location!.OriginalString);

        Assert.Equal(HttpStatusCode.SeeOther, response.StatusCode);
        Assert.Contains("notice=AdminRemoved", response.Headers.Location?.OriginalString, StringComparison.Ordinal);
        Assert.Contains("Yönetici kaldırıldı", html, StringComparison.Ordinal);
    }

    [Fact]
    public async Task AcceptingAnInvitation_QueuesTheF6NoticeForEveryAdministratorAndTheNewOne_T606_P216()
    {
        await using WebApplicationFactory<Program> factory = Open();
        using HttpClient admin = ClientOf(factory);
        using HttpClient visitor = ForgeryTokenHandler.CreateClient(factory);
        (await PostAsync(admin, "SendAdminInvitation", ("Input.Email", "kabul@example.com"))).Dispose();
        string key = await InvitationKeyAsync(factory, "kabul@example.com");
        long before = await ScalarAsync<long>("SELECT count(*) FROM dispatch_records WHERE dispatch_type = 'F6'");

        using HttpResponseMessage accept = await visitor.PostAsync(
            new Uri($"{InvitePath}/{key}?handler=AcceptAdminInvitation", UriKind.Relative),
            new FormUrlEncodedContent([new("Input.Name", "Kabul Eden"), new("Input.Password", AcceptedPassword)]),
            Ct);

        Assert.Equal(1L, await ScalarAsync<long>("SELECT count(*) FROM admins WHERE email = 'kabul@example.com'"));
        Guid created = await ScalarAsync<Guid>("SELECT id FROM admins WHERE email = 'kabul@example.com'");
        Assert.Equal(2L, await ScalarAsync<long>($"SELECT count(*) FROM dispatch_records WHERE dispatch_type = 'F6' AND related_record_id = '{created}'"));
        Assert.Equal(before + 2, await ScalarAsync<long>("SELECT count(*) FROM dispatch_records WHERE dispatch_type = 'F6'"));
        Assert.True(accept.StatusCode is HttpStatusCode.SeeOther or HttpStatusCode.OK, $"The acceptance answered {accept.StatusCode}.");
    }
}
