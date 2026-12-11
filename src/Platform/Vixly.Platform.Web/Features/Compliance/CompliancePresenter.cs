using Microsoft.Extensions.Logging;
using Vixly.Platform.Application.Security;
using Vixly.Shared.Kernel.Errors;

namespace Vixly.Platform.Web.Features.Compliance;

// =========================================================
// FILE: CompliancePresenter.cs
//
// PURPOSE:
// What every legal workspace presenter shares (owner, 2026-12-03): run an action, ask for the second factor when needed and run it again once given.
//
// RESPONSIBILITIES:
// - Run an action; on success reload the page and show the done text
// - Keep an action waiting for the second factor; run or drop it
//
// IMPORTANT NOTES:
// - The use cases decide which actions need the second factor
// =========================================================
public abstract class CompliancePresenter<TState> : PlatformPresenter<TState>
    where TState : ComplianceViewState
{
    private Func<Task<bool>>? _waiting;

    protected CompliancePresenter(PlatformUseCaseScope scope, TState initialState, ILogger logger)
        : base(scope, initialState, logger)
    {
    }

    protected abstract Task ReloadAsync();

    protected async Task<bool> ActAsync(Func<PlatformAuthorizationContext, CancellationToken, Task<Error?>> action, string doneKey)
    {
        Error? error = await RunUseCaseAsync(action);

        if (PlatformCommonErrors.StepUpRequired.Equals(error))
        {
            _waiting = () => ActAsync(action, doneKey);
            SetState((TState)(State with { StepUpPending = true, Error = null, DoneKey = null }));
            return false;
        }

        if (error is null)
        {
            await ReloadAsync();
        }

        SetState((TState)(State with { StepUpPending = false, Error = error, DoneKey = error is null ? doneKey : null }));
        return error is null;
    }

    public async Task ConfirmStepUpAsync()
    {
        Func<Task<bool>>? waiting = _waiting;
        _waiting = null;

        if (waiting is not null)
        {
            await waiting();
        }
    }

    public void CancelStepUp()
    {
        _waiting = null;
        SetState((TState)(State with { StepUpPending = false }));
    }

    public void Fail(Error error)
    {
        SetState((TState)(State with { Error = error, DoneKey = null }));
    }
}
