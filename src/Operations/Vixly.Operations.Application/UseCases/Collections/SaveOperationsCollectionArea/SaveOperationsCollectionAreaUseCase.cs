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

namespace Vixly.Operations.Application.UseCases.Collections.SaveOperationsCollectionArea;

// =========================================================
// FILE: SaveOperationsCollectionAreaUseCase.cs
//
// PURPOSE:
// Create or change a pickup area.
//
// RESPONSIBILITIES:
// - Check the right and the plan, then do the work
//
// IMPORTANT NOTES:
// - Door pickup is a plan feature (owner, 2026-12-02): refused while the plan leaves it out
// - Settings rights: ops.settings.view to see, ops.settings.edit to change
// =========================================================
public sealed class SaveOperationsCollectionAreaUseCase
{
    private readonly OperationsAccess _access;

    private readonly IOperationsPlanFeatures _features;

    private readonly IOperationsCollectionAreaRepository _areas;

    private readonly IOperationsLocationRepository _locations;

    private readonly OperationsAuditTrail _audit;

    private readonly IOperationsUnitOfWork _unitOfWork;

    private readonly TimeProvider _timeProvider;

    public SaveOperationsCollectionAreaUseCase(
        OperationsAccess access,
        IOperationsPlanFeatures features,
        IOperationsCollectionAreaRepository areas,
        IOperationsLocationRepository locations,
        OperationsAuditTrail audit,
        IOperationsUnitOfWork unitOfWork,
        TimeProvider timeProvider)
    {
        _access = access ?? throw new ArgumentNullException(nameof(access));
        _features = features ?? throw new ArgumentNullException(nameof(features));
        _areas = areas ?? throw new ArgumentNullException(nameof(areas));
        _locations = locations ?? throw new ArgumentNullException(nameof(locations));
        _audit = audit ?? throw new ArgumentNullException(nameof(audit));
        _unitOfWork = unitOfWork ?? throw new ArgumentNullException(nameof(unitOfWork));
        _timeProvider = timeProvider ?? throw new ArgumentNullException(nameof(timeProvider));
    }

    public async Task<SaveOperationsCollectionAreaResponse> ExecuteAsync(OperationsAuthorizationContext context, SaveOperationsCollectionAreaRequest request, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(context);
        ArgumentNullException.ThrowIfNull(request);
        (OperationsAccessView? access, Error? refused) = await _access.RequireAsync(context, OperationsPermissions.SettingsEdit, false, cancellationToken);

        if (refused is not null)
        {
            return SaveOperationsCollectionAreaResponse.Failure(refused);
        }

        if (!(await _features.GetAsync(context.RequiredTenantId, cancellationToken)).Includes(OperationsPlanModules.DoorPickup))
        {
            return SaveOperationsCollectionAreaResponse.Failure(OperationsCommonErrors.NotInPlan);
        }

        if (request.Terms is null)
        {
            return SaveOperationsCollectionAreaResponse.Failure(OperationsCollectionErrors.NameRequired);
        }

        OperationsWarehouse? warehouse = (await _locations.ListWarehousesAsync(cancellationToken)).FirstOrDefault(item => item.Id == request.Terms.WarehouseId);
        IReadOnlyList<OperationsCollectionArea> all = await _areas.ListAsync(cancellationToken);
        OperationsCollectionArea? area = request.AreaId is { } areaId ? await _areas.GetAsync(areaId, cancellationToken) : null;

        if (request.AreaId is not null && area is null)
        {
            return SaveOperationsCollectionAreaResponse.Failure(OperationsCollectionErrors.NotFound);
        }

        if (warehouse is null || (warehouse.Status != OperationsLocationStatus.Active && warehouse.Id != area?.WarehouseId))
        {
            return SaveOperationsCollectionAreaResponse.Failure(OperationsCollectionErrors.WarehouseRequired);
        }

        if (area is null && all.Count >= OperationsCollectionArea.MaxAreas)
        {
            return SaveOperationsCollectionAreaResponse.Failure(OperationsCollectionErrors.TooManyAreas);
        }

        DateTimeOffset utcNow = _timeProvider.GetUtcNow();
        object? before = area is null ? null : Snapshot(area);
        bool created = area is null;

        try
        {
            if (area is null)
            {
                area = OperationsCollectionArea.Create(context.RequiredTenantId, request.Terms, utcNow);
            }
            else
            {
                area.Change(request.Terms, request.Active, utcNow);
            }
        }
        catch (DomainException exception)
        {
            _unitOfWork.DiscardChanges();
            return SaveOperationsCollectionAreaResponse.Failure(exception.Error);
        }

        // An address belongs to one area only: no postal code or city of an active area is served by another active area.
        if (area.IsActive && all.Where(other => other.Id != area.Id && other.IsActive).Any(other => Overlaps(area, other)))
        {
            _unitOfWork.DiscardChanges();
            return SaveOperationsCollectionAreaResponse.Failure(OperationsCollectionErrors.Overlap);
        }

        if (created)
        {
            _areas.Add(area);
        }

        _audit.Record(access!.User.Id, created ? "ops.collections.area_created" : "ops.collections.area_changed", nameof(OperationsCollectionArea), area.Id, before: before, after: Snapshot(area));

        if (await _unitOfWork.SaveChangesAsync(cancellationToken))
        {
            return SaveOperationsCollectionAreaResponse.Success(area.Id);
        }

        _unitOfWork.DiscardChanges();
        return SaveOperationsCollectionAreaResponse.Failure(OperationsCommonErrors.ConcurrencyConflict);
    }

    private static bool Overlaps(OperationsCollectionArea area, OperationsCollectionArea other)
    {
        foreach (string code in area.PostalCodeList)
        {
            string bare = code.TrimEnd('*');

            if (other.PostalCodeList.Any(entry => entry == code || (code.EndsWith('*') && entry.StartsWith(bare, StringComparison.Ordinal))
                || (entry.EndsWith('*') && bare.StartsWith(entry[..^1], StringComparison.Ordinal))))
            {
                return true;
            }
        }

        return area.CityList.Any(city => other.CityList.Contains(city, StringComparer.OrdinalIgnoreCase));
    }

    private static object Snapshot(OperationsCollectionArea area) => new
    {
        name = area.Name, warehouse = area.WarehouseId, postal = area.PostalCodes, cities = area.Cities, weekdays = area.Weekdays.ToString(), from = area.WindowFrom.ToString("HH:mm"),
        to = area.WindowTo.ToString("HH:mm"), cutoffDays = area.CutoffDays, cutoff = area.CutoffTime.ToString("HH:mm"), capacity = area.Capacity, fee = area.Fee.ToString(),
        amount = area.FeeAmount, freeFrom = area.FreeFromPieces, missed = area.MissedFee, active = area.IsActive
    };
}
