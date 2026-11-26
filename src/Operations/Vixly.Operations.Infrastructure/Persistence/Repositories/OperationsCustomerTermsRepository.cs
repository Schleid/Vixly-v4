using Microsoft.EntityFrameworkCore;
using Vixly.Operations.Application.Ports;
using Vixly.Operations.Domain.Customers;
using Vixly.Operations.Domain.CustomerTerms;

namespace Vixly.Operations.Infrastructure.Persistence.Repositories;

// =========================================================
// FILE: OperationsCustomerTermsRepository.cs
//
// PURPOSE:
// The company's terms and privacy notice for its customers, and their acceptances (owner, 2026-11-25).
//
// RESPONSIBILITIES:
// - Implement IOperationsCustomerTermsRepository with EF Core
//
// IMPORTANT NOTES:
// - Scoped to the tenant by the context's filters
// - A company keeps a handful of versions: the list is capped, never paged
// =========================================================
internal sealed class OperationsCustomerTermsRepository : IOperationsCustomerTermsRepository
{
    private const int MaxVersions = 500;

    private readonly OperationsDbContext _context;

    public OperationsCustomerTermsRepository(OperationsDbContext context)
    {
        _context = context ?? throw new ArgumentNullException(nameof(context));
    }

    public void Add(OperationsCustomerTermsDocument document) => _context.CustomerTermsDocuments.Add(document ?? throw new ArgumentNullException(nameof(document)));

    public void Remove(OperationsCustomerTermsDocument document) => _context.CustomerTermsDocuments.Remove(document ?? throw new ArgumentNullException(nameof(document)));

    public void Add(OperationsCustomerTermsAcceptance acceptance) => _context.CustomerTermsAcceptances.Add(acceptance ?? throw new ArgumentNullException(nameof(acceptance)));

    public async Task<IReadOnlyList<OperationsCustomerTermsDocument>> ListAsync(CancellationToken cancellationToken) =>
        await _context.CustomerTermsDocuments.AsNoTracking().OrderByDescending(item => item.CreatedUtc).Take(MaxVersions).ToListAsync(cancellationToken);

    public Task<OperationsCustomerTermsDocument?> GetAsync(Guid documentId, CancellationToken cancellationToken) =>
        _context.CustomerTermsDocuments.FirstOrDefaultAsync(item => item.Id == documentId, cancellationToken);

    public Task<OperationsCustomerTermsDocument?> CurrentAsync(OperationsCustomerTermsKind kind, DateTimeOffset utcNow, CancellationToken cancellationToken) =>
        _context.CustomerTermsDocuments.AsNoTracking()
            .Where(item => item.Kind == kind && item.Status == OperationsCustomerTermsStatus.Published && item.EffectiveUtc <= utcNow)
            .OrderByDescending(item => item.EffectiveUtc)
            .ThenByDescending(item => item.PublishedUtc)
            .FirstOrDefaultAsync(cancellationToken);

    public async Task<IReadOnlyDictionary<Guid, int>> CountAcceptancesAsync(CancellationToken cancellationToken) =>
        await _context.CustomerTermsAcceptances.AsNoTracking().GroupBy(item => item.DocumentId)
            .Select(group => new { group.Key, Count = group.Count() })
            .ToDictionaryAsync(item => item.Key, item => item.Count, cancellationToken);

    public Task<bool> HasAcceptedAsync(Guid customerId, Guid documentId, CancellationToken cancellationToken) =>
        _context.CustomerTermsAcceptances.AnyAsync(item => item.CustomerId == customerId && item.DocumentId == documentId, cancellationToken);

    public async Task<IReadOnlyList<OperationsCustomerTermsAcceptance>> ListForCustomerAsync(Guid customerId, CancellationToken cancellationToken) =>
        await _context.CustomerTermsAcceptances.AsNoTracking().Where(item => item.CustomerId == customerId).OrderByDescending(item => item.AcceptedUtc).Take(MaxVersions)
            .ToListAsync(cancellationToken);

    public Task<int> CountActiveCustomersAsync(CancellationToken cancellationToken) =>
        _context.Customers.CountAsync(item => item.Status == OperationsCustomerStatus.Active, cancellationToken);

    public async Task<IReadOnlyList<OperationsCustomerTermsDocument>> ListEmailDueAsync(DateTimeOffset utcNow, CancellationToken cancellationToken) =>
        await _context.CustomerTermsDocuments
            .Where(item => item.EmailCustomers && item.EmailedUtc == null && item.Status == OperationsCustomerTermsStatus.Published && item.EffectiveUtc <= utcNow)
            .OrderBy(item => item.EffectiveUtc).Take(10).ToListAsync(cancellationToken);

    public async Task<IReadOnlyList<Guid>> ListActiveCustomerIdsAsync(Guid? after, int take, CancellationToken cancellationToken) =>
        await _context.Customers.AsNoTracking()
            .Where(item => item.Status == OperationsCustomerStatus.Active && (after == null || item.Id.CompareTo(after.Value) > 0))
            .OrderBy(item => item.Id).Select(item => item.Id).Take(Math.Clamp(take, 1, 1000)).ToListAsync(cancellationToken);

    public async Task<IReadOnlyList<Guid>> ListTenantsWithEmailDueAsync(DateTimeOffset utcNow, CancellationToken cancellationToken) =>
        await _context.CustomerTermsDocuments.AsNoTracking()
            .Where(item => item.EmailCustomers && item.EmailedUtc == null && item.Status == OperationsCustomerTermsStatus.Published && item.EffectiveUtc <= utcNow)
            .Select(item => item.TenantId).Distinct().OrderBy(id => id).Take(10_000).ToListAsync(cancellationToken);
}
