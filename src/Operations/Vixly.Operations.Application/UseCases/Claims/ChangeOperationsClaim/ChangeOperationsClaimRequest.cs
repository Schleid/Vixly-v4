using Vixly.Operations.Domain.Claims;

namespace Vixly.Operations.Application.UseCases.Claims.ChangeOperationsClaim;

// =========================================================
// FILE: ChangeOperationsClaimRequest.cs
//
// PURPOSE:
// A handler moves a claim on: waiting for the customer, under review, back to open, filed with the insurer, assessed (responsibility, reserve, cover note) or closed (Slice 5B step 2; design approved by the owner, 2026-10-19; built 2026-11-06).
//
// RESPONSIBILITIES:
// - Carry the caller's input
//
// IMPORTANT NOTES:
// - Validated by the use case and the domain
// =========================================================
public sealed class ChangeOperationsClaimRequest
{
    public Guid ClaimId { get; init; }

    // open, waiting, review, file, assess or close.
    public string Action { get; init; } = string.Empty;

    // Filed with the insurer: the insurer's claim number and the adjuster.
    public string? Reference { get; init; }

    public string? Adjuster { get; init; }

    public OperationsClaimResponsibility Responsibility { get; init; }

    public string? Note { get; init; }

    public decimal? Reserve { get; init; }

    public string? CoverNote { get; init; }

    // The form sent again (a double click) changes nothing (ADR-0019).
    public string? CommandKey { get; init; }
}
