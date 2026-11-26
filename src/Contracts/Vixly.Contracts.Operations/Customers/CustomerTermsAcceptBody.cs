namespace Vixly.Contracts.Operations.Customers;

// =========================================================
// FILE: CustomerTermsAcceptBody.cs
//
// PURPOSE:
// The signed-in customer accepts the company's terms (owner, 2026-11-25).
//
// RESPONSIBILITIES:
// - Carry the values between Customer.Web and Operations.Api
//
// IMPORTANT NOTES:
// - Wire type: add fields at the end, never rename (ADR-0014)
// =========================================================
public sealed record CustomerTermsAcceptBody(Guid DocumentId, string? Language);
