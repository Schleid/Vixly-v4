namespace Vixly.Operations.Application.UseCases.CustomerTerms.GetOperationsCustomerTermsProof;

// =========================================================
// FILE: GetOperationsCustomerTermsProofRequest.cs
//
// PURPOSE:
// The signature or the scanned paper kept with an acceptance recorded at the counter, opened from the Acceptances tab (owner, 2026-11-26).
//
// RESPONSIBILITIES:
// - Carry the caller’s input
//
// IMPORTANT NOTES:
// - Validated by the use case
// =========================================================
public sealed class GetOperationsCustomerTermsProofRequest
{
    public Guid AcceptanceId { get; init; }
}
