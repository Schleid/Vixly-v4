using Vixly.Operations.Application.Collections;
using Vixly.Operations.Domain.Collections;
using Vixly.Shared.Kernel.Errors;

namespace Vixly.Operations.Application.UseCases.Collections.SaveOperationsCollectionArea;

// =========================================================
// FILE: SaveOperationsCollectionAreaResponse.cs
//
// PURPOSE:
// The result of: create or change a pickup area.
//
// RESPONSIBILITIES:
// - Carry the outcome
//
// IMPORTANT NOTES:
// - Failure carries a code, never text (L-1)
// =========================================================
public sealed class SaveOperationsCollectionAreaResponse
{
    private SaveOperationsCollectionAreaResponse()
    {
    }

    public bool Succeeded { get; private init; }

    public Error? Error { get; private init; }

    public Guid AreaId { get; private init; }

    public static SaveOperationsCollectionAreaResponse Success(Guid areaId)
    {
        return new SaveOperationsCollectionAreaResponse { Succeeded = true, AreaId = areaId };
    }

    public static SaveOperationsCollectionAreaResponse Failure(Error error)
    {
        ArgumentNullException.ThrowIfNull(error);

        return new SaveOperationsCollectionAreaResponse { Error = error };
    }
}
