using Vixly.Operations.Domain.CustomerTerms;

namespace Vixly.Operations.Application.CustomerTerms;

// =========================================================
// FILE: OperationsCustomerTermsView.cs
//
// PURPOSE:
// Where one customer stands with the company's terms, as staff see it (owner, 2026-11-25).
//
// RESPONSIBILITIES:
// - Carry the terms in effect, the customer's acceptance of them, and every acceptance
//
// IMPORTANT NOTES:
// - Current is null when no terms need acceptance
// =========================================================
public sealed record OperationsCustomerTermsView(Guid CustomerId, OperationsCustomerTermsDocument? Current, OperationsCustomerTermsAcceptance? Accepted,
    IReadOnlyList<OperationsCustomerTermsAcceptance> History);
