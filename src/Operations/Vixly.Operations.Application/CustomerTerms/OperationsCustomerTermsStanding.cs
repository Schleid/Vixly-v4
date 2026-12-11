namespace Vixly.Operations.Application.CustomerTerms;

// =========================================================
// FILE: OperationsCustomerTermsStanding.cs
//
// PURPOSE:
// Where a customer stands with the company's terms and privacy notice (owner, 2026-11-25).
//
// RESPONSIBILITIES:
// - Carry what the portal acts on
//
// IMPORTANT NOTES:
// - Changed: a version customers are only told about took effect in the last 30 days
// =========================================================
public sealed record OperationsCustomerTermsStanding(bool Due, bool TermsChanged, bool PrivacyChanged)
{
    public const int ChangedDays = 30;

    public static OperationsCustomerTermsStanding None { get; } = new(false, false, false);
}
