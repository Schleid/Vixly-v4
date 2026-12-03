using Microsoft.Extensions.Logging;
using Vixly.Platform.Application.UseCases.Tenants.ListPlatformTenantDataExports;
using Vixly.Platform.Application.UseCases.Tenants.RequestPlatformTenantDataExport;
using Vixly.Shared.Kernel.Errors;

namespace Vixly.Platform.Web.Features.Tenants;

// =========================================================
// FILE: TenantDataExportPresenter.cs
//
// PURPOSE:
// Behaviour of the data export section of a closed company (owner, 2026-11-26).
//
// RESPONSIBILITIES:
// - Load the newest exports
// - Ask for a new one and load again
//
// IMPORTANT NOTES:
// - Operations prepares it and emails the Owner on file; Control never sees the data
// =========================================================
public sealed class TenantDataExportPresenter : PlatformPresenter<TenantDataExportState>
{
    private readonly ListPlatformTenantDataExportsUseCase _list;

    private readonly RequestPlatformTenantDataExportUseCase _request;

    public TenantDataExportPresenter(ListPlatformTenantDataExportsUseCase list, RequestPlatformTenantDataExportUseCase request, PlatformUseCaseScope scope, ILogger<TenantDataExportPresenter> logger)
        : base(scope, TenantDataExportState.Initial, logger)
    {
        _list = list ?? throw new ArgumentNullException(nameof(list));
        _request = request ?? throw new ArgumentNullException(nameof(request));
    }

    public async Task LoadAsync(Guid platformTenantId)
    {
        ListPlatformTenantDataExportsResponse? response = null;
        Error? error = await RunUseCaseAsync(async (context, cancellationToken) =>
        {
            response = await _list.ExecuteAsync(context, new ListPlatformTenantDataExportsRequest { PlatformTenantId = platformTenantId }, cancellationToken);
            return response.Error;
        });

        SetState(error is null && response is not null
            ? State with { Items = response.Items, Refusal = response.Refusal, IsClosed = response.IsClosed, Loaded = true, Error = null }
            : State with { Loaded = true, Error = error });
    }

    public async Task RequestAsync(Guid platformTenantId)
    {
        Error? error = await RunUseCaseAsync(async (context, cancellationToken) =>
            (await _request.ExecuteAsync(context, new RequestPlatformTenantDataExportRequest { PlatformTenantId = platformTenantId }, cancellationToken)).Error);

        if (error is not null)
        {
            SetState(State with { DoneKey = null, Error = error });
            return;
        }

        SetState(State with { DoneKey = "ui.tenants.export_requested", Error = null });
        await LoadAsync(platformTenantId);
    }
}
