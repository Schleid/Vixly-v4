using Vixly.Operations.Application.Collections;
using Vixly.Operations.Domain.Collections;
using Vixly.Shared.Kernel.Errors;

namespace Vixly.Operations.Application.UseCases.Collections.GetOperationsCollectionArea;

// =========================================================
// FILE: GetOperationsCollectionAreaResponse.cs
//
// PURPOSE:
// The result of: open a pickup area to edit, or a blank one to create.
//
// RESPONSIBILITIES:
// - Carry the outcome
//
// IMPORTANT NOTES:
// - Failure carries a code, never text (L-1)
// =========================================================
public sealed class GetOperationsCollectionAreaResponse
{
    private GetOperationsCollectionAreaResponse()
    {
    }

    public bool Succeeded { get; private init; }

    public Error? Error { get; private init; }

    public OperationsCollectionAreaView? Area { get; private init; }

    public IReadOnlyList<OperationsWarehouseChoice> Warehouses { get; private init; } = Array.Empty<OperationsWarehouseChoice>();

    public bool CanEdit { get; private init; }

    public static GetOperationsCollectionAreaResponse Success(OperationsCollectionAreaView? area, IReadOnlyList<OperationsWarehouseChoice> warehouses, bool canEdit)
    {
        return new GetOperationsCollectionAreaResponse { Succeeded = true, Area = area, Warehouses = warehouses, CanEdit = canEdit };
    }

    public static GetOperationsCollectionAreaResponse Failure(Error error)
    {
        ArgumentNullException.ThrowIfNull(error);

        return new GetOperationsCollectionAreaResponse { Error = error };
    }
}
