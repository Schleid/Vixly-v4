using Vixly.Operations.Application.Collections;
using Vixly.Operations.Application.Plans;
using Vixly.Operations.Application.Ports;
using Vixly.Operations.Application.Security;
using Vixly.Operations.Domain.Collections;
using Vixly.Operations.Domain.Common;
using Vixly.Operations.Domain.Settings;

namespace Vixly.Operations.Application.UseCases.Site.GetOperationsPublicPickupCalendar;

// =========================================================
// FILE: GetOperationsPublicPickupCalendarUseCase.cs
//
// PURPOSE:
// The website's Pickup calendar: the company's pickup areas and, for a postal code or an area, the next dates (door pickup design 2026-12-01, section 4.2).
//
// RESPONSIBILITIES:
// - Show the active areas; find the area of a postal code; list its dates still open for booking
//
// IMPORTANT NOTES:
// - Anonymous: the company comes from the host name
// - Shown only while the plan has door pickup and the company offers it
// - Dates in the company's time zone, after the cut-off, eight weeks ahead
// =========================================================
public sealed class GetOperationsPublicPickupCalendarUseCase
{
    private readonly IOperationsPlanFeatures _features;

    private readonly IOperationsSettingsRepository _settings;

    private readonly IOperationsCollectionAreaRepository _areas;

    private readonly IOperationsLocationRepository _locations;

    private readonly TimeProvider _timeProvider;

    public GetOperationsPublicPickupCalendarUseCase(
        IOperationsPlanFeatures features,
        IOperationsSettingsRepository settings,
        IOperationsCollectionAreaRepository areas,
        IOperationsLocationRepository locations,
        TimeProvider timeProvider)
    {
        _features = features ?? throw new ArgumentNullException(nameof(features));
        _settings = settings ?? throw new ArgumentNullException(nameof(settings));
        _areas = areas ?? throw new ArgumentNullException(nameof(areas));
        _locations = locations ?? throw new ArgumentNullException(nameof(locations));
        _timeProvider = timeProvider ?? throw new ArgumentNullException(nameof(timeProvider));
    }

    public async Task<GetOperationsPublicPickupCalendarResponse> ExecuteAsync(OperationsAuthorizationContext context, GetOperationsPublicPickupCalendarRequest request,
        CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(context);
        ArgumentNullException.ThrowIfNull(request);

        OperationsTenantSettings? settings = await _settings.FindAsync(cancellationToken);

        if (settings?.DoorPickupOffered != true || !(await _features.GetAsync(context.RequiredTenantId, cancellationToken)).Includes(OperationsPlanModules.DoorPickup))
        {
            return GetOperationsPublicPickupCalendarResponse.Failure(OperationsCommonErrors.NotFound);
        }

        List<OperationsCollectionArea> active = (await _areas.ListAsync(cancellationToken)).Where(area => area.IsActive).ToList();

        if (active.Count == 0)
        {
            return GetOperationsPublicPickupCalendarResponse.Failure(OperationsCommonErrors.NotFound);
        }

        Dictionary<Guid, string> names = (await _locations.ListWarehousesAsync(cancellationToken)).ToDictionary(warehouse => warehouse.Id, warehouse => warehouse.Name);
        string? postal = OperationsCollectionArea.NormalizePostalCode(request.PostalCode);
        bool typed = !string.IsNullOrWhiteSpace(request.PostalCode);
        OperationsCollectionArea? found = postal is not null && !postal.EndsWith('*')
            ? active.FirstOrDefault(area => area.Covers(postal, null))
            : request.AreaId is { } areaId && !typed ? active.FirstOrDefault(area => area.Id == areaId) : null;
        IReadOnlyList<DateOnly> dates = found?.OpenDates(OperationsCollectionClock.LocalNow(settings.TimeZone, _timeProvider.GetUtcNow())) ?? Array.Empty<DateOnly>();

        return GetOperationsPublicPickupCalendarResponse.Success(
            active.Select(area => View(area, names)).ToList(),
            found is null ? null : View(found, names),
            dates,
            typed && found is null,
            settings.CurrencyCode);
    }

    private static OperationsCollectionAreaView View(OperationsCollectionArea area, Dictionary<Guid, string> names) =>
        OperationsCollectionAreaView.Of(area, names.TryGetValue(area.WarehouseId, out string? name) ? name : string.Empty);
}
