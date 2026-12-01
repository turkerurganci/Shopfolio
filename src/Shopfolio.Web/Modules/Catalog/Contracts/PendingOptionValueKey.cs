namespace Shopfolio.Modules.Catalog.Contracts;

/// <summary>
/// The key a variant row of the product form names an option value by when that value is typed on the same form and has no key yet (T606 P1-3; 04 9.5.5): the value's place on the form,
/// the option's number and the value's number, written as a key of the form's own shape so the variant's field stays one key (<c>00000000-0000-0000-OOOO-VVVVVVVVVVVV</c>, both numbers
/// decimal). The save writes the values first and gives each such key the key of the value it was created as; a real key (a version 7 key) never has this shape. The script writes the same
/// shape (<c>product-form.js</c>).
/// </summary>
public static class PendingOptionValueKey
{
    private const string Prefix = "00000000-0000-0000-";

    /// <summary>The pending key of the value at <paramref name="valueIndex"/> of the option at <paramref name="optionIndex"/> of the form.</summary>
    public static Guid For(int optionIndex, int valueIndex)
    {
        ArgumentOutOfRangeException.ThrowIfNegative(optionIndex);
        ArgumentOutOfRangeException.ThrowIfNegative(valueIndex);
        return Guid.ParseExact(
            Prefix + optionIndex.ToString("D4", System.Globalization.CultureInfo.InvariantCulture) + "-" + valueIndex.ToString("D12", System.Globalization.CultureInfo.InvariantCulture),
            "D");
    }

    /// <summary>Whether <paramref name="key"/> is a pending key, with the option's and the value's place on the form.</summary>
    public static bool TryRead(Guid? key, out int optionIndex, out int valueIndex)
    {
        optionIndex = 0;
        valueIndex = 0;
        if (key is not Guid id)
        {
            return false;
        }

        string text = id.ToString("D");
        return text.StartsWith(Prefix, StringComparison.Ordinal)
            && int.TryParse(text.AsSpan(Prefix.Length, 4), System.Globalization.NumberStyles.None, System.Globalization.CultureInfo.InvariantCulture, out optionIndex)
            && int.TryParse(text.AsSpan(Prefix.Length + 5, 12), System.Globalization.NumberStyles.None, System.Globalization.CultureInfo.InvariantCulture, out valueIndex);
    }
}
