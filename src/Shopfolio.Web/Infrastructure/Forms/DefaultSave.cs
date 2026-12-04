using Microsoft.AspNetCore.Html;
using Microsoft.AspNetCore.Mvc.Rendering;

namespace Shopfolio.Infrastructure.Forms;

/// <summary>
/// The default button of a form that carries more submit buttons than "Kaydet" (K-1660): Enter in a field sends the form's first submit button in the page's order, and that is an upload or a publish move
/// unless the save stands before them. The page draws this button before every other one of the form. It is for the key only: out of sight (not <c>display:none</c>, which some browsers skip), not a stop of
/// the Tab key, and not in the accessibility tree - the form's visible button is the one "Kaydet" that is pressed and read.
/// </summary>
internal static class DefaultSave
{
    /// <summary>The default button of the form <paramref name="formId"/>; it sends the form to its own action, with <paramref name="name"/> and <paramref name="value"/> when the form's handler reads them.</summary>
    public static IHtmlContent Button(string formId, string? name = null, string? value = null)
    {
        ArgumentException.ThrowIfNullOrEmpty(formId);
        TagBuilder button = new("button");
        button.Attributes["type"] = "submit";
        button.Attributes["form"] = formId;
        button.Attributes["tabindex"] = "-1";
        button.Attributes["aria-hidden"] = "true";
        button.AddCssClass("u-visually-hidden");
        if (name is not null)
        {
            button.Attributes["name"] = name;
            button.Attributes["value"] = value ?? string.Empty;
        }

        return button;
    }
}
