using System.Net;
using System.Text.RegularExpressions;

namespace Shopfolio.Modules.Settings;

/// <summary>
/// The privacy notice's hosting-location section (02 3.33.2; 04 9.19.7, 9.19.11; T606 P1-4; K-1648): the firm fills the location in its own field, and the shown text carries it in the place the draft
/// keeps for it - the square-bracketed sentence under the heading "Barındırma ve e-posta altyapısının konumu" is replaced by the location; a text whose firm took that sentence out and left no such heading
/// gets the section at its end. The stored rows are not touched (the display step, like the identity tokens). The square-bracketed placeholders left in a text are the publication gate's
/// (<see cref="UnfilledPlaceholders"/>).
/// </summary>
internal static partial class HostingLocationSection
{
    /// <summary>The heading of the section in the draft (the closed text format's own sub-heading).</summary>
    public const string Heading = "Barındırma ve e-posta altyapısının konumu";

    /// <summary>The text with the hosting location written into its section.</summary>
    public static string Write(string text, string? location)
    {
        ArgumentNullException.ThrowIfNull(text);
        if (string.IsNullOrWhiteSpace(location))
        {
            return text;
        }

        string section = Paragraphs(location);
        Match templateSentence = TemplateSentence().Match(text);
        if (templateSentence.Success)
        {
            return string.Concat(text.AsSpan(0, templateSentence.Groups["sentence"].Index), section, text.AsSpan(templateSentence.Groups["sentence"].Index + templateSentence.Groups["sentence"].Length));
        }

        if (text.Contains(Heading, StringComparison.Ordinal))
        {
            return text;
        }

        int level = AddedHeadingLevel(text);
        return text + $"\n<h{level}>" + Heading + $"</h{level}>\n" + section;
    }

    /// <summary>
    /// The level of the heading written for a text that has no section of its own (T606 D-1; WCAG 1.3.1): the page's own title is the h1, so the heading is an h2; a text whose headings start lower than h2
    /// (the draft's h3) gets the level of its own first-ranking heading, so the added heading never sits deeper than the text's own and never skips a level the text did not.
    /// </summary>
    public static int AddedHeadingLevel(string text)
    {
        int highest = 6;
        bool any = false;
        foreach (Match heading in HeadingTag().Matches(text))
        {
            any = true;
            highest = Math.Min(highest, int.Parse(heading.Groups["level"].Value, System.Globalization.CultureInfo.InvariantCulture));
        }

        return any ? Math.Max(2, highest) : 2;
    }

    /// <summary>The square-bracketed placeholders of a text (02 3.33.2): the parts the draft leaves for the firm to write. A text that still holds one is not published.</summary>
    public static bool UnfilledPlaceholders(string? text) => !string.IsNullOrEmpty(text) && Placeholder().IsMatch(text);

    private static string Paragraphs(string location) =>
        string.Join('\n', location.Split('\n', StringSplitOptions.TrimEntries | StringSplitOptions.RemoveEmptyEntries).Select(line => "<p>" + WebUtility.HtmlEncode(line) + "</p>"));

    // The draft's own paragraph: the heading, then one paragraph that is a single square-bracketed sentence.
    [GeneratedRegex(@"<h3>Barındırma ve e-posta altyapısının konumu</h3>\s*(?<sentence><p>\[[^\]]*\]</p>)", RegexOptions.CultureInvariant, matchTimeoutMilliseconds: 2000)]
    private static partial Regex TemplateSentence();

    [GeneratedRegex(@"<h(?<level>[1-6])[\s>]", RegexOptions.CultureInvariant | RegexOptions.IgnoreCase, matchTimeoutMilliseconds: 2000)]
    private static partial Regex HeadingTag();

    [GeneratedRegex(@"\[[^\[\]]{1,400}\]", RegexOptions.CultureInvariant, matchTimeoutMilliseconds: 2000)]
    private static partial Regex Placeholder();
}
