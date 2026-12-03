namespace Vixly.Operations.Application.Deletions;

// =========================================================
// FILE: OperationsDataDeletionReport.cs
//
// PURPOSE:
// What Operations tells Control once a company’s data is deleted (owner, 2026-11-27).
//
// RESPONSIBILITIES:
// - Carry Control’s request and the counts
//
// IMPORTANT NOTES:
// - Sent through the outbox; retried until Control takes it
// =========================================================
public sealed record OperationsDataDeletionReport(Guid RequestId, long Rows, int Files);
