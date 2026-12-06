using System.Text;
using System.Text.RegularExpressions;

namespace Shopfolio.UnitTests.Architecture;

/// <summary>
/// The classes the markup uses and the classes the style sheets style (T611 KK1; DEMO_E2E_F6_4 part A, G1: 273 of the 694 classes had no rule). The markup is the views (<c>class="..."</c>), the C# that
/// writes markup (<c>AddCssClass</c>, the <c>class</c> attribute of a tag builder, a markup string) and the scripts (<c>className</c>, <c>classList</c>, the <c>class</c> attribute). A conditional inside a
/// class attribute gives every class it can end in; an expression whose value the text does not hold is named whole, so the caller says which values it has (<see cref="ClassUse.Expression"/>).
/// </summary>
internal static partial class StyledClassScan
{
    /// <summary>One thing a class attribute uses: a class name, or an expression in <c>@...</c> with the text it is joined to (<c>badge--@Model.Tone</c>).</summary>
    internal readonly record struct ClassUse(string Name, bool IsExpression);

    /// <summary>The classes of a view.</summary>
    public static IReadOnlyCollection<ClassUse> UsedInView(string text)
    {
        string view = RazorComment().Replace(text, string.Empty);
        HashSet<ClassUse> found = [];
        foreach (Match start in ClassAttribute().Matches(view))
        {
            char quote = start.Value[^1];
            AddValue(found, ValueOptions(view, start.Index + start.Length, quote));
        }

        return found;
    }

    /// <summary>The classes the C# text writes into markup.</summary>
    public static IReadOnlyCollection<ClassUse> UsedInCode(string text)
    {
        string code = CodeComment().Replace(text, string.Empty);
        HashSet<ClassUse> found = [];
        foreach (Match match in CodeClass().Matches(code))
        {
            AddNames(found, match.Groups["names"].Value);
        }

        return found;
    }

    /// <summary>The classes a script gives to an element.</summary>
    public static IReadOnlyCollection<ClassUse> UsedInScript(string text)
    {
        string script = CodeComment().Replace(text, string.Empty);
        HashSet<ClassUse> found = [];
        foreach (Match match in ScriptClass().Matches(script))
        {
            foreach (Match literal in ScriptLiteral().Matches(match.Groups["names"].Value))
            {
                AddNames(found, literal.Groups["text"].Value);
            }
        }

        return found;
    }

    /// <summary>The classes named by the selector of a rule that declares something; an empty rule styles nothing.</summary>
    public static IReadOnlySet<string> Styled(string css)
    {
        string text = BlockComment().Replace(css, string.Empty);
        HashSet<string> styled = new(StringComparer.Ordinal);
        Stack<string> preludes = new();
        StringBuilder current = new();
        foreach (char c in text)
        {
            if (c == '{')
            {
                preludes.Push(current.ToString());
                current.Clear();
            }
            else if (c == '}')
            {
                string prelude = preludes.Pop();
                if (!prelude.TrimStart().StartsWith('@') && current.ToString().Contains(':', StringComparison.Ordinal))
                {
                    styled.UnionWith(SelectorClass().Matches(prelude).Select(m => m.Groups["name"].Value));
                }

                current.Clear();
            }
            else
            {
                current.Append(c);
            }
        }

        return styled;
    }

    /// <summary>Every text the attribute's value can be: a conditional's literals are alternatives, any other expression stays as <c>@expression</c>.</summary>
    private static IReadOnlyList<string> ValueOptions(string view, int start, char quote)
    {
        List<StringBuilder> options = [new()];
        int i = start;
        while (i < view.Length && view[i] != quote)
        {
            if (view[i] != '@')
            {
                options.ForEach(o => o.Append(view[i]));
                i++;
                continue;
            }

            int end = view[i + 1] == '(' ? AfterParenthesis(view, i + 1) : AfterImplicit(view, i + 1);
            string expression = view[(i + 1)..end];
            List<string> alternatives = [.. expression.StartsWith('(') ? Alternatives(expression) : []];
            if (alternatives.Count == 0)
            {
                alternatives.Add("@" + WhiteSpace().Replace(expression, string.Empty));
            }

            options = [.. options.SelectMany(o => alternatives.Select(a => new StringBuilder(o.ToString()).Append(a)))];
            i = end;
        }

        return [.. options.Select(o => o.ToString())];
    }

    /// <summary>The literals a conditional can end in: what follows its <c>?</c> or <c>:</c> (a literal that is compared or handed to a method is not a result).</summary>
    private static IEnumerable<string> Alternatives(string expression)
    {
        foreach (Match match in ConditionalResult().Matches(expression))
        {
            yield return match.Groups["text"].Value;
        }
    }

    private static int AfterParenthesis(string text, int open)
    {
        int depth = 0;
        bool inLiteral = false;
        for (int i = open; i < text.Length; i++)
        {
            if (text[i] == '"')
            {
                inLiteral = !inLiteral;
            }
            else if (!inLiteral && text[i] == '(')
            {
                depth++;
            }
            else if (!inLiteral && text[i] == ')' && --depth == 0)
            {
                return i + 1;
            }
        }

        return text.Length;
    }

    private static int AfterImplicit(string text, int start)
    {
        int i = start;
        while (i < text.Length)
        {
            if (char.IsLetterOrDigit(text[i]) || text[i] == '_' || (text[i] == '.' && i + 1 < text.Length && char.IsLetter(text[i + 1])))
            {
                i++;
            }
            else if (text[i] == '(')
            {
                i = AfterParenthesis(text, i);
            }
            else
            {
                break;
            }
        }

        return i;
    }

    private static void AddValue(HashSet<ClassUse> found, IReadOnlyList<string> options)
    {
        foreach (string option in options)
        {
            AddNames(found, option);
        }
    }

    private static void AddNames(HashSet<ClassUse> found, string value)
    {
        foreach (string name in value.Split((char[]?)null, StringSplitOptions.RemoveEmptyEntries))
        {
            found.Add(new ClassUse(name, name.Contains('@', StringComparison.Ordinal)));
        }
    }

    [GeneratedRegex(@"(?<=\s)class\s*=\s*[""']", RegexOptions.CultureInvariant, matchTimeoutMilliseconds: 5000)]
    private static partial Regex ClassAttribute();

    // string.Empty is the empty result; a literal after "==" or "(" is a condition's own and is not read.
    [GeneratedRegex(@"[?:]\s*(?:""(?<text>[^""]*)""|(?<text>)string\.Empty)", RegexOptions.CultureInvariant, matchTimeoutMilliseconds: 5000)]
    private static partial Regex ConditionalResult();

    // AddCssClass("x") / Attributes["class"] = "x" / MergeAttribute("class", "x") / SetAttribute("class", "x") / class=\"x\" and class=""x"" in a markup string
    [GeneratedRegex(@"(?:AddCssClass\(\s*""|\[""class""\]\s*=\s*""|""class"",\s*""|\bclass=(?:\\""|""""|'))(?<names>[^""'\\]*)", RegexOptions.CultureInvariant, matchTimeoutMilliseconds: 5000)]
    private static partial Regex CodeClass();

    [GeneratedRegex(@"(?:\bclassName\s*\+?=(?!=)|\bclassList\s*\.\s*(?:add|toggle|replace)\s*\(|setAttribute\s*\(\s*['""]class['""]\s*,)(?<names>[^;]*);", RegexOptions.CultureInvariant, matchTimeoutMilliseconds: 5000)]
    private static partial Regex ScriptClass();

    [GeneratedRegex(@"(?<!=\s*)(?<quote>['""`])(?<text>.*?)\k<quote>", RegexOptions.CultureInvariant, matchTimeoutMilliseconds: 5000)]
    private static partial Regex ScriptLiteral();

    [GeneratedRegex(@"\.(?<name>[A-Za-z_][\w-]*)", RegexOptions.CultureInvariant, matchTimeoutMilliseconds: 5000)]
    private static partial Regex SelectorClass();

    [GeneratedRegex(@"@\*.*?\*@", RegexOptions.Singleline | RegexOptions.CultureInvariant, matchTimeoutMilliseconds: 5000)]
    private static partial Regex RazorComment();

    [GeneratedRegex(@"/\*.*?\*/", RegexOptions.Singleline | RegexOptions.CultureInvariant, matchTimeoutMilliseconds: 5000)]
    private static partial Regex BlockComment();

    [GeneratedRegex(@"/\*.*?\*/|(?<=^[ \t]*)//[^\n]*", RegexOptions.Singleline | RegexOptions.Multiline | RegexOptions.CultureInvariant, matchTimeoutMilliseconds: 5000)]
    private static partial Regex CodeComment();

    [GeneratedRegex(@"\s+", RegexOptions.CultureInvariant, matchTimeoutMilliseconds: 5000)]
    private static partial Regex WhiteSpace();
}
