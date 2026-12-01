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
}
