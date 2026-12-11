using Vixly.Platform.Application.Security;
using Vixly.Platform.Application.Usage;
using Vixly.Platform.Domain.Usage;

namespace Vixly.Platform.Application.UseCases.Usage.ChangeMyUsageAlerts;

// =========================================================
// FILE: ChangeMyUsageAlertsUseCase.cs
//
// PURPOSE:
// The person's own choice to receive the trial emails (usage counts, owner 2026-12-09).
//
// RESPONSIBILITIES:
// - Check the right first (gate) to turn them on; turning them off is always allowed
//
// IMPORTANT NOTES:
// - platform.usage.view; only the signed-in person's own choice
// =========================================================
public sealed class ChangeMyUsageAlertsUseCase
{
    private readonly PlatformUsageAdministration _usage;

    public ChangeMyUsageAlertsUseCase(PlatformUsageAdministration usage)
    {
        _usage = usage ?? throw new ArgumentNullException(nameof(usage));
    }

    public async Task<ChangeMyUsageAlertsResponse> ExecuteAsync(PlatformAuthorizationContext context, ChangeMyUsageAlertsRequest request, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(context);
        ArgumentNullException.ThrowIfNull(request);

        if (request.On)
        {
            await _usage.AuthorizeAsync(context, PlatformPermissions.UsageView, cancellationToken);
        }

        PlatformUsageAlertRecipient? current = await _usage.RecipientAsync(context.PlatformUserId, cancellationToken);

        if (request.On == current is not null)
        {
            return ChangeMyUsageAlertsResponse.Success();
        }

        _usage.SetRecipient(current, request.On ? PlatformUsageAlertRecipient.Start(context.PlatformUserId, _usage.UtcNow) : null);

        return await _usage.SaveAsync(cancellationToken)
            ? ChangeMyUsageAlertsResponse.Success()
            : ChangeMyUsageAlertsResponse.Failure(PlatformCommonErrors.ConcurrencyConflict);
    }
}
