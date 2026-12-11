using Microsoft.Extensions.Logging;
using Vixly.Platform.Application.UseCases.Usage.GetPlatformUsageAlertSettings;
using Vixly.Platform.Application.UseCases.Usage.UpdatePlatformUsageAlertSettings;
using Vixly.Shared.Kernel.Errors;

namespace Vixly.Platform.Web.Features.Usage;

// =========================================================
// FILE: UsageAlertSettingsPresenter.cs
//
// PURPOSE:
// Loads and saves the trial emails' settings (usage counts, owner 2026-12-09).
//
// RESPONSIBILITIES:
// - Run GetPlatformUsageAlertSettings and UpdatePlatformUsageAlertSettings
//
// IMPORTANT NOTES:
// - Presenter (ADR-0001): no markup; the use cases check platform.usage.configure
// =========================================================
public sealed class UsageAlertSettingsPresenter : PlatformPresenter<UsageAlertSettingsState>
{
    private readonly GetPlatformUsageAlertSettingsUseCase _get;

    private readonly UpdatePlatformUsageAlertSettingsUseCase _update;

    public UsageAlertSettingsPresenter(GetPlatformUsageAlertSettingsUseCase get, UpdatePlatformUsageAlertSettingsUseCase update, PlatformUseCaseScope scope,
        ILogger<UsageAlertSettingsPresenter> logger)
        : base(scope, UsageAlertSettingsState.Initial, logger)
    {
        _get = get ?? throw new ArgumentNullException(nameof(get));
        _update = update ?? throw new ArgumentNullException(nameof(update));
    }

    public async Task LoadAsync()
    {
        GetPlatformUsageAlertSettingsResponse? response = null;
        Error? error = await RunUseCaseAsync(async (context, cancellationToken) =>
        {
            response = await _get.ExecuteAsync(context, new GetPlatformUsageAlertSettingsRequest(), cancellationToken);
            return response.Error;
        });

        SetState(error is null && response is not null
            ? State with { Settings = response.Settings, Loaded = true, Version = State.Version + 1 }
            : State with { Loaded = true, Error = error });
    }

    public async Task SaveAsync(UsageAlertSettingsInput input)
    {
        ArgumentNullException.ThrowIfNull(input);
        Error? error = await RunUseCaseAsync(async (context, cancellationToken) => (await _update.ExecuteAsync(context, new UpdatePlatformUsageAlertSettingsRequest
        {
            WeeklySummaryOn = input.WeeklySummaryOn,
            GoingColdOn = input.GoingColdOn,
            GoingColdDays = input.GoingColdDays,
            EndingSoonOn = input.EndingSoonOn,
            EndingSoonDays = input.EndingSoonDays,
            TakingOffOn = input.TakingOffOn,
            TakingOffCustomers = input.TakingOffCustomers,
            SummaryTimeZone = input.SummaryTimeZone,
            SummaryHour = input.SummaryHour
        }, cancellationToken)).Error);

        SetState(State with { DoneKey = error is null ? "ui.usage_alerts.saved" : null, Error = error });

        if (error is null)
        {
            await LoadAsync();
        }
    }
}
