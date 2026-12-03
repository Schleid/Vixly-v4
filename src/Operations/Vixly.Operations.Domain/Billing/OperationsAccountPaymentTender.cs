namespace Vixly.Operations.Domain.Billing;

// =========================================================
// FILE: OperationsAccountPaymentTender.cs
//
// PURPOSE:
// One way the customer paid in an account payment (owner, 2026-11-11): its method, amount, cash handed over and reference.
//
// RESPONSIBILITIES:
// - Carry the line as received, for the receipt
//
// IMPORTANT NOTES:
// - The money itself is recorded on the invoices' payments it was split into (OperationsPayment.TakeOnAccount)
// =========================================================
public sealed record OperationsAccountPaymentTender(OperationsPaymentMethod Method, decimal Amount, decimal? CashGiven, string? Reference)
{
    public decimal? Change => Method == OperationsPaymentMethod.Cash && CashGiven is { } given ? given - Amount : null;
}
