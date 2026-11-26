namespace Vixly.Platform.Application.Messaging;

// =========================================================
// FILE: PlatformTenantDataExportRequested.cs
//
// PURPOSE:
// The payload of platform.tenant.export_requested.v1 (owner, 2026-11-26).
//
// RESPONSIBILITIES:
// - Carry the company and the request
//
// IMPORTANT NOTES:
// - Ids only
// =========================================================
public sealed record PlatformTenantDataExportRequested(Guid PlatformTenantId, Guid RequestId, DateTimeOffset OccurredUtc);
