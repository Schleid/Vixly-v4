using Vixly.Operations.Domain.Billing;
using Vixly.Operations.Domain.Charges;

namespace Vixly.OperationsHelpCapture;

// =========================================================
// FILE: CapturePaymentData.cs
// PURPOSE:
// Makes an in-memory example for payment-verification controls.
// RESPONSIBILITIES:
// - Use the normal domain factories with explicitly fictional data.
// IMPORTANT NOTES:
// - No payment provider, repository, account or write is involved.
// =========================================================
public static class CapturePaymentData
{
    public static OperationsInvoice Invoice()
    {
        Guid id = Guid.Parse("44444444-4444-4444-8444-444444444444");
        DateTimeOffset now = DateTimeOffset.Parse("2026-11-11T12:00:00Z", System.Globalization.CultureInfo.InvariantCulture);
        OperationsInvoiceLine line = new(OperationsChargeLineKind.Insurance, null, null, null, null,
            1m, null, 10m, 10m, 0m, 0m, OperationsTaxKind.Insurance, false);
        OperationsInvoice invoice = OperationsInvoice.Issue(id, "DEMO-INVOICE", new(OperationsInvoiceKind.Shipment,
            id, id, id, null, "DEMO-SHIPMENT", null, null, "USD", "en",
            new("Bluewater Shipping", null, "Demo warehouse", "DEMO", "Demo customer", null,
                "+13055550100", "customer@bluewater.example"), [line], null, false, OperationsTaxRates.None,
            "Fictional capture only"), new(2026, 11, 11), now);
        return invoice;
    }

    public static OperationsPayment Pending() => OperationsPayment.Report(CaptureSample.Tenant, Invoice(), "DEMO-PAYMENT",
        OperationsPaymentMethod.BankTransfer, "DEMO-REFERENCE", false, CaptureSample.Record, CaptureSample.Now);
}
