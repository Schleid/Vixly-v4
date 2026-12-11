using Vixly.Operations.Application.Ports;

namespace Vixly.Operations.Application.Delivery;

// =========================================================
// FILE: OperationsRouteOrder.cs
//
// PURPOSE:
// Orders a route's stops from the closest to the farthest (driver and customer apps design 2026-12-10, section 4.2; owner A-2: straight line first).
//
// RESPONSIBILITIES:
// - Start at the warehouse and always go to the nearest stop not visited yet, as the crow flies
// - Keep the time windows first: a stop that is ready later comes after the stops ready earlier
// - Put the stops without a place at the end, in their current order
//
// IMPORTANT NOTES:
// - No map service call: free, and good enough inside a town; road times can come later
// - Pure function; the use case renumbers the stops
// =========================================================
public static class OperationsRouteOrder
{
    private const double EarthRadiusKm = 6371.0088;

    public static IReadOnlyList<Guid> Order(OperationsGeoPoint? start, IReadOnlyList<OperationsRouteOrderStop> stops)
    {
        ArgumentNullException.ThrowIfNull(stops);
        List<Guid> order = new(stops.Count);
        OperationsGeoPoint? here = start;

        foreach (IGrouping<TimeOnly, OperationsRouteOrderStop> window in stops.Where(stop => stop.Point is not null)
            .GroupBy(stop => stop.ReadyFrom ?? TimeOnly.MinValue).OrderBy(group => group.Key))
        {
            List<OperationsRouteOrderStop> left = window.OrderBy(stop => stop.Sequence).ToList();

            while (left.Count > 0)
            {
                OperationsRouteOrderStop next = here is null ? left[0] : left.MinBy(stop => KilometresBetween(here, stop.Point!))!;
                order.Add(next.Id);
                here = next.Point;
                left.Remove(next);
            }
        }

        order.AddRange(stops.Where(stop => stop.Point is null).OrderBy(stop => stop.Sequence).Select(stop => stop.Id));
        return order;
    }

    // The great-circle distance (haversine), in kilometres.
    public static double KilometresBetween(OperationsGeoPoint from, OperationsGeoPoint to)
    {
        ArgumentNullException.ThrowIfNull(from);
        ArgumentNullException.ThrowIfNull(to);
        double lat1 = Radians((double)from.Latitude);
        double lat2 = Radians((double)to.Latitude);
        double dLat = lat2 - lat1;
        double dLng = Radians((double)(to.Longitude - from.Longitude));
        double a = Math.Pow(Math.Sin(dLat / 2), 2) + (Math.Cos(lat1) * Math.Cos(lat2) * Math.Pow(Math.Sin(dLng / 2), 2));
        return 2 * EarthRadiusKm * Math.Asin(Math.Min(1, Math.Sqrt(a)));
    }

    private static double Radians(double degrees) => degrees * Math.PI / 180;
}
