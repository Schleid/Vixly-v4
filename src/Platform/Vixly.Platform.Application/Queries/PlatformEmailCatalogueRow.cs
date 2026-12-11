namespace Vixly.Platform.Application.Queries;

// =========================================================
// FILE: PlatformEmailCatalogueRow.cs
//
// PURPOSE:
// One catalogue line: the email and its review state (owner, 2026-12-03).
//
// RESPONSIBILITIES:
// - Pair an email with its latest review, and say whether its wording changed since
//
// IMPORTANT NOTES:
// - Review is null for an email never reviewed
// =========================================================
public sealed record PlatformEmailCatalogueRow(PlatformEmailEntry Email, PlatformEmailReviewItem? Review)
{
    public bool ChangedSinceReview => Review is not null && !string.Equals(Review.Fingerprint, Email.Fingerprint, StringComparison.Ordinal);
}
