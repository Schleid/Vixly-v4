using Vixly.Shared.Kernel.Errors;

namespace Vixly.Operations.Application.UseCases.Account.ForgetMyOperationsPushToken;

// =========================================================
// FILE: ForgetMyOperationsPushTokenResponse.cs
//
// PURPOSE:
// The driver app forgets its push token at sign-out or when it leaves the company (driver and customer apps design 2026-12-10, section 13.3).
//
// RESPONSIBILITIES:
// - Report success, or the error code
//
// IMPORTANT NOTES:
// - Failure carries a code, never text (L-1)
// =========================================================
public sealed class ForgetMyOperationsPushTokenResponse
{
    private ForgetMyOperationsPushTokenResponse()
    {
    }

    public bool Succeeded { get; private init; }

    public Error? Error { get; private init; }

    public static ForgetMyOperationsPushTokenResponse Success() => new() { Succeeded = true };

    public static ForgetMyOperationsPushTokenResponse Failure(Error error) => new() { Error = error ?? throw new ArgumentNullException(nameof(error)) };
}
