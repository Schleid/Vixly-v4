namespace Vixly.Contracts.Operations.Billing;

// =========================================================
// FILE: CustomerCreditSignBody.cs
//
// PURPOSE:
// The customer signs its contract and account terms (credit accounts, owner, 2026-11-11, section 8).
//
// RESPONSIBILITIES:
// - Carry the tick and the typed full name
//
// IMPORTANT NOTES:
// - The device's address and browser come with the call
// =========================================================
public sealed record CustomerCreditSignBody(bool Agreed, string? TypedName);
