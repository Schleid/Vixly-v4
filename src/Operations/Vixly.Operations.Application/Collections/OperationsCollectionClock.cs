using Vixly.Operations.Application.Ports;

namespace Vixly.Operations.Application.Collections;

// =========================================================
// FILE: OperationsCollectionClock.cs
//
// PURPOSE:
// The company's local time, for pickup dates and cut-offs (door pickup design 2026-12-01).
//
// RESPONSIBILITIES:
// - Turn now into the company's local date and time
//
// IMPORTANT NOTES:
// - The company's time zone from its settings; UTC when not set
// =========================================================
public static class OperationsCollectionClock
{
    public static DateTime LocalNow(string? timeZone, DateTimeOffset utcNow)
    {
        TimeZoneInfo zone = TimeZoneInfo.TryFindSystemTimeZoneById(timeZone ?? "UTC", out TimeZoneInfo? found) ? found : TimeZoneInfo.Utc;
        return TimeZoneInfo.ConvertTime(utcNow, zone).DateTime;
    }
}
