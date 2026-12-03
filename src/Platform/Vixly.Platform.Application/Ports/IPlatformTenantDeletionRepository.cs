using Vixly.Platform.Domain.CompanyData;

namespace Vixly.Platform.Application.Ports;

// =========================================================
// FILE: IPlatformTenantDeletionRepository.cs
//
// PURPOSE:
// The deletions of closed companies’ data (owner, 2026-11-27).
//
// RESPONSIBILITIES:
// - Add and read deletions
// - Find the companies to close, to schedule and to look at again
//
// IMPORTANT NOTES:
// - Tracked unless said; the caller saves through the unit of work
// =========================================================
public interface IPlatformTenantDeletionRepository
{
    void Add(PlatformTenantDeletion deletion);

    Task<PlatformTenantDeletion?> GetAsync(Guid deletionId, CancellationToken cancellationToken);

    Task<PlatformTenantDeletion?> GetOpenAsync(Guid platformTenantId, CancellationToken cancellationToken);

    // Read only, newest first.
    Task<IReadOnlyList<PlatformTenantDeletion>> ListAsync(Guid platformTenantId, int take, CancellationToken cancellationToken);

    // The open deletions, oldest first.
    Task<IReadOnlyList<Guid>> ListOpenIdsAsync(int take, CancellationToken cancellationToken);

    // Deleted in Operations, not yet cleared in Control, oldest first.
    Task<IReadOnlyList<Guid>> ListDeletedNotClearedIdsAsync(int take, CancellationToken cancellationToken);

    // Closed companies (deactivated or banned) with no open deletion and none deleted.
    Task<IReadOnlyList<Guid>> ListClosedWithoutDeletionAsync(int take, CancellationToken cancellationToken);

    // Open companies whose last subscription ended on or before the cutoff, with none running since.
    Task<IReadOnlyList<Guid>> ListSubscriptionEndedAsync(DateTimeOffset cutoffUtc, int take, CancellationToken cancellationToken);
}
