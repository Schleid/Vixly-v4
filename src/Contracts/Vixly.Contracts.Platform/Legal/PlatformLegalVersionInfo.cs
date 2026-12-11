namespace Vixly.Contracts.Platform.Legal;

// =========================================================
// FILE: PlatformLegalVersionInfo.cs
//
// PURPOSE:
// One version of the Terms, in force or earlier, for the public legal page (owner, 2026-12-03).
//
// RESPONSIBILITIES:
// - Carry data over HTTP between Public.Web and Platform.Api
//
// IMPORTANT NOTES:
// - Current marks the version in force today
// - Wire type: BCL only (C-0); never a domain type
// =========================================================
public sealed record PlatformLegalVersionInfo(Guid DocumentId, string Version, DateTimeOffset? EffectiveUtc, DateTimeOffset? PublishedUtc, bool Current, string FileUrl);
