namespace Vixly.Contracts.Platform.Internal.Tenant;

// =========================================================
// FILE: PlatformDataExportResultBody.cs
//
// PURPOSE:
// What Operations tells Control about a data export it asked for (owner, 2026-11-26).
//
// RESPONSIBILITIES:
// - Carry data over HTTP between Operations and Platform.Api
//
// IMPORTANT NOTES:
// - Status is "ready" or "failed"
// - The address the link went to, never the link itself
// - Wire type: BCL only (C-0)
// =========================================================
public sealed record PlatformDataExportResultBody(string Status, string? SentTo, DateTimeOffset? ExpiresUtc, string? FailureCode);
