using System.Text;
using System.Text.RegularExpressions;

using Microsoft.AspNetCore.Html;

namespace Shopfolio.Infrastructure.Security;

/// <summary>
/// The display of a stored long text (09 15.3 items 1, 4; 06 2.10.2): the stored value goes through the same allow list again - a gap the cleaner later closes is closed
/// for every text already stored, a published legal text version included - and the stored value is not rewritten. This is the only place that turns a text into markup
/// the page prints as it is; a page prints no other text unescaped (<c>RichTextSourceScan</c>).
/// A text typed with blank lines and no block markup of its own (no paragraph, line break, list or subheading) is shown as the paragraphs it was typed as (T607, P1-7): the only
/// markup added is the paragraph and the line break, both of the allow list.
/// </summary>
internal static partial class RichText
{
    [GeneratedRegex(@"<(p|br|ul|h3)\b", RegexOptions.CultureInvariant | RegexOptions.IgnoreCase, matchTimeoutMilliseconds: 1000)]
    private static partial Regex BlockMarkup();

    [GeneratedRegex(@"(?:\r\n|\n|\r)[ \t]*(?:(?:\r\n|\n|\r)[ \t]*)+", RegexOptions.CultureInvariant, matchTimeoutMilliseconds: 1000)]
    private static partial Regex BlankLine();

    [GeneratedRegex(@"\r\n|\n|\r", RegexOptions.CultureInvariant, matchTimeoutMilliseconds: 1000)]
    private static partial Regex LineEnd();

    public static IHtmlContent Render(string? stored)
    {
        return new HtmlString(Paragraphs(RichTextSanitizer.Sanitize(stored)));
    }

    /// <summary>The cleaned text shown as paragraphs: blank lines separate paragraphs, a single line end is a line break; a text that has block markup of its own is left as it is.</summary>
    internal static string Paragraphs(string cleaned)
    {
        if (cleaned.Length == 0 || BlockMarkup().IsMatch(cleaned) || (!cleaned.Contains('\n', StringComparison.Ordinal) && !cleaned.Contains('\r', StringComparison.Ordinal)))
        {
            return cleaned;
        }

        StringBuilder shown = new();
        foreach (string block in BlankLine().Split(cleaned.Trim()))
        {
            string lines = LineEnd().Replace(block.Trim(), "<br>");
            if (lines.Length > 0)
            {
                shown.Append("<p>").Append(lines).Append("</p>");
            }
        }

        return shown.ToString();
    }
}
