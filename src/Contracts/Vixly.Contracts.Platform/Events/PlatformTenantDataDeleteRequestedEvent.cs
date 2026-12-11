namespace Vixly.Contracts.Platform.Events;

// =========================================================
// FILE: PlatformTenantDataDeleteRequestedEvent.cs
//
// PURPOSE:
// Control asks Operations to delete a closed company's data (owner, 2026-11-27).
//
// RESPONSIBILITIES:
// - Carry the company and Control's deletion
//
// IMPORTANT NOTES:
// - Sent once a deletion is due and nothing holds it; Operations reports back when nothing is left
// - Version 1: add fields only; consumers ignore unknown fields (D-K4)
// =========================================================
public sealed record PlatformTenantDataDeleteRequestedEvent(Guid TenantId, Guid RequestId, DateTimeOffset OccurredUtc);
