using Vixly.Operations.Domain.Billing;

namespace Vixly.Operations.Application.UseCases.Billing.PayMyOperationsAccount;

// =========================================================
// FILE: PayMyOperationsAccountRequest.cs
//
// PURPOSE:
// The customer pays its credit account by Zelle or bank transfer on the portal (credit accounts, owner, 2026-11-11, section 6).
//
// RESPONSIBILITIES:
// - Carry the caller's input
//
// IMPORTANT NOTES:
// - Report false: the details to pay with; true: the customer says it is sent
// =========================================================
public sealed class PayMyOperationsAccountRequest
{
    public string SessionToken { get; init; } = string.Empty;

    public OperationsPaymentMethod Method { get; init; }

    public decimal Amount { get; init; }

    public bool Report { get; init; }

    public string? Reference { get; init; }

    public bool TermsAccepted { get; init; }

    public Guid RequestKey { get; init; }
}
