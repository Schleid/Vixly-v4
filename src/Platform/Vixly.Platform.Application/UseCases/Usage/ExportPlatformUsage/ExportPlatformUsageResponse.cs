using Vixly.Platform.Application.Queries;
using Vixly.Platform.Application.Usage;
using Vixly.Shared.Kernel.Errors;

namespace Vixly.Platform.Application.UseCases.Usage.ExportPlatformUsage;

// =========================================================
// FILE: ExportPlatformUsageResponse.cs
//
// PURPOSE:
// The Usage page's rows and overall figures as a file, for the same range and filters (usage counts, owner 2026-12-09).
//
// RESPONSIBILITIES:
// - Report the range, the rows and the overall figures; or the error code
//
// IMPORTANT NOTES:
// - Failure carries a code, never text (L-1)
// =========================================================
public sealed class ExportPlatformUsageResponse
{
    private ExportPlatformUsageResponse()
    {
    }

    public bool Succeeded { get; private init; }

    public PlatformUsageFilter? Filter { get; private init; }

    public DateOnly Today { get; private init; }

    public IReadOnlyList<PlatformUsageRow> Rows { get; private init; } = Array.Empty<PlatformUsageRow>();

    public PlatformUsageTotals? Totals { get; private init; }

    public Error? Error { get; private init; }

    public static ExportPlatformUsageResponse Success(PlatformUsageFilter filter, DateOnly today, IReadOnlyList<PlatformUsageRow> rows, PlatformUsageTotals totals)
    {
        ArgumentNullException.ThrowIfNull(filter);
        ArgumentNullException.ThrowIfNull(rows);
        ArgumentNullException.ThrowIfNull(totals);

        return new ExportPlatformUsageResponse { Succeeded = true, Filter = filter, Today = today, Rows = rows, Totals = totals };
    }

    public static ExportPlatformUsageResponse Failure(Error error)
    {
        ArgumentNullException.ThrowIfNull(error);

        return new ExportPlatformUsageResponse { Error = error };
    }
}
