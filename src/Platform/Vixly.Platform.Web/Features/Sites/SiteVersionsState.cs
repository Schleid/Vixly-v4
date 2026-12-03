using Vixly.Platform.Application.Sites;
using Vixly.Shared.Kernel.Errors;

namespace Vixly.Platform.Web.Features.Sites;

// =========================================================
// FILE: SiteVersionsState.cs
//
// PURPOSE:
// What the deployed versions page shows (owner, 2026-11-08).
//
// RESPONSIBILITIES:
// - Hold each site with its version, the newest version, and any error
//
// IMPORTANT NOTES:
// - Immutable; the presenter replaces it
// =========================================================
public sealed record SiteVersionsState(bool Loaded, IReadOnlyList<PlatformSiteVersion> Sites, string? Newest, Error? Error)
{
    public static SiteVersionsState Initial { get; } = new(false, Array.Empty<PlatformSiteVersion>(), null, null);
}
