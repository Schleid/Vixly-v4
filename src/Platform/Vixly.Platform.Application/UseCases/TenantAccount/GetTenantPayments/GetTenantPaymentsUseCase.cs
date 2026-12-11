using Vixly.Platform.Application.Security;
using Vixly.Platform.Application.UseCases.Payments;
using Vixly.Platform.Domain.Payments;
using Vixly.Platform.Domain.Tenants;
using Vixly.Shared.Kernel.Domain;
using Vixly.Shared.Kernel.Errors;

namespace Vixly.Platform.Application.UseCases.TenantAccount.GetTenantPayments;

// =========================================================
// FILE: GetTenantPaymentsUseCase.cs
//
// PURPOSE:
// The company reads whether its card is charged automatically and which cards it saved (owner, 2026-12-03: self-service).
//
// RESPONSIBILITIES:
// - Check the permission first (gate), then run the rule
// - Return a response; never throw for an expected refusal
//
// IMPORTANT NOTES:
// - Read only; brand, last four and expiry only (D-P3)
// =========================================================
public sealed class GetTenantPaymentsUseCase
{
    private readonly PlatformPaymentsAdministration _payments;

    public GetTenantPaymentsUseCase(PlatformPaymentsAdministration payments)
    {
        _payments = payments ?? throw new ArgumentNullException(nameof(payments));
    }

    public async Task<GetTenantPaymentsResponse> ExecuteAsync(PlatformTenantAuthorizationContext context, GetTenantPaymentsRequest request, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(context);
        ArgumentNullException.ThrowIfNull(request);

        if (PlatformTenantAccess.Require(context, false, PlatformTenantActorRole.Owner, PlatformTenantActorRole.Admin, PlatformTenantActorRole.Billing) is { } notAllowed)
        {
            return GetTenantPaymentsResponse.Failure(notAllowed);
        }

        PlatformTenantCardProfile? profile = await _payments.Store.GetProfileAsync(context.PlatformTenantId, cancellationToken);
        DateTimeOffset utcNow = _payments.UtcNow;
        IReadOnlyList<PlatformSavedCardItem> cards = (await _payments.Store.ListCardsAsync(context.PlatformTenantId, cancellationToken))
            .Where(card => card.IsActive)
            .OrderByDescending(card => card.IsDefault)
            .ThenByDescending(card => card.CreatedUtc)
            .Select(card => PlatformPaymentsAdministration.CardItem(card, utcNow))
            .ToList();

        return GetTenantPaymentsResponse.Success(profile?.AutoCharge == true, profile?.AutoCharge == true ? profile.ConsentUtc : null, cards);
    }
}
