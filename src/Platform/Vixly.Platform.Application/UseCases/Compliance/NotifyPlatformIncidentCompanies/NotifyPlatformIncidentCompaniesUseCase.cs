using Vixly.Platform.Application.Queries;
using Vixly.Platform.Application.Security;
using Vixly.Platform.Domain.Compliance;
using Vixly.Shared.Kernel.Domain;
using Vixly.Shared.Kernel.Paging;

namespace Vixly.Platform.Application.UseCases.Compliance.NotifyPlatformIncidentCompanies;

// =========================================================
// FILE: NotifyPlatformIncidentCompaniesUseCase.cs
//
// PURPOSE:
// Tells every affected company not yet told, with the text the legal team wrote (owner, 2026-12-03, DPA §8).
//
// RESPONSIBILITIES:
// - Check the permission first (gate), then run the rule
// - Return a response; never throw for an expected refusal
//
// IMPORTANT NOTES:
// - Needs the second factor; the text sent is kept for each company
// =========================================================
public sealed class NotifyPlatformIncidentCompaniesUseCase
{
    private readonly PlatformComplianceAdministration _compliance;

    public NotifyPlatformIncidentCompaniesUseCase(PlatformComplianceAdministration compliance)
    {
        _compliance = compliance ?? throw new ArgumentNullException(nameof(compliance));
    }

    public async Task<NotifyPlatformIncidentCompaniesResponse> ExecuteAsync(
        PlatformAuthorizationContext context,
        NotifyPlatformIncidentCompaniesRequest request,
        CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(context);
        ArgumentNullException.ThrowIfNull(request);

        if (await _compliance.AuthorizeAsync(context, PlatformPermissions.ComplianceManage, requireStepUp: true, cancellationToken) is { } refused)
        {
            return NotifyPlatformIncidentCompaniesResponse.Failure(refused);
        }

        if (await _compliance.Store.GetIncidentAsync(request.IncidentId, cancellationToken) is not { } incident)
        {
            return NotifyPlatformIncidentCompaniesResponse.Failure(PlatformComplianceErrors.NotFound);
        }

        List<PlatformIncidentCompany> waiting = (await _compliance.Store.ListIncidentCompaniesAsync(incident.Id, cancellationToken)).Where(item => item.NotifiedUtc is null).ToList();

        if (waiting.Count == 0)
        {
            return NotifyPlatformIncidentCompaniesResponse.Failure(PlatformComplianceErrors.NobodyToNotify);
        }

        try
        {
            incident.EnsureOpen();

            foreach (PlatformIncidentCompany company in waiting)
            {
                company.Notified(request.Text, _compliance.UtcNow);
                _compliance.Notice(PlatformComplianceNotice.IncidentNotice, company.PlatformTenantId, incident.Id);
            }

            _compliance.Store.AddEntry(PlatformComplianceEntry.Write(PlatformComplianceRecordKind.Incident, incident.Id, PlatformComplianceEntryKind.Notified, request.Text,
                context.PlatformUserId, _compliance.UtcNow));
        }
        catch (DomainException exception)
        {
            return NotifyPlatformIncidentCompaniesResponse.Failure(exception.Error);
        }

        _compliance.Audit(context.PlatformUserId, "platform.compliance.incident_notified", nameof(PlatformIncident), incident.Id, new { companies = waiting.Count });

        return await _compliance.SaveAsync(cancellationToken)
            ? NotifyPlatformIncidentCompaniesResponse.Success(waiting.Count)
            : NotifyPlatformIncidentCompaniesResponse.Failure(PlatformCommonErrors.ConcurrencyConflict);
    }
}
