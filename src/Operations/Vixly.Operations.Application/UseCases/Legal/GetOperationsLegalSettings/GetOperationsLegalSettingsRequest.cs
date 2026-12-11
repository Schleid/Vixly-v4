namespace Vixly.Operations.Application.UseCases.Legal.GetOperationsLegalSettings;

// =========================================================
// FILE: GetOperationsLegalSettingsRequest.cs
//
// PURPOSE:
// Reads the company's legal settings: privacy notice before sign-up and the answer period (owner, 2026-12-03).
//
// RESPONSIBILITIES:
// - Carry the caller's input
//
// IMPORTANT NOTES:
// - Validated by the use case and the domain
// =========================================================
public sealed class GetOperationsLegalSettingsRequest
{
    // No input.
    public bool Defaults { get; init; }
}
