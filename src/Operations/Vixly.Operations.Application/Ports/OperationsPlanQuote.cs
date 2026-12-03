namespace Vixly.Operations.Application.Ports;

// =========================================================
// FILE: OperationsPlanQuote.cs
//
// PURPOSE:
// What a plan or licence change costs and when it applies (owner, 2026-11-19, P-2 to P-4).
//
// RESPONSIBILITIES:
// - Carry Platform's quote: now or at the renewal, the charge now and the next period amounts
//
// IMPORTANT NOTES:
// - Timing is "now" or "at_period_end"; a change charged now applies once its invoice is paid
// =========================================================
public sealed record OperationsPlanQuote(string Timing, string PlanCode, string Term, int Licences, decimal ChargeNow, decimal NextPeriodAmount, decimal NextPeriodNetAmount, string CurrencyCode, DateTimeOffset EffectiveUtc);
