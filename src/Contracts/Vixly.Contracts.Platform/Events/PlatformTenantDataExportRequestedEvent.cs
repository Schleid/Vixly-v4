namespace Vixly.Contracts.Platform.Events;

// =========================================================
// FILE: PlatformTenantDataExportRequestedEvent.cs
//
// PURPOSE:
// Control asks for the data export of a company whose account ended (owner, 2026-11-26).
//
// RESPONSIBILITIES:
// - Carry data over HTTP between Platform.Api and Operations
//
// IMPORTANT NOTES:
// - Ids only; Operations finds the Owner itself
// - Wire type: BCL only (C-0); never a domain type
// - Version 1: add fields only; consumers ignore unknown fields (D-K4)
// =========================================================
public sealed record PlatformTenantDataExportRequestedEvent(Guid TenantId, Guid RequestId, DateTimeOffset OccurredUtc);
