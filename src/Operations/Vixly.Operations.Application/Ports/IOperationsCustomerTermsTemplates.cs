using Vixly.Operations.Domain.CustomerTerms;

namespace Vixly.Operations.Application.Ports;

// =========================================================
// FILE: IOperationsCustomerTermsTemplates.cs
//
// PURPOSE:
// The starting texts shipped with the application (owner, 2026-11-25).
//
// RESPONSIBILITIES:
// - Give the template of a kind in a language
//
// IMPORTANT NOTES:
// - A starting point, not legal advice; the company edits and its lawyer reviews it
// =========================================================
public interface IOperationsCustomerTermsTemplates
{
    string? Template(OperationsCustomerTermsKind kind, string language);
}
