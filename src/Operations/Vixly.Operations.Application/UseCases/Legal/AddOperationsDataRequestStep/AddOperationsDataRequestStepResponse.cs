using Vixly.Shared.Kernel.Errors;

namespace Vixly.Operations.Application.UseCases.Legal.AddOperationsDataRequestStep;

// =========================================================
// FILE: AddOperationsDataRequestStepResponse.cs
//
// PURPOSE:
// The result of: adds a note to a data request, or marks it answered, closed or reopened (owner, 2026-12-03).
//
// RESPONSIBILITIES:
// - Carry the outcome
//
// IMPORTANT NOTES:
// - Failure carries a code, never text (L-1)
// =========================================================
public sealed class AddOperationsDataRequestStepResponse
{
    private AddOperationsDataRequestStepResponse()
    {
    }

    public bool Succeeded { get; private init; }

    public Error? Error { get; private init; }


    public static AddOperationsDataRequestStepResponse Success()
    {
        return new AddOperationsDataRequestStepResponse { Succeeded = true };
    }

    public static AddOperationsDataRequestStepResponse Failure(Error error)
    {
        ArgumentNullException.ThrowIfNull(error);

        return new AddOperationsDataRequestStepResponse { Error = error };
    }
}
