using Vixly.Shared.Kernel.Errors;

namespace Vixly.Platform.Application.UseCases.Compliance.LogPlatformDataRequest;

// =========================================================
// FILE: LogPlatformDataRequestResponse.cs
//
// PURPOSE:
// The result of: logs a data request that reached TechCrafters, with its deadline (owner, 2026-12-03).
//
// RESPONSIBILITIES:
// - Carry the outcome
//
// IMPORTANT NOTES:
// - Failure carries a code, never text (L-1)
// =========================================================
public sealed class LogPlatformDataRequestResponse
{
    private LogPlatformDataRequestResponse()
    {
    }

    public bool Succeeded { get; private init; }

    public Error? Error { get; private init; }

    public Guid RequestId { get; private init; }

    public static LogPlatformDataRequestResponse Success(Guid requestId)
    {
        return new LogPlatformDataRequestResponse { Succeeded = true, RequestId = requestId };
    }

    public static LogPlatformDataRequestResponse Failure(Error error)
    {
        ArgumentNullException.ThrowIfNull(error);

        return new LogPlatformDataRequestResponse { Error = error };
    }
}
