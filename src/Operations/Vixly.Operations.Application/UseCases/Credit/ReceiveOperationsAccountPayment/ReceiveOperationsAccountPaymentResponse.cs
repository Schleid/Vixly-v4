using Vixly.Shared.Kernel.Errors;

namespace Vixly.Operations.Application.UseCases.Credit.ReceiveOperationsAccountPayment;

// =========================================================
// FILE: ReceiveOperationsAccountPaymentResponse.cs
//
// PURPOSE:
// Receive a payment on a customer's credit account (credit accounts, owner, 2026-11-11, section 4).
//
// RESPONSIBILITIES:
// - Report success with its values, or the error code
//
// IMPORTANT NOTES:
// - Failure carries a code, never text (L-1)
// =========================================================
public sealed class ReceiveOperationsAccountPaymentResponse
{
    private ReceiveOperationsAccountPaymentResponse()
    {
    }

    public bool Succeeded { get; private init; }

    public Error? Error { get; private init; }

    public Guid AccountPaymentId { get; private init; }

    public static ReceiveOperationsAccountPaymentResponse Success(Guid accountPaymentId)
    {
        return new ReceiveOperationsAccountPaymentResponse { Succeeded = true, AccountPaymentId = accountPaymentId };
    }

    public static ReceiveOperationsAccountPaymentResponse Failure(Error error)
    {
        ArgumentNullException.ThrowIfNull(error);

        return new ReceiveOperationsAccountPaymentResponse { Error = error };
    }
}
