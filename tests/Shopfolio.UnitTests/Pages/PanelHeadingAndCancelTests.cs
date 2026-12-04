using Shopfolio.Modules.Catalog.Contracts;
using Shopfolio.Modules.CorporateContent.Contracts;
using Shopfolio.Pages.Panel;

namespace Shopfolio.UnitTests.Pages;

/// <summary>
/// T609 (P2-19; DEMO_E2E_F6_2 step 52 and the content forms): the content form's heading is the record's own name - the demo read the group's name ("Hizmetlerimiz") above every offering - and the panel's
/// re-verification step has the "Vazgeç" of E-24's pattern (04 9.25.3, 5.24.3 (4)).
/// </summary>
public sealed class PanelHeadingAndCancelTests
{
    private static PanelContentForm Existing(PanelContentType type, PanelContentValues values) =>
        new(type, Guid.NewGuid(), 1, PublishStatus.Draft, values, [], [], [], null, false, 0);

    [Fact]
    public void AnExistingOffering_IsHeadedByItsName_P2_19()
    {
        Assert.Equal("Seramik atölyesi", ContentFormModel.TitleOf(PanelContentType.Offering, Existing(PanelContentType.Offering, new PanelContentValues { Name = "Seramik atölyesi" })));
    }

    [Fact]
    public void AnExistingQuestion_AndAPage_AreHeadedByTheirOwnWords_P2_19()
    {
        Assert.Equal("Kargo ne zaman gelir?", ContentFormModel.TitleOf(PanelContentType.FaqItem, Existing(PanelContentType.FaqItem, new PanelContentValues { Question = "Kargo ne zaman gelir?" })));
        Assert.Equal("Teslimat", ContentFormModel.TitleOf(PanelContentType.CustomPage, Existing(PanelContentType.CustomPage, new PanelContentValues { Title = "Teslimat" })));
    }

    [Fact]
    public void TheAboutPage_WhichHasNoNameOfItsOwn_KeepsTheTypesName_AndANewRecordItsNewLabel_P2_19()
    {
        Assert.Equal(ContentRoutes.GroupNameOf(PanelContentType.AboutPage), ContentFormModel.TitleOf(PanelContentType.AboutPage, Existing(PanelContentType.AboutPage, new PanelContentValues())));
        Assert.Equal(ContentRoutes.NewLabelOf(PanelContentType.Offering), ContentFormModel.TitleOf(PanelContentType.Offering, null));
    }

    [Fact]
    public void ThePanelReverification_HasVazgec_P2_19()
    {
        string view = File.ReadAllText(Path.Combine(Shopfolio.UnitTests.Support.RepositoryRoot.Find(), "src", "Shopfolio.Web", "Pages", "Panel", "Reauth.cshtml"));

        Assert.Equal("Vazgeç", PanelAccessTexts.ReauthCancel);
        Assert.Contains("@PanelAccessTexts.ReauthCancel", view, StringComparison.Ordinal);
        Assert.Contains("href=\"@PanelFramePaths.MyAccount\"", view, StringComparison.Ordinal);
    }
}
