using Vixly.Platform.Application.Payments;
using Vixly.Platform.Application.Security;
using Vixly.Platform.Application.UseCases.Payments;
using Vixly.Platform.Domain.Payments;
using Vixly.Platform.Domain.Tenants;
using Vixly.Shared.Kernel.Domain;
using Vixly.Shared.Kernel.Errors;

namespace Vixly.Platform.Application.UseCases.TenantAccount.RemoveTenantSavedCard;

// =========================================================
// FILE: RemoveTenantSavedCardUseCase.cs
//
// PURPOSE:
// The company's Owner removes a card it saved; the next newest becomes the default (owner, 2026-12-03).
//
// RESPONSIBILITIES:
// - Check the permission first (gate), then run the rule
// - Return a response; never throw for an expected refusal
//
// IMPORTANT NOTES:
// - The Owner only, with a second factor checked
// - With automatic charging on and no card left, the next charge fails and the invoice is paid by link
// =========================================================
public sealed class RemoveTenantSavedCardUseCase
{
    private readonly PlatformPaymentsAdministration _payments;

    public RemoveTenantSavedCardUseCase(PlatformPaymentsAdministration payments)
    {
        _payments = payments ?? throw new ArgumentNullException(nameof(payments));
    }

    public async Task<RemoveTenantSavedCardResponse> ExecuteAsync(PlatformTenantAuthorizationContext context, RemoveTenantSavedCardRequest request, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(context);
        ArgumentNullException.ThrowIfNull(request);

        if (PlatformTenantAccess.Require(context, true, PlatformTenantActorRole.Owner) is { } notAllowed)
        {
            return RemoveTenantSavedCardResponse.Failure(notAllowed);
        }

        PlatformSavedCard? card = await _payments.Store.GetCardAsync(request.SavedCardId, cancellationToken);

        if (card is null || card.PlatformTenantId != context.PlatformTenantId || !card.IsActive)
        {
            return RemoveTenantSavedCardResponse.Failure(PlatformPaymentsErrors.CardNotFound);
        }

        try
        {
            await _payments.Gateway.DetachCardAsync(card.ProviderPaymentMethodId, cancellationToken);
        }
        catch (PlatformCardGatewayException)
        {
            return RemoveTenantSavedCardResponse.Failure(PlatformPaymentsErrors.ProviderUnavailable);
        }

        DateTimeOffset utcNow = _payments.UtcNow;
        bool wasDefault = card.IsDefault;
        card.Remove(null, utcNow);

        if (wasDefault)
        {
            (await _payments.Store.ListCardsAsync(context.PlatformTenantId, cancellationToken))
                .Where(other => other.IsActive && other.Id != card.Id)
                .OrderByDescending(other => other.CreatedUtc)
                .FirstOrDefault()?
                .SetDefault(true, utcNow);
        }

        _payments.Audit(null, "platform.payments.card_removed", null, nameof(PlatformTenant), context.PlatformTenantId,
            new { brand = card.Brand, last4 = card.Last4, actor = context.ActorReference, actorName = context.ActorName, role = PlatformTenantAccess.RoleName(context.Role) });

        return await _payments.SaveAsync(cancellationToken)
            ? RemoveTenantSavedCardResponse.Success()
            : RemoveTenantSavedCardResponse.Failure(PlatformCommonErrors.ConcurrencyConflict);
    }
}
