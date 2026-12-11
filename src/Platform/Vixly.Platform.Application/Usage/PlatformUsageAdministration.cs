using Vixly.Platform.Application.Audit;
using Vixly.Platform.Application.Ports;
using Vixly.Platform.Application.Queries;
using Vixly.Platform.Application.Security;
using Vixly.Platform.Domain.Usage;

namespace Vixly.Platform.Application.Usage;

// =========================================================
// FILE: PlatformUsageAdministration.cs
//
// PURPOSE:
// What the Usage page's use cases share: the rights, the reads, the settings row, the audit and the clock (usage counts, owner 2026-12-09).
//
// RESPONSIBILITIES:
// - Check a right (refuses by throwing, like every gate) or tell whether the user holds one
// - Read the rows for a range and filters, with the overall figures and the daily sums
// - Find or start the settings row; read or change a person's choice of the trial emails; record and save
//
// IMPORTANT NOTES:
// - platform.usage.view to read, platform.usage.configure to turn customer counts on or off
// =========================================================
public sealed class PlatformUsageAdministration
{
    private readonly IPlatformAuthorizationGate _gate;

    private readonly IPlatformPermissionReader _permissions;

    private readonly IPlatformUsageQueries _queries;

    private readonly IPlatformUsageCountRepository _usage;

    private readonly PlatformAuditTrail _audit;

    private readonly IPlatformUnitOfWork _unitOfWork;

    private readonly TimeProvider _timeProvider;

    public PlatformUsageAdministration(IPlatformAuthorizationGate gate, IPlatformPermissionReader permissions, IPlatformUsageQueries queries, IPlatformUsageCountRepository usage,
        PlatformAuditTrail audit, IPlatformUnitOfWork unitOfWork, TimeProvider timeProvider)
    {
        _gate = gate ?? throw new ArgumentNullException(nameof(gate));
        _permissions = permissions ?? throw new ArgumentNullException(nameof(permissions));
        _queries = queries ?? throw new ArgumentNullException(nameof(queries));
        _usage = usage ?? throw new ArgumentNullException(nameof(usage));
        _audit = audit ?? throw new ArgumentNullException(nameof(audit));
        _unitOfWork = unitOfWork ?? throw new ArgumentNullException(nameof(unitOfWork));
        _timeProvider = timeProvider ?? throw new ArgumentNullException(nameof(timeProvider));
    }

    public DateTimeOffset UtcNow => _timeProvider.GetUtcNow();

    public DateOnly Today => DateOnly.FromDateTime(UtcNow.UtcDateTime);

    public IPlatformUsageQueries Queries => _queries;

    public Task AuthorizeAsync(PlatformAuthorizationContext context, string permissionCode, CancellationToken cancellationToken) =>
        _gate.AuthorizeAsync(context, permissionCode, cancellationToken);

    public async Task<bool> HoldsAsync(PlatformAuthorizationContext context, string permissionCode, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(context);

        PlatformPermissionSnapshot? actor = await _permissions.ReadAsync(context.PlatformUserId, UtcNow, cancellationToken);
        return actor is not null && actor.IsAccountActive && PlatformAccess.Holds(actor, permissionCode);
    }

    public async Task<(IReadOnlyList<PlatformUsageRow> Rows, PlatformUsageTotals Totals, IReadOnlyList<PlatformUsageRow> All)> ReadAsync(PlatformUsageFilter filter, string language,
        CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(filter);

        IReadOnlyList<PlatformUsageRow> all = await _queries.ListRowsAsync(filter.From, filter.To, language, cancellationToken);
        IReadOnlyList<PlatformUsageRow> rows = PlatformUsageFilters.Apply(all, filter, UtcNow);
        return (rows, PlatformUsageFilters.Totals(rows, filter), all);
    }

    public async Task<PlatformUsageSettings> SettingsAsync(CancellationToken cancellationToken)
    {
        PlatformUsageSettings? settings = await _usage.FindSettingsAsync(cancellationToken);

        if (settings is null)
        {
            settings = PlatformUsageSettings.Create(UtcNow);
            _usage.AddSettings(settings);
        }

        return settings;
    }

    public Task<PlatformUsageSettings?> FindSettingsAsync(CancellationToken cancellationToken) => _usage.FindSettingsAsync(cancellationToken);

    public Task<PlatformUsageAlertRecipient?> RecipientAsync(Guid platformUserId, CancellationToken cancellationToken) => _usage.FindRecipientAsync(platformUserId, cancellationToken);

    // Replaces the person's choice: a new row turns the emails on, none turns them off.
    public void SetRecipient(PlatformUsageAlertRecipient? current, PlatformUsageAlertRecipient? next)
    {
        if (current is not null)
        {
            _usage.RemoveRecipient(current);
        }

        if (next is not null)
        {
            _usage.AddRecipient(next);
        }
    }

    public void Audit(Guid staffUserId, string actionCode, string permissionCode, string targetType, Guid? targetId, object? before = null, object? after = null) =>
        _audit.Record(staffUserId, actionCode, permissionCode, targetType, targetId, before: before, after: after);

    public async Task<bool> SaveAsync(CancellationToken cancellationToken)
    {
        if (await _unitOfWork.SaveChangesAsync(cancellationToken))
        {
            return true;
        }

        _unitOfWork.DiscardChanges();
        return false;
    }
}
