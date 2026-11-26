namespace Vixly.Operations.Domain.Billing;

// =========================================================
// FILE: OperationsAccountPaymentChannel.cs
//
// PURPOSE:
// Where a payment on a credit account was received (owner, 2026-11-11).
//
// RESPONSIBILITIES:
// - Name the staff desk or the customer's portal
//
// IMPORTANT NOTES:
// - Stored as a number; never renumber
// =========================================================
public enum OperationsAccountPaymentChannel
{
    Staff = 1,
    Portal = 2
}
