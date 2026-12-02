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

namespace Vixly.Operations.Application.UseCases.Collections.GetOperationsCollectionArea;

// =========================================================
// FILE: GetOperationsCollectionAreaUseCase.cs
//
// PURPOSE:
// Open a pickup area to edit, or a blank one to create.
//
// RESPONSIBILITIES:
// - Check the right and the plan, then do the work
//
// IMPORTANT NOTES:
// - Door pickup is a plan feature (owner, 2026-12-02): refused while the plan leaves it out
// - Settings rights: ops.settings.view to see, ops.settings.edit to change
// =========================================================
public sealed class GetOperationsCollectionAreaUseCase
{
    private readonly OperationsAccess _access;

    private readonly IOperationsPlanFeatures _features;

    private readonly IOperationsCollectionAreaRepository _areas;

    private readonly IOperationsLocationRepository _locations;

    public GetOperationsCollectionAreaUseCase(
        OperationsAccess access,
        IOperationsPlanFeatures features,
        IOperationsCollectionAreaRepository areas,
        IOperationsLocationRepository locations)
    {
        _access = access ?? throw new ArgumentNullException(nameof(access));
        _features = features ?? throw new ArgumentNullException(nameof(features));
        _areas = areas ?? throw new ArgumentNullException(nameof(areas));
        _locations = locations ?? throw new ArgumentNullException(nameof(locations));
    }

    public async Task<GetOperationsCollectionAreaResponse> ExecuteAsync(OperationsAuthorizationContext context, GetOperationsCollectionAreaRequest request, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(context);
        ArgumentNullException.ThrowIfNull(request);
        (OperationsAccessView? access, Error? refused) = await _access.RequireAsync(context, OperationsPermissions.SettingsView, false, cancellationToken);

        if (refused is not null)
        {
            return GetOperationsCollectionAreaResponse.Failure(refused);
        }

        if (!(await _features.GetAsync(context.RequiredTenantId, cancellationToken)).Includes(OperationsPlanModules.DoorPickup))
        {
            return GetOperationsCollectionAreaResponse.Failure(OperationsCommonErrors.NotInPlan);
        }

        IReadOnlyList<OperationsWarehouse> warehouses = await _locations.ListWarehousesAsync(cancellationToken);
        OperationsCollectionAreaView? view = null;

        if (request.AreaId is { } areaId)
        {
            OperationsCollectionArea? area = await _areas.GetAsync(areaId, cancellationToken);

            if (area is null)
            {
                return GetOperationsCollectionAreaResponse.Failure(OperationsCollectionErrors.NotFound);
            }

            view = OperationsCollectionAreaView.Of(area, warehouses.FirstOrDefault(warehouse => warehouse.Id == area.WarehouseId)?.Name ?? string.Empty);
        }

        IReadOnlyList<OperationsWarehouseChoice> choices = warehouses
            .Where(warehouse => warehouse.Status == OperationsLocationStatus.Active || warehouse.Id == view?.WarehouseId)
            .OrderBy(warehouse => warehouse.Name, StringComparer.CurrentCulture)
            .Select(warehouse => new OperationsWarehouseChoice(warehouse.Id, warehouse.Name))
            .ToList();
        return GetOperationsCollectionAreaResponse.Success(view, choices, access!.Has(OperationsPermissions.SettingsEdit));
    }
}
