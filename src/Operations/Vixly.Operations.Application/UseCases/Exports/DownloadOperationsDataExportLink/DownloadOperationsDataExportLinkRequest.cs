namespace Vixly.Operations.Application.UseCases.Exports.DownloadOperationsDataExportLink;

// =========================================================
// FILE: DownloadOperationsDataExportLinkRequest.cs
//
// PURPOSE:
// The emailed link of a closed company’s data export (owner, 2026-11-26).
//
// RESPONSIBILITIES:
// - Carry the link’s secret
//
// IMPORTANT NOTES:
// - Never logged or stored; only its hash is kept
// =========================================================
public sealed class DownloadOperationsDataExportLinkRequest
{
    public string Token { get; init; } = string.Empty;
}
