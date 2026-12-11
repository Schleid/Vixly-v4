using Vixly.Platform.Application.Queries;
using Vixly.Platform.Application.Security;
using Vixly.Platform.Domain.Compliance;
using Vixly.Shared.Kernel.Domain;
using Vixly.Shared.Kernel.Paging;

namespace Vixly.Platform.Application.UseCases.Compliance.AddPlatformDataRequestStep;

// =========================================================
// FILE: AddPlatformDataRequestStepUseCase.cs
//
// PURPOSE:
// Adds a line to a data request: a note, forwarded to the company, answered, closed or reopened, with an optional file (owner, 2026-12-03).
//
// RESPONSIBILITIES:
// - Check the permission first (gate), then run the rule
// - Return a response; never throw for an expected refusal
//
// IMPORTANT NOTES:
// - Lines are never edited; forwarding emails the company's owner
// =========================================================
public sealed class AddPlatformDataRequestStepUseCase
{
    private readonly PlatformComplianceAdministration _compliance;

    public AddPlatformDataRequestStepUseCase(PlatformComplianceAdministration compliance)
    {
        _compliance = compliance ?? throw new ArgumentNullException(nameof(compliance));
    }

    public async Task<AddPlatformDataRequestStepResponse> ExecuteAsync(
        PlatformAuthorizationContext context,
        AddPlatformDataRequestStepRequest request,
        CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(context);
        ArgumentNullException.ThrowIfNull(request);

        if (await _compliance.AuthorizeAsync(context, PlatformPermissions.ComplianceManage, requireStepUp: false, cancellationToken) is { } refused)
        {
            return AddPlatformDataRequestStepResponse.Failure(refused);
        }

        if (request.Kind is not (PlatformComplianceEntryKind.Note or PlatformComplianceEntryKind.Forwarded or PlatformComplianceEntryKind.Answered or PlatformComplianceEntryKind.Closed
            or PlatformComplianceEntryKind.Reopened))
        {
            return AddPlatformDataRequestStepResponse.Failure(PlatformComplianceErrors.StepInvalid);
        }

        if (await _compliance.Store.GetRequestAsync(request.RequestId, cancellationToken) is not { } logged)
        {
            return AddPlatformDataRequestStepResponse.Failure(PlatformComplianceErrors.NotFound);
        }

        PlatformComplianceEntry entry;

        try
        {
            logged.Step(request.Kind, _compliance.UtcNow);
            entry = PlatformComplianceEntry.Write(PlatformComplianceRecordKind.DataRequest, logged.Id, request.Kind, request.Text, context.PlatformUserId, _compliance.UtcNow,
                request.FileName, request.FileContentType, request.FileContent);
        }
        catch (DomainException exception)
        {
            return AddPlatformDataRequestStepResponse.Failure(exception.Error);
        }

        _compliance.Store.AddEntry(entry);

        // DPA §7.1: a request about a company's data goes to its owner (legal.data_request_forwarded).
        if (request.Kind == PlatformComplianceEntryKind.Forwarded && logged.PlatformTenantId is { } tenantId)
        {
            _compliance.Notice(PlatformComplianceNotice.RequestForwarded, tenantId, logged.Id);
        }

        _compliance.Audit(context.PlatformUserId, "platform.compliance.request_step", nameof(PlatformDataRequest), logged.Id, new { step = request.Kind.ToString(), file = entry.FileName });

        return await _compliance.SaveAsync(cancellationToken)
            ? AddPlatformDataRequestStepResponse.Success()
            : AddPlatformDataRequestStepResponse.Failure(PlatformCommonErrors.ConcurrencyConflict);
    }
}
