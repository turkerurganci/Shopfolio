using Shopfolio.Pages.Storefront;

namespace Shopfolio.UnitTests.Pages;

/// <summary>T611 part B (the fourth end-to-end demo, <c>DEMO_E2E_F6_4</c>): the customer screens' findings settled by a text.</summary>
public sealed class FourthDemoCustomerT611Tests
{
    [Fact]
    public void TheSecondAddOfADigitalVariant_SpeaksInTheSizVoice_T611_P410()
    {
        // P4-10 (E-04): "Bu ürün zaten sepetinde" spoke "sen" beside the cart's "Sepetiniz …" (P3-5's sibling; 04 8.2.9; K-1659).
        Assert.Equal("Bu ürün zaten sepetinizde", CartAddMessages.AlreadyInCartText);
    }
}
