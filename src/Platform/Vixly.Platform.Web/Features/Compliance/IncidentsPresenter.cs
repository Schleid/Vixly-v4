using Microsoft.Extensions.Logging;
using Vixly.Platform.Application.UseCases.Compliance.ListPlatformIncidents;
using Vixly.Platform.Application.UseCases.Compliance.OpenPlatformIncident;
using Vixly.Shared.Kernel.Errors;

namespace Vixly.Platform.Web.Features.Compliance;

// =========================================================
// FILE: IncidentsPresenter.cs
//
// PURPOSE:
// Behaviour of the incident list (owner, 2026-12-03).
//
// RESPONSIBILITIES:
// - Load a page of incidents
// - Open a new incident (second factor)
//
// IMPORTANT NOTES:
// - Only platform.compliance.manage opens an incident
// =========================================================
public sealed class IncidentsPresenter : CompliancePresenter<IncidentsState>
{
    private readonly ListPlatformIncidentsUseCase _list;

    private readonly OpenPlatformIncidentUseCase _open;

    private int _page = 1;

    public IncidentsPresenter(ListPlatformIncidentsUseCase list, OpenPlatformIncidentUseCase open, PlatformUseCaseScope scope, ILogger<IncidentsPresenter> logger)
        : base(scope, IncidentsState.Initial, logger)
    {
        _list = list ?? throw new ArgumentNullException(nameof(list));
        _open = open ?? throw new ArgumentNullException(nameof(open));
    }

    public async Task LoadAsync(int page)
    {
        _page = page;
        ListPlatformIncidentsResponse? response = null;
        Error? error = await RunUseCaseAsync(async (context, cancellationToken) =>
        {
            response = await _list.ExecuteAsync(context, new ListPlatformIncidentsRequest { Page = page }, cancellationToken);
            return response.Error;
        });

        SetState(error is null && response?.Incidents is { } result
            ? State with { Items = result.Items, Page = result.Page, TotalPages = result.TotalPages, CanManage = response.CanManage, Loaded = true }
            : State with { Loaded = true, Error = error });
    }

    public Task<bool> OpenAsync(OpenPlatformIncidentRequest request) => ActAsync(async (context, cancellationToken) =>
    {
        OpenPlatformIncidentResponse response = await _open.ExecuteAsync(context, request, cancellationToken);
        SetState(State with { Opened = response.Succeeded ? response.IncidentId : null });
        return response.Error;
    }, "ui.compliance.incident_opened");

    protected override Task ReloadAsync() => LoadAsync(_page);
}
