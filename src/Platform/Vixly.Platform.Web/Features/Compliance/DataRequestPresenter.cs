using Microsoft.Extensions.Logging;
using Vixly.Platform.Application.UseCases.Compliance.AddPlatformDataRequestStep;
using Vixly.Platform.Application.UseCases.Compliance.GetPlatformDataRequest;
using Vixly.Shared.Kernel.Errors;

namespace Vixly.Platform.Web.Features.Compliance;

// =========================================================
// FILE: DataRequestPresenter.cs
//
// PURPOSE:
// Behaviour of one data request (owner, 2026-12-03).
//
// RESPONSIBILITIES:
// - Load the request and its record
// - Add a note or a step (forwarded, answered, closed, reopened) with an optional file
//
// IMPORTANT NOTES:
// - Forwarding emails the company's owner
// =========================================================
public sealed class DataRequestPresenter : CompliancePresenter<DataRequestState>
{
    private readonly GetPlatformDataRequestUseCase _get;

    private readonly AddPlatformDataRequestStepUseCase _step;

    private Guid _requestId;

    public DataRequestPresenter(GetPlatformDataRequestUseCase get, AddPlatformDataRequestStepUseCase step, PlatformUseCaseScope scope, ILogger<DataRequestPresenter> logger)
        : base(scope, DataRequestState.Initial, logger)
    {
        _get = get ?? throw new ArgumentNullException(nameof(get));
        _step = step ?? throw new ArgumentNullException(nameof(step));
    }

    public async Task LoadAsync(Guid requestId)
    {
        _requestId = requestId;
        GetPlatformDataRequestResponse? response = null;
        Error? error = await RunUseCaseAsync(async (context, cancellationToken) =>
        {
            response = await _get.ExecuteAsync(context, new GetPlatformDataRequestRequest { RequestId = requestId }, cancellationToken);
            return response.Error;
        });

        SetState(error is null && response is not null
            ? State with { Request = response.Request, Entries = response.Entries, Today = response.Today, CanManage = response.CanManage, Loaded = true }
            : State with { Loaded = true, Error = error });
    }

    public Task<bool> AddAsync(AddPlatformDataRequestStepRequest request) =>
        ActAsync(async (context, cancellationToken) => (await _step.ExecuteAsync(context, request, cancellationToken)).Error, "ui.compliance.line_added");

    protected override Task ReloadAsync() => LoadAsync(_requestId);
}
