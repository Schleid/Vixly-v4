namespace Vixly.Operations.Domain.Mail;

// =========================================================
// FILE: OperationsCompanyMailState.cs
//
// PURPOSE:
// Where the company's own mail server stands (owner, 2026-12-03).
//
// RESPONSIBILITIES:
// - Name the four states
//
// IMPORTANT NOTES:
// - Off and Testing send through Vixly's server; On and Problem through the company's (Problem holds every email)
// =========================================================
public enum OperationsCompanyMailState
{
    Off = 0,
    Testing = 1,
    On = 2,
    Problem = 3
}
