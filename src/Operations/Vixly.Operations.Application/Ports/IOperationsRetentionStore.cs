using Vixly.Operations.Application.Legal;
using Vixly.Operations.Domain.Legal;

namespace Vixly.Operations.Application.Ports;

// =========================================================
// FILE: IOperationsRetentionStore.cs
//
// PURPOSE:
// Finds and removes the data past the company's keeping periods (owner, 2026-12-03: keeping data).
//
// RESPONSIBILITIES:
// - Count what a set of periods would remove today
// - Find closed accounts past their period; forget photos, signatures and conversation words; delete the text message log
// - Record the runs and list the companies that set a period
//
// IMPORTANT NOTES:
// - Scoped to the company in the request (query filter), except the list of companies (system scope)
// - Changes wait for the unit of work, except the text message log (deleted at once)
// =========================================================
public interface IOperationsRetentionStore
{
    Task<OperationsRetentionCounts> CountAsync(OperationsRetentionPeriods periods, DateTimeOffset utcNow, CancellationToken cancellationToken);

    // Closed, not anonymised, not the company's own account; closed before the date.
    Task<IReadOnlyList<Guid>> ClosedAccountsAsync(DateTimeOffset closedBefore, int take, CancellationToken cancellationToken);

    // Removes parcel photo rows and clears door and counter proofs taken before the date; returns the file keys to delete once saved.
    Task<IReadOnlyList<string>> ForgetPhotosAsync(DateTimeOffset takenBefore, int take, DateTimeOffset utcNow, CancellationToken cancellationToken);

    // Resolved tickets and closed claims ended before the date lose the words of their conversation.
    Task<int> ForgetConversationsAsync(DateTimeOffset endedBefore, int take, DateTimeOffset utcNow, CancellationToken cancellationToken);

    Task<int> DeleteTextLogAsync(DateTimeOffset sentBefore, CancellationToken cancellationToken);

    void AddRun(OperationsRetentionRun run);

    Task<DateTimeOffset?> LastRunAsync(CancellationToken cancellationToken);

    Task<IReadOnlyList<OperationsRetentionRunRow>> RecentRunsAsync(int take, CancellationToken cancellationToken);

    Task<IReadOnlyList<Guid>> TenantsWithPeriodsAsync(CancellationToken cancellationToken);
}
