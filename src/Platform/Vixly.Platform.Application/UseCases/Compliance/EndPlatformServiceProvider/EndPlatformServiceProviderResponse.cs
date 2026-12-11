using Vixly.Shared.Kernel.Errors;

namespace Vixly.Platform.Application.UseCases.Compliance.EndPlatformServiceProvider;

// =========================================================
// FILE: EndPlatformServiceProviderResponse.cs
//
// PURPOSE:
// The result of: ends a service provider on a date; it stays in the register (owner, 2026-12-03).
//
// RESPONSIBILITIES:
// - Carry the outcome
//
// IMPORTANT NOTES:
// - Failure carries a code, never text (L-1)
// =========================================================
public sealed class EndPlatformServiceProviderResponse
{
    private EndPlatformServiceProviderResponse()
    {
    }

    public bool Succeeded { get; private init; }

    public Error? Error { get; private init; }


    public static EndPlatformServiceProviderResponse Success()
    {
        return new EndPlatformServiceProviderResponse { Succeeded = true };
    }

    public static EndPlatformServiceProviderResponse Failure(Error error)
    {
        ArgumentNullException.ThrowIfNull(error);

        return new EndPlatformServiceProviderResponse { Error = error };
    }
}
