using Microsoft.AspNetCore.Html;
using Microsoft.AspNetCore.Mvc.Rendering;

using Shopfolio.Infrastructure;
using Shopfolio.Infrastructure.Lists;

namespace Shopfolio.Pages.Lists;

/// <summary>One entry of the page navigation (04 2.13.3): a page number with its address, the page shown (no address - it is not a link), or a gap between two runs of numbers (<see cref="Number"/> null).</summary>
public sealed record PagerItem(int? Number, string? Path, bool IsCurrent)
{
    public bool IsGap => Number is null;
}

/// <summary>
/// The page navigation of a long list (04 2.13.3; K-766): previous, next and the page numbers - numbered pages, never an endless scroll. A list that fits one page shows no navigation
/// (<see cref="IsShown"/> false). Every address is the list's own address with the filters the request carried and <c>page</c> last; the first page is written without the parameter (07 2.6.2; <see cref="ListAddress"/>).
/// </summary>
public sealed record Pager(string? PrevPagePath, string? NextPath, IReadOnlyList<PagerItem> Items)
{
    /// <summary>How many page numbers stand on each side of the page shown before the rest becomes a gap.</summary>
    internal const int Neighbours = 1;

    public bool IsShown => Items.Count > 0;

    /// <summary>The navigation of the page <paramref name="pageNumber"/> of <paramref name="pageCount"/>; the page is clamped into the range (a page past the last shows the last, 07 2.6.2).</summary>
    public static Pager Of(string listRoot, PagedQuery query, int pageNumber, int pageCount)
    {
        ArgumentException.ThrowIfNullOrEmpty(listRoot);
        ArgumentNullException.ThrowIfNull(query);

        if (pageCount <= 1)
        {
            return new Pager(null, null, []);
        }

        int current = Math.Clamp(pageNumber, PageNumber.First, pageCount);
        List<PagerItem> items = [];
        int previous = 0;
        foreach (int number in Shown(current, pageCount))
        {
            if (number - previous == 2)
            {
                // A gap of one page is the page itself: a dots mark that hides a single number would only be longer.
                items.Add(Item(listRoot, query, previous + 1, current));
            }
            else if (number - previous > 2)
            {
                items.Add(new PagerItem(null, null, false));
            }

            items.Add(Item(listRoot, query, number, current));
            previous = number;
        }

        return new Pager(
            current > PageNumber.First ? ListAddress.Of(listRoot, query, current - 1) : null,
            current < pageCount ? ListAddress.Of(listRoot, query, current + 1) : null,
            items);
    }

    private static PagerItem Item(string listRoot, PagedQuery query, int number, int current) =>
        number == current ? new PagerItem(number, null, true) : new PagerItem(number, ListAddress.Of(listRoot, query, number), false);

    private static SortedSet<int> Shown(int current, int pageCount)
    {
        SortedSet<int> numbers = [PageNumber.First, pageCount];
        for (int n = current - Neighbours; n <= current + Neighbours; n++)
        {
            if (n >= PageNumber.First && n <= pageCount)
            {
                numbers.Add(n);
            }
        }

        return numbers;
    }
}

/// <summary>
/// The empty-state line of a list (04 2.7.1.2): one sentence that says what is missing, and a way out - a link back (home, the products) or, in a list the user opens the first record of, the button
/// that opens it. It is no error and carries no error mark. <see cref="ActionPath"/> and <see cref="ActionText"/> go together.
/// </summary>
public sealed record EmptyState
{
    public EmptyState(string message, string? actionText = null, string? actionPath = null)
    {
        ArgumentException.ThrowIfNullOrWhiteSpace(message);
        if ((actionText is null) != (actionPath is null))
        {
            throw new ArgumentException("The way out is a text and an address together.", nameof(actionText));
        }

        Message = message;
        ActionText = actionText;
        ActionPath = actionPath;
    }

    public string Message { get; }

    public string? ActionText { get; }

    public string? ActionPath { get; }
}

/// <summary>The lists of 04 2.13 that a screen draws with the list components (T545).</summary>
public enum ListKind
{
    StorefrontProducts,
    ContentList,
    MemberOrders,
    PanelOrders,
    PanelRequests,
    PanelProducts,
    PanelCoupons,
    PanelContent,
    PanelMembers,
    PanelAuditTrail,
    PanelOther,
}

/// <summary>
/// The lists that have a search or a filter (04 2.13.2): the storefront's product lists (name search and the two fixed axes), the panel's order list, product list, member view, audit trail and requests
/// list. Coupons and the corporate content have neither (K-737); the member's order history and the other lists have none either. A screen asks here before it draws a search field.
/// </summary>
public static class ListCatalog
{
    public static bool HasSearch(ListKind kind) => kind switch
    {
        ListKind.StorefrontProducts or ListKind.PanelOrders or ListKind.PanelProducts or ListKind.PanelMembers => true,
        _ => false,
    };

    public static bool HasFilter(ListKind kind) => kind switch
    {
        ListKind.StorefrontProducts or ListKind.PanelOrders or ListKind.PanelProducts or ListKind.PanelAuditTrail or ListKind.PanelRequests => true,
        _ => false,
    };

    /// <summary>Whether the list is paged: the corporate content's hand-ordered groups are not (04 2.13.3, 9.13.3; K-843).</summary>
    public static bool IsPaged(ListKind kind) => kind != ListKind.PanelContent;

    /// <summary>The page size the list shows (04 2.13.3; 09 10.5 item 4): the sizes of <see cref="PageSizes"/>, written there once.</summary>
    public static int PageSizeOf(ListKind kind) => kind switch
    {
        ListKind.PanelContent => throw new InvalidOperationException("The corporate content list is not paged (04 2.13.3, 9.13.3; K-843); ask IsPaged first."),
        ListKind.StorefrontProducts => PageSizes.StorefrontProducts,
        ListKind.ContentList => PageSizes.ContentList,
        ListKind.MemberOrders => PageSizes.OrderHistory,
        _ => PageSizes.Panel,
    };
}

/// <summary>The search field of a list (04 2.13.2): the form of the GET list address with the one parameter <c>search</c>; <see cref="Value"/> is what the request carried.</summary>
public sealed record ListSearch(ListKind Kind, string ListRoot, string Label, string? Value, string? Message = null)
{
    /// <summary>The element id of the search field; the field's message is tied to it (04 2.12.1.1).</summary>
    public const string FieldId = "list-search-field";

    /// <summary>The parameter of the search word (07 2.6.3).</summary>
    public const string Parameter = "search";

    /// <summary>Whether the field is drawn: only in the lists the table gives a search.</summary>
    public bool IsShown => ListCatalog.HasSearch(Kind);
}

/// <summary>A column of a panel table (04 2.13.4): the title, whether it is primary - the primary columns stay in the row on the medium class; the secondary ones go under it - and, when the narrow class's card orders its information by priority (04 9.8.14), the column's place in the card. A one-line column (a number, an amount, a date, a code) never wraps; a long-text column (an e-mail address, a name, a free text) keeps an ordinary word whole and breaks only a word longer than its column between two letters (<see cref="PanelCellText"/>; T611). A moment column (a date and a time, a range of dates) keeps each date and each time on one line and lets the line break between them: at most two lines per moment (<see cref="PanelCellText.OfMoments"/>; T611 fix 7c). A primary column that shows its label (<c>ShowsLabel</c>; a bare number or date, not the row's name, badge, image or amount - T614, K-1678) carries its title before its value in the card and in the medium row, like a secondary cell; on the wide class the column's title says it.</summary>
public sealed record PanelTableColumn(string Title, bool IsPrimary, int CardOrder = 0, bool IsOneLine = false, bool IsLongText = false, bool IsMoment = false, bool ShowsLabel = false)
{
    /// <summary>The cell's classes: its primary or secondary kind and, when the column has a place of its own in the narrow class's card, that place (1-4; D-1386; 04 9.8.14).</summary>
    public string CellClasses => "panel-table__cell " + (IsOneLine ? "panel-table__cell--one-line " : string.Empty) + (IsLongText ? "panel-table__cell--long-text " : string.Empty) + (ShowsLabel ? "panel-table__cell--labelled " : string.Empty) + (IsPrimary ? "panel-table__cell--primary" : "panel-table__cell--secondary") + (CardOrder > 0 ? " panel-table__cell--card-" + CardOrder : string.Empty);

    /// <summary>The cell's text as the column draws it: a long-text column marks its words (<see cref="PanelCellText"/>); any other column's text stays plain.</summary>
    public IHtmlContent TextOf(string? text) => IsMoment ? PanelCellText.OfMoments(text) : IsLongText ? PanelCellText.Of(text) : new HtmlContentBuilder().Append(text);
}

/// <summary>
/// The text of a long-text cell (an e-mail address, a name, a free text; T611, K-1665 (4)). The cell breaks between words like any other and its column is at least as wide as its longest word, so an
/// ordinary value - an e-mail address, an order number, a code of up to <see cref="LongestWholeWord"/> characters - is never cut between two letters. A code with a hyphen or a slash in it (a stock
/// code, "SKU-ATÖLYE-DERSI"), after which a line could break, stays on one line (<c>panel-table__whole-word</c>); an e-mail address stays plain text and may break only at a hyphen of its own. Only a
/// longer word may break between any two letters (<c>panel-table__long-word</c>), so it never widens its column past the others.
/// </summary>
public static class PanelCellText
{
    /// <summary>The longest word that never breaks inside itself.</summary>
    public const int LongestWholeWord = 30;

    // The marks after which a line may break inside a word.
    private static readonly char[] LineBreakMarks = ['-', '‐', '–', '—', '/'];

    // A date as DisplayFormat writes it ("5 Aralık 2026"), with the comma that follows it and the dash that starts a range ("1 Ekim 2026 –"), or a time ("05:29").
    private static readonly System.Text.RegularExpressions.Regex MomentPart = new(@"\d{1,2} \p{L}+ \d{4}(?: –)?,?|\d{2}:\d{2}", System.Text.RegularExpressions.RegexOptions.CultureInvariant, TimeSpan.FromSeconds(1));

    /// <summary>
    /// The text of a date-and-time cell (T611 fix 7c): each date and each time is one line (<c>panel-table__whole-word</c>, which does not break) and the line may break between them, so
    /// "5 Aralık 2026, 05:29" is the date over the time in a narrow column and one line in a wide one - never four lines. The text itself is unchanged.
    /// </summary>
    public static IHtmlContent OfMoments(string? text)
    {
        HtmlContentBuilder html = new();
        if (string.IsNullOrEmpty(text))
        {
            return html;
        }

        int index = 0;
        foreach (System.Text.RegularExpressions.Match part in MomentPart.Matches(text))
        {
            html.Append(text[index..part.Index]);
            TagBuilder moment = new("span");
            moment.AddCssClass("panel-table__whole-word");
            moment.InnerHtml.Append(part.Value);
            html.AppendHtml(moment);
            index = part.Index + part.Length;
        }

        html.Append(text[index..]);
        return html;
    }

    /// <summary>The cell's text with its words marked; the text itself is unchanged (the spaces stay, every character is encoded).</summary>
    public static IHtmlContent Of(string? text)
    {
        HtmlContentBuilder html = new();
        if (string.IsNullOrEmpty(text))
        {
            return html;
        }

        int index = 0;
        while (index < text.Length)
        {
            int end = index;
            bool isSpace = char.IsWhiteSpace(text[index]);
            while (end < text.Length && char.IsWhiteSpace(text[end]) == isSpace)
            {
                end++;
            }

            string part = text[index..end];
            string? kind = isSpace ? null
                : part.Length > LongestWholeWord ? "panel-table__long-word"
                : part.IndexOfAny(LineBreakMarks) >= 0 && !part.Contains('@', StringComparison.Ordinal) ? "panel-table__whole-word"
                : null;
            if (kind is null)
            {
                html.Append(part);
            }
            else
            {
                TagBuilder word = new("span");
                word.AddCssClass(kind);
                word.InnerHtml.Append(part);
                html.AppendHtml(word);
            }

            index = end;
        }

        return html;
    }
}

/// <summary>
/// A row of a panel table: the text of every cell in the column order, and the address of the record the first primary cell links to (null for a row that opens nothing). A cell that stands for a status
/// is drawn as its badge (04 2.5.1) when <paramref name="Badges"/> names the column's index; the cell's text stays the badge's text, so the table is complete without the badge's tone (02 6.1.6).
/// </summary>
public sealed record PanelTableRow(
    IReadOnlyList<string> Cells,
    string? RecordPath,
    IReadOnlyDictionary<int, Shopfolio.Pages.Components.Badge>? Badges = null,
    IReadOnlyDictionary<int, CardImage>? Images = null)
{
    /// <summary>The badge the cell at <paramref name="column"/> is drawn as, or null for a plain text cell.</summary>
    public Shopfolio.Pages.Components.Badge? BadgeAt(int column) => Badges is not null && Badges.TryGetValue(column, out Shopfolio.Pages.Components.Badge? badge) ? badge : null;

    /// <summary>The image the cell at <paramref name="column"/> is drawn as (the product list's main image, 04 9.4.3), or null; the cell's text stays as the image's fallback.</summary>
    public CardImage? ImageAt(int column) => Images is not null && Images.TryGetValue(column, out CardImage? image) ? image : null;
}

/// <summary>
/// A panel list (04 2.13.4; T545): a table on the wide class, the secondary columns under the row on the medium class and a card list on the narrow class - one markup, three layouts by the style
/// sheet; no cell is hidden and nothing scrolls sideways. There is no selection column and no bulk action (04 2.13.6; K-761). The cells are plain text; the constructor refuses a row whose cell count
/// is not the column count and a table without a primary column, so the markup can never be uneven.
/// </summary>
public sealed record PanelTable
{
    public PanelTable(string caption, IReadOnlyList<PanelTableColumn> columns, IReadOnlyList<PanelTableRow> rows, int? linkColumn = null)
    {
        ArgumentException.ThrowIfNullOrWhiteSpace(caption);
        ArgumentNullException.ThrowIfNull(columns);
        ArgumentNullException.ThrowIfNull(rows);
        if (!columns.Any(c => c.IsPrimary))
        {
            throw new ArgumentException("A table has at least one primary column.", nameof(columns));
        }

        if (rows.Any(r => r.Cells.Count != columns.Count))
        {
            throw new ArgumentException("Every row has one cell for every column.", nameof(rows));
        }

        if (rows.Any(r => r.Badges is not null && r.Badges.Keys.Any(k => k < 0 || k >= columns.Count)))
        {
            throw new ArgumentException("A badge belongs to a column of the table.", nameof(rows));
        }

        if (rows.Any(r => r.Images is not null && r.Images.Keys.Any(k => k < 0 || k >= columns.Count)))
        {
            throw new ArgumentException("An image belongs to a column of the table.", nameof(rows));
        }

        if (linkColumn is { } link && (link < 0 || link >= columns.Count || !columns[link].IsPrimary))
        {
            throw new ArgumentException("The link is in a primary column of the table.", nameof(linkColumn));
        }

        Caption = caption;
        Columns = columns;
        Rows = rows;
        _linkColumn = linkColumn;
    }

    private readonly int? _linkColumn;

    public string Caption { get; }

    public IReadOnlyList<PanelTableColumn> Columns { get; }

    public IReadOnlyList<PanelTableRow> Rows { get; }

    /// <summary>Whether the table needs more room than a narrow holder gives on the wide class: it stays in the medium class's layout until its own holder is wide enough (04 2.13.4; T611, K-1665).</summary>
    public bool IsLateWide { get; init; }

    /// <summary>The table's own class, when its holder must be wider than the late-wide threshold before it is drawn as a table: the style sheet gives that class its own container rule (the order
    /// list's ten columns, whose ordinary values stay whole: <c>panel-table--orders</c>, 66rem; 04 2.13.4; T611, K-1665 (7)).</summary>
    public string? OwnClass { get; init; }

    /// <summary>The table element's classes.</summary>
    public string TableClasses => string.Join(' ', new[] { "panel-table", IsLateWide ? "panel-table--late-wide" : null, OwnClass }.Where(c => c is not null));

    /// <summary>The index of the column whose cell carries the row's link: the one the table named, else the first primary one.</summary>
    public int LinkColumn => _linkColumn ?? Columns.Select((c, i) => (c, i)).First(x => x.c.IsPrimary).i;
}
