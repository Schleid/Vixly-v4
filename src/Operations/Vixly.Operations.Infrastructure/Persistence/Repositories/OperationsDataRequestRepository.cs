using Microsoft.EntityFrameworkCore;
using Vixly.Operations.Application.Legal;
using Vixly.Operations.Application.Ports;
using Vixly.Operations.Domain.Legal;

namespace Vixly.Operations.Infrastructure.Persistence.Repositories;

// =========================================================
// FILE: OperationsDataRequestRepository.cs
//
// PURPOSE:
// The company's data requests (owner, 2026-12-03).
//
// RESPONSIBILITIES:
// - Add and load requests and lines; list them with the customer's name and code
//
// IMPORTANT NOTES:
// - The tenant query filter keeps every read inside the company
// =========================================================
internal sealed class OperationsDataRequestRepository : IOperationsDataRequestRepository
{
    private readonly OperationsDbContext _context;

    public OperationsDataRequestRepository(OperationsDbContext context)
    {
        _context = context ?? throw new ArgumentNullException(nameof(context));
    }

    public void Add(OperationsDataRequest request) => _context.DataRequests.Add(request);

    public void AddEntry(OperationsDataRequestEntry entry) => _context.DataRequestEntries.Add(entry);

    public async Task<OperationsDataRequest?> GetAsync(Guid requestId, CancellationToken cancellationToken) =>
        _context.DataRequests.Local.FirstOrDefault(item => item.Id == requestId) ?? await _context.DataRequests.FirstOrDefaultAsync(item => item.Id == requestId, cancellationToken);

    public async Task<(IReadOnlyList<OperationsDataRequestRow> Items, int Total)> ListAsync(OperationsDataRequestStatus? status, int page, int pageSize, CancellationToken cancellationToken)
    {
        IQueryable<OperationsDataRequest> requests = _context.DataRequests.AsNoTracking();

        if (status is { } value)
        {
            requests = requests.Where(item => item.Status == value);
        }

        int total = await requests.CountAsync(cancellationToken);
        List<OperationsDataRequestRow> items = await Rows(requests.OrderBy(item => item.Status == OperationsDataRequestStatus.Closed).ThenBy(item => item.DueOn)
            .Skip((page - 1) * pageSize).Take(pageSize)).ToListAsync(cancellationToken);
        return (items, total);
    }

    public Task<OperationsDataRequestRow?> GetRowAsync(Guid requestId, CancellationToken cancellationToken) =>
        Rows(_context.DataRequests.AsNoTracking().Where(item => item.Id == requestId)).FirstOrDefaultAsync(cancellationToken);

    public async Task<IReadOnlyList<OperationsDataRequestLine>> ListEntriesAsync(Guid requestId, CancellationToken cancellationToken)
    {
        return await (from entry in _context.DataRequestEntries.AsNoTracking()
                      join user in _context.Users.AsNoTracking() on entry.CreatedByUserId equals user.Id into users
                      from user in users.DefaultIfEmpty()
                      where entry.DataRequestId == requestId
                      orderby entry.CreatedUtc, entry.Id
                      select new OperationsDataRequestLine(entry.Id, entry.Step, entry.Note, entry.CreatedUtc, user == null ? null : user.FullName))
            .ToListAsync(cancellationToken);
    }

    public Task<int> CountOverdueAsync(DateOnly today, CancellationToken cancellationToken) =>
        _context.DataRequests.AsNoTracking().CountAsync(item => item.Status == OperationsDataRequestStatus.Open && item.DueOn < today, cancellationToken);

    private IQueryable<OperationsDataRequestRow> Rows(IQueryable<OperationsDataRequest> requests) =>
        from request in requests
        join customer in _context.Customers.AsNoTracking() on request.CustomerId equals customer.Id
        select new OperationsDataRequestRow(request.Id, customer.Id, customer.FirstName + " " + customer.LastName, customer.Code, request.Kind, request.ReceivedOn, request.DueOn, request.Status,
            request.Details, customer.AnonymisedUtc != null);
}
