using Microsoft.AspNetCore.Mvc.Testing;

namespace Shopfolio.IntegrationTests.Web;

/// <summary>
/// T612 P5-11 (KK15) on E-47: the preview of the privacy notice draws the firm's lists with their marks, as the storefront's legal page does - the preview carries the class that gives a
/// firm-written text's lists their marks (components.css "rich-text"), not a bare container the panel's list reset leaves unmarked.
/// </summary>
public sealed partial class LegalTextPageTests
{
    [Fact]
    public async Task ThePreview_DrawsTheListsWithTheirMarks_T612_P511_KK15()
    {
        await ExecuteAsync("UPDATE legal_text_versions SET text = text || '<ul><li>birinci madde</li><li>ikinci madde</li></ul>' WHERE legal_text_type = 'PrivacyNotice' AND published_at IS NULL");
        await using WebApplicationFactory<Program> factory = Open();
        using HttpClient client = ClientOf(factory, panel: true);

        (_, string html) = await GetAsync(client, PanelPath);
        string section = SectionOf(html, "privacy-notice");
        string preview = section[section.IndexOf("<div class=\"legal-section__preview", StringComparison.Ordinal)..];

        Assert.StartsWith("<div class=\"legal-section__preview rich-text\" id=\"privacy-notice-preview\">", preview, StringComparison.Ordinal);
        Assert.Contains("<ul><li>birinci madde</li><li>ikinci madde</li></ul>", preview, StringComparison.Ordinal);
    }
}
