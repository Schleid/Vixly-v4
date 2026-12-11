using Vixly.Platform.Application.Audit;
using Vixly.Platform.Application.CompanyData;
using Vixly.Platform.Application.Ports;
using Vixly.Platform.Application.Queries;
using Vixly.Platform.Application.Security;
using Vixly.Platform.Domain.CompanyData;
using Vixly.Platform.Domain.Tenants;
using Vixly.Shared.Kernel.Domain;

namespace Vixly.Platform.Application.UseCases.CompanyData.ReleasePlatformTenantDeletion;

// =========================================================
// FILE: ReleasePlatformTenantDeletionUseCase.cs
//
// PURPOSE:
// Lifts the hold on the deletion of a closed company’s data (owner, 2026-11-27).
//
// RESPONSIBILITIES:
// - Run the rule and return a response; never throw for an expected refusal
//
// IMPORTANT NOTES:
// - platform.tenants.delete, with a recent second factor; in the history
// - A hold stops the deletion and the one-year limit until it is lifted
// =========================================================
public sealed class ReleasePlatformTenantDeletionUseCase
{
    private readonly IPlatformAuthorizationGate _gate;

    private readonly IPlatformStepUpGuard _stepUp;

    private readonly IPlatformTenantDeletionRepository _deletions;

    private readonly PlatformAuditTrail _audit;

    private readonly IPlatformUnitOfWork _unitOfWork;

    private readonly TimeProvider _timeProvider;

    public ReleasePlatformTenantDeletionUseCase(IPlatformAuthorizationGate gate, IPlatformStepUpGuard stepUp, IPlatformTenantDeletionRepository deletions, PlatformAuditTrail audit, IPlatformUnitOfWork unitOfWork, TimeProvider timeProvider)
    {
        _gate = gate ?? throw new ArgumentNullException(nameof(gate));
        _stepUp = stepUp ?? throw new ArgumentNullException(nameof(stepUp));
        _deletions = deletions ?? throw new ArgumentNullException(nameof(deletions));
        _audit = audit ?? throw new ArgumentNullException(nameof(audit));
        _unitOfWork = unitOfWork ?? throw new ArgumentNullException(nameof(unitOfWork));
        _timeProvider = timeProvider ?? throw new ArgumentNullException(nameof(timeProvider));
    }

    public async Task<ReleasePlatformTenantDeletionResponse> ExecuteAsync(PlatformAuthorizationContext context, ReleasePlatformTenantDeletionRequest request, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(context);
        ArgumentNullException.ThrowIfNull(request);

        await _gate.AuthorizeAsync(context, PlatformPermissions.TenantsDelete, cancellationToken);

        if (!await _stepUp.HasRecentSecondFactorAsync(context, cancellationToken))
        {
            return ReleasePlatformTenantDeletionResponse.Failure(PlatformCommonErrors.StepUpRequired);
        }

        if (await _deletions.GetAsync(request.DeletionId, cancellationToken) is not { } deletion)
        {
            return ReleasePlatformTenantDeletionResponse.Failure(PlatformCompanyDataErrors.DeletionNotFound);
        }

        DateTimeOffset utcNow = _timeProvider.GetUtcNow();

        try
        {
            deletion.Release(utcNow);
        }
        catch (DomainException exception)
        {
            _unitOfWork.DiscardChanges();
            return ReleasePlatformTenantDeletionResponse.Failure(exception.Error);
        }

        _audit.Record(context.PlatformUserId, "platform.company_data.deletion_released", PlatformPermissions.TenantsDelete, nameof(PlatformTenant), deletion.PlatformTenantId,
            arguments: new { deletionId = deletion.Id }, reason: deletion.HoldReason);

        if (await _unitOfWork.SaveChangesAsync(cancellationToken))
        {
            return ReleasePlatformTenantDeletionResponse.Success();
        }

        _unitOfWork.DiscardChanges();
        return ReleasePlatformTenantDeletionResponse.Failure(PlatformCommonErrors.ConcurrencyConflict);
    }
}
