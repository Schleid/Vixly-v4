namespace Vixly.Platform.Infrastructure.Sites;

// =========================================================
// FILE: PlatformSiteOptions.cs
//
// PURPOSE:
// The addresses of the two APIs, for the deployed versions page (owner, 2026-11-08).
//
// RESPONSIBILITIES:
// - Hold the Platform API and Operations API addresses (Control knows the others from its own settings and companies)
//
// IMPORTANT NOTES:
// - PlatformSites:PlatformApiUrl and PlatformSites:OperationsApiUrl; not secret; empty: that row says "address not set"
// =========================================================
public sealed class PlatformSiteOptions
{
    public const string SectionName = "PlatformSites";

    public string PlatformApiUrl { get; set; } = string.Empty;

    public string OperationsApiUrl { get; set; } = string.Empty;
}
