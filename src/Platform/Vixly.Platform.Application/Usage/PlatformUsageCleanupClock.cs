using Vixly.Platform.Application.Ports;
using Vixly.Platform.Domain.Usage;

namespace Vixly.Platform.Application.Usage;

// =========================================================
// FILE: PlatformUsageCleanupClock.cs
//
// PURPOSE:
// Removes the daily counts past their 3 years (usage counts, owner 2026-12-09).
//
// RESPONSIBILITIES:
// - Delete old day rows of every company
//
// IMPORTANT NOTES:
// - Run by the subscription clock with the other steps; the cut is by UTC date, a day either way does not matter here
// =========================================================
public sealed class PlatformUsageCleanupClock
{
    private readonly IPlatformUsageCountRepository _usage;

    private readonly TimeProvider _timeProvider;

    public PlatformUsageCleanupClock(IPlatformUsageCountRepository usage, TimeProvider timeProvider)
    {
        _usage = usage ?? throw new ArgumentNullException(nameof(usage));
        _timeProvider = timeProvider ?? throw new ArgumentNullException(nameof(timeProvider));
    }

    public Task<int> RunAsync(CancellationToken cancellationToken)
    {
        DateOnly today = DateOnly.FromDateTime(_timeProvider.GetUtcNow().UtcDateTime);
        return _usage.DeleteDaysBeforeAsync(PlatformTenantUsageDay.KeepFrom(today), cancellationToken);
    }
}
