using System.Reflection;
using System.Runtime.CompilerServices;

using Shopfolio.Infrastructure.Binding;

namespace Shopfolio.UnitTests.Architecture;

/// <summary>
/// The label rule of the field messages (T606, P1-1; <see cref="FieldLabelRules"/>): every scalar field of an input or query model of the application has a visible name - a display name or the catalog's - or is a
/// named technical value, so that no message names a field by its raw property name (the demo of F6 saw "OriginCountryId boş olamaz.", "AcceptDistanceSales onaylanmalıdır."). The rule is shown to fail on a
/// deliberate sample (09 19.2 item 3), and the lists it reads are checked both ways.
/// </summary>
public sealed class FieldLabelRuleTests
{
    private static readonly Lazy<Assembly> _sample =
        new(() => Assembly.LoadFrom(Path.Combine(AppContext.BaseDirectory, "ModelBindingViolationSample.dll")));

    private static IEnumerable<Type> ModelsOf(Assembly assembly) =>
        assembly.GetTypes().Where(t => t.IsClass && !t.IsAbstract && !t.IsDefined(typeof(CompilerGeneratedAttribute), inherit: false)
            && (typeof(IFormInput).IsAssignableFrom(t) || typeof(IQueryModel).IsAssignableFrom(t)));

    [Fact]
    public void Application_EveryInputAndQueryField_HasAVisibleName()
    {
        List<string> violations = FieldLabelRules.Violations(ModelsOf(typeof(Program).Assembly));

        Assert.True(violations.Count == 0, "Fields without a display name, a catalog label or a technical exemption: " + string.Join(", ", violations));
    }

    [Fact]
    public void Lists_AgreeWithTheFields_BothWays()
    {
        List<string> problems = FieldLabelRules.ListProblems(ModelsOf(typeof(Program).Assembly));

        Assert.True(problems.Count == 0, string.Join(", ", problems));
    }

    [Theory]
    [InlineData("OriginCountryId", true)]
    [InlineData("FirstOptionValueId", true)]
    [InlineData("AcceptDistanceSales", true)]
    [InlineData("Üretim yeri", false)]
    [InlineData("IBAN", false)]
    [InlineData("Ön Bilgilendirme Formu", false)]
    [InlineData("E-posta", false)]
    public void RawIdentifierPattern_FindsTheCodeNamesAndLeavesTheWords(string text, bool raw)
    {
        Assert.Equal(raw, FieldLabelRules.IsRawIdentifier(text));
    }

    [Fact]
    public void Sample_FieldWithoutAVisibleName_IsReported_AndTheLabeledOneIsQuiet()
    {
        Type[] models = [.. ModelsOf(_sample.Value).Where(t => t.Name is "LabeledFieldInput" or "UnlabeledFieldInput")];

        Assert.Equal(2, models.Length);
        Assert.Equal(["UnlabeledFieldInput.Choices", "UnlabeledFieldInput.Remark", "UnlabeledFieldInput.Tags", "UnlabeledFieldInput.Tally"], FieldLabelRules.Violations(models));
    }

    [Theory]
    [InlineData("Items", "Items", true)]
    [InlineData("OrderItems", "Items", true)]
    [InlineData("Ürün", "Items", false)]
    [InlineData("WhatsApp numarası", "WhatsAppNumber", false)]
    [InlineData("IBAN", "Iban", false)]
    public void DisplayNameThatIsAnIdentifier_IsNoVisibleName(string displayName, string propertyName, bool identifier)
    {
        Assert.Equal(identifier, FieldLabelRules.IsPropertyName(displayName, propertyName));
    }
}
