namespace Vixly.Platform.Application.UseCases.Usage.GetPlatformUsage;

// =========================================================
// FILE: GetPlatformUsageRequest.cs
//
// PURPOSE:
// The Usage page: overall and per-company counts for a range, with filters (usage counts, owner 2026-12-09).
//
// RESPONSIBILITIES:
// - Carry the caller's input
//
// IMPORTANT NOTES:
// - Empty dates mean the last 30 days
// =========================================================
public sealed class GetPlatformUsageRequest
{
    public DateOnly? From { get; init; }

    public DateOnly? To { get; init; }

    public bool TrialOnly { get; init; }

    public bool TrialEndingSoon { get; init; }

    public Guid? PlatformPlanId { get; init; }

    public string? Status { get; init; }

    public string? Country { get; init; }

    public string? Search { get; init; }

    public string Language { get; init; } = "en";
}
