using Vixly.Platform.Application.Queries;
using Vixly.Platform.Application.Security;
using Vixly.Platform.Domain.Compliance;
using Vixly.Shared.Kernel.Domain;
using Vixly.Shared.Kernel.Paging;

namespace Vixly.Platform.Application.UseCases.Compliance.ListPlatformServiceProviders;

// =========================================================
// FILE: ListPlatformServiceProvidersUseCase.cs
//
// PURPOSE:
// Lists the register of service providers with their objections (owner, 2026-12-03).
//
// RESPONSIBILITIES:
// - Check the permission first (gate), then run the rule
// - Return a response; never throw for an expected refusal
//
// IMPORTANT NOTES:
// - Read only; history is kept, ended providers included
// =========================================================
public sealed class ListPlatformServiceProvidersUseCase
{
    private readonly PlatformComplianceAdministration _compliance;

    public ListPlatformServiceProvidersUseCase(PlatformComplianceAdministration compliance)
    {
        _compliance = compliance ?? throw new ArgumentNullException(nameof(compliance));
    }

    public async Task<ListPlatformServiceProvidersResponse> ExecuteAsync(
        PlatformAuthorizationContext context,
        ListPlatformServiceProvidersRequest request,
        CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(context);
        ArgumentNullException.ThrowIfNull(request);

        if (await _compliance.AuthorizeAsync(context, PlatformPermissions.ComplianceView, requireStepUp: false, cancellationToken) is { } refused)
        {
            return ListPlatformServiceProvidersResponse.Failure(refused);
        }

        IReadOnlyList<PlatformServiceProviderItem> providers = await _compliance.Records.ListProvidersAsync(cancellationToken);
        return ListPlatformServiceProvidersResponse.Success(
            request.IncludeEnded ? providers : providers.Where(item => item.EndsOn is null || item.EndsOn > _compliance.Today).ToArray(),
            (await _compliance.SettingsAsync(cancellationToken)).ProviderNoticeDays,
            await _compliance.CanManageAsync(context, cancellationToken));
    }
}
