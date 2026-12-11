namespace Vixly.Platform.Application.Queries;

// =========================================================
// FILE: PlatformIncidentCompanyItem.cs
//
// PURPOSE:
// A company affected by an incident, and the notice it got (owner, 2026-12-03).
//
// RESPONSIBILITIES:
// - Carry read data to the pages
//
// IMPORTANT NOTES:
// - Read only
// =========================================================
public sealed record PlatformIncidentCompanyItem(Guid TenantId, string TenantName, string TenantCode, DateTimeOffset? NotifiedUtc, string? NoticeText);
