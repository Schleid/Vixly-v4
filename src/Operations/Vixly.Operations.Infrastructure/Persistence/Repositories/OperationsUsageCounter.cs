using Microsoft.EntityFrameworkCore;
using Vixly.Operations.Application.Ports;
using Vixly.Operations.Application.Usage;
using Vixly.Operations.Domain.Customers;
using Vixly.Operations.Domain.Identity;
using Vixly.Operations.Domain.Shipments;

namespace Vixly.Operations.Infrastructure.Persistence.Repositories;

// =========================================================
// FILE: OperationsUsageCounter.cs
//
// PURPOSE:
// Counts a company's staff, customers and shipments for one day (usage counts, owner 2026-12-09).
//
// RESPONSIBILITIES:
// - Staff at the day's end (invitation accepted, not suspended or deactivated then), invitations open then,
//   staff who signed in during the 30 days before the day's end, partner and support agents among the staff
// - Customers at the day's end (not closed or anonymised then), those who can sign in to the portal, new ones that day
// - Shipments created that day, cancelled ones left out
// - The latest staff sign-in before the day's end (a time, no name)
// - List the companies that have staff (system scope)
//
// IMPORTANT NOTES:
// - Counts only: no row and no field other than a number leaves this class
// - The tenant filter applies as everywhere; customers are not read at all when they are not counted
// - A user's status only keeps its latest change: someone suspended after the day's end still counts for that day
// =========================================================
internal sealed class OperationsUsageCounter : IOperationsUsageCounter
{
    private static readonly TimeSpan ActiveWindow = TimeSpan.FromDays(30);

    private readonly OperationsDbContext _context;

    public OperationsUsageCounter(OperationsDbContext context)
    {
        _context = context ?? throw new ArgumentNullException(nameof(context));
    }

    public async Task<OperationsUsageDayCounts> CountDayAsync(DateOnly day, DateTimeOffset startUtc, DateTimeOffset endUtc, bool countCustomers, CancellationToken cancellationToken)
    {
        IQueryable<OperationsUser> users = _context.Users.AsNoTracking();
        IQueryable<OperationsUser> staff = users.Where(user =>
            user.Account.Status != OperationsUserAccountStatus.Invited
            && (user.Account.ActivatedUtc ?? user.CreatedUtc) < endUtc
            && (user.Account.Status == OperationsUserAccountStatus.Active
                || user.Account.Status == OperationsUserAccountStatus.Locked
                || (user.Account.StatusChangedUtc != null && user.Account.StatusChangedUtc >= endUtc)));
        DateTimeOffset activeFrom = endUtc - ActiveWindow;

        int staffCount = await staff.CountAsync(cancellationToken);
        int invited = await users.CountAsync(user => user.Account.Status == OperationsUserAccountStatus.Invited && user.CreatedUtc < endUtc, cancellationToken);
        int active = await staff.CountAsync(user => user.Account.LastSignInUtc != null && user.Account.LastSignInUtc >= activeFrom, cancellationToken);
        int agents = await staff.CountAsync(user => user.PartnerWarehouseId != null || user.IsOutside, cancellationToken);
        DateTimeOffset? lastSignIn = await staff.Where(user => user.Account.LastSignInUtc != null && user.Account.LastSignInUtc < endUtc)
            .MaxAsync(user => user.Account.LastSignInUtc, cancellationToken);
        int shipments = await _context.Shipments.AsNoTracking()
            .CountAsync(item => item.CreatedUtc >= startUtc && item.CreatedUtc < endUtc && item.Status != OperationsShipmentStatus.Cancelled, cancellationToken);

        if (!countCustomers)
        {
            return new OperationsUsageDayCounts(day, staffCount, invited, active, agents, null, null, null, shipments, lastSignIn);
        }

        IQueryable<OperationsCustomer> customers = _context.Customers.AsNoTracking().Where(customer =>
            customer.CreatedUtc < endUtc
            && (customer.AnonymisedUtc == null || customer.AnonymisedUtc >= endUtc)
            && !(customer.Status == OperationsCustomerStatus.Closed && customer.StatusChangedUtc != null && customer.StatusChangedUtc < endUtc));

        int customerCount = await customers.CountAsync(cancellationToken);
        int portal = await customers.CountAsync(customer => customer.PasswordHash != null, cancellationToken);
        int created = await _context.Customers.AsNoTracking().CountAsync(customer => customer.CreatedUtc >= startUtc && customer.CreatedUtc < endUtc, cancellationToken);

        return new OperationsUsageDayCounts(day, staffCount, invited, active, agents, customerCount, portal, created, shipments, lastSignIn);
    }

    public async Task<IReadOnlyList<Guid>> ListTenantsAsync(CancellationToken cancellationToken) =>
        await _context.Users.AsNoTracking().Select(user => user.TenantId).Distinct().OrderBy(id => id).Take(10_000).ToListAsync(cancellationToken);
}
