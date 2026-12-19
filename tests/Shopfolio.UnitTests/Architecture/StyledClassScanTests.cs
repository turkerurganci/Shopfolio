using Shopfolio.Pages.Components;
using Shopfolio.UnitTests.Support;

using ClassUse = Shopfolio.UnitTests.Architecture.StyledClassScan.ClassUse;

namespace Shopfolio.UnitTests.Architecture;

/// <summary>
/// Every class of the markup has a rule in a style sheet the page loads (T611 KK1): a screen drawn with classes nobody styled is a raw list, and no test of text or behaviour sees it. A class that
/// changes no look leaves the markup; one that is a hook of a script or a test is in <see cref="Hooks"/> with its reason.
/// </summary>
public sealed class StyledClassScanTests
{
    private const string Web = "src/Shopfolio.Web";

    private static readonly string[] AllSheets = ["base", "components", "storefront", "admin"];

    /// <summary>The classes that style nothing on purpose, with the reason. An entry that is no longer used, or has a rule by now, is a finding.</summary>
    private static readonly Dictionary<string, string> Hooks = new(StringComparer.Ordinal)
    {
        ["account-nav"] = "Names the account screens' inner navigation for the tests; the look is its list's (.account-nav__list).",
        ["confirm__cancel"] = "Names the window's way out for the tests; the look is the secondary button's (.button--secondary).",
        ["confirm__submit"] = "Names the window's own send for the tests; the look is the primary button's (.button--primary).",
        ["contact"] = "Names the contact page's own section for the tests, which read the page from it; the look is its layout's (.contact__layout).",
        ["contact-form"] = "Names the contact form for the tests; the look is the form's (.form).",
        ["copy-button"] = "Names the IBAN's copy button for the tests; the look is the secondary button's (.button--secondary) in its group (.copy).",
        ["empty-state__action"] = "Names the empty list's way out for the tests; the look is the secondary button's (.button--secondary).",
        ["faq"] = "Names the FAQ page's own section for the tests, which read the page from it; the look is its list's (.faq__list).",
        ["home-showcase--rows-1"] = "Names the content-first layout's one showcase row for the tests; the server gives that layout's four cards (HomepageReader), the grid draws them.",
        ["home-showcase--rows-2"] = "Names the store-first layout's two showcase rows for the tests; the server gives that layout's eight cards (HomepageReader), the grid draws them.",
        ["loading__text"] = "Names the text a loading region must carry (04 2.7.2) for the tests; it is plain text.",
        ["origin-label__text"] = "Names the origin sentence for the tests; it is plain text beside the logo.",
        ["product-form__move"] = "Names the product's and the variant's status-move and delete forms for the tests (EndToEndFlowTests send form.product-form__move); the look is the button's (.button).",
        ["search-categories"] = "Names the empty search's category links for the tests; the look is its list's (.search-categories__list).",
    };

    /// <summary>The values of the expressions a class attribute is joined with; an expression that is not here is a finding.</summary>
    private static readonly Dictionary<string, string[]> Expressions = new(StringComparer.Ordinal)
    {
        ["badge--@Model.Tone.ToString().ToLowerInvariant()"] = Modifiers<BadgeTone>("badge"),
        ["@Model.Modifier"] = [.. Enum.GetValues<MessageMeaning>().Select(m => "message--" + MessageSymbols.KeyOf(m))],
        ["message--@place"] = ["message--field", "message--in-place", "message--once-told", "message--short-lived"],
        ["home-showcase--rows-@home.ShowcaseRows"] = ["home-showcase--rows-1", "home-showcase--rows-2"],
        ["category-tree__node--level-@node.Level"] = ["category-tree__node--level-1", "category-tree__node--level-2", "category-tree__node--level-3"],
        ["@column.CellClasses"] =
        [
            "panel-table__cell", "panel-table__cell--primary", "panel-table__cell--secondary",
            "panel-table__cell--card-1", "panel-table__cell--card-2", "panel-table__cell--card-3", "panel-table__cell--card-4",
            "panel-table__cell--one-line", "panel-table__cell--labelled",
        ],
        ["@Model.TableClasses"] = ["panel-table", "panel-table--late-wide", "panel-table--orders"],
    };

    private static string[] Modifiers<TEnum>(string block)
        where TEnum : struct, Enum => [.. Enum.GetNames<TEnum>().Select(n => $"{block}--{n.ToLowerInvariant()}")];

    private static string Root => Path.Combine(RepositoryRoot.Find(), Web);

    private static string Css(string sheet) => File.ReadAllText(Path.Combine(Root, "wwwroot", "css", sheet + ".css"));

    /// <summary>The sheets the file's markup is drawn with: the panel's, the storefront's, or - a part both frames draw - either.</summary>
    private static string[] SheetsOf(string file) =>
        file.StartsWith("Pages/Panel/", StringComparison.Ordinal) || file.StartsWith("Pages/Shared/_Panel", StringComparison.Ordinal) || file.StartsWith("wwwroot/js/pages/panel/", StringComparison.Ordinal) ? ["base", "components", "admin"]
        : file == "Pages/Payment/Return.cshtml" ? ["base"]
        : file.StartsWith("Pages/Shared/", StringComparison.Ordinal) || file.StartsWith("wwwroot/", StringComparison.Ordinal) || file.EndsWith(".cs", StringComparison.Ordinal) ? AllSheets
        : ["base", "components", "storefront"];

    private static IEnumerable<(string File, ClassUse Use)> Uses()
    {
        foreach (string path in Directory.EnumerateFiles(Root, "*", SearchOption.AllDirectories))
        {
            string file = Path.GetRelativePath(Root, path).Replace('\\', '/');
            if (file.StartsWith("bin/", StringComparison.Ordinal) || file.StartsWith("obj/", StringComparison.Ordinal) || file.StartsWith("Infrastructure/Migrations/", StringComparison.Ordinal))
            {
                continue;
            }

            IReadOnlyCollection<ClassUse> found = Path.GetExtension(file) switch
            {
                ".cshtml" => StyledClassScan.UsedInView(File.ReadAllText(path)),
                ".cs" => StyledClassScan.UsedInCode(File.ReadAllText(path)),
                ".js" => StyledClassScan.UsedInScript(File.ReadAllText(path)),
                _ => [],
            };
            foreach (ClassUse use in found)
            {
                yield return (file, use);
            }
        }
    }

    private static List<string> Unstyled(IEnumerable<(string File, ClassUse Use)> uses, Func<string, IReadOnlySet<string>> styledFor)
    {
        List<string> findings = [];
        foreach ((string file, ClassUse use) in uses)
        {
            if (use.IsExpression && !Expressions.ContainsKey(use.Name))
            {
                findings.Add($"{file}: the values of \"{use.Name}\" are not known; add them to {nameof(Expressions)}");
                continue;
            }

            IReadOnlySet<string> styled = styledFor(file);
            findings.AddRange((use.IsExpression ? Expressions[use.Name] : [use.Name]).Where(n => !styled.Contains(n) && !Hooks.ContainsKey(n)).Select(n => $"{file}: {n}"));
        }

        return findings;
    }

    [Fact]
    public void EveryClassOfTheMarkup_HasARuleInASheetItsPageLoads_KK1()
    {
        Dictionary<string, IReadOnlySet<string>> sheets = AllSheets.ToDictionary(s => s, s => StyledClassScan.Styled(Css(s)));
        List<(string File, ClassUse Use)> uses = [.. Uses()];
        Assert.True(uses.Count > 500, "The scan found too few classes: " + uses.Count);

        List<string> findings = Unstyled(uses, file => SheetsOf(file).SelectMany(s => sheets[s]).ToHashSet(StringComparer.Ordinal));

        Assert.True(findings.Count == 0, $"{findings.Count} classes without a rule ({findings.Select(f => f.Split(' ')[^1]).Distinct().Count()} names):{Environment.NewLine}{string.Join(Environment.NewLine, findings.Order(StringComparer.Ordinal))}");
    }

    [Fact]
    public void TheHookList_HoldsOnlyClassesThatAreUsedAndHaveNoRule_KK1()
    {
        HashSet<string> used = [.. Uses().SelectMany(u => u.Use.IsExpression ? Expressions.GetValueOrDefault(u.Use.Name, []) : [u.Use.Name])];
        IReadOnlySet<string> styled = StyledClassScan.Styled(string.Join('\n', AllSheets.Select(Css)));

        Assert.Empty(Hooks.Where(h => !used.Contains(h.Key) || styled.Contains(h.Key) || h.Value.Length < 20).Select(h => h.Key));
        Assert.Empty(Expressions.Keys.Except(Uses().Where(u => u.Use.IsExpression).Select(u => u.Use.Name)));
    }

    [Fact]
    public void AClassWithNoRule_IsAFinding_AndAStyledOneIsNot_KK1()
    {
        (string, ClassUse)[] uses = [.. StyledClassScan.UsedInView("<p class=\"known brand-new\"></p>").Select(u => ("Pages/A.cshtml", u))];

        Assert.Equal(["Pages/A.cshtml: brand-new"], Unstyled(uses, _ => StyledClassScan.Styled(".known { color: red; }")));
        Assert.Equal(["Pages/A.cshtml: the values of \"x--@Model.New\" are not known; add them to Expressions"], Unstyled([("Pages/A.cshtml", new ClassUse("x--@Model.New", true))], _ => new HashSet<string>()));
    }

    [Theory]
    [InlineData("<p class=\"a b\">", "a,b")]
    [InlineData("<p class='a'>", "a")]
    [InlineData("<p class=\"a@(x is null ? string.Empty : \" a--on\")\" id=\"i\">", "a,a--on")]
    [InlineData("<p class=\"top--@(x.IsOpen ? \"open\" : \"closed\")\">", "top--closed,top--open")]
    [InlineData("<p class=\"@(x == \"not-a-class\" ? \"a b\" : \"a\")\">", "a,b")]
    [InlineData("<p class=\"a a--@Model.Tone.ToString().ToLowerInvariant() c\">", "a,a--@Model.Tone.ToString().ToLowerInvariant(),c")]
    [InlineData("@* <p class=\"gone\"> *@<p data-class=\"other\">", "")]
    public void AView_GivesEveryClassItsAttributeCanEndIn_KK1(string view, string expected) =>
        Assert.Equal(expected, string.Join(',', StyledClassScan.UsedInView(view).Select(u => u.Name).Order(StringComparer.Ordinal)));

    [Theory]
    [InlineData("b.AddCssClass(\"a b\");", "a,b")]
    [InlineData("b.Attributes[\"class\"] = \"a\";", "a")]
    [InlineData("var x = \"<p class=\\\"a\\\">\";", "a")]
    [InlineData("// b.AddCssClass(\"gone\");\nb.AddCssClass(\"a\");", "a")]
    public void Code_GivesTheClassesItWrites_KK1(string code, string expected) =>
        Assert.Equal(expected, string.Join(',', StyledClassScan.UsedInCode(code).Select(u => u.Name).Order(StringComparer.Ordinal)));

    [Theory]
    [InlineData("el.className = 'a b';", "a,b")]
    [InlineData("el.classList.add('a', 'b');", "a,b")]
    [InlineData("el.setAttribute('class', 'a');", "a")]
    [InlineData("const same = el.className === 'gone';", "")]
    public void AScript_GivesTheClassesItSets_KK1(string script, string expected) =>
        Assert.Equal(expected, string.Join(',', StyledClassScan.UsedInScript(script).Select(u => u.Name).Order(StringComparer.Ordinal)));

    [Fact]
    public void ASheet_StylesTheClassesOfItsSelectors_NotOfAnEmptyRuleOrAComment_KK1()
    {
        IReadOnlySet<string> styled = StyledClassScan.Styled("/* .gone { color: red; } */ .a, .b > p { color: red; } .empty { } @media (min-width: 1px) { .c { margin: .5rem; background: url(x.svg); } }");

        Assert.Equal(["a", "b", "c"], styled.Order(StringComparer.Ordinal));
    }
}
