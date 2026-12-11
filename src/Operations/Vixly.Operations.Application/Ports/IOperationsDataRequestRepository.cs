using Vixly.Operations.Application.Legal;
using Vixly.Operations.Domain.Legal;

namespace Vixly.Operations.Application.Ports;

// =========================================================
// FILE: IOperationsDataRequestRepository.cs
//
// PURPOSE:
// The company's data requests (owner, 2026-12-03).
//
// RESPONSIBILITIES:
// - Add and load requests and their lines; list them with the customer's name
//
// IMPORTANT NOTES:
// - Scoped to the company in the request (query filter)
// =========================================================
public interface IOperationsDataRequestRepository
{
    void Add(OperationsDataRequest request);

    void AddEntry(OperationsDataRequestEntry entry);

    Task<OperationsDataRequest?> GetAsync(Guid requestId, CancellationToken cancellationToken);

    Task<(IReadOnlyList<OperationsDataRequestRow> Items, int Total)> ListAsync(OperationsDataRequestStatus? status, int page, int pageSize, CancellationToken cancellationToken);

    Task<OperationsDataRequestRow?> GetRowAsync(Guid requestId, CancellationToken cancellationToken);

    Task<IReadOnlyList<OperationsDataRequestLine>> ListEntriesAsync(Guid requestId, CancellationToken cancellationToken);

    Task<int> CountOverdueAsync(DateOnly today, CancellationToken cancellationToken);
}
