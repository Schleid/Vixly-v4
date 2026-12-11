using Vixly.Platform.Application.Queries;
using Vixly.Platform.Application.Security;
using Vixly.Platform.Domain.Compliance;
using Vixly.Shared.Kernel.Domain;
using Vixly.Shared.Kernel.Paging;

namespace Vixly.Platform.Application.UseCases.Compliance.AddPlatformIncidentEntry;

// =========================================================
// FILE: AddPlatformIncidentEntryUseCase.cs
//
// PURPOSE:
// Adds a line to an incident: a note, a decision, evidence (a file), closed or reopened (owner, 2026-12-03).
//
// RESPONSIBILITIES:
// - Check the permission first (gate), then run the rule
// - Return a response; never throw for an expected refusal
//
// IMPORTANT NOTES:
// - Lines are added, never edited
// =========================================================
public sealed class AddPlatformIncidentEntryUseCase
{
    private readonly PlatformComplianceAdministration _compliance;

    public AddPlatformIncidentEntryUseCase(PlatformComplianceAdministration compliance)
    {
        _compliance = compliance ?? throw new ArgumentNullException(nameof(compliance));
    }

    public async Task<AddPlatformIncidentEntryResponse> ExecuteAsync(
        PlatformAuthorizationContext context,
        AddPlatformIncidentEntryRequest request,
        CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(context);
        ArgumentNullException.ThrowIfNull(request);

        if (await _compliance.AuthorizeAsync(context, PlatformPermissions.ComplianceManage, requireStepUp: false, cancellationToken) is { } refused)
        {
            return AddPlatformIncidentEntryResponse.Failure(refused);
        }

        if (request.Kind is not (PlatformComplianceEntryKind.Note or PlatformComplianceEntryKind.Decision or PlatformComplianceEntryKind.Evidence or PlatformComplianceEntryKind.Closed
            or PlatformComplianceEntryKind.Reopened))
        {
            return AddPlatformIncidentEntryResponse.Failure(PlatformComplianceErrors.StepInvalid);
        }

        if (await _compliance.Store.GetIncidentAsync(request.IncidentId, cancellationToken) is not { } incident)
        {
            return AddPlatformIncidentEntryResponse.Failure(PlatformComplianceErrors.NotFound);
        }

        PlatformComplianceEntry entry;

        try
        {
            if (request.Kind == PlatformComplianceEntryKind.Reopened)
            {
                incident.Reopen(_compliance.UtcNow);
            }
            else
            {
                incident.EnsureOpen();
            }

            entry = PlatformComplianceEntry.Write(PlatformComplianceRecordKind.Incident, incident.Id, request.Kind, request.Text, context.PlatformUserId, _compliance.UtcNow,
                request.FileName, request.FileContentType, request.FileContent);

            if (request.Kind == PlatformComplianceEntryKind.Closed)
            {
                incident.Close(_compliance.UtcNow);
            }
        }
        catch (DomainException exception)
        {
            return AddPlatformIncidentEntryResponse.Failure(exception.Error);
        }

        _compliance.Store.AddEntry(entry);
        _compliance.Audit(context.PlatformUserId, "platform.compliance.incident_entry", nameof(PlatformIncident), incident.Id, new { kind = request.Kind.ToString(), file = entry.FileName });

        return await _compliance.SaveAsync(cancellationToken)
            ? AddPlatformIncidentEntryResponse.Success()
            : AddPlatformIncidentEntryResponse.Failure(PlatformCommonErrors.ConcurrencyConflict);
    }
}
