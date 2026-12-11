namespace Vixly.Platform.Application.UseCases.Usage.ExportPlatformUsage;

// =========================================================
// FILE: ExportPlatformUsageRequest.cs
//
// PURPOSE:
// The Usage page's rows and overall figures as a file, for the same range and filters (usage counts, owner 2026-12-09).
//
// RESPONSIBILITIES:
// - Carry the caller's input
//
// IMPORTANT NOTES:
// - The same fields as the page's request
// =========================================================
public sealed class ExportPlatformUsageRequest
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
