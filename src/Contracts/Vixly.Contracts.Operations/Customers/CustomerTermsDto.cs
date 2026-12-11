namespace Vixly.Contracts.Operations.Customers;

// =========================================================
// FILE: CustomerTermsDto.cs
//
// PURPOSE:
// The company's terms in effect, as the signed-in customer reads them (owner, 2026-11-25).
//
// RESPONSIBILITIES:
// - Carry the values between Customer.Web and Operations.Api
//
// IMPORTANT NOTES:
// - Wire type: add fields at the end, never rename (ADR-0014)
// - Body is the company's Markdown; the portal renders it without raw HTML
// =========================================================
public sealed record CustomerTermsDto(Guid DocumentId, string Version, string Language, string Body, string? Summary, DateTimeOffset EffectiveUtc, bool Due);
