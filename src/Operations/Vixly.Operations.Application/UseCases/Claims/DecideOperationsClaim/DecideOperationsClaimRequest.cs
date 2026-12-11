using Vixly.Operations.Domain.Claims;

namespace Vixly.Operations.Application.UseCases.Claims.DecideOperationsClaim;

// =========================================================
// FILE: DecideOperationsClaimRequest.cs
//
// PURPOSE:
// A handler decides the customer's claim: accepted in full, in part, or denied, with the amounts and the reason the customer sees (Slice 5B step 2; design approved by the owner, 2026-10-19; built 2026-11-06).
//
// RESPONSIBILITIES:
// - Carry the caller's input
//
// IMPORTANT NOTES:
// - Validated by the use case and the domain
// =========================================================
public sealed class DecideOperationsClaimRequest
{
    public Guid ClaimId { get; init; }

    public OperationsClaimOutcome Outcome { get; init; }

    public decimal? Deductible { get; init; }

    // Depreciation or a limit applied.
    public decimal? Reduction { get; init; }

    // Blank: the amount claimed less the deductible and the reduction.
    public decimal? Offered { get; init; }

    public string? Reason { get; init; }

    // The form sent again (a double click) changes nothing (ADR-0019).
    public string? CommandKey { get; init; }

    // Where the customer's email links to (the company's portal address).
    public string? PortalSlug { get; init; }
}
