using System.Globalization;
using Vixly.Platform.Application.Queries;

namespace Vixly.Platform.Web.Features.Usage;

// =========================================================
// FILE: UsageChart.cs
//
// PURPOSE:
// The bars of the Usage chart: one figure of the listed companies, by day, week or month (usage counts, owner 2026-12-09).
//
// RESPONSIBILITIES:
// - Choose the step from the range length: days up to 62 days, weeks up to 366 days, then months
// - Add up the made-that-day figures (shipments, new customers) over a step; take the last day of a step for the standing ones
//
// IMPORTANT NOTES:
// - Weeks start on Monday; a step with no day reported has no bar
// =========================================================
public static class UsageChart
{
    public const string Shipments = "shipments";

    public const string NewCustomers = "new_customers";

    public const string Staff = "staff";

    public const string ActiveStaff = "active_staff";

    public const string Customers = "customers";

    public const string Companies = "companies";

    public static IReadOnlyList<string> Figures { get; } = new[] { Shipments, NewCustomers, Customers, Staff, ActiveStaff, Companies };

    public static string Figure(string? value) => value is not null && Figures.Contains(value, StringComparer.Ordinal) ? value : Shipments;

    public static string Step(DateOnly from, DateOnly to) => (to.DayNumber - from.DayNumber) switch
    {
        <= 62 => "day",
        <= 366 => "week",
        _ => "month"
    };

    public static IReadOnlyList<UsageBar> Bars(IReadOnlyList<PlatformUsageDayTotal> days, string figure, DateOnly from, DateOnly to)
    {
        ArgumentNullException.ThrowIfNull(days);

        string step = Step(from, to);
        bool flow = figure is Shipments or NewCustomers;

        return days
            .GroupBy(day => Start(day.Day, step))
            .OrderBy(group => group.Key)
            .Select(group =>
            {
                List<int?> values = group.OrderBy(day => day.Day).Select(day => Value(day, figure)).ToList();
                int? value = flow
                    ? (values.All(item => item is null) ? null : values.Sum(item => item ?? 0))
                    : values.LastOrDefault(item => item is not null);
                return new UsageBar(group.Key, Label(group.Key, step), value);
            })
            .Where(bar => bar.Value is not null)
            .ToList();
    }

    private static int? Value(PlatformUsageDayTotal day, string figure) => figure switch
    {
        Shipments => day.Shipments,
        NewCustomers => day.NewCustomers,
        Staff => day.Staff,
        ActiveStaff => day.ActiveStaff30,
        Customers => day.Customers,
        _ => day.Companies
    };

    private static DateOnly Start(DateOnly day, string step) => step switch
    {
        "week" => day.AddDays(-(((int)day.DayOfWeek + 6) % 7)),
        "month" => new DateOnly(day.Year, day.Month, 1),
        _ => day
    };

    private static string Label(DateOnly start, string step) => step == "month"
        ? start.ToString("MMM yyyy", CultureInfo.CurrentCulture)
        : start.ToString("d MMM", CultureInfo.CurrentCulture);
}
