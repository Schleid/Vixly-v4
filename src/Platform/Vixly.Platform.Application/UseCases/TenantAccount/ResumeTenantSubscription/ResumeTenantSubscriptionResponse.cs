using Vixly.Shared.Kernel.Errors;

namespace Vixly.Platform.Application.UseCases.TenantAccount.ResumeTenantSubscription;

// =========================================================
// FILE: ResumeTenantSubscriptionResponse.cs
//
// PURPOSE:
// The result of: the company's Owner keeps the subscription after asking to cancel it at the end of the period (owner, 2026-12-03).
//
// RESPONSIBILITIES:
// - Carry the outcome
//
// IMPORTANT NOTES:
// - Failure carries a code, never text (L-1)
// =========================================================
public sealed class ResumeTenantSubscriptionResponse
{
    private ResumeTenantSubscriptionResponse()
    {
    }

    public bool Succeeded { get; private init; }

    public Error? Error { get; private init; }

    public static ResumeTenantSubscriptionResponse Success()
    {
        return new ResumeTenantSubscriptionResponse { Succeeded = true };
    }

    public static ResumeTenantSubscriptionResponse Failure(Error error)
    {
        ArgumentNullException.ThrowIfNull(error);

        return new ResumeTenantSubscriptionResponse { Error = error };
    }
}
