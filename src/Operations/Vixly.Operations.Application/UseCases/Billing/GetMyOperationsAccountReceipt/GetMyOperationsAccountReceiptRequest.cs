namespace Vixly.Operations.Application.UseCases.Billing.GetMyOperationsAccountReceipt;

// =========================================================
// FILE: GetMyOperationsAccountReceiptRequest.cs
//
// PURPOSE:
// The receipt of a payment on the customer's own credit account, as a PDF (credit accounts, owner, 2026-11-11, section 5).
//
// RESPONSIBILITIES:
// - Carry the caller's input
//
// IMPORTANT NOTES:
// - Read only
// =========================================================
public sealed class GetMyOperationsAccountReceiptRequest
{
    public string SessionToken { get; init; } = string.Empty;

    public Guid AccountPaymentId { get; init; }
}
