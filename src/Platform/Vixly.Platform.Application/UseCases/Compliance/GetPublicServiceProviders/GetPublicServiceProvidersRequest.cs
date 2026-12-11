namespace Vixly.Platform.Application.UseCases.Compliance.GetPublicServiceProviders;

// =========================================================
// FILE: GetPublicServiceProvidersRequest.cs
//
// PURPOSE:
// Lists the service providers handling company data today, for the public legal page (owner, 2026-12-03, DPA §6).
//
// RESPONSIBILITIES:
// - Carry the caller's input
//
// IMPORTANT NOTES:
// - Validated by the use case and the domain
// =========================================================
public sealed class GetPublicServiceProvidersRequest
{
    // Reserved; every provider in effect is listed.
    public int Take { get; init; } = 100;
}
