namespace Vixly.Operations.Application.Exports;

// =========================================================
// FILE: OperationsDataExportReport.cs
//
// PURPOSE:
// The payload of ops.exports.report.v1 (owner, 2026-11-26).
//
// RESPONSIBILITIES:
// - Carry what Control is told: ready (to whom, until when) or failed (why)
//
// IMPORTANT NOTES:
// - Never the link or the data
// =========================================================
public sealed record OperationsDataExportReport(Guid RequestId, string Status, string? SentTo, DateTimeOffset? ExpiresUtc, string? FailureCode)
{
    public const string Ready = "ready";

    public const string Failed = "failed";
}
