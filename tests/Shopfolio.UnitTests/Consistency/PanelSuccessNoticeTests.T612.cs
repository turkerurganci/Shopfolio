using System.Text.RegularExpressions;

using Shopfolio.Infrastructure.Notices;
using Shopfolio.Pages.Panel;
using Shopfolio.UnitTests.Support;

namespace Shopfolio.UnitTests.Consistency;

/// <summary>
/// T612 P5-2, P5-3, P5-4 (KK6; DEMO_E2E_F6_5 steps 10-11, 18, 56): the logo and site icon upload (E-43), the corporate content's image upload (E-41) and "Satışı yeniden aç" (E-44) told no
/// success. Every image upload of the panel tells "Görsel yüklendi" as the product form's does - the upload handlers are found by their declaration, not listed -, and the reopening is a row of
/// 07 6.3.1 and redirects with the notice.
/// </summary>
public sealed partial class PanelSuccessNoticeTests
{
    private static string PanelSource(string file) => File.ReadAllText(Path.Combine(RepositoryRoot.Find(), "src", "Shopfolio.Web", "Pages", "Panel", file)).ReplaceLineEndings("\n");

    private static IEnumerable<string> PanelSources() =>
        Directory.EnumerateFiles(Path.Combine(RepositoryRoot.Find(), "src", "Shopfolio.Web", "Pages", "Panel"), "*.cs").Select(f => File.ReadAllText(f).ReplaceLineEndings("\n"));

    [Fact]
    public void EveryPanelImageUpload_TellsImageUploaded_P5_2_P5_3()
    {
        List<string> bodies = [.. PanelSources().SelectMany(source => UploadHandler().Matches(source).Select(m => BodyOf(source, m.Index)))];

        // The product form, the brand (logo and site icon) and the content form: the three upload handlers of the panel.
        Assert.Equal(3, bodies.Count);
        Assert.All(bodies, body => Assert.Matches(UploadedNotice(), SuccessPath(body)));
    }

    [Fact]
    public void TheSalesReopening_RedirectsWithTheSavedNotice_AndHasItsRow_P5_4()
    {
        string body = BodyOf(PanelSource("FirmIdentity.cshtml.cs"), PanelSource("FirmIdentity.cshtml.cs").IndexOf("OnPostResumeSalesAsync(", StringComparison.Ordinal));

        Assert.Contains("NoticeCode.Saved", Assert.Single(SeeOtherCall().Matches(body)).Value, StringComparison.Ordinal);
        Assert.Contains(NoticeRoutes.All, r => r.Code == NoticeCode.Saved && r.Source == "UC-166" && r.Target == "UC-99");
    }

    [Fact]
    public void TheUploadScan_FindsAnUploadWithoutItsNotice()
    {
        // The scan's own negative example (09 19.2 item 3): an upload that returns the page without the notice.
        const string sample = "    public async Task<IActionResult> OnPostUploadImageAsync(Input input, CancellationToken ct)\n    {\n        ModelState.Clear();\n        return Page();\n    }\n";
        Match handler = UploadHandler().Match(sample);
        Assert.True(handler.Success);
        Assert.DoesNotMatch(UploadedNotice(), SuccessPath(BodyOf(sample, handler.Index)));
    }

    // The method's body: from its declaration to the closing brace at the declaration's indentation.
    private static string BodyOf(string source, int declaration)
    {
        Assert.True(declaration >= 0);
        int end = source.IndexOf("\n    }\n", declaration, StringComparison.Ordinal);
        return source[declaration..(end + 7)];
    }

    // The success path of an upload: its last "return Page();" and the lines right before it.
    private static string SuccessPath(string body)
    {
        int last = body.LastIndexOf("return Page();", StringComparison.Ordinal);
        Assert.True(last >= 0, "yükleme işleyicisi sayfayı döndürmüyor");
        int from = body.LastIndexOf("ModelState.Clear();", last, StringComparison.Ordinal);
        return body[Math.Max(0, from)..last];
    }

    [GeneratedRegex(@"public\s+async\s+Task<IActionResult>\s+OnPostUpload\w*Async\(")]
    private static partial Regex UploadHandler();

    [GeneratedRegex(@"Notice\s*=\s*Messages\.ShortLivedSuccess\((?:ProductFormModel\.)?ImageUploadedText\)")]
    private static partial Regex UploadedNotice();
}
