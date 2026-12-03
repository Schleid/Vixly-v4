using Vixly.Platform.Application.Audit;
using Vixly.Platform.Application.Ports;
using Vixly.Platform.Application.Security;
using Vixly.Platform.Domain.CompanyData;
using Vixly.Platform.Domain.Tenants;

namespace Vixly.Platform.Application.UseCases.TenantAccount.ReportTenantDataDeletion;

// =========================================================
// FILE: ReportTenantDataDeletionUseCase.cs
//
// PURPOSE:
// Records that Operations deleted a closed company’s data (owner, 2026-11-27).
//
// RESPONSIBILITIES:
// - Mark the deletion done with its counts, once
//
// IMPORTANT NOTES:
// - The company comes from the token, never from the caller; a repeat is accepted and changes nothing
// =========================================================
public sealed class ReportTenantDataDeletionUseCase
{
    private readonly IPlatformTenantDeletionRepository _deletions;

    private readonly PlatformAuditTrail _audit;

    private readonly IPlatformUnitOfWork _unitOfWork;

    private readonly TimeProvider _timeProvider;

    public ReportTenantDataDeletionUseCase(IPlatformTenantDeletionRepository deletions, PlatformAuditTrail audit, IPlatformUnitOfWork unitOfWork, TimeProvider timeProvider)
    {
        _deletions = deletions ?? throw new ArgumentNullException(nameof(deletions));
        _audit = audit ?? throw new ArgumentNullException(nameof(audit));
        _unitOfWork = unitOfWork ?? throw new ArgumentNullException(nameof(unitOfWork));
        _timeProvider = timeProvider ?? throw new ArgumentNullException(nameof(timeProvider));
    }

    public async Task<ReportTenantDataDeletionResponse> ExecuteAsync(PlatformTenantAuthorizationContext context, ReportTenantDataDeletionRequest request, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(context);
        ArgumentNullException.ThrowIfNull(request);

        if (await _deletions.GetAsync(request.DeletionId, cancellationToken) is not { } deletion || deletion.PlatformTenantId != context.PlatformTenantId)
        {
            return ReportTenantDataDeletionResponse.Failure(PlatformCompanyDataErrors.DeletionNotFound);
        }

        if (!deletion.Deleted(request.Rows, request.Files, _timeProvider.GetUtcNow()))
        {
            return ReportTenantDataDeletionResponse.Success();
        }

        _audit.Record(null, "platform.company_data.deleted", null, nameof(PlatformTenant), deletion.PlatformTenantId,
            arguments: new { deletionId = deletion.Id, rows = deletion.DeletedRows, files = deletion.DeletedFiles });

        return await _unitOfWork.SaveChangesAsync(cancellationToken)
            ? ReportTenantDataDeletionResponse.Success()
            : ReportTenantDataDeletionResponse.Failure(PlatformCommonErrors.ConcurrencyConflict);
    }
}
