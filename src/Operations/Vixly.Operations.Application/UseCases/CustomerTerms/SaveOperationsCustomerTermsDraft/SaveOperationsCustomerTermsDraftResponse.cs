using Vixly.Shared.Kernel.Errors;

namespace Vixly.Operations.Application.UseCases.CustomerTerms.SaveOperationsCustomerTermsDraft;

// =========================================================
// FILE: SaveOperationsCustomerTermsDraftResponse.cs
//
// PURPOSE:
// The saved draft (owner, 2026-11-25).
//
// RESPONSIBILITIES:
// - Carry the outcome of the use case
//
// IMPORTANT NOTES:
// - A failure carries an Error, never text
// =========================================================
public sealed class SaveOperationsCustomerTermsDraftResponse
{
    private SaveOperationsCustomerTermsDraftResponse()
    {
    }

    public bool Succeeded { get; private init; }

    public Error? Error { get; private init; }

    public static SaveOperationsCustomerTermsDraftResponse Success() => new() { Succeeded = true };

    public static SaveOperationsCustomerTermsDraftResponse Failure(Error error)
    {
        ArgumentNullException.ThrowIfNull(error);
        return new SaveOperationsCustomerTermsDraftResponse { Error = error };
    }
}
