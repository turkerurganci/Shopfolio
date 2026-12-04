using Shopfolio.Modules.Catalog.Contracts;

namespace Shopfolio.Pages.Panel;

/// <summary>
/// One publish move button of a panel record form (K-1654, K-1658; T610 Y2-kalan) - the product's side column, a variant row, the corporate content's side column. The one rule of the three: while the
/// form shows entries the record does not hold yet (an upload's answer, a refused save, a search's interim send), the move is a button of the save form (the HTML <c>form</c> attribute; the same on
/// the scripted and the scriptless path) - the entries are saved first and the move then runs against the saved record, so an uploaded image is never lost to a move made without "Kaydet". Otherwise
/// the move is its own form and carries no version (K-1189 (1), K-1193 (1)). Drawn by <c>_PublishMove.cshtml</c>.
/// </summary>
/// <param name="Label">The button's name ("Yayına al", "Taslağa al", "Arşive al").</param>
/// <param name="Target">The target status, sent as <c>Input.PublishStatus</c>.</param>
/// <param name="MoveAction">The move's own handler address, used when nothing is unsaved.</param>
/// <param name="SaveFormId">The save form the button belongs to while entries are unsaved.</param>
/// <param name="SaveAction">The save handler's address (with the move's own key, a variant's, in its query) while entries are unsaved.</param>
/// <param name="SavesFirst">Whether the form shows unsaved entries.</param>
/// <param name="CssClass">The class of the move (its form, or the button).</param>
/// <param name="Fields">The move's own fields before the status (a variant's key) for its own form.</param>
/// <param name="Id">The element's id, when the page names its move.</param>
public sealed record PublishMoveButton(
    string Label,
    PublishStatus Target,
    string MoveAction,
    string SaveFormId,
    string SaveAction,
    bool SavesFirst,
    string CssClass,
    IReadOnlyList<KeyValuePair<string, string>> Fields,
    string? Id = null)
{
    /// <summary>Said above the moves while the form shows unsaved entries (K-1654, K-1658): the move saves them first.</summary>
    public const string UnsavedEntriesText = "Formda kaydedilmemiş değişiklikler var; yayın düğmesi önce onları kaydeder.";
}
