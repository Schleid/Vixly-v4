using Vixly.Operations.Domain.Collections;

namespace Vixly.Operations.Application.Ports;

// =========================================================
// FILE: IOperationsCollectionAreaRepository.cs
//
// PURPOSE:
// The company's pickup areas for door pickup (door pickup design 2026-12-01).
//
// RESPONSIBILITIES:
// - Read and add pickup areas
//
// IMPORTANT NOTES:
// - Tracked unless said; the caller saves through the unit of work
// =========================================================
public interface IOperationsCollectionAreaRepository
{
    void Add(OperationsCollectionArea area);

    // Read only, by name.
    Task<IReadOnlyList<OperationsCollectionArea>> ListAsync(CancellationToken cancellationToken);

    Task<OperationsCollectionArea?> GetAsync(Guid areaId, CancellationToken cancellationToken);

    Task<bool> AnyActiveAsync(CancellationToken cancellationToken);
}
