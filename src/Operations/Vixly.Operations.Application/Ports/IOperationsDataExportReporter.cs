namespace Vixly.Operations.Application.Ports;

// =========================================================
// FILE: IOperationsDataExportReporter.cs
//
// PURPOSE:
// Tells Control how a data export it asked for went (owner, 2026-11-26).
//
// RESPONSIBILITIES:
// - Send the result of one request to Platform
//
// IMPORTANT NOTES:
// - False when Platform cannot be reached or refuses; the outbox tries again
// =========================================================
public interface IOperationsDataExportReporter
{
    Task<bool> ReportAsync(Guid tenantId, Vixly.Operations.Application.Exports.OperationsDataExportReport report, CancellationToken cancellationToken);
}
