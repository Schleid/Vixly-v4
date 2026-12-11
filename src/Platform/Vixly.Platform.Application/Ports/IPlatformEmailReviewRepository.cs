using Vixly.Platform.Domain.Legal;

namespace Vixly.Platform.Application.Ports;

// =========================================================
// FILE: IPlatformEmailReviewRepository.cs
//
// PURPOSE:
// Write side of email reviews (owner, 2026-12-03).
//
// RESPONSIBILITIES:
// - Add a review; saved with the unit of work
//
// IMPORTANT NOTES:
// - Reviews are never changed or removed
// =========================================================
public interface IPlatformEmailReviewRepository
{
    void Add(PlatformEmailReview review);
}
