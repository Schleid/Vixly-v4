namespace Vixly.Operations.Application.Exports;

// =========================================================
// FILE: OperationsDataExportMessages.cs
//
// PURPOSE:
// The outbox messages of the company data export (owner, 2026-11-26).
//
// RESPONSIBILITIES:
// - Name the request from Control and the report back to Control
//
// IMPORTANT NOTES:
// - A type never changes meaning; a new shape is a new version
// =========================================================
public static class OperationsDataExportMessages
{
    public const string ControlRequested = "ops.exports.control_requested.v1";

    public const string Report = "ops.exports.report.v1";
}
