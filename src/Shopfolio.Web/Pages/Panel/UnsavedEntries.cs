namespace Shopfolio.Pages.Panel;

/// <summary>
/// The one rule of the panel's publish moves while a record form shows unsaved entries (K-1654, K-1658; T610 Y2-kalan) - the product's side column, a variant row, the corporate content's side column.
/// While the form shows entries the record does not hold yet (an upload's answer, a refused save, a search's interim send), each move is a button of the save form (the HTML <c>form</c> attribute; the
/// same on the scripted and the scriptless path) that sends the target as <c>Input.PublishStatus</c> to the save handler: the entries are saved first and the move then runs against the saved record
/// through the move's own write and answer, so an uploaded image is never lost to a move made without "Kaydet"; the side column says so with <see cref="Text"/>. Otherwise each move is its own form
/// and carries no version (K-1189 (1), K-1193 (1)). The pages keep the flag (<c>HasUnsavedEntries</c>) and draw the buttons with their literal handler addresses (07 2.2.1).
/// </summary>
public static class UnsavedEntries
{
    /// <summary>Said above the moves while the form shows unsaved entries: the move saves them first.</summary>
    public const string Text = "Formda kaydedilmemiş değişiklikler var; yayın düğmesi önce onları kaydeder.";
}
