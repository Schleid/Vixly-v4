namespace Vixly.Operations.Application.UseCases.Exports.DownloadOperationsDataExport;

// =========================================================
// FILE: DownloadOperationsDataExportRequest.cs
//
// PURPOSE:
// The Owner downloads the company's data (owner, 2026-11-26).
//
// RESPONSIBILITIES:
// - Carry the caller's input
//
// IMPORTANT NOTES:
// - Validated by the use case
// =========================================================
public sealed class DownloadOperationsDataExportRequest
{
    public Guid ExportId { get; init; }
}
