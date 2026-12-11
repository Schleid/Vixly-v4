using Vixly.Operations.Application.Ports;

namespace Vixly.Operations.Application.Billing;

// =========================================================
// FILE: OperationsAccountPaymentNotice.cs
//
// PURPOSE:
// The outbox message that tells a customer a payment was received on its credit account (credit accounts, owner, 2026-11-11).
//
// RESPONSIBILITIES:
// - Carry the customer, the payment and the portal address
//
// IMPORTANT NOTES:
// - Sent by OperationsAccountPaymentNoticeHandler after the transaction commits, with the receipt attached
// =========================================================
public sealed record OperationsAccountPaymentNotice(Guid CustomerId, Guid AccountPaymentId, string PortalSlug)
{
    public const string MessageType = "ops.credit.payment.v1";

    public static OperationsCustomerMailKind Kind => OperationsCustomerMailKind.AccountPayment;
}
