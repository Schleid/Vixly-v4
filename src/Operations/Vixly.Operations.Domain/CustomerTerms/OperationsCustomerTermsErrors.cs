using Vixly.Shared.Kernel.Errors;

namespace Vixly.Operations.Domain.CustomerTerms;

// =========================================================
// FILE: OperationsCustomerTermsErrors.cs
//
// PURPOSE:
// Error codes of the company's documents for its customers (owner, 2026-11-25).
//
// RESPONSIBILITIES:
// - Name every refusal
//
// IMPORTANT NOTES:
// - Codes, never text (L-1)
// =========================================================
public static class OperationsCustomerTermsErrors
{
    public static Error KindInvalid { get; } = Error.Create("ops.customer_terms.kind_invalid");

    public static Error VersionInvalid { get; } = Error.Create("ops.customer_terms.version_invalid");

    public static Error VersionTaken { get; } = Error.Create("ops.customer_terms.version_taken");

    public static Error DraftExists { get; } = Error.Create("ops.customer_terms.draft_exists");

    public static Error NotDraft { get; } = Error.Create("ops.customer_terms.not_draft");

    public static Error NotFound { get; } = Error.Create("ops.customer_terms.not_found");

    public static Error LanguageInvalid { get; } = Error.Create("ops.customer_terms.language_invalid");

    public static Error TextTooLong { get; } = Error.Create("ops.customer_terms.text_too_long");

    // Owner, 2026-12-03 (legal package 7b): the Zelle terms and the waybill conditions are short texts.
    public static Error ShortTextTooLong { get; } = Error.Create("ops.customer_terms.short_text_too_long");

    public static Error SummaryInvalid { get; } = Error.Create("ops.customer_terms.summary_invalid");

    public static Error EnglishRequired { get; } = Error.Create("ops.customer_terms.english_required");

    public static Error MarkersLeft { get; } = Error.Create("ops.customer_terms.markers_left");

    public static Error EffectiveInvalid { get; } = Error.Create("ops.customer_terms.effective_invalid");

    public static Error NotInEffect { get; } = Error.Create("ops.customer_terms.not_in_effect");

    public static Error ActorRequired { get; } = Error.Create("ops.customer_terms.actor_required");

    // The customer portal (owner, 2026-11-25): new terms are accepted before anything else; sign-up needs the box ticked.
    public static Error AcceptanceRequired { get; } = Error.Create("ops.customer_terms.acceptance_required");

    public static Error AcceptAtSignUp { get; } = Error.Create("ops.customer_terms.accept_at_sign_up");

    // The counter (owner, 2026-11-25): the signature or the scan is missing, too big or not a picture or PDF; the customer already accepted.
    public static Error EvidenceInvalid { get; } = Error.Create("ops.customer_terms.evidence_invalid");

    public static Error AlreadyAccepted { get; } = Error.Create("ops.customer_terms.already_accepted");
}
