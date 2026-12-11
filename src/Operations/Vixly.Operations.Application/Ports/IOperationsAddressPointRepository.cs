using Vixly.Operations.Domain.Locations;

namespace Vixly.Operations.Application.Ports;

// =========================================================
// FILE: IOperationsAddressPointRepository.cs
//
// PURPOSE:
// Loads and stores where the company's addresses are on the map (driver and customer apps design 2026-12-10).
//
// RESPONSIBILITIES:
// - Find the places of some address keys (tracked, so they can be refreshed); add one
//
// IMPORTANT NOTES:
// - Implemented in Infrastructure; the tenant filter applies
// =========================================================
public interface IOperationsAddressPointRepository
{
    Task<IReadOnlyList<OperationsAddressPoint>> ListAsync(IReadOnlyCollection<string> addressKeys, CancellationToken cancellationToken);

    void Add(OperationsAddressPoint point);
}
