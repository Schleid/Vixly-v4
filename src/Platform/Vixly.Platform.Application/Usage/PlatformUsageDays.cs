namespace Vixly.Platform.Application.Usage;

// =========================================================
// FILE: PlatformUsageDays.cs
//
// PURPOSE:
// The days of the usage counts, in a company's time zone (usage counts, owner 2026-12-09).
//
// RESPONSIBILITIES:
// - Give a company's day for a moment
// - Name how far back Operations may send and how far back Control asks for missing days
//
// IMPORTANT NOTES:
// - An unknown time zone falls back to UTC; the company's settings already refuse one
// - Operations decides a company's day with its own time zone setting; Control's is only used to ask for missing days
// =========================================================
public static class PlatformUsageDays
{
    // Operations sends missing days up to 30 days back; a little more is accepted for a report that waited.
    public const int MaxBackDays = 35;

    public const int MissingWindowDays = 30;

    public static DateOnly Today(DateTimeOffset utc, string? timeZone)
    {
        TimeZoneInfo zone = !string.IsNullOrWhiteSpace(timeZone) && TimeZoneInfo.TryFindSystemTimeZoneById(timeZone.Trim(), out TimeZoneInfo? found) ? found : TimeZoneInfo.Utc;
        return DateOnly.FromDateTime(TimeZoneInfo.ConvertTime(utc, zone).DateTime);
    }

    public static DateTime Local(DateTimeOffset utc, string? timeZone)
    {
        TimeZoneInfo zone = !string.IsNullOrWhiteSpace(timeZone) && TimeZoneInfo.TryFindSystemTimeZoneById(timeZone.Trim(), out TimeZoneInfo? found) ? found : TimeZoneInfo.Utc;
        return TimeZoneInfo.ConvertTime(utc, zone).DateTime;
    }

    // Operations keeps its own time zone setting, which may differ from Control's: a day is accepted from 14 hours ahead of UTC.
    public static DateOnly LatestDay(DateTimeOffset utcNow) => DateOnly.FromDateTime(utcNow.UtcDateTime.AddHours(14));
}
