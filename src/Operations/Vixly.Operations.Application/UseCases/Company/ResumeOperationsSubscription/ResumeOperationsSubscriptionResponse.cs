using Vixly.Shared.Kernel.Errors;

namespace Vixly.Operations.Application.UseCases.Company.ResumeOperationsSubscription;

// =========================================================
// FILE: ResumeOperationsSubscriptionResponse.cs
//
// PURPOSE:
// The result of: the company's Owner keeps the subscription after asking to cancel it (owner, 2026-12-03).
//
// RESPONSIBILITIES:
// - Carry the outcome
//
// IMPORTANT NOTES:
// - Failure carries a code, never text (L-1)
// =========================================================
public sealed class ResumeOperationsSubscriptionResponse
{
    private ResumeOperationsSubscriptionResponse()
    {
    }

    public bool Succeeded { get; private init; }

    public Error? Error { get; private init; }

    public static ResumeOperationsSubscriptionResponse Success()
    {
        return new ResumeOperationsSubscriptionResponse { Succeeded = true };
    }

    public static ResumeOperationsSubscriptionResponse Failure(Error error)
    {
        ArgumentNullException.ThrowIfNull(error);

        return new ResumeOperationsSubscriptionResponse { Error = error };
    }
}
