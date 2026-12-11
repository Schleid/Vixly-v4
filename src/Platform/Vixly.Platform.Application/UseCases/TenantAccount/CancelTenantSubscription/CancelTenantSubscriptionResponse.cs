using Vixly.Shared.Kernel.Errors;

namespace Vixly.Platform.Application.UseCases.TenantAccount.CancelTenantSubscription;

// =========================================================
// FILE: CancelTenantSubscriptionResponse.cs
//
// PURPOSE:
// The result of: the company's Owner cancels its subscription by itself: at the end of the period, or at once for a trial or an unpaid start (owner, 2026-12-03: Terms 9.1).
//
// RESPONSIBILITIES:
// - Carry the outcome
//
// IMPORTANT NOTES:
// - Failure carries a code, never text (L-1)
// =========================================================
public sealed class CancelTenantSubscriptionResponse
{
    private CancelTenantSubscriptionResponse()
    {
    }

    public bool Succeeded { get; private init; }

    public Error? Error { get; private init; }

    public bool EndedNow { get; private init; }

    public DateTimeOffset? EndsUtc { get; private init; }

    public static CancelTenantSubscriptionResponse Success(bool endedNow, DateTimeOffset? endsUtc)
    {
        return new CancelTenantSubscriptionResponse { Succeeded = true, EndedNow = endedNow, EndsUtc = endsUtc };
    }

    public static CancelTenantSubscriptionResponse Failure(Error error)
    {
        ArgumentNullException.ThrowIfNull(error);

        return new CancelTenantSubscriptionResponse { Error = error };
    }
}
