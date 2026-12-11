using Vixly.Operations.Domain.Legal;

namespace Vixly.Operations.Application.Legal;

// =========================================================
// FILE: OperationsDataRequestRow.cs
//
// PURPOSE:
// One person's data request in the company's list (owner, 2026-12-03).
//
// RESPONSIBILITIES:
// - Carry read data to the pages
//
// IMPORTANT NOTES:
// - Read only
// =========================================================
public sealed record OperationsDataRequestRow(
    Guid Id,
    Guid CustomerId,
    string CustomerName,
    string? CustomerCode,
    OperationsDataRequestKind Kind,
    DateOnly ReceivedOn,
    DateOnly DueOn,
    OperationsDataRequestStatus Status,
    string Details,
    bool Anonymised);
