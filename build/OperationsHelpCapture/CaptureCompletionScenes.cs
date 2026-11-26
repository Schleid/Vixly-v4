using Vixly.Operations.Application.Arrivals;
using Vixly.Operations.Application.Company;
using Vixly.Operations.Application.Delivery;
using Vixly.Operations.Application.Ports;
using Vixly.Operations.Application.Reports;
using Vixly.Operations.Application.UseCases.Reports.RunOperationsReport;
using Vixly.Operations.Domain.Branding;
using Vixly.Operations.Domain.Delivery;
using Vixly.Operations.Domain.Settings;
using Vixly.Operations.Web.Components.ApiSettings;
using Vixly.Operations.Web.Components.Arrivals;
using Vixly.Operations.Web.Components.Bundles;
using Vixly.Operations.Web.Components.Cashier;
using Vixly.Operations.Web.Components.Credit;
using Vixly.Operations.Web.Components.Delivery;
using Vixly.Operations.Web.Components.Dispatch;
using Vixly.Operations.Web.Components.Editor;
using Vixly.Operations.Web.Components.Events;
using Vixly.Operations.Web.Components.Invoices;
using Vixly.Operations.Web.Components.Payables;
using Vixly.Operations.Web.Components.Pickup;
using Vixly.Operations.Web.Components.Reports;
using Vixly.Operations.Web.Components.Settings;
using Vixly.Operations.Web.Components.Staff;
using Vixly.Operations.Web.Components.Supplies;
using Vixly.Operations.Web.Components.Texts;

namespace Vixly.OperationsHelpCapture;

// =========================================================
// FILE: CaptureCompletionScenes.cs
// PURPOSE:
// Supplies read-only fictional task pages for the remaining help.
// RESPONSIBILITIES:
// - Select real components and explicit fictional parameters.
// IMPORTANT NOTES:
// - No records are saved; no handlers for these forms exist here.
// =========================================================
public static class CaptureCompletionScenes
{
    public static IReadOnlyDictionary<string, Type> Types { get; } = new Dictionary<string, Type>
    {
        ["cashier"] = typeof(CashierPage), ["drawers"] = typeof(CashDrawersPage),
        ["verify"] = typeof(VerifyPaymentsPage), ["invoices"] = typeof(InvoicesPage),
        ["credit"] = typeof(CreditAccountsPage), ["supplies"] = typeof(SupplyStockPage),
        ["bills"] = typeof(BillsPage), ["profit"] = typeof(ProfitPage),
        ["bundles"] = typeof(BundlesPage), ["fill"] = typeof(FillBundlePage),
        ["boxes"] = typeof(RepackBoxesPage), ["dispatch"] = typeof(DispatchesPage),
        ["events"] = typeof(EventsPage), ["arrivals"] = typeof(ArrivalsPage),
        ["discrepancies"] = typeof(DiscrepanciesPage), ["pickup"] = typeof(PickupsPage),
        ["deliveries"] = typeof(DeliveriesPage), ["drive"] = typeof(DrivePage),
        ["staff"] = typeof(StaffListPage), ["roles"] = typeof(RoleFormPage),
        ["devices"] = typeof(DevicesPage), ["company"] = typeof(CompanyPage),
        ["billing"] = typeof(BillingPage), ["legal"] = typeof(LegalPage),
        ["audit"] = typeof(AuditPage), ["activity"] = typeof(ActivityPage),
        ["website"] = typeof(SiteEditorPage), ["texts"] = typeof(TextSettingsPage),
        ["api"] = typeof(ApiSettingsPage), ["reports"] = typeof(ReportsPage),
        ["report-run"] = typeof(ReportPage), ["report-rules"] = typeof(ReportRulesPage)
    };

    public static void Configure(string scene, Dictionary<string, object?> parameters)
    {
        var warehouses = CaptureWarehouseData.Create();
        var destination = Vixly.Operations.Domain.Locations.OperationsWarehouse.Create(
            Guid.Parse("11111111-1111-4111-8111-111111111111"), Guid.Parse("22222222-2222-4222-8222-222222222222"),
            new("PAP", "Demo destination warehouse", Vixly.Operations.Domain.Locations.OperationsPostalAddress.Create(
                "20 Example Road", null, "Port-au-Prince", null, "HT0000", "HT"), null, null, null, false),
            Vixly.Operations.Domain.Locations.OperationsWarehouseRoles.PickupPoint, false,
            DateTimeOffset.Parse("2026-11-11T12:00:00Z", System.Globalization.CultureInfo.InvariantCulture));
        Guid id = warehouses[0].Id;
        DateOnly day = new(2026, 11, 11);
        switch (scene)
        {
            case "drawers": parameters["Warehouses"] = warehouses; break;
            case "verify": parameters["Payments"] = new[] { CapturePaymentData.Pending() }; break;
            case "supplies":
                parameters["Warehouse"] = warehouses[0]; parameters["Warehouses"] = warehouses;
                parameters["AllWarehouses"] = warehouses; break;
            case "credit": parameters["CreditOn"] = true; parameters["CurrencyCode"] = "USD"; break;
            case "bills": parameters["CanEnter"] = true; parameters["CurrencyCode"] = "USD"; break;
            case "profit": parameters["From"] = day.AddMonths(-1); parameters["To"] = day; break;
            case "bundles":
                parameters["Warehouses"] = warehouses; parameters["AllWarehouses"] = warehouses.Append(destination).ToArray();
                parameters["ManageWarehouses"] = new[] { id }; parameters["Services"] = new[] { "air_standard" }; break;
            case "dispatch":
                parameters["Warehouses"] = warehouses; parameters["Destinations"] = new[] { destination };
                parameters["Services"] = new[] { "air_standard" }; break;
            case "arrivals": case "pickup": case "deliveries":
                parameters["Warehouses"] = new[] { new OperationsArrivalPlace(id, "MIA", "Demo warehouse", true),
                    new OperationsArrivalPlace(Guid.Parse("33333333-3333-4333-8333-333333333333"), "PAP", "Demo destination", true) };
                parameters["WarehouseId"] = id;
                if (scene == "deliveries") parameters["Today"] = day;
                break;
            case "drive":
                parameters["Routes"] = new[] { new OperationsDeliveryRouteRow(id, "DEMO-ROUTE", day,
                    "Demo driver", OperationsRouteStatus.Planned, 2, 0, 0m) }; break;
            case "staff": parameters["CanInvite"] = true; break;
            case "roles": parameters["Name"] = "Demo receiving team"; break;
            case "company":
                parameters["View"] = new OperationsCompanyView(new OperationsCompany("DEMO",
                    new("Bluewater Shipping Demo", "Bluewater Shipping", "office@bluewater.example", "+13055550100",
                        new("10 Example Way", null, "Doral", "FL", "33100", "US")), "en", "America/New_York", []), null, true, true); break;
            case "billing": parameters["View"] = new OperationsBillingView(null, [], 0, [], 0); break;
            case "legal": parameters["IsOwner"] = true; parameters["Status"] = new OperationsLegalStatus("due", null, false,
                new(id, "DEMO", "en", "fictional-document-hash", "Demonstration terms only", [])); break;
            case "website": parameters["Draft"] = OperationsBrandSettings.Initial("Bluewater Shipping"); break;
            case "texts": case "api": parameters["InPlan"] = true; parameters["CanEdit"] = true; break;
            case "reports": parameters["Reports"] = OperationsReportCatalog.All; break;
            case "report-run":
                var report = OperationsReportCatalog.Find("activity")!;
                parameters["Run"] = RunOperationsReportResponse.Success(report,
                    new([], report.Columns.Select(_ => (decimal?)0m).ToArray()), null, day.AddMonths(-1), day,
                    null, null, OperationsReportGrain.Day, OperationsReportDimension.Period, null, 30, [], false, "USD", OperationsWeightUnit.Pound);
                break;
            case "report-rules": parameters["CanEdit"] = true; break;
        }
    }
}
