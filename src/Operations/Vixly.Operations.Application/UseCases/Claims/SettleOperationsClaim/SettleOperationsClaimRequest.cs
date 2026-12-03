using Vixly.Operations.Domain.Claims;

namespace Vixly.Operations.Application.UseCases.Claims.SettleOperationsClaim;

// =========================================================
// FILE: SettleOperationsClaimRequest.cs
//
// PURPOSE:
// The customer is paid what was decided (recorded: credit on account, refund or another way), or the settlement is approved first (Slice 5B step 2; design approved by the owner, 2026-10-19; built 2026-11-06).
//
// RESPONSIBILITIES:
// - Carry the caller's input
//
// IMPORTANT NOTES:
// - Validated by the use case and the domain
// =========================================================
public sealed class SettleOperationsClaimRequest
{
    public Guid ClaimId { get; init; }

    // Approve the decided amount only (the approver); otherwise settle.
    public bool Approve { get; init; }

    public OperationsClaimSettlementMethod Method { get; init; }

    public decimal Amount { get; init; }

    public string? Reference { get; init; }

    // The form sent again (a double click) changes nothing (ADR-0019).
    public string? CommandKey { get; init; }
}
