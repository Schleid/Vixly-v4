using Vixly.Platform.Application.Queries;
using Vixly.Platform.Application.Security;
using Vixly.Platform.Domain.Compliance;
using Vixly.Shared.Kernel.Domain;
using Vixly.Shared.Kernel.Paging;

namespace Vixly.Platform.Application.UseCases.Compliance.ListPlatformDataRequests;

// =========================================================
// FILE: ListPlatformDataRequestsUseCase.cs
//
// PURPOSE:
// Pages the data requests that reached TechCrafters (owner, 2026-12-03).
//
// RESPONSIBILITIES:
// - Check the permission first (gate), then run the rule
// - Return a response; never throw for an expected refusal
//
// IMPORTANT NOTES:
// - Read only; overdue means past its deadline and not answered or closed
// =========================================================
public sealed class ListPlatformDataRequestsUseCase
{
    private readonly PlatformComplianceAdministration _compliance;

    public ListPlatformDataRequestsUseCase(PlatformComplianceAdministration compliance)
    {
        _compliance = compliance ?? throw new ArgumentNullException(nameof(compliance));
    }

    public async Task<ListPlatformDataRequestsResponse> ExecuteAsync(
        PlatformAuthorizationContext context,
        ListPlatformDataRequestsRequest request,
        CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(context);
        ArgumentNullException.ThrowIfNull(request);

        if (await _compliance.AuthorizeAsync(context, PlatformPermissions.ComplianceView, requireStepUp: false, cancellationToken) is { } refused)
        {
            return ListPlatformDataRequestsResponse.Failure(refused);
        }

        return ListPlatformDataRequestsResponse.Success(
            await _compliance.Records.ListRequestsAsync(request.Status, request.OverdueOnly, _compliance.Today, PagedRequest.Create(request.Page, request.PageSize), cancellationToken),
            _compliance.Today,
            (await _compliance.SettingsAsync(cancellationToken)).DataRequestDays,
            await _compliance.CanManageAsync(context, cancellationToken));
    }
}
