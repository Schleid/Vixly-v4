using Vixly.Platform.Application.Audit;
using Vixly.Platform.Application.Ports;
using Vixly.Platform.Application.Security;
using Vixly.Platform.Domain.Tenants;
using Vixly.Shared.Kernel.Domain;

namespace Vixly.Platform.Application.UseCases.TenantAccount.ReportTenantDataExport;

// =========================================================
// FILE: ReportTenantDataExportUseCase.cs
//
// PURPOSE:
// Records what Operations reports about a data export Control asked for (owner, 2026-11-26).
//
// RESPONSIBILITIES:
// - Find the request of the company in the token
// - Record ready (sent to whom, until when) or failed (why); audit it
//
// IMPORTANT NOTES:
// - The company is always the one in the token (S-13)
// - A second report for the same request changes nothing, so the outbox may retry safely
// =========================================================
public sealed class ReportTenantDataExportUseCase
{
    private readonly IPlatformTenantDataExportRepository _exports;

    private readonly PlatformAuditTrail _audit;

    private readonly IPlatformUnitOfWork _unitOfWork;

    private readonly TimeProvider _timeProvider;

    public ReportTenantDataExportUseCase(IPlatformTenantDataExportRepository exports, PlatformAuditTrail audit, IPlatformUnitOfWork unitOfWork, TimeProvider timeProvider)
    {
        _exports = exports ?? throw new ArgumentNullException(nameof(exports));
        _audit = audit ?? throw new ArgumentNullException(nameof(audit));
        _unitOfWork = unitOfWork ?? throw new ArgumentNullException(nameof(unitOfWork));
        _timeProvider = timeProvider ?? throw new ArgumentNullException(nameof(timeProvider));
    }

    public async Task<ReportTenantDataExportResponse> ExecuteAsync(PlatformTenantAuthorizationContext context, ReportTenantDataExportRequest request, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(context);
        ArgumentNullException.ThrowIfNull(request);

        if (request.Status is not ("ready" or "failed"))
        {
            return ReportTenantDataExportResponse.Failure(PlatformTenantDataExportErrors.ResultInvalid);
        }

        if (await _exports.GetAsync(context.PlatformTenantId, request.ExportId, cancellationToken) is not { } export)
        {
            return ReportTenantDataExportResponse.Failure(PlatformTenantDataExportErrors.NotFound);
        }

        try
        {
            if (!export.Report(request.Status == "ready", request.SentTo, request.ExpiresUtc, request.FailureCode, _timeProvider.GetUtcNow()))
            {
                return ReportTenantDataExportResponse.Success();
            }
        }
        catch (DomainException exception)
        {
            return ReportTenantDataExportResponse.Failure(exception.Error);
        }

        _audit.Record(null, request.Status == "ready" ? "platform.tenants.export_ready" : "platform.tenants.export_failed", null, nameof(PlatformTenant), context.PlatformTenantId,
            arguments: new { exportId = export.Id, failure = export.FailureCode });

        return await _unitOfWork.SaveChangesAsync(cancellationToken)
            ? ReportTenantDataExportResponse.Success()
            : ReportTenantDataExportResponse.Failure(PlatformCommonErrors.ConcurrencyConflict);
    }
}
