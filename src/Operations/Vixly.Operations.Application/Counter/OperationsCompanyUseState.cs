namespace Vixly.Operations.Application.Counter;

// =========================================================
// FILE: OperationsCompanyUseState.cs
//
// PURPOSE:
// Where a company shipment's clearing stands (owner, 2026-11-05, C-4, C-5).
//
// RESPONSIBILITIES:
// - Asked by whom, cleared by whom, and whether this person may ask now
//
// IMPORTANT NOTES:
// - Names of staff only; never a customer's
// =========================================================
public sealed record OperationsCompanyUseState(string? RequestedBy, string? Reason, string? ClearedBy, string? RefusedBy, bool CanRequest);
