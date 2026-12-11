using Vixly.Operations.Application.Collections;
using Vixly.Shared.Kernel.Errors;

namespace Vixly.Operations.Application.UseCases.Collections.CancelMyOperationsPickup;

// =========================================================
// FILE: CancelMyOperationsPickupResponse.cs
//
// PURPOSE:
// The result of: the customer cancels one of their door pickups before its cut-off.
//
// RESPONSIBILITIES:
// - Carry the outcome
//
// IMPORTANT NOTES:
// - Failure carries a code, never text (L-1)
// =========================================================
public sealed class CancelMyOperationsPickupResponse
{
    private CancelMyOperationsPickupResponse()
    {
    }

    public bool Succeeded { get; private init; }

    public Error? Error { get; private init; }

    public static CancelMyOperationsPickupResponse Success()
    {
        return new CancelMyOperationsPickupResponse { Succeeded = true };
    }

    public static CancelMyOperationsPickupResponse Failure(Error error)
    {
        ArgumentNullException.ThrowIfNull(error);

        return new CancelMyOperationsPickupResponse { Error = error };
    }
}
