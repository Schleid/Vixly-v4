using Vixly.Platform.Application.Queries;
using Vixly.Shared.Kernel.Errors;

namespace Vixly.Platform.Web.Features.Legal;

// =========================================================
// FILE: EmailCatalogueState.cs
//
// PURPOSE:
// What the email catalogue shows (owner, 2026-12-03).
//
// RESPONSIBILITIES:
// - Hold the emails with their review state, whether the reader may review, and a pending review waiting for the second factor
//
// IMPORTANT NOTES:
// - Immutable; a new state per change
// =========================================================
public sealed record EmailCatalogueState(IReadOnlyList<PlatformEmailCatalogueRow> Rows, bool CanReview, bool Loaded, string? DoneKey, EmailReviewDraft? Pending, Error? Error)
{
    public static EmailCatalogueState Initial { get; } = new(Array.Empty<PlatformEmailCatalogueRow>(), false, false, null, null, null);
}
