using Vixly.Platform.Application.Queries;
using Vixly.Platform.Application.Security;
using Vixly.Platform.Domain.Compliance;
using Vixly.Shared.Kernel.Domain;
using Vixly.Shared.Kernel.Paging;

namespace Vixly.Platform.Application.UseCases.Compliance.GetPlatformIncident;

// =========================================================
// FILE: GetPlatformIncidentUseCase.cs
//
// PURPOSE:
// Opens one incident with the companies affected and its record (owner, 2026-12-03).
//
// RESPONSIBILITIES:
// - Check the permission first (gate), then run the rule
// - Return a response; never throw for an expected refusal
//
// IMPORTANT NOTES:
// - Read only
// =========================================================
public sealed class GetPlatformIncidentUseCase
{
    private readonly PlatformComplianceAdministration _compliance;

    public GetPlatformIncidentUseCase(PlatformComplianceAdministration compliance)
    {
        _compliance = compliance ?? throw new ArgumentNullException(nameof(compliance));
    }

    public async Task<GetPlatformIncidentResponse> ExecuteAsync(
        PlatformAuthorizationContext context,
        GetPlatformIncidentRequest request,
        CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(context);
        ArgumentNullException.ThrowIfNull(request);

        if (await _compliance.AuthorizeAsync(context, PlatformPermissions.ComplianceView, requireStepUp: false, cancellationToken) is { } refused)
        {
            return GetPlatformIncidentResponse.Failure(refused);
        }

        if (await _compliance.Records.GetIncidentAsync(request.IncidentId, cancellationToken) is not { } incident)
        {
            return GetPlatformIncidentResponse.Failure(PlatformComplianceErrors.NotFound);
        }

        return GetPlatformIncidentResponse.Success(incident, await _compliance.Records.ListIncidentCompaniesAsync(incident.Id, cancellationToken),
            await _compliance.Records.ListEntriesAsync(PlatformComplianceRecordKind.Incident, incident.Id, cancellationToken), await _compliance.CanManageAsync(context, cancellationToken));
    }
}
