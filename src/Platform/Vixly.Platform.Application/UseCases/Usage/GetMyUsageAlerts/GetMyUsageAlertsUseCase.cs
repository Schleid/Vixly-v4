using Vixly.Platform.Application.Security;
using Vixly.Platform.Application.Usage;

namespace Vixly.Platform.Application.UseCases.Usage.GetMyUsageAlerts;

// =========================================================
// FILE: GetMyUsageAlertsUseCase.cs
//
// PURPOSE:
// The person's own choice to receive the trial emails (usage counts, owner 2026-12-09).
//
// RESPONSIBILITIES:
// - Read the person's choice; say whether they hold See usage counts
//
// IMPORTANT NOTES:
// - Hidden as well as refused: without the right the profile shows no switch
// =========================================================
public sealed class GetMyUsageAlertsUseCase
{
    private readonly PlatformUsageAdministration _usage;

    public GetMyUsageAlertsUseCase(PlatformUsageAdministration usage)
    {
        _usage = usage ?? throw new ArgumentNullException(nameof(usage));
    }

    public async Task<GetMyUsageAlertsResponse> ExecuteAsync(PlatformAuthorizationContext context, GetMyUsageAlertsRequest request, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(context);
        ArgumentNullException.ThrowIfNull(request);

        bool allowed = await _usage.HoldsAsync(context, PlatformPermissions.UsageView, cancellationToken);
        return GetMyUsageAlertsResponse.Success(allowed, allowed && await _usage.RecipientAsync(context.PlatformUserId, cancellationToken) is not null);
    }
}
