using Microsoft.Extensions.Logging;
using Vixly.Platform.Application.UseCases.Compliance.GetPlatformComplianceSettings;
using Vixly.Platform.Application.UseCases.Compliance.UpdatePlatformComplianceSettings;
using Vixly.Shared.Kernel.Errors;

namespace Vixly.Platform.Web.Features.Compliance;

// =========================================================
// FILE: ComplianceSettingsPresenter.cs
//
// PURPOSE:
// Behaviour of the legal periods page (owner, 2026-12-03).
//
// RESPONSIBILITIES:
// - Load and save the periods
//
// IMPORTANT NOTES:
// - Saving asks for the second factor
// =========================================================
public sealed class ComplianceSettingsPresenter : CompliancePresenter<ComplianceSettingsState>
{
    private readonly GetPlatformComplianceSettingsUseCase _get;

    private readonly UpdatePlatformComplianceSettingsUseCase _update;

    public ComplianceSettingsPresenter(GetPlatformComplianceSettingsUseCase get, UpdatePlatformComplianceSettingsUseCase update, PlatformUseCaseScope scope,
        ILogger<ComplianceSettingsPresenter> logger)
        : base(scope, ComplianceSettingsState.Initial, logger)
    {
        _get = get ?? throw new ArgumentNullException(nameof(get));
        _update = update ?? throw new ArgumentNullException(nameof(update));
    }

    public async Task LoadAsync()
    {
        GetPlatformComplianceSettingsResponse? response = null;
        Error? error = await RunUseCaseAsync(async (context, cancellationToken) =>
        {
            response = await _get.ExecuteAsync(context, new GetPlatformComplianceSettingsRequest(), cancellationToken);
            return response.Error;
        });

        SetState(error is null && response is not null
            ? State with
            {
                ProviderNoticeDays = response.ProviderNoticeDays, DataRequestDays = response.DataRequestDays, IncidentCompanyHours = response.IncidentCompanyHours,
                IncidentAuthorityDays = response.IncidentAuthorityDays, CanManage = response.CanManage, Loaded = true
            }
            : State with { Loaded = true, Error = error });
    }

    public Task<bool> SaveAsync(UpdatePlatformComplianceSettingsRequest request) =>
        ActAsync(async (context, cancellationToken) => (await _update.ExecuteAsync(context, request, cancellationToken)).Error, "ui.compliance.settings_saved");

    protected override Task ReloadAsync() => LoadAsync();
}
