using Vixly.Platform.Domain.Legal;

namespace Vixly.Platform.Application.Queries;

// =========================================================
// FILE: PlatformAcceptanceFilter.cs
//
// PURPOSE:
// Narrows the acceptances list and export (owner, 2026-12-03).
//
// RESPONSIBILITIES:
// - Carry an optional version, source and company search
//
// IMPORTANT NOTES:
// - The search matches the company name or code
// =========================================================
public sealed record PlatformAcceptanceFilter(string? Version, PlatformTermsAcceptanceSource? Source, string? Search);
