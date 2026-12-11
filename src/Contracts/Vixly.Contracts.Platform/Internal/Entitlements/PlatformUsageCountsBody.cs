namespace Vixly.Contracts.Platform.Internal.Entitlements;

// =========================================================
// FILE: PlatformUsageCountsBody.cs
//
// PURPOSE:
// One report of a company's daily counts, sent by Operations (usage counts, owner 2026-12-09).
//
// RESPONSIBILITIES:
// - Carry one or more days
//
// IMPORTANT NOTES:
// - A day sent again replaces the one Control has
// =========================================================
public sealed record PlatformUsageCountsBody(IReadOnlyList<PlatformUsageDayBody> Days);
