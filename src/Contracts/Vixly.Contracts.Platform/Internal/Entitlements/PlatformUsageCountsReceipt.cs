namespace Vixly.Contracts.Platform.Internal.Entitlements;

// =========================================================
// FILE: PlatformUsageCountsReceipt.cs
//
// PURPOSE:
// Control's answer to a report of daily counts (usage counts, owner 2026-12-09).
//
// RESPONSIBILITIES:
// - Say whether customers are counted, and which recent days Control still lacks
//
// IMPORTANT NOTES:
// - Operations sends the missing days on its next pass, so a range never has holes
// =========================================================
public sealed record PlatformUsageCountsReceipt(bool CountCustomers, IReadOnlyList<DateOnly> Missing);
