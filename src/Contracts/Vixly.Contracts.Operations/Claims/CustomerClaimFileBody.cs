namespace Vixly.Contracts.Operations.Claims;

// =========================================================
// FILE: CustomerClaimFileBody.cs
//
// PURPOSE:
// A file the customer adds to its claim (Claims step 3, owner 2026-11-08).
//
// RESPONSIBILITIES:
// - Carry the file, its name and the form's key
//
// IMPORTANT NOTES:
// - Checked by Operations (PDF, PNG or JPEG, 10 MB)
// =========================================================
public sealed record CustomerClaimFileBody(byte[]? Content, string? FileName, string? Key);
