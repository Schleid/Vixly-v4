namespace Vixly.Operations.Application.UseCases.CustomerTerms.GetMyOperationsCustomerTerms;

// =========================================================
// FILE: GetMyOperationsCustomerTermsRequest.cs
//
// PURPOSE:
// The company's terms in effect, for the signed-in customer (owner, 2026-11-25).
//
// RESPONSIBILITIES:
// - Carry the caller's input
//
// IMPORTANT NOTES:
// - Validated by the use case and the domain
// =========================================================
public sealed class GetMyOperationsCustomerTermsRequest
{
    public string SessionToken { get; init; } = string.Empty;
}
