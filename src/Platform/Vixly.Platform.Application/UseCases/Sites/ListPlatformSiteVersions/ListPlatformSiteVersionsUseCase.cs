using Vixly.Platform.Application.Ports;
using Vixly.Platform.Application.Security;
using Vixly.Platform.Application.Sites;

namespace Vixly.Platform.Application.UseCases.Sites.ListPlatformSiteVersions;

// =========================================================
// FILE: ListPlatformSiteVersionsUseCase.cs
//
// PURPOSE:
// Which version each Vixly site runs, as they are copied separately (owner, 2026-11-08).
//
// RESPONSIBILITIES:
// - The version of Control itself first, then the answer of every other site
// - Mark each site older than the newest
//
// IMPORTANT NOTES:
// - The Jobs right (the system pages of Vixly IT)
// - Read only; asks the sites each time the page opens
// =========================================================
public sealed class ListPlatformSiteVersionsUseCase
{
    private readonly IPlatformAuthorizationGate _gate;

    private readonly IPlatformSiteVersions _sites;

    public ListPlatformSiteVersionsUseCase(IPlatformAuthorizationGate gate, IPlatformSiteVersions sites)
    {
        _gate = gate ?? throw new ArgumentNullException(nameof(gate));
        _sites = sites ?? throw new ArgumentNullException(nameof(sites));
    }

    public async Task<ListPlatformSiteVersionsResponse> ExecuteAsync(
        PlatformAuthorizationContext context,
        ListPlatformSiteVersionsRequest request,
        CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(context);
        ArgumentNullException.ThrowIfNull(request);

        await _gate.AuthorizeAsync(context, PlatformPermissions.JobsView, cancellationToken);

        List<PlatformSiteVersion> sites = new()
        {
            Version.TryParse(request.ControlVersion, out _)
                ? new PlatformSiteVersion("control", null, request.ControlVersion, PlatformSiteVersionState.Known)
                : new PlatformSiteVersion("control", null, null, PlatformSiteVersionState.NoVersion)
        };
        sites.AddRange(await _sites.ReadAsync(cancellationToken));

        Version? newest = sites.Select(site => Version.TryParse(site.Version, out Version? parsed) ? parsed : null).Where(parsed => parsed is not null).Max();
        List<PlatformSiteVersion> marked = sites.Select(site => site with
        {
            Behind = newest is not null && (site.State == PlatformSiteVersionState.NoVersion
                || (Version.TryParse(site.Version, out Version? mine) && mine < newest))
        }).ToList();

        return ListPlatformSiteVersionsResponse.Success(marked, newest?.ToString());
    }
}
