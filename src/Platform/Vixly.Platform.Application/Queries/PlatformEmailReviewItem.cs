namespace Vixly.Platform.Application.Queries;

// =========================================================
// FILE: PlatformEmailReviewItem.cs
//
// PURPOSE:
// The latest review of one email (owner, 2026-12-03).
//
// RESPONSIBILITIES:
// - Carry the email, the fingerprint reviewed, when, by whom and the note
//
// IMPORTANT NOTES:
// - Compared with the current fingerprint to show "changed since the review"
// =========================================================
public sealed record PlatformEmailReviewItem(string App, string EmailKey, string Fingerprint, DateTimeOffset ReviewedUtc, string? ReviewedByName, string? Note);
