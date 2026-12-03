namespace Vixly.Operations.Domain.CustomerTerms;

// =========================================================
// FILE: OperationsCustomerTermsStatus.cs
//
// PURPOSE:
// Where a version of a company document stands (owner, 2026-11-25).
//
// RESPONSIBILITIES:
// - Name draft and published
//
// IMPORTANT NOTES:
// - Scheduled and replaced are worked out from the dates, never stored
// =========================================================
public enum OperationsCustomerTermsStatus
{
    Draft = 1,

    Published = 2
}
