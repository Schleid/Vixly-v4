namespace Vixly.Operations.Application.UseCases.CustomerTerms.GetMyOperationsCustomerTermsAccepted;

// =========================================================
// FILE: GetMyOperationsCustomerTermsAcceptedRequest.cs
//
// PURPOSE:
// The last version of the company’s terms the signed-in customer accepted, to read again from their profile (owner, 2026-11-26).
//
// RESPONSIBILITIES:
// - Carry the caller’s input
//
// IMPORTANT NOTES:
// - Validated by the use case
// =========================================================
public sealed class GetMyOperationsCustomerTermsAcceptedRequest
{
    public string SessionToken { get; init; } = string.Empty;
}
