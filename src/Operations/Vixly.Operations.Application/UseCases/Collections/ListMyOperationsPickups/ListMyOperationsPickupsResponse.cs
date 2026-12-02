using Vixly.Operations.Application.Collections;
using Vixly.Shared.Kernel.Errors;

namespace Vixly.Operations.Application.UseCases.Collections.ListMyOperationsPickups;

// =========================================================
// FILE: ListMyOperationsPickupsResponse.cs
//
// PURPOSE:
// The result of: the customer’s door pickups, newest first.
//
// RESPONSIBILITIES:
// - Carry the outcome
//
// IMPORTANT NOTES:
// - Failure carries a code, never text (L-1)
// =========================================================
public sealed class ListMyOperationsPickupsResponse
{
    private ListMyOperationsPickupsResponse()
    {
    }

    public bool Succeeded { get; private init; }

    public Error? Error { get; private init; }

    public IReadOnlyList<OperationsCollectionRow> Pickups { get; private init; } = Array.Empty<OperationsCollectionRow>();

    public bool Offered { get; private init; }

    public static ListMyOperationsPickupsResponse Success(IReadOnlyList<OperationsCollectionRow> pickups, bool offered)
    {
        return new ListMyOperationsPickupsResponse { Succeeded = true, Pickups = pickups, Offered = offered };
    }

    public static ListMyOperationsPickupsResponse Failure(Error error)
    {
        ArgumentNullException.ThrowIfNull(error);

        return new ListMyOperationsPickupsResponse { Error = error };
    }
}
