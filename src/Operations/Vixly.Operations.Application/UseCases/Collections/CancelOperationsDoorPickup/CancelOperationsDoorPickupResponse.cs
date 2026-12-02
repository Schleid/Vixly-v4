using Vixly.Operations.Application.Collections;
using Vixly.Shared.Kernel.Errors;

namespace Vixly.Operations.Application.UseCases.Collections.CancelOperationsDoorPickup;

// =========================================================
// FILE: CancelOperationsDoorPickupResponse.cs
//
// PURPOSE:
// The result of: staff cancel a door pickup with a reason; the customer is emailed.
//
// RESPONSIBILITIES:
// - Carry the outcome
//
// IMPORTANT NOTES:
// - Failure carries a code, never text (L-1)
// =========================================================
public sealed class CancelOperationsDoorPickupResponse
{
    private CancelOperationsDoorPickupResponse()
    {
    }

    public bool Succeeded { get; private init; }

    public Error? Error { get; private init; }

    public static CancelOperationsDoorPickupResponse Success()
    {
        return new CancelOperationsDoorPickupResponse { Succeeded = true };
    }

    public static CancelOperationsDoorPickupResponse Failure(Error error)
    {
        ArgumentNullException.ThrowIfNull(error);

        return new CancelOperationsDoorPickupResponse { Error = error };
    }
}
