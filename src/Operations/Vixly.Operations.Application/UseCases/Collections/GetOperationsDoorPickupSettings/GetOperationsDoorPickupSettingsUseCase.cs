using Vixly.Operations.Application.Audit;
using Vixly.Operations.Application.Collections;
using Vixly.Operations.Application.Plans;
using Vixly.Operations.Application.Ports;
using Vixly.Operations.Application.Security;
using Vixly.Operations.Domain.Access;
using Vixly.Operations.Domain.Collections;
using Vixly.Operations.Domain.Common;
using Vixly.Operations.Domain.Locations;
using Vixly.Operations.Domain.Settings;
using Vixly.Shared.Kernel.Domain;
using Vixly.Shared.Kernel.Errors;

namespace Vixly.Operations.Application.UseCases.Collections.GetOperationsDoorPickupSettings;

// =========================================================
// FILE: GetOperationsDoorPickupSettingsUseCase.cs
//
// PURPOSE:
// Show Settings → Door pickup: whether it is offered and the pickup areas.
//
// RESPONSIBILITIES:
// - Check the right and the plan, then do the work
//
// IMPORTANT NOTES:
// - Door pickup is a plan feature (owner, 2026-12-02): refused while the plan leaves it out
// - Settings rights: ops.settings.view to see, ops.settings.edit to change
// =========================================================
public sealed class GetOperationsDoorPickupSettingsUseCase
{
    private readonly OperationsAccess _access;

    private readonly IOperationsPlanFeatures _features;

    private readonly IOperationsSettingsRepository _settings;

    private readonly IOperationsCollectionAreaRepository _areas;

    private readonly IOperationsLocationRepository _locations;

    public GetOperationsDoorPickupSettingsUseCase(
        OperationsAccess access,
        IOperationsPlanFeatures features,
        IOperationsSettingsRepository settings,
        IOperationsCollectionAreaRepository areas,
        IOperationsLocationRepository locations)
    {
        _access = access ?? throw new ArgumentNullException(nameof(access));
        _features = features ?? throw new ArgumentNullException(nameof(features));
        _settings = settings ?? throw new ArgumentNullException(nameof(settings));
        _areas = areas ?? throw new ArgumentNullException(nameof(areas));
        _locations = locations ?? throw new ArgumentNullException(nameof(locations));
    }

    public async Task<GetOperationsDoorPickupSettingsResponse> ExecuteAsync(OperationsAuthorizationContext context, GetOperationsDoorPickupSettingsRequest request, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(context);
        ArgumentNullException.ThrowIfNull(request);
        (OperationsAccessView? access, Error? refused) = await _access.RequireAsync(context, OperationsPermissions.SettingsView, false, cancellationToken);

        if (refused is not null)
        {
            return GetOperationsDoorPickupSettingsResponse.Failure(refused);
        }

        if (!(await _features.GetAsync(context.RequiredTenantId, cancellationToken)).Includes(OperationsPlanModules.DoorPickup))
        {
            return GetOperationsDoorPickupSettingsResponse.Failure(OperationsCommonErrors.NotInPlan);
        }

        OperationsTenantSettings? settings = await _settings.FindAsync(cancellationToken);
        Dictionary<Guid, string> names = (await _locations.ListWarehousesAsync(cancellationToken)).ToDictionary(warehouse => warehouse.Id, warehouse => warehouse.Name);
        IReadOnlyList<OperationsCollectionAreaView> areas = (await _areas.ListAsync(cancellationToken))
            .Select(area => OperationsCollectionAreaView.Of(area, names.TryGetValue(area.WarehouseId, out string? name) ? name : string.Empty))
            .ToList();
        return GetOperationsDoorPickupSettingsResponse.Success(settings?.DoorPickupOffered ?? false, areas, access!.Has(OperationsPermissions.SettingsEdit),
            settings?.CurrencyCode ?? OperationsTenantSettings.DefaultCurrency, settings?.DoorPickupCashAtDoor ?? false);
    }
}
