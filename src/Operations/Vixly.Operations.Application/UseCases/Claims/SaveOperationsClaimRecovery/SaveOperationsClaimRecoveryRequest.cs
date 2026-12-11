using Vixly.Operations.Domain.Claims;

namespace Vixly.Operations.Application.UseCases.Claims.SaveOperationsClaimRecovery;

// =========================================================
// FILE: SaveOperationsClaimRecoveryRequest.cs
//
// PURPOSE:
// A handler adds a claim the company makes on the case (its insurer, the customer's cover, a carrier, a partner), adds the ones Vixly proposes, or records where one stands (Slice 5B step 2; design approved by the owner, 2026-10-19; built 2026-11-06).
//
// RESPONSIBILITIES:
// - Carry the caller's input
//
// IMPORTANT NOTES:
// - Validated by the use case and the domain
// =========================================================
public sealed class SaveOperationsClaimRecoveryRequest
{
    public Guid ClaimId { get; init; }

    // Add the claims Vixly proposes (design section 5).
    public bool Propose { get; init; }

    // None: a new recovery.
    public Guid? RecoveryId { get; init; }

    public OperationsClaimRecoveryParty Party { get; init; }

    public Guid? PolicyId { get; init; }

    public string? PartyName { get; init; }

    public string? Reference { get; init; }

    public decimal Asked { get; init; }

    public DateOnly? NoticeBy { get; init; }

    public OperationsClaimRecoveryStatus Status { get; init; } = OperationsClaimRecoveryStatus.Open;

    public decimal Received { get; init; }

    public bool PursuedByInsurer { get; init; }

    // The form sent again (a double click) changes nothing (ADR-0019).
    public string? CommandKey { get; init; }
}
