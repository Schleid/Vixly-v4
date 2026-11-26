namespace Vixly.Operations.Application.UseCases.Credit.GetOperationsAccountPaymentDesk;

// =========================================================
// FILE: GetOperationsAccountPaymentDeskRequest.cs
//
// PURPOSE:
// Read what the cashier needs to receive a payment on a credit account (credit accounts, owner, 2026-11-11, section 4).
//
// RESPONSIBILITIES:
// - Carry the caller's input
//
// IMPORTANT NOTES:
// - Read only
// =========================================================
public sealed class GetOperationsAccountPaymentDeskRequest
{
    public Guid CustomerId { get; init; }
}
