namespace Vixly.Platform.Application.UseCases.Compliance.UpdatePlatformComplianceSettings;

// =========================================================
// FILE: UpdatePlatformComplianceSettingsRequest.cs
//
// PURPOSE:
// Changes the legal periods Control works with (owner, 2026-12-03).
//
// RESPONSIBILITIES:
// - Carry the caller's input
//
// IMPORTANT NOTES:
// - Validated by the use case and the domain
// =========================================================
public sealed class UpdatePlatformComplianceSettingsRequest
{
    public int ProviderNoticeDays { get; init; }

    public int DataRequestDays { get; init; }

    public int IncidentCompanyHours { get; init; }

    public int IncidentAuthorityDays { get; init; }
}
