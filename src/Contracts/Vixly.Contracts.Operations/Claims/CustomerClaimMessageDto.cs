namespace Vixly.Contracts.Operations.Claims;

// =========================================================
// FILE: CustomerClaimMessageDto.cs
//
// PURPOSE:
// One message on a customer's claim (Claims step 3, owner 2026-11-08).
//
// RESPONSIBILITIES:
// - Carry who wrote it (the customer or the company), the words and when
//
// IMPORTANT NOTES:
// - Staff are never named to the customer
// =========================================================
public sealed record CustomerClaimMessageDto(bool FromCustomer, string Text, DateTimeOffset SentUtc);
