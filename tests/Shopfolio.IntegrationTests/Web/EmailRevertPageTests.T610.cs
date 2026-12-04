using System.Net;

using Microsoft.AspNetCore.Mvc.Testing;

using Shopfolio.Infrastructure.Notices;
using Shopfolio.Pages.Components;

namespace Shopfolio.IntegrationTests.Web;

/// <summary>
/// T610 (P3-7; DEMO_E2E_F6_3 step 47): the revert's result says "Değişiklik süresince bağlanan Google girişi kaldırıldı" only when the revert removed one. An account without a Google sign-in
/// comes back with <c>EmailChangeReverted</c> and the sentence without Google; the account with one is <c>TheButton_GoesBackToTheEarlierAddress…</c> (<c>EmailChangeRevertedGoogleRemoved</c>).
/// </summary>
public sealed partial class EmailRevertPageTests
{
    [Fact]
    public async Task TheButton_OnAnAccountWithoutGoogle_TellsNoGoogleRemoval_T610_P37_KK8()
    {
        await using WebApplicationFactory<Program> factory = Open();
        using HttpClient client = ForgeryTokenHandler.CreateClient(factory);
        Seeded seeded = await SeedAsync(factory);

        using HttpResponseMessage post = await PostAsync(client, Path(seeded.Key), "RevertPendingEmailChange", null);
        (HttpStatusCode doneStatus, string done, _) = await GetAsync(factory, post.Headers.Location!.OriginalString);

        Assert.Equal((HttpStatusCode.SeeOther, $"{Path(seeded.Key)}?notice={NoticeCode.EmailChangeReverted}"), (post.StatusCode, post.Headers.Location.OriginalString));
        Assert.Equal(HttpStatusCode.OK, doneStatus);
        Assert.Contains(EmailRevertLandings.Reverted, done, StringComparison.Ordinal);
        Assert.DoesNotContain(EmailRevertLandings.RevertedWithGoogleRemoved, done, StringComparison.Ordinal);
    }
}
