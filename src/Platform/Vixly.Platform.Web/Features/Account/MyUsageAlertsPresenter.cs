using Microsoft.Extensions.Logging;
using Vixly.Platform.Application.UseCases.Usage.ChangeMyUsageAlerts;
using Vixly.Platform.Application.UseCases.Usage.GetMyUsageAlerts;
using Vixly.Shared.Kernel.Errors;

namespace Vixly.Platform.Web.Features.Account;

// =========================================================
// FILE: MyUsageAlertsPresenter.cs
//
// PURPOSE:
// Loads and changes the person's own choice to receive the trial emails (usage counts, owner 2026-12-09).
//
// RESPONSIBILITIES:
// - Run GetMyUsageAlerts and ChangeMyUsageAlerts
//
// IMPORTANT NOTES:
// - Presenter (ADR-0001): no markup
// =========================================================
public sealed class MyUsageAlertsPresenter : PlatformPresenter<MyUsageAlertsState>
{
    private readonly GetMyUsageAlertsUseCase _get;

    private readonly ChangeMyUsageAlertsUseCase _change;

    public MyUsageAlertsPresenter(GetMyUsageAlertsUseCase get, ChangeMyUsageAlertsUseCase change, PlatformUseCaseScope scope, ILogger<MyUsageAlertsPresenter> logger)
        : base(scope, MyUsageAlertsState.Initial, logger)
    {
        _get = get ?? throw new ArgumentNullException(nameof(get));
        _change = change ?? throw new ArgumentNullException(nameof(change));
    }

    public async Task LoadAsync()
    {
        GetMyUsageAlertsResponse? response = null;
        Error? error = await RunUseCaseAsync(async (context, cancellationToken) =>
        {
            response = await _get.ExecuteAsync(context, new GetMyUsageAlertsRequest(), cancellationToken);
            return null;
        });

        SetState(State with { Loaded = true, Allowed = response?.Allowed ?? false, On = response?.On ?? false, Error = error });
    }

    public async Task SetAsync(bool on)
    {
        Error? error = await RunUseCaseAsync(async (context, cancellationToken) =>
            (await _change.ExecuteAsync(context, new ChangeMyUsageAlertsRequest { On = on }, cancellationToken)).Error);

        await LoadAsync();
        SetState(State with { DoneKey = error is null ? (on ? "ui.my_usage_alerts.on_done" : "ui.my_usage_alerts.off_done") : null, Error = error });
    }
}
