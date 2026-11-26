using Vixly.Operations.Application.Company;
using Vixly.Operations.Application.Ports;
using Vixly.Operations.Web.Components.Editor;
using Vixly.Operations.Web.Components.Settings;
using Vixly.Operations.Web.Endpoints;

namespace Vixly.OperationsHelpCapture;

// =========================================================
// FILE: CaptureLicenceScenes.cs
// PURPOSE:
// Supplies fictional plan and licence states for help captures.
// RESPONSIBILITIES:
// - Render current forms without a subscription or device write.
// IMPORTANT NOTES:
// - Development fixture only; no real identity or business ports.
// =========================================================
public static class CaptureLicenceScenes
{
    public static (Type Component, Dictionary<string, object?> Parameters) Build(string scene)
    {
        DateTimeOffset now = new(2026, 11, 19, 12, 0, 0, TimeSpan.Zero);
        Guid planId = Guid.Parse("55555555-5555-4555-8555-555555555555");
        OperationsDevice device = new(CaptureSample.Record, "D-DEMO-001", "Warehouse packing PC", "pc", "active", true,
            "Demo staff", now.AddDays(-20), now, "Demo browser", now.AddDays(-20), "Demo owner");
        if (scene.StartsWith("device", StringComparison.Ordinal))
        {
            if (scene == "device-waiting") device = device with { Status = "release_pending" };
            if (scene == "device-lost") device = device with { Status = "revoked" };
            return (typeof(DeviceDetailPage), new() { ["Device"] = device, ["Company"] = "Bluewater Shipping", ["Block"] = null });
        }
        OperationsSubscription subscription = new("Business", "active", "monthly", 5, 4, 50m, "USD", null, now.AddDays(15), false,
            "BUSINESS", 10m, 50m, 10);
        OperationsPlanOption[] plans = [new(planId, "BUSINESS", "Business", "USD", 10m, 100m, 1, 10),
            new(CaptureSample.Customer, "GROWTH", "Growth", "USD", 15m, 150m, 1, 25)];
        List<OperationsInvoice> invoices = [];
        if (scene == "billing-waiting")
        {
            subscription = subscription with { Pending = new("Business", "monthly", 7, now, 70m) };
            invoices.Add(new(CaptureSample.Record, "INV-DEMO-001", "open", "USD", 10m, 10m, now, now.AddDays(7), false, false, "change"));
        }
        if (scene == "billing-scheduled") subscription = subscription with { Scheduled = new("Business", "monthly", 3, now.AddDays(15), 30m) };
        if (scene == "billing-over-limit") subscription = subscription with { LicenceLimit = 3 };
        OperationsBillingView view = new(subscription, invoices, invoices.Count, [], 0, plans, [device], new(5, 4, scene == "billing-scheduled" ? 3 : null, now.AddDays(15)));
        OperationsPlanPreview? preview = scene == "billing-preview" ? new(planId, "monthly", 7, new("now", "BUSINESS", "monthly", 7, 10m, 70m, 70m, "USD", now)) : null;
        return (typeof(BillingPage), new() { ["View"] = view, ["Preview"] = preview, ["Company"] = "Bluewater Shipping" });
    }
}
