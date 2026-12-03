using Shopfolio.Modules.Administration.Contracts;
using Shopfolio.Pages.Components;
using Shopfolio.Pages.Panel;

namespace Shopfolio.UnitTests.Pages;

/// <summary>
/// The values of an operation trail row are read as words (T606, P1-1; DEMO_E2E_F6 step 53; 04 9.23.4): the demo's row read "RefundId: 01a2…; ItemId: …; TransitionCode: S6", which a shop owner cannot read.
/// </summary>
public sealed class AuditValueTextsTests
{
    private static AuditRow Row(AuditDetails details) =>
        new(Guid.NewGuid(), new DateTimeOffset(2026, 12, 1, 9, 0, 0, TimeSpan.Zero), Guid.NewGuid(), "Ayşe", "ayse@example.com", AuditArea.Order, AuditOperation.MarkDelivered.ToString(), "Order", Guid.NewGuid(), details);

    [Fact]
    public void ARowWithKeysAndCodes_ReadsAsWords_AndNoKeyOrCodeIsShown()
    {
        AuditDetails details = new(
            "2026-ABC123",
            values:
            [
                new AuditValue("RefundId", "01a2b3c4-0000-0000-0000-000000000001"),
                new AuditValue("ItemId", "01a2b3c4-0000-0000-0000-000000000002"),
                new AuditValue("Quantity", "1"),
                new AuditValue("TransitionCode", "S6"),
                new AuditValue("DeliveryDate", "2026-12-01"),
                new AuditValue("Reason", "AgreedWithBuyer"),
            ]);

        string values = AuditTrailModel.RowOf(Row(details)).Cells[^1];

        Assert.Equal("Adet: 1; Geçiş: Teslim edildi işareti; Teslim tarihi: " + Shopfolio.Infrastructure.DisplayFormat.Date(new DateOnly(2026, 12, 1)) + "; Sebep: Müşteriyle anlaşıldı (müşteri talebi)", values);
        Assert.DoesNotContain("RefundId", values, StringComparison.Ordinal);
        Assert.DoesNotContain("ItemId", values, StringComparison.Ordinal);
        Assert.DoesNotContain("TransitionCode", values, StringComparison.Ordinal);
        Assert.Empty(System.Text.RegularExpressions.Regex.Matches(values, @"[A-Z][a-z]+[A-Z]\w*"));
    }

    [Fact]
    public void AChange_NamesTheFieldByItsWords()
    {
        AuditDetails details = new("Ayşe", changes: [new AuditValueChange("Email", "eski@example.com", "yeni@example.com")]);

        Assert.Equal("E-posta: eski@example.com → yeni@example.com", AuditTrailModel.RowOf(Row(details)).Cells[^1]);
    }

    [Fact]
    public void TheRequestedAddress_IsAValueOfItsOwn_NotAChangeThatTheVerificationTellsAgain()
    {
        AuditDetails requested = new("Ayşe", values: [new AuditValue("RequestedEmail", "yeni@example.com")]);

        Assert.Equal("İstenen yeni e-posta: yeni@example.com", AuditTrailModel.RowOf(Row(requested)).Cells[^1]);
    }

    [Theory]
    [InlineData("Operation", "DeleteCustomerAccount", "Müşteri hesabını sildi")]
    [InlineData("Field", "BillingAddress", "Fatura adresi")]
    [InlineData("Field", "ContactEmail", "İletişim e-postası")]
    [InlineData("Reason", "DeliveredBeforeDeclaration", "Teslim, cayma beyanından önce yapıldı")]
    [InlineData("Reason", "AdminRequest", "Firma IBAN istedi")]
    [InlineData("Quantity", "2", "2")]
    public void AValue_IsReadByItsName(string name, string stored, string expected)
    {
        Assert.Equal(expected, AuditTexts.ValueOf(name, stored));
    }

    private static readonly Dictionary<string, string> Provinces = new(StringComparer.Ordinal) { ["06"] = "Ankara", ["34"] = "İstanbul" };

    private static string ValuesOf(AuditDetails details) => AuditTrailModel.RowOf(Row(details), Provinces).Cells[^1];

    private static string RecordOf(AuditDetails details) => AuditTrailModel.RowOf(Row(details), Provinces).Cells[^2];

    /// <summary>A trail text the second demo read (T609, P2-11; DEMO_E2E_F6_2 step 52): no joined capitals, no key, no code, no amount in the stored "0.00" form.</summary>
    private static void AssertReadable(string text)
    {
        // "WhatsApp" is the product's own name, written so on its form ("WhatsApp numarası"); only that exact word is taken out before the joined-capitals pattern.
        Assert.Empty(System.Text.RegularExpressions.Regex.Matches(text.Replace("WhatsApp numarası", "numara", StringComparison.Ordinal), @"[A-Z][a-z]+[A-Z]\w*"));
        Assert.DoesNotMatch(@"[0-9a-f]{8}-[0-9a-f]{4}-", text);
        Assert.DoesNotMatch(@"\d+\.\d{2}\b", text);
        Assert.DoesNotMatch(@"\b(?:S|O)\d{1,2}\b", text);
        Assert.DoesNotMatch(@"\b(?:Draft|Published|Archived|true|false|Orders|Customers|Tradesman|LegalEntity)\b", text);
    }

    [Fact]
    public void ThePublishStatusChange_ReadsAsTheBadges_P2_11()
    {
        string values = ValuesOf(new AuditDetails("Kupa", [new AuditValueChange("PublishStatus", "Draft", "Published")]));

        Assert.Equal("Yayın durumu: Taslak → Yayında", values);
        AssertReadable(values);
    }

    [Theory]
    [InlineData("Announcement", "Duyuru")]
    [InlineData("AboutPage", "Hakkımızda")]
    [InlineData("Kupa", "Kupa")]
    public void TheRecordColumn_NamesTheFixedContentByItsWords_P2_11(string stored, string expected)
    {
        string record = RecordOf(new AuditDetails(stored, [new AuditValueChange("PublishStatus", "Draft", "Published")]));

        Assert.Equal(expected, record);
        AssertReadable(record);
    }

    [Fact]
    public void TheBrandAndTheLogo_ReadAsWords_AndTheImageKeyIsNotShown_P2_11()
    {
        string values = ValuesOf(new AuditDetails(
            "Marka",
            [
                new AuditValueChange("BrandName", null, "Demo Atölye"),
                new AuditValueChange("LogoId", null, "01a2b3c4-0000-0000-0000-000000000001"),
                new AuditValueChange("FaviconId", "01a2b3c4-0000-0000-0000-000000000002", "01a2b3c4-0000-0000-0000-000000000003"),
                new AuditValueChange("BrandColor", null, "#B5452F"),
            ]));

        Assert.Equal("Marka adı: — → Demo Atölye; Logo: — → yüklendi; Simge: değiştirildi; Marka rengi: — → #B5452F", values);
        AssertReadable(values);
    }

    [Fact]
    public void TheSettingsOfTheDemo_ReadAsWords_TheProvinceByItsName_TheAmountAsTheScreensWriteIt_P2_11()
    {
        string values = ValuesOf(new AuditDetails(
            "Ayarlar",
            [
                new AuditValueChange("HomepageLayout", "ContentFirst", "StoreFirst"),
                new AuditValueChange("WhatsAppNumber", null, "05325551122"),
                new AuditValueChange("ReturnProvinceId", null, "34"),
                new AuditValueChange("DeliveryProvinces", "06", "06,34"),
                new AuditValueChange("ShippingFee", "89.90", "162.00"),
                new AuditValueChange("CompanyType", null, "LegalEntity"),
            ]));

        Assert.Equal(
            "Ana sayfa düzeni: Tanıtım öncelikli → Mağaza öncelikli; WhatsApp numarası: — → 05325551122; İade ili: — → İstanbul; Teslimat illeri: Ankara → Ankara, İstanbul; "
            + "Kargo ücreti: 89,90 TL → 162 TL; Firma türü: — → Tüzel kişi",
            values);
        AssertReadable(values);
    }

    /// <summary>The switch is named only where the gate is decided (11 T331 criterion 8); its row's only change is named by the row's record name, the setting itself.</summary>
    [Fact]
    public void TheSalesSwitchRow_NamesItsOnlyChangeByTheSetting_AndReadsTheValuesAsYesNo_P2_11()
    {
        string values = ValuesOf(new AuditDetails("Satışı geçici kapatma", [new AuditValueChange("IsSalesTemporarilyClosed", "false", "true")]));

        Assert.Equal("Satışı geçici kapatma: Hayır → Evet", values);
        AssertReadable(values);
    }

    [Fact]
    public void TheOperationValues_ReadAsWords_TheTransitionTheAmountAndTheExportType_P2_11()
    {
        string values = ValuesOf(new AuditDetails(
            "2026-ABC123",
            values: [new AuditValue("TransitionCode", "S10"), new AuditValue("TransitionCode", "O3"), new AuditValue("Amount", "162.00"), new AuditValue("exportType", "Orders")]));

        Assert.Equal("Geçiş: Kargolanmadan kapanış; Geçiş: Kısmi geri ödeme; Tutar: 162 TL; Dışa aktarma türü: Siparişler", values);
        AssertReadable(values);
    }

    [Fact]
    public void EveryTransitionCode_HasWordsOfItsOwn_P2_11()
    {
        foreach (Shopfolio.Modules.Ordering.Contracts.TransitionCode code in Enum.GetValues<Shopfolio.Modules.Ordering.Contracts.TransitionCode>())
        {
            AssertReadable(AuditTexts.ValueOf("TransitionCode", code.ToString()));
            Assert.NotEqual(code.ToString(), AuditTexts.ValueOf("TransitionCode", code.ToString()));
        }
    }

    [Fact]
    public void TheEmailChangeRequest_AndTheChange_HaveTwoNames_P2_12()
    {
        AuditRow request = Row(new AuditDetails("Ayşe", values: [new AuditValue("RequestedEmail", "yeni@example.com")])) with { Operation = nameof(AuditOperation.ChangeAdminEmail) };
        AuditRow change = Row(new AuditDetails("Ayşe", changes: [new AuditValueChange("Email", "eski@example.com", "yeni@example.com")])) with { Operation = nameof(AuditOperation.ChangeAdminEmail) };

        Assert.Equal("Yönetici e-postası için değişiklik istedi", AuditTrailModel.RowOf(request, Provinces).Cells[3]);
        Assert.Equal("Yönetici e-postasını değiştirdi", AuditTrailModel.RowOf(change, Provinces).Cells[3]);
    }
}
