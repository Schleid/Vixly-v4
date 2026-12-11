namespace Vixly.Operations.Application.UseCases.CustomerTerms.GetOperationsCustomerTermsEvidence;

// =========================================================
// FILE: GetOperationsCustomerTermsEvidenceRequest.cs
//
// PURPOSE:
// The signature or the scanned paper of a customer's acceptance (owner, 2026-11-25).
//
// RESPONSIBILITIES:
// - Carry the caller's input
//
// IMPORTANT NOTES:
// - Validated by the use case and the domain
// =========================================================
public sealed class GetOperationsCustomerTermsEvidenceRequest
{
    public Guid CustomerId { get; init; }

    public Guid AcceptanceId { get; init; }
}
