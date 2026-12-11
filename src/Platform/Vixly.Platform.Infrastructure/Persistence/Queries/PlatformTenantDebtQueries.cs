using Microsoft.EntityFrameworkCore;
using Vixly.Platform.Application.Queries;
using Vixly.Platform.Domain.Billing;

namespace Vixly.Platform.Infrastructure.Persistence.Queries;

// =========================================================
// FILE: PlatformTenantDebtQueries.cs
//
// PURPOSE:
// Reads what a company owes Vixly (owner, 2026-11-27).
//
// RESPONSIBILITIES:
// - Sum the unpaid and overdue invoices of one company, per currency
// - Find when its account was last settled
//
// IMPORTANT NOTES:
// - Read only; overdue as everywhere else (PlatformInvoice.OverdueCutoff)
// =========================================================
internal sealed class PlatformTenantDebtQueries : IPlatformTenantDebtQueries
{
    private static readonly string[] SettlingEvents = { PlatformInvoiceEventCodes.PaymentRecorded, PlatformInvoiceEventCodes.CreditIssued, PlatformInvoiceEventCodes.Voided };

    private readonly PlatformDbContext _context;

    public PlatformTenantDebtQueries(PlatformDbContext context)
    {
        _context = context ?? throw new ArgumentNullException(nameof(context));
    }

    public async Task<PlatformTenantDebt> ForTenantAsync(Guid platformTenantId, DateTimeOffset utcNow, CancellationToken cancellationToken)
    {
        DateTimeOffset cutoff = PlatformInvoice.OverdueCutoff(utcNow);
        var open = await _context.Invoices.AsNoTracking()
            .Where(item => item.PlatformTenantId == platformTenantId && item.Status == PlatformInvoiceStatus.Issued && item.Balance > 0m)
            .Select(item => new { item.CurrencyCode, item.Balance, Overdue = item.DueUtc < cutoff })
            .ToListAsync(cancellationToken);
        DateTimeOffset? settled = await _context.InvoiceEvents.AsNoTracking()
            .Where(item => SettlingEvents.Contains(item.EventCode)
                && _context.Invoices.Any(invoice => invoice.Id == item.PlatformInvoiceId && invoice.PlatformTenantId == platformTenantId))
            .MaxAsync(item => (DateTimeOffset?)item.CreatedUtc, cancellationToken);

        return new PlatformTenantDebt(Sum(open.Select(item => (item.CurrencyCode, item.Balance))), Sum(open.Where(item => item.Overdue).Select(item => (item.CurrencyCode, item.Balance))),
            settled);
    }

    private static List<PlatformMoneyItem> Sum(IEnumerable<(string Currency, decimal Amount)> amounts) =>
        amounts.GroupBy(item => item.Currency, StringComparer.Ordinal).OrderBy(group => group.Key, StringComparer.Ordinal)
            .Select(group => new PlatformMoneyItem(group.Key, group.Sum(item => item.Amount))).ToList();
}
