using Microsoft.EntityFrameworkCore;
using Vixly.Platform.Application.Ports;
using Vixly.Platform.Application.Queries;
using Vixly.Platform.Domain.Legal;
using Vixly.Platform.Domain.Tenants;
using Vixly.Shared.Kernel.Paging;

namespace Vixly.Platform.Infrastructure.Persistence.Queries;

// =========================================================
// FILE: PlatformComplianceQueries.cs
//
// PURPOSE:
// Read side of the legal and compliance workspace (owner, 2026-12-03).
//
// RESPONSIBILITIES:
// - Page and export the Terms acceptances of every company, newest first
// - Find companies that signed up and are active with no acceptance on record (Missing)
// - Read the latest review of each email; list the Terms versions for the public page
//
// IMPORTANT NOTES:
// - No tracking; filters and paging run in SQL
// - Missing only counts companies that came through sign-up: staff-created ones accept through the register (30 days)
// =========================================================
internal sealed class PlatformComplianceQueries : IPlatformComplianceQueries
{
    private readonly PlatformDbContext _context;

    public PlatformComplianceQueries(PlatformDbContext context)
    {
        _context = context ?? throw new ArgumentNullException(nameof(context));
    }

    public async Task<PagedResult<PlatformAcceptanceRow>> ListAcceptancesAsync(PlatformAcceptanceFilter filter, PagedRequest page, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(page);
        IQueryable<PlatformAcceptanceRow> rows = Rows(filter);
        int total = await rows.CountAsync(cancellationToken);
        List<PlatformAcceptanceRow> items = await rows.Skip(page.Skip).Take(page.PageSize).ToListAsync(cancellationToken);
        return new PagedResult<PlatformAcceptanceRow>(items, page, total);
    }

    public async Task<IReadOnlyList<PlatformAcceptanceRow>> ExportAcceptancesAsync(PlatformAcceptanceFilter filter, int take, CancellationToken cancellationToken)
    {
        return await Rows(filter).Take(Math.Max(1, take)).ToListAsync(cancellationToken);
    }

    public async Task<IReadOnlyList<string>> ListAcceptedVersionsAsync(CancellationToken cancellationToken)
    {
        return await _context.TenantTermsAcceptances.AsNoTracking().Select(item => item.Version).Distinct().OrderByDescending(version => version).ToListAsync(cancellationToken);
    }

    public async Task<IReadOnlyList<PlatformMissingAcceptanceItem>> ListMissingAsync(int take, CancellationToken cancellationToken)
    {
        return await (from tenant in Missing()
                      orderby tenant.ActivatedUtc descending
                      select new PlatformMissingAcceptanceItem(tenant.Id, tenant.Company.TradingName ?? tenant.Company.LegalName, tenant.TenantCode, tenant.Status, tenant.ActivatedUtc,
                          _context.TenantRegistrations.Where(registration => registration.PlatformTenantId == tenant.Id).Select(registration => registration.TermsVersion).FirstOrDefault()))
            .Take(Math.Max(1, take))
            .ToListAsync(cancellationToken);
    }

    public Task<int> CountMissingAsync(CancellationToken cancellationToken) => Missing().CountAsync(cancellationToken);

    public async Task<IReadOnlyList<PlatformEmailReviewItem>> LatestReviewsAsync(CancellationToken cancellationToken)
    {
        var rows = await (from review in _context.EmailReviews.AsNoTracking()
                          where !_context.EmailReviews.Any(later => later.App == review.App && later.EmailKey == review.EmailKey
                              && (later.CreatedUtc > review.CreatedUtc || (later.CreatedUtc == review.CreatedUtc && later.Id.CompareTo(review.Id) > 0)))
                          join user in _context.Users.AsNoTracking() on review.ReviewedByUserId equals user.Id into users
                          from user in users.DefaultIfEmpty()
                          select new { review.App, review.EmailKey, review.Fingerprint, review.CreatedUtc, Name = user == null ? null : user.FirstName + " " + user.LastName, review.Note })
            .ToListAsync(cancellationToken);

        return rows.Select(row => new PlatformEmailReviewItem(row.App, row.EmailKey, row.Fingerprint, row.CreatedUtc, row.Name, row.Note)).ToArray();
    }

    public async Task<IReadOnlyList<PlatformLegalVersionItem>> ListTermsVersionsAsync(CancellationToken cancellationToken)
    {
        return await _context.LegalDocuments.AsNoTracking()
            .Where(document => document.Kind == PlatformLegalDocumentKind.Terms
                && (document.Status == PlatformLegalDocumentStatus.Published || document.Status == PlatformLegalDocumentStatus.Superseded))
            .OrderByDescending(document => document.PublishedUtc)
            .Select(document => new PlatformLegalVersionItem(document.Id, document.Version, document.EffectiveUtc, document.PublishedUtc, document.Status == PlatformLegalDocumentStatus.Published))
            .ToListAsync(cancellationToken);
    }

    private IQueryable<PlatformTenant> Missing()
    {
        return from tenant in _context.Tenants.AsNoTracking()
               where (tenant.Status == PlatformTenantStatus.Active || tenant.Status == PlatformTenantStatus.Suspended)
                   && _context.TenantRegistrations.Any(registration => registration.PlatformTenantId == tenant.Id)
                   && !_context.TenantTermsAcceptances.Any(acceptance => acceptance.PlatformTenantId == tenant.Id)
               select tenant;
    }

    private IQueryable<PlatformAcceptanceRow> Rows(PlatformAcceptanceFilter filter)
    {
        ArgumentNullException.ThrowIfNull(filter);
        IQueryable<PlatformTenantTermsAcceptance> acceptances = _context.TenantTermsAcceptances.AsNoTracking();

        if (filter.Version is { } version)
        {
            acceptances = acceptances.Where(item => item.Version == version);
        }

        if (filter.Source is { } source)
        {
            acceptances = acceptances.Where(item => item.Source == source);
        }

        IQueryable<PlatformTenant> tenants = _context.Tenants.AsNoTracking();

        if (filter.Search is { } search)
        {
            tenants = tenants.Where(tenant => (tenant.Company.TradingName ?? tenant.Company.LegalName).Contains(search) || tenant.Company.LegalName.Contains(search)
                || tenant.TenantCode.Contains(search));
        }

        return from acceptance in acceptances
               join tenant in tenants on acceptance.PlatformTenantId equals tenant.Id
               join user in _context.Users.AsNoTracking() on acceptance.RecordedByUserId equals user.Id into users
               from user in users.DefaultIfEmpty()
               orderby acceptance.AcceptedUtc descending, acceptance.Id
               select new PlatformAcceptanceRow(acceptance.Id, tenant.Id, tenant.Company.TradingName ?? tenant.Company.LegalName, tenant.TenantCode, acceptance.PlatformLegalDocumentId,
                   acceptance.Version, acceptance.Language, acceptance.Source, acceptance.AcceptedUtc, acceptance.ActorName, acceptance.ClientIp, acceptance.UserAgent, acceptance.Sha256,
                   user == null ? null : user.FirstName + " " + user.LastName, acceptance.EvidenceContentType != null);
    }
}
