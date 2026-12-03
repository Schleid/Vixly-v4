using Vixly.Operations.Application.Collections;
using Vixly.Operations.Domain.Collections;
using Vixly.Shared.Kernel.Errors;

namespace Vixly.Operations.Application.UseCases.Collections.ChangeOperationsCollectionAreaDate;

// =========================================================
// FILE: ChangeOperationsCollectionAreaDateResponse.cs
//
// PURPOSE:
// The result of: add an extra or a blocked date to a pickup area, or take one off.
//
// RESPONSIBILITIES:
// - Carry the outcome
//
// IMPORTANT NOTES:
// - Failure carries a code, never text (L-1)
// =========================================================
public sealed class ChangeOperationsCollectionAreaDateResponse
{
    private ChangeOperationsCollectionAreaDateResponse()
    {
    }

    public bool Succeeded { get; private init; }

    public Error? Error { get; private init; }

    public static ChangeOperationsCollectionAreaDateResponse Success()
    {
        return new ChangeOperationsCollectionAreaDateResponse { Succeeded = true };
    }

    public static ChangeOperationsCollectionAreaDateResponse Failure(Error error)
    {
        ArgumentNullException.ThrowIfNull(error);

        return new ChangeOperationsCollectionAreaDateResponse { Error = error };
    }
}
