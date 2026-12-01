using System.Net;
using System.Text.RegularExpressions;

namespace Shopfolio.IntegrationTests.Web;

/// <summary>
/// The scan of the F6 demo's P1-1 (DEMO_E2E_F6 steps 13 and 30): the text of a form's error summary and field messages holds no raw code identifier (<c>OriginCountryId</c>, <c>AcceptDistanceSales</c>). The
/// pattern is the demo's own; it reads the text of the summary and the messages (<c>data-field</c> spans), never the markup, whose class and id names are identifiers by design.
/// </summary>
internal static partial class RawFieldNameScan
{
    /// <summary>The raw identifiers in the texts of the error summary and the field messages of the page; empty when there are none.</summary>
    public static IReadOnlyList<string> In(string html)
    {
        ArgumentNullException.ThrowIfNull(html);
        List<string> found = [];
        foreach (Match section in SummarySection().Matches(html))
        {
            found.AddRange(IdentifiersIn(Text(section.Value)));
        }

        foreach (Match message in FieldMessage().Matches(html))
        {
            found.AddRange(IdentifiersIn(Text(message.Groups["text"].Value)));
        }

        return [.. found.Distinct()];
    }

    private static string Text(string markup) => WebUtility.HtmlDecode(Tags().Replace(markup, " "));

    private static IEnumerable<string> IdentifiersIn(string text) => Identifier().Matches(text).Select(m => m.Value);

    [GeneratedRegex("<section[^>]*id=\"form-error-summary\".*?</section>", RegexOptions.Singleline | RegexOptions.CultureInvariant)]
    private static partial Regex SummarySection();

    [GeneratedRegex("<span[^>]*data-field=\"[^\"]*\"[^>]*>(?<text>.*?)</span>", RegexOptions.Singleline | RegexOptions.CultureInvariant)]
    private static partial Regex FieldMessage();

    [GeneratedRegex("<[^>]+>", RegexOptions.CultureInvariant)]
    private static partial Regex Tags();

    [GeneratedRegex(@"[A-Z][a-z]+[A-Z]\w*", RegexOptions.CultureInvariant)]
    private static partial Regex Identifier();
}
