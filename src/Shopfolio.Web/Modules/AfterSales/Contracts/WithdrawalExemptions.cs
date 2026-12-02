namespace Shopfolio.Modules.AfterSales.Contracts;

/// <summary>
/// The withdrawal exemptions as a pure rule (06 5.3.7; 02 7.3.4; 11 T371 criterion 8), the one home every module reads: the conditional reasons - (ç) the
/// hygiene-sensitive good and (e) the sealed media - keep the withdrawal button open while the protective packaging is unopened, the summary and the form
/// write that condition, and only their returned goods may be rejected at the receipt step (02 7.4.9; K-656). The absolute reasons - (b) made to order,
/// (c) perishable and expiry dated - exclude the withdrawal outright: no button. No reason excludes nothing. Nothing here reads a table or a clock.
/// </summary>
public static class WithdrawalExemptions
{
    /// <summary>The condition a conditional reason keeps the right under (02 3.24.3): the protective packaging stays unopened.</summary>
    public const string ConditionalWithdrawalNote = "koruyucu ambalajı açılmamışsa cayabilirsiniz";

    /// <summary>
    /// The exemption of a line as the Preliminary Information Form's template, the summary, the order page and the product page say it - written here once (02 3.24.3, 7.3.4; K-206, K-509, K-1645): an
    /// absolute reason says the right does not exist and why; a conditional one keeps the right under the condition of the unopened protective packaging.
    /// </summary>
    public static string ExemptionNote(WithdrawalExemptionReason reason) => IsConditional(reason)
        ? $"Cayma hakkı istisnası ({WithdrawalExemptionReasonNames.Of(reason)}): {ConditionalWithdrawalNote}."
        : $"Cayma hakkı yoktur: {WithdrawalExemptionReasonNames.Of(reason)}.";

    /// <summary>True for the two conditional reasons (02 7.3.4 (ç), (e)): the right holds while the protective packaging is unopened.</summary>
    public static bool IsConditional(WithdrawalExemptionReason? reason) =>
        reason is WithdrawalExemptionReason.HygieneSensitive or WithdrawalExemptionReason.SealedMedia;
}
