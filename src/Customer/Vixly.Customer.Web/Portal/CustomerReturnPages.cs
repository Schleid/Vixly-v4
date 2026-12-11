using Microsoft.Extensions.Localization;
using Vixly.Customer.Resources;
using Vixly.Shared.Hosting.Navigation;
using Vixly.Shared.Localization;

namespace Vixly.Customer.Web.Portal;

// =========================================================
// FILE: CustomerReturnPages.cs
//
// PURPOSE:
// The customer portal's page names for the back links: "Back to Packages" (owner, 2026-11-19).
//
// RESPONSIBILITIES:
// - Name each menu page by its menu text, in the reader's language
// - Any other page (a package, an invoice): plain "Back"
//
// IMPORTANT NOTES:
// - Origins are accepted under /customer only; the names follow the menu (Components/Portal/CustomerShell.razor)
// =========================================================
public sealed class CustomerReturnPages : IVixlyReturnPages
{
    private static readonly Dictionary<string, string> Names = new(StringComparer.OrdinalIgnoreCase)
    {
        ["/customer"] = "ui.nav.home",
        ["/customer/packages"] = "ui.nav.packages",
        ["/customer/tickets"] = "ui.nav.tickets",
        ["/customer/claims"] = "ui.nav.claims",
        ["/customer/invoices"] = "ui.nav.invoices",
        ["/customer/pricing"] = "ui.nav.pricing",
        ["/customer/rates"] = "ui.nav.rates",
        ["/customer/review"] = "ui.nav.review",
        ["/customer/profile"] = "ui.nav.profile",
    };

    private readonly IStringLocalizer<CustomerText> _text;

    public CustomerReturnPages(IStringLocalizer<CustomerText> text)
    {
        _text = text ?? throw new ArgumentNullException(nameof(text));
    }

    public string Prefix => "/customer";

    public string Back => _text["ui.back.plain"].Value;

    public static IReadOnlyDictionary<string, string> Pages => Names;

    public string? PageName(string path) => Names.TryGetValue(path.Length > 1 ? path.TrimEnd('/') : path, out string? key) ? _text[key].Value : null;

    public string BackTo(string page) => VixlyText.Format(_text, "ui.back.to", "page", page);
}
