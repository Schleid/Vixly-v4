namespace Vixly.Operations.Domain.Billing;

// =========================================================
// FILE: OperationsInvoiceKind.cs
//
// PURPOSE:
// What an invoice is for (Slice 5F, F-1 and I-1).
//
// RESPONSIBILITIES:
// - Name the kinds
//
// IMPORTANT NOTES:
// - Stored as numbers; never renumber
// =========================================================
public enum OperationsInvoiceKind
{
    // A shipment, with its charges, insurance and supplies.
    Shipment = 1,

    // An order of supplies on its own.
    SupplyOrder = 2,

    // Slice 7 step 2 (R-4, R-10): a shipment's destination charges and storage, billed at the pickup counter.
    Destination = 3,

    // Credit accounts (owner, 2026-11-11): the month's interest on a credit account's overdue charges, charged to the account.
    Interest = 4,

    // Door pickup (owner, 2026-12-02): the pickup fee the driver collected at the door, when the company's policy says so.
    DoorPickup = 5
}
