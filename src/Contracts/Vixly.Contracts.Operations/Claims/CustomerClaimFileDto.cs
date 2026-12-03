namespace Vixly.Contracts.Operations.Claims;

// =========================================================
// FILE: CustomerClaimFileDto.cs
//
// PURPOSE:
// A file the customer added to its claim (Claims step 3, owner 2026-11-08).
//
// RESPONSIBILITIES:
// - Carry its name, size and when it was added
//
// IMPORTANT NOTES:
// - The file itself is not sent back: the customer has it
// =========================================================
public sealed record CustomerClaimFileDto(string Name, int Bytes, DateTimeOffset AddedUtc);
