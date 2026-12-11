namespace Vixly.Operations.Application.Usage;

// =========================================================
// FILE: OperationsUsageCountsReceipt.cs
//
// PURPOSE:
// Control's answer to a report of daily counts (usage counts, owner 2026-12-09).
//
// RESPONSIBILITIES:
// - Say whether customers are counted, and which recent days Control still lacks
//
// IMPORTANT NOTES:
// - The missing days are sent on the same round, so a range in Control never has holes
// =========================================================
public sealed record OperationsUsageCountsReceipt(bool CountCustomers, IReadOnlyList<DateOnly> Missing);
