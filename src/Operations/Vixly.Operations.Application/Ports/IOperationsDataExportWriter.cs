namespace Vixly.Operations.Application.Ports;

// =========================================================
// FILE: IOperationsDataExportWriter.cs
//
// PURPOSE:
// Writes the company's data as one ZIP of CSV files (owner, 2026-11-26).
//
// RESPONSIBILITIES:
// - Read every table of the company and write it
//
// IMPORTANT NOTES:
// - Data only: the columns and tables left out are listed in the infrastructure (OperationsDataExportRules)
// =========================================================
public interface IOperationsDataExportWriter
{
    Task<OperationsDataExportFile> WriteAsync(Guid tenantId, string language, string companyName, DateTimeOffset utcNow, CancellationToken cancellationToken);
}
