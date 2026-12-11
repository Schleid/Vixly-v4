namespace Vixly.Operations.Application.UseCases.Claims.SaveOperationsClaimSettings;

// =========================================================
// FILE: SaveOperationsClaimSettingsRequest.cs
//
// PURPOSE:
// The company's claim settings: the amount a handler settles without approval, and the deadline to claim per kind (Slice 5B step 2; design approved by the owner, 2026-10-19; built 2026-11-06).
//
// RESPONSIBILITIES:
// - Carry the caller's input
//
// IMPORTANT NOTES:
// - Validated by the use case and the domain
// =========================================================
public sealed class SaveOperationsClaimSettingsRequest
{
    public decimal? ApprovalLimit { get; init; }

    public int? LossDays { get; init; }

    public int? DamageDays { get; init; }

    public int? ShortageDays { get; init; }

    public int? DelayDays { get; init; }

    // Owner, 2026-11-08: customers may open claims on the portal.
    public bool ClaimsOnPortal { get; init; }
}
