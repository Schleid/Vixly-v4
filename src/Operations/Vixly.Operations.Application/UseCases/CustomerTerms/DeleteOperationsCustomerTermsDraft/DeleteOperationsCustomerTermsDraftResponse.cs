using Vixly.Shared.Kernel.Errors;

namespace Vixly.Operations.Application.UseCases.CustomerTerms.DeleteOperationsCustomerTermsDraft;

// =========================================================
// FILE: DeleteOperationsCustomerTermsDraftResponse.cs
//
// PURPOSE:
// The draft is gone (owner, 2026-11-25).
//
// RESPONSIBILITIES:
// - Carry the outcome of the use case
//
// IMPORTANT NOTES:
// - A failure carries an Error, never text
// =========================================================
public sealed class DeleteOperationsCustomerTermsDraftResponse
{
    private DeleteOperationsCustomerTermsDraftResponse()
    {
    }

    public bool Succeeded { get; private init; }

    public Error? Error { get; private init; }

    public static DeleteOperationsCustomerTermsDraftResponse Success() => new() { Succeeded = true };

    public static DeleteOperationsCustomerTermsDraftResponse Failure(Error error)
    {
        ArgumentNullException.ThrowIfNull(error);
        return new DeleteOperationsCustomerTermsDraftResponse { Error = error };
    }
}
