namespace Vixly.Operations.Application.Ports;

// =========================================================
// FILE: OperationsPlanOption.cs
//
// PURPOSE:
// A plan the company may move to (owner, 2026-11-19, P-3, P-4).
//
// RESPONSIBILITIES:
// - Carry the plan's prices per licence and its licence range for this company
//
// IMPORTANT NOTES:
// - MaxLicences is the limit in force for this company on that plan
// =========================================================
public sealed record OperationsPlanOption(Guid PlanId, string Code, string Name, string CurrencyCode, decimal MonthlyPricePerLicence, decimal AnnualPricePerLicence, int MinimumLicences, int MaxLicences);
