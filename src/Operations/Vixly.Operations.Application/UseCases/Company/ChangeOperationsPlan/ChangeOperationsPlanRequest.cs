namespace Vixly.Operations.Application.UseCases.Company.ChangeOperationsPlan;

// =========================================================
// FILE: ChangeOperationsPlanRequest.cs
//
// PURPOSE:
// A plan, term or licence change the company previews or confirms (owner, 2026-11-19, P-2 to P-4).
//
// RESPONSIBILITIES:
// - Carry the target plan, term and licences, and the second-factor code when confirming
//
// IMPORTANT NOTES:
// - Confirm false: a preview only, nothing changes and no code is asked
// =========================================================
public sealed class ChangeOperationsPlanRequest
{
    public Guid PlanId { get; init; }

    public string Term { get; init; } = string.Empty;

    public int Licences { get; init; }

    public bool Confirm { get; init; }

    public string Code { get; init; } = string.Empty;
}
