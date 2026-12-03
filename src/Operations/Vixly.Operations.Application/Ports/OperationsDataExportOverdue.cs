namespace Vixly.Operations.Application.Ports;

// =========================================================
// FILE: OperationsDataExportOverdue.cs
//
// PURPOSE:
// An overdue amount owed to Vixly, in one currency (owner, 2026-11-27).
//
// RESPONSIBILITIES:
// - Carry the currency and the amount
//
// IMPORTANT NOTES:
// - From Control
// =========================================================
public sealed record OperationsDataExportOverdue(string CurrencyCode, decimal Amount);
