using System.Collections.Frozen;

namespace Shopfolio.Infrastructure.Validation;

/// <summary>
/// The visible name of a field in a message (T606, P1-1; 09 3.4 item 4; 04 7.3.1): the label a message names the field by when the model's property carries no <c>[Display(Name = ...)]</c> of its own.
/// The page filter (<see cref="FieldTargets"/>) is the one place that resolves a label: the property's display name first, this catalog second, and the property's raw name never reaches a visitor -
/// the architecture test (<c>FieldLabelRuleTests</c>) fails for a field of an input or query model that has neither, and for a name here that no field has. The names are the properties' own
/// (the same name is the same words on every form; a form that says it differently puts its own <c>Display</c> on the property).
/// </summary>
internal static class FieldLabelCatalog
{
    private static readonly FrozenDictionary<string, string> _labels = new Dictionary<string, string>(StringComparer.Ordinal)
    {
        // The contact, the address and the payment step's fields.
        ["Name"] = "Ad",
        ["Email"] = "E-posta",
        ["ContactEmail"] = "E-posta",
        ["SearchEmail"] = "E-posta",
        ["Phone"] = "Telefon",
        ["Message"] = "Mesaj",
        ["ContactTopic"] = "Konu",
        ["Website"] = "Web sitesi",
        ["ShippingRecipientName"] = "Teslimat alıcısı",
        ["ShippingProvinceId"] = "Teslimat ili",
        ["ShippingDistrict"] = "Teslimat ilçesi",
        ["ShippingAddressLine"] = "Teslimat adresi",
        ["ShippingPhone"] = "Teslimat telefonu",
        ["BillingRecipientName"] = "Fatura alıcısı",
        ["BillingProvinceId"] = "Fatura ili",
        ["BillingDistrict"] = "Fatura ilçesi",
        ["BillingAddressLine"] = "Fatura adresi",
        ["SaveToAddressBook"] = "Adres defterine kaydet",
        ["IsBillingSameAsShipping"] = "Fatura adresi teslimat adresiyle aynı",
        ["CouponCode"] = "Kupon kodu",
        ["PaymentMethod"] = "Ödeme yöntemi",
        ["AddressType"] = "Adres türü",
        ["IsLongLived"] = "Beni hatırla",

        // The four confirmation boxes of the payment step (04 OB-18): the legal text's own name, as the message says "Ön Bilgilendirme Formu onaylanmalıdır."
        ["AcceptPreInformation"] = "Ön Bilgilendirme Formu",
        ["AcceptDistanceSales"] = "Mesafeli Satış Sözleşmesi",
        ["AcceptDigital"] = "Dijital ürün onayı",
        ["AcceptService"] = "Hizmet onayı",

        // The order's operations and the panel's corrections.
        ["Quantity"] = "Adet",
        ["Iban"] = "IBAN",
        ["TrackingNumber"] = "Takip numarası",
        ["Carrier"] = "Kargo firması",
        ["OtherCarrierName"] = "Kargo firmasının adı",
        ["IsOwnVehicleDelivery"] = "Kendi aracımla teslim",
        ["DeliveryDate"] = "Teslim tarihi",
        ["DeclarationDate"] = "Beyan tarihi",
        ["ArrivalDate"] = "Ulaşma tarihi",
        ["IsDeliveredBeforeDeclaration"] = "Teslim beyandan önce yapıldı",
        ["IsFromContactEmail"] = "İletişim e-postasından bildirildi",
        ["IsExceptionAcknowledged"] = "İstisna bilgisi onaylandı",
        ["ReasonNote"] = "Açıklama",
        ["CorrectionReason"] = "Düzeltme sebebi",
        ["CancellationReason"] = "İptal sebebi",
        ["Amount"] = "Tutar",
        ["Text"] = "Not",

        // The lists and the nested rows of the forms (T612, P5-1): a rule of the whole list writes its message under the list's own name.
        ["Items"] = "Kalem",
        ["Images"] = "Görseller",
        ["LinkedProducts"] = "İlgili ürünler",
        ["SocialLinks"] = "Sosyal medya bağlantıları",
        ["Categories"] = "Kategoriler",
        ["Discount"] = "İndirim",
        ["Options"] = "Seçenekler",
        ["Variants"] = "Varyantlar",
        ["Values"] = "Seçenek değerleri",

        // The product form (04 9.5.21); "varyant" is the word of a variant row throughout (P1-3).
        ["Description"] = "Açıklama",
        ["ProductType"] = "Ürün tipi",
        ["OriginCountryId"] = "Üretim yeri",
        ["WithdrawalExemptionReason"] = "Cayma istisnası sebebi",
        ["VatRate"] = "KDV oranı",
        ["MeasurementUnit"] = "Ölçü birimi",
        ["MaxQuantityPerOrder"] = "Sipariş başına en çok adet",
        ["FulfilmentPeriod"] = "İfa süresi",
        ["ShippingPeriod"] = "Kargoya verme süresi",
        ["StockQuantity"] = "Stok",
        ["SKU"] = "Stok kodu",
        ["Price"] = "Fiyat",
        ["NetQuantity"] = "Net miktar",
        ["Percentage"] = "İndirim (%)",
        ["Value"] = "Seçenek değeri",
        ["OptionId"] = "Seçenek",
        ["OptionValueId"] = "Seçenek değeri",
        ["FirstOptionValueId"] = "Birinci seçenek değeri",
        ["SecondOptionValueId"] = "İkinci seçenek değeri",
        ["FirstOptionValue"] = "Birinci seçenek değeri",
        ["SecondOptionValue"] = "İkinci seçenek değeri",
        ["VariantId"] = "Varyant",
        ["ProductId"] = "Ürün",
        ["DigitalFileId"] = "Dijital dosya",
        ["ImageId"] = "Görsel",
        ["AltText"] = "Alternatif metin",
        ["IsMain"] = "Ana görsel",
        ["SortOrder"] = "Sıra",
        ["CategoryId"] = "Kategori",
        ["ParentCategoryId"] = "Üst kategori",
        ["IsPrimaryCategory"] = "Ana kategori",

        // The brand, the content and the home page forms.
        ["LogoId"] = "Logo",
        ["FaviconId"] = "Simge",
        ["RemoveLogo"] = "Logoyu kaldır",
        ["RemoveFavicon"] = "Simgeyi kaldır",
        ["IsPlatformSignatureEnabled"] = "Platform imzası",
        ["IsShownOnHomepage"] = "Ana sayfada göster",
        ["IsShownInMenu"] = "Menüde göster",
        ["HomepageLayout"] = "Ana sayfa düzeni",
        ["SocialPlatform"] = "Sosyal medya",
        ["AddProducts"] = "Eklenecek ürünler",
        ["Remove"] = "Kaldır",

        // The lists' filters.
        ["Search"] = "Arama",
        ["StartDate"] = "Başlangıç",
        ["EndDate"] = "Bitiş",
        ["InStock"] = "Stokta olanlar",
        ["Period"] = "Dönem",
        ["PendingWork"] = "Bekleyen iş",
        ["PaymentStatus"] = "Ödeme durumu",
        ["OrderStatus"] = "Sipariş durumu",
        ["RequestType"] = "Talep türü",
        ["RequestStatus"] = "Talep durumu",
    }.ToFrozenDictionary();

    /// <summary>The labels, by the property's name.</summary>
    public static IReadOnlyDictionary<string, string> Labels => _labels;

    /// <summary>The visible name of a property that carries no display name; null when the catalog has none.</summary>
    public static string? LabelOf(string propertyName)
    {
        ArgumentNullException.ThrowIfNull(propertyName);
        return _labels.TryGetValue(propertyName, out string? label) ? label : null;
    }
}
