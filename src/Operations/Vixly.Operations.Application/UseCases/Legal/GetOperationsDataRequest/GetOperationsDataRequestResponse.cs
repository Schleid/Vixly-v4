using Vixly.Operations.Application.Legal;
using Vixly.Shared.Kernel.Errors;

namespace Vixly.Operations.Application.UseCases.Legal.GetOperationsDataRequest;

// =========================================================
// FILE: GetOperationsDataRequestResponse.cs
//
// PURPOSE:
// The result of: opens one data request with its record and what would stop anonymising (owner, 2026-12-03).
//
// RESPONSIBILITIES:
// - Carry the outcome
//
// IMPORTANT NOTES:
// - Failure carries a code, never text (L-1)
// =========================================================
public sealed class GetOperationsDataRequestResponse
{
    private GetOperationsDataRequestResponse()
    {
    }

    public bool Succeeded { get; private init; }

    public Error? Error { get; private init; }

    public OperationsDataRequestRow? Request { get; private init; }

    public IReadOnlyList<OperationsDataRequestLine> Lines { get; private init; } = Array.Empty<OperationsDataRequestLine>();

    public IReadOnlyList<Error> Blockers { get; private init; } = Array.Empty<Error>();

    public DateOnly Today { get; private init; }

    public bool CanHandle { get; private init; }

    public static GetOperationsDataRequestResponse Success(OperationsDataRequestRow request, IReadOnlyList<OperationsDataRequestLine> lines, IReadOnlyList<Error> blockers, DateOnly today, bool canHandle)
    {
        return new GetOperationsDataRequestResponse { Succeeded = true, Request = request, Lines = lines, Blockers = blockers, Today = today, CanHandle = canHandle };
    }

    public static GetOperationsDataRequestResponse Failure(Error error)
    {
        ArgumentNullException.ThrowIfNull(error);

        return new GetOperationsDataRequestResponse { Error = error };
    }
}
