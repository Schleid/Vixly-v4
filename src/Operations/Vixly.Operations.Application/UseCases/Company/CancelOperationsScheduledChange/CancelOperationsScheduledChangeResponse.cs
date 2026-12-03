using Vixly.Shared.Kernel.Errors;

namespace Vixly.Operations.Application.UseCases.Company.CancelOperationsScheduledChange;

// =========================================================
// FILE: CancelOperationsScheduledChangeResponse.cs
//
// PURPOSE:
// The outcome of the request.
//
// RESPONSIBILITIES:
// - Report success or the refusal
//
// IMPORTANT NOTES:
// - Never thrown: an expected refusal is an Error
// =========================================================
public sealed class CancelOperationsScheduledChangeResponse
{
    private CancelOperationsScheduledChangeResponse()
    {
    }

    public bool Succeeded { get; private init; }

    public Error? Error { get; private init; }

    public static CancelOperationsScheduledChangeResponse Success()
    {
        return new CancelOperationsScheduledChangeResponse { Succeeded = true };
    }

    public static CancelOperationsScheduledChangeResponse Failure(Error error)
    {
        ArgumentNullException.ThrowIfNull(error);

        return new CancelOperationsScheduledChangeResponse { Error = error };
    }
}
