using Vixly.Operations.Application.Locations;
using Vixly.Operations.Application.Ports;
using Vixly.Operations.Domain.Delivery;
using Vixly.Operations.Domain.Locations;
using Vixly.Operations.Domain.Settings;

namespace Vixly.Operations.Application.Delivery;

// =========================================================
// FILE: OperationsArrivalEstimates.cs
//
// PURPOSE:
// How many minutes the driver is from a stop (driver and customer apps design 2026-12-10, section 4.3; owner A-3, A-13).
//
// RESPONSIBILITIES:
// - Estimate from the straight line and an average town speed (free)
// - Once it is under 15 minutes, ask the road travel time a few times at most for the stop (paid, small volume)
// - On each driver's position: mark the next stop "driver nearby" once the estimate reaches the company's minutes
// - For the tracking page: the minutes now, from what is known, without any paid call
//
// IMPORTANT NOTES:
// - Only the next stop to do; only when its address is on the map
// - The caller saves and writes the notice
// =========================================================
public sealed class OperationsArrivalEstimates
{
    // About 30 km/h with the road 30% longer than the straight line: a town drive.
    public const double AverageKmh = 30;

    public const double Detour = 1.3;

    public const int RoadCheckBelowMinutes = 15;

    public const int MaxRoadChecks = 3;

    public static readonly TimeSpan RoadCheckEvery = TimeSpan.FromMinutes(3);

    public static readonly TimeSpan RoadKeptFor = TimeSpan.FromMinutes(5);

    private readonly OperationsAddressPoints _points;

    private readonly IOperationsTravelTimes _travel;

    private readonly TimeProvider _timeProvider;

    public OperationsArrivalEstimates(OperationsAddressPoints points, IOperationsTravelTimes travel, TimeProvider timeProvider)
    {
        _points = points ?? throw new ArgumentNullException(nameof(points));
        _travel = travel ?? throw new ArgumentNullException(nameof(travel));
        _timeProvider = timeProvider ?? throw new ArgumentNullException(nameof(timeProvider));
    }

    public static int StraightMinutes(OperationsGeoPoint from, OperationsGeoPoint to) =>
        (int)Math.Ceiling(OperationsRouteOrder.KilometresBetween(from, to) * Detour / AverageKmh * 60);

    // The minutes from here to the stop: the latest road time when it is recent (less the time since), else the straight-line estimate.
    public static int Minutes(OperationsDeliveryStop stop, OperationsGeoPoint here, OperationsGeoPoint place, DateTimeOffset utcNow)
    {
        ArgumentNullException.ThrowIfNull(stop);
        int straight = StraightMinutes(here, place);

        if (stop.RoadMinutes is { } road && stop.RoadCheckedUtc is { } checkedUtc && utcNow - checkedUtc <= RoadKeptFor)
        {
            return Math.Max(0, road - (int)(utcNow - checkedUtc).TotalMinutes);
        }

        return straight;
    }

    // For the tracking page; none when the stop is not on the map.
    public async Task<int?> MinutesAsync(OperationsDeliveryStop stop, OperationsPostalAddress? address, OperationsGeoPoint here, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(stop);

        if (address is null || (await _points.KnownAsync(new[] { address }, cancellationToken)).GetValueOrDefault(OperationsAddressPoint.KeyOf(address)) is not { } place)
        {
            return null;
        }

        return Minutes(stop, here, place, _timeProvider.GetUtcNow());
    }

    // On a driver's position: the next stop to do, marked nearby when the driver is within the company's minutes. Gives that stop and the minutes, or none.
    public async Task<(OperationsDeliveryStop Stop, int Minutes)?> CheckAsync(OperationsDeliveryRouteView view, OperationsTenantSettings settings, OperationsGeoPoint here,
        CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(view);
        ArgumentNullException.ThrowIfNull(settings);
        ArgumentNullException.ThrowIfNull(here);

        if (!settings.DriverNearby || view.Stops.Where(stop => !stop.IsDone).OrderBy(stop => stop.Sequence).FirstOrDefault() is not { NearbySent: false } next
            || OperationsDeliveryDesk.AddressOf(view, next) is not { } address
            || (await _points.KnownAsync(new[] { address }, cancellationToken)).GetValueOrDefault(OperationsAddressPoint.KeyOf(address)) is not { } place)
        {
            return null;
        }

        DateTimeOffset utcNow = _timeProvider.GetUtcNow();
        int minutes = Minutes(next, here, place, utcNow);

        if (minutes <= RoadCheckBelowMinutes && _travel.IsConfigured && next.RoadChecks < MaxRoadChecks
            && (next.RoadCheckedUtc is null || utcNow - next.RoadCheckedUtc >= RoadCheckEvery))
        {
            int? road = await _travel.MinutesAsync(here, place, cancellationToken);
            next.RoadChecked(road, utcNow);
            minutes = road ?? minutes;
        }

        if (minutes > settings.DriverNearbyMinutes)
        {
            return null;
        }

        next.Nearby(minutes, utcNow);
        return (next, minutes);
    }
}
