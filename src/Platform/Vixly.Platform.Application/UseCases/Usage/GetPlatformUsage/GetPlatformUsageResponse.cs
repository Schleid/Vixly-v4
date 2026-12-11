using Vixly.Platform.Application.Queries;
using Vixly.Platform.Application.Usage;
using Vixly.Shared.Kernel.Errors;

namespace Vixly.Platform.Application.UseCases.Usage.GetPlatformUsage;

// =========================================================
// FILE: GetPlatformUsageResponse.cs
//
// PURPOSE:
// The Usage page: overall and per-company counts for a range, with filters (usage counts, owner 2026-12-09).
//
// RESPONSIBILITIES:
// - Report the range used, the rows, the overall figures, the daily sums, the filter choices and the customer-count setting; or the error code
//
// IMPORTANT NOTES:
// - Failure carries a code, never text (L-1)
// =========================================================
public sealed class GetPlatformUsageResponse
{
    private GetPlatformUsageResponse()
    {
    }

    public bool Succeeded { get; private init; }

    public PlatformUsageFilter? Filter { get; private init; }

    public DateOnly Today { get; private init; }

    public IReadOnlyList<PlatformUsageRow> Rows { get; private init; } = Array.Empty<PlatformUsageRow>();

    public PlatformUsageTotals? Totals { get; private init; }

    public IReadOnlyList<PlatformUsageDayTotal> Days { get; private init; } = Array.Empty<PlatformUsageDayTotal>();

    // The plans and countries found among the companies of the range, for the filters.
    public IReadOnlyList<PlatformUsagePlanOption> Plans { get; private init; } = Array.Empty<PlatformUsagePlanOption>();

    public IReadOnlyList<string> Countries { get; private init; } = Array.Empty<string>();

    public bool CountCustomers { get; private init; }

    public DateTimeOffset? CountCustomersSinceUtc { get; private init; }

    public bool CanConfigure { get; private init; }

    public Error? Error { get; private init; }

    public static GetPlatformUsageResponse Success(PlatformUsageFilter filter, DateOnly today, IReadOnlyList<PlatformUsageRow> rows, PlatformUsageTotals totals,
        IReadOnlyList<PlatformUsageDayTotal> days, IReadOnlyList<PlatformUsagePlanOption> plans, IReadOnlyList<string> countries, bool countCustomers, DateTimeOffset? countCustomersSinceUtc,
        bool canConfigure)
    {
        ArgumentNullException.ThrowIfNull(filter);
        ArgumentNullException.ThrowIfNull(rows);
        ArgumentNullException.ThrowIfNull(totals);
        ArgumentNullException.ThrowIfNull(days);
        ArgumentNullException.ThrowIfNull(plans);
        ArgumentNullException.ThrowIfNull(countries);

        return new GetPlatformUsageResponse
        {
            Succeeded = true,
            Filter = filter,
            Today = today,
            Rows = rows,
            Totals = totals,
            Days = days,
            Plans = plans,
            Countries = countries,
            CountCustomers = countCustomers,
            CountCustomersSinceUtc = countCustomersSinceUtc,
            CanConfigure = canConfigure
        };
    }

    public static GetPlatformUsageResponse Failure(Error error)
    {
        ArgumentNullException.ThrowIfNull(error);

        return new GetPlatformUsageResponse { Error = error };
    }
}
