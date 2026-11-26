using Vixly.Operations.Application.Ports;

namespace Vixly.Operations.Application.Claims;

// =========================================================
// FILE: OperationsClaimNotice.cs
//
// PURPOSE:
// The outbox message that tells a customer staff wrote on its claim, or decided it (Claims step 3 (design approved by the owner, 2026-10-19; portal opening and emails agreed 2026-11-08)).
//
// RESPONSIBILITIES:
// - Carry the customer, the claim, the portal to link to, and whether it is the decision
//
// IMPORTANT NOTES:
// - Sent by OperationsClaimNoticeHandler after the transaction commits
// - Never for the company's own claim (no customer)
// =========================================================
public sealed record OperationsClaimNotice(Guid CustomerId, Guid ClaimId, string PortalSlug, bool Decided)
{
    public const string MessageType = "ops.claims.notice.v1";

    public OperationsCustomerMailKind Kind => Decided ? OperationsCustomerMailKind.ClaimDecided : OperationsCustomerMailKind.ClaimMessage;
}
