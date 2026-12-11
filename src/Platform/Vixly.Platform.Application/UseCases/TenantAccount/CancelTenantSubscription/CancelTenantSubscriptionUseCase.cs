using Vixly.Platform.Application.Ports;
using Vixly.Platform.Application.Security;
using Vixly.Platform.Application.UseCases.Subscriptions;
using Vixly.Platform.Domain.Subscriptions;
using Vixly.Shared.Kernel.Domain;
using Vixly.Shared.Kernel.Errors;

namespace Vixly.Platform.Application.UseCases.TenantAccount.CancelTenantSubscription;

// =========================================================
// FILE: CancelTenantSubscriptionUseCase.cs
//
// PURPOSE:
// The company's Owner cancels its subscription by itself: at the end of the period, or at once for a trial or an unpaid start (owner, 2026-12-03: Terms 9.1).
//
// RESPONSIBILITIES:
// - Check the permission first (gate), then run the rule
// - Return a response; never throw for an expected refusal
//
// IMPORTANT NOTES:
// - Called by Operations over the internal channel for the tenant in the service token only (S-13, D-K8)
// - The Owner only, with a second factor checked (design 1.7 #4); the same rule as staff cancellation in the domain
// =========================================================
public sealed class CancelTenantSubscriptionUseCase
{
    // Stored with the event for TechCrafters' staff; not shown to the company.
    public const string SelfServiceReason = "Cancelled by the company's Owner";

    private readonly PlatformSubscriptionAdministration _administration;

    private readonly IPlatformUnitOfWork _unitOfWork;

    public CancelTenantSubscriptionUseCase(PlatformSubscriptionAdministration administration, IPlatformUnitOfWork unitOfWork)
    {
        _administration = administration ?? throw new ArgumentNullException(nameof(administration));
        _unitOfWork = unitOfWork ?? throw new ArgumentNullException(nameof(unitOfWork));
    }

    public async Task<CancelTenantSubscriptionResponse> ExecuteAsync(PlatformTenantAuthorizationContext context, CancelTenantSubscriptionRequest request, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(context);
        ArgumentNullException.ThrowIfNull(request);

        if (PlatformTenantAccess.Require(context, true, PlatformTenantActorRole.Owner) is { } notAllowed)
        {
            return CancelTenantSubscriptionResponse.Failure(notAllowed);
        }

        PlatformSubscription? subscription = await _administration.Subscriptions.GetCurrentAsync(context.PlatformTenantId, cancellationToken);
        PlatformPlan? plan = subscription is null ? null : await _administration.Plans.GetAsync(subscription.PlatformPlanId, cancellationToken);

        if (subscription is null || plan is null)
        {
            return CancelTenantSubscriptionResponse.Failure(PlatformSubscriptionErrors.NoSubscription);
        }

        PlatformSubscriptionEvent change;

        try
        {
            change = subscription.RequestCancellation(string.IsNullOrWhiteSpace(request.Reason) ? SelfServiceReason : request.Reason, null, _administration.UtcNow);
        }
        catch (DomainException exception)
        {
            return CancelTenantSubscriptionResponse.Failure(exception.Error);
        }

        _administration.RecordChange(null, subscription, plan, change, null, "platform.subscriptions.cancellation_requested", tenantActor: context);
        bool endedNow = subscription.Status == PlatformSubscriptionStatus.Ended;

        return await _unitOfWork.SaveChangesAsync(cancellationToken)
            ? CancelTenantSubscriptionResponse.Success(endedNow, endedNow ? _administration.UtcNow : subscription.PeriodEndUtc)
            : CancelTenantSubscriptionResponse.Failure(PlatformCommonErrors.ConcurrencyConflict);
    }
}
