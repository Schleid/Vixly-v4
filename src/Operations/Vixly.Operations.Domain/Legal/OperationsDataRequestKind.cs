namespace Vixly.Operations.Domain.Legal;

// =========================================================
// FILE: OperationsDataRequestKind.cs
//
// PURPOSE:
// What a person asks the company about their data (owner, 2026-12-03).
//
// RESPONSIBILITIES:
// - Name the values
//
// IMPORTANT NOTES:
// - Stored as numbers; never renumber
// =========================================================
public enum OperationsDataRequestKind
{
    See = 1,
    Correct = 2,
    Delete = 3,
    Object = 4,
    Other = 9
}
