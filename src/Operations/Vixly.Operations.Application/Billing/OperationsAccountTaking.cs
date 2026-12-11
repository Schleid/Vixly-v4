using Vixly.Operations.Application.Ports;
using Vixly.Operations.Application.Settings;
using Vixly.Operations.Domain.Billing;
using Vixly.Operations.Domain.Settings;
using OperationsInvoice = Vixly.Operations.Domain.Billing.OperationsInvoice;

namespace Vixly.Operations.Application.Billing;

// =========================================================
// FILE: OperationsAccountTaking.cs
//
// PURPOSE:
// Records a payment on a customer's credit account (credit accounts, owner, 2026-11-11, A-3, A-4): at the cashier, reported on the portal, or paid by card.
//
// RESPONSIBILITIES:
// - The payment with its own receipt number, then one payment on each invoice it goes to: interest first, then the oldest due date
// - Added to the unit of work; the caller saves
//
// IMPORTANT NOTES:
// - Throws DomainException for a refusal (above the balance, no drawer for cash, Zelle terms...)
// - Without a warehouse (portal, card), the payment is recorded at the warehouse of the first invoice it pays
// =========================================================
public sealed class OperationsAccountTaking
{
    private readonly IOperationsCreditRepository _credit;

    private readonly IOperationsPaymentRepository _payments;

    private readonly OperationsNumbering _numbering;

    private readonly Vixly.Operations.Application.CustomerTerms.OperationsZelleTermsShown _zelleTerms;

    private readonly IOperationsCustomerRepository _customers;

    public OperationsAccountTaking(IOperationsCreditRepository credit, IOperationsPaymentRepository payments, OperationsNumbering numbering, Vixly.Operations.Application.CustomerTerms.OperationsZelleTermsShown zelleTerms, IOperationsCustomerRepository customers)
    {
        _customers = customers ?? throw new ArgumentNullException(nameof(customers));
        _zelleTerms = zelleTerms ?? throw new ArgumentNullException(nameof(zelleTerms));
        _credit = credit ?? throw new ArgumentNullException(nameof(credit));
        _payments = payments ?? throw new ArgumentNullException(nameof(payments));
        _numbering = numbering ?? throw new ArgumentNullException(nameof(numbering));
    }

    // What is charged to the account and still owed: the balance (A-1).
    public async Task<(IReadOnlyList<OperationsInvoice> Charged, decimal Balance)> BalanceAsync(Guid customerId, CancellationToken cancellationToken)
    {
        IReadOnlyList<OperationsInvoice> charged = await _credit.ListChargedOwedAsync(customerId, cancellationToken);
        return (charged, charged.Sum(invoice => invoice.Owed));
    }

    // The warehouse of the first invoice a payment of this amount would pay; none when nothing is owed.
    public static Guid? FirstWarehouse(IReadOnlyList<OperationsInvoice> charged, decimal amount)
    {
        ArgumentNullException.ThrowIfNull(charged);
        decimal balance = charged.Sum(invoice => invoice.Owed);
        return amount <= 0m || amount > balance ? charged.FirstOrDefault()?.WarehouseId : OperationsAccountPayment.Allocate(amount, charged).FirstOrDefault().Invoice?.WarehouseId;
    }

    public async Task<(OperationsAccountPayment Payment, IReadOnlyList<OperationsPayment> Parts)> TakeAsync(Guid tenantId, Guid customerId, string currencyCode, Guid? warehouseId,
        IReadOnlyList<OperationsTenderDraft> tenders, OperationsCashDrawer? drawer, bool zelleTermsAccepted, OperationsAccountPaymentChannel channel, Guid? takenBy, Guid requestKey,
        DateTimeOffset utcNow, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(tenders);
        (IReadOnlyList<OperationsInvoice> charged, decimal balance) = await BalanceAsync(customerId, cancellationToken);
        Guid at = warehouseId ?? FirstWarehouse(charged, tenders.Sum(tender => tender.Amount)) ?? Guid.Empty;
        OperationsAccountPayment payment = OperationsAccountPayment.Receive(tenantId, customerId, await _numbering.NextAsync(OperationsNumberKind.AccountPayment, cancellationToken),
            currencyCode, at, tenders, balance, drawer, zelleTermsAccepted, channel, takenBy, requestKey, utcNow);
        IReadOnlyList<(OperationsInvoice Invoice, decimal Amount)> shares = OperationsAccountPayment.Allocate(payment.Total, charged);
        IReadOnlyList<IReadOnlyList<OperationsTenderDraft>> split = payment.Split(shares);
        List<OperationsPayment> parts = new();

        for (int index = 0; index < shares.Count; index++)
        {
            parts.Add(OperationsPayment.TakeOnAccount(tenantId, shares[index].Invoice, await _numbering.NextAsync(OperationsNumberKind.Payment, cancellationToken), split[index], drawer,
                zelleTermsAccepted, takenBy, payment.Id, at, utcNow));
        }

        _payments.Add(payment);
        string? language = zelleTermsAccepted ? (await _customers.GetAsync(customerId, cancellationToken))?.PreferredLanguage.Value : null;

        foreach (OperationsPayment part in parts)
        {
            // Owner, 2026-12-03 (legal package 7b): the version and fingerprint of the Zelle terms shown, in the customer's language.
            await _zelleTerms.RecordAsync(part, language, cancellationToken);
            _payments.Add(part);
        }

        return (payment, parts);
    }
}
