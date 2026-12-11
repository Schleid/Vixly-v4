using Vixly.Platform.Application.Ports;
using Vixly.Platform.Domain.Usage;

namespace Vixly.Platform.Application.Tests.Fakes;

// =========================================================
// FILE: FakeUsageCountStore.cs
//
// PURPOSE:
// The daily usage counts and their settings row, in memory (usage counts, owner 2026-12-09).
//
// RESPONSIBILITIES:
// - Hold the day rows and the settings row
//
// IMPORTANT NOTES:
// - Test double; listed rows are the stored objects, as EF tracking returns them
// =========================================================
public sealed class FakeUsageCountStore : IPlatformUsageCountRepository
{
    public List<PlatformTenantUsageDay> Days { get; } = new();

    public PlatformUsageSettings? Settings { get; private set; }

    public Task<IReadOnlyList<PlatformTenantUsageDay>> ListDaysAsync(Guid platformTenantId, DateOnly from, DateOnly to, CancellationToken cancellationToken) =>
        Task.FromResult<IReadOnlyList<PlatformTenantUsageDay>>(Days.Where(item => item.PlatformTenantId == platformTenantId && item.Day >= from && item.Day <= to).ToList());

    public void Add(PlatformTenantUsageDay day) => Days.Add(day);

    public Task<PlatformUsageSettings?> FindSettingsAsync(CancellationToken cancellationToken) => Task.FromResult(Settings);

    public void AddSettings(PlatformUsageSettings settings) => Settings = settings;

    public Task<int> DeleteDaysBeforeAsync(DateOnly firstKeptDay, CancellationToken cancellationToken) => Task.FromResult(Days.RemoveAll(item => item.Day < firstKeptDay));

    public List<PlatformUsageAlert> Alerts { get; } = new();

    public List<PlatformUsageAlertRecipient> Recipients { get; } = new();

    public Task<bool> AlertSentAsync(Guid platformTenantId, string kind, string key, CancellationToken cancellationToken) =>
        Task.FromResult(Alerts.Any(item => item.PlatformTenantId == platformTenantId && item.Kind == kind && item.AlertKey == key));

    public void AddAlert(PlatformUsageAlert alert) => Alerts.Add(alert);

    public Task<int> DeleteAlertsBeforeAsync(DateTimeOffset cutoffUtc, CancellationToken cancellationToken) => Task.FromResult(Alerts.RemoveAll(item => item.CreatedUtc < cutoffUtc));

    public Task<PlatformUsageAlertRecipient?> FindRecipientAsync(Guid platformUserId, CancellationToken cancellationToken) =>
        Task.FromResult(Recipients.FirstOrDefault(item => item.PlatformUserId == platformUserId));

    public Task<IReadOnlyList<Guid>> ListRecipientsAsync(CancellationToken cancellationToken) =>
        Task.FromResult<IReadOnlyList<Guid>>(Recipients.Select(item => item.PlatformUserId).ToList());

    public void AddRecipient(PlatformUsageAlertRecipient recipient) => Recipients.Add(recipient);

    public void RemoveRecipient(PlatformUsageAlertRecipient recipient) => Recipients.Remove(recipient);
}
