using System.Globalization;
using Microsoft.Extensions.Localization;
using Vixly.Operations.Application.Site;
using Vixly.Operations.Domain.Branding;
using Vixly.Operations.Domain.Locations;
using Vixly.Operations.Resources;
using Vixly.Shared.Localization;

namespace Vixly.Operations.Web.Site;

// =========================================================
// FILE: OperationsSiteContact.cs
//
// PURPOSE:
// What the Contact page of the company's website works out once: the countries, the chosen country and the opening status (owner, 2026-11-19).
//
// RESPONSIBILITIES:
// - List the countries with a contact or a public location, A to Z by name in the page language
// - Choose the country: the one asked for, else the visitor's when the company is there, else the first
// - Say whether the company is open now and until when, or when it opens next
//
// IMPORTANT NOTES:
// - One set of hours for the whole company (owner, 2026-11-19); the status needs the company's time zone, none without it
// - Never invents a value: no hours, no status
// =========================================================
public sealed class OperationsSiteContact
{
    private OperationsSiteContact(IReadOnlyList<string> countries, string? country, OperationsOpeningWeek hours, string? status, int? today, bool open = false)
    {
        Open = open;
        Countries = countries;
        Country = country;
        Hours = hours;
        Status = status;
        Today = today;
    }

    public IReadOnlyList<string> Countries { get; }

    public string? Country { get; }

    public OperationsOpeningWeek Hours { get; }

    public string? Status { get; }

    public bool Open { get; }

    // The ISO day it is where the company works (1 Monday … 7 Sunday); null without a time zone.
    public int? Today { get; }

    public static OperationsSiteContact For(OperationsSitePage page, IStringLocalizer<OperationsText> text, string? requested, string? visitor, DateTimeOffset utcNow)
    {
        ArgumentNullException.ThrowIfNull(page);
        ArgumentNullException.ThrowIfNull(text);

        IReadOnlyList<string> countries = page.Site.Countries
            .OrderBy(code => OperationsCountries.Name(text, code), StringComparer.CurrentCulture)
            .ToList();
        string? country = Pick(countries, requested) ?? Pick(countries, visitor) ?? countries.FirstOrDefault();
        OperationsOpeningWeek hours = page.Site.Settings.Hours;

        if (hours.IsEmpty || page.Site.TimeZone is not { } zone)
        {
            return new OperationsSiteContact(countries, country, hours, null, null);
        }

        DateTime local = OperationsTimeZones.Local(utcNow, zone);
        return new OperationsSiteContact(countries, country, hours, Describe(text, hours, local), OperationsOpeningWeek.IsoDay(local.DayOfWeek), hours.At(local).Open);
    }

    public static string Time(TimeOnly time) => time.ToString("t", CultureInfo.CurrentCulture);

    public static string Ranges(IStringLocalizer<OperationsText> text, IReadOnlyList<(TimeOnly From, TimeOnly To)> ranges)
    {
        ArgumentNullException.ThrowIfNull(text);
        ArgumentNullException.ThrowIfNull(ranges);

        return ranges.Count == 0
            ? text["site.contact.closed_all_day"]
            : string.Join(", ", ranges.Select(range => Time(range.From) + " – " + Time(range.To)));
    }

    public static string DayName(int isoDay) => CultureInfo.CurrentCulture.DateTimeFormat.GetDayName(OperationsOpeningWeek.DayOf(isoDay));

    private static string? Pick(IReadOnlyList<string> countries, string? code) =>
        string.IsNullOrWhiteSpace(code) ? null : countries.FirstOrDefault(item => string.Equals(item, code.Trim(), StringComparison.OrdinalIgnoreCase));

    private static string? Describe(IStringLocalizer<OperationsText> text, OperationsOpeningWeek hours, DateTime local)
    {
        (bool open, TimeOnly? closesAt, DateTime? next) = hours.At(local);

        if (open && closesAt is { } closes)
        {
            return VixlyText.Format(text, "site.contact.open_now", "time", Time(closes));
        }

        if (next is not { } opens)
        {
            return null;
        }

        string at = Time(TimeOnly.FromDateTime(opens));
        int days = (opens.Date - local.Date).Days;

        return days switch
        {
            0 => VixlyText.Format(text, "site.contact.closed_today", "time", at),
            1 => VixlyText.Format(text, "site.contact.closed_tomorrow", "time", at),
            _ => VixlyText.Format(text, "site.contact.closed_day", new Dictionary<string, object>(StringComparer.Ordinal)
            {
                ["day"] = DayName(OperationsOpeningWeek.IsoDay(opens.DayOfWeek)),
                ["time"] = at
            })
        };
    }
}
