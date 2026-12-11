namespace Vixly.Platform.Web.Features.Usage;

// =========================================================
// FILE: UsageBar.cs
//
// PURPOSE:
// One bar of the Usage chart (usage counts, owner 2026-12-09).
//
// RESPONSIBILITIES:
// - Carry the step's first day, its label and the figure
//
// IMPORTANT NOTES:
// - Built by UsageChart
// =========================================================
public sealed record UsageBar(DateOnly Start, string Label, int? Value);
