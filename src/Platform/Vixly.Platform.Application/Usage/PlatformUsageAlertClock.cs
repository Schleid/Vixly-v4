using Vixly.Platform.Application.Ports;
using Vixly.Platform.Application.Queries;
using Vixly.Platform.Application.Security;
using Vixly.Platform.Domain.Subscriptions;
using Vixly.Platform.Domain.Usage;

namespace Vixly.Platform.Application.Usage;

// =========================================================
// FILE: PlatformUsageAlertClock.cs
//
// PURPOSE:
// Sends the trial emails (usage counts, owner 2026-12-09, design section 8.1).
//
// RESPONSIBILITIES:
// - Weekly trial summary: on Monday from the set hour in the set time zone, once a week; flagged companies first
// - Trial going cold: no staff sign-in for the set number of days; again only after a new sign-in
// - Trial ending soon: the set number of days before the trial ends, once per trial, saying whether a card is saved
// - Trial taking off: the first shipment, or the set number of customers, once per trial each
//
// IMPORTANT NOTES:
// - Recipients are staff who chose the emails on their profile and hold See usage counts when it is sent
// - Nothing is recorded while nobody receives the emails, so an alert still goes once someone chooses them
// - Run by the subscription clock every hour; returns the number of emails sent
// =========================================================
public sealed class PlatformUsageAlertClock
{
    private const int RangeDays = 30;

    private readonly IPlatformUsageCountRepository _usage;

    private readonly IPlatformUsageQueries _queries;

    private readonly IPlatformRoleQueries _roles;

    private readonly IPlatformUsageMailer _mailer;

    private readonly IPlatformUnitOfWork _unitOfWork;

    private readonly TimeProvider _timeProvider;

    public PlatformUsageAlertClock(IPlatformUsageCountRepository usage, IPlatformUsageQueries queries, IPlatformRoleQueries roles, IPlatformUsageMailer mailer,
        IPlatformUnitOfWork unitOfWork, TimeProvider timeProvider)
    {
        _usage = usage ?? throw new ArgumentNullException(nameof(usage));
        _queries = queries ?? throw new ArgumentNullException(nameof(queries));
        _roles = roles ?? throw new ArgumentNullException(nameof(roles));
        _mailer = mailer ?? throw new ArgumentNullException(nameof(mailer));
        _unitOfWork = unitOfWork ?? throw new ArgumentNullException(nameof(unitOfWork));
        _timeProvider = timeProvider ?? throw new ArgumentNullException(nameof(timeProvider));
    }

    public async Task<int> RunAsync(CancellationToken cancellationToken)
    {
        DateTimeOffset utcNow = _timeProvider.GetUtcNow();
        await _usage.DeleteAlertsBeforeAsync(utcNow.AddDays(-PlatformUsageAlert.KeepDays), cancellationToken);

        HashSet<Guid> chosen = (await _usage.ListRecipientsAsync(cancellationToken)).ToHashSet();

        if (chosen.Count == 0)
        {
            return 0;
        }

        List<PlatformPermissionHolderItem> recipients = (await _roles.ListPermissionHoldersAsync(PlatformPermissions.UsageView, utcNow, cancellationToken))
            .DistinctBy(holder => holder.PlatformUserId)
            .Where(holder => chosen.Contains(holder.PlatformUserId))
            .ToList();

        if (recipients.Count == 0)
        {
            return 0;
        }

        PlatformUsageSettings? stored = await _usage.FindSettingsAsync(cancellationToken);
        PlatformUsageSettings settings = stored ?? PlatformUsageSettings.Create(utcNow);
        DateOnly today = DateOnly.FromDateTime(utcNow.UtcDateTime);
        List<PlatformUsageRow> trials = (await _queries.ListRowsAsync(today.AddDays(-(RangeDays - 1)), today, "en", cancellationToken))
            .Where(row => row.SubscriptionStatus == PlatformSubscriptionStatus.Trialing)
            .ToList();
        IReadOnlySet<Guid> cards = await _queries.WithSavedCardAsync(trials.Select(row => row.PlatformTenantId).ToList(), cancellationToken);
        int sent = 0;

        foreach (PlatformUsageRow row in trials)
        {
            foreach ((string kind, string key, int threshold) in Due(row, settings, utcNow))
            {
                if (await _usage.AlertSentAsync(row.PlatformTenantId, kind, key, cancellationToken))
                {
                    continue;
                }

                PlatformUsageAlertLine line = Line(row, settings, utcNow, cards, flagged: true);

                foreach (PlatformPermissionHolderItem recipient in recipients)
                {
                    await _mailer.SendAlertAsync(recipient, kind, line, threshold, cancellationToken);
                    sent++;
                }

                // Saved at once, so an email already sent is not sent again if a later one fails.
                _usage.AddAlert(PlatformUsageAlert.Sent(row.PlatformTenantId, kind, key, recipients.Count, utcNow));
                await _unitOfWork.SaveChangesAsync(cancellationToken);
            }
        }

        DateTime local = PlatformUsageDays.Local(utcNow, settings.SummaryTimeZone);
        DateOnly localDay = DateOnly.FromDateTime(local);

        if (settings.WeeklySummaryOn && local.DayOfWeek == DayOfWeek.Monday && local.Hour >= settings.SummaryHour && settings.WeeklySummarySentFor != localDay)
        {
            List<PlatformUsageRow> week = (await _queries.ListRowsAsync(today.AddDays(-6), today, "en", cancellationToken))
                .Where(row => row.SubscriptionStatus == PlatformSubscriptionStatus.Trialing)
                .ToList();
            List<PlatformUsageAlertLine> lines = week
                .Select(row => Line(row, settings, utcNow, cards, Due(row, settings, utcNow).Any()))
                .OrderByDescending(line => line.Flagged)
                .ThenBy(line => line.DaysLeft ?? int.MaxValue)
                .ThenBy(line => line.TenantName, StringComparer.CurrentCultureIgnoreCase)
                .ToList();

            if (lines.Count > 0)
            {
                foreach (PlatformPermissionHolderItem recipient in recipients)
                {
                    await _mailer.SendWeeklySummaryAsync(recipient, lines, cancellationToken);
                    sent++;
                }
            }

            if (stored is null)
            {
                _usage.AddSettings(settings);
            }

            settings.MarkWeeklySummarySent(localDay, utcNow);
        }

        await _unitOfWork.SaveChangesAsync(cancellationToken);
        return sent;
    }

    // The alerts a company in trial calls for now, each with the key that makes it go once.
    public static IEnumerable<(string Kind, string Key, int Threshold)> Due(PlatformUsageRow row, PlatformUsageSettings settings, DateTimeOffset utcNow)
    {
        ArgumentNullException.ThrowIfNull(row);
        ArgumentNullException.ThrowIfNull(settings);

        string trial = (row.PlatformSubscriptionId ?? row.PlatformTenantId).ToString("N");

        if (settings.GoingColdOn)
        {
            DateTimeOffset since = row.LastStaffSignInUtc ?? row.TenantCreatedUtc;

            if (utcNow - since >= TimeSpan.FromDays(settings.GoingColdDays))
            {
                yield return (PlatformUsageAlertKinds.GoingCold, row.LastStaffSignInUtc is { } last ? last.UtcDateTime.ToString("yyyy-MM-dd'T'HH:mm", System.Globalization.CultureInfo.InvariantCulture) : "never:" + trial,
                    settings.GoingColdDays);
            }
        }

        if (settings.EndingSoonOn && row.TrialEndsUtc is { } ends && ends > utcNow && ends - utcNow <= TimeSpan.FromDays(settings.EndingSoonDays))
        {
            yield return (PlatformUsageAlertKinds.EndingSoon, trial, settings.EndingSoonDays);
        }

        if (settings.TakingOffOn && row.Shipments > 0)
        {
            yield return (PlatformUsageAlertKinds.FirstShipment, trial, 1);
        }

        if (settings.TakingOffOn && row.Last?.Customers is { } customers && customers >= settings.TakingOffCustomers)
        {
            yield return (PlatformUsageAlertKinds.Customers, trial, settings.TakingOffCustomers);
        }
    }

    private static PlatformUsageAlertLine Line(PlatformUsageRow row, PlatformUsageSettings settings, DateTimeOffset utcNow, IReadOnlySet<Guid> cards, bool flagged)
    {
        DateOnly? ends = row.TrialEndsUtc is { } end ? DateOnly.FromDateTime(end.UtcDateTime) : null;
        DateOnly today = DateOnly.FromDateTime(utcNow.UtcDateTime);

        return new PlatformUsageAlertLine(
            row.TenantName,
            row.TenantCode,
            ends,
            ends is { } day ? Math.Max(0, day.DayNumber - today.DayNumber) : null,
            row.Last?.Staff ?? 0,
            row.Last?.ActiveStaff30 ?? 0,
            row.Last?.Customers,
            row.NewCustomers,
            row.Shipments,
            row.LastStaffSignInUtc is { } last ? DateOnly.FromDateTime(PlatformUsageDays.Local(last, settings.SummaryTimeZone)) : null,
            cards.Contains(row.PlatformTenantId),
            flagged);
    }
}
