namespace Vixly.Platform.Web.Features.Legal;

// =========================================================
// FILE: EmailReviewDraft.cs
//
// PURPOSE:
// A review the reader is about to record (owner, 2026-12-03).
//
// RESPONSIBILITIES:
// - Carry the email, the fingerprint read and the note while the second factor is asked
//
// IMPORTANT NOTES:
// - Nothing is saved until the use case accepts it
// =========================================================
public sealed record EmailReviewDraft(string App, string Key, string Fingerprint, string? Note);
