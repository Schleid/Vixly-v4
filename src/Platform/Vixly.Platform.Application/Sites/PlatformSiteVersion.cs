namespace Vixly.Platform.Application.Sites;

// =========================================================
// FILE: PlatformSiteVersion.cs
//
// PURPOSE:
// One site and the version it runs (owner, 2026-11-08).
//
// RESPONSIBILITIES:
// - Carry the site, the address asked, the version and the outcome
//
// IMPORTANT NOTES:
// - Key is a text key part: control, platform_api, operations_web, operations_api, customer_portal, public
// =========================================================
public sealed record PlatformSiteVersion(string Key, string? Address, string? Version, PlatformSiteVersionState State)
{
    // Older than the newest version of all the sites (set by the use case).
    public bool Behind { get; init; }
}
