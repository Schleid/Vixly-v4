using Vixly.Shared.Kernel.Errors;

namespace Vixly.Operations.Application.UseCases.Account.RegisterMyOperationsPushToken;

// =========================================================
// FILE: RegisterMyOperationsPushTokenResponse.cs
//
// PURPOSE:
// The driver app gives its push token for the person signed in (driver and customer apps design 2026-12-10, section 13.3).
//
// RESPONSIBILITIES:
// - Report success, or the error code
//
// IMPORTANT NOTES:
// - Failure carries a code, never text (L-1)
// =========================================================
public sealed class RegisterMyOperationsPushTokenResponse
{
    private RegisterMyOperationsPushTokenResponse()
    {
    }

    public bool Succeeded { get; private init; }

    public Error? Error { get; private init; }

    public static RegisterMyOperationsPushTokenResponse Success() => new() { Succeeded = true };

    public static RegisterMyOperationsPushTokenResponse Failure(Error error) => new() { Error = error ?? throw new ArgumentNullException(nameof(error)) };
}
