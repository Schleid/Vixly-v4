using Vixly.Platform.Application.Security;
using Vixly.Platform.Application.Usage;
using Vixly.Platform.Domain.Usage;

namespace Vixly.Platform.Application.UseCases.Usage.GetPlatformUsageAlertSettings;

// =========================================================
// FILE: GetPlatformUsageAlertSettingsUseCase.cs
//
// PURPOSE:
// The trial emails' settings: switches, thresholds and the weekly summary's time (usage counts, owner 2026-12-09).
//
// RESPONSIBILITIES:
// - Check the right first (gate), then read; a missing row shows the starting values
//
// IMPORTANT NOTES:
// - platform.usage.configure
// =========================================================
public sealed class GetPlatformUsageAlertSettingsUseCase
{
    private readonly PlatformUsageAdministration _usage;

    public GetPlatformUsageAlertSettingsUseCase(PlatformUsageAdministration usage)
    {
        _usage = usage ?? throw new ArgumentNullException(nameof(usage));
    }

    public async Task<GetPlatformUsageAlertSettingsResponse> ExecuteAsync(PlatformAuthorizationContext context, GetPlatformUsageAlertSettingsRequest request,
        CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(context);
        ArgumentNullException.ThrowIfNull(request);

        await _usage.AuthorizeAsync(context, PlatformPermissions.UsageConfigure, cancellationToken);

        return GetPlatformUsageAlertSettingsResponse.Success(await _usage.FindSettingsAsync(cancellationToken) ?? PlatformUsageSettings.Create(_usage.UtcNow));
    }
}
