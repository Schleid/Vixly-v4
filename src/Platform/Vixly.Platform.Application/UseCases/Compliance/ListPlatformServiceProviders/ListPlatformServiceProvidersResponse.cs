using Vixly.Platform.Application.Queries;
using Vixly.Shared.Kernel.Errors;

namespace Vixly.Platform.Application.UseCases.Compliance.ListPlatformServiceProviders;

// =========================================================
// FILE: ListPlatformServiceProvidersResponse.cs
//
// PURPOSE:
// The result of: lists the register of service providers with their objections (owner, 2026-12-03).
//
// RESPONSIBILITIES:
// - Carry the outcome
//
// IMPORTANT NOTES:
// - Failure carries a code, never text (L-1)
// =========================================================
public sealed class ListPlatformServiceProvidersResponse
{
    private ListPlatformServiceProvidersResponse()
    {
    }

    public bool Succeeded { get; private init; }

    public Error? Error { get; private init; }

    public IReadOnlyList<PlatformServiceProviderItem> Providers { get; private init; } = Array.Empty<PlatformServiceProviderItem>();

    public int NoticeDays { get; private init; }

    public bool CanManage { get; private init; }

    public static ListPlatformServiceProvidersResponse Success(IReadOnlyList<PlatformServiceProviderItem> providers, int noticeDays, bool canManage)
    {
        return new ListPlatformServiceProvidersResponse { Succeeded = true, Providers = providers, NoticeDays = noticeDays, CanManage = canManage };
    }

    public static ListPlatformServiceProvidersResponse Failure(Error error)
    {
        ArgumentNullException.ThrowIfNull(error);

        return new ListPlatformServiceProvidersResponse { Error = error };
    }
}
