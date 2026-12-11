using Microsoft.EntityFrameworkCore;
using Vixly.Operations.Application.Legal;
using Vixly.Operations.Application.Ports;
using Vixly.Operations.Domain.Claims;
using Vixly.Operations.Domain.Customers;
using Vixly.Operations.Domain.Legal;
using Vixly.Operations.Domain.Tickets;
using Vixly.Operations.Infrastructure.Persistence;

namespace Vixly.Operations.Infrastructure.Legal;

// =========================================================
// FILE: OperationsRetentionStore.cs
//
// PURPOSE:
// Finds and removes the data past the company's keeping periods (owner, 2026-12-03: keeping data).
//
// RESPONSIBILITIES:
// - Count, find and forget per kind; delete the text message log
// - Record the runs; list the companies that set a period
//
// IMPORTANT NOTES:
// - The tenant query filter keeps every read inside the company, which in the system scope (TenantsWithPeriodsAsync, the nightly job) reads every company
// - Photos: parcel photos (row removed), door and counter proofs (signature and photo cleared); the files are deleted by the caller once saved
// =========================================================
internal sealed class OperationsRetentionStore : IOperationsRetentionStore
{
    private readonly OperationsDbContext _context;

    public OperationsRetentionStore(OperationsDbContext context)
    {
        _context = context ?? throw new ArgumentNullException(nameof(context));
    }

    public async Task<OperationsRetentionCounts> CountAsync(OperationsRetentionPeriods periods, DateTimeOffset utcNow, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(periods);

        int accounts = periods.ClosedAccounts is { } closed ? await Closed(utcNow.AddMonths(-closed)).CountAsync(cancellationToken) : 0;
        int photos = 0;

        if (periods.Photos is { } photoMonths)
        {
            DateTimeOffset before = utcNow.AddMonths(-photoMonths);
            photos = await _context.ParcelPhotos.CountAsync(item => item.CreatedUtc < before, cancellationToken)
                + await _context.DeliveryStops.Where(item => item.DoneUtc < before).SumAsync(item => (item.SignatureKey != null ? 1 : 0) + (item.PhotoKey != null ? 1 : 0), cancellationToken)
                + await _context.PickupReleases.Where(item => item.CreatedUtc < before).SumAsync(item => (item.SignatureKey != null ? 1 : 0) + (item.PhotoKey != null ? 1 : 0), cancellationToken);
        }

        int conversations = 0;

        if (periods.Conversations is { } talkMonths)
        {
            DateTimeOffset before = utcNow.AddMonths(-talkMonths);
            conversations = await Tickets(before).CountAsync(cancellationToken) + await Claims(before).CountAsync(cancellationToken);
        }

        int texts = periods.TextLog is { } textMonths ? await _context.TextMessages.CountAsync(item => item.CreatedUtc < utcNow.AddMonths(-textMonths), cancellationToken) : 0;
        return new OperationsRetentionCounts(accounts, 0, photos, conversations, texts);
    }

    public async Task<IReadOnlyList<Guid>> ClosedAccountsAsync(DateTimeOffset closedBefore, int take, CancellationToken cancellationToken) =>
        await Closed(closedBefore).OrderBy(item => item.StatusChangedUtc).Select(item => item.Id).Take(take).ToListAsync(cancellationToken);

    public async Task<IReadOnlyList<string>> ForgetPhotosAsync(DateTimeOffset takenBefore, int take, DateTimeOffset utcNow, CancellationToken cancellationToken)
    {
        List<string> keys = new();

        foreach (Vixly.Operations.Domain.Receiving.OperationsParcelPhoto photo in await _context.ParcelPhotos.Where(item => item.CreatedUtc < takenBefore).OrderBy(item => item.CreatedUtc)
                     .Take(take).ToListAsync(cancellationToken))
        {
            keys.Add(photo.StorageKey);
            _context.ParcelPhotos.Remove(photo);
        }

        foreach (Vixly.Operations.Domain.Delivery.OperationsDeliveryStop stop in await _context.DeliveryStops
                     .Where(item => item.DoneUtc < takenBefore && (item.SignatureKey != null || item.PhotoKey != null)).Take(take).ToListAsync(cancellationToken))
        {
            keys.AddRange(stop.ForgetProofFiles(utcNow));
        }

        foreach (Vixly.Operations.Domain.Pickup.OperationsPickupRelease release in await _context.PickupReleases
                     .Where(item => item.CreatedUtc < takenBefore && (item.SignatureKey != null || item.PhotoKey != null)).Take(take).ToListAsync(cancellationToken))
        {
            keys.AddRange(release.ForgetProofFiles(utcNow));
        }

        return keys;
    }

    public async Task<int> ForgetConversationsAsync(DateTimeOffset endedBefore, int take, DateTimeOffset utcNow, CancellationToken cancellationToken)
    {
        List<OperationsTicket> tickets = await Tickets(endedBefore).Take(take).ToListAsync(cancellationToken);
        List<OperationsClaim> claims = await Claims(endedBefore).Take(take).ToListAsync(cancellationToken);
        tickets.ForEach(ticket => ticket.ForgetMessages(utcNow));
        claims.ForEach(claim => claim.ForgetMessages(utcNow));
        return tickets.Count + claims.Count;
    }

    public Task<int> DeleteTextLogAsync(DateTimeOffset sentBefore, CancellationToken cancellationToken) =>
        _context.TextMessages.Where(item => item.CreatedUtc < sentBefore).ExecuteDeleteAsync(cancellationToken);

    public void AddRun(OperationsRetentionRun run) => _context.RetentionRuns.Add(run);

    public async Task<DateTimeOffset?> LastRunAsync(CancellationToken cancellationToken) =>
        await _context.RetentionRuns.AsNoTracking().OrderByDescending(item => item.CreatedUtc).Select(item => (DateTimeOffset?)item.CreatedUtc).FirstOrDefaultAsync(cancellationToken);

    public async Task<IReadOnlyList<OperationsRetentionRunRow>> RecentRunsAsync(int take, CancellationToken cancellationToken) =>
        (await _context.RetentionRuns.AsNoTracking().OrderByDescending(item => item.CreatedUtc).Take(take).ToListAsync(cancellationToken))
        .Select(run => new OperationsRetentionRunRow(run.CreatedUtc, new OperationsRetentionCounts(run.Accounts, run.Waiting, run.Photos, run.Conversations, run.TextLog))).ToList();

    public async Task<IReadOnlyList<Guid>> TenantsWithPeriodsAsync(CancellationToken cancellationToken) =>
        await _context.TenantSettings.AsNoTracking()
            .Where(item => item.KeepClosedAccountsMonths != null || item.KeepPhotosMonths != null || item.KeepConversationsMonths != null || item.KeepTextLogMonths != null)
            .Select(item => item.TenantId).Distinct().ToListAsync(cancellationToken);

    private IQueryable<OperationsCustomer> Closed(DateTimeOffset closedBefore) =>
        _context.Customers.Where(item => item.Status == OperationsCustomerStatus.Closed && item.AnonymisedUtc == null && !item.IsCompanyAccount && item.StatusChangedUtc < closedBefore);

    private IQueryable<OperationsTicket> Tickets(DateTimeOffset endedBefore) =>
        _context.Tickets.Where(item => item.Status == OperationsTicketStatus.Resolved && item.TextsRemovedUtc == null && item.ResolvedUtc < endedBefore);

    private IQueryable<OperationsClaim> Claims(DateTimeOffset endedBefore) =>
        _context.Claims.Where(item => item.Status == OperationsClaimStatus.Closed && item.TextsRemovedUtc == null && item.ClosedUtc < endedBefore);
}
