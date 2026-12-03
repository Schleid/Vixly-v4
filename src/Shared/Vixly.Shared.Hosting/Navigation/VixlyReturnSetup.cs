using Microsoft.AspNetCore.Builder;
using Microsoft.AspNetCore.Http;
using Microsoft.Extensions.DependencyInjection;

namespace Vixly.Shared.Hosting.Navigation;

// =========================================================
// FILE: VixlyReturnSetup.cs
//
// PURPOSE:
// Back links that remember where the user came from, in every application (owner, 2026-11-19).
//
// RESPONSIBILITIES:
// - Register the back link service with the application's page names
// - After a form is sent, keep its origin on the page the application redirects to,
//   so "back" still returns to the list after a save
//
// IMPORTANT NOTES:
// - Only a safe origin (VixlyReturnAddress) is kept, only on a redirect inside the same application,
//   never on a redirect to the origin itself or to a sign-in step
// - The links themselves get their origin from vixly-return.js, inside the signed-in workspace only
// =========================================================
public static class VixlyReturnSetup
{
    public static IServiceCollection AddVixlyReturn<TPages>(this IServiceCollection services)
        where TPages : class, IVixlyReturnPages
    {
        ArgumentNullException.ThrowIfNull(services);
        services.AddScoped<IVixlyReturnPages, TPages>();
        services.AddScoped<VixlyReturn>();
        return services;
    }

    public static IApplicationBuilder UseVixlyReturnRedirects(this IApplicationBuilder app, string prefix)
    {
        ArgumentNullException.ThrowIfNull(app);
        ArgumentNullException.ThrowIfNull(prefix);

        return app.Use((http, next) =>
        {
            if (VixlyReturnAddress.Safe(http.Request.Query[VixlyReturnAddress.Parameter].Count == 1 ? http.Request.Query[VixlyReturnAddress.Parameter][0] : null, prefix) is { } from)
            {
                http.Response.OnStarting(() =>
                {
                    Keep(http.Response, from, prefix);
                    return Task.CompletedTask;
                });
            }

            return next(http);
        });
    }

    private static void Keep(HttpResponse response, string from, string prefix)
    {
        if (response.StatusCode is < 300 or > 399 || response.Headers.Location.ToString() is not { Length: > 0 } location)
        {
            return;
        }

        string path = VixlyReturnAddress.PathOf(location.Split('#', 2)[0]);

        if (VixlyReturnAddress.Safe(location.Split('#', 2)[0], prefix) is null
            || VixlyReturnAddress.Has(location)
            || location.Contains("returnUrl=", StringComparison.OrdinalIgnoreCase)
            || path.Contains("sign-in", StringComparison.OrdinalIgnoreCase)
            || path.Contains("sign-out", StringComparison.OrdinalIgnoreCase)
            || string.Equals(path, VixlyReturnAddress.PathOf(from), StringComparison.OrdinalIgnoreCase))
        {
            return;
        }

        response.Headers.Location = VixlyReturnAddress.With(location, from);
    }
}
