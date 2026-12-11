using Vixly.Platform.Domain.Usage;

namespace Vixly.Platform.Application.Ports;

// =========================================================
// FILE: IPlatformUsageCountRepository.cs
//
// PURPOSE:
// Loads and stores the daily counts Operations reports, and their one settings row (usage counts, owner 2026-12-09).
//
// RESPONSIBILITIES:
// - List a company's days in a range, add a day
// - Find or add the settings row
// - Remove days past their 3 years
// - Record trial emails sent and who chose to receive them (owner, 2026-12-09)
//
// IMPORTANT NOTES:
// - Implemented in Infrastructure
// =========================================================
public interface IPlatformUsageCountRepository
{
    Task<IReadOnlyList<PlatformTenantUsageDay>> ListDaysAsync(Guid platformTenantId, DateOnly from, DateOnly to, CancellationToken cancellationToken);

    void Add(PlatformTenantUsageDay day);

    Task<PlatformUsageSettings?> FindSettingsAsync(CancellationToken cancellationToken);

    void AddSettings(PlatformUsageSettings settings);

    Task<int> DeleteDaysBeforeAsync(DateOnly firstKeptDay, CancellationToken cancellationToken);

    Task<bool> AlertSentAsync(Guid platformTenantId, string kind, string key, CancellationToken cancellationToken);

    void AddAlert(PlatformUsageAlert alert);

    Task<int> DeleteAlertsBeforeAsync(DateTimeOffset cutoffUtc, CancellationToken cancellationToken);

    Task<PlatformUsageAlertRecipient?> FindRecipientAsync(Guid platformUserId, CancellationToken cancellationToken);

    Task<IReadOnlyList<Guid>> ListRecipientsAsync(CancellationToken cancellationToken);

    void AddRecipient(PlatformUsageAlertRecipient recipient);

    void RemoveRecipient(PlatformUsageAlertRecipient recipient);
}
