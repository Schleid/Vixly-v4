namespace Vixly.Contracts.Operations.Billing;

// =========================================================
// FILE: CustomerCreditSigningDto.cs
//
// PURPOSE:
// What the customer signs on the portal (credit accounts, owner, 2026-11-11, section 8).
//
// RESPONSIBILITIES:
// - Carry the account terms to sign, or when the account was last signed
//
// IMPORTANT NOTES:
// - AwaitsSignature false: nothing to sign now
// =========================================================
public sealed record CustomerCreditSigningDto(bool AwaitsSignature, string CompanyName, string CustomerName, decimal Limit, int TermsDays, string CurrencyCode, decimal? InterestRate,
    decimal? InterestMinimum, int ContractVersion, DateTimeOffset? SignedUtc, bool HasSignedCopy);
