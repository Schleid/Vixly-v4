using Microsoft.Extensions.Logging;
using Vixly.Platform.Application.Security;
using Vixly.Platform.Application.UseCases.CompanyData.GetPlatformCompanyDataSettings;
using Vixly.Platform.Application.UseCases.CompanyData.UpdatePlatformCompanyDataSettings;
using Vixly.Shared.Kernel.Errors;

namespace Vixly.Platform.Web.Features.CompanyData;

// =========================================================
// FILE: CompanyDataSettingsPresenter.cs
//
// PURPOSE:
// Behaviour of the company data settings page (owner, 2026-11-27).
//
// RESPONSIBILITIES:
// - Load the settings; save them, asking for the second factor when needed
//
// IMPORTANT NOTES:
// - The use cases check platform.tenants.delete
// =========================================================
public sealed class CompanyDataSettingsPresenter : PlatformPresenter<CompanyDataSettingsState>
{
    private readonly GetPlatformCompanyDataSettingsUseCase _get;

    private readonly UpdatePlatformCompanyDataSettingsUseCase _update;

    public CompanyDataSettingsPresenter(GetPlatformCompanyDataSettingsUseCase get, UpdatePlatformCompanyDataSettingsUseCase update, PlatformUseCaseScope scope,
        ILogger<CompanyDataSettingsPresenter> logger)
        : base(scope, CompanyDataSettingsState.Initial, logger)
    {
        _get = get ?? throw new ArgumentNullException(nameof(get));
        _update = update ?? throw new ArgumentNullException(nameof(update));
    }

    public async Task LoadAsync()
    {
        GetPlatformCompanyDataSettingsResponse? response = null;
        Error? error = await RunUseCaseAsync(async (context, cancellationToken) =>
        {
            response = await _get.ExecuteAsync(context, new GetPlatformCompanyDataSettingsRequest(), cancellationToken);
            return response.Error;
        });

        SetState(error is null && response is not null
            ? State with { Settings = response.Settings, Loaded = true, Version = State.Version + 1 }
            : State with { Loaded = true, Error = error });
    }

    public void CancelStepUp()
    {
        SetState(State with { StepUpPending = false });
    }

    public async Task SaveAsync(CompanyDataSettingsInput input)
    {
        ArgumentNullException.ThrowIfNull(input);
        Error? error = await RunUseCaseAsync(async (context, cancellationToken) => (await _update.ExecuteAsync(context, new UpdatePlatformCompanyDataSettingsRequest
        {
            PaymentRuleOn = input.PaymentRuleOn,
            ExportWindowDays = input.ExportWindowDays,
            DeletionOn = input.DeletionOn,
            DeleteAfterDays = input.DeleteAfterDays,
            UnpaidKeepDays = input.UnpaidKeepDays,
            CloseAfterDays = input.CloseAfterDays,
            ReminderDays = input.ReminderDays
        }, cancellationToken)).Error);

        if (PlatformCommonErrors.StepUpRequired.Equals(error))
        {
            SetState(State with { StepUpPending = true, Error = null });
            return;
        }

        SetState(State with { StepUpPending = false, DoneKey = error is null ? "ui.company_data.saved" : null, Error = error });

        if (error is null)
        {
            await LoadAsync();
        }
    }
}
