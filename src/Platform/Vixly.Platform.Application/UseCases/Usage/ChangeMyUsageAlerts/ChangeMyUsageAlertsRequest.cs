namespace Vixly.Platform.Application.UseCases.Usage.ChangeMyUsageAlerts;

// =========================================================
// FILE: ChangeMyUsageAlertsRequest.cs
//
// PURPOSE:
// The person's own choice to receive the trial emails (usage counts, owner 2026-12-09).
//
// RESPONSIBILITIES:
// - Carry the caller's input
//
// IMPORTANT NOTES:
// - Always the signed-in person
// =========================================================
public sealed class ChangeMyUsageAlertsRequest
{
    public bool On { get; init; }
}
