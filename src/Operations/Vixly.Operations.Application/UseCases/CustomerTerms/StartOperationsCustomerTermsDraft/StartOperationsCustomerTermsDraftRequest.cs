using Vixly.Operations.Application.CustomerTerms;
using Vixly.Operations.Domain.CustomerTerms;

namespace Vixly.Operations.Application.UseCases.CustomerTerms.StartOperationsCustomerTermsDraft;

// =========================================================
// FILE: StartOperationsCustomerTermsDraftRequest.cs
//
// PURPOSE:
// Start a new version of the terms or privacy notice (owner, 2026-11-25).
//
// RESPONSIBILITIES:
// - Carry the caller's input
//
// IMPORTANT NOTES:
// - Validated by the use case and the domain
// =========================================================
public sealed class StartOperationsCustomerTermsDraftRequest
{
    public OperationsCustomerTermsKind Kind { get; init; }

    public string? Version { get; init; }

    public OperationsCustomerTermsStart From { get; init; }

    // The company website's address, written into the starting text.
    public string? Website { get; init; }
}
