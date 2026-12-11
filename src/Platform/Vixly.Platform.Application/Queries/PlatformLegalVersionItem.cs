namespace Vixly.Platform.Application.Queries;

// =========================================================
// FILE: PlatformLegalVersionItem.cs
//
// PURPOSE:
// One published or earlier version of the Terms, for the public legal page (owner, 2026-12-03, audit A1).
//
// RESPONSIBILITIES:
// - Carry the version, its dates and whether it is the one in force
//
// IMPORTANT NOTES:
// - Drafts are never listed
// =========================================================
public sealed record PlatformLegalVersionItem(Guid DocumentId, string Version, DateTimeOffset? EffectiveUtc, DateTimeOffset? PublishedUtc, bool Current);
