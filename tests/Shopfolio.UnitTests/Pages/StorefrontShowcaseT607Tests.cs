using System.Text.RegularExpressions;

using Shopfolio.Infrastructure;
using Shopfolio.Infrastructure.Security;
using Shopfolio.Modules.AfterSales.Contracts;
using Shopfolio.Modules.Catalog.Contracts;
using Shopfolio.Modules.CorporateContent.Contracts;
using Shopfolio.Modules.Ordering.Documents;
using Shopfolio.Modules.Settings.Contracts;
using Shopfolio.Pages.Components;
using Shopfolio.Pages.Frame;
using Shopfolio.Pages.Storefront;
using Shopfolio.UnitTests.Support;

namespace Shopfolio.UnitTests.Pages;

/// <summary>
/// T607 (vitrin ve müşteri): the findings of the end-to-end demo (<c>DEMO_E2E_F6</c>) that are settled by a rule or by the page's source - the paragraphs of a typed text (P1-7), the one exemption
/// text of the product page and the Preliminary Information Form's template (P1-5), the brand name's fallback (P2-4), the cart's sentence of the unpaid order (P2-9), the sold-out product's
/// delivery line (P2-14), the order of the brand colour block (P1-2), the order page's picture (P1-6), the one change notice of the cart (P2-8) and the parked sort order (P2-19).
/// </summary>
public sealed class StorefrontShowcaseT607Tests
{
    private static string Read(string relative) => File.ReadAllText(Path.Combine(RepositoryRoot.Find(), relative));

    private static ProductPage Physical(WithdrawalExemptionReason? reason) =>
        new(ProductPageKind.Published, Guid.NewGuid(), "Kupa", null, null, [])
        {
            Type = ProductType.Physical,
            ShippingPeriod = 7,
            WithdrawalExemptionReason = reason,
        };

    // ---- P1-7: paragraphs ----

    [Fact]
    public void ATextTypedWithBlankLines_IsShownAsSeparateParagraphs_P17()
    {
        Assert.Equal("<p>Birinci paragraf.</p><p>İkinci paragraf.</p>", RichText.Render("Birinci paragraf.\n\nİkinci paragraf.").ToString());
        Assert.Equal("<p>Bir.</p><p>İki.</p><p>Üç.</p>", RichText.Render("Bir.\r\n\r\nİki.\r\n  \r\n\r\nÜç.").ToString());
    }

    [Fact]
    public void ASingleLineEnd_IsALineBreak_AndATextWithoutLineEndsIsLeftAsItIs_P17()
    {
        Assert.Equal("<p>Satır bir<br>satır iki</p>", RichText.Render("Satır bir\nsatır iki").ToString());
        Assert.Equal("Tek satır", RichText.Render("Tek satır").ToString());
        Assert.Equal(string.Empty, RichText.Render(" \n \n ").ToString());
    }

    [Fact]
    public void ATextWithBlockMarkupOfItsOwn_IsNotRewritten_AndTheAllowListStillCleansIt_P17()
    {
        Assert.Equal("<p>a</p>\n<p>b</p>", RichText.Render("<p>a</p>\n<p>b</p>").ToString());
        Assert.Equal("<ul><li>x</li></ul>\n\nmetin", RichText.Render("<ul><li>x</li></ul>\n\nmetin").ToString());
        Assert.Equal("<p>iyi</p><p>metin</p>", RichText.Render("iyi\n\n<script>x()</script>metin").ToString());
    }

    // ---- P1-5: the exemption text, one home ----

    [Theory]
    [InlineData(WithdrawalExemptionReason.MadeToOrder)]
    [InlineData(WithdrawalExemptionReason.Perishable)]
    [InlineData(WithdrawalExemptionReason.ExpiryDated)]
    [InlineData(WithdrawalExemptionReason.HygieneSensitive)]
    [InlineData(WithdrawalExemptionReason.SealedMedia)]
    public void TheProductPagesExemptionLine_IsTheTextOfThePreliminaryInformationFormTemplate_P15(WithdrawalExemptionReason reason)
    {
        ProductDelivery delivery = ProductViews.DeliveryOf(Physical(reason), 3, new DeliveryArea([], []));

        Assert.Equal(ConfirmationSummaryText.ExemptionNote(reason), delivery.ExemptionLine);
        Assert.Equal(WithdrawalExemptions.ExemptionNote(reason), delivery.ExemptionLine);
    }

    [Fact]
    public void AConditionalReasonSaysItsCondition_AndAnAbsoluteOneSaysTheRightDoesNotExist_P15()
    {
        string conditional = WithdrawalExemptions.ExemptionNote(WithdrawalExemptionReason.HygieneSensitive);
        Assert.StartsWith("Cayma hakkı istisnası (", conditional, StringComparison.Ordinal);
        Assert.EndsWith("): koruyucu ambalajı açılmamışsa cayabilirsiniz.", conditional, StringComparison.Ordinal);
        Assert.StartsWith("Cayma hakkı yoktur: ", WithdrawalExemptions.ExemptionNote(WithdrawalExemptionReason.MadeToOrder), StringComparison.Ordinal);
    }

    [Fact]
    public void AProductWithoutAnExemption_HasNoExemptionLine_AndANonPhysicalProductNever_P15()
    {
        DeliveryArea area = new([], []);

        Assert.Null(ProductViews.DeliveryOf(Physical(null), 3, area).ExemptionLine);
        Assert.Null(ProductViews.DeliveryOf(Physical(null) with { Type = ProductType.Digital }, 3, area).ExemptionLine);
        Assert.Null(ProductViews.DeliveryOf(Physical(null) with { Type = ProductType.Service, FulfilmentPeriod = 5 }, 3, area).ExemptionLine);
    }

    [Fact]
    public void TheProductPage_DrawsTheExemptionLineUnderTheDeliveryLines_AndOnlyWhenThereIsOne_P15()
    {
        string page = Read("src/Shopfolio.Web/Pages/Product.cshtml");
        int line = page.IndexOf("delivery__line", StringComparison.Ordinal);
        int restriction = page.IndexOf("_DeliveryRestriction", StringComparison.Ordinal);
        int exemption = page.IndexOf("delivery__exemption", StringComparison.Ordinal);

        Assert.True(line > 0 && restriction > line && exemption > restriction, "the exemption line stands under the delivery line and the restriction (04 5.4.8)");
        Assert.Contains("delivery.ExemptionLine is not null", page, StringComparison.Ordinal);
        Assert.DoesNotContain("Cayma hakkı", page, StringComparison.Ordinal); // the text is written in WithdrawalExemptions only (09 25: one home)
    }

    [Fact]
    public void TheExemptionTextIsWrittenInOnePlaceOnly_P15()
    {
        string home = Path.Combine("src", "Shopfolio.Web", "Modules", "AfterSales", "Contracts", "WithdrawalExemptions.cs");
        foreach (string file in Directory.EnumerateFiles(Path.Combine(RepositoryRoot.Find(), "src", "Shopfolio.Web"), "*.cs", SearchOption.AllDirectories)
            .Where(f => !f.Contains($"{Path.DirectorySeparatorChar}Migrations{Path.DirectorySeparatorChar}", StringComparison.Ordinal) && !f.EndsWith(home, StringComparison.Ordinal)))
        {
            string text = File.ReadAllText(file);
            Assert.DoesNotContain("Cayma hakkı istisnası (", text, StringComparison.Ordinal);
            Assert.DoesNotContain("koruyucu ambalajı açılmamışsa cayabilirsiniz", text, StringComparison.Ordinal);
        }
    }

    // ---- P2-14: sold-out ----

    [Fact]
    public void ASoldOutProduct_HasNoShippingPromise_ButStillItsExemptionLine_P214()
    {
        DeliveryArea area = new([], []);
        ProductPage page = Physical(WithdrawalExemptionReason.SealedMedia);

        ProductDelivery onSale = ProductViews.DeliveryOf(page, 3, area, soldOut: false);
        ProductDelivery soldOut = ProductViews.DeliveryOf(page, 3, area, soldOut: true);

        Assert.Equal("7 iş günü içinde kargoya verilir", onSale.Line);
        Assert.Null(soldOut.Line);
        Assert.Equal(onSale.ExemptionLine, soldOut.ExemptionLine);
    }

    [Fact]
    public void TheProductPage_TellsTheDeliveryLineAsSoldOut_WhenTheShownVariantIsSoldOutOrEveryVariantIs_P214()
    {
        string model = Read("src/Shopfolio.Web/Pages/Product.cshtml.cs");

        Assert.Contains("ProductViews.PromisesShipping(mode, shown is { IsSoldOut: true })", model, StringComparison.Ordinal);
    }

    // ---- P2-4: brand name fallback ----

    private static BrandIdentity Brand(bool hasName, string display) => new(display, hasName, null, null, "L", "#1A56DB", "#FFFFFF", true, true);

    private static LegalIdentity Identity(string? businessName) => new(
        CompanyType.LegalEntity, "Ünvan A.Ş.", null, null, null, null, null, null, null, null, null, null, null, businessName, null);

    [Fact]
    public void WithoutABrandName_TheStorefrontShowsTheBusinessName_ThenTheDomain_P24()
    {
        Assert.Equal("Demo Atölye", StorefrontFrameBuilder.WithBusinessNameFallback(Brand(false, "localhost"), Identity("  Demo Atölye ")).DisplayName);
        Assert.Equal("localhost", StorefrontFrameBuilder.WithBusinessNameFallback(Brand(false, "localhost"), Identity(null)).DisplayName);
        Assert.Equal("localhost", StorefrontFrameBuilder.WithBusinessNameFallback(Brand(false, "localhost"), Identity("   ")).DisplayName);
    }

    [Fact]
    public void ABrandNameThatIsEntered_AlwaysWins_P24()
    {
        Assert.Equal("Örnek Mağaza", StorefrontFrameBuilder.WithBusinessNameFallback(Brand(true, "Örnek Mağaza"), Identity("Demo Atölye")).DisplayName);
    }

    // ---- P2-3: telephone ----

    [Theory]
    [InlineData("2125550000", "0212 555 00 00")]
    [InlineData("0212 555 00 00", "0212 555 00 00")]
    public void TheFirmsTelephone_IsGroupedWithTheLeadingZero_P23(string stored, string shown)
    {
        Assert.Equal(shown, DisplayFormat.Phone(stored));
    }

    [Fact]
    public void TheIdentityBlock_ShowsTheTelephoneThroughTheOneTelephoneFormat_P23()
    {
        string block = Read("src/Shopfolio.Web/Pages/Shared/_IdentityBlock.cshtml");

        Assert.Matches(new Regex(@"\(""Telefon"",[^\n]*DisplayFormat\.Phone\(identity\.Phone\)", RegexOptions.CultureInvariant, TimeSpan.FromSeconds(2)), block);
    }

    // ---- P2-9: the cart's sentence ----

    [Fact]
    public void TheCart_SaysItIsTiedToTheOrderWhosePaymentIsAwaited_AndThatANewConfirmationCancelsIt_P29()
    {
        Assert.Equal(
            "Sepetiniz ödemesi beklenen 2026-RY2YTH numaralı siparişe bağlı; yeni bir sipariş onayladığınızda o sipariş iptal edilir.",
            CartTexts.LinkedToUnpaidOrders(["2026-RY2YTH"]));
        Assert.Contains("2026-A, 2026-B numaralı siparişlere bağlı", CartTexts.LinkedToUnpaidOrders(["2026-A", "2026-B"]), StringComparison.Ordinal);
    }

    [Fact]
    public void TheCartPage_DrawsTheSentence_AndThePaymentStepSaysTheSameOfTheSameOrder_P29()
    {
        string cart = Read("src/Shopfolio.Web/Pages/Storefront/Cart.cshtml");
        string checkout = Read("src/Shopfolio.Web/Pages/Storefront/Checkout.cshtml");

        Assert.Contains("CartTexts.LinkedToUnpaidOrders(linkedOrders)", cart, StringComparison.Ordinal);
        Assert.Contains("step.EarlierUnpaidOrderNumber", checkout, StringComparison.Ordinal);
        Assert.Contains("ödemesi beklenen", checkout, StringComparison.Ordinal);
        Assert.Contains("iptal edecek", checkout, StringComparison.Ordinal);
    }

    // ---- P1-2: the order of the brand colour block ----

    [Fact]
    public void TheBrandColourBlock_StandsAfterEveryStyleSheetOfTheStorefrontLayout_P12()
    {
        string layout = Read("src/Shopfolio.Web/Pages/Shared/_StorefrontLayout.cshtml");
        int block = layout.IndexOf("@FrameStyle.BrandVariables(frame.Brand)", StringComparison.Ordinal);
        int lastSheet = layout.LastIndexOf("rel=\"stylesheet\"", StringComparison.Ordinal);

        Assert.True(block > 0, "the block is written by the layout");
        Assert.True(lastSheet > 0 && block > lastSheet, "base.css writes the default colour on :root; the brand block must come after it (equal selectors: the later wins)");
    }

    [Fact]
    public void NoStyleSheetOtherThanBaseCssDefinesTheBrandColourVariables_P12()
    {
        foreach (string sheet in new[] { "components.css", "storefront.css", "admin.css" })
        {
            string css = Read("src/Shopfolio.Web/wwwroot/css/" + sheet);
            Assert.DoesNotContain("--brand-color:", css, StringComparison.Ordinal);
            Assert.DoesNotContain("--brand-text-color:", css, StringComparison.Ordinal);
        }
    }

    // ---- P1-6: the order page's picture ----

    [Fact]
    public void TheOrderPagesItemPicture_IsAThumbnail_InMarkupAndInStyle_P16()
    {
        string page = Read("src/Shopfolio.Web/Pages/Orders/_OrderPage.cshtml");
        string css = Read("src/Shopfolio.Web/wwwroot/css/storefront.css");
        Match rule = Regex.Match(css, @"\.order-items__image\s*\{([^}]*)\}", RegexOptions.CultureInvariant, TimeSpan.FromSeconds(2));

        Assert.Matches(new Regex(@"class=""order-items__image""[^>]*width=""64""[^>]*height=""64""", RegexOptions.CultureInvariant, TimeSpan.FromSeconds(2)), page);
        Assert.True(rule.Success, "the thumbnail has a rule of its own");
        Assert.Contains("inline-size: 4rem", rule.Groups[1].Value, StringComparison.Ordinal);
        Assert.Contains("block-size: 4rem", rule.Groups[1].Value, StringComparison.Ordinal);
    }

    // ---- P2-8: the change notice, once ----

    [Fact]
    public void TheCartsQuantityForms_CarryTheChangeNoticeInTheFirstFormOnly_P28()
    {
        string cart = Read("src/Shopfolio.Web/Pages/Storefront/Cart.cshtml");

        Assert.Equal(1, Regex.Count(cart, "<partial name=\"_ChangeNotice\"", RegexOptions.CultureInvariant, TimeSpan.FromSeconds(2)));
        Assert.Contains("@if (!changeNoticeShown)", cart, StringComparison.Ordinal);
        Assert.Contains("changeNoticeShown = true;", cart, StringComparison.Ordinal);
    }

    // ---- P2-19: the sort order is parked ----

    [Fact]
    public void TheSortOrderOfProductLists_IsNotBuilt_AndItsParkRecordExists_P219()
    {
        foreach (string page in new[] { "Category.cshtml", "Search.cshtml", "Shared/_ProductFilter.cshtml", "Shared/_ProductGrid.cshtml" })
        {
            string text = Read("src/Shopfolio.Web/Pages/" + page);
            Assert.DoesNotContain("Sırala", text, StringComparison.Ordinal);
            Assert.DoesNotContain("name=\"sort", text, StringComparison.OrdinalIgnoreCase);
            Assert.DoesNotContain("Sort", text, StringComparison.Ordinal);
        }

        string plan = Read("Docs/11_IMPLEMENTATION_PLAN.md");
        Assert.Contains("Park kalemi: ürün listelerinde sıralama (K-1644)", plan, StringComparison.Ordinal);
    }
}
