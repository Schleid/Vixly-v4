namespace Vixly.Platform.Application.Messaging;

// =========================================================
// FILE: PlatformTenantDataDeleteRequested.cs
//
// PURPOSE:
// The outbox message asking Operations to delete a closed company’s data (owner, 2026-11-27).
//
// RESPONSIBILITIES:
// - Carry the company, the deletion and when
//
// IMPORTANT NOTES:
// - Published on the event feed as platform.tenant.delete_requested.v1
// =========================================================
public sealed record PlatformTenantDataDeleteRequested(Guid PlatformTenantId, Guid RequestId, DateTimeOffset OccurredUtc);
