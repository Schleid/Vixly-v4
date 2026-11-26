namespace Vixly.Operations.Domain.Claims;

// =========================================================
// FILE: OperationsClaimResponsibility.cs
//
// PURPOSE:
// Where it happened and who was responsible (Slice 5B step 2 (design approved by the owner, 2026-10-19; built 2026-11-06), section 5).
//
// RESPONSIBILITIES:
// - The values named below, nothing more
//
// IMPORTANT NOTES:
// - Stored as a number
// - Vixly suggests it; the handler confirms it
// =========================================================
public enum OperationsClaimResponsibility
{
    NotKnown = 0,
    OurWarehouse = 1,
    OurTeam = 2,
    Transporter = 3,
    Partner = 4,
    Customs = 5
}
