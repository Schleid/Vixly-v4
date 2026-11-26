namespace Vixly.Operations.Application.Billing;

// =========================================================
// FILE: OperationsCreditTermsSheet.cs
//
// PURPOSE:
// The account terms added to the company's contract (credit accounts, owner, 2026-11-11, section 8).
//
// RESPONSIBILITIES:
// - Carry the company, the customer, the limit, the terms, the interest rate and minimum, the contract version and the day
// - Once signed: the typed name, when, and the device's address and browser
//
// IMPORTANT NOTES:
// - Drawn in the customer's language by IOperationsLabelRenderer.RenderCreditTerms
// =========================================================
public sealed record OperationsCreditTermsSheet(string CompanyName, string CustomerName, string? CustomerCode, decimal Limit, int TermsDays, string CurrencyCode, decimal? InterestRate,
    decimal? InterestMinimum, int ContractVersion, DateOnly Day, string? SignedName = null, DateTimeOffset? SignedUtc = null, string? IpAddress = null, string? UserAgent = null);
