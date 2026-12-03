using Vixly.Platform.Application.Sites;
using Vixly.Shared.Kernel.Errors;

namespace Vixly.Platform.Application.UseCases.Sites.ListPlatformSiteVersions;

// =========================================================
// FILE: ListPlatformSiteVersionsResponse.cs
//
// PURPOSE:
// The version of every Vixly site and the newest of them (owner, 2026-11-08).
//
// RESPONSIBILITIES:
// - Carry the sites, the newest version, or the refusal
//
// IMPORTANT NOTES:
// - A site behind the newest is marked Behind
// =========================================================
public sealed class ListPlatformSiteVersionsResponse
{
    private ListPlatformSiteVersionsResponse()
    {
    }

    public bool Succeeded { get; private init; }

    public Error? Error { get; private init; }

    public IReadOnlyList<PlatformSiteVersion> Sites { get; private init; } = Array.Empty<PlatformSiteVersion>();

    public string? Newest { get; private init; }

    public static ListPlatformSiteVersionsResponse Success(IReadOnlyList<PlatformSiteVersion> sites, string? newest)
    {
        ArgumentNullException.ThrowIfNull(sites);
        return new ListPlatformSiteVersionsResponse { Succeeded = true, Sites = sites, Newest = newest };
    }

    public static ListPlatformSiteVersionsResponse Failure(Error error)
    {
        ArgumentNullException.ThrowIfNull(error);
        return new ListPlatformSiteVersionsResponse { Error = error };
    }
}
