using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Options;
using Vixly.Platform.Application.Ports;
using Vixly.Platform.Application.Sites;
using Vixly.Platform.Domain.Tenants;
using Vixly.Platform.Infrastructure.Hosting;
using Vixly.Platform.Infrastructure.Persistence;
using Vixly.Platform.Infrastructure.Tenants;

namespace Vixly.Platform.Infrastructure.Sites;

// =========================================================
// FILE: PlatformSiteVersionReader.cs
//
// PURPOSE:
// Asks each Vixly site which version it runs, by its health check (owner, 2026-11-08).
//
// RESPONSIBILITIES:
// - Platform API and Operations API at their configured addresses; the public site at PlatformHosting:PublicBaseUrl
// - Operations Web and the customer portal at the address of the first active company (they answer only on a company address)
// - Read "Healthy 4.0.260" (or "Healthy" alone, a site copied before package 259); all asked at once, 3 seconds each at most
//
// IMPORTANT NOTES:
// - Read only; nothing about a company is shown, only its address is used to reach the sites
// - An address that is not set, or no active company yet, gives NotSet; no answer gives Unreachable
// - A site that is stopped, never answers or has a broken address shows on its own line; the others still show (owner, 2026-11-08)
// - On a developer computer a company address such as company.localhost:7404 is not a name Windows knows:
//   it is asked at localhost, with the company address as the host the site sees
// =========================================================
internal sealed class PlatformSiteVersionReader : IPlatformSiteVersions
{
    private const string Healthy = "Healthy";

    private readonly HttpClient _http;

    private readonly PlatformDbContext _context;

    private readonly PlatformSiteOptions _sites;

    private readonly PlatformHostingOptions _hosting;

    private readonly PlatformTenantOptions _tenants;

    public PlatformSiteVersionReader(HttpClient http, PlatformDbContext context, IOptions<PlatformSiteOptions> sites, IOptions<PlatformHostingOptions> hosting,
        IOptions<PlatformTenantOptions> tenants)
    {
        _http = http ?? throw new ArgumentNullException(nameof(http));
        _context = context ?? throw new ArgumentNullException(nameof(context));
        _sites = (sites ?? throw new ArgumentNullException(nameof(sites))).Value;
        _hosting = (hosting ?? throw new ArgumentNullException(nameof(hosting))).Value;
        _tenants = (tenants ?? throw new ArgumentNullException(nameof(tenants))).Value;
    }

    public async Task<IReadOnlyList<PlatformSiteVersion>> ReadAsync(CancellationToken cancellationToken)
    {
        // The first company opened is as good as any: Operations Web and the portal answer the same on every company address.
        string? slug = await _context.Tenants.AsNoTracking().Where(tenant => tenant.Status == PlatformTenantStatus.Active)
            .OrderBy(tenant => tenant.CreatedUtc).Select(tenant => tenant.CurrentSlug).FirstOrDefaultAsync(cancellationToken);
        string? company = slug is null ? null : CompanyAddress(slug);

        (string Key, string? Address)[] wanted =
        {
            ("platform_api", Base(_sites.PlatformApiUrl)),
            ("operations_web", company),
            ("operations_api", Base(_sites.OperationsApiUrl)),
            ("customer_portal", company is null ? null : company + "/customer"),
            ("public", Base(_hosting.PublicBaseUrl))
        };

        return await Task.WhenAll(wanted.Select(site => AskAsync(_http, site.Key, site.Address, cancellationToken)));
    }

    // "Healthy 4.0.260" gives the version; "Healthy" alone, none yet; anything else, no answer.
    internal static (PlatformSiteVersionState State, string? Version) Read(string? body)
    {
        string text = body?.Trim() ?? string.Empty;

        if (!text.StartsWith(Healthy, StringComparison.Ordinal))
        {
            return (PlatformSiteVersionState.Unreachable, null);
        }

        string rest = text[Healthy.Length..].Trim();
        return Version.TryParse(rest, out Version? version) ? (PlatformSiteVersionState.Known, version.ToString()) : (PlatformSiteVersionState.NoVersion, null);
    }

    // One site; any failure to reach it is that site's answer, never the page's.
    internal static async Task<PlatformSiteVersion> AskAsync(HttpClient http, string key, string? address, CancellationToken cancellationToken)
    {
        if (address is null)
        {
            return new PlatformSiteVersion(key, null, null, PlatformSiteVersionState.NotSet);
        }

        try
        {
            using HttpRequestMessage ask = Ask(address);
            using HttpResponseMessage response = await http.SendAsync(ask, cancellationToken);
            (PlatformSiteVersionState state, string? version) = response.IsSuccessStatusCode
                ? Read(await response.Content.ReadAsStringAsync(cancellationToken))
                : (PlatformSiteVersionState.Unreachable, null);
            return new PlatformSiteVersion(key, address, version, state);
        }
        catch (Exception exception) when (!cancellationToken.IsCancellationRequested
            && exception is HttpRequestException or TaskCanceledException or InvalidOperationException or UriFormatException)
        {
            return new PlatformSiteVersion(key, address, null, PlatformSiteVersionState.Unreachable);
        }
    }

    internal static HttpRequestMessage Ask(string address)
    {
        Uri uri = new(address + "/health/live", UriKind.Absolute);
        HttpRequestMessage ask = new(HttpMethod.Get, uri);

        if (uri.Host.EndsWith(".localhost", StringComparison.OrdinalIgnoreCase))
        {
            ask.Headers.Host = uri.Authority;
            ask.RequestUri = new UriBuilder(uri) { Host = "localhost" }.Uri;
        }

        return ask;
    }

    private string CompanyAddress(string slug)
    {
        string template = _tenants.PortalUrlTemplate?.Trim() ?? string.Empty;
        return template.Length > 0
            ? template.Replace("{slug}", slug, StringComparison.Ordinal).TrimEnd('/')
            : "https://" + slug + "." + _tenants.TenantBaseDomain.Trim().TrimEnd('/');
    }

    private static string? Base(string? url) =>
        Uri.TryCreate(url?.Trim(), UriKind.Absolute, out Uri? uri) && uri.Scheme is "https" or "http" ? uri.GetLeftPart(UriPartial.Authority) : null;
}
