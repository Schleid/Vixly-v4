namespace Vixly.Contracts.Operations.Billing;

// =========================================================
// FILE: CustomerAccountPayBody.cs
//
// PURPOSE:
// The customer reports a Zelle or bank transfer payment on its credit account.
//
// RESPONSIBILITIES:
// - Carry the amount, the reference, the Zelle terms accepted and the form's key
//
// IMPORTANT NOTES:
// - Credit accounts (owner, 2026-11-11, section 6)
// =========================================================
public sealed record CustomerAccountPayBody(decimal Amount, string? Reference, bool TermsAccepted, Guid RequestKey);
