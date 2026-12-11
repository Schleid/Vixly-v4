namespace Vixly.Contracts.Operations.Claims;

// =========================================================
// FILE: CustomerClaimReplyBody.cs
//
// PURPOSE:
// The customer's message on its claim (Claims step 3, owner 2026-11-08).
//
// RESPONSIBILITIES:
// - Carry the words and the form's key
//
// IMPORTANT NOTES:
// - Key: the same form sent again changes nothing (ADR-0019)
// =========================================================
public sealed record CustomerClaimReplyBody(string? Message, string? Key);
