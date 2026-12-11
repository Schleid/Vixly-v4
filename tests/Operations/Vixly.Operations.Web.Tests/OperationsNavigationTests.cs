using Vixly.Operations.Web.Components.Editor;

namespace Vixly.Operations.Web.Tests;

// =========================================================
// FILE: OperationsNavigationTests.cs
//
// PURPOSE:
// Proves the chapters of the staff menu and where the setup pages sit (owner, 2026-11-04).
//
// RESPONSIBILITIES:
// - Settings is its own chapter, just above Technical, with every page set up once
// - Staff, Roles and Company stay in Back Office; every page is in the menu once
//
// IMPORTANT NOTES:
// - Reads the menu list itself; which items a person sees is proven by the HTTP tests
// =========================================================
public sealed class OperationsNavigationTests
{
    [Fact]
    public void Settings_IsItsOwnChapter_JustAboveTechnical()
    {
        Assert.Equal(new[] { "front_office", "warehouse_operations", "back_office", "operations_setup", "support", "settings", "legal", "technical" },
            OperationsNavigation.Groups.Select(group => group.Key));

        // Owner, 2026-12-03: the legal chapter, with Terms and privacy moved from Settings.
        Assert.Equal(new[] { "customer_terms", "data_requests", "legal_settings", "staff_documents", "retention", "legal_emails" }, Items("legal"));

        Assert.Equal(new[]
            {
                "settings", "invoice_settings", "payment_settings", "employee_discounts", "credit_settings", "pickup_settings", "delivery_settings", "email_settings", "door_pickup",
                "bundle_settings", "event_settings", "inspection_setup", "report_settings", "training_data"
            },
            Items("settings"));
    }

    [Fact]
    public void FrontOffice_IsTheDesk_BackOfficeTheRecords_AndSetupItsOwnChapter_EveryPageListedOnce()
    {
        // Owner, 2026-12-10.
        Assert.Equal(new[] { "workspace", "counter", "quotes", "cashier", "pickup" }, Items("front_office"));
        Assert.Equal(new[] { "customers", "shipments", "invoices", "verify", "credit", "credit_requests", "bills", "profit", "reports" }, Items("back_office"));
        Assert.Equal(new[] { "locations", "services", "item_catalogue", "charges", "supplies", "carriers", "insurance", "staff", "roles", "company" }, Items("operations_setup"));
        Assert.DoesNotContain(Items("back_office"), section => section.EndsWith("_settings", StringComparison.Ordinal) || section is "settings" or "inspection_setup");

        string[] urls = OperationsNavigation.Groups.SelectMany(group => group.Items).Select(item => item.Url).ToArray();
        Assert.Equal(urls.Length, urls.Distinct(StringComparer.Ordinal).Count());
    }

    private static string[] Items(string group) =>
        OperationsNavigation.Groups.Single(chapter => chapter.Key == group).Items.Select(item => item.Section).ToArray();
}
