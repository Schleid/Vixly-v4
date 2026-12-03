using Vixly.Operations.Application.Cards;
using Vixly.Operations.Application.Customers;
using Vixly.Operations.Application.Ports;
using Vixly.Operations.Application.Security;
using Vixly.Operations.Domain.Billing;
using Vixly.Operations.Domain.Common;
using Vixly.Operations.Domain.Customers;
using Vixly.Operations.Domain.Settings;
using Vixly.Shared.Kernel.Errors;

namespace Vixly.Operations.Application.UseCases.Billing.PayMyOperationsAccountByCard;

// =========================================================
// FILE: PayMyOperationsAccountByCardUseCase.cs
//
// PURPOSE:
// The customer pays its credit account by card on the portal (credit accounts, owner, 2026-11-11, section 6).
//
// RESPONSIBILITIES:
// - Run the rule and return a response; never throw for an expected refusal
//
// IMPORTANT NOTES:
// - The signed-in customer's own account only; any amount up to the balance
// - Only when the company offers the card on the portal and has connected Stripe
// =========================================================
public sealed class PayMyOperationsAccountByCardUseCase
{
    private readonly OperationsCustomerAccounts _accounts;

    private readonly OperationsCardDesk _cards;

    private readonly OperationsAccountCards _accountCards;

    private readonly IOperationsCreditRepository _credit;

    private readonly IOperationsSettingsRepository _settings;

    public PayMyOperationsAccountByCardUseCase(OperationsCustomerAccounts accounts, OperationsCardDesk cards, OperationsAccountCards accountCards, IOperationsCreditRepository credit,
        IOperationsSettingsRepository settings)
    {
        _accounts = accounts ?? throw new ArgumentNullException(nameof(accounts));
        _cards = cards ?? throw new ArgumentNullException(nameof(cards));
        _accountCards = accountCards ?? throw new ArgumentNullException(nameof(accountCards));
        _credit = credit ?? throw new ArgumentNullException(nameof(credit));
        _settings = settings ?? throw new ArgumentNullException(nameof(settings));
    }

    public async Task<PayMyOperationsAccountByCardResponse> ExecuteAsync(
        OperationsAuthorizationContext context,
        PayMyOperationsAccountByCardRequest request,
        CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(context);
        ArgumentNullException.ThrowIfNull(request);

        if (await _accounts.SignedInAsync(request.SessionToken, cancellationToken) is not { } signedIn)
        {
            return PayMyOperationsAccountByCardResponse.Failure(OperationsCustomerAuthErrors.SessionRequired);
        }

        if (await _credit.FindByCustomerAsync(signedIn.Customer.Id, cancellationToken) is null)
        {
            return PayMyOperationsAccountByCardResponse.Failure(OperationsCreditErrors.NotFound);
        }

        OperationsTenantSettings? settings = await _settings.FindAsync(cancellationToken);

        if (await _cards.SecretKeyAsync(cancellationToken) is not { } secret || settings?.OffersOnPortal(OperationsPaymentMethod.Card, true) != true)
        {
            return PayMyOperationsAccountByCardResponse.Failure(OperationsCardErrors.NotConnected);
        }

        if (!request.ReturnUrlPrefix.StartsWith("https://", StringComparison.Ordinal))
        {
            return PayMyOperationsAccountByCardResponse.Failure(OperationsCommonErrors.RequestInvalid);
        }

        (OperationsCardCharge? charge, string? pageUrl, Error? failed) = await _accountCards.StartAsync(secret, signedIn.Customer, request.Amount, settings.CurrencyCode,
            OperationsCardChannel.Portal, null, null, signedIn.Customer.Email.Value, id => request.ReturnUrlPrefix + id.ToString("D"), cancellationToken);
        return charge is null || pageUrl is null
            ? PayMyOperationsAccountByCardResponse.Failure(failed ?? OperationsCardErrors.ProviderRefused)
            : PayMyOperationsAccountByCardResponse.Success(charge.Id);
    }
}
