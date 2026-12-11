namespace Vixly.Platform.Application.Queries;

// =========================================================
// FILE: PlatformUsagePlanOption.cs
//
// PURPOSE:
// A plan offered in the Usage page's plan filter (usage counts, owner 2026-12-09).
//
// RESPONSIBILITIES:
// - Carry the plan and its name in the user's language
//
// IMPORTANT NOTES:
// - Only plans held by a company of the range are offered
// =========================================================
public sealed record PlatformUsagePlanOption(Guid PlatformPlanId, string Name);
