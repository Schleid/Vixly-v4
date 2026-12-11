using Vixly.Platform.Application.Queries;
using Vixly.Platform.Application.Usage;

namespace Vixly.Platform.Application.Ports;

// =========================================================
// FILE: IPlatformUsageMailer.cs
//
// PURPOSE:
// Sends the trial emails to the Control staff who chose them (usage counts, owner 2026-12-09).
//
// RESPONSIBILITIES:
// - The weekly trial summary
// - One alert about one company: going cold, ending soon, first shipment, customers reached
//
// IMPORTANT NOTES:
// - Implemented in Infrastructure; text in the reader's language (email.usage_*)
// - Numbers only; the only link is the Usage page filtered on the company
// =========================================================
public interface IPlatformUsageMailer
{
    Task SendWeeklySummaryAsync(PlatformPermissionHolderItem recipient, IReadOnlyList<PlatformUsageAlertLine> lines, CancellationToken cancellationToken);

    Task SendAlertAsync(PlatformPermissionHolderItem recipient, string kind, PlatformUsageAlertLine line, int threshold, CancellationToken cancellationToken);
}
