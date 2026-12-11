using Vixly.Operations.Application.Usage;

namespace Vixly.Operations.Application.Ports;

// =========================================================
// FILE: IOperationsUsageCounter.cs
//
// PURPOSE:
// Counts a company's staff, customers and shipments for one day (usage counts, owner 2026-12-09).
//
// RESPONSIBILITIES:
// - Count one day of the company in scope, between two moments (the day's start and end in the company's time zone)
// - List the companies to count (system scope)
//
// IMPORTANT NOTES:
// - Implemented in Infrastructure; counts only, nothing else leaves the database
// - Figures at the day's end are rebuilt from the dates on each record, so a day counted later is close to what it was then
//   (sign-ins only keep the latest one, so "active staff" of an old day is approximate)
// =========================================================
public interface IOperationsUsageCounter
{
    Task<OperationsUsageDayCounts> CountDayAsync(DateOnly day, DateTimeOffset startUtc, DateTimeOffset endUtc, bool countCustomers, CancellationToken cancellationToken);

    Task<IReadOnlyList<Guid>> ListTenantsAsync(CancellationToken cancellationToken);
}
