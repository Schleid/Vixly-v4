namespace Vixly.Platform.Application.Sites;

// =========================================================
// FILE: PlatformSiteVersionState.cs
//
// PURPOSE:
// What a site answered when asked its version (owner, 2026-11-08: deployed versions in Control).
//
// RESPONSIBILITIES:
// - Name each outcome the page shows
//
// IMPORTANT NOTES:
// - Ordered as the page explains them
// =========================================================
public enum PlatformSiteVersionState
{
    // It answered with its version.
    Known = 1,

    // It answered "Healthy" without a version: copied before package 259.
    NoVersion = 2,

    // No answer, or not "Healthy".
    Unreachable = 3,

    // Its address is not set in Control's settings (or no company exists yet for a company site).
    NotSet = 4
}
