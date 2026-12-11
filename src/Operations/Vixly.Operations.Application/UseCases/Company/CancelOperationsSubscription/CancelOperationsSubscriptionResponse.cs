using Vixly.Shared.Kernel.Errors;

namespace Vixly.Operations.Application.UseCases.Company.CancelOperationsSubscription;

// =========================================================
// FILE: CancelOperationsSubscriptionResponse.cs
//
// PURPOSE:
// The result of: the company's Owner cancels the subscription by itself: it ends at the end of the period, or at once during a trial (owner, 2026-12-03: Terms 9.1).
//
// RESPONSIBILITIES:
// - Carry the outcome
//
// IMPORTANT NOTES:
// - Failure carries a code, never text (L-1)
// =========================================================
public sealed class CancelOperationsSubscriptionResponse
{
    private CancelOperationsSubscriptionResponse()
    {
    }

    public bool Succeeded { get; private init; }

    public Error? Error { get; private init; }

    public bool EndedNow { get; private init; }

    public DateTimeOffset? EndsUtc { get; private init; }

    public static CancelOperationsSubscriptionResponse Success(bool endedNow, DateTimeOffset? endsUtc)
    {
        return new CancelOperationsSubscriptionResponse { Succeeded = true, EndedNow = endedNow, EndsUtc = endsUtc };
    }

    public static CancelOperationsSubscriptionResponse Failure(Error error)
    {
        ArgumentNullException.ThrowIfNull(error);

        return new CancelOperationsSubscriptionResponse { Error = error };
    }
}
