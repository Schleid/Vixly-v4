using System.Text.RegularExpressions;
using Vixly.Shared.Kernel.Domain;

namespace Vixly.Platform.Domain.Legal;

// =========================================================
// FILE: PlatformEmailReview.cs
//
// PURPOSE:
// One review of an email's wording by TechCrafters' legal team (owner, 2026-12-03, email catalogue).
//
// RESPONSIBILITIES:
// - Record which email (app and key), the fingerprint of its text when reviewed, who reviewed it, when, and a note
//
// IMPORTANT NOTES:
// - Reviews are added, never changed: the latest one per email is its review status
// - An email whose current fingerprint differs from its latest review is shown as changed since the review
// - The wording itself stays in the resource files and changes only with a release
// =========================================================
public sealed class PlatformEmailReview : AuditableEntity
{
    private static readonly Regex Hex = new("^[0-9a-f]{64}$", RegexOptions.CultureInvariant);

    private PlatformEmailReview()
    {
        App = string.Empty;
        EmailKey = string.Empty;
        Fingerprint = string.Empty;
    }

    private PlatformEmailReview(string app, string emailKey, string fingerprint, string? note, Guid reviewedByUserId, DateTimeOffset utcNow)
        : base(utcNow)
    {
        App = app;
        EmailKey = emailKey;
        Fingerprint = fingerprint;
        Note = note;
        ReviewedByUserId = reviewedByUserId;
    }

    public string App { get; private set; }

    public string EmailKey { get; private set; }

    public string Fingerprint { get; private set; }

    public string? Note { get; private set; }

    public Guid ReviewedByUserId { get; private set; }

    public static PlatformEmailReview Record(string? app, string? emailKey, string? fingerprint, string? note, Guid reviewedByUserId, DateTimeOffset utcNow)
    {
        string appCode = app?.Trim() ?? string.Empty;
        string key = emailKey?.Trim() ?? string.Empty;
        string print = fingerprint?.Trim().ToLowerInvariant() ?? string.Empty;

        if (Array.IndexOf(PlatformLegalLimits.CatalogueApps, appCode) < 0 || key.Length == 0 || key.Length > PlatformLegalLimits.EmailKeyMaxLength || !Hex.IsMatch(print))
        {
            throw new DomainException(PlatformLegalErrors.EmailUnknown);
        }

        if (reviewedByUserId == Guid.Empty)
        {
            throw new DomainException(PlatformLegalErrors.ActorRequired);
        }

        string? text = string.IsNullOrWhiteSpace(note) ? null : note.Trim();

        if (text is { Length: > PlatformLegalLimits.ReviewNoteMaxLength })
        {
            throw new DomainException(PlatformLegalErrors.ReviewNoteTooLong);
        }

        return new PlatformEmailReview(appCode, key, print, text, reviewedByUserId, utcNow);
    }
}
