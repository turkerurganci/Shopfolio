using Shopfolio.Pages.Panel;

namespace Shopfolio.UnitTests.InstallationSettings;

/// <summary>T606 (P2-15; DEMO_E2E_F6 step 57): the sales-state line says one thing - the condition's name and its unmet sentence no longer read as a denial of each other.</summary>
public sealed class ClosureConditionTextTests
{
    [Fact]
    public void TheClosureCondition_NameIsNotTheNegationOfItsOwnSentence()
    {
        Assert.Equal("Satış kapalı değil", FirmIdentityModel.ClosureConditionName);
        Assert.DoesNotContain("kapatılmadı", FirmIdentityModel.ClosureConditionName, StringComparison.Ordinal);
    }
}
