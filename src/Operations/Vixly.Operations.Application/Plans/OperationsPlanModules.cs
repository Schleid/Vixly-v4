using Vixly.Operations.Application.Ports;
using Vixly.Operations.Domain.Access;

namespace Vixly.Operations.Application.Plans;

// =========================================================
// FILE: OperationsPlanModules.cs
//
// PURPOSE:
// The Operations modules a plan may leave out (Vixly Lite, owner 2026-10-30), with what each one withholds.
//
// RESPONSIBILITIES:
// - Name the modules by their Platform feature code
// - Give the permissions and the staff pages a module withholds when the plan leaves it out
//
// IMPORTANT NOTES:
// - Every plan before Lite includes every module (Platform migration PlanModules); a company without a subscription keeps them all
// - Door pickup (2026-12-02) is the exception: no plan had it, so it is off until an administrator adds it to the company's plan
// - Withheld permissions are refused everywhere, the Owner included; pages are hidden from the menu and answer "not found"
// - Data is never deleted: a company that changes plan finds everything again
// =========================================================
public static class OperationsPlanModules
{
    public const string CustomerPortal = "customer_portal";

    public const string Insurance = "insurance";

    public const string CreditAccounts = "credit_accounts";

    public const string Supplies = "supplies";

    public const string HomeDelivery = "home_delivery";

    public const string SupportDesk = "support_desk";

    public const string Payables = "payables";

    // Owner, 2026-12-02: door pickup is sold as a plan feature. Unlike the Lite modules, no plan had it before: it is off until an administrator adds it to a plan.
    public const string DoorPickup = "door_pickup";

    public static IReadOnlyList<string> All { get; } = new[] { CustomerPortal, Insurance, CreditAccounts, Supplies, HomeDelivery, SupportDesk, Payables, DoorPickup };

    private static readonly Dictionary<string, string[]> Permissions = new(StringComparer.Ordinal)
    {
        // Owner, 2026-11-26: customers accept the company's terms on the portal only, so the terms go with it.
        [CustomerPortal] = new[] { OperationsPermissions.CustomerTermsManage },
        [Insurance] = new[] { OperationsPermissions.InsuranceView, OperationsPermissions.InsuranceManage, OperationsPermissions.ClaimsHandle, OperationsPermissions.ClaimsApprove },
        [CreditAccounts] = new[] { OperationsPermissions.CustomersCredit },
        [Supplies] = new[] { OperationsPermissions.SuppliesStock },
        [HomeDelivery] = new[] { OperationsPermissions.DeliveryPlan, OperationsPermissions.DeliveryDrive },
        [SupportDesk] = new[] { OperationsPermissions.SupportLookup },
        [Payables] = new[] { OperationsPermissions.CostsView, OperationsPermissions.BillsEnter, OperationsPermissions.BillsApprove },
        [DoorPickup] = new[] { OperationsPermissions.DoorPickupsManage }
    };

    // Staff pages of each module, also those shared with other permissions (settings, configuration).
    private static readonly Dictionary<string, string[]> Pages = new(StringComparer.Ordinal)
    {
        [CustomerPortal] = new[] { "/staff/settings/terms" },
        [Insurance] = new[] { "/staff/insurance", "/staff/claims" },
        [CreditAccounts] = new[] { "/staff/credit", "/staff/settings/credit" },
        [Supplies] = new[] { "/staff/supplies" },
        [HomeDelivery] = new[] { "/staff/delivery", "/staff/drive", "/staff/settings/delivery" },
        [SupportDesk] = new[] { "/staff/support", "/staff/tickets" },
        [Payables] = new[] { "/staff/bills", "/staff/profit" },
        [DoorPickup] = new[] { "/staff/settings/door-pickup", "/staff/pickups" }
    };

    public static IReadOnlySet<string> WithheldPermissions(OperationsPlanFeatures features)
    {
        ArgumentNullException.ThrowIfNull(features);
        return features.ModulesOff.Where(Permissions.ContainsKey).SelectMany(module => RoutesOnly(features, module) ? Array.Empty<string>() : Permissions[module])
            .ToHashSet(StringComparer.Ordinal);
    }

    public static IReadOnlyList<string> HiddenPages(OperationsPlanFeatures features)
    {
        ArgumentNullException.ThrowIfNull(features);
        return features.ModulesOff.Where(Pages.ContainsKey).SelectMany(module => RoutesOnly(features, module) ? RoutesOnlyHidden : Pages[module]).ToArray();
    }

    // Door pickup step 3 (design section 4.9): a plan with door pickup but without home delivery keeps the routes, for pickup stops only; the delivery settings stay hidden.
    private static readonly string[] RoutesOnlyHidden = { "/staff/settings/delivery" };

    private static bool RoutesOnly(OperationsPlanFeatures features, string module) =>
        module == HomeDelivery && !features.ModulesOff.Contains(DoorPickup);

    // A page and everything under it ("/staff/credit" hides "/staff/credit/123", never "/staff/credits").
    public static bool Hides(IEnumerable<string> pages, string path)
    {
        ArgumentNullException.ThrowIfNull(pages);
        return path is not null && pages.Any(page => path.Equals(page, StringComparison.OrdinalIgnoreCase) || path.StartsWith(page + "/", StringComparison.OrdinalIgnoreCase));
    }
}
