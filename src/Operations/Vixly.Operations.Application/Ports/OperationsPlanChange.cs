namespace Vixly.Operations.Application.Ports;

// =========================================================
// FILE: OperationsPlanChange.cs
//
// PURPOSE:
// A plan change that is not in force yet (owner, 2026-11-19, P-2 to P-4).
//
// RESPONSIBILITIES:
// - Carry the plan, term, licences, date and period amount of the change
//
// IMPORTANT NOTES:
// - Scheduled: EffectiveUtc is the renewal. Waiting for payment: EffectiveUtc is when it was asked
// =========================================================
public sealed record OperationsPlanChange(string PlanName, string Term, int Licences, DateTimeOffset EffectiveUtc, decimal PeriodAmount);
