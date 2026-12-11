using Vixly.Platform.Application.Security;
using Vixly.Platform.Application.UseCases.Payments;
using Vixly.Platform.Domain.Payments;
using Vixly.Platform.Domain.Tenants;
using Vixly.Shared.Kernel.Domain;
using Vixly.Shared.Kernel.Errors;

namespace Vixly.Platform.Application.UseCases.TenantAccount.TurnOffTenantAutoCharge;

// =========================================================
// FILE: TurnOffTenantAutoChargeUseCase.cs
//
// PURPOSE:
// The company's Owner turns off automatic charging; invoices are then paid by link (owner, 2026-12-03: Terms 9.1).
//
// RESPONSIBILITIES:
// - Check the permission first (gate), then run the rule
// - Return a response; never throw for an expected refusal
//
// IMPORTANT NOTES:
// - The Owner only, with a second factor checked; turning it back on is done by the company on the payment page, with its consent (D-P4)
// =========================================================
public sealed class TurnOffTenantAutoChargeUseCase
{
    private readonly PlatformPaymentsAdministration _payments;

    public TurnOffTenantAutoChargeUseCase(PlatformPaymentsAdministration payments)
    {
        _payments = payments ?? throw new ArgumentNullException(nameof(payments));
    }

    public async Task<TurnOffTenantAutoChargeResponse> ExecuteAsync(PlatformTenantAuthorizationContext context, TurnOffTenantAutoChargeRequest request, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(context);
        ArgumentNullException.ThrowIfNull(request);

        if (PlatformTenantAccess.Require(context, true, PlatformTenantActorRole.Owner) is { } notAllowed)
        {
            return TurnOffTenantAutoChargeResponse.Failure(notAllowed);
        }

        PlatformTenantCardProfile? profile = await _payments.Store.GetProfileAsync(context.PlatformTenantId, cancellationToken);

        if (profile is null)
        {
            return TurnOffTenantAutoChargeResponse.Failure(PlatformPaymentsErrors.AutoChargeOff);
        }

        try
        {
            profile.TurnOffAutoCharge(null, _payments.UtcNow);
        }
        catch (DomainException exception)
        {
            return TurnOffTenantAutoChargeResponse.Failure(exception.Error);
        }

        _payments.Audit(null, "platform.payments.auto_charge_off", null, nameof(PlatformTenant), context.PlatformTenantId,
            new { actor = context.ActorReference, actorName = context.ActorName, role = PlatformTenantAccess.RoleName(context.Role) });

        return await _payments.SaveAsync(cancellationToken)
            ? TurnOffTenantAutoChargeResponse.Success()
            : TurnOffTenantAutoChargeResponse.Failure(PlatformCommonErrors.ConcurrencyConflict);
    }
}
