namespace Vixly.Operations.Application.UseCases.Credit.GetOperationsAccountPayment;

// =========================================================
// FILE: GetOperationsAccountPaymentRequest.cs
//
// PURPOSE:
// Read a payment on a credit account, its receipt, or the receipt as a PDF (credit accounts, owner, 2026-11-11, section 5).
//
// RESPONSIBILITIES:
// - Carry the caller's input
//
// IMPORTANT NOTES:
// - Pdf: draw the receipt in the customer's language
// =========================================================
public sealed class GetOperationsAccountPaymentRequest
{
    public Guid AccountPaymentId { get; init; }

    public bool Pdf { get; init; }
}
