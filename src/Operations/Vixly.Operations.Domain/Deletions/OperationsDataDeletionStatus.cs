namespace Vixly.Operations.Domain.Deletions;

// =========================================================
// FILE: OperationsDataDeletionStatus.cs
//
// PURPOSE:
// Where the deletion of a closed company’s data stands in Operations (owner, 2026-11-27).
//
// RESPONSIBILITIES:
// - Name each state
//
// IMPORTANT NOTES:
// - Stored as a byte; never renumber
// =========================================================
public enum OperationsDataDeletionStatus : byte
{
    Waiting = 1,
    Running = 2,
    Done = 3
}
