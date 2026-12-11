using Microsoft.AspNetCore.Http.HttpResults;
using Vixly.Customer.Web.Components.Pages;

namespace Vixly.Customer.Web.Tenancy;

// =========================================================
// FILE: CustomerUnavailable.cs
//
// PURPOSE:
// The "please try again" page for a request that needed Operations while it could not be reached (app review 2026-11-08).
//
// RESPONSIBILITIES:
// - Answer with the same page the tenant check shows when Operations is down (503)
//
// IMPORTANT NOTES:
// - The customer stays signed in: an outage is never a reason to drop the session cookie
// - The page itself sets 503, Retry-After and no-store
// =========================================================
public static class CustomerUnavailable
{
    public static IResult Page() => new RazorComponentResult<UnavailablePage>();
}
