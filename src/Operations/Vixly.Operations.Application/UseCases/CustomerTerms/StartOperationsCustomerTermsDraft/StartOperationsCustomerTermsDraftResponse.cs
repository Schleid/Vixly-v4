using Vixly.Shared.Kernel.Errors;

namespace Vixly.Operations.Application.UseCases.CustomerTerms.StartOperationsCustomerTermsDraft;

// =========================================================
// FILE: StartOperationsCustomerTermsDraftResponse.cs
//
// PURPOSE:
// The new draft (owner, 2026-11-25).
//
// RESPONSIBILITIES:
// - Carry the outcome of the use case
//
// IMPORTANT NOTES:
// - A failure carries an Error, never text
// =========================================================
public sealed class StartOperationsCustomerTermsDraftResponse
{
    private StartOperationsCustomerTermsDraftResponse()
    {
    }

    public bool Succeeded { get; private init; }

    public Error? Error { get; private init; }

    public Guid DocumentId { get; private init; }

    public static StartOperationsCustomerTermsDraftResponse Success(Guid documentId) => new() { Succeeded = true, DocumentId = documentId };

    public static StartOperationsCustomerTermsDraftResponse Failure(Error error)
    {
        ArgumentNullException.ThrowIfNull(error);
        return new StartOperationsCustomerTermsDraftResponse { Error = error };
    }
}
