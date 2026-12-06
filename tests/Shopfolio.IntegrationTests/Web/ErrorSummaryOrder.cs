using System.Text.RegularExpressions;

using Shopfolio.Pages.Components;

namespace Shopfolio.IntegrationTests.Web;

/// <summary>
/// The one check of a submitted form's error summary (T612 KK11; P5-5, P5-6, P5-7; 04 2.3.2): the summary stands at the head of the form - before the form's first field and before any part the
/// screen draws beside the fields -, it names every wrong field at once and it lists them in the order the page draws them. The product form (E-33), the payment step (E-13), the withdrawal (E-18)
/// and the defect claim (E-19) assert through it.
/// </summary>
internal static partial class ErrorSummaryOrder
{
    /// <summary>Asserts the summary's place and order; returns the element ids its links name, in its order.</summary>
    /// <param name="html">The decoded page.</param>
    /// <param name="expectedCount">The number of wrong fields the request sent: all of them appear together (null: at least two, the order is what is checked).</param>
    /// <param name="headMarkers">Markup the summary comes before (the form's opening tag, a side column).</param>
    public static IReadOnlyList<string> AssertAtHeadInFieldOrder(string html, int? expectedCount, params string[] headMarkers)
    {
        ArgumentNullException.ThrowIfNull(html);
        int start = html.IndexOf($"id=\"{FormErrorSummary.ElementId}\"", StringComparison.Ordinal);
        Assert.True(start >= 0, "hata özeti yok");
        int end = html.IndexOf("</section>", start, StringComparison.Ordinal);
        string summary = html[start..end];
        List<string> ids = [.. LinkPattern().Matches(summary).Select(m => m.Groups[1].Value)];

        Assert.True(expectedCount is null ? ids.Count >= 2 : ids.Count == expectedCount, $"özetteki alan sayısı {ids.Count}");
        Assert.Contains($"{ids.Count} alanda hata var", summary, StringComparison.Ordinal);
        foreach (string marker in headMarkers)
        {
            int at = html.IndexOf(marker, StringComparison.Ordinal);
            Assert.True(at >= 0, $"işaret yok: {marker}");
            Assert.True(start < at, $"hata özeti şundan sonra geliyor: {marker}");
        }

        // Every linked field is on the page after the summary, and the links follow the fields' order on the page.
        List<int> places = [.. ids.Select(id => html.IndexOf($"id=\"{id}\"", end, StringComparison.Ordinal))];
        Assert.All(places, (place, i) => Assert.True(place > end, $"alan sayfada yok ya da özetten önce: {ids[i]}"));
        Assert.Equal([.. places.Order()], places);
        return ids;
    }

    [GeneratedRegex("<a href=\"#([^\"]+)\"", RegexOptions.CultureInvariant, 1000)]
    private static partial Regex LinkPattern();
}
