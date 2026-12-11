using Vixly.Platform.Application.Queries;
using Vixly.Platform.Application.Security;
using Vixly.Platform.Domain.Compliance;
using Vixly.Shared.Kernel.Domain;
using Vixly.Shared.Kernel.Paging;

namespace Vixly.Platform.Application.UseCases.Compliance.ListPlatformIncidents;

// =========================================================
// FILE: ListPlatformIncidentsUseCase.cs
//
// PURPOSE:
// Pages the security incidents, newest first (owner, 2026-12-03).
//
// RESPONSIBILITIES:
// - Check the permission first (gate), then run the rule
// - Return a response; never throw for an expected refusal
//
// IMPORTANT NOTES:
// - Read only
// =========================================================
public sealed class ListPlatformIncidentsUseCase
{
    private readonly PlatformComplianceAdministration _compliance;

    public ListPlatformIncidentsUseCase(PlatformComplianceAdministration compliance)
    {
        _compliance = compliance ?? throw new ArgumentNullException(nameof(compliance));
    }

    public async Task<ListPlatformIncidentsResponse> ExecuteAsync(
        PlatformAuthorizationContext context,
        ListPlatformIncidentsRequest request,
        CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(context);
        ArgumentNullException.ThrowIfNull(request);

        if (await _compliance.AuthorizeAsync(context, PlatformPermissions.ComplianceView, requireStepUp: false, cancellationToken) is { } refused)
        {
            return ListPlatformIncidentsResponse.Failure(refused);
        }

        return ListPlatformIncidentsResponse.Success(await _compliance.Records.ListIncidentsAsync(PagedRequest.Create(request.Page, request.PageSize), cancellationToken),
            await _compliance.CanManageAsync(context, cancellationToken));
    }
}
