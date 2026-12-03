using System.Text.RegularExpressions;

namespace Shopfolio.IntegrationTests.Browser;

/// <summary>
/// T609 part C (P2-11; DEMO_E2E_F6_2 step 52): the raw-name scan of KK2 widened to the operation trail. The second demo read "PublishStatus: Draft → Published", "Announcement", "Geçiş: S10", "BrandName",
/// "Logo: — → &lt;guid&gt;", "ReturnProvinceId: — → 34" and "162.00" in the rows; the flow's trail step (E-52) collects what this scan finds into the run's raw names.
/// </summary>
public sealed partial class EndToEndFlowTests
{
    /// <summary>
    /// The trail's technical values: a raw field name (the KK2 pattern), a content type's stored name ("Announcement"; "AboutPage" is a raw name already), a closed value as stored, a record's key, a
    /// transition code and an amount in the stored "162.00" form. The one exact phrase taken out first is "WhatsApp numarası" - the product's own name, as its form writes it.
    /// </summary>
    internal static IReadOnlyList<string> TrailRawValuesIn(string text)
    {
        string read = text.Replace("WhatsApp numarası", "numara", StringComparison.Ordinal);
        return
        [
            .. RawNamesIn(read),
            .. TrailTechnicalValue().Matches(read).Select(m => m.Value).Distinct(),
        ];
    }

    [GeneratedRegex(@"\b(?:Announcement|Draft|Published|Archived|true|false|S1?\d|O[1-5])\b|[0-9a-f]{8}-[0-9a-f]{4}-[0-9a-f]{4}|\b\d+\.\d{2}\b", RegexOptions.None, 2000)]
    private static partial Regex TrailTechnicalValue();

    [Fact]
    public void TheTrailScan_FindsTheValuesOfTheSecondDemo_AndNotTheWordsOfTheTrail_P2_11()
    {
        Assert.Equal(
            ["PublishStatus", "BrandName", "ReturnProvinceId", "Draft", "Published", "Announcement", "S10", "01a2b3c4-0000-0000", "162.00"],
            TrailRawValuesIn("PublishStatus: Draft → Published; Announcement; Geçiş: S10; BrandName: —; Logo: — → 01a2b3c4-0000-0000-0000-000000000001; ReturnProvinceId: — → 34; Tutar: 162.00"));
        Assert.Empty(TrailRawValuesIn("3 Aralık 2026, 14:05 · Yayın durumu: Taslak → Yayında; Duyuru; Geçiş: Kargolanmadan kapanış; Tutar: 162 TL; Kargo ücreti: 89,90 TL; WhatsApp numarası: — → 05325551122; Sipariş 2026-3UKV6Y"));
    }
}
