namespace Vixly.Contracts.Platform.Legal;

// =========================================================
// FILE: PlatformServiceProviderInfo.cs
//
// PURPOSE:
// A service provider handling company data today, for the public legal page (owner, 2026-12-03, DPA §6).
//
// RESPONSIBILITIES:
// - Carry data over HTTP between Public.Web and Platform.Api
//
// IMPORTANT NOTES:
// - Country: ISO 3166 alpha-2
// - Wire type: BCL only (C-0); never a domain type
// =========================================================
public sealed record PlatformServiceProviderInfo(string Name, string Purpose, string Country, DateOnly StartsOn);
