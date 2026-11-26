namespace Vixly.Operations.Application.Exports;

// =========================================================
// FILE: OperationsDataExportControlRequest.cs
//
// PURPOSE:
// The payload of ops.exports.control_requested.v1 (owner, 2026-11-26).
//
// RESPONSIBILITIES:
// - Carry the company and Control’s request
//
// IMPORTANT NOTES:
// - Ids only
// =========================================================
public sealed record OperationsDataExportControlRequest(Guid TenantId, Guid RequestId);
