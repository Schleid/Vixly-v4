using Microsoft.Extensions.Localization;
using Vixly.Operations.Resources;
using Vixly.Shared.Hosting.Navigation;
using Vixly.Shared.Localization;

namespace Vixly.Operations.Web.Navigation;

// =========================================================
// FILE: OperationsReturnPages.cs
//
// PURPOSE:
// The staff workspace's page names for the back links: "Back to Customers" (owner, 2026-11-19).
//
// RESPONSIBILITIES:
// - Name each menu page by its menu text, in the reader's language (the menu itself is the list)
// - Any other page (a customer, a shipment): plain "Back"
//
// IMPORTANT NOTES:
// - Origins are accepted under /staff only
// =========================================================
public sealed class OperationsReturnPages : IVixlyReturnPages
{
    private static readonly Dictionary<string, string> Names = Build();

    private readonly IStringLocalizer<OperationsText> _text;

    public OperationsReturnPages(IStringLocalizer<OperationsText> text)
    {
        _text = text ?? throw new ArgumentNullException(nameof(text));
    }

    public string Prefix => "/staff";

    public string Back => _text["ui.back.plain"].Value;

    public static IReadOnlyDictionary<string, string> Pages => Names;

    public string? PageName(string path) => Names.TryGetValue(path.Length > 1 ? path.TrimEnd('/') : path, out string? key) ? _text[key].Value : null;

    public string BackTo(string page) => VixlyText.Format(_text, "ui.back.to", "page", page);

    private static Dictionary<string, string> Build()
    {
        Dictionary<string, string> names = new(StringComparer.OrdinalIgnoreCase);

        foreach (var group in Vixly.Operations.Web.Components.Editor.OperationsNavigation.Groups)
        {
            foreach (var item in group.Items)
            {
                names.TryAdd(item.Url, "ui.editor.nav." + item.Label);
            }
        }

        return names;
    }
}
