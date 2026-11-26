using Vixly.Platform.Application.Audit;
using Vixly.Platform.Application.Messaging;
using Vixly.Platform.Application.Ports;
using Vixly.Platform.Application.Security;
using Vixly.Platform.Domain.Tenants;
using Vixly.Shared.Kernel.Domain;

namespace Vixly.Platform.Application.UseCases.Tenants.RequestPlatformTenantDataExport;

// =========================================================
// FILE: RequestPlatformTenantDataExportUseCase.cs
//
// PURPOSE:
// Asks Operations for the data export of a company whose account ended (owner, 2026-11-26).
//
// RESPONSIBILITIES:
// - Check platform.tenants.deactivate (those who close accounts)
// - Refuse unless the company is closed, the account ended less than 30 days ago and no export is open
// - Store the request and tell Operations through the event feed; audit it
//
// IMPORTANT NOTES:
// - Operations builds the ZIP and emails the Owner on file a 7-day link; Control never sees the data
// - The terms with companies (§5.4): an export may be asked within 30 days after the account ends
// =========================================================
public sealed class RequestPlatformTenantDataExportUseCase
{
    private readonly IPlatformAuthorizationGate _gate;

    private readonly IPlatformTenantRepository _tenants;

    private readonly IPlatformTenantDataExportRepository _exports;

    private readonly PlatformOutboxWriter _outbox;

    private readonly PlatformAuditTrail _audit;

    private readonly IPlatformUnitOfWork _unitOfWork;

    private readonly TimeProvider _timeProvider;

    public RequestPlatformTenantDataExportUseCase(IPlatformAuthorizationGate gate, IPlatformTenantRepository tenants, IPlatformTenantDataExportRepository exports, PlatformOutboxWriter outbox,
        PlatformAuditTrail audit, IPlatformUnitOfWork unitOfWork, TimeProvider timeProvider)
    {
        _gate = gate ?? throw new ArgumentNullException(nameof(gate));
        _tenants = tenants ?? throw new ArgumentNullException(nameof(tenants));
        _exports = exports ?? throw new ArgumentNullException(nameof(exports));
        _outbox = outbox ?? throw new ArgumentNullException(nameof(outbox));
        _audit = audit ?? throw new ArgumentNullException(nameof(audit));
        _unitOfWork = unitOfWork ?? throw new ArgumentNullException(nameof(unitOfWork));
        _timeProvider = timeProvider ?? throw new ArgumentNullException(nameof(timeProvider));
    }

    public async Task<RequestPlatformTenantDataExportResponse> ExecuteAsync(PlatformAuthorizationContext context, RequestPlatformTenantDataExportRequest request, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(context);
        ArgumentNullException.ThrowIfNull(request);

        await _gate.AuthorizeAsync(context, PlatformPermissions.TenantsDeactivate, cancellationToken);

        if (await _tenants.GetAsync(request.PlatformTenantId, cancellationToken) is not { } tenant)
        {
            return RequestPlatformTenantDataExportResponse.Failure(PlatformCommonErrors.NotFound);
        }

        DateTimeOffset utcNow = _timeProvider.GetUtcNow();

        if (Refusal(tenant, await _exports.ListAsync(tenant.Id, 1, cancellationToken), utcNow) is { } refused)
        {
            return RequestPlatformTenantDataExportResponse.Failure(refused);
        }

        PlatformTenantDataExport export;

        try
        {
            export = PlatformTenantDataExport.Request(tenant.Id, context.PlatformUserId, utcNow);
        }
        catch (DomainException exception)
        {
            return RequestPlatformTenantDataExportResponse.Failure(exception.Error);
        }

        _exports.Add(export);
        _outbox.Write(PlatformMessageTypes.TenantDataExportRequested, tenant.Id, new PlatformTenantDataExportRequested(tenant.Id, export.Id, utcNow));
        _audit.Record(context.PlatformUserId, "platform.tenants.export_requested", PlatformPermissions.TenantsDeactivate, nameof(PlatformTenant), tenant.Id,
            arguments: new { exportId = export.Id });

        return await _unitOfWork.SaveChangesAsync(cancellationToken)
            ? RequestPlatformTenantDataExportResponse.Success(export.Id)
            : RequestPlatformTenantDataExportResponse.Failure(PlatformCommonErrors.ConcurrencyConflict);
    }

    // Why a new export cannot be asked now, or null; the console uses it to offer the button or say why not.
    public static Vixly.Shared.Kernel.Errors.Error? Refusal(PlatformTenant tenant, IReadOnlyList<PlatformTenantDataExport> newest, DateTimeOffset utcNow)
    {
        ArgumentNullException.ThrowIfNull(tenant);
        ArgumentNullException.ThrowIfNull(newest);

        if (tenant.Status is not (PlatformTenantStatus.Deactivated or PlatformTenantStatus.Banned))
        {
            return PlatformTenantDataExportErrors.NotClosed;
        }

        if (tenant.StatusChangedUtc.AddDays(PlatformTenantDataExport.WindowDays) < utcNow)
        {
            return PlatformTenantDataExportErrors.WindowOver;
        }

        return newest.Any(item => item.IsOpen(utcNow)) ? PlatformTenantDataExportErrors.AlreadyOpen : null;
    }
}
