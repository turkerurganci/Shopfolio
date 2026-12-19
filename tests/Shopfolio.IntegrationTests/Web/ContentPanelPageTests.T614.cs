using System.Net;

using Microsoft.AspNetCore.Mvc.Testing;

using Shopfolio.Modules.CorporateContent;
using Shopfolio.Pages.Frame;

namespace Shopfolio.IntegrationTests.Web;

/// <summary>
/// T614 fix 1 (K-1678, note 1): the corporate content list is a card list on the narrow class, built by hand and not by the shared table; its announcement card's date range stood bare. It now says what
/// it is, and only the label is new on the screen.
/// </summary>
public sealed partial class ContentPanelPageTests
{
    [Fact]
    public async Task TheAnnouncementCard_SaysWhatItsDateRangeIs_T614()
    {
        Announcement announcement = Announcement.Create(Base);
        announcement.Text = "Bayram tatili";
        announcement.StartDate = new DateOnly(2026, 12, 4);
        announcement.EndDate = new DateOnly(2027, 1, 4);
        await SaveAsync(c => c.Announcements.Add(announcement));
        await using WebApplicationFactory<Program> factory = Open();
        using HttpClient client = ClientOf(factory);

        (HttpStatusCode status, string html) = await GetAsync(client, PanelFramePaths.CorporateContent);

        Assert.Equal(HttpStatusCode.OK, status);
        Assert.Contains("<span class=\"content-row__dates\">Tarih aralığı: 04.12.2026 – 04.01.2027</span>", html, StringComparison.Ordinal);
    }
}
