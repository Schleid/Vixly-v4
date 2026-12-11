using Vixly.Operations.Domain.Deletions;

namespace Vixly.Operations.Application.Ports;

// =========================================================
// FILE: IOperationsDataDeletionRepository.cs
//
// PURPOSE:
// The deletions of closed companies’ data in Operations (owner, 2026-11-27).
//
// RESPONSIBILITIES:
// - Add and find deletions; list the companies with a deletion to run
//
// IMPORTANT NOTES:
// - ListTenantsWithWorkAsync runs in the system scope
// =========================================================
public interface IOperationsDataDeletionRepository
{
    void Add(OperationsDataDeletion deletion);

    Task<OperationsDataDeletion?> FindByPlatformRequestAsync(Guid platformRequestId, CancellationToken cancellationToken);

    Task<OperationsDataDeletion?> FindOpenAsync(CancellationToken cancellationToken);

    Task<IReadOnlyList<Guid>> ListTenantsWithWorkAsync(CancellationToken cancellationToken);
}
