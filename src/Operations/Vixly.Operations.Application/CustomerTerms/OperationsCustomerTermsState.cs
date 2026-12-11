namespace Vixly.Operations.Application.CustomerTerms;

// =========================================================
// FILE: OperationsCustomerTermsState.cs
//
// PURPOSE:
// Where a version of the company's terms or privacy notice stands, as staff see it (owner, 2026-11-25).
//
// RESPONSIBILITIES:
// - Name the states shown on the list
//
// IMPORTANT NOTES:
// - Worked out from the dates: scheduled until its date, then in effect until a newer one is
// =========================================================
public enum OperationsCustomerTermsState
{
    Draft = 1,

    Scheduled = 2,

    InEffect = 3,

    Replaced = 4
}
