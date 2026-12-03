using Vixly.Shared.Kernel.Errors;

namespace Vixly.Platform.Application.UseCases.TenantAccount.CancelTenantScheduledChange;

// =========================================================
// FILE: CancelTenantScheduledChangeResponse.cs
//
// PURPOSE:
// The outcome of cancelling the scheduled change.
//
// RESPONSIBILITIES:
// - Report success or the refusal
//
// IMPORTANT NOTES:
// - Never thrown: an expected refusal is an Error
// =========================================================
public sealed class CancelTenantScheduledChangeResponse
{
    private CancelTenantScheduledChangeResponse()
    {
    }

    public bool Succeeded { get; private init; }

    public Error? Error { get; private init; }

    public static CancelTenantScheduledChangeResponse Success()
    {
        return new CancelTenantScheduledChangeResponse { Succeeded = true };
    }

    public static CancelTenantScheduledChangeResponse Failure(Error error)
    {
        ArgumentNullException.ThrowIfNull(error);

        return new CancelTenantScheduledChangeResponse { Error = error };
    }
}
