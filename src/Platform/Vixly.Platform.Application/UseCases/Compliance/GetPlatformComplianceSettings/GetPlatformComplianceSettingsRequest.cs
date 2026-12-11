namespace Vixly.Platform.Application.UseCases.Compliance.GetPlatformComplianceSettings;

// =========================================================
// FILE: GetPlatformComplianceSettingsRequest.cs
//
// PURPOSE:
// Reads the legal periods Control works with (owner, 2026-12-03).
//
// RESPONSIBILITIES:
// - Carry the caller's input
//
// IMPORTANT NOTES:
// - Validated by the use case and the domain
// =========================================================
public sealed class GetPlatformComplianceSettingsRequest
{
    // No input.
    public bool Defaults { get; init; }
}
