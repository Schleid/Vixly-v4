using Vixly.Platform.Application.Queries;
using Vixly.Platform.Application.Security;
using Vixly.Platform.Domain.Compliance;
using Vixly.Shared.Kernel.Domain;
using Vixly.Shared.Kernel.Paging;

namespace Vixly.Platform.Application.UseCases.Compliance.GetPlatformDataRequest;

// =========================================================
// FILE: GetPlatformDataRequestUseCase.cs
//
// PURPOSE:
// Opens one data request with its record (owner, 2026-12-03).
//
// RESPONSIBILITIES:
// - Check the permission first (gate), then run the rule
// - Return a response; never throw for an expected refusal
//
// IMPORTANT NOTES:
// - Read only
// =========================================================
public sealed class GetPlatformDataRequestUseCase
{
    private readonly PlatformComplianceAdministration _compliance;

    public GetPlatformDataRequestUseCase(PlatformComplianceAdministration compliance)
    {
        _compliance = compliance ?? throw new ArgumentNullException(nameof(compliance));
    }

    public async Task<GetPlatformDataRequestResponse> ExecuteAsync(
        PlatformAuthorizationContext context,
        GetPlatformDataRequestRequest request,
        CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(context);
        ArgumentNullException.ThrowIfNull(request);

        if (await _compliance.AuthorizeAsync(context, PlatformPermissions.ComplianceView, requireStepUp: false, cancellationToken) is { } refused)
        {
            return GetPlatformDataRequestResponse.Failure(refused);
        }

        if (await _compliance.Records.GetRequestAsync(request.RequestId, cancellationToken) is not { } item)
        {
            return GetPlatformDataRequestResponse.Failure(PlatformComplianceErrors.NotFound);
        }

        return GetPlatformDataRequestResponse.Success(item, await _compliance.Records.ListEntriesAsync(PlatformComplianceRecordKind.DataRequest, item.Id, cancellationToken), _compliance.Today,
            await _compliance.CanManageAsync(context, cancellationToken));
    }
}
