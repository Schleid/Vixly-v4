using Vixly.Platform.Application.Ports;
using Vixly.Platform.Domain.Legal;

namespace Vixly.Platform.Infrastructure.Persistence.Repositories;

// =========================================================
// FILE: PlatformEmailReviewRepository.cs
//
// PURPOSE:
// Adds the legal team's email reviews (owner, 2026-12-03).
//
// RESPONSIBILITIES:
// - Track a new review; the unit of work saves it
//
// IMPORTANT NOTES:
// - Reviews are never changed or removed
// =========================================================
internal sealed class PlatformEmailReviewRepository : IPlatformEmailReviewRepository
{
    private readonly PlatformDbContext _context;

    public PlatformEmailReviewRepository(PlatformDbContext context)
    {
        _context = context ?? throw new ArgumentNullException(nameof(context));
    }

    public void Add(PlatformEmailReview review)
    {
        ArgumentNullException.ThrowIfNull(review);
        _context.EmailReviews.Add(review);
    }
}
