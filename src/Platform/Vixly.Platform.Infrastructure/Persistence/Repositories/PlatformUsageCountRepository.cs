using Microsoft.EntityFrameworkCore;
using Vixly.Platform.Application.Ports;
using Vixly.Platform.Domain.Usage;

namespace Vixly.Platform.Infrastructure.Persistence.Repositories;

// =========================================================
// FILE: PlatformUsageCountRepository.cs
//
// PURPOSE:
// Loads and stores the daily usage counts and their settings row (usage counts, owner 2026-12-09).
//
// RESPONSIBILITIES:
// - List a company's days in a range (tracked, so a day reported again is replaced), add a day
// - Find or add the settings row
// - Remove days past their 3 years
// - Trial emails sent, and the staff who chose to receive them
//
// IMPORTANT NOTES:
// - The settings row is looked up in the change tracker first, so a row added in the same unit of work is found
// =========================================================
internal sealed class PlatformUsageCountRepository : IPlatformUsageCountRepository
{
    private readonly PlatformDbContext _context;

    public PlatformUsageCountRepository(PlatformDbContext context)
    {
        _context = context ?? throw new ArgumentNullException(nameof(context));
    }

    public async Task<IReadOnlyList<PlatformTenantUsageDay>> ListDaysAsync(Guid platformTenantId, DateOnly from, DateOnly to, CancellationToken cancellationToken)
    {
        return await _context.TenantUsageCounts
            .Where(item => item.PlatformTenantId == platformTenantId && item.Day >= from && item.Day <= to)
            .ToListAsync(cancellationToken);
    }

    public void Add(PlatformTenantUsageDay day)
    {
        ArgumentNullException.ThrowIfNull(day);

        _context.TenantUsageCounts.Add(day);
    }

    public async Task<PlatformUsageSettings?> FindSettingsAsync(CancellationToken cancellationToken) =>
        _context.UsageSettings.Local.FirstOrDefault(item => item.Key == PlatformUsageSettings.SingletonKey)
        ?? await _context.UsageSettings.FirstOrDefaultAsync(item => item.Key == PlatformUsageSettings.SingletonKey, cancellationToken);

    public void AddSettings(PlatformUsageSettings settings) => _context.UsageSettings.Add(settings ?? throw new ArgumentNullException(nameof(settings)));

    public Task<int> DeleteDaysBeforeAsync(DateOnly firstKeptDay, CancellationToken cancellationToken)
    {
        return _context.TenantUsageCounts.Where(item => item.Day < firstKeptDay).ExecuteDeleteAsync(cancellationToken);
    }

    public Task<bool> AlertSentAsync(Guid platformTenantId, string kind, string key, CancellationToken cancellationToken) =>
        _context.UsageAlerts.AnyAsync(item => item.PlatformTenantId == platformTenantId && item.Kind == kind && item.AlertKey == key, cancellationToken);

    public void AddAlert(PlatformUsageAlert alert) => _context.UsageAlerts.Add(alert ?? throw new ArgumentNullException(nameof(alert)));

    public Task<int> DeleteAlertsBeforeAsync(DateTimeOffset cutoffUtc, CancellationToken cancellationToken) =>
        _context.UsageAlerts.Where(item => item.CreatedUtc < cutoffUtc).ExecuteDeleteAsync(cancellationToken);

    public Task<PlatformUsageAlertRecipient?> FindRecipientAsync(Guid platformUserId, CancellationToken cancellationToken) =>
        _context.UsageAlertRecipients.FirstOrDefaultAsync(item => item.PlatformUserId == platformUserId, cancellationToken);

    public async Task<IReadOnlyList<Guid>> ListRecipientsAsync(CancellationToken cancellationToken) =>
        await _context.UsageAlertRecipients.AsNoTracking().Select(item => item.PlatformUserId).ToListAsync(cancellationToken);

    public void AddRecipient(PlatformUsageAlertRecipient recipient) => _context.UsageAlertRecipients.Add(recipient ?? throw new ArgumentNullException(nameof(recipient)));

    public void RemoveRecipient(PlatformUsageAlertRecipient recipient) => _context.UsageAlertRecipients.Remove(recipient ?? throw new ArgumentNullException(nameof(recipient)));
}
