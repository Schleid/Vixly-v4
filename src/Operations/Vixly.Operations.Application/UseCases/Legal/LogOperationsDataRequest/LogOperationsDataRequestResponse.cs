using Vixly.Shared.Kernel.Errors;

namespace Vixly.Operations.Application.UseCases.Legal.LogOperationsDataRequest;

// =========================================================
// FILE: LogOperationsDataRequestResponse.cs
//
// PURPOSE:
// The result of: logs a customer's request about their data, with its deadline (owner, 2026-12-03).
//
// RESPONSIBILITIES:
// - Carry the outcome
//
// IMPORTANT NOTES:
// - Failure carries a code, never text (L-1)
// =========================================================
public sealed class LogOperationsDataRequestResponse
{
    private LogOperationsDataRequestResponse()
    {
    }

    public bool Succeeded { get; private init; }

    public Error? Error { get; private init; }

    public Guid RequestId { get; private init; }

    public static LogOperationsDataRequestResponse Success(Guid requestId)
    {
        return new LogOperationsDataRequestResponse { Succeeded = true, RequestId = requestId };
    }

    public static LogOperationsDataRequestResponse Failure(Error error)
    {
        ArgumentNullException.ThrowIfNull(error);

        return new LogOperationsDataRequestResponse { Error = error };
    }
}
