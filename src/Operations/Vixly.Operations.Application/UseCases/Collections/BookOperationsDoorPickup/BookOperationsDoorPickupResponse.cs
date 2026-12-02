using Vixly.Operations.Application.Collections;
using Vixly.Shared.Kernel.Errors;

namespace Vixly.Operations.Application.UseCases.Collections.BookOperationsDoorPickup;

// =========================================================
// FILE: BookOperationsDoorPickupResponse.cs
//
// PURPOSE:
// The result of: staff book a door pickup for a customer.
//
// RESPONSIBILITIES:
// - Carry the outcome
//
// IMPORTANT NOTES:
// - Failure carries a code, never text (L-1)
// =========================================================
public sealed class BookOperationsDoorPickupResponse
{
    private BookOperationsDoorPickupResponse()
    {
    }

    public bool Succeeded { get; private init; }

    public Error? Error { get; private init; }

    public Guid RequestId { get; private init; }

    public string Number { get; private init; } = string.Empty;

    public static BookOperationsDoorPickupResponse Success(Guid requestId, string number)
    {
        return new BookOperationsDoorPickupResponse { Succeeded = true, RequestId = requestId, Number = number };
    }

    public static BookOperationsDoorPickupResponse Failure(Error error)
    {
        ArgumentNullException.ThrowIfNull(error);

        return new BookOperationsDoorPickupResponse { Error = error };
    }
}
