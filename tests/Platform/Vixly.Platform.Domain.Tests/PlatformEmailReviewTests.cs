using Vixly.Platform.Domain.Legal;
using Vixly.Shared.Kernel.Domain;

namespace Vixly.Platform.Domain.Tests;

// =========================================================
// FILE: PlatformEmailReviewTests.cs
//
// PURPOSE:
// Proves the rules of an email review (owner, 2026-12-03).
//
// RESPONSIBILITIES:
// - A review names a known app, a key and a SHA-256 fingerprint, and a reviewer
// - The note is optional and capped
//
// IMPORTANT NOTES:
// - Tests assert codes, never text (L-1)
// =========================================================
public sealed class PlatformEmailReviewTests
{
    private static readonly DateTimeOffset Now = new(2026, 12, 3, 9, 0, 0, TimeSpan.Zero);

    private static readonly string Print = new('a', 64);

    [Fact]
    public void Review_KeepsTheEmailTheFingerprintTheReviewerAndTheNote()
    {
        Guid reviewer = Guid.NewGuid();
        PlatformEmailReview review = PlatformEmailReview.Record(" operations ", "email.customer.quote", Print.ToUpperInvariant(), "  Reply-To checked ", reviewer, Now);

        Assert.Equal("operations", review.App);
        Assert.Equal("email.customer.quote", review.EmailKey);
        Assert.Equal(Print, review.Fingerprint);
        Assert.Equal("Reply-To checked", review.Note);
        Assert.Equal(reviewer, review.ReviewedByUserId);
        Assert.Equal(Now, review.CreatedUtc);
        Assert.Null(PlatformEmailReview.Record("control", "email.invoice", Print, "  ", reviewer, Now).Note);
    }

    [Theory]
    [InlineData("customer", "email.invoice")]
    [InlineData("control", "")]
    [InlineData("control", null)]
    public void UnknownAppOrKey_IsRefused(string app, string? key)
    {
        Assert.Equal("platform.legal.email_unknown", Assert.Throws<DomainException>(() => PlatformEmailReview.Record(app, key, Print, null, Guid.NewGuid(), Now)).Error.Code);
    }

    [Fact]
    public void BadFingerprint_MissingReviewer_AndLongNote_AreRefused()
    {
        Assert.Equal("platform.legal.email_unknown", Assert.Throws<DomainException>(() => PlatformEmailReview.Record("control", "email.invoice", "abc", null, Guid.NewGuid(), Now)).Error.Code);
        Assert.Equal("platform.legal.actor_required", Assert.Throws<DomainException>(() => PlatformEmailReview.Record("control", "email.invoice", Print, null, Guid.Empty, Now)).Error.Code);
        Assert.Equal("platform.legal.review_note_too_long", Assert.Throws<DomainException>(() =>
            PlatformEmailReview.Record("control", "email.invoice", Print, new string('n', PlatformLegalLimits.ReviewNoteMaxLength + 1), Guid.NewGuid(), Now)).Error.Code);
    }
}
