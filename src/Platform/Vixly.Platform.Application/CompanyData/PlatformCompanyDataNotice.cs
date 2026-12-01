namespace Vixly.Platform.Application.CompanyData;

// =========================================================
// FILE: PlatformCompanyDataNotice.cs
//
// PURPOSE:
// The outbox message for an email about a closed company’s data (owner, 2026-11-27).
//
// RESPONSIBILITIES:
// - Carry the company, the deletion and which email
//
// IMPORTANT NOTES:
// - Read by PlatformCompanyDataNoticeHandler; the dates come from the deletion when it is sent
// =========================================================
public sealed record PlatformCompanyDataNotice(Guid PlatformTenantId, Guid DeletionId, PlatformCompanyDataNoticeKind Kind, DateTimeOffset OccurredUtc);
