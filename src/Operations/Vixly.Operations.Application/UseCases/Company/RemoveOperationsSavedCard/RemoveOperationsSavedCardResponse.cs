using Vixly.Shared.Kernel.Errors;

namespace Vixly.Operations.Application.UseCases.Company.RemoveOperationsSavedCard;

// =========================================================
// FILE: RemoveOperationsSavedCardResponse.cs
//
// PURPOSE:
// The result of: the company's Owner removes a card it saved (owner, 2026-12-03).
//
// RESPONSIBILITIES:
// - Carry the outcome
//
// IMPORTANT NOTES:
// - Failure carries a code, never text (L-1)
// =========================================================
public sealed class RemoveOperationsSavedCardResponse
{
    private RemoveOperationsSavedCardResponse()
    {
    }

    public bool Succeeded { get; private init; }

    public Error? Error { get; private init; }

    public static RemoveOperationsSavedCardResponse Success()
    {
        return new RemoveOperationsSavedCardResponse { Succeeded = true };
    }

    public static RemoveOperationsSavedCardResponse Failure(Error error)
    {
        ArgumentNullException.ThrowIfNull(error);

        return new RemoveOperationsSavedCardResponse { Error = error };
    }
}
