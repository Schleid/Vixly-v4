using Vixly.Shared.Kernel.Errors;

namespace Vixly.Platform.Application.UseCases.Legal.ReviewPlatformEmail;

// =========================================================
// FILE: ReviewPlatformEmailResponse.cs
//
// PURPOSE:
// The result of: marks one email's current wording as reviewed by the legal team (owner, 2026-12-03).
//
// RESPONSIBILITIES:
// - Carry the outcome
//
// IMPORTANT NOTES:
// - Failure carries a code, never text (L-1)
// =========================================================
public sealed class ReviewPlatformEmailResponse
{
    private ReviewPlatformEmailResponse()
    {
    }

    public bool Succeeded { get; private init; }

    public Error? Error { get; private init; }


    public static ReviewPlatformEmailResponse Success()
    {
        return new ReviewPlatformEmailResponse { Succeeded = true };
    }

    public static ReviewPlatformEmailResponse Failure(Error error)
    {
        ArgumentNullException.ThrowIfNull(error);

        return new ReviewPlatformEmailResponse { Error = error };
    }
}
