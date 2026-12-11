using Vixly.Shared.Kernel.Errors;

namespace Vixly.Platform.Application.UseCases.Compliance.DescribePlatformServiceProvider;

// =========================================================
// FILE: DescribePlatformServiceProviderResponse.cs
//
// PURPOSE:
// The result of: corrects a service provider's description in the register (owner, 2026-12-03).
//
// RESPONSIBILITIES:
// - Carry the outcome
//
// IMPORTANT NOTES:
// - Failure carries a code, never text (L-1)
// =========================================================
public sealed class DescribePlatformServiceProviderResponse
{
    private DescribePlatformServiceProviderResponse()
    {
    }

    public bool Succeeded { get; private init; }

    public Error? Error { get; private init; }


    public static DescribePlatformServiceProviderResponse Success()
    {
        return new DescribePlatformServiceProviderResponse { Succeeded = true };
    }

    public static DescribePlatformServiceProviderResponse Failure(Error error)
    {
        ArgumentNullException.ThrowIfNull(error);

        return new DescribePlatformServiceProviderResponse { Error = error };
    }
}
