using System.Text.RegularExpressions;

namespace Shopfolio.IntegrationTests.Web;

/// <summary>
/// T610 Y2-kalan: a drawn page read as a browser sends it - the entries of a form and the request a publish move's button makes (its own form, or a button of the save form that sends the save form's
/// entries with its own name and value to its <c>formaction</c>). The tests press the button the page draws, not a handler chosen by the test.
/// </summary>
internal static class DrawnForms
{
    private static readonly TimeSpan Limit = TimeSpan.FromSeconds(5);

    /// <summary>The request the move button labelled <paramref name="label"/> inside <paramref name="scope"/> sends: the address (path and query) and its fields.</summary>
    public static (string Address, (string Name, string Value)[] Fields) MoveOf(string html, string scope, string label)
    {
        // A button of the save form: the save form's entries, then the button's own name and value, to its formaction.
        Match button = Regex.Match(scope, $"<button(?<attrs>[^>]*\\sform=\"[^\"]+\"[^>]*)>{Regex.Escape(label)}</button>", RegexOptions.None, Limit);
        if (button.Success)
        {
            string attrs = button.Groups["attrs"].Value;
            string formId = Attribute(attrs, "form")!;
            List<(string Name, string Value)> fields = [.. FieldsOf(html, formId)];
            if (Attribute(attrs, "name") is { } name)
            {
                fields.Add((name, Attribute(attrs, "value") ?? string.Empty));
            }

            return (Attribute(attrs, "formaction") ?? throw new InvalidOperationException("The save form's move button carries its formaction."), [.. fields]);
        }

        // Its own form: the form's hidden fields to its action.
        foreach (Match form in Regex.Matches(scope, "<form(?<attrs>[^>]*)>(?<body>.*?)</form>", RegexOptions.Singleline, Limit))
        {
            if (form.Groups["body"].Value.Contains($">{label}</button>", StringComparison.Ordinal))
            {
                return (Attribute(form.Groups["attrs"].Value, "action")!, [.. InputsOf(form.Groups["body"].Value)]);
            }
        }

        throw new InvalidOperationException($"The page draws no move \"{label}\" there.");
    }

    /// <summary>The entries the form <paramref name="formId"/> posts as a browser sends it: inputs (a box only when ticked), each list's chosen option, each text area; templates, buttons and files left out.</summary>
    public static IEnumerable<(string Name, string Value)> FieldsOf(string html, string formId)
    {
        int start = html.IndexOf($"id=\"{formId}\"", StringComparison.Ordinal);
        string form = html[start..html.IndexOf("</form>", start, StringComparison.Ordinal)];
        form = Regex.Replace(form, "<template\\b.*?</template>", string.Empty, RegexOptions.Singleline | RegexOptions.CultureInvariant, Limit);
        foreach ((string Name, string Value) input in InputsOf(form))
        {
            yield return input;
        }

        foreach (Match select in Regex.Matches(form, "<select(?<attrs>[^>]*)>(?<body>.*?)</select>", RegexOptions.Singleline, Limit))
        {
            Match chosen = Regex.Match(select.Groups["body"].Value, "<option(?<attrs>[^>]*\\sselected[^>]*)>", RegexOptions.None, Limit);
            if (Attribute(select.Groups["attrs"].Value, "name") is { } name)
            {
                yield return (name, chosen.Success ? Attribute(chosen.Groups["attrs"].Value, "value") ?? string.Empty : string.Empty);
            }
        }

        foreach (Match area in Regex.Matches(form, "<textarea(?<attrs>[^>]*)>(?<body>.*?)</textarea>", RegexOptions.Singleline, Limit))
        {
            if (Attribute(area.Groups["attrs"].Value, "name") is { } name)
            {
                yield return (name, System.Net.WebUtility.HtmlDecode(area.Groups["body"].Value).TrimStart('\n', '\r'));
            }
        }
    }

    /// <summary>
    /// What Enter in a text field of the form <paramref name="formId"/> sends (K-1660): the form's first submit button in the page's order - inside the form or bound to it with <c>form</c> - as its address
    /// and its own field, if it has one. A hidden or disabled button is not counted on: it would be skipped by some browsers, or stop the send.
    /// </summary>
    public static (string Address, string? FieldName) EnterOf(string html, string formId)
    {
        string page = Regex.Replace(html, "<template\\b.*?</template>", string.Empty, RegexOptions.Singleline | RegexOptions.CultureInvariant, Limit);
        Match form = Regex.Match(page, $"<form(?<attrs>[^>]*\\sid=\"{Regex.Escape(formId)}\"[^>]*)>", RegexOptions.None, Limit);
        Assert.True(form.Success, $"The page draws the form {formId}.");
        int end = page.IndexOf("</form>", form.Index, StringComparison.Ordinal);
        foreach (Match button in Regex.Matches(page, "<(?:button|input)(?<attrs>[^>]*)>", RegexOptions.None, Limit))
        {
            string attrs = button.Groups["attrs"].Value;
            string? type = Attribute(attrs, "type");
            bool submits = type is "submit" or "image" || (type is null && button.Value.StartsWith("<button", StringComparison.Ordinal));
            bool owned = Attribute(attrs, "form") is { } owner ? owner == formId : button.Index > form.Index && button.Index < end;
            if (submits && owned)
            {
                Assert.DoesNotMatch("\\s(?:hidden|disabled)(?:[\\s=]|$)", attrs);
                return (Attribute(attrs, "formaction") ?? Attribute(form.Groups["attrs"].Value, "action")!, Attribute(attrs, "name"));
            }
        }

        throw new InvalidOperationException($"The form {formId} has no submit button.");
    }

    private static IEnumerable<(string Name, string Value)> InputsOf(string body)
    {
        foreach (Match input in Regex.Matches(body, "<input(?<attrs>[^>]*)>", RegexOptions.None, Limit))
        {
            string attrs = input.Groups["attrs"].Value;
            bool box = attrs.Contains("type=\"checkbox\"", StringComparison.Ordinal) || attrs.Contains("type=\"radio\"", StringComparison.Ordinal);
            if (Attribute(attrs, "name") is { } name && name != "__RequestVerificationToken" && !attrs.Contains("type=\"file\"", StringComparison.Ordinal)
                && (!box || attrs.Contains(" checked", StringComparison.Ordinal)))
            {
                yield return (name, Attribute(attrs, "value") ?? (box ? "on" : string.Empty));
            }
        }
    }

    private static string? Attribute(string attrs, string attribute)
    {
        Match match = Regex.Match(attrs, $"\\s{attribute}=\"(?<v>[^\"]*)\"", RegexOptions.None, Limit);
        return match.Success ? System.Net.WebUtility.HtmlDecode(match.Groups["v"].Value) : null;
    }
}
