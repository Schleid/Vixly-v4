using Vixly.Platform.Application.Queries;
using Vixly.Shared.Kernel.Errors;

namespace Vixly.Platform.Application.UseCases.Compliance.GetPublicServiceProviders;

// =========================================================
// FILE: GetPublicServiceProvidersResponse.cs
//
// PURPOSE:
// The result of: lists the service providers handling company data today, for the public legal page (owner, 2026-12-03, DPA §6).
//
// RESPONSIBILITIES:
// - Carry the outcome
//
// IMPORTANT NOTES:
// - Failure carries a code, never text (L-1)
// =========================================================
public sealed class GetPublicServiceProvidersResponse
{
    private GetPublicServiceProvidersResponse()
    {
    }

    public bool Succeeded { get; private init; }

    public Error? Error { get; private init; }

    public IReadOnlyList<PlatformPublicProviderItem> Providers { get; private init; } = Array.Empty<PlatformPublicProviderItem>();

    public static GetPublicServiceProvidersResponse Success(IReadOnlyList<PlatformPublicProviderItem> providers)
    {
        return new GetPublicServiceProvidersResponse { Succeeded = true, Providers = providers };
    }

    public static GetPublicServiceProvidersResponse Failure(Error error)
    {
        ArgumentNullException.ThrowIfNull(error);

        return new GetPublicServiceProvidersResponse { Error = error };
    }
}
