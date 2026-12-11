using Vixly.Operations.Web.Features.Help;

namespace Vixly.Operations.Web.Tests;

// =========================================================
// FILE: OperationsHelpTestCatalogue.cs
//
// PURPOSE:
// Supplies the mapped setup route templates to content tests.
//
// RESPONSIBILITIES:
// - Keep test readers independent of a database and HTTP host.
//
// IMPORTANT NOTES:
// - HTTP startup tests separately validate against real endpoints.
// - Add a route here when an article names a new page.
// =========================================================
internal static class OperationsHelpTestCatalogue
{
    public static OperationsHelpCatalogue Create() => new(new HashSet<string>
    {
        "/staff/activity",
        "/staff/arrivals",
        "/staff/arrivals/{dispatchId:guid}",
        "/staff/arrivals/discrepancies",
        "/staff/audit",
        "/staff/bills",
        "/staff/bills/{billId:guid}",
        "/staff/bills/new",
        "/staff/bundles",
        "/staff/bundles/{bundleId:guid}",
        "/staff/bundles/{bundleId:guid}/fill",
        "/staff/bundles/boxes",
        "/staff/bundles/boxes/{boxId:guid}",
        "/staff/bundles/fill",
        "/staff/cashier",
        "/staff/cashier/drawers",
        "/staff/cashier/drawers/{drawerId:guid}",
        "/staff/cashier/invoices/{invoiceId:guid}",
        "/staff/cashier/verify",
        "/staff/company", "/staff/company/export",
        "/staff/credit",
        "/staff/credit/charges",
        "/staff/credit/customers/{customerId:guid}",
        "/staff/delivery",
        "/staff/devices",
        "/staff/devices/{deviceId:guid}",
        "/staff/dispatches",
        "/staff/dispatches/{dispatchId:guid}",
        "/staff/drive",
        "/staff/events",
        "/staff/events/{kind}/{id:guid}",
        "/staff/invoices",
        "/staff/invoices/{invoiceId:guid}",
        "/staff/invoices/credits",
        "/staff/legal",
        "/staff/people",
        "/staff/people/{userId:guid}",
        "/staff/pickup",
        "/staff/pickup/{shipmentId:guid}",
        "/staff/profit",
        "/staff/reports",
        "/staff/reports/{key}",
        "/staff/roles",
        "/staff/roles/{roleId:guid}",
        "/staff/roles/new",
        "/staff/settings/api/",
        "/staff/settings/messages/",
        "/staff/settings/reports",
        "/staff/supplies/stock",
        "/staff/vendors",
        "/staff", "/staff/account", "/staff/settings", "/staff/locations", "/staff/services", "/staff/charges",
        "/staff/locations/branch/{branchId:guid?}", "/staff/locations/warehouse/{warehouseId:guid?}",
        "/staff/locations/warehouse/{warehouseId:guid}/storage", "/staff/locations/warehouse/{warehouseId:guid}/printers/",
        "/staff/insurance/", "/staff/inspection/setup", "/staff/settings/invoices", "/staff/settings/payments",
        "/staff/settings/credit", "/staff/settings/bundles", "/staff/settings/events", "/staff/settings/pickup",
        "/staff/settings/delivery", "/staff/settings/email", "/staff/legal/requests", "/staff/legal/requests/{requestId:guid}", "/staff/legal/settings", "/staff/legal/retention", "/staff/legal/staff-documents", "/staff/notice", "/staff/legal/emails", "/staff/settings/door-pickup", "/staff/pickups/", "/staff/pickups/new", "/staff/supplies", "/staff/supplies/{supplyId:guid}",
        "/staff/carriers", "/staff/carriers/{carrierId:guid}",
        "/staff/billing", "/staff/customers", "/staff/customers/new", "/staff/items", "/staff/settings/items",
        "/staff/site", "/staff/site/testimonials", "/staff/support", "/staff/support/requests", "/staff/tickets/", "/staff/claims/",
        "/staff/forward", "/staff/settings/employee-discounts", "/staff/settings/training-data", "/staff/settings/terms", "/staff/settings/terms/acceptances",
        "/staff/receiving", "/staff/scan", "/staff/parcels", "/staff/parcels/unidentified",
        "/staff/parcels/incoming", "/staff/parcels/labels", "/staff/parcels/counts/",
        "/staff/inspection", "/staff/inspection/{parcelId:guid}", "/staff/inspection/queue",
        "/staff/inspection/queue/{inspectionId:guid}", "/staff/holds", "/staff/counter/",
        "/staff/screens", "/staff/quotes", "/staff/shipments/", "/staff/customers/{customerId:guid}",
        "/staff/parcels/{parcelId:guid}", "/staff/shipments/{shipmentId:guid}",
        "/staff/parcels/counts/{countId:guid}", "/staff/counter/customers/{customerId:guid}",
        "/staff/counter/shipments/{shipmentId:guid}"
    });
}
