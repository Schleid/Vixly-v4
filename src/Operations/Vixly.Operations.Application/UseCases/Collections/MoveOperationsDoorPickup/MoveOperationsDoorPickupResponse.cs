using Vixly.Operations.Application.Collections;
using Vixly.Shared.Kernel.Errors;

namespace Vixly.Operations.Application.UseCases.Collections.MoveOperationsDoorPickup;

// =========================================================
// FILE: MoveOperationsDoorPickupResponse.cs
//
// PURPOSE:
// The result of: staff move a door pickup to another date of its area; the customer is emailed.
//
// RESPONSIBILITIES:
// - Carry the outcome
//
// IMPORTANT NOTES:
// - Failure carries a code, never text (L-1)
// =========================================================
public sealed class MoveOperationsDoorPickupResponse
{
    private MoveOperationsDoorPickupResponse()
    {
    }

    public bool Succeeded { get; private init; }

    public Error? Error { get; private init; }

    public static MoveOperationsDoorPickupResponse Success()
    {
        return new MoveOperationsDoorPickupResponse { Succeeded = true };
    }

    public static MoveOperationsDoorPickupResponse Failure(Error error)
    {
        ArgumentNullException.ThrowIfNull(error);

        return new MoveOperationsDoorPickupResponse { Error = error };
    }
}
