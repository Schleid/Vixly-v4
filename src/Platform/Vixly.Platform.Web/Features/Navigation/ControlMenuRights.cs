using Vixly.Platform.Application.Security;

namespace Vixly.Platform.Web.Features.Navigation;

// =========================================================
// FILE: ControlMenuRights.cs
//
// PURPOSE:
// Which right opens each Control page, so menu items, home buttons and links show only to those who may use them (owner, 2026-11-08).
//
// RESPONSIBILITIES:
// - Name, for each page address, the rights of which one is enough
//
// IMPORTANT NOTES:
// - The same rights the page's own use case checks; the page still refuses on its own (hidden as well as refused)
// - An address not listed here shows to everyone signed in (home, help, my account)
// =========================================================
public static class ControlMenuRights
{
    public static IReadOnlyDictionary<string, string[]> Pages { get; } = new Dictionary<string, string[]>(StringComparer.OrdinalIgnoreCase)
    {
        ["/tenants"] = [PlatformPermissions.TenantsView],
        ["/tenants/registrations"] = [PlatformPermissions.TenantsView],
        ["/tenants/changes"] = [PlatformPermissions.TenantsView],
        ["/subscriptions"] = [PlatformPermissions.SubscriptionsView],
        ["/plans"] = [PlatformPermissions.PlansView],
        ["/offers"] = [PlatformPermissions.OffersManage, PlatformPermissions.DiscountsApprove],
        ["/offers/new"] = [PlatformPermissions.OffersManage],
        ["/promotions"] = [PlatformPermissions.PlansView],
        ["/approvals"] = [PlatformPermissions.DiscountsApprove, PlatformPermissions.PromotionsApprove, PlatformPermissions.PlansPublish, PlatformPermissions.BillingApproveCredits],
        ["/leads"] = [PlatformPermissions.LeadsView],
        ["/invoices"] = [PlatformPermissions.BillingView],
        ["/payments/transactions"] = [PlatformPermissions.BillingView],
        ["/payments/zelle"] = [PlatformPermissions.BillingView],
        ["/collections"] = [PlatformPermissions.CollectionsView],
        ["/users"] = [PlatformPermissions.UsersView],
        ["/users/invite"] = [PlatformPermissions.UsersCreate],
        ["/roles"] = [PlatformPermissions.RolesView],
        ["/departments"] = [PlatformPermissions.DepartmentsView],
        ["/audit"] = [PlatformPermissions.AuditView],
        ["/activity"] = [PlatformPermissions.AuditView],
        ["/jobs"] = [PlatformPermissions.JobsView],
        ["/versions"] = [PlatformPermissions.JobsView],
        ["/maintenance"] = [PlatformPermissions.MaintenanceView, PlatformPermissions.MaintenanceManage],
        ["/sales/settings"] = [PlatformPermissions.DiscountsGrant],
        ["/billing/settings"] = [PlatformPermissions.BillingView],
        ["/payments/settings"] = [PlatformPermissions.BillingView],
        ["/sales-feed"] = [PlatformPermissions.BillingView],
        ["/collections/settings"] = [PlatformPermissions.CollectionsView],
        ["/company-data/settings"] = [PlatformPermissions.TenantsDelete],
        ["/legal"] = [PlatformPermissions.LegalView],
        ["/legal/acceptances"] = [PlatformPermissions.LegalView],
        ["/legal/emails"] = [PlatformPermissions.ComplianceView],
        ["/legal/providers"] = [PlatformPermissions.ComplianceView],
        ["/legal/requests"] = [PlatformPermissions.ComplianceView],
        ["/legal/incidents"] = [PlatformPermissions.ComplianceView],
        ["/legal/settings"] = [PlatformPermissions.ComplianceView],
        ["/usage"] = [PlatformPermissions.UsageView],
        // Owner, 2026-12-10: the trial emails' settings moved from Usage to Settings.
        ["/usage/settings"] = [PlatformPermissions.UsageConfigure]
    };
}
