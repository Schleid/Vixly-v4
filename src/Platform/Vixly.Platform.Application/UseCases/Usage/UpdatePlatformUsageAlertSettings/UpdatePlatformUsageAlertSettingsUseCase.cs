using Vixly.Platform.Application.Security;
using Vixly.Platform.Application.Usage;
using Vixly.Platform.Domain.Usage;
using Vixly.Shared.Kernel.Domain;

namespace Vixly.Platform.Application.UseCases.Usage.UpdatePlatformUsageAlertSettings;

// =========================================================
// FILE: UpdatePlatformUsageAlertSettingsUseCase.cs
//
// PURPOSE:
// The trial emails' settings: switches, thresholds and the weekly summary's time (usage counts, owner 2026-12-09).
//
// RESPONSIBILITIES:
// - Check the right first (gate), change the settings, record the change with before and after
//
// IMPORTANT NOTES:
// - platform.usage.configure
// =========================================================
public sealed class UpdatePlatformUsageAlertSettingsUseCase
{
    private readonly PlatformUsageAdministration _usage;

    public UpdatePlatformUsageAlertSettingsUseCase(PlatformUsageAdministration usage)
    {
        _usage = usage ?? throw new ArgumentNullException(nameof(usage));
    }

    public async Task<UpdatePlatformUsageAlertSettingsResponse> ExecuteAsync(PlatformAuthorizationContext context, UpdatePlatformUsageAlertSettingsRequest request,
        CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(context);
        ArgumentNullException.ThrowIfNull(request);

        await _usage.AuthorizeAsync(context, PlatformPermissions.UsageConfigure, cancellationToken);

        PlatformUsageSettings settings = await _usage.SettingsAsync(cancellationToken);
        object before = Snapshot(settings);

        try
        {
            settings.UpdateTrialEmails(request.WeeklySummaryOn, request.GoingColdOn, request.GoingColdDays, request.EndingSoonOn, request.EndingSoonDays, request.TakingOffOn,
                request.TakingOffCustomers, request.SummaryTimeZone, request.SummaryHour, context.PlatformUserId, _usage.UtcNow);
        }
        catch (DomainException exception)
        {
            return UpdatePlatformUsageAlertSettingsResponse.Failure(exception.Error);
        }

        _usage.Audit(context.PlatformUserId, "platform.usage.alerts_changed", PlatformPermissions.UsageConfigure, nameof(PlatformUsageSettings), settings.Id,
            before: before, after: Snapshot(settings));

        return await _usage.SaveAsync(cancellationToken)
            ? UpdatePlatformUsageAlertSettingsResponse.Success()
            : UpdatePlatformUsageAlertSettingsResponse.Failure(PlatformCommonErrors.ConcurrencyConflict);
    }

    private static object Snapshot(PlatformUsageSettings settings) => new
    {
        weekly = settings.WeeklySummaryOn,
        cold = settings.GoingColdOn,
        coldDays = settings.GoingColdDays,
        ending = settings.EndingSoonOn,
        endingDays = settings.EndingSoonDays,
        takingOff = settings.TakingOffOn,
        customers = settings.TakingOffCustomers,
        timeZone = settings.SummaryTimeZone,
        hour = settings.SummaryHour
    };
}
