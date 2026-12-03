namespace Vixly.Platform.Application.UseCases.Sites.ListPlatformSiteVersions;

// =========================================================
// FILE: ListPlatformSiteVersionsRequest.cs
//
// PURPOSE:
// Ask for the version of every Vixly site (owner, 2026-11-08).
//
// RESPONSIBILITIES:
// - Carry the version of Control itself, which the host knows
//
// IMPORTANT NOTES:
// - Control is not called over the network: it is the site asking
// =========================================================
public sealed class ListPlatformSiteVersionsRequest
{
    public string ControlVersion { get; init; } = string.Empty;
}
