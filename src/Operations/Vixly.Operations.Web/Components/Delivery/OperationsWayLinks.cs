using System.Globalization;
using Vixly.Operations.Application.Delivery;

namespace Vixly.Operations.Web.Components.Delivery;

// =========================================================
// FILE: OperationsWayLinks.cs
//
// PURPOSE:
// The links that open a stop in the driver's map app (driver and customer apps design 2026-12-10, A-11).
//
// RESPONSIBILITIES:
// - Google Maps, Waze and Apple Maps links to the stop: its place when known, else its address in words
//
// IMPORTANT NOTES:
// - Directions are given by the map app, outside the site; nothing is sent to it but the stop's place or address
// - These are the apps' public link formats; on a phone they open the app when it is installed
// =========================================================
public static class OperationsWayLinks
{
    public static string Google(OperationsDeliveryStopRow stop) => "https://www.google.com/maps/dir/?api=1&travelmode=driving&destination=" + Destination(stop);

    public static string Waze(OperationsDeliveryStopRow stop) =>
        stop.Located ? "https://waze.com/ul?navigate=yes&ll=" + Destination(stop) : "https://waze.com/ul?navigate=yes&q=" + Destination(stop);

    public static string Apple(OperationsDeliveryStopRow stop) => "https://maps.apple.com/?dirflg=d&daddr=" + Destination(stop);

    private static string Destination(OperationsDeliveryStopRow stop)
    {
        ArgumentNullException.ThrowIfNull(stop);
        return stop.Located
            ? stop.Latitude!.Value.ToString("0.######", CultureInfo.InvariantCulture) + "," + stop.Longitude!.Value.ToString("0.######", CultureInfo.InvariantCulture)
            : Uri.EscapeDataString(stop.AddressLine);
    }
}
