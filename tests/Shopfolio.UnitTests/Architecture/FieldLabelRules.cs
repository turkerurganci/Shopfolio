using System.Collections;
using System.ComponentModel.DataAnnotations;
using System.Reflection;

using Shopfolio.Infrastructure.Validation;

namespace Shopfolio.UnitTests.Architecture;

/// <summary>
/// The label rule of the field messages (T606, P1-1; 09 3.4 item 4; 04 7.3.1): a message names the field by its visible name, and the one place that resolves it is the validation filter's
/// <c>FieldTargets</c> - the property's <c>[Display(Name = ...)]</c>, else <see cref="FieldLabelCatalog"/>. A scalar field of an input or query model that has neither would show its raw property
/// name ("OriginCountryId boş olamaz.") the day any code writes a message to it, so it is a violation here. A field leaves the rule only by name through <see cref="Technical"/>: a value the page writes
/// or the browser sends and no visitor types or reads as a field of its own (a version, a key, a token, a hidden redirect, a button's value), each with its reason. The check goes both ways: a catalog name that
/// no field has, a technical name that no field has or that now has a label, a name in both, and a label that is itself a raw identifier all fail.
/// </summary>
internal static class FieldLabelRules
{
    private const string Version = "The version the form was opened with (04 2.12.1.5): a hidden value the page writes, never typed.";
    private const string RecordKey = "The key of the record the form acts on: a hidden value the page writes, never typed.";
    private const string OriginalValue = "The value the form was opened with, kept to see what the visitor changed: a hidden value the page writes.";
    private const string Token = "A token or a hand-over the page writes (the re-authentication, the redirect, the ongoing step): never typed.";
    private const string Button = "The value of a button or a switch of the page's own, not a field the visitor fills.";

    /// <summary>The names of the fields that carry no label: each is a technical value with the reason.</summary>
    public static IReadOnlyDictionary<string, string> Technical { get; } = new Dictionary<string, string>(StringComparer.Ordinal)
    {
        ["Version"] = Version,
        ["ShippingFeeVersion"] = Version,
        ["ReturnAddressVersion"] = Version,
        ["ProductDefaultsVersion"] = Version,
        ["PeriodsVersion"] = Version,
        ["PaymentMethodsVersion"] = Version,
        ["DeliveryProvincesVersion"] = Version,
        ["PreInformationFormVersionId"] = Version,
        ["DistanceSalesContractVersionId"] = Version,
        ["SummaryFingerprint"] = "The fingerprint of the summary the step showed (04 2.12.7.3): written by the page.",
        ["ConfirmationKey"] = "The key of the confirmation (07 UC-27): written by the page.",
        ["Confirmed"] = "The tick of the page's own confirmation dialog (04 2.3.8): a button's state, not a field.",
        ["OrderItemId"] = RecordKey,
        ["CartItemId"] = RecordKey,
        ["AddressBookId"] = RecordKey,
        ["DefectClaimId"] = RecordKey,
        ["ReturnId"] = RecordKey,
        ["RefundId"] = RecordKey,
        ["WithdrawalId"] = RecordKey,
        ["PaymentRecordId"] = RecordKey,
        ["TransitionRecordId"] = RecordKey,
        ["ArrivalRecordId"] = RecordKey,
        ["DispatchRecordId"] = RecordKey,
        ["NotReturnedClosureId"] = RecordKey,
        ["LateDeliveryTerminationId"] = RecordKey,
        ["ItemRemovalId"] = RecordKey,
        ["CancellationId"] = RecordKey,
        ["AdminId"] = RecordKey,
        ["AdminInvitationId"] = RecordKey,
        ["CustomerId"] = RecordKey,
        ["ContentId"] = RecordKey,
        ["ContentKind"] = RecordKey,
        ["Original"] = OriginalValue,
        ["OriginalText"] = OriginalValue,
        ["OriginalOpenQuantity"] = OriginalValue,
        ["OriginalStockQuantity"] = OriginalValue,
        ["OriginalSortOrder"] = OriginalValue,
        ["OriginalAdjacentSortOrder"] = OriginalValue,
        ["ShownIban"] = OriginalValue,
        ["ReturnUrl"] = Token,
        ["ReauthenticationToken"] = Token,
        ["ReauthenticatedOperation"] = Token,
        ["PendingRegistration"] = Token,
        ["AcceptedInvitation"] = Token,
        ["LeaveTarget"] = Token,
        ["DrawnSearch"] = OriginalValue,
        ["ImageTarget"] = Token,
        ["State"] = "The state value of an external sign-in's return (OAuth): the provider writes it.",
        ["Code"] = "The code of an external sign-in's return (OAuth): the provider writes it.",
        ["Error"] = "The error of an external sign-in's return (OAuth): the provider writes it.",
        ["Page"] = "The page number of a list: a link's value, never typed.",
        ["PublishStatus"] = Button,
        ["Direction"] = Button,
        ["Create"] = Button,
    };

    /// <summary>The scalar fields of the models, <c>Type.Property</c> (a nested row's fields too), that carry no display name, no catalog label and no technical exemption.</summary>
    public static List<string> Violations(IEnumerable<Type> models)
    {
        ArgumentNullException.ThrowIfNull(models);
        List<string> violations = [];
        foreach ((Type type, PropertyInfo property, bool displayed) in Fields(models))
        {
            if (!displayed && FieldLabelCatalog.LabelOf(property.Name) is null && !Technical.ContainsKey(property.Name))
            {
                violations.Add($"{type.Name}.{property.Name}");
            }
        }

        return [.. violations.Distinct().Order(StringComparer.Ordinal)];
    }

    /// <summary>The disagreements between the lists and the fields: a name in both lists, a catalog or technical name no field has, a technical name that every field with it now labels, a label that is a raw identifier.</summary>
    public static List<string> ListProblems(IEnumerable<Type> models)
    {
        ArgumentNullException.ThrowIfNull(models);
        (Type Type, PropertyInfo Property, bool Displayed)[] fields = [.. Fields(models)];
        HashSet<string> names = [.. fields.Select(f => f.Property.Name)];
        List<string> problems = [];

        problems.AddRange(Technical.Keys.Intersect(FieldLabelCatalog.Labels.Keys).Select(n => $"InBothLists:{n}"));
        problems.AddRange(FieldLabelCatalog.Labels.Keys.Where(n => !names.Contains(n)).Select(n => $"CatalogNameWithoutField:{n}"));
        problems.AddRange(Technical.Keys.Where(n => !names.Contains(n)).Select(n => $"TechnicalNameWithoutField:{n}"));
        problems.AddRange(Technical.Keys.Where(n => fields.Where(f => f.Property.Name == n).All(f => f.Displayed)).Select(n => $"TechnicalNameAllLabeled:{n}"));
        problems.AddRange(Technical.Where(pair => string.IsNullOrWhiteSpace(pair.Value)).Select(pair => $"TechnicalWithoutReason:{pair.Key}"));
        problems.AddRange(FieldLabelCatalog.Labels.Where(pair => IsRawIdentifier(pair.Value)).Select(pair => $"RawLabel:{pair.Key}"));
        return [.. problems.Order(StringComparer.Ordinal)];
    }

    /// <summary>
    /// A label that looks like a code identifier: the CamelCase shape of a property name (<c>OriginCountryId</c>), which no visitor reads as words. The pattern is the one the demo's scan used (DEMO_E2E_F6 P1-1).
    /// </summary>
    public static bool IsRawIdentifier(string text) =>
        System.Text.RegularExpressions.Regex.IsMatch(text, @"[A-Z][a-z]+[A-Z]\w*", System.Text.RegularExpressions.RegexOptions.CultureInvariant);

    private static List<(Type Type, PropertyInfo Property, bool Displayed)> Fields(IEnumerable<Type> models)
    {
        HashSet<Type> visited = [];
        List<(Type, PropertyInfo, bool)> fields = [];
        foreach (Type model in models)
        {
            Walk(model, visited, fields);
        }

        return fields;
    }

    private static void Walk(Type model, HashSet<Type> visited, List<(Type, PropertyInfo, bool)> fields)
    {
        if (!visited.Add(model))
        {
            return;
        }

        foreach (PropertyInfo property in model.GetProperties(BindingFlags.Instance | BindingFlags.Public))
        {
            if (property.GetMethod is null)
            {
                continue;
            }

            foreach (Type leaf in Leaves(property.PropertyType))
            {
                if (IsScalar(leaf))
                {
                    if (property.SetMethod?.IsPublic == true)
                    {
                        DisplayAttribute? display = property.GetCustomAttribute<DisplayAttribute>(inherit: true);
                        fields.Add((model, property, !string.IsNullOrWhiteSpace(display?.Name)));
                    }
                }
                else if (leaf.IsClass)
                {
                    Walk(leaf, visited, fields);
                }
            }
        }
    }

    private static bool IsScalar(Type type) =>
        type.IsPrimitive || type.IsEnum || type == typeof(string) || type == typeof(decimal) || type == typeof(Guid) || type == typeof(DateOnly) || type == typeof(TimeSpan);

    private static IEnumerable<Type> Leaves(Type type)
    {
        if (type.IsArray)
        {
            return Leaves(type.GetElementType()!);
        }

        if (Nullable.GetUnderlyingType(type) is { } underlying)
        {
            return Leaves(underlying);
        }

        if (type != typeof(string) && typeof(IEnumerable).IsAssignableFrom(type) && type.IsGenericType)
        {
            return type.GetGenericArguments().SelectMany(Leaves);
        }

        return [type];
    }
}
