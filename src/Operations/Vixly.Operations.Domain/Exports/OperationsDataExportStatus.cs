namespace Vixly.Operations.Domain.Exports;

// =========================================================
// FILE: OperationsDataExportStatus.cs
//
// PURPOSE:
// Where an export of the company's data stands (owner, 2026-11-26).
//
// RESPONSIBILITIES:
// - Name the steps
//
// IMPORTANT NOTES:
// - Stored as numbers; never renumber
// =========================================================
public enum OperationsDataExportStatus
{
    Waiting = 1,

    Building = 2,

    Ready = 3,

    Failed = 4,

    Expired = 5
}
