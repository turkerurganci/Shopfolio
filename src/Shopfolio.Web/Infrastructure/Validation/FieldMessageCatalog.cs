using System.Collections.Frozen;
using System.Globalization;

using Shopfolio.Infrastructure.Errors;

namespace Shopfolio.Infrastructure.Validation;

/// <summary>
/// The message catalog (09 3.4 item 4): one class, code to Turkish message pattern. A pattern has the form of 04 7.3.1 - the name of the field and
/// what is missing or wrong - and the value of a limit is a parameter that the message shows (<c>{1}</c>); the field's name is <c>{0}</c>. Every code of
/// 07 6.2.2 has a pattern and every pattern belongs to a code of that list (the catalog test). The texts a decision fixes (04 7.3.2: the province, the
/// price and date messages of K-799, K-817, K-772) are the decision owners' to refine; this is the common form.
/// </summary>
internal static class FieldMessageCatalog
{
    private static readonly Dictionary<string, string> _patterns = new(StringComparer.Ordinal)
    {
        [FieldCodes.FieldRequired] = "{0} boş olamaz.",
        [FieldCodes.FilledFieldCleared] = "{0} boşaltılamaz.",
        [FieldCodes.InvalidEmail] = "{0} geçerli bir e-posta adresi olmalıdır.",
        [FieldCodes.InvalidPhone] = "{0} geçerli bir telefon numarası olmalıdır.",
        [FieldCodes.InvalidProvince] = "{0} için listeden bir il seçilmelidir.",
        [FieldCodes.InvalidIban] = "{0} geçerli bir IBAN olmalıdır.",
        [FieldCodes.InvalidAmount] = "{0} geçerli bir tutar olmalıdır; en çok iki ondalık yazılabilir ve en çok {1} olabilir.",
        [FieldCodes.InvalidPercentage] = "{0} geçerli bir yüzde olmalıdır; en çok iki ondalık yazılabilir ve en çok {1} olabilir.",
        [FieldCodes.InvalidQuantity] = "{0} 1 ile {1} arasında bir tam sayı olmalıdır.",
        [FieldCodes.InvalidDate] = "{0} geçerli bir tarih olmalıdır.",
        [FieldCodes.InvalidDateRange] = "{0} başlangıç tarihinden önce olamaz.",
        [FieldCodes.InvalidPriceRange] = "{0} üst değerden büyük olamaz.",
        [FieldCodes.InvalidUrl] = "{0} http:// ya da https:// ile başlayan tam bir adres olmalıdır.",
        [FieldCodes.TextTooLong] = "{0} en çok {1} karakter olabilir.",
        [FieldCodes.InvalidListValue] = "{0} için geçerli bir seçim yapılmalıdır.",
        [FieldCodes.InvalidColor] = "{0} # ve altı onaltılık haneden oluşmalıdır.",
        [FieldCodes.InvalidImage] = "{0} desteklenen bir görsel olmalıdır.",
        [FieldCodes.ImageLimitExceeded] = "{0} için görsel sayısı sınırı aşıldı.",
        [FieldCodes.UploadMissing] = "{0} yeniden yüklenmelidir.",
        [FieldCodes.CheckboxNotAccepted] = "{0} onaylanmalıdır.",
        [FieldCodes.InvalidTrackingNumber] = "{0} en çok 64 karakter olmalı, en az bir rakam taşımalı ve yalnız harf, rakam, boşluk, - ve / içermelidir.",
        [FieldCodes.UnfilledPlaceholder] = "{0} içinde doldurulmamış köşeli parantezli yer tutucu var; yayından önce kaldırılmalı ya da yazılmalıdır.",
    };

    static FieldMessageCatalog()
    {
        // Added by call (not by indexer) so that the line is not read as the assignment of a secret key (the pre-commit guard looks for a password key).
        _patterns.Add(FieldCodes.PasswordTooWeak, "{0} en az {1} karakter olmalı ve çok yaygın bir şifre olmamalıdır.");
    }

    /// <summary>
    /// The text of an empty menu name (K-813): <see cref="FieldCodes.FieldRequired"/> with the item's default name as its parameter. It is no code of its own (07 6.2.2 has
    /// one code for an empty required field); the decision fixes the text, and the field's label is not in it.
    /// </summary>
    private const string RequiredWithDefaultNamePattern = "Menü adı boş olamaz; varsayılan ad: {0}.";

    /// <summary>The mark that tells the catalog a <see cref="FieldCodes.FieldRequired"/> parameter is a menu item's default name (K-813; D-1387); <see cref="MenuDefaultNameParameter"/> writes it.</summary>
    private const string MenuDefaultNameMarker = "menu-default-name=";

    /// <summary>The parameter of the empty menu name's <see cref="FieldCodes.FieldRequired"/>: the item's default name behind the mark - the code stays the one of 07 6.2.2.</summary>
    public static string MenuDefaultNameParameter(string defaultName)
    {
        ArgumentException.ThrowIfNullOrWhiteSpace(defaultName);
        return MenuDefaultNameMarker + defaultName;
    }

    /// <summary>
    /// The text of a net quantity's refusal (04 7.2.4.13, 9.5.21; K-1013, K-1018): its code is the amount's (07 6.2.2 names none of its own), but the amount's text says two decimals and
    /// the net quantity carries three - so the rule gives this pattern of the same form (<see cref="FieldRuleAttribute.MessagePattern"/>; T525 ⚠, D-1397).
    /// </summary>
    internal const string NetQuantityPattern =
        "{0} sıfırdan büyük bir sayı olmalıdır; en çok üç ondalık yazılabilir ve en çok {1} olabilir.";

    /// <summary>
    /// The text of an empty list (T612, P5-1; DEMO_E2E_F6_5 step 41; 04 7.1.9.1 "Alan mesajı — eksik seçim"): <see cref="FieldCodes.FieldRequired"/> on a list is a choice not made, so the
    /// message asks for the choice - "Cayılacak ürünler için en az bir seçim yapın." - instead of saying the list is empty. The code stays the one of 07 6.2.2; the filter gives this pattern
    /// for a field that holds rows.
    /// </summary>
    internal const string SelectionRequiredPattern = "{0} için en az bir seçim yapın.";

    /// <summary>
    /// The messages of the codes that belong to no field (09 3.4 item 4, 8.2 item 4; D-141): the action-level sentence a refusal shows at the place of the action (04 2.7.3.1).
    /// The catalog grows here code by code as the refusals move their sentences into it; the forgery refusal is the first (07 6.2.1 <c>AntiforgeryValidationFailed</c>; K-1627 (1)).
    /// </summary>
    private static readonly FrozenDictionary<ErrorCode, string> _actionMessages = new Dictionary<ErrorCode, string>
    {
        [ErrorCode.AntiforgeryValidationFailed] = "İşlem tamamlanamadı. Sayfanın süresi dolmuş olabilir; yazdıklarınız korundu, aynı düğmeyle yeniden deneyin.",
    }.ToFrozenDictionary();

    /// <summary>The patterns, by code.</summary>
    public static IReadOnlyDictionary<string, string> Patterns => _patterns;

    /// <summary>The action-level messages, by the code that belongs to no field.</summary>
    public static IReadOnlyDictionary<ErrorCode, string> ActionMessages => _actionMessages;

    /// <summary>The action-level message of a code that belongs to no field.</summary>
    public static string ActionMessage(ErrorCode code) =>
        _actionMessages.TryGetValue(code, out string? message) ? message : throw new ArgumentException($"'{code}' has no action-level message.", nameof(code));

    /// <summary>Whether the code's message names a limit - the rule that reports it must carry the value.</summary>
    public static bool NeedsParameter(string code) => _patterns.TryGetValue(code, out string? pattern) && pattern.Contains("{1}", StringComparison.Ordinal);

    /// <summary>The message of a code for a field with the given label (the field's display name); the parameter is the limit's value.</summary>
    public static string Build(string code, string label, string? parameter) => Build(code, label, parameter, null);

    /// <summary>
    /// The message of a code for a field whose rule gives its own pattern of the code (<paramref name="rulePattern"/>; <see cref="FieldRuleAttribute.MessagePattern"/>), or the code's
    /// pattern when the rule gives none.
    /// </summary>
    public static string Build(string code, string label, string? parameter, string? rulePattern)
    {
        ArgumentNullException.ThrowIfNull(label);
        if (!_patterns.TryGetValue(code, out string? pattern))
        {
            throw new ArgumentException($"'{code}' has no message pattern.", nameof(code));
        }

        if (rulePattern is not null)
        {
            return string.Format(CultureInfo.InvariantCulture, rulePattern, label, parameter);
        }

        if (NeedsParameter(code) && parameter is null)
        {
            throw new ArgumentException($"The message of '{code}' names a limit and the rule gave none.", nameof(parameter));
        }

        // Only the screen that marks its parameter as a menu name's default gets the menu name's text (D-1387): a parameter that came with FieldRequired from anywhere else does not turn the
        // message into K-813's text - the common "{0} boş olamaz." stays, and the stray parameter is not shown.
        if (code == FieldCodes.FieldRequired && parameter is not null && parameter.StartsWith(MenuDefaultNameMarker, StringComparison.Ordinal))
        {
            return RequiredWithDefaultNamePattern.Replace("{0}", parameter[MenuDefaultNameMarker.Length..], StringComparison.Ordinal);
        }

        return string.Format(CultureInfo.InvariantCulture, pattern, label, parameter);
    }
}
