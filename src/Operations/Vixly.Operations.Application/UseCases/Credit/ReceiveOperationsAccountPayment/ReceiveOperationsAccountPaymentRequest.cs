using Vixly.Operations.Domain.Billing;

namespace Vixly.Operations.Application.UseCases.Credit.ReceiveOperationsAccountPayment;

// =========================================================
// FILE: ReceiveOperationsAccountPaymentRequest.cs
//
// PURPOSE:
// Receive a payment on a customer's credit account (credit accounts, owner, 2026-11-11, section 4).
//
// RESPONSIBILITIES:
// - Carry the caller's input
//
// IMPORTANT NOTES:
// - Validated by the use case and the domain
// =========================================================
public sealed class ReceiveOperationsAccountPaymentRequest
{
    public Guid CustomerId { get; init; }

    // Where the money is taken: one of the person's warehouses where they take payments.
    public Guid WarehouseId { get; init; }

    public IReadOnlyList<OperationsTenderDraft> Tenders { get; init; } = Array.Empty<OperationsTenderDraft>();

    public bool ZelleTermsAccepted { get; init; }

    // The form's key (ADR-0019): sent twice, one payment.
    public Guid RequestKey { get; init; }

    // For the email's link to the portal.
    public string PortalSlug { get; init; } = string.Empty;
}
