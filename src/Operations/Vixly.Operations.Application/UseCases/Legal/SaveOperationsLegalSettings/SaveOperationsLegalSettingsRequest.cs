namespace Vixly.Operations.Application.UseCases.Legal.SaveOperationsLegalSettings;

// =========================================================
// FILE: SaveOperationsLegalSettingsRequest.cs
//
// PURPOSE:
// Saves the company's legal settings (owner, 2026-12-03).
//
// RESPONSIBILITIES:
// - Carry the caller's input
//
// IMPORTANT NOTES:
// - Validated by the use case and the domain
// =========================================================
public sealed class SaveOperationsLegalSettingsRequest
{
    public bool PrivacyBeforeSignUp { get; init; }

    public int DataRequestDays { get; init; } = 30;
}
