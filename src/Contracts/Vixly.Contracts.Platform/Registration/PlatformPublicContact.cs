namespace Vixly.Contracts.Platform.Registration;

// =========================================================
// FILE: PlatformPublicContact.cs
//
// PURPOSE:
// Vixly's support phone and email for the public site's Contact page (owner, 2026-11-10).
//
// RESPONSIBILITIES:
// - Carry data over HTTP between Public.Web and Platform.Api
//
// IMPORTANT NOTES:
// - Phone as stored in Control (E.164); either value may be empty
// - Wire type: BCL only (C-0); never a domain type
// =========================================================
public sealed record PlatformPublicContact(string? Phone, string? Email);
