namespace Vixly.Operations.Application.Billing;

// =========================================================
// FILE: OperationsAccountReceiptLine.cs
//
// PURPOSE:
// One invoice a payment on a credit account went to (credit accounts, owner, 2026-11-11, A-4).
//
// RESPONSIBILITIES:
// - Carry the invoice, what the payment put on it and what is still owed on it
//
// IMPORTANT NOTES:
// - Interest lines come first (package 4)
// =========================================================
public sealed record OperationsAccountReceiptLine(Guid InvoiceId, string InvoiceNumber, string Reference, bool Interest, decimal Paid, decimal Left, bool Waiting);
