namespace Vixly.Contracts.Operations.Customers;

// =========================================================
// FILE: CustomerTermsAcceptedDto.cs
//
// PURPOSE:
// The last version of the company’s terms the signed-in customer accepted, as their profile shows it (owner, 2026-11-26).
//
// RESPONSIBILITIES:
// - Carry the values between Customer.Web and Operations.Api
//
// IMPORTANT NOTES:
// - Wire type: add fields at the end, never rename (ADR-0014)
// - Body is the company’s Markdown in the language accepted, or null when only the line is asked; the portal renders it without raw HTML
// =========================================================
public sealed record CustomerTermsAcceptedDto(Guid DocumentId, string Version, string Language, DateTimeOffset AcceptedUtc, string? Body);
