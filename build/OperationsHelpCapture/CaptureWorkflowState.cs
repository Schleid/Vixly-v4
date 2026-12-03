using System.Reflection;
using Vixly.Operations.Domain.Billing;
using Vixly.Operations.Domain.Locations;

namespace Vixly.OperationsHelpCapture;

// =========================================================
// FILE: CaptureWorkflowState.cs
// PURPOSE:
// Selects coherent fictional states for the documented actions.
// RESPONSIBILITIES:
// - Expose the actual form for each screenshot's intended step.
// IMPORTANT NOTES:
// - Display samples only; never submit these forms as real work.
// =========================================================
public static class CaptureWorkflowState
{
    public static void Configure(string slug, Type component, Dictionary<string, object?> p)
    {
        var receiving = CaptureWarehouseData.Create()[0];
        if (p.ContainsKey("WarehouseId")) p["WarehouseId"] = receiving.Id;
        var destination = OperationsWarehouse.Create(CaptureSample.Tenant, CaptureSample.Record,
            new("PAP", "Port-au-Prince pickup point", OperationsPostalAddress.Create("20 Example Road", null,
                "Port-au-Prince", null, "HT0000", "HT"), null, null, null, false), OperationsWarehouseRoles.PickupPoint, false, CaptureSample.Now);
        foreach (PropertyInfo property in component.GetProperties())
        {
            if (!p.ContainsKey(property.Name)) continue;
            if (property.PropertyType == typeof(OperationsWarehouse)) p[property.Name] = property.Name == "Destination" ? destination : receiving;
            if (property.PropertyType == typeof(IReadOnlyList<OperationsWarehouse>)) p[property.Name] = property.Name == "Destinations" ? new[] { destination } : new[] { receiving, destination };
        }
        if (p.TryGetValue("Origins", out object? origins) && origins is Array choices && choices.Length > 0)
            Put(choices.GetValue(0)!, ("Id", receiving.Id), ("Name", "MIA · Miami receiving warehouse"));
        if (p.TryGetValue("Here", out object? here) && here is not null)
            Put(here, ("Code", "PAP"), ("Name", "Port-au-Prince pickup point"), ("ClearsCustoms", true));
        if (p.TryGetValue("Parcel", out object? parcel) && parcel is not null)
            Put(parcel, ("Number", "PK-DEMO-001"), ("CustomerCode", "C00001"), ("CustomerName", "Ana Pierre"), ("DeclaredContents", "2 cotton shirts"));
        if (p.TryGetValue("Bundle", out object? bundle) && bundle is not null)
            Put(bundle, ("Number", "BD-DEMO-001"), ("ParcelCount", 1), ("TypeName", "Box"), ("ServiceCode", "air_standard"));
        if (p.TryGetValue("Shipment", out object? shipment) && shipment is not null)
            Put(shipment, ("Number", "SH-DEMO-001"), ("ParcelCount", 2), ("Entered", 0), ("CreatedAtCounter", true), ("HasInstructions", true), ("CanServe", true));
        if (p.TryGetValue("Drawer", out object? drawer) && drawer is not null)
            Put(drawer, ("Float", 20m), ("CashIn", 30m), ("CashOut", 0m), ("Status", "Open"));
        if (p.TryGetValue("Inspection", out object? inspection) && inspection is not null) Put(inspection, ("Status", "InProgress"));
        if (p.TryGetValue("Ticket", out object? ticket) && ticket is not null)
            Put(ticket, ("Number", "TK-DEMO-001"), ("Topic", "Package"), ("CarrierTrackingNumber", "DEMO-PACKAGE-001"));
        if (slug is "refunds" && p["Invoice"] is OperationsInvoice invoice)
            CaptureSample.Set(invoice, ("PaidTotal", 10m), ("CreditedTotal", 4m));
        if (p.ContainsKey("Methods")) p["Methods"] = new[] { OperationsPaymentMethod.Cash, OperationsPaymentMethod.BankTransfer };
        if (component.Name == "VerifyPaymentsPage") p["Payments"] = new[] { CapturePaymentData.Pending() };
        if (component.Name == "CompanyPage") CaptureCompletionScenes.Configure("company", p);
        if (component.Name == "ReportPage") CaptureCompletionScenes.Configure("report-run", p);
        if (component.Name == "ScanPage") p["Station"] =
            Vixly.Operations.Application.UseCases.Receiving.GetOperationsScanStation.GetOperationsScanStationResponse.Success(
                new[] { receiving }, receiving.Id, [],
                new[] { new Vixly.Operations.Application.Receiving.OperationsDeliverySummary(CaptureSample.Record, receiving.Id, "UPS", CaptureSample.Now, 0) });
        if (component.Name == "SupportPage") { p["Asked"] = true; p["CallerToken"] = "fictional-capture-only"; }
        if (component.Name == "ForwardPage") p["Groups"] = new[]
        {
            new Vixly.Operations.Application.Bundles.OperationsForwardGroup(destination.Id, "PAP", "Port-au-Prince", "air_standard",
                new[] { new Vixly.Operations.Application.Bundles.OperationsForwardItem(CaptureSample.Record, "PK-DEMO-001", "SH-DEMO-001", 1, 0.454m, CaptureSample.Now) }, [])
        };
        if (p.TryGetValue("Desk", out object? desk) && desk is not null)
            Put(desk, ("Warehouses", new[] { receiving }), ("Methods", new[] { OperationsPaymentMethod.Cash, OperationsPaymentMethod.BankTransfer }));
        if (component.Name == "TrainingDataPage") { p["Run"] = null; p["Empty"] = true; p["Slug"] = "training-demo"; }
        if (component.Name == "WorkspacePage") p["Checklist"] = new[]
        {
            new Vixly.Operations.Application.Settings.OperationsSetupItem("settings", false, "/staff/settings"),
            new Vixly.Operations.Application.Settings.OperationsSetupItem("branch", false, "/staff/locations"),
            new Vixly.Operations.Application.Settings.OperationsSetupItem("services", false, "/staff/services"),
            new Vixly.Operations.Application.Settings.OperationsSetupItem("site", false, "/staff/site"),
            new Vixly.Operations.Application.Settings.OperationsSetupItem("staff", false, "/staff/people")
        };
        if (p.TryGetValue("Sale", out object? sale) && sale is not null && sale.GetType().GetProperty("Lines")?.GetValue(sale) is System.Collections.IList lines)
        {
            Type lineType = CaptureModelSamples.Type("OperationsSupplySaleLine");
            object line = CaptureModelSamples.Make(lineType);
            Put(line, ("Quantity", 2), ("UnitPrice", 5m), ("Gross", 10m));
            lines.Add(line);
            if (p.ContainsKey("Changeable")) p["Changeable"] = true;
        }
        if (p.ContainsKey("Customer")) p["Standing"] = p.GetValueOrDefault("Standing");
        // Remove helper values that are not component parameters.
        foreach (string name in p.Keys.Where(name => component.GetProperty(name)?.GetCustomAttribute<Microsoft.AspNetCore.Components.ParameterAttribute>() is null).ToArray()) p.Remove(name);
    }

    private static void Put(object model, params (string Name, object? Value)[] values)
    {
        foreach (var item in values)
        {
            PropertyInfo? property = model.GetType().GetProperty(item.Name);
            if (property?.CanWrite == true) CaptureSample.Set(model, item);
        }
    }
}
