using Microsoft.AspNetCore.Antiforgery;

namespace Vixly.Platform.Web.Security;

// =========================================================
// FILE: PlatformFormGuard.cs
//
// PURPOSE:
// Refuses a POST whose antiforgery token is missing or wrong, even when the endpoint reads no form field.
//
// RESPONSIBILITIES:
// - Ask the antiforgery middleware to check the endpoint
// - Answer 400 when that check failed
//
// IMPORTANT NOTES:
// - ASP.NET Core rejects a bad token only when an endpoint reads the form; an endpoint with no form field would run anyway
// - Added for the passkey enrolment options (app review 2026-11-08, item 3.1)
// =========================================================
public static class PlatformFormGuard
{
    public static TBuilder RequireFormToken<TBuilder>(this TBuilder endpoint)
        where TBuilder : IEndpointConventionBuilder
    {
        ArgumentNullException.ThrowIfNull(endpoint);

        endpoint.WithMetadata(new RequireAntiforgeryTokenAttribute());
        endpoint.AddEndpointFilter(async (context, next) =>
            context.HttpContext.Features.Get<IAntiforgeryValidationFeature>() is { IsValid: false }
                ? Results.BadRequest()
                : await next(context));
        return endpoint;
    }
}
