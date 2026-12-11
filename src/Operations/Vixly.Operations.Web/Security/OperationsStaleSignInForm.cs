using Microsoft.AspNetCore.Antiforgery;

namespace Vixly.Operations.Web.Security;

// =========================================================
// FILE: OperationsStaleSignInForm.cs
//
// PURPOSE:
// A sign-in form sent from a page that is out of date no longer ends on an error (owner, 2026-11-19).
//
// RESPONSIBILITIES:
// - For the sign-in steps only: when the form's token no longer matches (the person signed in or out in another tab,
//   or the page was left open too long), send them to the workspace (already signed in) or a fresh sign-in page
//
// IMPORTANT NOTES:
// - Runs after the antiforgery check; the stale form is never processed, so the protection is unchanged
// - Never reads the form: ASP.NET Core refuses that once the token is refused
// - Every other form keeps its refusal, and so does a sign-in post without the antiforgery cookie
// =========================================================
public sealed class OperationsStaleSignInForm
{
    private readonly RequestDelegate _next;

    public OperationsStaleSignInForm(RequestDelegate next)
    {
        _next = next ?? throw new ArgumentNullException(nameof(next));
    }

    public Task InvokeAsync(HttpContext http, Microsoft.Extensions.Options.IOptions<AntiforgeryOptions> options)
    {
        ArgumentNullException.ThrowIfNull(http);
        ArgumentNullException.ThrowIfNull(options);

        // A post without the site's antiforgery cookie did not come from one of our pages (the cookie is never sent
        // from another site): it keeps its refusal (400).
        if (HttpMethods.IsPost(http.Request.Method)
            && http.Request.Path.StartsWithSegments("/staff/sign-in", StringComparison.OrdinalIgnoreCase)
            && http.Features.Get<IAntiforgeryValidationFeature>() is { IsValid: false }
            && options.Value.Cookie.Name is { } cookie
            && http.Request.Cookies.ContainsKey(cookie))
        {
            http.Response.Redirect("/staff");
            return Task.CompletedTask;
        }

        return _next(http);
    }
}
