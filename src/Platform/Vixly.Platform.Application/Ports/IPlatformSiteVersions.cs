using Vixly.Platform.Application.Sites;

namespace Vixly.Platform.Application.Ports;

// =========================================================
// FILE: IPlatformSiteVersions.cs
//
// PURPOSE:
// Asks every other Vixly site which version it runs (owner, 2026-11-08: sites are copied separately).
//
// RESPONSIBILITIES:
// - Call /health/live on each site and read "Healthy <version>"
//
// IMPORTANT NOTES:
// - Implemented in Infrastructure; addresses come from settings and the first active company, never typed in code
// =========================================================
public interface IPlatformSiteVersions
{
    Task<IReadOnlyList<PlatformSiteVersion>> ReadAsync(CancellationToken cancellationToken);
}
