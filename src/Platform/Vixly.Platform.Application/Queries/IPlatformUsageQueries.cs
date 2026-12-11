namespace Vixly.Platform.Application.Queries;

// =========================================================
// FILE: IPlatformUsageQueries.cs
//
// PURPOSE:
// Reads the daily usage counts for the Usage page (usage counts, owner 2026-12-09).
//
// RESPONSIBILITIES:
// - List every company that reported in a range, or is in trial, with its counts for the range
// - Add up the counts of chosen companies day by day
//
// IMPORTANT NOTES:
// - Implemented in Infrastructure; read only
// - Companies whose data is deleted are left out
// =========================================================
public interface IPlatformUsageQueries
{
    Task<IReadOnlyList<PlatformUsageRow>> ListRowsAsync(DateOnly from, DateOnly to, string language, CancellationToken cancellationToken);

    Task<IReadOnlyList<PlatformUsageDayTotal>> DailyTotalsAsync(DateOnly from, DateOnly to, IReadOnlyCollection<Guid> platformTenantIds, CancellationToken cancellationToken);

    // Trial emails: which of these companies have a card saved for automatic charging.
    Task<IReadOnlySet<Guid>> WithSavedCardAsync(IReadOnlyCollection<Guid> platformTenantIds, CancellationToken cancellationToken);
}
