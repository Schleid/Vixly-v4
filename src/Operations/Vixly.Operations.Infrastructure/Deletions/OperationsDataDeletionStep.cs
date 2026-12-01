namespace Vixly.Operations.Infrastructure.Deletions;

// =========================================================
// FILE: OperationsDataDeletionStep.cs
//
// PURPOSE:
// One table in the deletion of a company’s data (owner, 2026-11-27).
//
// RESPONSIBILITIES:
// - Name the table, its parent when it has no company id, and its optional links to clear
//
// IMPORTANT NOTES:
// - Names are schema.table
// - Clears: optional links set to null first, to break a loop of tables. SelfLinked: linked to its own rows; emptied in one statement
// =========================================================
internal sealed record OperationsDataDeletionStep(string Table, string? ParentTable, string? ParentColumn, string? ParentKey, IReadOnlyList<string> Clears, bool SelfLinked);
