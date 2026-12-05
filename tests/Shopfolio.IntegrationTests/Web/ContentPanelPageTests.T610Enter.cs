using System.Net;

using Microsoft.AspNetCore.Mvc.Testing;

using Shopfolio.Infrastructure.Forms;
using Shopfolio.Modules.CorporateContent;
using Shopfolio.Modules.CorporateContent.Contracts;
using Shopfolio.Pages.Panel;

namespace Shopfolio.IntegrationTests.Web;

/// <summary>
/// T610 (K-1660): Enter in the corporate content's form is "Kaydet" - in every type, for a new record, a saved one, one with unsaved entries and after a version conflict - and in the product search's field
/// it is "Ara". The publish status changes by its own button only. The key itself is pressed in <c>EnterKeyTests</c>.
/// </summary>
public sealed partial class ContentPanelPageTests
{
    private const string SearchField = "Input.Search";
    private const string DrawnSearchField = "Input.DrawnSearch";

    public static TheoryData<PanelContentType> EveryContentType() => [.. Enum.GetValues<PanelContentType>()];

    [Theory]
    [MemberData(nameof(EveryContentType))]
    public async Task EnterIsTheSave_InEveryStateOfTheForm_K1660(PanelContentType type)
    {
        await using WebApplicationFactory<Program> factory = Open();
        using HttpClient client = ClientOf(factory);
        string newPath = ContentRoutes.NewPath(type);
        (_, string empty) = await GetAsync(client, newPath);
        (_, string refusedNew) = await ForgedPosts.SendAsync(client, $"{newPath}?handler=SaveContent", [.. DrawnForms.FieldsOf(empty, "content-save")]);
        string path = ContentRoutes.FormPath(type, await SeedContentAsync(type));
        (_, string saved) = await GetAsync(client, path);
        (string Name, string Value)[] entries = [.. DrawnForms.FieldsOf(saved, "content-save")];
        (_, string unsaved) = await ForgedPosts.SendAsync(client, $"{path}?handler=SaveContent", entries);
        (HttpStatusCode conflict, string conflicted) = await AnswerOfAsync(PostAsync(client, path, "SaveContent", With(entries, "Input.Version", "99")));

        Assert.Contains("id=\"content-unsaved\"", unsaved, StringComparison.Ordinal);
        Assert.Equal(HttpStatusCode.Conflict, conflict);
        Assert.Contains(ConflictControls.OverwriteLabel, conflicted, StringComparison.Ordinal);
        foreach ((string html, string formPath) in new[] { (empty, newPath), (refusedNew, newPath), (saved, path), (unsaved, path), (conflicted, path) })
        {
            (string address, string? fieldName) = DrawnForms.EnterOf(html, "content-save");
            Assert.Equal($"{formPath}?handler=SaveContent", address);
            Assert.True(fieldName is null or DrawnSearchField, $"Enter sends {fieldName}.");
        }
    }

    /// <summary>The search's field, without the script: Enter after another word was typed searches - nothing is written - and the same Enter with the word the page drew saves.</summary>
    [Theory]
    [InlineData("", "Dolap", true)]
    [InlineData("Dolap", "Masa", true)]
    [InlineData("Dolap", "Dolap", false)]
    [InlineData("Dolap", " ", false)]
    [InlineData("", "", false)]
    public async Task EnterAfterAnotherWordWasTyped_IsTheSearch_K1660(string drawnWord, string typedWord, bool searches)
    {
        Guid offering = await SeedOfferingAsync("Montaj", 1);
        await using WebApplicationFactory<Program> factory = Open();
        using HttpClient client = ClientOf(factory);
        string path = ContentRoutes.FormPath(PanelContentType.Offering, offering);
        (_, string shown) = await GetAsync(client, path);
        (string Name, string Value)[] entries = With(With([.. DrawnForms.FieldsOf(shown, "content-save")], NameField, "Montaj ve kurulum"), SearchField, typedWord);

        (HttpStatusCode status, string answer) = await AnswerOfAsync(PostAsync(client, path, "SaveContent", [.. entries, (DrawnSearchField, drawnWord)]));

        Assert.Equal(searches ? HttpStatusCode.OK : HttpStatusCode.SeeOther, status);
        Assert.Equal(searches, answer.Contains("id=\"content-product-no-hit\"", StringComparison.Ordinal));
        Assert.Equal(searches, answer.Contains("id=\"content-unsaved\"", StringComparison.Ordinal));
        Assert.Equal(searches ? "Montaj" : "Montaj ve kurulum", await ScalarAsync<string>($"SELECT name FROM offerings WHERE id = '{offering}'"));
    }

    /// <summary>A press of "Kaydet" or of the publish move sends no drawn word: it saves whatever stands in the search's field.</summary>
    [Fact]
    public async Task APressedButton_SavesWithAWordInTheSearchField_K1660()
    {
        Guid offering = await SeedOfferingAsync("Montaj", 1);
        await using WebApplicationFactory<Program> factory = Open();
        using HttpClient client = ClientOf(factory);
        string path = ContentRoutes.FormPath(PanelContentType.Offering, offering);
        (_, string shown) = await GetAsync(client, path);
        (string Name, string Value)[] entries = With(With([.. DrawnForms.FieldsOf(shown, "content-save")], NameField, "Montaj ve kurulum"), SearchField, "Masa");

        using HttpResponseMessage saved = await PostAsync(client, path, "SaveContent", entries);

        Assert.DoesNotContain(entries, f => f.Name == DrawnSearchField);
        Assert.Equal(HttpStatusCode.SeeOther, saved.StatusCode);
        Assert.Equal("Montaj ve kurulum Draft", await ScalarAsync<string>($"SELECT name || ' ' || publish_status FROM offerings WHERE id = '{offering}'"));
    }

    private async Task<Guid> SeedContentAsync(PanelContentType type)
    {
        switch (type)
        {
            case PanelContentType.AboutPage:
                AboutPage about = AboutPage.Create(Base);
                await SaveAsync(c => c.AboutPages.Add(about));
                return about.Id;
            case PanelContentType.Offering:
                return await SeedOfferingAsync("Montaj", 1);
            case PanelContentType.PortfolioItem:
                PortfolioItem item = PortfolioItem.Create("Mutfak", "is-mutfak", 1, Base);
                await SaveAsync(c => c.PortfolioItems.Add(item));
                return item.Id;
            case PanelContentType.FaqItem:
                return await SeedFaqAsync("Kargo ne kadar sürer?", null, 1);
            case PanelContentType.Branch:
                Branch branch = Branch.Create("Merkez", 1, Base);
                await SaveAsync(c => c.Branches.Add(branch));
                return branch.Id;
            case PanelContentType.CustomPage:
                CustomPage page = CustomPage.Create("Bakım", "sayfa-bakim", 1, Base);
                await SaveAsync(c => c.CustomPages.Add(page));
                return page.Id;
            case PanelContentType.Announcement:
                Announcement announcement = Announcement.Create(Base);
                await SaveAsync(c => c.Announcements.Add(announcement));
                return announcement.Id;
            default:
                throw new ArgumentOutOfRangeException(nameof(type), type, "Unknown type.");
        }
    }
}
