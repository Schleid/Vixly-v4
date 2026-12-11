namespace Vixly.Operations.Application.Legal;

// =========================================================
// FILE: OperationsRetentionRunRow.cs
//
// PURPOSE:
// One past run of the clean-up, for the keeping data page (owner, 2026-12-03).
//
// RESPONSIBILITIES:
// - Carry the values between the pages, the use cases and the clean-up
//
// IMPORTANT NOTES:
// - Read only
// =========================================================
public sealed record OperationsRetentionRunRow(DateTimeOffset RunUtc, OperationsRetentionCounts Counts);
