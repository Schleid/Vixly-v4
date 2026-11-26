using Vixly.Operations.Domain.Billing;

namespace Vixly.Operations.Application.UseCases.Credit.SaveOperationsCreditSettings;

// =========================================================
// FILE: SaveOperationsCreditSettingsRequest.cs
//
// PURPOSE:
// Save the company's credit settings (Slice 5F step 2b, K-2).
//
// RESPONSIBILITIES:
// - Carry the caller's input
//
// IMPORTANT NOTES:
// - Validated by the use case and the domain
// =========================================================
public sealed class SaveOperationsCreditSettingsRequest
{
    public int TermsDays { get; init; }

    public OperationsCreditOverLimit OverLimit { get; init; }

    public bool Statements { get; init; }

    // Interest (owner, 2026-11-11, A-8): on or off, the monthly percentage, the minimum charge (none: no minimum).
    public bool ChargeInterest { get; init; }

    public decimal? InterestMonthlyRate { get; init; }

    public decimal? InterestMinimum { get; init; }
}
