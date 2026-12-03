using Vixly.Operations.Domain.Claims;

namespace Vixly.Operations.Application.Ports;

// =========================================================
// FILE: IOperationsClaimRepository.cs
//
// PURPOSE:
// Stores the company's claim cases (Slice 5B step 2 (built 2026-11-06)).
//
// RESPONSIBILITIES:
// - Add, read and list claims; find a claim still open on the same shipment and kind
//
// IMPORTANT NOTES:
// - Scoped to the current tenant by the query filter
// =========================================================
public interface IOperationsClaimRepository
{
    void Add(OperationsClaim claim);

    Task<OperationsClaim?> GetAsync(Guid claimId, CancellationToken cancellationToken);

    // Not closed, on the same shipment and of the same kind (one open claim per parcel and kind, design section 5).
    Task<IReadOnlyList<OperationsClaim>> ListOpenAsync(Guid shipmentId, OperationsClaimKind kind, CancellationToken cancellationToken);

    // The customer's own claims, the newest first (the portal, claims step 3); at most this many.
    Task<IReadOnlyList<OperationsClaim>> ListForCustomerAsync(Guid customerId, int max, CancellationToken cancellationToken);

    // The claims at these warehouses, the earliest deadline first, then the oldest.
    Task<(IReadOnlyList<OperationsClaim> Items, int TotalCount)> ListAsync(IReadOnlyCollection<Guid> warehouseIds, Vixly.Operations.Application.Claims.OperationsClaimFilter filter,
        int page, int pageSize, CancellationToken cancellationToken);
}
