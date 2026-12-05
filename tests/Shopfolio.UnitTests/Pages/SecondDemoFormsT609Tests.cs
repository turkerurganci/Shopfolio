using Shopfolio.Infrastructure;
using Shopfolio.Infrastructure.EmailComposition;
using Shopfolio.Modules.Catalog.Contracts;
using Shopfolio.Modules.CorporateContent.Contracts;
using Shopfolio.Modules.Settings.Contracts;
using Shopfolio.Pages.Components;
using Shopfolio.Pages.Frame;
using Shopfolio.Pages.Panel;

namespace Shopfolio.UnitTests.Pages;

/// <summary>
/// T609 part B (the second end-to-end demo, <c>DEMO_E2E_F6_2</c>): the findings settled by a rule or a text - the e-mail's name before a brand name (P2-7, step 6), the cart's sentence in the
/// "siz" voice (P2-8, step 31), the origin field's requirement word (P2-15, step 13), the shipping fee's kuruş digits (P2-16, step 7) and the variant's word in the publish refusals (P2-18, step 55).
/// </summary>
public sealed class SecondDemoFormsT609Tests
{
    private static BrandIdentity Brand(bool hasName, string display) => new(display, hasName, null, null, "L", "#1A56DB", "#FFFFFF", true, true);

    private static LegalIdentity Identity(string? businessName) => new(
        CompanyType.LegalEntity, "Ünvan A.Ş.", null, null, null, null, null, null, null, null, null, null, null, businessName, null);

    [Fact]
    public void WithoutABrandName_TheEmailGoesByTheBusinessName_AsTheStorefrontDoes_P27()
    {
        // Step 6: no brand name yet, the identity's business name filled - the e-mail's sender, subject and brand line said "localhost", the storefront "Demo Atölye".
        BrandIdentity noBrand = Brand(false, "localhost");
        string? emailName = BrandNames.NameOf(noBrand, "  Demo Atölye ");
        string subject = EmailComposer.Subject(EmailText.BrandOrDomain(emailName, "localhost"), new EmailContent("Havale IBAN'ı girildi", null, []));
        Assert.Equal("Demo Atölye", emailName);
        Assert.StartsWith("Demo Atölye:", subject, StringComparison.Ordinal);
        Assert.DoesNotContain("localhost", subject, StringComparison.Ordinal);
        Assert.Equal(StorefrontFrameBuilder.WithBusinessNameFallback(noBrand, Identity("  Demo Atölye ")).DisplayName, emailName);

        // Neither name: the domain stays (02 9.1.4); an entered brand name always wins.
        Assert.Null(BrandNames.NameOf(noBrand, "   "));
        Assert.Equal("localhost", EmailText.BrandOrDomain(BrandNames.NameOf(noBrand, null), "localhost"));
        Assert.Equal("Örnek Mağaza", BrandNames.NameOf(Brand(true, "Örnek Mağaza"), "Demo Atölye"));
    }

    [Fact]
    public void TheCartSentenceOfTheUnpaidOrder_SpeaksInTheSizVoice_P28()
    {
        foreach (string sentence in new[] { CartTexts.LinkedToUnpaidOrders(["2026-3UKV6Y"]), CartTexts.LinkedToUnpaidOrders(["2026-3UKV6Y", "2026-AKEQ5Z"]) })
        {
            Assert.StartsWith("Sepetiniz ", sentence, StringComparison.Ordinal);
            Assert.Contains("onayladığınızda", sentence, StringComparison.Ordinal);
            Assert.DoesNotContain("Sepetinin", sentence, StringComparison.Ordinal);
            Assert.DoesNotContain("onayladığında", sentence, StringComparison.Ordinal);
        }
    }

    [Fact]
    public void TheCartsOwnSentences_SpeakInTheSizVoice_T610_P35()
    {
        // T610 (P3-5; DEMO_E2E_F6_3 step 46): the empty cart said "Sepetin boş." beside "Sepetiniz …"; every sentence of the screen speaks "siz" (04 8.2.9; K-1659).
        string[] sentences =
        [
            CartTexts.EmptySentence, CartTexts.PriceChanged, CartTexts.NoOrderableItem, CartTexts.PaymentUnavailable, CartTexts.RemovedFromShowcase("Kupa"), CartTexts.MergeAdded(["Kupa"]),
        ];
        System.Text.RegularExpressions.Regex senVoice = new(@"\b(Sepetin|sepetin|Sepetindeki|sepetindeki|sepetinden|sepetine|eklediğinden|ziyaretinden|dene)\b", System.Text.RegularExpressions.RegexOptions.CultureInvariant, TimeSpan.FromSeconds(1));

        Assert.Equal("Sepetiniz boş.", CartTexts.EmptySentence);
        foreach (string sentence in sentences)
        {
            Assert.False(senVoice.IsMatch(sentence), sentence);
        }
    }

    [Theory]
    [InlineData(ProductType.Physical, FieldRequirement.Required)]
    [InlineData(null, FieldRequirement.Required)]
    [InlineData(ProductType.Digital, FieldRequirement.Optional)]
    [InlineData(ProductType.Service, FieldRequirement.Optional)]
    public void TheOriginField_IsMarkedRequired_ForAPhysicalProduct_P215(ProductType? type, FieldRequirement expected)
    {
        // 04 7.2.4.12: "Zorunlu — fizikselde; dijitalde isteğe bağlı"; the demo's physical form said "(isteğe bağlı)" and refused the empty field.
        Assert.Equal(expected, ProductFormModel.OriginRequirementOf(type));
    }

    [Theory]
    [InlineData("89.9", "89,90")]
    [InlineData("89.90", "89,90")]
    [InlineData("750", "750")]
    [InlineData("750.00", "750")]
    [InlineData("0.5", "0,50")]
    [InlineData("1234.05", "1234,05")]
    public void AnAmountField_ShowsBothKurusDigits_AndReadsBackTheSameValue_P216(string stored, string shown)
    {
        decimal value = decimal.Parse(stored, System.Globalization.CultureInfo.InvariantCulture);
        string text = RequestFormat.FormatAmount(value);
        Assert.Equal(shown, text);
        Assert.True(RequestFormat.TryParseDecimal(text, out decimal read));
        Assert.Equal(value, read);
    }

    [Fact]
    public void ThePublishRefusalsOfAVariant_SayVaryant_NotSecenek_P218()
    {
        foreach (string text in new[] { ProductFormModel.LastPublishedVariantText, ProductFormModel.ZeroPriceVariantText })
        {
            Assert.Contains("varyant", text, StringComparison.OrdinalIgnoreCase);
            Assert.DoesNotContain("seçene", text, StringComparison.OrdinalIgnoreCase);
        }
    }
}
