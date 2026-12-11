using Microsoft.EntityFrameworkCore;
using Vixly.Operations.Application.CustomerTerms;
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
// - The acceptances are paged (owner, 2026-11-26); a customer who no longer exists keeps their acceptance, with no name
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

    // Customers' acceptances, and (owner, 2026-12-03) staff who read the notice or accepted the agreement: each version is of one kind only.
    public async Task<IReadOnlyDictionary<Guid, int>> CountAcceptancesAsync(CancellationToken cancellationToken)
    {
        Dictionary<Guid, int> counts = await _context.CustomerTermsAcceptances.AsNoTracking().GroupBy(item => item.DocumentId)
            .Select(group => new { group.Key, Count = group.Count() })
            .ToDictionaryAsync(item => item.Key, item => item.Count, cancellationToken);

        foreach (var staff in await _context.StaffDocumentAcceptances.AsNoTracking().GroupBy(item => item.DocumentId)
                     .Select(group => new { group.Key, Count = group.Count() }).ToListAsync(cancellationToken))
        {
            counts[staff.Key] = staff.Count;
        }

        return counts;
    }

    public Task<bool> HasAcceptedAsync(Guid customerId, Guid documentId, CancellationToken cancellationToken) =>
        _context.CustomerTermsAcceptances.AnyAsync(item => item.CustomerId == customerId && item.DocumentId == documentId, cancellationToken);

    public async Task<(IReadOnlyList<OperationsCustomerTermsAcceptanceLine> Items, int Total)> ListAcceptancesAsync(OperationsCustomerTermsAcceptanceFilter filter, int skip, int take,
        CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(filter);
        var query = from acceptance in _context.CustomerTermsAcceptances.AsNoTracking()
                    join customer in _context.Customers.AsNoTracking() on acceptance.CustomerId equals customer.Id into customers
                    from customer in customers.DefaultIfEmpty()
                    select new { Acceptance = acceptance, Customer = customer };

        if (filter.DocumentId is { } documentId)
        {
            query = query.Where(item => item.Acceptance.DocumentId == documentId);
        }

        if (filter.Search is { } text)
        {
            if (Vixly.Shared.Kernel.ValueObjects.EmailAddress.TryCreate(text, out Vixly.Shared.Kernel.ValueObjects.EmailAddress? email))
            {
                query = query.Where(item => item.Customer != null && item.Customer.Email == email);
            }
            else
            {
                string code = text.ToUpperInvariant();
                query = query.Where(item => item.Customer != null && (item.Customer.Code == code || item.Customer.FirstName.Contains(text) || item.Customer.LastName.Contains(text)
                    || (item.Customer.CompanyName != null && item.Customer.CompanyName.Contains(text))));
            }
        }

        int total = await query.CountAsync(cancellationToken);
        var rows = await query
            .OrderByDescending(item => item.Acceptance.AcceptedUtc)
            .ThenBy(item => item.Acceptance.Id)
            .Skip(Math.Max(0, skip))
            .Take(Math.Clamp(take, 1, OperationsCustomerTermsAcceptanceCsv.MaxRows))
            .Select(item => new
            {
                item.Acceptance.Id, item.Acceptance.CustomerId, item.Acceptance.DocumentId, item.Acceptance.Version, item.Acceptance.Language, item.Acceptance.Sha256, item.Acceptance.Source,
                item.Acceptance.AcceptedUtc, item.Acceptance.ClientIp, item.Acceptance.UserAgent, HasProof = item.Acceptance.EvidenceKey != null,
                FirstName = item.Customer == null ? null : item.Customer.FirstName, LastName = item.Customer == null ? null : item.Customer.LastName,
                IsCompanyAccount = item.Customer != null && item.Customer.IsCompanyAccount, Code = item.Customer == null ? null : item.Customer.Code
            })
            .ToListAsync(cancellationToken);

        return (rows.Select(item => new OperationsCustomerTermsAcceptanceLine(item.Id, item.CustomerId,
            item.FirstName is null ? string.Empty : item.IsCompanyAccount ? item.FirstName : (item.FirstName + " " + item.LastName).Trim(), item.Code, item.DocumentId, item.Version,
            item.Language, item.Sha256, item.Source, item.AcceptedUtc, item.ClientIp, item.UserAgent, item.HasProof)).ToList(), total);
    }

    public Task<OperationsCustomerTermsAcceptance?> GetAcceptanceAsync(Guid acceptanceId, CancellationToken cancellationToken) =>
        _context.CustomerTermsAcceptances.AsNoTracking().FirstOrDefaultAsync(item => item.Id == acceptanceId, cancellationToken);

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
