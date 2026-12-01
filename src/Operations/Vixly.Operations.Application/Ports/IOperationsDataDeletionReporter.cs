using Vixly.Operations.Application.Deletions;

namespace Vixly.Operations.Application.Ports;

// =========================================================
// FILE: IOperationsDataDeletionReporter.cs
//
// PURPOSE:
// Tells Control that a closed company’s data is deleted (owner, 2026-11-27).
//
// RESPONSIBILITIES:
// - Post the report; say whether Control took it
//
// IMPORTANT NOTES:
// - Not taken: the outbox retries
// =========================================================
public interface IOperationsDataDeletionReporter
{
    Task<bool> ReportAsync(Guid tenantId, OperationsDataDeletionReport report, CancellationToken cancellationToken);
}
