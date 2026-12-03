namespace Vixly.Operations.Application.Ports;

// =========================================================
// FILE: OperationsSubscription.cs
//
// PURPOSE:
// The company's plan as the billing page shows it.
//
// RESPONSIBILITIES:
// - Carry what Platform answered
//
// IMPORTANT NOTES:
// - Read-only; mapped from Contracts.Platform in Infrastructure
// - Owner, 2026-11-19 (plan and licences): the plan code, the limit in force (plan or Control's override, never said which),
//   the change scheduled for the renewal and the change waiting for its invoice to be paid
// =========================================================
public sealed record OperationsSubscription(
    string PlanName,
    string Status,
    string Term,
    int Licences,
    int ActiveLicences,
    decimal PeriodAmount,
    string CurrencyCode,
    DateTimeOffset? TrialEndsUtc,
    DateTimeOffset? PeriodEndUtc,
    bool CancelAtPeriodEnd,
    string PlanCode = "",
    decimal PricePerLicence = 0m,
    decimal NextPeriodNetAmount = 0m,
    int? LicenceLimit = null,
    OperationsPlanChange? Scheduled = null,
    OperationsPlanChange? Pending = null);
