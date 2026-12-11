namespace Vixly.Platform.Application.Queries;

// =========================================================
// FILE: PlatformProviderObjectionItem.cs
//
// PURPOSE:
// A company's objection to a service provider, for the register (owner, 2026-12-03).
//
// RESPONSIBILITIES:
// - Carry read data to the pages
//
// IMPORTANT NOTES:
// - Read only
// =========================================================
public sealed record PlatformProviderObjectionItem(Guid ProviderId, Guid TenantId, string TenantName, string TenantCode, string Note, DateTimeOffset RecordedUtc, string? RecordedByName);
