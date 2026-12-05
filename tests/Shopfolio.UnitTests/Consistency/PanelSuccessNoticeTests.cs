using System.Reflection;
using System.Text.RegularExpressions;

using Shopfolio.Infrastructure.Notices;
using Shopfolio.Pages.Panel;
using Shopfolio.UnitTests.Support;

namespace Shopfolio.UnitTests.Consistency;

/// <summary>
/// T611 P4-3 (KK23; DEMO_E2E_F6_4 steps 8-9, 34-44): every operation of the panel's order page (E-37) that wrote, and the legal text's publication (E-47), comes back with "Kaydedildi".
/// The handlers are not listed here: they are found in the page model (reflection) and in its source, so a handler added without its row in 07 6.3.1 (<see cref="NoticeRoutes"/>) is red.
/// The source of the screen redirects only with the notice. Reads repository files and the application assembly only.
/// </summary>
[Trait("Consistency", "true")]
public sealed partial class PanelSuccessNoticeTests
{
    private sealed record Screen(Type Model, string Target, string[] Files);

    private static readonly Screen OrderDetail = new(
        typeof(OrderDetailModel),
        "UC-92",
        ["OrderDetail.cshtml.cs", "OrderDetail.Corrections.cs", "OrderDetail.ItemSteps.cs", "OrderDetail.Refunds.cs", "OrderDetail.StepForms.cs", "OrderDetail.Upkeep.cs"]);

    private static readonly Screen LegalTexts = new(typeof(LegalTextsModel), "UC-102", ["LegalTexts.cshtml.cs"]);

    public static TheoryData<string> Screens => new() { nameof(OrderDetail), nameof(LegalTexts) };

    private static Screen ScreenOf(string name) => name == nameof(OrderDetail) ? OrderDetail : LegalTexts;

    private static string Source(Screen screen) => string.Join(
        "\n",
        screen.Files.Select(f => File.ReadAllText(Path.Combine(RepositoryRoot.Find(), "src", "Shopfolio.Web", "Pages", "Panel", f)).ReplaceLineEndings("\n")));

    private static SortedSet<string> ReflectedHandlers(Type model) =>
        new(model.GetMethods(BindingFlags.Public | BindingFlags.Instance | BindingFlags.DeclaredOnly).Where(m => m.Name.StartsWith("OnPost", StringComparison.Ordinal)).Select(m => m.Name), StringComparer.Ordinal);

    [Theory]
    [MemberData(nameof(Screens))]
    public void EveryPostHandler_HasItsSavedRow_ToItsScreen(string name)
    {
        Screen screen = ScreenOf(name);
        string source = Source(screen);
        SortedSet<string> reflected = ReflectedHandlers(screen.Model);
        SortedSet<string> written = new(HandlerDeclaration().Matches(source).Select(m => m.Groups[1].Value), StringComparer.Ordinal);

        // The two readings agree: a handler the source scan missed (another declaration form) is red, not silently skipped.
        Assert.Equal(reflected, written);
        Assert.NotEmpty(reflected);

        HashSet<(NoticeCode, string, string)> routes = [.. NoticeRoutes.All.Select(r => (r.Code, r.Source, r.Target))];
        List<string> missing = [];
        foreach (string handler in reflected)
        {
            string? endpoint = EndpointOf(source, handler);
            if (endpoint is null || !routes.Contains((NoticeCode.Saved, endpoint, screen.Target)))
            {
                missing.Add($"{handler} ({endpoint ?? "no UC in its summary"}) -> {screen.Target}");
            }
        }

        Assert.Empty(missing);
    }

    [Theory]
    [MemberData(nameof(Screens))]
    public void TheScreen_RedirectsOnlyWithTheSavedNotice(string name)
    {
        string source = Source(ScreenOf(name));

        // A success is a 303 to the screen (07 6.3.1); the one form here is FormResults.SeeOther, and each carries the notice.
        List<string> plain = [.. SeeOtherCall().Matches(source).Select(m => m.Value).Where(call => !call.Contains("NoticeCode.Saved", StringComparison.Ordinal))];
        Assert.Empty(plain);
        Assert.DoesNotMatch(OtherRedirect(), source);
    }

    [Fact]
    public void TheScan_FindsAPlainRedirect_AndAHandlerWithoutItsRow()
    {
        // The two scans' own negative examples (09 19.2 item 3).
        Assert.Single(SeeOtherCall().Matches("return FormResults.SeeOther(PathOf(id));"));
        Assert.Matches(OtherRedirect(), "return RedirectToPage(\"/Panel/Orders\");");
        string sample = "    /// <summary>UC-999: a step.</summary>\n    [GatedOperation]\n    public async Task<IActionResult> OnPostSampleAsync(Guid id, CancellationToken ct)\n";
        Assert.Equal("OnPostSampleAsync", HandlerDeclaration().Match(sample).Groups[1].Value);
        Assert.Equal("UC-999", EndpointOf(sample, "OnPostSampleAsync"));
        Assert.DoesNotContain(NoticeRoutes.All, r => r.Source == "UC-999");
    }

    // The endpoint a handler's summary names first (its comment block right above the declaration; the attributes between are skipped).
    private static string? EndpointOf(string source, string handler)
    {
        Match declaration = Regex.Match(source, $@"public\s+(?:async\s+)?[\w<>]+\s+{Regex.Escape(handler)}\(", RegexOptions.None, TimeSpan.FromSeconds(1));
        if (!declaration.Success)
        {
            return null;
        }

        string[] before = source[..declaration.Index].Split('\n');
        List<string> block = [];
        for (int i = before.Length - 2; i >= 0; i--)
        {
            string line = before[i].Trim();
            if (line.StartsWith("///", StringComparison.Ordinal) || line.StartsWith('['))
            {
                block.Insert(0, line);
                continue;
            }

            break;
        }

        Match endpoint = EndpointName().Match(string.Join("\n", block));
        return endpoint.Success ? endpoint.Value : null;
    }

    [GeneratedRegex(@"public\s+(?:async\s+)?[\w<>]+\s+(OnPost\w+)\(")]
    private static partial Regex HandlerDeclaration();

    [GeneratedRegex(@"FormResults\.SeeOther\([^;]*;")]
    private static partial Regex SeeOtherCall();

    [GeneratedRegex(@"\b(?:Redirect|RedirectToPage|RedirectToAction|LocalRedirect|RedirectPermanent)\(")]
    private static partial Regex OtherRedirect();

    [GeneratedRegex(@"UC-\d+")]
    private static partial Regex EndpointName();
}
