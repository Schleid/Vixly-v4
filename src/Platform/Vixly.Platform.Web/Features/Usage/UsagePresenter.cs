using System.Globalization;
using Microsoft.Extensions.Logging;
using Vixly.Platform.Application.UseCases.Usage.ChangePlatformUsageSettings;
using Vixly.Platform.Application.UseCases.Usage.GetPlatformUsage;
using Vixly.Shared.Kernel.Errors;

namespace Vixly.Platform.Web.Features.Usage;

// =========================================================
// FILE: UsagePresenter.cs
//
// PURPOSE:
// Loads the Usage page and turns customer counts on or off (usage counts, owner 2026-12-09).
//
// RESPONSIBILITIES:
// - Run GetPlatformUsage for the range and filters in the address
// - Run ChangePlatformUsageSettings, then load again
//
// IMPORTANT NOTES:
// - Presenter (ADR-0001): no markup
// - The use cases check platform.usage.view and platform.usage.configure
// =========================================================
public sealed class UsagePresenter : PlatformPresenter<UsageState>
{
    private readonly GetPlatformUsageUseCase _get;

    private readonly ChangePlatformUsageSettingsUseCase _change;

    private UsageQuery _query = UsageQuery.Empty;

    public UsagePresenter(GetPlatformUsageUseCase get, ChangePlatformUsageSettingsUseCase change, PlatformUseCaseScope scope, ILogger<UsagePresenter> logger)
        : base(scope, UsageState.Initial, logger)
    {
        _get = get ?? throw new ArgumentNullException(nameof(get));
        _change = change ?? throw new ArgumentNullException(nameof(change));
    }

    public async Task LoadAsync(UsageQuery query)
    {
        ArgumentNullException.ThrowIfNull(query);
        _query = query;
        GetPlatformUsageResponse? response = null;
        Error? error = await RunUseCaseAsync(async (context, cancellationToken) =>
        {
            response = await _get.ExecuteAsync(context, new GetPlatformUsageRequest
            {
                From = query.From,
                To = query.To,
                TrialOnly = query.Trial,
                TrialEndingSoon = query.Soon,
                PlatformPlanId = query.Plan,
                Status = query.Status,
                Country = query.Country,
                Search = query.Search,
                Language = CultureInfo.CurrentUICulture.TwoLetterISOLanguageName
            }, cancellationToken);
            return response.Error;
        });

        SetState(error is null && response is not null
            ? State with { Loaded = true, Usage = response, Error = null }
            : State with { Loaded = true, Usage = null, Error = error });
    }

    public async Task SetCountCustomersAsync(bool countCustomers)
    {
        Error? error = await RunUseCaseAsync(async (context, cancellationToken) =>
            (await _change.ExecuteAsync(context, new ChangePlatformUsageSettingsRequest { CountCustomers = countCustomers }, cancellationToken)).Error);

        SetState(State with { DoneKey = error is null ? (countCustomers ? "ui.usage.customers_on_done" : "ui.usage.customers_off_done") : null, Error = error });

        if (error is null)
        {
            await LoadAsync(_query);
            SetState(State with { DoneKey = countCustomers ? "ui.usage.customers_on_done" : "ui.usage.customers_off_done" });
        }
    }
}
