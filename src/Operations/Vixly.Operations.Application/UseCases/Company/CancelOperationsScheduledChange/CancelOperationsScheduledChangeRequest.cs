namespace Vixly.Operations.Application.UseCases.Company.CancelOperationsScheduledChange;

// =========================================================
// FILE: CancelOperationsScheduledChangeRequest.cs
//
// PURPOSE:
// The company cancels the plan change scheduled for its renewal (owner, 2026-11-19, P-4).
//
// RESPONSIBILITIES:
// - Carry the second-factor code
//
// IMPORTANT NOTES:
// - Owner and Administrators only, as for the change itself
// =========================================================
public sealed class CancelOperationsScheduledChangeRequest
{
    public string Code { get; init; } = string.Empty;
}
