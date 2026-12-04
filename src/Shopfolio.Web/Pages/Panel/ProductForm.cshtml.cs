using System.Collections.Frozen;

using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Filters;
using Microsoft.AspNetCore.Mvc.RazorPages;

using Shopfolio.Infrastructure;
using Shopfolio.Infrastructure.Binding;
using Shopfolio.Infrastructure.Errors;
using Shopfolio.Infrastructure.Forms;
using Shopfolio.Infrastructure.Lists;
using Shopfolio.Infrastructure.Operations;
using Shopfolio.Infrastructure.Security;
using Shopfolio.Infrastructure.Validation;
using Shopfolio.Modules.AfterSales.Contracts;
using Shopfolio.Modules.Catalog.Contracts;
using Shopfolio.Modules.Catalog.Contracts.Categories;
using Shopfolio.Modules.Catalog.Contracts.Pricing;
using Shopfolio.Modules.Ordering.Contracts;
using Shopfolio.Modules.Settings.Contracts;
using Shopfolio.Pages.Components;
using Shopfolio.Pages.Frame;

namespace Shopfolio.Pages.Panel;

/// <summary>The form of UC-115's product branch (07 5.1.5): the target publish status, written absolutely. It carries no version (K-1189 (1)).</summary>
public sealed class ChangeProductPublishStatusInput : IFormInput
{
    public PublishStatus? PublishStatus { get; set; }
}

/// <summary>The form of UC-115's variant branch (07 5.1.5): the variant's internal key and the target publish status. It carries no version (K-1189 (1)).</summary>
public sealed class ChangeVariantPublishStatusInput : IFormInput
{
    public Guid VariantId { get; set; }

    public PublishStatus? PublishStatus { get; set; }
}

/// <summary>The form of UC-116's product branch (07 5.1.5): the confirmation mark; without it the answer is the confirmation state and nothing is written.</summary>
public sealed class DeleteProductInput : IFormInput
{
    [SpecAssignedName]
    public bool Confirmed { get; set; }
}

/// <summary>The form of UC-116's variant branch (07 5.1.5): the variant's internal key and the confirmation mark.</summary>
public sealed class DeleteVariantInput : IFormInput
{
    public Guid VariantId { get; set; }

    [SpecAssignedName]
    public bool Confirmed { get; set; }
}

/// <summary>
/// One variant row of the form (04 9.5.5): the values the table shows, the badge, the stock's shown value, the reserved units and the orders that hold them - each a link to its
/// order (UC-92; 02 3.6.7; K-653).
/// </summary>
public sealed record ProductVariantView(
    Guid Id, string Label, string StockCode, string Price, int? StockQuantity, int ReservedQuantity, Badge Badge, PublishStatus PublishStatus, IReadOnlyList<ReservationHolder> Holders);

/// <summary>One publish move button of the side column (04 9.5.10, 9.5.22): the target status and the button's name.</summary>
public sealed record PublishMoveView(PublishStatus Target, string Label);

/// <summary>
/// E-33, the product form (T525; 04 9.5; 07 UC-88, UC-115, UC-116): the new product's empty form at <c>/panel/urunler/yeni</c> and the existing product's form at <c>/panel/urunler/{iç anahtar}</c>
/// - one model behind two addresses (K-1175 (7)). The existing form carries the record's <c>Version</c>, each variant's shown stock value and reserved units and the publish gate's unmet
/// conditions (K-653); the figures are the server's (07 8.1.4). The publish moves and the permanent deletions are their own forms on the side column and the variant rows and carry no version
/// (K-1189 (1)): the handler reads the record's current version in the same transaction. Each operation is one transaction of the catalog module's write method (09 9.1).
/// </summary>
[HandlerBodyClass("SaveProduct", RequestBodyClass.LongText)]
[HandlerBodyClass("UploadImage", RequestBodyClass.ImageUpload)]
internal sealed class ProductFormModel : PageModel, IReadsOnForgeryRefusal
{
    public const string NewTitle = "Yeni ürün";

    public const string DeleteLabel = "Kalıcı olarak sil";

    public const string PreviewLabel = "Önizle";

    public const string ViewOnSiteLabel = "Sitede gör";

    /// <summary>K-799: the gate refusal; the conditions are named in place of <c>{eksik koşullar}</c>.</summary>
    public static string GateRefusal(string conditions) => $"Ürün yayına alınamadı: {conditions}.";

    /// <summary>K-799: the refusal of the last Published variant of a published product, with its way out.</summary>
    public const string LastPublishedVariantText = "Bu, yayındaki ürünün yayında kalan son varyantı. Önce ürünü taslağa ya da arşive alın.";

    /// <summary>07 UC-115: a variant whose price is zero is not published under a published product (02 3.7.3).</summary>
    public const string ZeroPriceVariantText = "Varyant yayına alınamadı: yayındaki üründe fiyatı sıfır olan varyant yayına alınamaz. Önce fiyatı girin.";

    public const string GateHeading = "Yayın için eksik";

    /// <summary>T609 Y2 (K-1654): said above the moves while the form shows unsaved entries; the move saves them first. The text is the one rule's (<see cref="PublishMoveButton"/>; K-1658).</summary>
    public const string UnsavedEntriesText = PublishMoveButton.UnsavedEntriesText;

    /// <summary>07 5.2.3: the upload target of the gallery.</summary>
    public const string GalleryTarget = "Images";

    /// <summary>07 5.2.3: the member the upload's one image file is sent as (<c>ImageFile</c>), read through the upload component.</summary>
    public const string ImageFileName = "Input.ImageFile";

    /// <summary>The refusal of an image whose pixel size is over the decoder's ceiling (07 UC-117; 05 6.6.1).</summary>
    public const string PixelLimitText = "Görselin boyutları çok büyük; daha küçük bir görsel yükleyin.";

    /// <summary>The refusal of a request that names no image file or no image field of the form (07 UC-117).</summary>
    public const string NoImageText = "Yüklenecek görseli seçin.";

    private readonly IPanelProductForm _form;
    private readonly IProductTransitions _transitions;
    private readonly IProductRemoval _removal;
    private readonly ICatalogModule _catalog;
    private readonly ISettingsModule _settings;
    private readonly ITransactionRunner _transactions;
    private readonly RejectionLog _rejections;
    private readonly IOrderingModule _ordering;
    private readonly ICountryList _countries;

    // True once a handler ran: the validation filter's 422 runs none (OnPageHandlerExecutionAsync).
    private bool _ran;

    // The handler's context, kept for the forgery refusal's read (D-1843), and whether that read found the record.
    private PageHandlerExecutingContext? _executing;
    private bool _refusalFound = true;

    public ProductFormModel(
        IPanelProductForm form,
        IProductTransitions transitions,
        IProductRemoval removal,
        ICatalogModule catalog,
        ISettingsModule settings,
        ITransactionRunner transactions,
        RejectionLog rejections,
        IOrderingModule ordering,
        ICountryList countries)
    {
        ArgumentNullException.ThrowIfNull(form);
        ArgumentNullException.ThrowIfNull(transitions);
        ArgumentNullException.ThrowIfNull(removal);
        ArgumentNullException.ThrowIfNull(catalog);
        ArgumentNullException.ThrowIfNull(settings);
        _settings = settings;
        ArgumentNullException.ThrowIfNull(transactions);
        ArgumentNullException.ThrowIfNull(rejections);
        ArgumentNullException.ThrowIfNull(ordering);
        _ordering = ordering;
        ArgumentNullException.ThrowIfNull(countries);
        _countries = countries;
        _form = form;
        _transitions = transitions;
        _removal = removal;
        _catalog = catalog;
        _transactions = transactions;
        _rejections = rejections;
    }

    /// <summary>The record the form shows; null on the new product's form.</summary>
    public PanelProductRecord? Record { get; private set; }

    /// <summary>
    /// The form's entries: the record's values when the form opens (07 UC-88), the sent values when it is shown again (UC-114 422, UC-117) - with the record's <c>Version</c> as the form
    /// was opened and, after an upload, the new image in its field (K-1171 (5)).
    /// </summary>
    public SaveProductInput Form { get; private set; } = new();

    /// <summary>The field message of a refused upload (07 UC-117; 04 2.12.8.3), keyed by the upload's target; null otherwise.</summary>
    public MessageView? UploadRefusal { get; private set; }

    /// <summary>The field the refused upload named (<see cref="SaveProductInput.ImageTarget"/>); null otherwise.</summary>
    public string? UploadRefusalTarget { get; private set; }

    public IReadOnlyList<ProductVariantView> Variants { get; private set; } = [];

    /// <summary>The gate's unmet conditions by their screen names (04 9.5.10); empty when the gate is open or on the new form.</summary>
    public IReadOnlyList<string> UnmetConditions { get; private set; } = [];

    public IReadOnlyList<PublishMoveView> ProductMoves { get; private set; } = [];

    /// <summary>
    /// T609 Y2 (K-1654): the form shows entries the record does not hold yet - an upload's answer or a refused save drew them. The side column's product moves are then
    /// buttons of the save form, and so are the variant rows' (T610 Y2-kalan; K-1658): the move saves the entries first, so an uploaded image is never lost to a move made without "Kaydet".
    /// </summary>
    public bool HasUnsavedEntries { get; private set; }

    /// <summary>The side column's move to <paramref name="move"/> (K-1654): with unsaved entries a button of the save form, else its own form (UC-115's product branch).</summary>
    public PublishMoveButton ProductMoveButton(PublishMoveView move)
    {
        ArgumentNullException.ThrowIfNull(move);
        return new(move.Label, move.Target, FormPath + "?handler=ChangeProductPublishStatus", SaveFormId, FormPath + "?handler=SaveProduct", HasUnsavedEntries, "product-form__move", []);
    }

    /// <summary>
    /// T610 Y2-kalan (K-1658; DEMO_E2E_F6_3 step 15): a variant row's move - the same rule as the side column's. With unsaved entries the button of the save form names the variant in the save
    /// handler's query (<c>variantId</c>; a button sends one name and value, the status); else its own form (UC-115's variant branch).
    /// </summary>
    public PublishMoveButton VariantMoveButton(Guid variantId, PublishMoveView move)
    {
        ArgumentNullException.ThrowIfNull(move);
        string key = variantId.ToString("D");
        return new(
            move.Label,
            move.Target,
            FormPath + "?handler=ChangeVariantPublishStatus",
            SaveFormId,
            FormPath + "?handler=SaveProduct&variantId=" + key,
            HasUnsavedEntries,
            "product-form__move",
            [new("Input.VariantId", key)]);
    }

    /// <summary>The id of the save form (UC-114) the moves belong to while entries are unsaved.</summary>
    public const string SaveFormId = "product-save";

    /// <summary>The in-place message of a refused publish move or deletion (K-799); null otherwise.</summary>
    public MessageView? Refusal { get; private set; }

    /// <summary>The short-lived success (04 2.3.1.4; T609 P2-10): "Kaydedildi" after the save and the publish moves, <see cref="ImageUploadedText"/> after an upload; null otherwise.</summary>
    public MessageView? Notice { get; private set; }

    /// <summary>The success of an image upload (UC-117; 04 2.12.1.5): the upload answers in place with the form, so its success is told there.</summary>
    public const string ImageUploadedText = "Görsel yüklendi";

    /// <summary>The confirmation state of a deletion (04 9.5.15); null when none waits.</summary>
    public ConfirmView? Confirmation { get; private set; }

    /// <summary>The address the form posts to: its own (07 UC-114…UC-116).</summary>
    public string FormPath { get; private set; } = NewPath;

    /// <summary>The list's address the form returns to (07 2.6.8): the local <c>returnUrl</c>, else the list.</summary>
    public string ReturnPath { get; private set; } = PanelFramePaths.Products;

    public string Title => Record?.Name is { Length: > 0 } name ? name : NewTitle;

    public const string NewPath = PanelFramePaths.Products + "/yeni";

    public static string PathOf(Guid productId) => $"{PanelFramePaths.Products}/{productId:D}";

    /// <summary>The order detail's address (07 UC-92: <c>/panel/siparisler/{iç anahtar}</c>) a reserving order links to (04 3.4.19).</summary>
    public static string OrderPathOf(Guid orderId) => $"{PanelFramePaths.Orders}/{orderId:D}";

    /// <summary>
    /// A form whose fields break their rules is answered 422 by the validation filter without the handler (09 3.4 item 3): the form it shows again needs the record as it stands and the sent
    /// entries (07 2.7.1).
    /// </summary>
    public override async Task OnPageHandlerExecutionAsync(PageHandlerExecutingContext context, PageHandlerExecutionDelegate next)
    {
        ArgumentNullException.ThrowIfNull(context);
        ArgumentNullException.ThrowIfNull(next);
        _executing = context;
        PageHandlerExecutedContext executed = await next();
        if (executed.Exception is null && executed.Result is PageResult { StatusCode: FormResults.ForgeryRefusedStatus } && !_refusalFound)
        {
            // D-1843: the forgery check's 400 for a record that is gone is the one 404, as the 422 below.
            executed.Result = NotFound();
            return;
        }

        // K-800: a record that is gone is 404 before its fields' 422 (07 UC-114), as the handler would have answered.
        if (!_ran && executed.Exception is null && executed.Result is PageResult { StatusCode: StatusCodes.Status422UnprocessableEntity } && !await LoadSentFormAsync(context))
        {
            executed.Result = NotFound();
            return;
        }

        if (executed.Exception is null && executed.Result is PageResult)
        {
            await LoadChoicesAsync(HttpContext.RequestAborted);
        }
    }

    /// <summary>
    /// D-1843 (07 2.5.4; 04 2.7.3.1): the forgery check's 400 shows the record as it stands and the sent entries - the read the 422 makes, from the route's key; no query value, nothing
    /// written. The page's lists are read by <see cref="OnPageHandlerExecutionAsync"/> for every shown page.
    /// </summary>
    async Task IReadsOnForgeryRefusal.ReadAfterForgeryRefusalAsync(CancellationToken ct)
    {
        _refusalFound = _ran || (_executing is not { } context || await LoadSentFormAsync(context));
    }

    // The record of the route's key (none for a new product) and the sent entries; false when the key names no record.
    private async Task<bool> LoadSentFormAsync(PageHandlerExecutingContext context)
    {
        if (context.HandlerArguments.TryGetValue("id", out object? key) && key is Guid productId && !await LoadAsync(productId, HttpContext.RequestAborted))
        {
            return false;
        }

        Form = context.HandlerArguments.Values.OfType<SaveProductInput>().FirstOrDefault() ?? Form;
        return true;
    }

    /// <summary>The category tree the form's categories are chosen from, in E-34's order (04 9.5.3; K-805).</summary>
    public IReadOnlyList<CategoryNode> CategoryTree { get; private set; } = [];

    /// <summary>The closed country list of the place of origin (04 9.5.6; K-1023).</summary>
    public IReadOnlyList<CountryInfo> Countries { get; private set; } = [];

    /// <summary>
    /// The discount as the server computed it (04 9.5.8; 02 3.9.3): the state and, for each variant, its price, the reference price and the discounted price - read only; null when the product has
    /// no discount or is new. The page computes no amount.
    /// </summary>
    public DiscountView? DiscountView { get; private set; }

    /// <summary>The digital file's update sentence (04 9.5.9; 02 3.12.7, 3.12.8).</summary>
    public const string FileUpdateText = "Dosyayı güncellerseniz daha önce satın alanlar da yeni hâli indirir; her indirme haktan düşer.";

    /// <summary>The name a variant row's option select is labelled with while its option has no name yet (T606 D-1; WCAG 4.1.2). The server writes the label with it; the script reads it from the form's <c>data-unnamed-option</c>, so the two never differ.</summary>
    public const string UnnamedOptionLabel = "Seçenek";

    /// <summary>The label of an option's select in a variant row: the option's name, or <see cref="UnnamedOptionLabel"/> while the name is blank.</summary>
    public static string OptionLabel(string? optionName) => string.IsNullOrWhiteSpace(optionName) ? UnnamedOptionLabel : optionName.Trim();

    /// <summary>The hook of the chunked upload script on the digital file inputs (T548; 09 16.2 item 6).</summary>
    public const string DigitalFileUploadHook = "digital-file-upload";

    /// <summary>The sentence of the delivery and withdrawal section (04 9.5.7; 02 3.23.1; 03 8.1.4).</summary>
    public const string NewOrdersOnlyText = "Bu alanlardaki değişiklik yalnız yeni siparişlere işler.";

    /// <summary>U7, the reminder beside the measurement unit field on every product form (04 9.5.6; K-798 (7), K-573; 12 12.13).</summary>
    public const string MeasurementUnitReminderText = "Ürünü kilo, litre ya da metre gibi bir ölçüyle satıyorsanız bu alanı doldurmanız yasal yükümlülüktür; alan boşsa birim fiyat gösterilmez.";

    /// <summary>The line beside the measurement unit field that says a changed unit reads the variants' existing net quantities in the new unit (04 7.2.4.13; K-1020).</summary>
    public const string MeasurementUnitChangeText = "Birimi değiştirirseniz varyantlarda kayıtlı net miktarlar yeni birimle okunur.";

    // The page's lists for a shown form: read once the handler chose to show the page.
    private async Task LoadChoicesAsync(CancellationToken ct)
    {
        CategoryTree = await _catalog.GetCategoryTreeAsync(ct);
        Countries = await _countries.ListAsync(ct);
        DiscountView = Record is { Discount: not null } record ? await _catalog.GetDiscountAsync(record.Id, ct) : null;
    }

    /// <summary>The number of category rows marked as the main category (04 7.2.4.3): a product has one, so more than one is refused (K-1635; D-1400).</summary>
    public static int PrimaryCategoryCount(SaveProductInput input)
    {
        ArgumentNullException.ThrowIfNull(input);
        return input.Categories.Count(c => c is not null && c.IsPrimaryCategory);
    }

    /// <summary>
    /// The blank new entries are not read (07 5.1.5; K-1189 (2)): an unticked category, a new option or value left empty, a new variant row left empty while another row stands, and a discount
    /// whose three fields are empty.
    /// </summary>
    public static void OmitBlankEntries(SaveProductInput input)
    {
        ArgumentNullException.ThrowIfNull(input);
        // The category boxes are keyed (Input.Categories.Index): an unticked box binds no row or a row without its key.
        input.Categories = [.. input.Categories.Where(c => c is not null && c.CategoryId != Guid.Empty)];
        OmitBlankOptions(input);
        List<SaveProductVariantRow> filled = [.. input.Variants.Where(v => v is not null && !IsBlank(v))];
        input.Variants = filled.Count > 0 ? filled : [.. input.Variants.Take(1)];
        if (input.Discount is { Percentage: null, StartDate: null, EndDate: null })
        {
            input.Discount = null;
        }
    }

    /// <summary>
    /// The blank new option rows and value rows are left out of the form (07 5.1.5; K-1189 (2)); the pending keys of the variants follow the rows' new places (T606 P1-3). A form drawn again (the
    /// image upload) takes this too, so it does not gain a blank row each time.
    /// </summary>
    public static void OmitBlankOptions(SaveProductInput input)
    {
        ArgumentNullException.ThrowIfNull(input);
        // A variant names a value typed on the form by its place (PendingOptionValueKey); the places move when the blank rows are left out, so the keys are renumbered with them (T606 P1-3).
        Dictionary<Guid, Guid> renumbered = [];
        int keptOption = 0;
        for (int o = 0; o < input.Options.Count; o++)
        {
            SaveProductOptionRow? option = input.Options[o];
            if (option is null)
            {
                continue;
            }

            int keptValue = 0;
            bool keptRow = option.OptionId is not null || !string.IsNullOrWhiteSpace(option.Name) || option.Values.Any(v => v is not null && (v.OptionValueId is not null || !string.IsNullOrWhiteSpace(v.Value)));
            for (int v = 0; v < option.Values.Count; v++)
            {
                SaveProductOptionValueRow? value = option.Values[v];
                if (value is not null && (value.OptionValueId is not null || !string.IsNullOrWhiteSpace(value.Value)))
                {
                    renumbered[PendingOptionValueKey.For(o, v)] = PendingOptionValueKey.For(keptOption, keptValue);
                    keptValue++;
                }
            }

            if (keptRow)
            {
                keptOption++;
            }
        }

        foreach (SaveProductVariantRow variant in input.Variants.Where(v => v is not null))
        {
            variant.FirstOptionValueId = variant.FirstOptionValueId is { } first && renumbered.TryGetValue(first, out Guid movedFirst) ? movedFirst : variant.FirstOptionValueId;
            variant.SecondOptionValueId = variant.SecondOptionValueId is { } second && renumbered.TryGetValue(second, out Guid movedSecond) ? movedSecond : variant.SecondOptionValueId;
        }

        input.Options = [.. input.Options.Where(o => o is not null)];
        foreach (SaveProductOptionRow option in input.Options)
        {
            option.Values = [.. option.Values.Where(v => v is not null && (v.OptionValueId is not null || !string.IsNullOrWhiteSpace(v.Value)))];
        }

        input.Options = [.. input.Options.Where(o => o.OptionId is not null || !string.IsNullOrWhiteSpace(o.Name) || o.Values.Count > 0)];
    }

    private static bool IsBlank(SaveProductVariantRow row) =>
        row.VariantId is null && string.IsNullOrWhiteSpace(row.SKU) && row.Price is null && row.NetQuantity is null && row.StockQuantity is null && row.ImageId is null
        && row.DigitalFileId is null && row.FirstOptionValueId is null && row.SecondOptionValueId is null;

    /// <summary>The state of the discount as its line says it (04 9.5.8; 03 1.10.1).</summary>
    public static string DiscountStateText(DiscountState state) => state switch
    {
        DiscountState.NotStarted => "İndirim henüz başlamadı.",
        DiscountState.Running => "İndirim sürüyor.",
        DiscountState.Ended => "İndirim bitti.",
        _ => throw new ArgumentOutOfRangeException(nameof(state), state, "Unknown discount state."),
    };

    /// <summary>The unit's name on the form (04 9.5.6, 9.5.5: the net quantity's column carries it, "Net miktar (gram)").</summary>
    public static string UnitName(MeasurementUnit unit) => unit switch
    {
        MeasurementUnit.Kilogram => "kilogram",
        MeasurementUnit.Gram => "gram",
        MeasurementUnit.Litre => "litre",
        MeasurementUnit.Millilitre => "mililitre",
        MeasurementUnit.Metre => "metre",
        MeasurementUnit.Centimetre => "santimetre",
        MeasurementUnit.SquareMetre => "metrekare",
        MeasurementUnit.CubicMetre => "metreküp",
        MeasurementUnit.Piece => "adet",
        _ => throw new ArgumentOutOfRangeException(nameof(unit), unit, "Unknown measurement unit."),
    };

    /// <summary>The discount's three fields (04 9.5.8; OB-16): the rate and the two dates.</summary>
    public IReadOnlyList<FieldView> DiscountFields()
    {
        FormErrorSummary summary = FormErrorSummary.From(ModelState);
        static string? Day(DateOnly? value) => value?.ToString("yyyy-MM-dd", System.Globalization.CultureInfo.InvariantCulture);
        SaveProductDiscountRow? discount = Form.Discount;
        FieldView[] fields =
        [
            Fields.Number("Input.Discount.Percentage", "İndirim (%)", FieldRequirement.Optional, discount?.Percentage is { } rate ? RequestFormat.FormatDecimal(rate) : null),
            Fields.Date("Input.Discount.StartDate", "Başlangıç", FieldRequirement.Optional, Day(discount?.StartDate)),
            Fields.Date("Input.Discount.EndDate", "Bitiş", FieldRequirement.Optional, Day(discount?.EndDate)),
        ];
        return Fields.BindAll(fields, summary);
    }

    /// <summary>
    /// The option values a variant row chooses from (04 9.5.5): the values of the option at <paramref name="optionIndex"/> - a saved value by its key, a value typed on this form and not yet
    /// saved by its place on the form (<see cref="PendingOptionValueKey"/>; T606 P1-3), so a new product's options and variants are saved in one go.
    /// </summary>
    public IReadOnlyList<FieldOption> OptionValueChoices(int optionIndex)
    {
        if (optionIndex >= Form.Options.Count)
        {
            return [];
        }

        IList<SaveProductOptionValueRow> values = Form.Options[optionIndex].Values;
        List<FieldOption> choices = [];
        for (int v = 0; v < values.Count; v++)
        {
            SaveProductOptionValueRow value = values[v];
            if (value.OptionValueId is { } key)
            {
                choices.Add(new FieldOption(key.ToString("D"), value.Value ?? string.Empty));
            }
            else if (!string.IsNullOrWhiteSpace(value.Value))
            {
                choices.Add(new FieldOption(PendingOptionValueKey.For(optionIndex, v).ToString("D"), value.Value.Trim()));
            }
        }

        return choices;
    }

    /// <summary>
    /// True when the last save met a changed record - its version, or a variant's shown stock (07 2.4.5; K-800): the save control is the conflict's message, "Güncel hâli aç" and
    /// "Yine de kaydet" (<see cref="ConflictControls.RecordSaveControl"/>).
    /// </summary>
    public bool IsConflicted { get; private set; }

    /// <summary>UC-88: the form. The new product's form is empty; an existing one's key that is no product is 404.</summary>
    public async Task<IActionResult> OnGetAsync(Guid? id, string? returnUrl, CancellationToken ct)
    {
        ReturnPath = ListReturn.Target(returnUrl, PanelFramePaths.Products);
        if (id is null)
        {
            // The new product's VAT rate starts from the firm's default (P-10; 02 3.6.2); the rest is empty.
            Form = new SaveProductInput { VatRate = (await _settings.GetProductDefaultsAsync(ct)).DefaultVatRate, Variants = [new SaveProductVariantRow()] };
            return Page();
        }

        // T609 (P2-10; DEMO_E2E_F6_2 step 55): the save and the publish moves (the archive among them) come back with "Kaydedildi" (07 6.3.1: UC-114, UC-115 -> UC-88).
        Notice = Shopfolio.Infrastructure.Notices.NoticeParameter.Read(Request, Shopfolio.Infrastructure.Notices.NoticeKind.ShortLived) is { } code
            && Shopfolio.Infrastructure.Notices.NoticeTexts.TryShortLived(code, out string? text)
            ? Messages.ShortLivedSuccess(text)
            : null;
        return await LoadAsync(id.Value, ct) ? Page() : NotFound();
    }

    /// <summary>
    /// UC-117: the image is uploaded before the form is saved. Nothing of the record is written and its version stays: the answer is 200 with the form's sent entries and the new image's id in the
    /// target field (K-1171 (5)). 422 at the target field: the content is no image of P-22 or cannot be decoded, it is over P-23 or the pixel ceiling (the module's refusal), the gallery would pass
    /// P-24, or the variant's single image field is already filled. 404 when the form's record is gone. The body's ceiling (P-23 + 1 MB, 413) is the request limit's (<see cref="HandlerBodyClassAttribute"/>).
    /// </summary>
    public async Task<IActionResult> OnPostUploadImageAsync(Guid? id, SaveProductInput input, string? returnUrl, CancellationToken ct)
    {
        ArgumentNullException.ThrowIfNull(input);
        _ran = true;
        ReturnPath = ListReturn.Target(returnUrl, PanelFramePaths.Products);
        if (id is { } productId && !await LoadAsync(productId, ct))
        {
            return NotFound();
        }

        OmitBlankOptions(input);
        Form = input;
        HasUnsavedEntries = true;
        int? variantRow = VariantRowOf(input.ImageTarget, input.Variants.Count);
        bool gallery = string.Equals(input.ImageTarget, GalleryTarget, StringComparison.Ordinal);
        if (id is not null)
        {
            // An existing product's form draws one blank row for a new variant itself; the blank row the sent form carried is not kept, or the drawn-again form gains a blank row each time (T606 P1-3).
            while (input.Variants.Count > 0 && input.Variants[input.Variants.Count - 1] is { } last && IsBlank(last) && variantRow != input.Variants.Count - 1)
            {
                input.Variants.RemoveAt(input.Variants.Count - 1);
            }
        }

        byte[]? content = await UploadRequests.ReadFileAsync(Request, ImageFileName, ct);
        if (content is null || (!gallery && variantRow is null))
        {
            return RefuseUpload(input.ImageTarget, ErrorCode.InvalidImage, NoImageText);
        }

        // The count rules first, so a refused upload leaves no unlinked image behind: the gallery as the form holds it (P-24), and the variant's one image (07 5.2.3).
        if (gallery && input.Images.Count >= ProductConstants.ImagesPerProductMax)
        {
            return RefuseUpload(input.ImageTarget, ErrorCode.ImageLimitExceeded, UploadChecks.CountMessage(UploadSurface.ProductGallery));
        }

        if (variantRow is { } row && input.Variants[row].ImageId is not null)
        {
            return RefuseUpload(input.ImageTarget, ErrorCode.ImageLimitExceeded, UploadChecks.CountMessage(UploadSurface.Logo));
        }

        // The unlinked image row and its derivative job are one transaction the module joins (05 7.7.2); the record is not touched.
        ImageUploadResult result = await _transactions.RunAsync(inner => _catalog.UploadImageAsync(content, inner), ct);
        if (result.IsRejected || result.ImageId is not { } imageId)
        {
            return RefuseUpload(input.ImageTarget, ErrorCode.InvalidImage, UploadRefusalText(result));
        }

        if (gallery)
        {
            input.Images.Add(new SaveProductImageRow
            {
                ImageId = imageId,
                SortOrder = input.Images.Count == 0 ? 1 : input.Images.Max(i => i.SortOrder) + 1,
                IsMain = input.Images.Count == 0,
            });
        }
        else if (variantRow is { } variantTarget)
        {
            input.Variants[variantTarget].ImageId = imageId;
        }

        // The form is drawn from Form, not from the posted model state: the new image's id reaches its hidden field.
        ModelState.Clear();
        Notice = Messages.ShortLivedSuccess(ImageUploadedText);
        return Page();
    }

    /// <summary>
    /// UC-114: the whole form in one transaction through the module's one writer (<see cref="ICatalogModule.SaveProductAsync"/>); the amounts are the module's rules, the page computes none.
    /// The order of the refusals is the module's (K-800): 404, the fields' 422 at their fields, 409 (the version or a variant's shown stock; "Yine de kaydet"), the reserved quantity's 422.
    /// Saved: 303 to the product's form.
    /// </summary>
    public async Task<IActionResult> OnPostSaveProductAsync(Guid? id, SaveProductInput input, string? returnUrl, Guid? variantId, CancellationToken ct)
    {
        ArgumentNullException.ThrowIfNull(input);
        _ran = true;
        ReturnPath = ListReturn.Target(returnUrl, PanelFramePaths.Products);
        OmitBlankEntries(input);

        // The product has one main category (02 3.4.4; 04 7.2.4.3): more than one box marked "Ana kategori" is the categories field's 422, never "the first one wins" (K-1635; D-1400). The module's
        // command carries the one id, so the page is where the count is known; nothing is written.
        if (PrimaryCategoryCount(input) > 1)
        {
            if (id is { } checkedId && !await LoadAsync(checkedId, ct))
            {
                return NotFound();
            }

            Form = input;
            HasUnsavedEntries = true;
            _rejections.Rejected(ErrorCode.InvalidListValue);
            ModelState.AddModelError("Input.Categories", ProductSaveRefusals.OnePrimaryCategoryText);
            return FormResults.Redisplay(this);
        }

        List<ProductSaveVariant> variants = [];
        foreach (SaveProductVariantRow row in input.Variants)
        {
            // The shown stock is read as text (07 2.4.3): a value that is no shown number is no match (D-129) - the module answers it with the shown value's 409 in its place of the order.
            bool readable = ShownValue.TryReadNumber(row.OriginalStockQuantity, out int? shown);
            bool existing = row.VariantId is not null;
            variants.Add(new ProductSaveVariant(
                row.VariantId,
                row.FirstOptionValueId,
                row.SecondOptionValueId,
                row.SKU,
                row.Price,
                row.NetQuantity,
                row.StockQuantity,
                existing ? shown : row.StockQuantity,
                row.ImageId,
                row.DigitalFileId,
                existing && !readable));
        }

        ProductSaveCommand command = new(
            id,
            id is null ? null : input.Version,
            input.ProductType,
            input.Name,
            input.Description,
            input.VatRate,
            input.OriginCountryId,
            input.MeasurementUnit,
            input.ShippingPeriod,
            input.FulfilmentPeriod,
            input.MaxQuantityPerOrder,
            input.WithdrawalExemptionReason,
            [.. input.Categories.Select(c => c.CategoryId)],
            input.Categories.FirstOrDefault(c => c.IsPrimaryCategory)?.CategoryId,
            [.. input.Options.Select(o => new ProductSaveOption(o.OptionId, o.Name, [.. o.Values.Select(v => new ProductSaveOptionValue(v.OptionValueId, v.Value))]))],
            variants,
            [.. input.Images.OrderBy(i => i.SortOrder).Select(i => new GalleryEntry(i.ImageId, i.AltText, i.IsMain))],
            input.DigitalFileId,
            input.Discount is null ? null : new ProductSaveDiscount(input.Discount.Percentage, input.Discount.StartDate, input.Discount.EndDate));

        ProductSaveResult result = await _transactions.RunAsync(inner => _catalog.SaveProductAsync(command, inner), ct);
        if (!result.IsRejected && result.ProductId is { } savedId)
        {
            // T609 Y2, T610 Y2-kalan (K-1654, K-1658): a move sent with the unsaved entries - the product's, or a variant's named in the query - runs after the save, in its own
            // transaction against the saved record - UC-115's path and answer (a variant of another product is 404); a refused move leaves the saved entries in place and says why.
            if (id is not null && input.PublishStatus is { } target && Enum.IsDefined(target))
            {
                PublishChangeResult change = await _transactions.RunAsync(inner => MoveAsync(savedId, variantId, target, inner), ct);
                return await PublishAnswerAsync(savedId, change, returnUrl, ct);
            }

            return FormResults.SeeOther(FormAddress(savedId, returnUrl), Shopfolio.Infrastructure.Notices.NoticeCode.Saved);
        }

        ErrorCode code = result.Code ?? throw new InvalidOperationException("A rejected product save carries its code.");
        if (code == ErrorCode.NotFound || (id is { } productId && !await LoadAsync(productId, ct)))
        {
            return NotFound();
        }

        PanelProductRecord? current = Record;
        Form = input;
        _rejections.Rejected(code);
        if (code is ErrorCode.RecordVersionConflict or ErrorCode.DisplayedValueConflict && current is not null)
        {
            // 07 2.4.5, 2.4.8: the typed entries stay; the form carries the record's current version and each variant's current stock as the shown value, so "Yine de kaydet" is a
            // save like any other - and a stock below the reserved quantity meanwhile is refused again.
            IsConflicted = true;
            input.Version = current.Version;
            foreach (SaveProductVariantRow row in input.Variants)
            {
                if (current.Variants.FirstOrDefault(v => v.Id == row.VariantId) is { } variant)
                {
                    row.OriginalStockQuantity = variant.StockQuantity?.ToString(System.Globalization.CultureInfo.InvariantCulture) ?? string.Empty;
                }
            }

            ModelState.Clear();
            return FormResults.Conflict(this);
        }

        HasUnsavedEntries = true;
        ProductSaveRefusals.AddTo(ModelState, result.FieldErrors, field => VariantName(input, field));
        return FormResults.Redisplay(this);
    }

    /// <summary>
    /// The field messages of the refused save whose key starts with <paramref name="prefix"/> (a variant row <c>Input.Variants[0].</c>, the gallery <c>Input.Images</c>, the lists of
    /// categories, options and the discount): the rows and lists are drawn by this page, not by the field partial, so their messages are drawn beside them (04 2.12.1.1).
    /// </summary>
    public IReadOnlyList<MessageView> RefusalsOf(string prefix, string fieldId) =>
    [
        .. ModelState
            .Where(entry => entry.Key.StartsWith(prefix, StringComparison.OrdinalIgnoreCase))
            .SelectMany(entry => entry.Value?.Errors.Select(error => error.ErrorMessage) ?? [])
            .Select(text => Messages.ForField(fieldId, text)),
    ];

    /// <summary>The name of the variant row a field belongs to (K-799 "{seçenek}"): the record's label of the row's variant, else its stock code, else the product's name.</summary>
    private string VariantName(SaveProductInput input, string field)
    {
        SaveProductVariantRow? row = ProductSaveRefusals.VariantRowOf(field) is { } n && n < input.Variants.Count ? input.Variants[n] : null;
        if (row?.VariantId is { } variantId && Variants.FirstOrDefault(v => v.Id == variantId) is { } view)
        {
            return view.Label;
        }

        return row?.SKU is { Length: > 0 } sku ? sku : input.Name ?? Title;
    }

    /// <summary>The row of a variant image target <c>Variants[n].ImageId</c> (07 5.2.3); null when the target is no variant row of the sent form.</summary>
    public static int? VariantRowOf(string? target, int variantCount)
    {
        const string Prefix = "Variants[";
        const string Suffix = "].ImageId";
        if (target is null || !target.StartsWith(Prefix, StringComparison.Ordinal) || !target.EndsWith(Suffix, StringComparison.Ordinal))
        {
            return null;
        }

        string index = target[Prefix.Length..^Suffix.Length];
        return index.Length is > 0 and <= 4 && index.All(char.IsAsciiDigit)
            && int.Parse(index, System.Globalization.CultureInfo.InvariantCulture) is var n && n < variantCount
            ? n
            : null;
    }

    /// <summary>The field message of the image module's refusal (04 2.12.8.3): the format and an undecodable file, the size, the pixel ceiling.</summary>
    public static string UploadRefusalText(ImageUploadResult result)
    {
        ArgumentNullException.ThrowIfNull(result);
        if (ReferenceEquals(result, ImageUploadResult.TooLarge))
        {
            return UploadChecks.SizeMessage(UploadSurface.ProductGallery);
        }

        return ReferenceEquals(result, ImageUploadResult.OverPixelLimit) ? PixelLimitText : UploadChecks.FormatMessage();
    }

    /// <summary>UC-115, the product branch: the target status is absolute - a record already in it is written nothing (07 2.5.1). The gate's refusal names the unmet conditions (422).</summary>
    public async Task<IActionResult> OnPostChangeProductPublishStatusAsync(Guid? id, ChangeProductPublishStatusInput input, string? returnUrl, CancellationToken ct)
    {
        ArgumentNullException.ThrowIfNull(input);
        _ran = true;
        if (id is not { } productId || input.PublishStatus is not { } target || !Enum.IsDefined(target))
        {
            return NotFound();
        }

        PublishChangeResult result = await _transactions.RunAsync(inner => MoveAsync(productId, null, target, inner), ct);
        return await PublishAnswerAsync(productId, result, returnUrl, ct);
    }

    /// <summary>UC-115, the variant branch: the variant must be the product's (404 otherwise); the last Published variant of a published product is kept (422).</summary>
    public async Task<IActionResult> OnPostChangeVariantPublishStatusAsync(Guid? id, ChangeVariantPublishStatusInput input, string? returnUrl, CancellationToken ct)
    {
        ArgumentNullException.ThrowIfNull(input);
        _ran = true;
        if (id is not { } productId || input.PublishStatus is not { } target || !Enum.IsDefined(target))
        {
            return NotFound();
        }

        PublishChangeResult result = await _transactions.RunAsync(inner => MoveAsync(productId, input.VariantId, target, inner), ct);
        return await PublishAnswerAsync(productId, result, returnUrl, ct);
    }

    // UC-115's one write for the three ways a move arrives (the side column's form, a variant row's form, a button of the save form after the save): the product's status, or the variant's when
    // one is named - a variant of another product reads no version and is 404.
    private Task<PublishChangeResult> MoveAsync(Guid productId, Guid? variantId, PublishStatus target, CancellationToken ct) =>
        variantId is { } variant
            ? AtCurrentVersionAsync(productId, variant, (version, t) => _transitions.ChangeVariantStatusAsync(variant, target, version, t), PublishChangeResult.NotFound, ct)
            : AtCurrentVersionAsync(productId, null, (version, t) => _transitions.ChangeProductStatusAsync(productId, target, version, t), PublishChangeResult.NotFound, ct);

    /// <summary>
    /// UC-116, the product branch: without the mark the answer is the confirmation state with the open order count (200, nothing written; K-655, K-797); with it the product is deleted and
    /// the answer is 303 to the local <c>returnUrl</c>, else the list.
    /// </summary>
    public async Task<IActionResult> OnPostDeleteProductAsync(Guid? id, DeleteProductInput input, string? returnUrl, CancellationToken ct)
    {
        ArgumentNullException.ThrowIfNull(input);
        _ran = true;
        if (id is not { } productId)
        {
            return NotFound();
        }

        if (!input.Confirmed)
        {
            RemovalImpact? impact = await _removal.GetProductImpactAsync(productId, ct);
            if (impact is null || !await LoadAsync(productId, ct) || Record is not { } loaded)
            {
                return NotFound();
            }

            Confirmation = DeletionConfirmation(loaded.Name, impact.OpenOrderCount, "DeleteProduct", [new("Input.Confirmed", "true")], returnUrl);
            return Page();
        }

        RemovalResult result = await _transactions.RunAsync(
            inner => AtCurrentVersionAsync(productId, null, (version, t) => _removal.DeleteProductAsync(productId, version, t), RemovalResult.NotFound, inner),
            ct);
        return result.IsDone ? FormResults.SeeOther(ListReturn.Target(returnUrl, PanelFramePaths.Products)) : NotFound();
    }

    /// <summary>
    /// UC-116, the variant branch: the confirmation state as with the product; the deletion of the last Published variant of a published product is 422 with K-799's message, and a done
    /// deletion is 303 to the product's form.
    /// </summary>
    public async Task<IActionResult> OnPostDeleteVariantAsync(Guid? id, DeleteVariantInput input, string? returnUrl, CancellationToken ct)
    {
        ArgumentNullException.ThrowIfNull(input);
        _ran = true;
        if (id is not { } productId || !await LoadAsync(productId, ct) || Record is not { } loaded || loaded.Variants.All(v => v.Id != input.VariantId))
        {
            return NotFound();
        }

        if (!input.Confirmed)
        {
            RemovalImpact? impact = await _removal.GetVariantImpactAsync(input.VariantId, ct);
            if (impact is null)
            {
                return NotFound();
            }

            if (impact.IsLastPublishedVariant)
            {
                return RefuseLastPublishedVariant();
            }

            string label = Variants.Single(v => v.Id == input.VariantId).Label;
            Confirmation = DeletionConfirmation(
                label,
                impact.OpenOrderCount,
                "DeleteVariant",
                [new("Input.VariantId", input.VariantId.ToString("D")), new("Input.Confirmed", "true")],
                returnUrl);
            return Page();
        }

        RemovalResult result = await _transactions.RunAsync(
            inner => AtCurrentVersionAsync(productId, input.VariantId, (version, t) => _removal.DeleteVariantAsync(input.VariantId, version, t), RemovalResult.NotFound, inner),
            ct);
        if (result.Code == ErrorCode.LastPublishedVariant)
        {
            await LoadAsync(productId, ct);
            return RefuseLastPublishedVariant();
        }

        return result.IsDone ? FormResults.SeeOther(FormAddress(productId, returnUrl)) : NotFound();
    }

    /// <summary>
    /// 04 7.2.4.12: the origin's requirement - required for a physical product (the module's <c>PhysicalProductWithoutOrigin</c>), optional for the other types. A form whose type is
    /// not chosen yet is read as the first type of the list, the physical one.
    /// </summary>
    public static FieldRequirement OriginRequirementOf(ProductType? type) =>
        (type ?? ProductType.Physical) == ProductType.Physical ? FieldRequirement.Required : FieldRequirement.Optional;

    /// <summary>The product's own fields of the form (04 9.5.2-9.5.4, 7.2.4): the entries of <see cref="Form"/>, each with its message after a refusal (04 2.3.2).</summary>
    public IReadOnlyList<FieldView> ProductFields()
    {
        FormErrorSummary summary = FormErrorSummary.From(ModelState);
        static string? Whole(int? value) => value?.ToString(System.Globalization.CultureInfo.InvariantCulture);
        List<FieldOption> types =
        [
            new(nameof(ProductType.Physical), ProductsModel.TypeOf(ProductType.Physical)),
            new(nameof(ProductType.Service), ProductsModel.TypeOf(ProductType.Service)),
            new(nameof(ProductType.Digital), ProductsModel.TypeOf(ProductType.Digital)),
        ];
        // The closed lists of 04 9.5.6 and 9.5.7: the country list (K-1023), the units (K-1019) and the Regulation's reasons (K-509). The country list is start data; the field stands when it is read.
        List<FieldOption> countries = [.. Countries.Select(c => new FieldOption(c.Id.ToString("D"), c.Name))];
        List<FieldOption> units = [.. Enum.GetValues<MeasurementUnit>().Select(u => new FieldOption(u.ToString(), UnitName(u)))];
        List<FieldOption> exemptions = [.. Enum.GetValues<WithdrawalExemptionReason>().Select(r => new FieldOption(r.ToString(), WithdrawalExemptionReasonNames.Of(r)))];
        List<FieldView> fields =
        [
            Fields.Text("Input.Name", "Ürün adı", FieldRequirement.Required, Form.Name, ProductConstants.ProductNameMaxLength),
            Fields.ClosedList("Input.ProductType", "Tip", FieldRequirement.Required, types, Form.ProductType?.ToString()),
            Fields.TextArea("Input.Description", "Açıklama", FieldRequirement.Optional, Form.Description),
            Fields.Number("Input.VatRate", "KDV oranı (%)", FieldRequirement.Required, Form.VatRate is { } vat ? RequestFormat.FormatDecimal(vat) : null),
        ];
        if (countries.Count > 0)
        {
            // 04 7.2.4.12 (T609 P2-15): required for a physical product, optional otherwise; the script changes the word when the type is chosen (product-form.js applyType).
            fields.Add(Fields.ClosedList("Input.OriginCountryId", "Üretim yeri", OriginRequirementOf(Form.ProductType), countries, Form.OriginCountryId?.ToString("D")));
        }

        fields.AddRange(
        [
            Fields.ClosedList("Input.MeasurementUnit", "Ölçü birimi", FieldRequirement.Optional, units, Form.MeasurementUnit?.ToString(), MeasurementUnitReminderText + " " + MeasurementUnitChangeText),
            Fields.Number("Input.ShippingPeriod", "Kargoya verme süresi (gün)", FieldRequirement.Optional, Whole(Form.ShippingPeriod)),
            Fields.Number("Input.FulfilmentPeriod", "İfa süresi (gün)", FieldRequirement.Optional, Whole(Form.FulfilmentPeriod)),
            Fields.Number("Input.MaxQuantityPerOrder", "Siparişte en çok adet", FieldRequirement.Optional, Whole(Form.MaxQuantityPerOrder)),
            Fields.ClosedList("Input.WithdrawalExemptionReason", "Cayma hakkı istisnası", FieldRequirement.Optional, exemptions, Form.WithdrawalExemptionReason?.ToString(), NewOrdersOnlyText),
        ]);
        return Fields.BindAll(fields, summary);
    }

    /// <summary>The element ids of a variant row's inputs by the member they carry; a member without an input of its own is reached through the row (<see cref="UploadFieldId"/>).</summary>
    private static readonly FrozenDictionary<string, string> VariantInputSuffixes = new Dictionary<string, string>(StringComparer.OrdinalIgnoreCase)
    {
        ["SKU"] = "sku",
        ["Price"] = "price",
        ["StockQuantity"] = "stock",
        ["NetQuantity"] = "net",
        ["FirstOptionValueId"] = "option-0",
        ["SecondOptionValueId"] = "option-1",
    }.ToFrozenDictionary(StringComparer.OrdinalIgnoreCase);

    /// <summary>
    /// The summary at the head of the product form (04 2.3.2): the wrong fields of the sent form, each linked to the element that carries it. The variant rows name their inputs by row and
    /// column (<c>product-variant-{n}-stock</c>), not by the framework's spelling of the member, so a variant member's link is mapped to the input's own id (the row when the member has no input).
    /// </summary>
    public FormErrorSummary ErrorSummary()
    {
        FormErrorSummary summary = FormErrorSummary.From(ModelState);
        const string prefix = "Input_Variants_"; // the framework's id of "Input.Variants[n].Member" is "Input_Variants_n__Member"
        static FormFieldError Mapped(FormFieldError error)
        {
            if (!error.FieldId.StartsWith(prefix, StringComparison.Ordinal) || error.FieldId.IndexOf("__", prefix.Length, StringComparison.Ordinal) is not (> 0 and var split))
            {
                return error;
            }

            string row = error.FieldId[prefix.Length..split];
            string name = error.FieldId[(split + 2)..];
            return error with { FieldId = VariantInputSuffixes.TryGetValue(name, out string? suffix) ? $"product-variant-{row}-{suffix}" : UploadFieldId($"Variants[{row}].ImageId") };
        }

        return new FormErrorSummary([.. summary.Fields.Select(Mapped)], summary.FormMessages);
    }

    /// <summary>The screen names of the gate's conditions (04 9.5.10): ad, ana kategori, tip, en az bir yayındaki varyant, yayındaki her varyantın dosyası, ifa süresi.</summary>
    public static string ConditionName(string condition) => condition switch
    {
        PublishCondition.Name => "ad",
        PublishCondition.MainCategory => "ana kategori",
        PublishCondition.ProductType => "tip",
        PublishCondition.PublishedVariant => "en az bir yayındaki varyant",
        PublishCondition.DigitalFile => "yayındaki her varyantın dosyası",
        PublishCondition.FulfilmentPeriod => "ifa süresi",
        _ => throw new ArgumentOutOfRangeException(nameof(condition), condition, "Not a publish gate condition."),
    };

    /// <summary>K-797's deletion sentence: "{ad} kalıcı olarak silinecek." and, with open orders, "Ona bağlı {n} açık sipariş donmuş bilgisiyle sürer."</summary>
    public static string DeletionSentence(string name, int openOrderCount)
    {
        ArgumentOutOfRangeException.ThrowIfNegative(openOrderCount);
        string sentence = $"{name} kalıcı olarak silinecek.";
        return openOrderCount > 0
            ? $"{sentence} Ona bağlı {openOrderCount.ToString(System.Globalization.CultureInfo.InvariantCulture)} açık sipariş donmuş bilgisiyle sürer."
            : sentence;
    }

    /// <summary>The side column's moves of a status (04 9.5.22): every status but the current one, in the order publish, draft, archive.</summary>
    public static IReadOnlyList<PublishMoveView> MovesOf(PublishStatus current) =>
        [.. Enum.GetValues<PublishStatus>().Where(s => s != current).Select(s => new PublishMoveView(s, MoveLabel(s)))];

    public static string MoveLabel(PublishStatus target) => target switch
    {
        PublishStatus.Published => "Yayına al",
        PublishStatus.Draft => "Taslağa al",
        PublishStatus.Archived => "Arşive al",
        _ => throw new ArgumentOutOfRangeException(nameof(target), target, "Not a publish status."),
    };

    // The publish moves and the deletions carry no version (K-1189 (1)): the record's current version is read in the operation's own transaction and handed to the module, which
    // compares it under its lock. A save that lands between the read and the lock moves the version on; the read is then repeated once, so the move applies to the current record.
    private async Task<T> AtCurrentVersionAsync<T>(Guid productId, Guid? variantId, Func<int, CancellationToken, Task<T>> write, T notFound, CancellationToken ct)
        where T : IOperationResult
    {
        for (int attempt = 0; attempt < 2; attempt++)
        {
            int? version = await _form.GetVersionAsync(productId, variantId, ct);
            if (version is null)
            {
                return notFound;
            }

            T result = await write(version.Value, ct);
            if (!IsVersionConflict(result))
            {
                return result;
            }
        }

        return notFound;
    }

    private static bool IsVersionConflict(IOperationResult result) => result switch
    {
        PublishChangeResult publish => publish.Code == ErrorCode.RecordVersionConflict,
        RemovalResult removal => removal.Code == ErrorCode.RecordVersionConflict,
        _ => false,
    };

    private async Task<IActionResult> PublishAnswerAsync(Guid productId, PublishChangeResult result, string? returnUrl, CancellationToken ct)
    {
        if (!result.IsRejected)
        {
            return FormResults.SeeOther(FormAddress(productId, returnUrl), Shopfolio.Infrastructure.Notices.NoticeCode.Saved);
        }

        ErrorCode code = result.Code ?? throw new InvalidOperationException("A rejected publish change carries its code.");
        if (code == ErrorCode.NotFound || !await LoadAsync(productId, ct))
        {
            return NotFound();
        }

        _rejections.Rejected(code);
        if (code == ErrorCode.LastPublishedVariant)
        {
            Refusal = Messages.InPlace(MessageMeaning.Error, LastPublishedVariantText, "product-publish-refused");
        }
        else if (ReferenceEquals(result, PublishChangeResult.ZeroPriceVariant))
        {
            Refusal = Messages.InPlace(MessageMeaning.Error, ZeroPriceVariantText, "product-publish-refused");
        }
        else
        {
            string conditions = string.Join(", ", result.UnmetConditions.Select(ConditionName));
            Refusal = Messages.InPlace(MessageMeaning.Error, GateRefusal(conditions), "product-publish-refused");
        }

        return FormResults.Redisplay(this);
    }

    private IActionResult RefuseLastPublishedVariant()
    {
        _rejections.Rejected(ErrorCode.LastPublishedVariant);
        Refusal = Messages.InPlace(MessageMeaning.Error, LastPublishedVariantText, "product-publish-refused");
        return FormResults.Redisplay(this);
    }

    private ConfirmView DeletionConfirmation(string name, int openOrderCount, string handler, IReadOnlyList<KeyValuePair<string, string>> fields, string? returnUrl) =>
        Confirmations.ForPermanentDeletion(DeletionSentence(name, openOrderCount), DeleteLabel, FormPath, handler, FormAddress((Record ?? throw new InvalidOperationException("The confirmation is drawn for a loaded record.")).Id, returnUrl), fields);

    private static string FormAddress(Guid productId, string? returnUrl)
    {
        string path = PathOf(productId);
        return returnUrl is { } back && Shopfolio.Infrastructure.Security.ReturnPath.IsLocalPath(back) ? ListReturn.LinkTo(path, back) : path;
    }

    private async Task<bool> LoadAsync(Guid productId, CancellationToken ct)
    {
        PanelProductRecord? record = await _form.GetAsync(productId, ct);
        if (record is null)
        {
            return false;
        }

        Record = record;
        FormPath = PathOf(productId);
        // The orders that hold the reserved units (02 3.6.7; K-653): asked of the ordering module, only for a variant that has reserved units.
        List<ProductVariantView> views = [];
        foreach (PanelVariantRow v in record.Variants)
        {
            IReadOnlyList<ReservationHolder> holders = v.ReservedQuantity > 0 ? await _ordering.ListReservationHoldersAsync(v.Id, ct) : [];
            views.Add(new ProductVariantView(
                v.Id,
                v.OptionValues.Count > 0 ? string.Join(" / ", v.OptionValues) : record.Name,
                v.StockCode,
                DisplayFormat.Amount(v.Price),
                v.StockQuantity,
                v.ReservedQuantity,
                StatusBadges.For(v.PublishStatus),
                v.PublishStatus,
                holders));
        }

        Variants = views;
        UnmetConditions = [.. record.UnmetGateConditions.Select(ConditionName)];
        ProductMoves = MovesOf(record.PublishStatus);
        Form = InputOf(record);
        return true;
    }

    /// <summary>
    /// The form's entries of a record as it stands (07 UC-88): its fields, categories, options, variants with their option values, files and the shown stock value, gallery, discount and
    /// <c>Version</c>. UC-114 writes the form whole, so every part the record holds is carried: a save that does not touch a part keeps it.
    /// </summary>
    public static SaveProductInput InputOf(PanelProductRecord record)
    {
        ArgumentNullException.ThrowIfNull(record);
        return new SaveProductInput
        {
            ProductType = record.ProductType,
            Name = record.Name,
            Description = record.Description,
            VatRate = record.VatRate,
            OriginCountryId = record.OriginCountryId,
            MeasurementUnit = record.MeasurementUnit,
            ShippingPeriod = record.ShippingPeriod,
            FulfilmentPeriod = record.FulfilmentPeriod,
            MaxQuantityPerOrder = record.MaxQuantityPerOrder,
            WithdrawalExemptionReason = record.WithdrawalExemptionReason,
            Variants =
            [
                .. record.Variants.Select(v => new SaveProductVariantRow
                {
                    VariantId = v.Id,
                    SKU = v.StockCode,
                    Price = v.Price,
                    NetQuantity = v.NetQuantity,
                    StockQuantity = v.StockQuantity,
                    OriginalStockQuantity = v.StockQuantity?.ToString(System.Globalization.CultureInfo.InvariantCulture) ?? string.Empty,
                    ImageId = v.ImageId,
                    FirstOptionValueId = v.FirstOptionValueId,
                    SecondOptionValueId = v.SecondOptionValueId,
                    DigitalFileId = v.DigitalFileId,
                }),
            ],
            Images = [.. record.Images.Select(i => new SaveProductImageRow { ImageId = i.ImageId, SortOrder = i.SortOrder, IsMain = i.IsMain, AltText = i.AltText })],
            Categories = [.. record.Categories.Select(c => new SaveProductCategoryRow { CategoryId = c.CategoryId, IsPrimaryCategory = c.IsPrimaryCategory })],
            Options =
            [
                .. record.Options.Select(o => new SaveProductOptionRow
                {
                    OptionId = o.OptionId,
                    Name = o.Name,
                    Values = [.. o.Values.Select(v => new SaveProductOptionValueRow { OptionValueId = v.OptionValueId, Value = v.Value })],
                }),
            ],
            Discount = record.Discount is { } discount
                ? new SaveProductDiscountRow { Percentage = discount.Percentage, StartDate = discount.StartDate, EndDate = discount.EndDate }
                : null,
            DigitalFileId = record.DigitalFileId,
            Version = record.Version,
        };
    }

    private IActionResult RefuseUpload(string? target, ErrorCode code, string text)
    {
        _rejections.Rejected(code);
        UploadRefusalTarget = target;
        UploadRefusal = Messages.ForField(UploadFieldId(target), text);
        return FormResults.Redisplay(this);
    }

    /// <summary>The element id of an upload target's field: <c>product-images</c> for the gallery, <c>product-variant-{n}-image</c> for a variant row.</summary>
    public static string UploadFieldId(string? target) =>
        VariantRowOf(target, int.MaxValue) is { } row
            ? $"product-variant-{row.ToString(System.Globalization.CultureInfo.InvariantCulture)}-image"
            : "product-images";
}
