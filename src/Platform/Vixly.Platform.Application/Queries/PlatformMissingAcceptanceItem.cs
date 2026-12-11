using Vixly.Platform.Domain.Tenants;

namespace Vixly.Platform.Application.Queries;

// =========================================================
// FILE: PlatformMissingAcceptanceItem.cs
//
// PURPOSE:
// A company that signed up and became active with no acceptance of the Terms on record (owner, 2026-12-03, audit A2.1).
//
// RESPONSIBILITIES:
// - Carry the company, when it became active and the Terms version its sign-up named
//
// IMPORTANT NOTES:
// - Shown as Missing to the legal team and counted in the menu
// =========================================================
public sealed record PlatformMissingAcceptanceItem(Guid PlatformTenantId, string TenantName, string TenantCode, PlatformTenantStatus Status, DateTimeOffset? ActivatedUtc, string? RegistrationTermsVersion);
