namespace Vixly.Operations.Domain.Claims;

// =========================================================
// FILE: OperationsClaimRecoveryParty.cs
//
// PURPOSE:
// Whom the company claims from, on the same case (Slice 5B step 2 (design approved by the owner, 2026-10-19; built 2026-11-06), section 5: one incident, several claims).
//
// RESPONSIBILITIES:
// - The values named below, nothing more
//
// IMPORTANT NOTES:
// - Stored as a number
// =========================================================
public enum OperationsClaimRecoveryParty
{
    // The insurer of the cover the customer bought.
    CustomerCover = 1,

    // The company's own insurer (its operations policy).
    OperationsPolicy = 2,

    // The airline, shipping line or trucker who had the parcel.
    Transporter = 3,

    // A partner who had the parcel.
    Partner = 4,

    Other = 5
}
