namespace Vixly.Operations.Domain.CustomerTerms;

// =========================================================
// FILE: OperationsCustomerTermsSource.cs
//
// PURPOSE:
// How a customer accepted the company's terms (owner, 2026-11-25).
//
// RESPONSIBILITIES:
// - Name where the acceptance came from
//
// IMPORTANT NOTES:
// - Stored as numbers; never renumber
// =========================================================
public enum OperationsCustomerTermsSource
{
    SignUp = 1,

    SignIn = 2,

    Counter = 3,

    Paper = 4
}
