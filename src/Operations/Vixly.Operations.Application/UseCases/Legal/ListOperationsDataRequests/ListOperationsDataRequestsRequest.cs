namespace Vixly.Operations.Application.UseCases.Legal.ListOperationsDataRequests;

// =========================================================
// FILE: ListOperationsDataRequestsRequest.cs
//
// PURPOSE:
// Pages the company's data requests (owner, 2026-12-03).
//
// RESPONSIBILITIES:
// - Carry the caller's input
//
// IMPORTANT NOTES:
// - Validated by the use case and the domain
// =========================================================
public sealed class ListOperationsDataRequestsRequest
{
    public Vixly.Operations.Domain.Legal.OperationsDataRequestStatus? Status { get; init; }

    public int Page { get; init; } = 1;

    public int PageSize { get; init; } = 25;
}
