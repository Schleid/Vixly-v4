namespace Vixly.Operations.Domain.Claims;

// =========================================================
// FILE: OperationsClaimSettlementMethod.cs
//
// PURPOSE:
// How the customer was paid (Slice 5B step 2 (design approved by the owner, 2026-10-19; built 2026-11-06), section 5: credit on account, refund, or another way the company records).
//
// RESPONSIBILITIES:
// - The values named below, nothing more
//
// IMPORTANT NOTES:
// - Stored as a number
// - Recorded on the claim only: posting it to accounts waits for Finance (design section 7)
// =========================================================
public enum OperationsClaimSettlementMethod
{
    CreditOnAccount = 1,
    Refund = 2,
    Other = 3
}
