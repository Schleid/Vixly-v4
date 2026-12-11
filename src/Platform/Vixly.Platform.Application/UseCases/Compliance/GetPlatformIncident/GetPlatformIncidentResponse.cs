using Vixly.Platform.Application.Queries;
using Vixly.Shared.Kernel.Errors;

namespace Vixly.Platform.Application.UseCases.Compliance.GetPlatformIncident;

// =========================================================
// FILE: GetPlatformIncidentResponse.cs
//
// PURPOSE:
// The result of: opens one incident with the companies affected and its record (owner, 2026-12-03).
//
// RESPONSIBILITIES:
// - Carry the outcome
//
// IMPORTANT NOTES:
// - Failure carries a code, never text (L-1)
// =========================================================
public sealed class GetPlatformIncidentResponse
{
    private GetPlatformIncidentResponse()
    {
    }

    public bool Succeeded { get; private init; }

    public Error? Error { get; private init; }

    public PlatformIncidentItem? Incident { get; private init; }

    public IReadOnlyList<PlatformIncidentCompanyItem> Companies { get; private init; } = Array.Empty<PlatformIncidentCompanyItem>();

    public IReadOnlyList<PlatformComplianceEntryItem> Entries { get; private init; } = Array.Empty<PlatformComplianceEntryItem>();

    public bool CanManage { get; private init; }

    public static GetPlatformIncidentResponse Success(PlatformIncidentItem incident, IReadOnlyList<PlatformIncidentCompanyItem> companies, IReadOnlyList<PlatformComplianceEntryItem> entries, bool canManage)
    {
        return new GetPlatformIncidentResponse { Succeeded = true, Incident = incident, Companies = companies, Entries = entries, CanManage = canManage };
    }

    public static GetPlatformIncidentResponse Failure(Error error)
    {
        ArgumentNullException.ThrowIfNull(error);

        return new GetPlatformIncidentResponse { Error = error };
    }
}
