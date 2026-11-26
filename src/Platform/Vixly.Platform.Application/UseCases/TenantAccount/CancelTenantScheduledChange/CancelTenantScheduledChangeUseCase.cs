using Vixly.Platform.Application.Ports;
using Vixly.Platform.Application.Security;
using Vixly.Platform.Application.UseCases.Subscriptions;
using Vixly.Platform.Domain.Subscriptions;
using Vixly.Shared.Kernel.Domain;
using Vixly.Shared.Kernel.Errors;

namespace Vixly.Platform.Application.UseCases.TenantAccount.CancelTenantScheduledChange;

// =========================================================
// FILE: CancelTenantScheduledChangeUseCase.cs
//
// PURPOSE:
// The company cancels the change scheduled for its renewal by itself (owner, 2026-11-19, P-4).
//
// RESPONSIBILITIES:
// - Check the role and second factor first, then cancel
// - Return a response; never throw for an expected refusal
//
// IMPORTANT NOTES:
// - Called by Operations over the internal channel for the tenant in the service token only (S-13, D-K8)
// - Owner or admin with a second factor checked, as for the change itself
// =========================================================
public sealed class CancelTenantScheduledChangeUseCase
{
    private readonly PlatformSubscriptionAdministration _administration;

    private readonly IPlatformUnitOfWork _unitOfWork;

    public CancelTenantScheduledChangeUseCase(PlatformSubscriptionAdministration administration, IPlatformUnitOfWork unitOfWork)
    {
        _administration = administration ?? throw new ArgumentNullException(nameof(administration));
        _unitOfWork = unitOfWork ?? throw new ArgumentNullException(nameof(unitOfWork));
    }

    public async Task<CancelTenantScheduledChangeResponse> ExecuteAsync(
        PlatformTenantAuthorizationContext context,
        CancelTenantScheduledChangeRequest request,
        CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(context);
        ArgumentNullException.ThrowIfNull(request);

        if (PlatformTenantAccess.Require(context, true, PlatformTenantActorRole.Owner, PlatformTenantActorRole.Admin) is { } notAllowed)
        {
            return CancelTenantScheduledChangeResponse.Failure(notAllowed);
        }

        PlatformSubscription? subscription = await _administration.Subscriptions.GetCurrentAsync(context.PlatformTenantId, cancellationToken);
        PlatformPlan? plan = subscription is null ? null : await _administration.Plans.GetAsync(subscription.PlatformPlanId, cancellationToken);

        if (subscription is null || plan is null)
        {
            return CancelTenantScheduledChangeResponse.Failure(PlatformSubscriptionErrors.NoSubscription);
        }

        PlatformSubscriptionEvent change;

        try
        {
            change = subscription.CancelScheduledChange(null, _administration.UtcNow);
        }
        catch (DomainException exception)
        {
            return CancelTenantScheduledChangeResponse.Failure(exception.Error);
        }

        _administration.RecordChange(null, subscription, plan, change, null, "platform.subscriptions.scheduled_change_cancelled", tenantActor: context);

        return await _unitOfWork.SaveChangesAsync(cancellationToken)
            ? CancelTenantScheduledChangeResponse.Success()
            : CancelTenantScheduledChangeResponse.Failure(PlatformCommonErrors.ConcurrencyConflict);
    }
}
