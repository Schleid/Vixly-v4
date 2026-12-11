namespace Vixly.Operations.Domain.CustomerTerms;

// =========================================================
// FILE: OperationsCustomerTermsLimits.cs
//
// PURPOSE:
// The bounds of the company's documents for its customers (owner, 2026-11-25).
//
// RESPONSIBILITIES:
// - Name the limits once
//
// IMPORTANT NOTES:
// - The marker opens a point the company must decide before publishing
// =========================================================
public static class OperationsCustomerTermsLimits
{
    public const int VersionMaxLength = 20;

    public const int BodyMaxLength = 100_000;

    // Owner, 2026-12-03 (legal package 7b): the Zelle terms are shown on a payment panel and a customer screen; the waybill conditions fit one box of the waybill.
    public const int ZelleBodyMaxLength = 2000;

    public const int WaybillBodyMaxLength = 1200;

    public const int SummaryMaxLength = 500;

    public const int IpMaxLength = 45;

    public const int UserAgentMaxLength = 400;

    public const int EvidenceKeyMaxLength = 200;

    public const string OpenMarker = "[[";
}
