namespace Vixly.Operations.Domain.Legal;

// =========================================================
// FILE: OperationsDataRequestStatus.cs
//
// PURPOSE:
// Where a person's data request stands (owner, 2026-12-03).
//
// RESPONSIBILITIES:
// - Name the values
//
// IMPORTANT NOTES:
// - Stored as numbers; never renumber
// =========================================================
public enum OperationsDataRequestStatus
{
    Open = 1,
    Answered = 2,
    Closed = 3
}
