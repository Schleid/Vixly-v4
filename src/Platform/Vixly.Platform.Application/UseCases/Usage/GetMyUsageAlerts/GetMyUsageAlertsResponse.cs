using Vixly.Shared.Kernel.Errors;

namespace Vixly.Platform.Application.UseCases.Usage.GetMyUsageAlerts;

// =========================================================
// FILE: GetMyUsageAlertsResponse.cs
//
// PURPOSE:
// The person's own choice to receive the trial emails (usage counts, owner 2026-12-09).
//
// RESPONSIBILITIES:
// - Say whether the person may receive them (holds See usage counts) and whether they chose to
//
// IMPORTANT NOTES:
// - Someone without the right simply does not see the switch; Failure exists for the use-case rules
// =========================================================
public sealed class GetMyUsageAlertsResponse
{
    private GetMyUsageAlertsResponse()
    {
    }

    public bool Allowed { get; private init; }

    public bool On { get; private init; }

    public Error? Error { get; private init; }

    public static GetMyUsageAlertsResponse Success(bool allowed, bool on) => new() { Allowed = allowed, On = allowed && on };

    public static GetMyUsageAlertsResponse Failure(Error error) => new() { Error = error ?? throw new ArgumentNullException(nameof(error)) };
}
