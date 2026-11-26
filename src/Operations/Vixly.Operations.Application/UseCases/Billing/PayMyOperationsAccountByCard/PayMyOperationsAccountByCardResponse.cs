using Vixly.Shared.Kernel.Errors;

namespace Vixly.Operations.Application.UseCases.Billing.PayMyOperationsAccountByCard;

// =========================================================
// FILE: PayMyOperationsAccountByCardResponse.cs
//
// PURPOSE:
// The customer pays its credit account by card on the portal (credit accounts, owner, 2026-11-11, section 6).
//
// RESPONSIBILITIES:
// - Report success with its values, or the error code
//
// IMPORTANT NOTES:
// - Failure carries a code, never text (L-1)
// =========================================================
public sealed class PayMyOperationsAccountByCardResponse
{
    private PayMyOperationsAccountByCardResponse()
    {
    }

    public bool Succeeded { get; private init; }

    public Error? Error { get; private init; }

    public Guid ChargeId { get; private init; }

    public static PayMyOperationsAccountByCardResponse Success(Guid chargeId)
    {
        return new PayMyOperationsAccountByCardResponse { Succeeded = true, ChargeId = chargeId };
    }

    public static PayMyOperationsAccountByCardResponse Failure(Error error)
    {
        ArgumentNullException.ThrowIfNull(error);

        return new PayMyOperationsAccountByCardResponse { Error = error };
    }
}
