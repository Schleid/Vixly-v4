namespace Vixly.Platform.Application.Queries;

// =========================================================
// FILE: PlatformPublicProviderItem.cs
//
// PURPOSE:
// A service provider in effect, for the public legal page (owner, 2026-12-03).
//
// RESPONSIBILITIES:
// - Carry read data to the pages
//
// IMPORTANT NOTES:
// - Read only
// =========================================================
public sealed record PlatformPublicProviderItem(string Name, string Purpose, string Country, DateOnly StartsOn);
