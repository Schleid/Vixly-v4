namespace Vixly.Platform.Application.UseCases.Legal.ReviewPlatformEmail;

// =========================================================
// FILE: ReviewPlatformEmailRequest.cs
//
// PURPOSE:
// Marks one email's current wording as reviewed by the legal team (owner, 2026-12-03).
//
// RESPONSIBILITIES:
// - Carry the caller's input
//
// IMPORTANT NOTES:
// - Validated by the use case and the domain
// =========================================================
public sealed class ReviewPlatformEmailRequest
{
    public string? App { get; init; }

    public string? Key { get; init; }

    // The fingerprint of the wording the reviewer read; refused when the wording changed since.
    public string? Fingerprint { get; init; }

    public string? Note { get; init; }
}
