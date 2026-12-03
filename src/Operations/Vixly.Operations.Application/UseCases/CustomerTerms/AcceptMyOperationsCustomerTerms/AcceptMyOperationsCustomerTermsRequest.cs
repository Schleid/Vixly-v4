namespace Vixly.Operations.Application.UseCases.CustomerTerms.AcceptMyOperationsCustomerTerms;

// =========================================================
// FILE: AcceptMyOperationsCustomerTermsRequest.cs
//
// PURPOSE:
// The signed-in customer accepts the company's terms in effect (owner, 2026-11-25).
//
// RESPONSIBILITIES:
// - Carry the caller's input
//
// IMPORTANT NOTES:
// - Validated by the use case and the domain
// =========================================================
public sealed class AcceptMyOperationsCustomerTermsRequest
{
    public string SessionToken { get; init; } = string.Empty;

    public Guid DocumentId { get; init; }

    public string? Language { get; init; }
}
