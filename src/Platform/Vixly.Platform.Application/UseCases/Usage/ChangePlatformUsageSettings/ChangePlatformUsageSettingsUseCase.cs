using Vixly.Platform.Application.Security;
using Vixly.Platform.Application.Usage;
using Vixly.Platform.Domain.Usage;

namespace Vixly.Platform.Application.UseCases.Usage.ChangePlatformUsageSettings;

// =========================================================
// FILE: ChangePlatformUsageSettingsUseCase.cs
//
// PURPOSE:
// Turns customer counts on or off (usage counts, owner 2026-12-09).
//
// RESPONSIBILITIES:
// - Check the right first (gate), change the setting, record it with before and after
//
// IMPORTANT NOTES:
// - platform.usage.configure; Operations follows within the hour (its next report reads the answer)
// =========================================================
public sealed class ChangePlatformUsageSettingsUseCase
{
    private readonly PlatformUsageAdministration _usage;

    public ChangePlatformUsageSettingsUseCase(PlatformUsageAdministration usage)
    {
        _usage = usage ?? throw new ArgumentNullException(nameof(usage));
    }

    public async Task<ChangePlatformUsageSettingsResponse> ExecuteAsync(PlatformAuthorizationContext context, ChangePlatformUsageSettingsRequest request,
        CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(context);
        ArgumentNullException.ThrowIfNull(request);

        await _usage.AuthorizeAsync(context, PlatformPermissions.UsageConfigure, cancellationToken);

        PlatformUsageSettings settings = await _usage.SettingsAsync(cancellationToken);

        if (settings.CountCustomers == request.CountCustomers)
        {
            return ChangePlatformUsageSettingsResponse.Success();
        }

        bool before = settings.CountCustomers;
        settings.SetCountCustomers(request.CountCustomers, context.PlatformUserId, _usage.UtcNow);
        _usage.Audit(context.PlatformUserId, "platform.usage.settings_changed", PlatformPermissions.UsageConfigure, nameof(PlatformUsageSettings), settings.Id,
            before: new { countCustomers = before }, after: new { countCustomers = request.CountCustomers });

        return await _usage.SaveAsync(cancellationToken)
            ? ChangePlatformUsageSettingsResponse.Success()
            : ChangePlatformUsageSettingsResponse.Failure(PlatformCommonErrors.ConcurrencyConflict);
    }
}
