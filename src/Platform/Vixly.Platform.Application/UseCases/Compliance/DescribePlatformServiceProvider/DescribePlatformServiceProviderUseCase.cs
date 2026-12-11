using Vixly.Platform.Application.Queries;
using Vixly.Platform.Application.Security;
using Vixly.Platform.Domain.Compliance;
using Vixly.Shared.Kernel.Domain;
using Vixly.Shared.Kernel.Paging;

namespace Vixly.Platform.Application.UseCases.Compliance.DescribePlatformServiceProvider;

// =========================================================
// FILE: DescribePlatformServiceProviderUseCase.cs
//
// PURPOSE:
// Corrects a service provider's description in the register (owner, 2026-12-03).
//
// RESPONSIBILITIES:
// - Check the permission first (gate), then run the rule
// - Return a response; never throw for an expected refusal
//
// IMPORTANT NOTES:
// - The dates and whether it handles company data never change: a new provider is added instead
// =========================================================
public sealed class DescribePlatformServiceProviderUseCase
{
    private readonly PlatformComplianceAdministration _compliance;

    public DescribePlatformServiceProviderUseCase(PlatformComplianceAdministration compliance)
    {
        _compliance = compliance ?? throw new ArgumentNullException(nameof(compliance));
    }

    public async Task<DescribePlatformServiceProviderResponse> ExecuteAsync(
        PlatformAuthorizationContext context,
        DescribePlatformServiceProviderRequest request,
        CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(context);
        ArgumentNullException.ThrowIfNull(request);

        if (await _compliance.AuthorizeAsync(context, PlatformPermissions.ComplianceManage, requireStepUp: true, cancellationToken) is { } refused)
        {
            return DescribePlatformServiceProviderResponse.Failure(refused);
        }

        if (await _compliance.Store.GetProviderAsync(request.ProviderId, cancellationToken) is not { } provider)
        {
            return DescribePlatformServiceProviderResponse.Failure(PlatformComplianceErrors.NotFound);
        }

        try
        {
            provider.Describe(request.Name, request.Purpose, request.DataReceived, request.Country, request.Account, request.ContractLink, _compliance.UtcNow);
        }
        catch (DomainException exception)
        {
            return DescribePlatformServiceProviderResponse.Failure(exception.Error);
        }

        _compliance.Audit(context.PlatformUserId, "platform.compliance.provider_described", nameof(PlatformServiceProvider), provider.Id, new { name = provider.Name });

        return await _compliance.SaveAsync(cancellationToken)
            ? DescribePlatformServiceProviderResponse.Success()
            : DescribePlatformServiceProviderResponse.Failure(PlatformCommonErrors.ConcurrencyConflict);
    }
}
