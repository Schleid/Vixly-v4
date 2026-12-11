using Vixly.Operations.Application.Ports;

namespace Vixly.Operations.Application.Billing;

// =========================================================
// FILE: OperationsCreditSignatureNotice.cs
//
// PURPOSE:
// The outbox message that asks a customer to sign its account terms, reminds it, or sends the signed copy (credit accounts, owner, 2026-11-11, section 8).
//
// RESPONSIBILITIES:
// - Carry the customer, what to send and the portal address
//
// IMPORTANT NOTES:
// - Sent by OperationsCreditSignatureNoticeHandler after the transaction commits
// - Kind: requested, reminder or signed
// =========================================================
public sealed record OperationsCreditSignatureNotice(Guid CustomerId, string Kind, Guid? SignatureId, string PortalSlug)
{
    public const string MessageType = "ops.credit.signature.v1";

    public const string Requested = "requested";

    public const string Reminder = "reminder";

    public const string SignedKind = "signed";

    public OperationsCustomerMailKind MailKind => Kind switch
    {
        SignedKind => OperationsCustomerMailKind.CreditContractSigned,
        Reminder => OperationsCustomerMailKind.CreditSignatureReminder,
        _ => OperationsCustomerMailKind.CreditSignatureRequested
    };
}
