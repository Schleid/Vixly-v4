using Microsoft.Extensions.Logging;
using Vixly.Platform.Application.UseCases.Compliance.ListPlatformDataRequests;
using Vixly.Platform.Application.UseCases.Compliance.LogPlatformDataRequest;
using Vixly.Platform.Domain.Compliance;
using Vixly.Shared.Kernel.Errors;

namespace Vixly.Platform.Web.Features.Compliance;

// =========================================================
// FILE: DataRequestsPresenter.cs
//
// PURPOSE:
// Behaviour of the data request log (owner, 2026-12-03).
//
// RESPONSIBILITIES:
// - Load a page of requests by status
// - Log a new request and open it
//
// IMPORTANT NOTES:
// - Steps are added on the request's own page
// =========================================================
public sealed class DataRequestsPresenter : CompliancePresenter<DataRequestsState>
{
    private readonly ListPlatformDataRequestsUseCase _list;

    private readonly LogPlatformDataRequestUseCase _log;

    private (PlatformDataRequestStatus? Status, bool Overdue, int Page) _filter = (null, false, 1);

    public DataRequestsPresenter(ListPlatformDataRequestsUseCase list, LogPlatformDataRequestUseCase log, PlatformUseCaseScope scope, ILogger<DataRequestsPresenter> logger)
        : base(scope, DataRequestsState.Initial, logger)
    {
        _list = list ?? throw new ArgumentNullException(nameof(list));
        _log = log ?? throw new ArgumentNullException(nameof(log));
    }

    public async Task LoadAsync(PlatformDataRequestStatus? status, bool overdue, int page)
    {
        _filter = (status, overdue, page);
        ListPlatformDataRequestsResponse? response = null;
        Error? error = await RunUseCaseAsync(async (context, cancellationToken) =>
        {
            response = await _list.ExecuteAsync(context, new ListPlatformDataRequestsRequest { Status = status, OverdueOnly = overdue, Page = page }, cancellationToken);
            return response.Error;
        });

        SetState(error is null && response?.Requests is { } result
            ? State with { Items = result.Items, Today = response.Today, AnswerDays = response.AnswerDays, Page = result.Page, TotalPages = result.TotalPages, CanManage = response.CanManage, Loaded = true }
            : State with { Loaded = true, Error = error });
    }

    public Task<bool> LogAsync(LogPlatformDataRequestRequest request) => ActAsync(async (context, cancellationToken) =>
    {
        LogPlatformDataRequestResponse response = await _log.ExecuteAsync(context, request, cancellationToken);
        SetState(State with { Logged = response.Succeeded ? response.RequestId : null });
        return response.Error;
    }, "ui.compliance.request_logged");

    protected override Task ReloadAsync() => LoadAsync(_filter.Status, _filter.Overdue, _filter.Page);
}
