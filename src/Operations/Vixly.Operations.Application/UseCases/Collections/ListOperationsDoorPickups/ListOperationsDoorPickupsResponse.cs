using Vixly.Operations.Application.Collections;
using Vixly.Shared.Kernel.Errors;

namespace Vixly.Operations.Application.UseCases.Collections.ListOperationsDoorPickups;

// =========================================================
// FILE: ListOperationsDoorPickupsResponse.cs
//
// PURPOSE:
// The result of: the pickup desk: door pickups by date and area.
//
// RESPONSIBILITIES:
// - Carry the outcome
//
// IMPORTANT NOTES:
// - Failure carries a code, never text (L-1)
// =========================================================
public sealed class ListOperationsDoorPickupsResponse
{
    private ListOperationsDoorPickupsResponse()
    {
    }

    public bool Succeeded { get; private init; }

    public Error? Error { get; private init; }

    public IReadOnlyList<OperationsCollectionRow> Pickups { get; private init; } = Array.Empty<OperationsCollectionRow>();

    public IReadOnlyList<OperationsCollectionAreaView> Areas { get; private init; } = Array.Empty<OperationsCollectionAreaView>();

    public DateOnly From { get; private init; }

    public DateOnly To { get; private init; }

    public string Show { get; private init; } = ListOperationsDoorPickupsUseCase.All;

    public static ListOperationsDoorPickupsResponse Success(IReadOnlyList<OperationsCollectionRow> pickups, IReadOnlyList<OperationsCollectionAreaView> areas, DateOnly from, DateOnly to,
        string show = ListOperationsDoorPickupsUseCase.All)
    {
        return new ListOperationsDoorPickupsResponse { Succeeded = true, Pickups = pickups, Areas = areas, From = from, To = to, Show = show };
    }

    public static ListOperationsDoorPickupsResponse Failure(Error error)
    {
        ArgumentNullException.ThrowIfNull(error);

        return new ListOperationsDoorPickupsResponse { Error = error };
    }
}
