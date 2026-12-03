using Vixly.Operations.Domain.CustomerTerms;

namespace Vixly.Operations.Application.UseCases.CustomerTerms.GetOperationsPublicCustomerTerms;

// =========================================================
// FILE: GetOperationsPublicCustomerTermsRequest.cs
//
// PURPOSE:
// The company's terms or privacy notice for visitors (owner, 2026-11-25).
//
// RESPONSIBILITIES:
// - Carry the caller's input
//
// IMPORTANT NOTES:
// - Validated by the use case and the domain
// =========================================================
public sealed class GetOperationsPublicCustomerTermsRequest
{
    // Null: only whether each is published.
    public OperationsCustomerTermsKind? Kind { get; init; }
}
