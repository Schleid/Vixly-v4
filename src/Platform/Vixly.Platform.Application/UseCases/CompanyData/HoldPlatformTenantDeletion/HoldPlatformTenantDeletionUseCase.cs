using Vixly.Platform.Application.Audit;
using Vixly.Platform.Application.CompanyData;
using Vixly.Platform.Application.Ports;
using Vixly.Platform.Application.Queries;
using Vixly.Platform.Application.Security;
using Vixly.Platform.Domain.CompanyData;
using Vixly.Platform.Domain.Tenants;
using Vixly.Shared.Kernel.Domain;

namespace Vixly.Platform.Application.UseCases.CompanyData.HoldPlatformTenantDeletion;

// =========================================================
// FILE: HoldPlatformTenantDeletionUseCase.cs
//
// PURPOSE:
// Puts the deletion of a closed company’s data on hold, with a reason (owner, 2026-11-27).
//
// RESPONSIBILITIES:
// - Run the rule and return a response; never throw for an expected refusal
//
// IMPORTANT NOTES:
// - platform.tenants.delete, with a recent second factor; in the history
// - A hold stops the deletion and the one-year limit until it is lifted
// =========================================================
public sealed class HoldPlatformTenantDeletionUseCase
{
    private readonly IPlatformAuthorizationGate _gate;

    private readonly IPlatformStepUpGuard _stepUp;

    private readonly IPlatformTenantDeletionRepository _deletions;

    private readonly PlatformAuditTrail _audit;

    private readonly IPlatformUnitOfWork _unitOfWork;

    private readonly TimeProvider _timeProvider;

    public HoldPlatformTenantDeletionUseCase(IPlatformAuthorizationGate gate, IPlatformStepUpGuard stepUp, IPlatformTenantDeletionRepository deletions, PlatformAuditTrail audit, IPlatformUnitOfWork unitOfWork, TimeProvider timeProvider)
    {
        _gate = gate ?? throw new ArgumentNullException(nameof(gate));
        _stepUp = stepUp ?? throw new ArgumentNullException(nameof(stepUp));
        _deletions = deletions ?? throw new ArgumentNullException(nameof(deletions));
        _audit = audit ?? throw new ArgumentNullException(nameof(audit));
        _unitOfWork = unitOfWork ?? throw new ArgumentNullException(nameof(unitOfWork));
        _timeProvider = timeProvider ?? throw new ArgumentNullException(nameof(timeProvider));
    }

    public async Task<HoldPlatformTenantDeletionResponse> ExecuteAsync(PlatformAuthorizationContext context, HoldPlatformTenantDeletionRequest request, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(context);
        ArgumentNullException.ThrowIfNull(request);

        await _gate.AuthorizeAsync(context, PlatformPermissions.TenantsDelete, cancellationToken);

        if (!await _stepUp.HasRecentSecondFactorAsync(context, cancellationToken))
        {
            return HoldPlatformTenantDeletionResponse.Failure(PlatformCommonErrors.StepUpRequired);
        }

        if (await _deletions.GetAsync(request.DeletionId, cancellationToken) is not { } deletion)
        {
            return HoldPlatformTenantDeletionResponse.Failure(PlatformCompanyDataErrors.DeletionNotFound);
        }

        DateTimeOffset utcNow = _timeProvider.GetUtcNow();

        try
        {
            deletion.Hold(request.Reason, context.PlatformUserId, utcNow);
        }
        catch (DomainException exception)
        {
            _unitOfWork.DiscardChanges();
            return HoldPlatformTenantDeletionResponse.Failure(exception.Error);
        }

        _audit.Record(context.PlatformUserId, "platform.company_data.deletion_held", PlatformPermissions.TenantsDelete, nameof(PlatformTenant), deletion.PlatformTenantId,
            arguments: new { deletionId = deletion.Id }, reason: deletion.HoldReason);

        if (await _unitOfWork.SaveChangesAsync(cancellationToken))
        {
            return HoldPlatformTenantDeletionResponse.Success();
        }

        _unitOfWork.DiscardChanges();
        return HoldPlatformTenantDeletionResponse.Failure(PlatformCommonErrors.ConcurrencyConflict);
    }
}
