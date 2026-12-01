using Microsoft.Extensions.Logging;
using Vixly.Platform.Application.Security;
using Vixly.Platform.Application.UseCases.CompanyData.HoldPlatformTenantDeletion;
using Vixly.Platform.Application.UseCases.CompanyData.ListPlatformTenantDeletions;
using Vixly.Platform.Application.UseCases.CompanyData.ReleasePlatformTenantDeletion;
using Vixly.Shared.Kernel.Errors;

namespace Vixly.Platform.Web.Features.Tenants;

// =========================================================
// FILE: TenantDataDeletionPresenter.cs
//
// PURPOSE:
// Behaviour of the Data deletion section of a company (owner, 2026-11-27).
//
// RESPONSIBILITIES:
// - Load the deletions; put one on hold with a reason, or lift the hold, asking for the second factor when needed
//
// IMPORTANT NOTES:
// - The use cases check platform.tenants.delete
// =========================================================
public sealed class TenantDataDeletionPresenter : PlatformPresenter<TenantDataDeletionState>
{
    private readonly ListPlatformTenantDeletionsUseCase _list;

    private readonly HoldPlatformTenantDeletionUseCase _hold;

    private readonly ReleasePlatformTenantDeletionUseCase _release;

    private Func<Task>? _retry;

    public TenantDataDeletionPresenter(ListPlatformTenantDeletionsUseCase list, HoldPlatformTenantDeletionUseCase hold, ReleasePlatformTenantDeletionUseCase release, PlatformUseCaseScope scope,
        ILogger<TenantDataDeletionPresenter> logger)
        : base(scope, TenantDataDeletionState.Initial, logger)
    {
        _list = list ?? throw new ArgumentNullException(nameof(list));
        _hold = hold ?? throw new ArgumentNullException(nameof(hold));
        _release = release ?? throw new ArgumentNullException(nameof(release));
    }

    public async Task LoadAsync(Guid platformTenantId)
    {
        ListPlatformTenantDeletionsResponse? response = null;
        Error? error = await RunUseCaseAsync(async (context, cancellationToken) =>
        {
            response = await _list.ExecuteAsync(context, new ListPlatformTenantDeletionsRequest { PlatformTenantId = platformTenantId }, cancellationToken);
            return response.Error;
        });

        SetState(error is null && response is not null
            ? State with { Items = response.Items, DeletionOn = response.DeletionOn, Owed = response.Owed, Loaded = true, Error = null }
            : State with { Loaded = true, Error = error });
    }

    public Task HoldAsync(Guid platformTenantId, Guid deletionId, string? reason) =>
        ActAsync(platformTenantId, "ui.tenants.deletion_held", async (context, cancellationToken) =>
            (await _hold.ExecuteAsync(context, new HoldPlatformTenantDeletionRequest { DeletionId = deletionId, Reason = reason }, cancellationToken)).Error,
            () => HoldAsync(platformTenantId, deletionId, reason));

    public Task ReleaseAsync(Guid platformTenantId, Guid deletionId) =>
        ActAsync(platformTenantId, "ui.tenants.deletion_released", async (context, cancellationToken) =>
            (await _release.ExecuteAsync(context, new ReleasePlatformTenantDeletionRequest { DeletionId = deletionId }, cancellationToken)).Error,
            () => ReleaseAsync(platformTenantId, deletionId));

    public Task ConfirmStepUpAsync() => _retry is { } retry ? retry() : Task.CompletedTask;

    public void CancelStepUp()
    {
        _retry = null;
        SetState(State with { StepUpPending = false });
    }

    private async Task ActAsync(Guid platformTenantId, string doneKey, Func<PlatformAuthorizationContext, CancellationToken, Task<Error?>> action, Func<Task> retry)
    {
        Error? error = await RunUseCaseAsync(action);

        if (PlatformCommonErrors.StepUpRequired.Equals(error))
        {
            _retry = retry;
            SetState(State with { StepUpPending = true, Error = null });
            return;
        }

        _retry = null;
        SetState(State with { StepUpPending = false, DoneKey = error is null ? doneKey : null, Error = error });

        if (error is null)
        {
            await LoadAsync(platformTenantId);
        }
    }
}
