using Microsoft.Extensions.Logging;
using Vixly.Platform.Application.UseCases.Compliance.AddPlatformServiceProvider;
using Vixly.Platform.Application.UseCases.Compliance.EndPlatformServiceProvider;
using Vixly.Platform.Application.UseCases.Compliance.ListPlatformServiceProviders;
using Vixly.Platform.Application.UseCases.Compliance.RecordPlatformProviderObjection;
using Vixly.Shared.Kernel.Errors;

namespace Vixly.Platform.Web.Features.Compliance;

// =========================================================
// FILE: ServiceProvidersPresenter.cs
//
// PURPOSE:
// Behaviour of the register of service providers (owner, 2026-12-03).
//
// RESPONSIBILITIES:
// - Load the register
// - Add a provider, end one, record an objection
//
// IMPORTANT NOTES:
// - Adding and ending need the second factor
// =========================================================
public sealed class ServiceProvidersPresenter : CompliancePresenter<ServiceProvidersState>
{
    private readonly ListPlatformServiceProvidersUseCase _list;

    private readonly AddPlatformServiceProviderUseCase _add;

    private readonly EndPlatformServiceProviderUseCase _end;

    private readonly RecordPlatformProviderObjectionUseCase _object;

    public ServiceProvidersPresenter(ListPlatformServiceProvidersUseCase list, AddPlatformServiceProviderUseCase add, EndPlatformServiceProviderUseCase end,
        RecordPlatformProviderObjectionUseCase objection, PlatformUseCaseScope scope, ILogger<ServiceProvidersPresenter> logger)
        : base(scope, ServiceProvidersState.Initial, logger)
    {
        _list = list ?? throw new ArgumentNullException(nameof(list));
        _add = add ?? throw new ArgumentNullException(nameof(add));
        _end = end ?? throw new ArgumentNullException(nameof(end));
        _object = objection ?? throw new ArgumentNullException(nameof(objection));
    }

    public async Task LoadAsync()
    {
        ListPlatformServiceProvidersResponse? response = null;
        Error? error = await RunUseCaseAsync(async (context, cancellationToken) =>
        {
            response = await _list.ExecuteAsync(context, new ListPlatformServiceProvidersRequest(), cancellationToken);
            return response.Error;
        });

        SetState(error is null && response is not null
            ? State with { Providers = response.Providers, NoticeDays = response.NoticeDays, CanManage = response.CanManage, Loaded = true }
            : State with { Loaded = true, Error = error });
    }

    public Task<bool> AddAsync(AddPlatformServiceProviderRequest request) =>
        ActAsync(async (context, cancellationToken) => (await _add.ExecuteAsync(context, request, cancellationToken)).Error, "ui.compliance.provider_added");

    public Task<bool> EndAsync(Guid providerId, DateOnly endsOn) =>
        ActAsync(async (context, cancellationToken) => (await _end.ExecuteAsync(context, new EndPlatformServiceProviderRequest { ProviderId = providerId, EndsOn = endsOn },
            cancellationToken)).Error, "ui.compliance.provider_ended");

    public Task<bool> ObjectAsync(Guid providerId, string? tenantCode, string? note) =>
        ActAsync(async (context, cancellationToken) => (await _object.ExecuteAsync(context, new RecordPlatformProviderObjectionRequest
        {
            ProviderId = providerId, TenantCode = tenantCode, Note = note
        }, cancellationToken)).Error, "ui.compliance.objection_recorded");

    protected override Task ReloadAsync() => LoadAsync();
}
