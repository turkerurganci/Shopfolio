using Shopfolio.Infrastructure.Validation;
using Shopfolio.Modules.Catalog.Contracts;
using Shopfolio.Modules.Settings;
using Shopfolio.Pages.Panel;

namespace Shopfolio.UnitTests.Validation;

/// <summary>T606: the tracking number's one rule (P2-6), the hosting-location section and the placeholder gate (P1-4), the pending option value key and its renumbering (P1-3).</summary>
public sealed class T606FormRuleTests
{
    [Theory]
    [InlineData("abc")]
    [InlineData("abcdefghij")]
    [InlineData("12 34 !")]
    [InlineData("TR-1001_x")]
    [InlineData("   ")]
    public void TrackingNumber_WithoutADigitOrWithOtherCharacters_IsRefused(string value)
    {
        Assert.False(InvalidTrackingNumberAttribute.IsTrackingNumber(value));
    }

    [Theory]
    [InlineData("1")]
    [InlineData("TR-1001")]
    [InlineData("TR 1001")]
    [InlineData(" 1Z999AA10123456784 ")]
    [InlineData("123/456-789")]
    public void TrackingNumber_OfLettersDigitsSeparatorsAndADigit_IsAccepted(string value)
    {
        Assert.True(InvalidTrackingNumberAttribute.IsTrackingNumber(value));
    }

    [Fact]
    public void TrackingNumber_AboveTheCap_IsRefused_AndAtTheCapAccepted()
    {
        Assert.True(InvalidTrackingNumberAttribute.IsTrackingNumber(new string('1', InvalidTrackingNumberAttribute.MaxLength)));
        Assert.False(InvalidTrackingNumberAttribute.IsTrackingNumber(new string('1', InvalidTrackingNumberAttribute.MaxLength + 1)));
    }

    [Fact]
    public void HostingLocation_ReplacesTheDraftsSentence_UnderItsHeading()
    {
        string draft = "<h3>Haklarınız</h3><p>Metin.</p><h3>Barındırma ve e-posta altyapısının konumu</h3>\n<p>[Sitenin barındırıldığı altyapının konumu]</p><h3>Başvuru</h3><p>Yol.</p>";

        string shown = HostingLocationSection.Write(draft, "Frankfurt, Almanya");

        Assert.Contains("<h3>Barındırma ve e-posta altyapısının konumu</h3>\n<p>Frankfurt, Almanya</p><h3>Başvuru</h3>", shown, StringComparison.Ordinal);
        Assert.DoesNotContain("[", shown, StringComparison.Ordinal);
    }

    [Fact]
    public void HostingLocation_IsEncoded_AndWrittenAsOneParagraphPerLine()
    {
        string draft = "<h3>Barındırma ve e-posta altyapısının konumu</h3><p>[konum]</p>";

        string shown = HostingLocationSection.Write(draft, "A <b>B</b>\nC & D");

        Assert.Contains("<p>A &lt;b&gt;B&lt;/b&gt;</p>\n<p>C &amp; D</p>", shown, StringComparison.Ordinal);
    }

    [Fact]
    public void HostingLocation_WithoutTheHeading_GetsTheSectionAtTheEnd_AndWithItAndNoSentenceStaysAsWritten()
    {
        string without = HostingLocationSection.Write("<p>Firmanın metni.</p>", "Dublin");
        Assert.EndsWith("<h2>Barındırma ve e-posta altyapısının konumu</h2>\n<p>Dublin</p>", without, StringComparison.Ordinal);

        string own = "<h3>Barındırma ve e-posta altyapısının konumu</h3><p>Firmanın kendi cümlesi.</p>";
        Assert.Equal(own, HostingLocationSection.Write(own, "Dublin"));
        Assert.Equal("<p>x</p>", HostingLocationSection.Write("<p>x</p>", "  "));
    }

    [Theory]
    [InlineData("<p>Başlıksız metin.</p>", 2)]
    [InlineData("<h2>Bölüm</h2><p>x</p><h3>Alt</h3><p>y</p>", 2)]
    [InlineData("<h3>Alt</h3><p>y</p><h4>Daha alt</h4>", 3)]
    [InlineData("<h1>Başlık</h1><p>x</p>", 2)]
    [InlineData("<h2 id=\"a\">Bölüm</h2><p>x</p>", 2)]
    public void HostingLocation_AddedHeading_TakesALevelThatSkipsNoneTheTextDidNotSkip(string text, int expected)
    {
        Assert.Equal(expected, HostingLocationSection.AddedHeadingLevel(text));
        string shown = HostingLocationSection.Write(text, "Dublin");
        Assert.EndsWith($"<h{expected}>Barındırma ve e-posta altyapısının konumu</h{expected}>\n<p>Dublin</p>", shown, StringComparison.Ordinal);
    }

    [Theory]
    [InlineData("<p>[Ödeme sağlayıcısının adı]</p>", true)]
    [InlineData("<li>Kargo: [şirketlerin adları]</li>", true)]
    [InlineData("<p>Hepsi yazıldı.</p>", false)]
    [InlineData("<p>[ ]</p>", true)]
    [InlineData("<p>[açık parantez</p>", false)]
    public void Placeholders_LeftInAText_AreFound(string text, bool expected)
    {
        Assert.Equal(expected, HostingLocationSection.UnfilledPlaceholders(text));
    }

    [Fact]
    public void PendingKey_RoundTripsThePlaceOfAValue_AndARealKeyIsNoPendingKey()
    {
        Guid key = PendingOptionValueKey.For(1, 23);

        Assert.True(PendingOptionValueKey.TryRead(key, out int option, out int value));
        Assert.Equal((1, 23), (option, value));
        Assert.False(PendingOptionValueKey.TryRead(Guid.CreateVersion7(), out _, out _));
        Assert.False(PendingOptionValueKey.TryRead(null, out _, out _));
        Assert.Equal("00000000-0000-0000-0001-000000000023", key.ToString("D"));
    }

    [Fact]
    public void OmittingBlankOptionRows_RenumbersThePendingKeysOfTheVariants()
    {
        SaveProductInput input = new()
        {
            Options =
            [
                new SaveProductOptionRow(),
                new SaveProductOptionRow
                {
                    Name = "Renk",
                    Values = [new SaveProductOptionValueRow { Value = "Mavi" }, new SaveProductOptionValueRow(), new SaveProductOptionValueRow { Value = "Yeşil" }],
                },
            ],
            Variants =
            [
                new SaveProductVariantRow { FirstOptionValueId = PendingOptionValueKey.For(1, 0), SKU = "A" },
                new SaveProductVariantRow { FirstOptionValueId = PendingOptionValueKey.For(1, 2), SKU = "B" },
            ],
        };

        ProductFormModel.OmitBlankOptions(input);

        SaveProductOptionRow kept = Assert.Single(input.Options);
        Assert.Equal(["Mavi", "Yeşil"], kept.Values.Select(v => v.Value));
        Assert.Equal(PendingOptionValueKey.For(0, 0), input.Variants[0].FirstOptionValueId);
        Assert.Equal(PendingOptionValueKey.For(0, 1), input.Variants[1].FirstOptionValueId);
    }
}
