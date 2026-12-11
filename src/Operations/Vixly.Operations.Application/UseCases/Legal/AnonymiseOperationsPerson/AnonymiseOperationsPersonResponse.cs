using Vixly.Shared.Kernel.Errors;

namespace Vixly.Operations.Application.UseCases.Legal.AnonymiseOperationsPerson;

// =========================================================
// FILE: AnonymiseOperationsPersonResponse.cs
//
// PURPOSE:
// The result of: anonymises one customer at their request: names, email, phone and address replaced, traces removed, account closed (owner, 2026-12-03).
//
// RESPONSIBILITIES:
// - Carry the outcome
//
// IMPORTANT NOTES:
// - Failure carries a code, never text (L-1)
// =========================================================
public sealed class AnonymiseOperationsPersonResponse
{
    private AnonymiseOperationsPersonResponse()
    {
    }

    public bool Succeeded { get; private init; }

    public Error? Error { get; private init; }


    public static AnonymiseOperationsPersonResponse Success()
    {
        return new AnonymiseOperationsPersonResponse { Succeeded = true };
    }

    public static AnonymiseOperationsPersonResponse Failure(Error error)
    {
        ArgumentNullException.ThrowIfNull(error);

        return new AnonymiseOperationsPersonResponse { Error = error };
    }
}
