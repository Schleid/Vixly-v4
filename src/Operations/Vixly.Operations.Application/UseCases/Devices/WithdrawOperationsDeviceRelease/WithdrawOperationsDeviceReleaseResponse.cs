using Vixly.Shared.Kernel.Errors;

namespace Vixly.Operations.Application.UseCases.Devices.WithdrawOperationsDeviceRelease;

// =========================================================
// FILE: WithdrawOperationsDeviceReleaseResponse.cs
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
public sealed class WithdrawOperationsDeviceReleaseResponse
{
    private WithdrawOperationsDeviceReleaseResponse()
    {
    }

    public bool Succeeded { get; private init; }

    public Error? Error { get; private init; }

    public static WithdrawOperationsDeviceReleaseResponse Success()
    {
        return new WithdrawOperationsDeviceReleaseResponse { Succeeded = true };
    }

    public static WithdrawOperationsDeviceReleaseResponse Failure(Error error)
    {
        ArgumentNullException.ThrowIfNull(error);

        return new WithdrawOperationsDeviceReleaseResponse { Error = error };
    }
}
