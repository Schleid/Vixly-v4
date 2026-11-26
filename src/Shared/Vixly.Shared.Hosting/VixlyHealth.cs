using Microsoft.AspNetCore.Builder;
using Microsoft.AspNetCore.Diagnostics.HealthChecks;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Routing;
using Microsoft.Extensions.Diagnostics.HealthChecks;

namespace Vixly.Shared.Hosting;

// =========================================================
// FILE: VixlyHealth.cs
//
// PURPOSE:
// The two health endpoints every V4 host exposes (S-12).
//
// RESPONSIBILITIES:
// - /health/live: the process is running (no checks)
// - /health/ready: every check tagged "ready" passes
//   (database reachable, schema at the build's migration)
//
// IMPORTANT NOTES:
// - Anonymous, no detail in the body: only the status word, and on /health/live the release version (owner, 2026-11-07)
// - With the owner's key, /health/ready names each check and what is wrong (VixlyHealthDetail, 2026-10-25)
// - Hosts tag their readiness checks with ReadyTag
// =========================================================
public static class VixlyHealth
{
    public const string ReadyTag = "ready";

    public static IEndpointRouteBuilder MapVixlyHealth(this IEndpointRouteBuilder endpoints)
    {
        ArgumentNullException.ThrowIfNull(endpoints);

        // Owner, 2026-11-07: "Healthy 4.0.258", so the uptime monitor or a person sees which package a site runs. Still starts with the status word.
        endpoints.MapHealthChecks("/health/live", new HealthCheckOptions
        {
            Predicate = _ => false,
            ResponseWriter = (http, report) =>
            {
                http.Response.ContentType = "text/plain; charset=utf-8";
                return http.Response.WriteAsync(report.Status + " " + VixlyVersion.Current);
            }
        });
        endpoints.MapHealthChecks("/health/ready", new HealthCheckOptions
        {
            Predicate = registration => registration.Tags.Contains(ReadyTag),
            ResponseWriter = VixlyHealthDetail.WriteAsync
        });

        return endpoints;
    }
}
