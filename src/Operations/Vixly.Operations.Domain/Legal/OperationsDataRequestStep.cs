namespace Vixly.Operations.Domain.Legal;

// =========================================================
// FILE: OperationsDataRequestStep.cs
//
// PURPOSE:
// One line in a person's data request record (owner, 2026-12-03).
//
// RESPONSIBILITIES:
// - Name the values
//
// IMPORTANT NOTES:
// - Stored as numbers; never renumber
// =========================================================
public enum OperationsDataRequestStep
{
    Note = 1,
    Exported = 2,
    Anonymised = 3,
    Answered = 4,
    Closed = 5,
    Reopened = 6
}
