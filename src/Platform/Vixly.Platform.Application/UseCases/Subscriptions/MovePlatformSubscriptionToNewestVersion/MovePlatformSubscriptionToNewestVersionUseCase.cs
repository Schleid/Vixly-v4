using Vixly.Platform.Application.Ports;
using Vixly.Platform.Application.Security;
using Vixly.Platform.Domain.Subscriptions;
using Vixly.Shared.Kernel.Domain;

namespace Vixly.Platform.Application.UseCases.Subscriptions.MovePlatformSubscriptionToNewestVersion;

// =========================================================
// FILE: MovePlatformSubscriptionToNewestVersionUseCase.cs
//
// PURPOSE:
// Gives a company its plan's newest version's modules and limits now, before renewal; the price stays the period's (owner, 2026-12-10).
//
// RESPONSIBILITIES:
// - Check the permission and a fresh sign-in first (gate), then run the rule
// - Record it in the subscription history and the audit log
// - Return a response; never throw for an expected refusal
//
// IMPORTANT NOTES:
// - Only to a newer version that takes nothing away (no module removed, no limit lowered); otherwise it waits for renewal
// - No invoice and no email: the price changes at renewal, as for every subscriber (D-S2)
// - Operations sees the new modules within its plan cache time (5 minutes)
// =========================================================
public sealed class MovePlatformSubscriptionToNewestVersionUseCase
{
    private readonly PlatformSubscriptionAdministration _administration;

    private readonly IPlatformUnitOfWork _unitOfWork;

    public MovePlatformSubscriptionToNewestVersionUseCase(
        PlatformSubscriptionAdministration administration,
        IPlatformUnitOfWork unitOfWork)
    {
        _administration = administration ?? throw new ArgumentNullException(nameof(administration));
        _unitOfWork = unitOfWork ?? throw new ArgumentNullException(nameof(unitOfWork));
    }

    public async Task<MovePlatformSubscriptionToNewestVersionResponse> ExecuteAsync(
        PlatformAuthorizationContext context,
        MovePlatformSubscriptionToNewestVersionRequest request,
        CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(context);
        ArgumentNullException.ThrowIfNull(request);

        PlatformSubscriptionTarget target = await _administration.LoadAsync(context, PlatformPermissions.SubscriptionsManage, request.PlatformTenantId, requireStepUp: true, cancellationToken);

        if (target.Subscription is not PlatformSubscription subscription)
        {
            return MovePlatformSubscriptionToNewestVersionResponse.Failure(target.Error!);
        }

        PlatformSubscriptionEvent change;

        try
        {
            change = subscription.MoveToNewestVersion(target.Plan!, request.Reason, context.PlatformUserId, _administration.UtcNow);
        }
        catch (DomainException exception)
        {
            return MovePlatformSubscriptionToNewestVersionResponse.Failure(exception.Error);
        }

        _administration.RecordChange(context, subscription, target.Plan!, change, PlatformPermissions.SubscriptionsManage, "platform.subscriptions.moved_to_newest_version");

        return await _unitOfWork.SaveChangesAsync(cancellationToken)
            ? MovePlatformSubscriptionToNewestVersionResponse.Success()
            : MovePlatformSubscriptionToNewestVersionResponse.Failure(PlatformCommonErrors.ConcurrencyConflict);
    }
}
