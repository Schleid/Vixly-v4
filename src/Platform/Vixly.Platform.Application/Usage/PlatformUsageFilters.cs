using Vixly.Platform.Application.Queries;
using Vixly.Platform.Application.Security;
using Vixly.Platform.Domain.Subscriptions;
using Vixly.Platform.Domain.Usage;
using Vixly.Shared.Kernel.Errors;

namespace Vixly.Platform.Application.Usage;

// =========================================================
// FILE: PlatformUsageFilters.cs
//
// PURPOSE:
// Checks the range and filters of the Usage page and applies them to the companies (usage counts, owner 2026-12-09).
//
// RESPONSIBILITIES:
// - Default to the last 30 days; refuse a range that is reversed, in the future or longer than the 3 years kept
// - Keep the companies the filters ask for; add up the overall figures
//
// IMPORTANT NOTES:
// - "Trial ends soon" is within 7 days; the days are UTC days here (the counts' days follow each company's time zone)
// =========================================================
public static class PlatformUsageFilters
{
    public const int DefaultDays = 30;

    public const int EndingSoonDays = 7;

    public const int MaxRows = 10_000;

    public static (PlatformUsageFilter? Filter, Error? Error) From(DateOnly? from, DateOnly? to, bool trialOnly, bool trialEndingSoon, Guid? planId, string? status, string? country,
        string? search, DateOnly today)
    {
        DateOnly end = to ?? today;
        DateOnly start = from ?? end.AddDays(-(DefaultDays - 1));

        if (start > end || end > today.AddDays(1) || start < PlatformTenantUsageDay.KeepFrom(today).AddDays(-1))
        {
            return (null, PlatformUsageErrors.RangeInvalid);
        }

        PlatformSubscriptionStatus? parsed = null;

        if (!string.IsNullOrWhiteSpace(status))
        {
            if (!Enum.TryParse(status.Trim(), true, out PlatformSubscriptionStatus value) || !Enum.IsDefined(value) || int.TryParse(status, out _))
            {
                return (null, PlatformCommonErrors.RequestInvalid);
            }

            parsed = value;
        }

        string? code = string.IsNullOrWhiteSpace(country) ? null : country.Trim().ToUpperInvariant();

        if (code is not null && (code.Length != 2 || !code.All(char.IsAsciiLetterUpper)))
        {
            return (null, PlatformCommonErrors.RequestInvalid);
        }

        string? text = string.IsNullOrWhiteSpace(search) ? null : search.Trim();

        if (text is { Length: > 100 })
        {
            return (null, PlatformCommonErrors.RequestInvalid);
        }

        return (new PlatformUsageFilter(start, end, trialOnly, trialEndingSoon, planId == Guid.Empty ? null : planId, parsed, code, text), null);
    }

    public static IReadOnlyList<PlatformUsageRow> Apply(IEnumerable<PlatformUsageRow> rows, PlatformUsageFilter filter, DateTimeOffset utcNow)
    {
        ArgumentNullException.ThrowIfNull(rows);
        ArgumentNullException.ThrowIfNull(filter);

        DateTimeOffset soon = utcNow.AddDays(EndingSoonDays);

        return rows
            .Where(row => !filter.TrialOnly || row.SubscriptionStatus == PlatformSubscriptionStatus.Trialing)
            .Where(row => !filter.TrialEndingSoon || (row.SubscriptionStatus == PlatformSubscriptionStatus.Trialing && row.TrialEndsUtc is { } ends && ends <= soon))
            .Where(row => filter.PlatformPlanId is null || row.PlatformPlanId == filter.PlatformPlanId)
            .Where(row => filter.Status is null || row.SubscriptionStatus == filter.Status)
            .Where(row => filter.CountryCode is null || string.Equals(row.CountryCode, filter.CountryCode, StringComparison.OrdinalIgnoreCase))
            .Where(row => filter.Search is null
                || row.TenantName.Contains(filter.Search, StringComparison.OrdinalIgnoreCase)
                || row.TenantCode.Contains(filter.Search, StringComparison.OrdinalIgnoreCase))
            .OrderBy(row => row.TenantName, StringComparer.CurrentCultureIgnoreCase)
            .Take(MaxRows)
            .ToList();
    }

    public static PlatformUsageTotals Totals(IReadOnlyList<PlatformUsageRow> rows, PlatformUsageFilter filter)
    {
        ArgumentNullException.ThrowIfNull(rows);
        ArgumentNullException.ThrowIfNull(filter);

        DateTimeOffset start = new(filter.From.ToDateTime(TimeOnly.MinValue), TimeSpan.Zero);
        DateTimeOffset end = new(filter.To.AddDays(1).ToDateTime(TimeOnly.MinValue), TimeSpan.Zero);
        List<PlatformUsageRow> counted = rows.Where(row => row.Last is not null).ToList();
        List<PlatformUsageRow> withCustomers = counted.Where(row => row.Last!.Customers is not null).ToList();
        List<PlatformUsageRow> withNew = rows.Where(row => row.NewCustomers is not null).ToList();

        return new PlatformUsageTotals(
            rows.Count,
            rows.Count(row => row.SubscriptionStatus == PlatformSubscriptionStatus.Trialing),
            rows.Count(row => row.SubscriptionStatus == PlatformSubscriptionStatus.Active),
            rows.Count(row => row.TenantCreatedUtc >= start && row.TenantCreatedUtc < end),
            rows.Count(row => row.SubscriptionEndedUtc is { } ended && ended >= start && ended < end),
            counted.Sum(row => row.Last!.Staff),
            counted.Sum(row => row.Last!.Staff - row.First!.Staff),
            counted.Sum(row => row.Last!.ActiveStaff30),
            counted.Sum(row => row.Last!.Agents),
            counted.Sum(row => row.Last!.Invited),
            withCustomers.Count == 0 ? null : withCustomers.Sum(row => row.Last!.Customers!.Value),
            withCustomers.Count == 0 ? null : withCustomers.Sum(row => row.Last!.Customers!.Value - (row.First!.Customers ?? row.Last!.Customers!.Value)),
            withCustomers.Count == 0 ? null : withCustomers.Sum(row => row.Last!.PortalCustomers ?? 0),
            withNew.Count == 0 ? null : withNew.Sum(row => row.NewCustomers!.Value),
            rows.Sum(row => row.Shipments));
    }

    // The days of the range a company should have reported (from its creation, up to yesterday) that are not there.
    public static int MissingDays(PlatformUsageRow row, PlatformUsageFilter filter, DateOnly today)
    {
        ArgumentNullException.ThrowIfNull(row);
        ArgumentNullException.ThrowIfNull(filter);

        DateOnly created = DateOnly.FromDateTime(row.TenantCreatedUtc.UtcDateTime).AddDays(1);
        DateOnly first = created > filter.From ? created : filter.From;
        DateOnly yesterday = today.AddDays(-1);
        DateOnly last = filter.To < yesterday ? filter.To : yesterday;
        int expected = last < first ? 0 : last.DayNumber - first.DayNumber + 1;
        return Math.Max(0, expected - row.DaysReported);
    }
}
