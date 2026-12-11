namespace Vixly.Operations.Application.CustomerTerms;

// =========================================================
// FILE: OperationsCustomerTermsPublished.cs
//
// PURPOSE:
// What the company has published of its terms and privacy notice, for the portal (owner, 2026-11-25).
//
// RESPONSIBILITIES:
// - Carry the version to accept at sign-up, and which documents exist
//
// IMPORTANT NOTES:
// - AcceptVersion is null when no terms need acceptance
// =========================================================
public sealed record OperationsCustomerTermsPublished(string? AcceptVersion, bool TermsShown, bool PrivacyShown)
{
    public static OperationsCustomerTermsPublished None { get; } = new(null, false, false);
}
