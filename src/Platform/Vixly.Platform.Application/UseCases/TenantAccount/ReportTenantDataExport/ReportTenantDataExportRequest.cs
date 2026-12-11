namespace Vixly.Platform.Application.UseCases.TenantAccount.ReportTenantDataExport;

// =========================================================
// FILE: ReportTenantDataExportRequest.cs
//
// PURPOSE:
// What Operations reports about a data export Control asked for (owner, 2026-11-26).
//
// RESPONSIBILITIES:
// - Carry the request and its result
//
// IMPORTANT NOTES:
// - Status is "ready" or "failed"
// =========================================================
public sealed class ReportTenantDataExportRequest
{
    public Guid ExportId { get; init; }

    public string Status { get; init; } = string.Empty;

    public string? SentTo { get; init; }

    public DateTimeOffset? ExpiresUtc { get; init; }

    public string? FailureCode { get; init; }
}
