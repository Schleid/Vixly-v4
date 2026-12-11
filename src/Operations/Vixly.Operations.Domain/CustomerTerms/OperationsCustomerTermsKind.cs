namespace Vixly.Operations.Domain.CustomerTerms;

// =========================================================
// FILE: OperationsCustomerTermsKind.cs
//
// PURPOSE:
// The company's documents (owner, 2026-11-25): terms of service and a privacy notice for its customers; a notice for its staff and
// an agreement for its partner and support agents (owner, 2026-12-03, legal package 7a).
//
// RESPONSIBILITIES:
// - Name the kinds
//
// IMPORTANT NOTES:
// - Stored as numbers; never renumber
// =========================================================
public enum OperationsCustomerTermsKind
{
    Terms = 1,

    Privacy = 2,

    // Read once by every staff member except the Owner, at the next sign-in after each version.
    StaffNotice = 3,

    // Accepted by partner agents and support agents before their first access, and again after each version.
    PartnerAgreement = 4,

    // Owner, 2026-12-03 (legal package 7b): the Zelle terms a customer accepts before paying by Zelle; in effect when published.
    ZelleTerms = 5,

    // Owner, 2026-12-03 (legal package 7b): the conditions printed on the house waybill, one per transport mode.
    WaybillAir = 6,

    WaybillOcean = 7,

    WaybillGround = 8
}
