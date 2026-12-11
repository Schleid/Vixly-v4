using Vixly.Shared.Kernel.Errors;

namespace Vixly.Platform.Application.UseCases.Subscriptions.MovePlatformSubscriptionToNewestVersion;

// =========================================================
// FILE: MovePlatformSubscriptionToNewestVersionResponse.cs
//
// PURPOSE:
// Gives a company its plan's newest version's modules and limits now, before renewal; the price stays the period's (owner, 2026-12-10).
//
// RESPONSIBILITIES:
// - Report success, or the error code
//
// IMPORTANT NOTES:
// - Failure carries a code, never text (L-1)
// =========================================================
public sealed class MovePlatformSubscriptionToNewestVersionResponse
{
    private MovePlatformSubscriptionToNewestVersionResponse()
    {
    }

    public bool Succeeded { get; private init; }

    public Error? Error { get; private init; }

    public static MovePlatformSubscriptionToNewestVersionResponse Success()
    {
        return new MovePlatformSubscriptionToNewestVersionResponse { Succeeded = true };
    }

    public static MovePlatformSubscriptionToNewestVersionResponse Failure(Error error)
    {
        ArgumentNullException.ThrowIfNull(error);

        return new MovePlatformSubscriptionToNewestVersionResponse { Error = error };
    }
}
