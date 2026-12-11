using Vixly.Platform.Application.Ports;
using Vixly.Platform.Application.Queries;
using Vixly.Platform.Application.Security;
using Vixly.Platform.Domain.Legal;
using Vixly.Shared.Kernel.Domain;

namespace Vixly.Platform.Application.UseCases.Legal.ReviewPlatformEmail;

// =========================================================
// FILE: ReviewPlatformEmailUseCase.cs
//
// PURPOSE:
// Marks one email's current wording as reviewed by the legal team (owner, 2026-12-03).
//
// RESPONSIBILITIES:
// - Check the permission first (gate), then run the rule
// - Return a response; never throw for an expected refusal
//
// IMPORTANT NOTES:
// - Needs the second factor; a review is added, never changed
// =========================================================
public sealed class ReviewPlatformEmailUseCase
{
    private readonly PlatformLegalAdministration _legal;

    private readonly IPlatformEmailCatalogue _catalogue;

    private readonly IPlatformEmailReviewRepository _reviews;

    public ReviewPlatformEmailUseCase(PlatformLegalAdministration legal, IPlatformEmailCatalogue catalogue, IPlatformEmailReviewRepository reviews)
    {
        _legal = legal ?? throw new ArgumentNullException(nameof(legal));
        _catalogue = catalogue ?? throw new ArgumentNullException(nameof(catalogue));
        _reviews = reviews ?? throw new ArgumentNullException(nameof(reviews));
    }

    public async Task<ReviewPlatformEmailResponse> ExecuteAsync(
        PlatformAuthorizationContext context,
        ReviewPlatformEmailRequest request,
        CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(context);
        ArgumentNullException.ThrowIfNull(request);

        if (await _legal.AuthorizeAsync(context, PlatformPermissions.ComplianceManage, requireStepUp: true, cancellationToken) is { } refused)
        {
            return ReviewPlatformEmailResponse.Failure(refused);
        }

        if (_catalogue.Find(request.App, request.Key) is not { } email)
        {
            return ReviewPlatformEmailResponse.Failure(PlatformLegalErrors.EmailUnknown);
        }

        if (!string.Equals(email.Fingerprint, request.Fingerprint?.Trim(), StringComparison.OrdinalIgnoreCase))
        {
            return ReviewPlatformEmailResponse.Failure(PlatformLegalErrors.EmailChanged);
        }

        PlatformEmailReview review;

        try
        {
            review = PlatformEmailReview.Record(email.App, email.Key, email.Fingerprint, request.Note, context.PlatformUserId, _legal.UtcNow);
        }
        catch (DomainException exception)
        {
            return ReviewPlatformEmailResponse.Failure(exception.Error);
        }

        _reviews.Add(review);
        _legal.Audit(context.PlatformUserId, "platform.compliance.email_reviewed", PlatformPermissions.ComplianceManage, nameof(PlatformEmailReview), review.Id,
            new { app = email.App, key = email.Key, fingerprint = email.Fingerprint }, review.Note);

        return await _legal.SaveAsync(cancellationToken)
            ? ReviewPlatformEmailResponse.Success()
            : ReviewPlatformEmailResponse.Failure(PlatformCommonErrors.ConcurrencyConflict);
    }
}
