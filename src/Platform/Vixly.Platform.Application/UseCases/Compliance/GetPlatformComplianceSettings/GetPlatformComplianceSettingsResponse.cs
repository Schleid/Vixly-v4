using Vixly.Shared.Kernel.Errors;

namespace Vixly.Platform.Application.UseCases.Compliance.GetPlatformComplianceSettings;

// =========================================================
// FILE: GetPlatformComplianceSettingsResponse.cs
//
// PURPOSE:
// The result of: reads the legal periods Control works with (owner, 2026-12-03).
//
// RESPONSIBILITIES:
// - Carry the outcome
//
// IMPORTANT NOTES:
// - Failure carries a code, never text (L-1)
// =========================================================
public sealed class GetPlatformComplianceSettingsResponse
{
    private GetPlatformComplianceSettingsResponse()
    {
    }

    public bool Succeeded { get; private init; }

    public Error? Error { get; private init; }

    public int ProviderNoticeDays { get; private init; }

    public int DataRequestDays { get; private init; }

    public int IncidentCompanyHours { get; private init; }

    public int IncidentAuthorityDays { get; private init; }

    public bool CanManage { get; private init; }

    public static GetPlatformComplianceSettingsResponse Success(int providerNoticeDays, int dataRequestDays, int incidentCompanyHours, int incidentAuthorityDays, bool canManage)
    {
        return new GetPlatformComplianceSettingsResponse { Succeeded = true, ProviderNoticeDays = providerNoticeDays, DataRequestDays = dataRequestDays, IncidentCompanyHours = incidentCompanyHours, IncidentAuthorityDays = incidentAuthorityDays, CanManage = canManage };
    }

    public static GetPlatformComplianceSettingsResponse Failure(Error error)
    {
        ArgumentNullException.ThrowIfNull(error);

        return new GetPlatformComplianceSettingsResponse { Error = error };
    }
}
