using Microsoft.EntityFrameworkCore;
using Vixly.Operations.Application.Ports;
using Vixly.Operations.Domain.Mail;

namespace Vixly.Operations.Infrastructure.Persistence.Repositories;

// =========================================================
// FILE: OperationsCompanyMailRepository.cs
//
// PURPOSE:
// Reads and keeps the company's own mail server and its held emails (owner, 2026-12-03).
//
// RESPONSIBILITIES:
// - Implement IOperationsCompanyMailRepository with EF Core
//
// IMPORTANT NOTES:
// - Filtered by the company in scope (global filter), except the worker's list in a system scope
// =========================================================
internal sealed class OperationsCompanyMailRepository : IOperationsCompanyMailRepository
{
    private readonly OperationsDbContext _context;

    public OperationsCompanyMailRepository(OperationsDbContext context)
    {
        _context = context ?? throw new ArgumentNullException(nameof(context));
    }

    public Task<OperationsCompanyMail?> GetAsync(CancellationToken cancellationToken) => _context.CompanyMails.FirstOrDefaultAsync(cancellationToken);

    public void Add(OperationsCompanyMail mail) => _context.CompanyMails.Add(mail ?? throw new ArgumentNullException(nameof(mail)));

    public void AddHeld(OperationsHeldEmail held) => _context.HeldEmails.Add(held ?? throw new ArgumentNullException(nameof(held)));

    public Task<int> CountHeldAsync(CancellationToken cancellationToken) =>
        _context.HeldEmails.CountAsync(item => item.Status == OperationsHeldEmailStatus.Held, cancellationToken);

    public async Task<IReadOnlyList<OperationsHeldEmail>> ListHeldAsync(int take, CancellationToken cancellationToken) =>
        await _context.HeldEmails.Where(item => item.Status == OperationsHeldEmailStatus.Held).OrderBy(item => item.CreatedUtc).Take(take).ToListAsync(cancellationToken);

    public async Task<IReadOnlyList<OperationsHeldEmail>> ListDroppedAsync(int take, CancellationToken cancellationToken) =>
        await _context.HeldEmails.AsNoTracking().Where(item => item.Status == OperationsHeldEmailStatus.Dropped).OrderByDescending(item => item.DoneUtc).Take(take)
            .ToListAsync(cancellationToken);

    public async Task<IReadOnlyList<Guid>> ListTenantsToRunAsync(DateTimeOffset utcNow, CancellationToken cancellationToken)
    {
        DateTimeOffset alertBefore = utcNow - OperationsCompanyMailLimits.AlertAgainAfter;
        List<Guid> failing = await _context.CompanyMails.AsNoTracking()
            .Where(item => item.State == OperationsCompanyMailState.Problem && (item.NextTryUtc == null || item.NextTryUtc <= utcNow || item.AlertedUtc == null || item.AlertedUtc <= alertBefore))
            .Select(item => item.TenantId).Take(10_000).ToListAsync(cancellationToken);
        List<Guid> waiting = await _context.HeldEmails.AsNoTracking().Where(item => item.Status == OperationsHeldEmailStatus.Held
                && (item.ExpiresUtc <= utcNow || !_context.CompanyMails.Any(mail => mail.TenantId == item.TenantId && mail.State == OperationsCompanyMailState.Problem)))
            .Select(item => item.TenantId).Distinct().Take(10_000).ToListAsync(cancellationToken);
        return failing.Union(waiting).OrderBy(id => id).ToList();
    }
}
