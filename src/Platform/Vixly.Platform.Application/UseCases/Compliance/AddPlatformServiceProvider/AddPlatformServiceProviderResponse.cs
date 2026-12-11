using Vixly.Platform.Application.Queries;
using Vixly.Shared.Kernel.Errors;

namespace Vixly.Platform.Application.UseCases.Compliance.AddPlatformServiceProvider;

// =========================================================
// FILE: AddPlatformServiceProviderResponse.cs
//
// PURPOSE:
// The result of: adds a service provider to the register, and tells every company when it will handle their data (owner, 2026-12-03, DPA §6).
//
// RESPONSIBILITIES:
// - Carry the outcome
//
// IMPORTANT NOTES:
// - Failure carries a code, never text (L-1)
// =========================================================
public sealed class AddPlatformServiceProviderResponse
{
    private AddPlatformServiceProviderResponse()
    {
    }

    public bool Succeeded { get; private init; }

    public Error? Error { get; private init; }

    public Guid ProviderId { get; private init; }

    public int CompaniesTold { get; private init; }

    public static AddPlatformServiceProviderResponse Success(Guid providerId, int companiesTold)
    {
        return new AddPlatformServiceProviderResponse { Succeeded = true, ProviderId = providerId, CompaniesTold = companiesTold };
    }

    public static AddPlatformServiceProviderResponse Failure(Error error)
    {
        ArgumentNullException.ThrowIfNull(error);

        return new AddPlatformServiceProviderResponse { Error = error };
    }
}
