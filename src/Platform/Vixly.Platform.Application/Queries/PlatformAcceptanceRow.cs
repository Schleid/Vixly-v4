using Vixly.Platform.Domain.Legal;

namespace Vixly.Platform.Application.Queries;

// =========================================================
// FILE: PlatformAcceptanceRow.cs
//
// PURPOSE:
// One company's acceptance of a Terms version, for the legal team's list and export (owner, 2026-12-03).
//
// RESPONSIBILITIES:
// - Carry the company, version, language, source, who, when, IP, browser and the fingerprint of the file accepted
//
// IMPORTANT NOTES:
// - DocumentId opens the exact version; Sha256 is the fingerprint of the file in that language
// =========================================================
public sealed record PlatformAcceptanceRow(
    Guid AcceptanceId,
    Guid PlatformTenantId,
    string TenantName,
    string TenantCode,
    Guid DocumentId,
    string Version,
    string Language,
    PlatformTermsAcceptanceSource Source,
    DateTimeOffset AcceptedUtc,
    string? ActorName,
    string? ClientIp,
    string? UserAgent,
    string Sha256,
    string? RecordedByName,
    bool HasEvidence);
