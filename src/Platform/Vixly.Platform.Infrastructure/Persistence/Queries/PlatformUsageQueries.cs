using Microsoft.EntityFrameworkCore;
using Vixly.Platform.Application.Queries;
using Vixly.Platform.Domain.Subscriptions;
using Vixly.Platform.Domain.Usage;
using Vixly.Shared.Kernel.Localization;

namespace Vixly.Platform.Infrastructure.Persistence.Queries;

// =========================================================
// FILE: PlatformUsageQueries.cs
//
// PURPOSE:
// Reads the daily usage counts for the Usage page (usage counts, owner 2026-12-09).
//
// RESPONSIBILITIES:
// - Per company in a range: days reported, first and last day's standing counts, sums of new customers and shipments
// - Each company's name, code, country, status, current plan and trial end, and nothing else from its records
// - The daily sums of chosen companies
//
// IMPORTANT NOTES:
// - The sums run in SQL; one row per company and per day at most comes back
// - The "current" subscription is the one not ended, else the last one that ended
// =========================================================
internal sealed class PlatformUsageQueries : IPlatformUsageQueries
{
    private readonly PlatformDbContext _context;

    public PlatformUsageQueries(PlatformDbContext context)
    {
        _context = context ?? throw new ArgumentNullException(nameof(context));
    }

    public async Task<IReadOnlyList<PlatformUsageRow>> ListRowsAsync(DateOnly from, DateOnly to, string language, CancellationToken cancellationToken)
    {
        LanguageCode code = LanguageCode.TryCreate(language, out LanguageCode? parsed) ? parsed : LanguageCode.Default;
        IQueryable<PlatformTenantUsageDay> days = _context.TenantUsageCounts.AsNoTracking().Where(item => item.Day >= from && item.Day <= to);

        var sums = await days
            .GroupBy(item => item.PlatformTenantId)
            .Select(group => new
            {
                Id = group.Key,
                Count = group.Count(),
                NewCounted = group.Count(item => item.NewCustomers != null),
                NewCustomers = group.Sum(item => item.NewCustomers ?? 0),
                Shipments = group.Sum(item => item.Shipments)
            })
            .ToListAsync(cancellationToken);

        var ranges = days.GroupBy(item => item.PlatformTenantId).Select(group => new { Id = group.Key, First = group.Min(item => item.Day), Last = group.Max(item => item.Day) });
        List<PlatformTenantUsageDay> edges = await (
                from day in days
                join range in ranges on day.PlatformTenantId equals range.Id
                where day.Day == range.First || day.Day == range.Last
                select day)
            .ToListAsync(cancellationToken);

        List<Guid> trialing = await _context.Subscriptions.AsNoTracking()
            .Where(item => item.Status == PlatformSubscriptionStatus.Trialing)
            .Select(item => item.PlatformTenantId)
            .ToListAsync(cancellationToken);
        List<Guid> ids = sums.Select(item => item.Id).Concat(trialing).Distinct().ToList();

        if (ids.Count == 0)
        {
            return Array.Empty<PlatformUsageRow>();
        }

        var tenants = await _context.Tenants.AsNoTracking()
            .Where(tenant => ids.Contains(tenant.Id) && tenant.DataDeletedUtc == null)
            .Select(tenant => new
            {
                tenant.Id,
                tenant.TenantCode,
                Name = tenant.Company.TradingName ?? tenant.Company.LegalName,
                Country = tenant.Company.Address.CountryCode,
                tenant.Status,
                tenant.CreatedUtc
            })
            .ToListAsync(cancellationToken);
        var subscriptions = await _context.Subscriptions.AsNoTracking()
            .Where(item => ids.Contains(item.PlatformTenantId))
            .Select(item => new { item.Id, item.PlatformTenantId, item.PlatformPlanId, item.Status, item.TrialEndsUtc, item.EndedUtc, item.CreatedUtc })
            .ToListAsync(cancellationToken);
        List<Guid> planIds = subscriptions.Select(item => item.PlatformPlanId).Distinct().ToList();
        var planNames = await _context.Plans.AsNoTracking()
            .Where(plan => planIds.Contains(plan.Id))
            .Select(plan => new
            {
                plan.Id,
                plan.Code,
                Name = plan.Translations.Where(item => item.Language == code).Select(item => item.Name).FirstOrDefault()
                    ?? plan.Translations.Where(item => item.Language == LanguageCode.Default).Select(item => item.Name).FirstOrDefault()
            })
            .ToListAsync(cancellationToken);

        List<PlatformUsageRow> rows = new(tenants.Count);

        foreach (var tenant in tenants)
        {
            var current = subscriptions.Where(item => item.PlatformTenantId == tenant.Id)
                .OrderBy(item => item.Status == PlatformSubscriptionStatus.Ended ? 1 : 0)
                .ThenByDescending(item => item.EndedUtc ?? item.CreatedUtc)
                .FirstOrDefault();
            var plan = current is null ? null : planNames.FirstOrDefault(item => item.Id == current.PlatformPlanId);
            var sum = sums.FirstOrDefault(item => item.Id == tenant.Id);
            List<PlatformTenantUsageDay> own = edges.Where(item => item.PlatformTenantId == tenant.Id).OrderBy(item => item.Day).ToList();

            rows.Add(new PlatformUsageRow(
                tenant.Id,
                tenant.TenantCode,
                tenant.Name,
                tenant.Country ?? string.Empty,
                tenant.Status,
                tenant.CreatedUtc,
                current?.PlatformPlanId,
                plan is null ? null : plan.Name ?? plan.Code,
                current?.Status,
                current?.TrialEndsUtc,
                current?.EndedUtc,
                own.Count == 0 ? null : Figures(own[0]),
                own.Count == 0 ? null : Figures(own[^1]),
                sum is null || sum.NewCounted == 0 ? null : sum.NewCustomers,
                sum?.Shipments ?? 0,
                sum?.Count ?? 0,
                current?.Id,
                own.Count == 0 ? null : own[^1].LastStaffSignInUtc));
        }

        return rows;
    }

    public async Task<IReadOnlyList<PlatformUsageDayTotal>> DailyTotalsAsync(DateOnly from, DateOnly to, IReadOnlyCollection<Guid> platformTenantIds, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(platformTenantIds);

        if (platformTenantIds.Count == 0)
        {
            return Array.Empty<PlatformUsageDayTotal>();
        }

        List<Guid> ids = platformTenantIds.Distinct().ToList();
        var totals = await _context.TenantUsageCounts.AsNoTracking()
            .Where(item => item.Day >= from && item.Day <= to && ids.Contains(item.PlatformTenantId))
            .GroupBy(item => item.Day)
            .Select(group => new
            {
                Day = group.Key,
                Companies = group.Count(),
                Staff = group.Sum(item => item.Staff),
                Active = group.Sum(item => item.ActiveStaff30),
                Agents = group.Sum(item => item.Agents),
                CustomersCounted = group.Count(item => item.Customers != null),
                Customers = group.Sum(item => item.Customers ?? 0),
                Portal = group.Sum(item => item.PortalCustomers ?? 0),
                NewCounted = group.Count(item => item.NewCustomers != null),
                NewCustomers = group.Sum(item => item.NewCustomers ?? 0),
                Shipments = group.Sum(item => item.Shipments)
            })
            .OrderBy(item => item.Day)
            .ToListAsync(cancellationToken);

        return totals.Select(item => new PlatformUsageDayTotal(
                item.Day,
                item.Companies,
                item.Staff,
                item.Active,
                item.Agents,
                item.CustomersCounted == 0 ? null : item.Customers,
                item.CustomersCounted == 0 ? null : item.Portal,
                item.NewCounted == 0 ? null : item.NewCustomers,
                item.Shipments))
            .ToList();
    }

    public async Task<IReadOnlySet<Guid>> WithSavedCardAsync(IReadOnlyCollection<Guid> platformTenantIds, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(platformTenantIds);

        if (platformTenantIds.Count == 0)
        {
            return new HashSet<Guid>();
        }

        List<Guid> ids = platformTenantIds.Distinct().ToList();
        List<Guid> found = await _context.SavedCards.AsNoTracking()
            .Where(card => ids.Contains(card.PlatformTenantId) && card.Status == Vixly.Platform.Domain.Payments.PlatformSavedCardStatus.Active)
            .Select(card => card.PlatformTenantId)
            .Distinct()
            .ToListAsync(cancellationToken);
        return found.ToHashSet();
    }

    private static PlatformUsageFigures Figures(PlatformTenantUsageDay day) =>
        new(day.Day, day.Staff, day.Invited, day.ActiveStaff30, day.Agents, day.Customers, day.PortalCustomers);
}
