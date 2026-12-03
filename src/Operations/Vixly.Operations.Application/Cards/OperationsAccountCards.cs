using Vixly.Operations.Application.Audit;
using Vixly.Operations.Application.Billing;
using Vixly.Operations.Application.Ports;
using Vixly.Operations.Domain.Billing;
using Vixly.Operations.Domain.Customers;
using Vixly.Shared.Kernel.Domain;
using Vixly.Shared.Kernel.Errors;

namespace Vixly.Operations.Application.Cards;

// =========================================================
// FILE: OperationsAccountCards.cs
//
// PURPOSE:
// Starts a card payment on a customer's credit account on Stripe's page (credit accounts, owner, 2026-11-11, section 6).
//
// RESPONSIBILITIES:
// - One at a time per account: the one started before is expired at Stripe first
// - Any amount up to the balance; recorded on the account once Stripe says it is paid (OperationsCardDesk.RecordPaidAsync)
//
// IMPORTANT NOTES:
// - The portal never takes over a card payment started at the counter (review)
// - Stripe's page shows the customer's code, never an invoice
// =========================================================
public sealed class OperationsAccountCards
{
    private readonly OperationsCardDesk _desk;

    private readonly OperationsAccountTaking _taking;

    private readonly OperationsAuditTrail _audit;

    private readonly IOperationsUnitOfWork _unitOfWork;

    public OperationsAccountCards(OperationsCardDesk desk, OperationsAccountTaking taking, OperationsAuditTrail audit, IOperationsUnitOfWork unitOfWork)
    {
        _desk = desk ?? throw new ArgumentNullException(nameof(desk));
        _taking = taking ?? throw new ArgumentNullException(nameof(taking));
        _audit = audit ?? throw new ArgumentNullException(nameof(audit));
        _unitOfWork = unitOfWork ?? throw new ArgumentNullException(nameof(unitOfWork));
    }

    public async Task<(OperationsCardCharge? Charge, string? PageUrl, Error? Refused)> StartAsync(string secretKey, OperationsCustomer customer, decimal amount, string currencyCode,
        OperationsCardChannel channel, Guid? startedBy, Guid? warehouseId, string? email, Func<Guid, string> returnUrl, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(customer);
        ArgumentNullException.ThrowIfNull(returnUrl);

        if (await _desk.Charges.FindStartedOnAccountAsync(customer.Id, cancellationToken) is { } earlier)
        {
            if (channel == OperationsCardChannel.Portal && earlier.Channel != OperationsCardChannel.Portal)
            {
                return (null, null, OperationsCardErrors.AlreadyStarted);
            }

            if (!await _desk.CancelAsync(secretKey, earlier, cancellationToken))
            {
                return (null, null, OperationsCardErrors.ProviderUnavailable);
            }

            await _unitOfWork.SaveChangesAsync(cancellationToken);
        }

        (IReadOnlyList<Domain.Billing.OperationsInvoice> charged, decimal balance) = await _taking.BalanceAsync(customer.Id, cancellationToken);

        if ((warehouseId ?? OperationsAccountTaking.FirstWarehouse(charged, amount)) is not { } at)
        {
            return (null, null, OperationsPaymentErrors.NothingOwed);
        }

        DateTimeOffset utcNow = _desk.UtcNow;
        OperationsCardCharge charge;

        try
        {
            charge = OperationsCardCharge.StartOnAccount(customer.TenantId, customer.Id, at, amount, balance, currencyCode, channel, startedBy, null, OperationsCardProvider.IsLive(secretKey), utcNow);
        }
        catch (DomainException exception)
        {
            return (null, null, exception.Error);
        }

        _desk.Charges.Add(charge);

        if (!await _unitOfWork.SaveChangesAsync(cancellationToken))
        {
            _unitOfWork.DiscardChanges();
            return (null, null, OperationsCardErrors.AlreadyStarted);
        }

        string? pageUrl;

        try
        {
            OperationsCardPage page = await _desk.Gateway.CreatePageAsync(secretKey,
                new OperationsCardPageRequest(charge.Id, charge.Amount, charge.CurrencyCode, customer.Code ?? customer.FullName, email, returnUrl(charge.Id)), cancellationToken);
            charge.Sent(page.CheckoutSessionId, null, page.Url, utcNow);
            pageUrl = page.Url;
        }
        catch (Exception exception) when (exception is OperationsCardRefusedException or OperationsCardUnavailableException or DomainException)
        {
            charge.Cancel(utcNow);
            await _unitOfWork.SaveChangesAsync(cancellationToken);
            return (null, null, exception is OperationsCardUnavailableException ? OperationsCardErrors.ProviderUnavailable : OperationsCardErrors.ProviderRefused);
        }

        _audit.Record(startedBy, "ops.payments.card_started", nameof(OperationsCardCharge), charge.Id,
            after: new { account = customer.Code, charge.Amount, channel = channel.ToString() });
        await _unitOfWork.SaveChangesAsync(cancellationToken);
        return (charge, pageUrl, null);
    }
}
