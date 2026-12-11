using Vixly.Shared.Kernel.Errors;

namespace Vixly.Platform.Application.UseCases.Usage.ChangeMyUsageAlerts;

// =========================================================
// FILE: ChangeMyUsageAlertsResponse.cs
//
// PURPOSE:
// The person's own choice to receive the trial emails (usage counts, owner 2026-12-09).
//
// RESPONSIBILITIES:
// - Report success, or the error code
//
// IMPORTANT NOTES:
// - Failure carries a code, never text (L-1)
// =========================================================
public sealed class ChangeMyUsageAlertsResponse
{
    private ChangeMyUsageAlertsResponse()
    {
    }

    public bool Succeeded { get; private init; }

    public Error? Error { get; private init; }

    public static ChangeMyUsageAlertsResponse Success() => new() { Succeeded = true };

    public static ChangeMyUsageAlertsResponse Failure(Error error) =>
        new() { Error = error ?? throw new ArgumentNullException(nameof(error)) };
}
