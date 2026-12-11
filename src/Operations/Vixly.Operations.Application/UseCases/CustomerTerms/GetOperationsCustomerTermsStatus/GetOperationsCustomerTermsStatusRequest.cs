namespace Vixly.Operations.Application.UseCases.CustomerTerms.GetOperationsCustomerTermsStatus;

// =========================================================
// FILE: GetOperationsCustomerTermsStatusRequest.cs
//
// PURPOSE:
// A customer's acceptance of the company's terms, for staff (owner, 2026-11-25).
//
// RESPONSIBILITIES:
// - Carry the caller's input
//
// IMPORTANT NOTES:
// - Validated by the use case and the domain
// =========================================================
public sealed class GetOperationsCustomerTermsStatusRequest
{
    public Guid CustomerId { get; init; }
}
