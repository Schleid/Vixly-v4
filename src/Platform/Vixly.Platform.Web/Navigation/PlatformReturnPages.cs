using Microsoft.Extensions.Localization;
using Vixly.Platform.Resources;
using Vixly.Shared.Hosting.Navigation;
using Vixly.Shared.Localization;

namespace Vixly.Platform.Web.Navigation;

// =========================================================
// FILE: PlatformReturnPages.cs
//
// PURPOSE:
// Control's page names for the back links: "Back to Subscriptions" (owner, 2026-11-19).
//
// RESPONSIBILITIES:
// - Name each menu page by its menu text, in the reader's language
// - Any other page (a tenant, an invoice): plain "Back"
//
// IMPORTANT NOTES:
// - The names follow the menu (Components/Layout/ControlSidebarNav.razor): a new menu page is added here too
// =========================================================
public sealed class PlatformReturnPages : IVixlyReturnPages
{
    private static readonly Dictionary<string, string> Names = new(StringComparer.OrdinalIgnoreCase)
    {
        ["/"] = "ui.home.title",
        ["/tenants"] = "ui.tenants.title",
        ["/tenants/registrations"] = "ui.registrations.title",
        ["/subscriptions"] = "ui.subscriptions.title",
        ["/plans"] = "ui.plans.title",
        ["/offers"] = "ui.offers.title",
        ["/promotions"] = "ui.promotions.title",
        ["/approvals"] = "ui.approvals.title",
        ["/leads"] = "ui.leads.title",
        ["/tenants/changes"] = "ui.tenant_changes.title",
        ["/invoices"] = "ui.invoices.title",
        ["/payments/transactions"] = "ui.card_payments.list_title",
        ["/payments/zelle"] = "ui.zelle.title",
        ["/collections"] = "ui.collections.title",
        ["/users"] = "ui.users.title",
        ["/roles"] = "ui.roles.title",
        ["/departments"] = "ui.departments.title",
        ["/audit"] = "ui.audit.title",
        ["/activity"] = "ui.activity.title",
        ["/jobs"] = "ui.jobs.title",
        ["/versions"] = "ui.versions.title",
        ["/maintenance"] = "ui.maintenance.title",
        ["/account"] = "ui.account.title",
        ["/sales/settings"] = "ui.sales_settings.title",
        ["/billing/settings"] = "ui.billing_settings.title",
        ["/payments/settings"] = "ui.payments_settings.title",
        ["/sales-feed"] = "ui.sales_feed.title",
        ["/collections/settings"] = "ui.collections_settings.title",
        ["/company-data/settings"] = "ui.company_data.title",
        ["/legal"] = "ui.legal.title",
        ["/legal/acceptances"] = "ui.acceptances.title",
        ["/legal/emails"] = "ui.email_catalogue.title",
        ["/legal/providers"] = "ui.compliance.providers_title",
        ["/legal/requests"] = "ui.compliance.requests_title",
        ["/legal/incidents"] = "ui.compliance.incidents_title",
        ["/legal/settings"] = "ui.compliance.settings_title",
        ["/usage"] = "ui.usage.title",
        ["/usage/settings"] = "ui.usage_alerts.title",
    };

    private readonly IStringLocalizer<PlatformText> _text;

    public PlatformReturnPages(IStringLocalizer<PlatformText> text)
    {
        _text = text ?? throw new ArgumentNullException(nameof(text));
    }

    public string Prefix => "/";

    public string Back => _text["ui.back.plain"].Value;

    public static IReadOnlyDictionary<string, string> Pages => Names;

    public string? PageName(string path) => Names.TryGetValue(path.Length > 1 ? path.TrimEnd('/') : path, out string? key) ? _text[key].Value : null;

    public string BackTo(string page) => VixlyText.Format(_text, "ui.back.to", "page", page);
}
