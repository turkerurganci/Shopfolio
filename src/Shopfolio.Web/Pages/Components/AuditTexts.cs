using System.Collections.Frozen;

using Shopfolio.Modules.Administration.Contracts;

namespace Shopfolio.Pages.Components;

/// <summary>
/// The Turkish names the operation trail screen shows (T522; 04 9.23.4; 02 10.3.1): the eight areas and the operations of <see cref="AuditOperation"/>. A stored code the application does not recognize
/// (an operation of an older or newer version) is shown as the code itself, so a row is never hidden or mislabeled (<see cref="AuditOperationText.Display"/>).
/// </summary>
public static class AuditTexts
{
    public static string AreaOf(AuditArea area) => area switch
    {
        AuditArea.CompanyAndBranding => "Firma kimliği ve marka",
        AuditArea.Publication => "Yayın durumu",
        AuditArea.Order => "Sipariş",
        AuditArea.AdminAccounts => "Yönetici hesapları",
        AuditArea.LegalTextVersion => "Yasal metin sürümü",
        AuditArea.Settings => "Ayarlar",
        AuditArea.Export => "Dışa aktarma",
        AuditArea.CustomerDeletion => "Müşteri hesabı silme",
        _ => throw new ArgumentOutOfRangeException(nameof(area), area, "The trail has eight areas (02 10.3.1)."),
    };

    /// <summary>The Turkish name of an operation, or the stored code itself when the code is not one of <see cref="AuditOperation"/>.</summary>
    public static string OperationOf(string code)
    {
        ArgumentNullException.ThrowIfNull(code);
        return AuditOperationText.TryParse(code, out AuditOperation operation) ? OperationOf(operation) : AuditOperationText.Display(code);
    }

    /// <summary>
    /// The visible name of a value or a changed field of a trail row (T606, P1-1; 04 9.23.4): the code's own words ("Email" is "E-posta", "TransitionCode" is "Geçiş"), never the stored name. A name that has no
    /// words of its own here takes the field catalog's visible name (the same words every form uses); the stored name stays only for a name no screen knows, so a row is never hidden (the unknown-operation rule above).
    /// </summary>
    public static string ValueNameOf(string name)
    {
        ArgumentNullException.ThrowIfNull(name);
        return name switch
        {
            "Email" => "E-posta",
            "RequestedEmail" => "İstenen yeni e-posta",
            "TransitionCode" => "Geçiş",
            "Reason" => "Sebep",
            "Quantity" => "Adet",
            "ItemId" => "Ürün", // T611 P4-11: the trail screen writes the item's name in the key's place
            "Field" => "Alan",
            "Date" => "Tarih",
            "DeliveryDate" => "Teslim tarihi",
            "ArrivalDate" => "Ulaşma tarihi",
            "ReturnArrivalDate" => "İade ulaşma tarihi",
            "Amount" => "Tutar",
            "Operation" => "İşlem",
            "InvalidatedInvitations" => "Geçersiz kılınan davet sayısı",
            "exportType" => "Dışa aktarma türü",
            "startDate" => "Başlangıç",
            "endDate" => "Bitiş",
            "count" => "Kayıt sayısı",
            "versionNumber" => "Sürüm numarası",
            _ when name.StartsWith(SocialLinkPrefix, StringComparison.Ordinal) => "Sosyal medya: " + name[SocialLinkPrefix.Length..],
            _ => SettingNames.GetValueOrDefault(name) ?? Shopfolio.Infrastructure.Validation.FieldLabelCatalog.LabelOf(name) ?? name,
        };
    }

    /// <summary>The prefix of a social link's field name in a trail row (the settings module writes "SocialLink." and the platform).</summary>
    private const string SocialLinkPrefix = "SocialLink.";

    /// <summary>
    /// T609 (P2-11; DEMO_E2E_F6_2 step 52): the stored names of the settings, the brand, the company identity and the publish status, by the words their own forms use. The form catalog
    /// has the names every form shares; these are the trail's alone (a column of the settings row, not a form field).
    /// </summary>
    private static readonly IReadOnlyDictionary<string, string> SettingNames = new Dictionary<string, string>(StringComparer.Ordinal)
    {
        ["PublishStatus"] = "Yayın durumu",
        ["BrandName"] = "Marka adı",
        ["BrandColor"] = "Marka rengi",
        ["WhatsAppNumber"] = "WhatsApp numarası",
        ["MenuNameProducts"] = "Menü adı (Ürünler)",
        ["MenuNameOfferings"] = "Menü adı (Hizmetler)",
        ["MenuNamePortfolioItems"] = "Menü adı (Çalışmalar)",
        ["MenuNameAboutPage"] = "Menü adı (Hakkımızda)",
        ["MenuNameFaqItems"] = "Menü adı (Sık sorulan sorular)",
        ["MenuNameContact"] = "Menü adı (İletişim)",
        ["ShippingFee"] = "Kargo ücreti",
        ["FreeShippingThreshold"] = "Ücretsiz kargo eşiği",
        ["MinimumOrderAmount"] = "Asgari sipariş tutarı",
        ["DefaultShippingPeriod"] = "Kargoya verme süresi",
        ["BankTransferPaymentWindow"] = "Havale ödeme süresi",
        ["DownloadAllowance"] = "Dijital kalemin indirme hakkı",
        ["DefaultVatRate"] = "KDV oranının varsayılanı",
        ["ReturnRecipientName"] = "İade alıcısı",
        ["ReturnProvinceId"] = "İade ili",
        ["ReturnDistrict"] = "İade ilçesi",
        ["ReturnAddressLine"] = "İade adresi",
        ["ReturnPhone"] = "İade telefonu",
        ["DeliveryProvinces"] = "Teslimat illeri",
        ["IsBankTransferEnabled"] = "Havale",
        ["BankTransferIban"] = "Havale IBAN'ı",
        ["CompanyType"] = "Firma türü",
        ["LegalName"] = "Ticaret unvanı",
        ["TaxIdNumber"] = "Vergi kimlik numarası",
        ["MersisNumber"] = "MERSİS numarası",
        ["TradeRegistryNumber"] = "Ticaret sicil numarası",
        ["ProvinceId"] = "İl",
        ["District"] = "İlçe",
        ["AddressLine"] = "Adres",
        ["KepAddress"] = "KEP adresi",
        ["ChamberName"] = "Meslek odası",
        ["BusinessName"] = "İşletme adı",
        ["ProfessionalConductRules"] = "Meslek kuralları",
        ["EtbisVerificationUrl"] = "ETBİS doğrulama adresi",
    }.ToFrozenDictionary(StringComparer.Ordinal);

    /// <summary>The settings whose stored value is an amount ("162.00"); the trail writes it as the screens do (04 8.2.4: "162 TL").</summary>
    private static readonly FrozenSet<string> AmountNames = FrozenSet.ToFrozenSet(["Amount", "ShippingFee", "FreeShippingThreshold", "MinimumOrderAmount"], StringComparer.Ordinal);

    /// <summary>The stored telephones of the trail (the firm's, the return address's, WhatsApp; 06 2.5.1 ten digits) - written as 04 8.2.6 groups them (T610 P3-8).</summary>
    private static readonly FrozenSet<string> PhoneNames = FrozenSet.ToFrozenSet(["Phone", "ReturnPhone", "WhatsAppNumber"], StringComparer.Ordinal);

    /// <summary>The stored IBANs of the trail - written in groups of four as 04 8.2.6 writes them (T610 P3-8).</summary>
    private static readonly FrozenSet<string> IbanNames = FrozenSet.ToFrozenSet(["BankTransferIban"], StringComparer.Ordinal);

    /// <summary>The fields whose stored value is a record's key (an image, a file): no reader can use one - the trail says only that it was added, changed or removed.</summary>
    private static readonly FrozenSet<string> KeyChangeNames = FrozenSet.ToFrozenSet(["LogoId", "FaviconId", "ImageId", "DigitalFileId"], StringComparer.Ordinal);

    /// <summary>
    /// One changed field of a trail row, as the row shows it (T609, P2-11): the field's words, then the old and the new value read by <see cref="ValueOf(string, string?, IReadOnlyDictionary{string, string}?)"/>.
    /// A record's key is never shown: the line says that the image was added, changed or removed. A code name the trail has no words for (joined capitals), when it is the row's only change, is named by the row's record name
    /// - a switch row ("Satışı geçici kapatma") is the setting itself, and the switch is named only where the gate is decided (11 T331 criterion 8).
    /// </summary>
    public static string ChangeOf(AuditValueChange change, IReadOnlyDictionary<string, string>? provinceNames = null, string? onlyChangeOf = null)
    {
        ArgumentNullException.ThrowIfNull(change);
        string name = ValueNameOf(change.Field);
        if (name == change.Field && IsCodeName(change.Field) && onlyChangeOf is { Length: > 0 } recordName)
        {
            name = recordName;
        }

        if (KeyChangeNames.Contains(change.Field))
        {
            return name + ": " + (change.OldValue, change.NewValue) switch
            {
                (null, null) => "—",
                (null, _) => "— → yüklendi",
                (_, null) => "kaldırıldı",
                _ => "değiştirildi",
            };
        }

        return $"{name}: {ValueOf(change.Field, change.OldValue, provinceNames)} → {ValueOf(change.Field, change.NewValue, provinceNames)}";
    }

    /// <summary>A stored code name (ASCII letters with a capital after the first letter, "IsSalesTemporarilyClosed"); a word written for the reader ("Ad") is not one.</summary>
    private static bool IsCodeName(string field) =>
        field.Length > 1 && char.IsAsciiLetterUpper(field[0]) && field.All(char.IsAsciiLetter) && field.Skip(1).Any(char.IsAsciiLetterUpper);

    /// <summary>The trail's own words for a record that carries no name of its own (the about page, the announcement): the content module stores the type's name.</summary>
    public static string RecordNameOf(string displayName)
    {
        ArgumentNullException.ThrowIfNull(displayName);
        return displayName switch
        {
            "AboutPage" => "Hakkımızda",
            "Announcement" => "Duyuru",
            _ => displayName,
        };
    }

    /// <summary>
    /// The name of a row's operation (T609, P2-12): the e-mail change is two events of one operation - the request carries the requested address, the verification and the revert carry the change -
    /// and the request is named as a request.
    /// </summary>
    public static string OperationOf(string code, AuditDetails? details)
    {
        ArgumentNullException.ThrowIfNull(code);
        return code == nameof(AuditOperation.ChangeAdminEmail) && details is not null && details.Values.Any(v => v.Name == "RequestedEmail")
            ? "Yönetici e-postası için değişiklik istedi"
            : OperationOf(code);
    }

    /// <summary>The names of the values that are a record's key (a GUID): no reader can use one, and the row's record column already names the record - the line is left out.</summary>
    public static bool IsKeyValue(string name)
    {
        ArgumentNullException.ThrowIfNull(name);
        return name is "ItemId" or "RefundId";
    }

    /// <summary>The readable text of a stored value of the named value: the transition's, the reason's and the field's own words, a date as the screens write it; anything else as stored.</summary>
    public static string ValueOf(string name, string? value) => ValueOf(name, value, null);

    /// <summary>
    /// The readable text of a stored value (T609, P2-11 adds): a closed value (publish status, home layout, company type, export type, a yes-no) by its screen words, an amount as the screens
    /// write it, a province code by the province's name (<paramref name="provinceNames"/>, code to name).
    /// </summary>
    public static string ValueOf(string name, string? value, IReadOnlyDictionary<string, string>? provinceNames)
    {
        ArgumentNullException.ThrowIfNull(name);
        if (value is null)
        {
            return "—";
        }

        switch (name)
        {
            case "TransitionCode" when Enum.TryParse(value, out Shopfolio.Modules.Ordering.Contracts.TransitionCode code) && Enum.IsDefined(code):
                return TransitionOf(code);
            case "Reason":
                return ReasonOf(value);
            case "Field":
                return FieldValueOf(value);
            case "Operation":
                return OperationOf(value);
            case "PublishStatus" when Enum.TryParse(value, out Shopfolio.Modules.Catalog.Contracts.PublishStatus status) && Enum.IsDefined(status):
                return StatusBadges.For(status).Text;
            case "HomepageLayout" when Enum.TryParse(value, out Shopfolio.Modules.CorporateContent.Contracts.HomepageLayout layout) && Enum.IsDefined(layout):
                return layout == Shopfolio.Modules.CorporateContent.Contracts.HomepageLayout.ContentFirst ? Panel.HomeAndMenuModel.ContentFirstLabel : Panel.HomeAndMenuModel.StoreFirstLabel;
            case "CompanyType" when Enum.TryParse(value, out Shopfolio.Modules.Settings.Contracts.CompanyType type) && Enum.IsDefined(type):
                return Panel.FirmIdentityModel.CompanyTypeText(type);
            case "exportType":
                return value switch
                {
                    "Orders" => "Siparişler",
                    "Customers" => "Üyeler",
                    "ContactRequests" => "İletişim talepleri",
                    _ => value,
                };
            case "ReturnProvinceId" when provinceNames is not null:
                return provinceNames.GetValueOrDefault(value) ?? value;
            case "DeliveryProvinces" when provinceNames is not null:
                return value.Length == 0 ? "—" : string.Join(", ", value.Split(',').Select(c => provinceNames.GetValueOrDefault(c) ?? c));
            case "DefaultVatRate" when decimal.TryParse(value, System.Globalization.NumberStyles.Number, System.Globalization.CultureInfo.InvariantCulture, out decimal rate):
                return Shopfolio.Infrastructure.DisplayFormat.Percent(rate);
        }

        // T610 (P3-8; DEMO_E2E_F6_3 step 52): a telephone and an IBAN read as every screen writes them, through the one formatter (04 8.2.6; P2-6, K-1649).
        if (PhoneNames.Contains(name))
        {
            return Shopfolio.Infrastructure.DisplayFormat.Phone(value);
        }

        if (IbanNames.Contains(name))
        {
            return Shopfolio.Infrastructure.DisplayFormat.Iban(value);
        }

        if (AmountNames.Contains(name) && decimal.TryParse(value, System.Globalization.NumberStyles.Number, System.Globalization.CultureInfo.InvariantCulture, out decimal amount) && amount * 100 % 1 == 0)
        {
            return Shopfolio.Infrastructure.DisplayFormat.Amount(amount);
        }

        if (value is "true" or "false")
        {
            return value == "true" ? "Evet" : "Hayır";
        }

        return DateOnly.TryParseExact(value, "yyyy-MM-dd", System.Globalization.CultureInfo.InvariantCulture, System.Globalization.DateTimeStyles.None, out DateOnly day)
            ? Shopfolio.Infrastructure.DisplayFormat.Date(day)
            : value;
    }

    /// <summary>
    /// A transition by its words (T609, P2-11; the demo's row read "Geçiş: S10"): the panel's correction names where it has one (<see cref="Panel.OrderDetailModel.TransitionNameOf"/>), the rest by what
    /// the transition does (02 5.4, 5.5) - every code has words, so no code is shown.
    /// </summary>
    public static string TransitionOf(Shopfolio.Modules.Ordering.Contracts.TransitionCode code) => code switch
    {
        Shopfolio.Modules.Ordering.Contracts.TransitionCode.S1 => "Hazırlanmaya başlandı",
        Shopfolio.Modules.Ordering.Contracts.TransitionCode.S2 => "Hazırlanmadan kapanış",
        Shopfolio.Modules.Ordering.Contracts.TransitionCode.S10 => "Kargolanmadan kapanış",
        Shopfolio.Modules.Ordering.Contracts.TransitionCode.S11 => "Teslim edilemedikten sonra kapanış",
        Shopfolio.Modules.Ordering.Contracts.TransitionCode.O2 => "Ödeme başarısız",
        Shopfolio.Modules.Ordering.Contracts.TransitionCode.O3 => "Kısmi geri ödeme",
        Shopfolio.Modules.Ordering.Contracts.TransitionCode.O4 => "Tam geri ödeme",
        Shopfolio.Modules.Ordering.Contracts.TransitionCode.O5 => "Kalan tutarın geri ödemesi",
        Shopfolio.Modules.Ordering.Contracts.TransitionCode.Correction => "Durum düzeltmesi",
        _ => Panel.OrderDetailModel.TransitionNameOf(code),
    };

    private static string ReasonOf(string value)
    {
        if (Reasons.CancellationOptions.FirstOrDefault(o => o.Value == value) is { } cancellation)
        {
            return cancellation.Text;
        }

        if (Reasons.CorrectionOptions.FirstOrDefault(o => o.Value == value) is { } correction)
        {
            return correction.Text;
        }

        if (Enum.TryParse(value, out Shopfolio.Modules.AfterSales.Contracts.RefundIbanRequestReason ibanReason) && Enum.IsDefined(ibanReason))
        {
            return Panel.PanelHomeTexts.IbanReason(ibanReason);
        }

        return value switch
        {
            "DeliveredBeforeDeclaration" => "Teslim, cayma beyanından önce yapıldı",
            "DeliveredAfterDeclaration" => "Teslim, cayma beyanından sonra yapıldı",
            _ => value,
        };
    }

    private static string FieldValueOf(string value) => value switch
    {
        nameof(Shopfolio.Modules.Ordering.Contracts.AddressType.ShippingAddress) => "Teslimat adresi",
        nameof(Shopfolio.Modules.Ordering.Contracts.AddressType.BillingAddress) => "Fatura adresi",
        "ContactEmail" => "İletişim e-postası",
        "ShippingInfo" => "Kargo bilgisi",
        _ => Shopfolio.Infrastructure.Validation.FieldLabelCatalog.LabelOf(value) ?? value,
    };

    public static string OperationOf(AuditOperation operation) => operation switch
    {
        AuditOperation.UpdateCompany => "Firma kimliğini güncelledi",
        AuditOperation.UpdateBranding => "Markayı güncelledi",
        AuditOperation.ChangePublishStatus => "Yayın durumunu değiştirdi",
        AuditOperation.MarkBankTransferPaid => "Havaleyi ödendi işaretledi",
        AuditOperation.MarkShipped => "Kargoya verdi",
        AuditOperation.MarkDelivered => "Teslim edildi işaretledi",
        AuditOperation.SetDeliveryOrderAgainstWithdrawal => "Teslim sırasını cayma beyanına göre belirledi",
        AuditOperation.MarkDeliveryFailed => "Teslimatı başarısız işaretledi",
        AuditOperation.CompleteService => "Hizmeti tamamladı",
        AuditOperation.CancelByCompany => "Siparişi firma olarak iptal etti",
        AuditOperation.RefundManually => "İadeyi elle işledi",
        AuditOperation.ReceiveReturn => "İade malını teslim aldı",
        AuditOperation.ReceiveReturnWithIbanRequest => "İade malını teslim aldı ve IBAN istedi",
        AuditOperation.OpenRefundIbanRequest => "İade IBAN isteğini açtı",
        AuditOperation.RejectReturn => "İadeyi reddetti",
        AuditOperation.CorrectAddress => "Adresi düzeltti",
        AuditOperation.ReduceItemQuantity => "Kalem adedini azalttı",
        AuditOperation.RemoveItem => "Kalemi çıkardı",
        AuditOperation.CorrectShippingInfo => "Kargo bilgisini düzeltti",
        AuditOperation.CorrectDeliveryDate => "Teslim tarihini düzeltti",
        AuditOperation.CorrectReturnArrivalDate => "İade ulaşma tarihini düzeltti",
        AuditOperation.CorrectTransition => "Geçişi düzeltti",
        AuditOperation.SaveInternalNote => "İç not yazdı",
        AuditOperation.CloseNotReturned => "Malı dönmeyen kalemi kapattı",
        AuditOperation.RecordWithdrawalFromOtherChannel => "Başka kanaldan gelen caymayı kaydetti",
        AuditOperation.RecordLateDeliveryTerminationFromOtherChannel => "Başka kanaldan gelen geç teslim fesih bildirimini kaydetti",
        AuditOperation.CorrectContactEmail => "İletişim e-postasını düzeltti",
        AuditOperation.RetryCardRefund => "Kart iadesini yeniden denedi",
        AuditOperation.RefundByBankTransfer => "İadeyi havaleyle yaptı",
        AuditOperation.MarkCardRefundNotCompleted => "Kart iadesini tamamlanmadı işaretledi",
        AuditOperation.ReportRefundTransferNotCompleted => "İade havalesinin tamamlanmadığını bildirdi",
        AuditOperation.ResendEmail => "E-postayı yeniden gönderdi",
        AuditOperation.SendAdminInvitation => "Yönetici daveti gönderdi",
        AuditOperation.WithdrawAdminInvitation => "Yönetici davetini geri çekti",
        AuditOperation.CreateAdminAccount => "Yönetici hesabı açtı",
        AuditOperation.RemoveAdminAccount => "Yönetici hesabını kaldırdı",
        AuditOperation.ChangeAdminEmail => "Yönetici e-postasını değiştirdi",
        AuditOperation.PublishLegalText => "Yasal metni yayına aldı",
        AuditOperation.UpdateSettings => "Ayarı güncelledi",
        AuditOperation.ExportOrders => "Siparişleri dışa aktardı",
        AuditOperation.ExportCustomers => "Üye listesini dışa aktardı",
        AuditOperation.ExportContactRequests => "İletişim taleplerini dışa aktardı",
        AuditOperation.DeleteCustomerAccount => "Müşteri hesabını sildi",
        _ => throw new ArgumentOutOfRangeException(nameof(operation), operation, "Every trail operation has a Turkish name."),
    };
}
