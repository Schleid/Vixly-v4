using Vixly.Operations.Domain.Billing;
using Vixly.Operations.Domain.Customers;

namespace Vixly.Operations.Application.Billing;

// =========================================================
// FILE: OperationsAccountReceipt.cs
//
// PURPOSE:
// The receipt of a payment on a credit account (credit accounts, owner, 2026-11-11, section 5).
//
// RESPONSIBILITIES:
// - Carry the company, the customer, the payment, what it paid, the balance before and after, and what is available now
//
// IMPORTANT NOTES:
// - Read only; drawn by IOperationsLabelRenderer.RenderAccountReceipt
// =========================================================
public sealed record OperationsAccountReceipt(string CompanyName, string WarehouseName, OperationsCustomer Customer, OperationsAccountPayment Payment,
    IReadOnlyList<OperationsAccountReceiptLine> Lines, decimal BalanceAfter, decimal? Available, DateOnly Day, IReadOnlyDictionary<OperationsPaymentMethod, string> OtherNames)
{
    // Zelle or a bank transfer waits until someone sees the money arrive (P-6).
    public bool Waiting => Lines.Any(line => line.Waiting);
}
