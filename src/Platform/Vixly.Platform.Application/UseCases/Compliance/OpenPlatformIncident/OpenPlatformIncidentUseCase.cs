using Vixly.Platform.Application.Queries;
using Vixly.Platform.Application.Security;
using Vixly.Platform.Domain.Compliance;
using Vixly.Shared.Kernel.Domain;
using Vixly.Shared.Kernel.Paging;

namespace Vixly.Platform.Application.UseCases.Compliance.OpenPlatformIncident;

// =========================================================
// FILE: OpenPlatformIncidentUseCase.cs
//
// PURPOSE:
// Opens a security incident record with its deadlines (owner, 2026-12-03, DPA §8).
//
// RESPONSIBILITIES:
// - Check the permission first (gate), then run the rule
// - Return a response; never throw for an expected refusal
//
// IMPORTANT NOTES:
// - Only platform.compliance.manage opens an incident; needs the second factor
// - The periods in force are kept on the incident
// =========================================================
public sealed class OpenPlatformIncidentUseCase
{
    private readonly PlatformComplianceAdministration _compliance;

    public OpenPlatformIncidentUseCase(PlatformComplianceAdministration compliance)
    {
        _compliance = compliance ?? throw new ArgumentNullException(nameof(compliance));
    }

    public async Task<OpenPlatformIncidentResponse> ExecuteAsync(
        PlatformAuthorizationContext context,
        OpenPlatformIncidentRequest request,
        CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(context);
        ArgumentNullException.ThrowIfNull(request);

        if (await _compliance.AuthorizeAsync(context, PlatformPermissions.ComplianceManage, requireStepUp: true, cancellationToken) is { } refused)
        {
            return OpenPlatformIncidentResponse.Failure(refused);
        }

        PlatformComplianceSettings settings = await _compliance.SettingsAsync(cancellationToken);
        PlatformIncident incident;

        try
        {
            incident = PlatformIncident.Open(request.FoundUtc, request.Title, request.WhatHappened, request.DataAffected, settings.IncidentCompanyHours, settings.IncidentAuthorityDays,
                context.PlatformUserId, _compliance.UtcNow);
        }
        catch (DomainException exception)
        {
            return OpenPlatformIncidentResponse.Failure(exception.Error);
        }

        _compliance.Store.AddIncident(incident);
        _compliance.Audit(context.PlatformUserId, "platform.compliance.incident_opened", nameof(PlatformIncident), incident.Id, new { title = incident.Title });

        return await _compliance.SaveAsync(cancellationToken)
            ? OpenPlatformIncidentResponse.Success(incident.Id)
            : OpenPlatformIncidentResponse.Failure(PlatformCommonErrors.ConcurrencyConflict);
    }
}
