using Vixly.Platform.Application.Queries;
using Vixly.Platform.Application.Security;
using Vixly.Platform.Domain.Compliance;
using Vixly.Shared.Kernel.Domain;
using Vixly.Shared.Kernel.Paging;

namespace Vixly.Platform.Application.UseCases.Compliance.EndPlatformServiceProvider;

// =========================================================
// FILE: EndPlatformServiceProviderUseCase.cs
//
// PURPOSE:
// Ends a service provider on a date; it stays in the register (owner, 2026-12-03).
//
// RESPONSIBILITIES:
// - Check the permission first (gate), then run the rule
// - Return a response; never throw for an expected refusal
//
// IMPORTANT NOTES:
// - Needs the second factor
// =========================================================
public sealed class EndPlatformServiceProviderUseCase
{
    private readonly PlatformComplianceAdministration _compliance;

    public EndPlatformServiceProviderUseCase(PlatformComplianceAdministration compliance)
    {
        _compliance = compliance ?? throw new ArgumentNullException(nameof(compliance));
    }

    public async Task<EndPlatformServiceProviderResponse> ExecuteAsync(
        PlatformAuthorizationContext context,
        EndPlatformServiceProviderRequest request,
        CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(context);
        ArgumentNullException.ThrowIfNull(request);

        if (await _compliance.AuthorizeAsync(context, PlatformPermissions.ComplianceManage, requireStepUp: true, cancellationToken) is { } refused)
        {
            return EndPlatformServiceProviderResponse.Failure(refused);
        }

        if (await _compliance.Store.GetProviderAsync(request.ProviderId, cancellationToken) is not { } provider)
        {
            return EndPlatformServiceProviderResponse.Failure(PlatformComplianceErrors.NotFound);
        }

        try
        {
            provider.End(request.EndsOn, _compliance.UtcNow);
        }
        catch (DomainException exception)
        {
            return EndPlatformServiceProviderResponse.Failure(exception.Error);
        }

        _compliance.Audit(context.PlatformUserId, "platform.compliance.provider_ended", nameof(PlatformServiceProvider), provider.Id, new { ends = request.EndsOn.ToString("O") });

        return await _compliance.SaveAsync(cancellationToken)
            ? EndPlatformServiceProviderResponse.Success()
            : EndPlatformServiceProviderResponse.Failure(PlatformCommonErrors.ConcurrencyConflict);
    }
}
