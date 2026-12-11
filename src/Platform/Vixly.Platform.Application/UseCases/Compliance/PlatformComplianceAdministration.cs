using Vixly.Platform.Application.Messaging;
using Vixly.Platform.Application.Ports;
using Vixly.Platform.Application.Security;
using Vixly.Platform.Application.UseCases.Legal;
using Vixly.Platform.Domain.Compliance;
using Vixly.Shared.Kernel.Errors;

namespace Vixly.Platform.Application.UseCases.Compliance;

// =========================================================
// FILE: PlatformComplianceAdministration.cs
//
// PURPOSE:
// What the compliance use cases share (owner, 2026-12-03): permission and second factor, records, settings, audit and notices.
//
// RESPONSIBILITIES:
// - Check rights through the legal administration
// - Read the settings (defaults until saved)
// - Write the audit and the outbox notices; save
//
// IMPORTANT NOTES:
// - Scoped; one per request
// =========================================================
public sealed class PlatformComplianceAdministration
{
    private readonly PlatformLegalAdministration _legal;

    private readonly PlatformOutboxWriter _outbox;

    public PlatformComplianceAdministration(PlatformLegalAdministration legal, IPlatformComplianceRepository store, IPlatformComplianceRecords records, PlatformOutboxWriter outbox)
    {
        _legal = legal ?? throw new ArgumentNullException(nameof(legal));
        Store = store ?? throw new ArgumentNullException(nameof(store));
        Records = records ?? throw new ArgumentNullException(nameof(records));
        _outbox = outbox ?? throw new ArgumentNullException(nameof(outbox));
    }

    public IPlatformComplianceRepository Store { get; }

    public IPlatformComplianceRecords Records { get; }

    public PlatformLegalAdministration Legal => _legal;

    public DateTimeOffset UtcNow => _legal.UtcNow;

    public DateOnly Today => DateOnly.FromDateTime(_legal.UtcNow.UtcDateTime);

    public Task<Error?> AuthorizeAsync(PlatformAuthorizationContext context, string permissionCode, bool requireStepUp, CancellationToken cancellationToken) =>
        _legal.AuthorizeAsync(context, permissionCode, requireStepUp, cancellationToken);

    public Task<bool> CanManageAsync(PlatformAuthorizationContext context, CancellationToken cancellationToken) =>
        _legal.HoldsAsync(context, PlatformPermissions.ComplianceManage, cancellationToken);

    public async Task<PlatformComplianceSettings> SettingsAsync(CancellationToken cancellationToken) =>
        await Store.GetSettingsAsync(cancellationToken) ?? PlatformComplianceSettings.Defaults(UtcNow);

    public void Audit(Guid userId, string actionCode, string targetType, Guid? targetId, object? after = null, string? reason = null) =>
        _legal.Audit(userId, actionCode, PlatformPermissions.ComplianceManage, targetType, targetId, after, reason);

    public void Notice(string kind, Guid tenantId, Guid recordId) =>
        _outbox.Write(PlatformMessageTypes.ComplianceNotice, tenantId, new PlatformComplianceNotice(kind, tenantId, recordId, UtcNow));

    public Task<bool> SaveAsync(CancellationToken cancellationToken) => _legal.SaveAsync(cancellationToken);
}
