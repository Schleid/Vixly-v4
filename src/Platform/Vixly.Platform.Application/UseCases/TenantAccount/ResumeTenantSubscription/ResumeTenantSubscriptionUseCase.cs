using Vixly.Platform.Application.Ports;
using Vixly.Platform.Application.Security;
using Vixly.Platform.Application.UseCases.Subscriptions;
using Vixly.Platform.Domain.Subscriptions;
using Vixly.Shared.Kernel.Domain;
using Vixly.Shared.Kernel.Errors;

namespace Vixly.Platform.Application.UseCases.TenantAccount.ResumeTenantSubscription;

// =========================================================
// FILE: ResumeTenantSubscriptionUseCase.cs
//
// PURPOSE:
// The company's Owner keeps the subscription after asking to cancel it at the end of the period (owner, 2026-12-03).
//
// RESPONSIBILITIES:
// - Check the permission first (gate), then run the rule
// - Return a response; never throw for an expected refusal
//
// IMPORTANT NOTES:
// - Called by Operations over the internal channel for the tenant in the service token only (S-13, D-K8)
// - The Owner only, with a second factor checked
// =========================================================
public sealed class ResumeTenantSubscriptionUseCase
{
    private readonly PlatformSubscriptionAdministration _administration;

    private readonly IPlatformUnitOfWork _unitOfWork;

    public ResumeTenantSubscriptionUseCase(PlatformSubscriptionAdministration administration, IPlatformUnitOfWork unitOfWork)
    {
        _administration = administration ?? throw new ArgumentNullException(nameof(administration));
        _unitOfWork = unitOfWork ?? throw new ArgumentNullException(nameof(unitOfWork));
    }

    public async Task<ResumeTenantSubscriptionResponse> ExecuteAsync(PlatformTenantAuthorizationContext context, ResumeTenantSubscriptionRequest request, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(context);
        ArgumentNullException.ThrowIfNull(request);

        if (PlatformTenantAccess.Require(context, true, PlatformTenantActorRole.Owner) is { } notAllowed)
        {
            return ResumeTenantSubscriptionResponse.Failure(notAllowed);
        }

        PlatformSubscription? subscription = await _administration.Subscriptions.GetCurrentAsync(context.PlatformTenantId, cancellationToken);
        PlatformPlan? plan = subscription is null ? null : await _administration.Plans.GetAsync(subscription.PlatformPlanId, cancellationToken);

        if (subscription is null || plan is null)
        {
            return ResumeTenantSubscriptionResponse.Failure(PlatformSubscriptionErrors.NoSubscription);
        }

        PlatformSubscriptionEvent change;

        try
        {
            change = subscription.Resume(null, _administration.UtcNow);
        }
        catch (DomainException exception)
        {
            return ResumeTenantSubscriptionResponse.Failure(exception.Error);
        }

        _administration.RecordChange(null, subscription, plan, change, null, "platform.subscriptions.resumed", tenantActor: context);

        return await _unitOfWork.SaveChangesAsync(cancellationToken)
            ? ResumeTenantSubscriptionResponse.Success()
            : ResumeTenantSubscriptionResponse.Failure(PlatformCommonErrors.ConcurrencyConflict);
    }
}
