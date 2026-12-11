using Vixly.Operations.Application.Collections;
using Vixly.Shared.Kernel.Errors;

namespace Vixly.Operations.Application.UseCases.Collections.BookMyOperationsPickup;

// =========================================================
// FILE: BookMyOperationsPickupResponse.cs
//
// PURPOSE:
// The result of: the customer books a door pickup for one of their shipments.
//
// RESPONSIBILITIES:
// - Carry the outcome
//
// IMPORTANT NOTES:
// - Failure carries a code, never text (L-1)
// =========================================================
public sealed class BookMyOperationsPickupResponse
{
    private BookMyOperationsPickupResponse()
    {
    }

    public bool Succeeded { get; private init; }

    public Error? Error { get; private init; }

    public Guid RequestId { get; private init; }

    public string Number { get; private init; } = string.Empty;

    public static BookMyOperationsPickupResponse Success(Guid requestId, string number)
    {
        return new BookMyOperationsPickupResponse { Succeeded = true, RequestId = requestId, Number = number };
    }

    public static BookMyOperationsPickupResponse Failure(Error error)
    {
        ArgumentNullException.ThrowIfNull(error);

        return new BookMyOperationsPickupResponse { Error = error };
    }
}
