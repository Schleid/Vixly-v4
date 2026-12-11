namespace Vixly.Operations.Infrastructure.Mail;

// =========================================================
// FILE: OperationsMailContact.cs
//
// PURPOSE:
// What a customer email says about reaching the company (owner, 2026-12-03, email check E-1).
//
// RESPONSIBILITIES:
// - Carry the contact email (also the reply address), the first phone, and whether a privacy notice is in effect
//
// IMPORTANT NOTES:
// - Read by OperationsMailBrandReader for the company in scope
// =========================================================
public sealed record OperationsMailContact(string? Email, string? Phone, bool PrivacyPublished);
