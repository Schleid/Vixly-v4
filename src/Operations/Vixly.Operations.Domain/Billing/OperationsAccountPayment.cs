using Vixly.Operations.Domain.Common;
using Vixly.Shared.Kernel.Domain;

namespace Vixly.Operations.Domain.Billing;

// =========================================================
// FILE: OperationsAccountPayment.cs
//
// PURPOSE:
// A payment received on a credit account (owner, 2026-11-11): any amount up to the balance, one receipt.
//
// RESPONSIBILITIES:
// - Check the payment lines: more than zero, never more than the balance, one cash line, cash handed over enough, Zelle terms
// - Say where the money goes: the invoices charged to the account, interest first, then the oldest due date (A-4)
// - Split the payment lines over those invoices, in order
//
// IMPORTANT NOTES:
// - Numbered RCP + year + six digits; the receipt lists what it paid and the balance before and after
// - The money is recorded on one invoice payment per invoice paid (OperationsPayment.TakeOnAccount): drawers, checks and reports read those
// =========================================================
public sealed class OperationsAccountPayment : OperationsEntity
{
    private readonly List<OperationsAccountPaymentTender> _tenders = new();

    private OperationsAccountPayment()
    {
        Number = string.Empty;
        CurrencyCode = string.Empty;
    }

    private OperationsAccountPayment(Guid tenantId, DateTimeOffset utcNow)
        : base(tenantId, utcNow)
    {
        Number = string.Empty;
        CurrencyCode = string.Empty;
    }

    public string Number { get; private set; }

    public Guid CustomerId { get; private set; }

    public Guid WarehouseId { get; private set; }

    public OperationsAccountPaymentChannel Channel { get; private set; }

    // None when the customer paid on the portal.
    public Guid? TakenByUserId { get; private set; }

    public DateTimeOffset TakenUtc { get; private set; }

    public string CurrencyCode { get; private set; }

    public decimal Total { get; private set; }

    // The account's balance just before (owner: the receipt shows before and after).
    public decimal BalanceBefore { get; private set; }

    public Guid RequestKey { get; private set; }

    public IReadOnlyList<OperationsAccountPaymentTender> Tenders => _tenders;

    public decimal Change => _tenders.Sum(tender => tender.Change ?? 0m);

    public static OperationsAccountPayment Receive(Guid tenantId, Guid customerId, string number, string currencyCode, Guid warehouseId, IReadOnlyList<OperationsTenderDraft> drafts,
        decimal balance, OperationsCashDrawer? drawer, bool zelleTermsAccepted, OperationsAccountPaymentChannel channel, Guid? takenBy, Guid requestKey, DateTimeOffset utcNow)
    {
        ArgumentNullException.ThrowIfNull(drafts);
        ArgumentException.ThrowIfNullOrWhiteSpace(number);
        List<OperationsTenderDraft> parts = drafts.Where(draft => draft.Amount != 0m).ToList();

        if (parts.Count == 0 || parts.Count > OperationsPayment.MaxTenders || parts.Any(draft => !Enum.IsDefined(draft.Method) || draft.Amount < 0m || decimal.Round(draft.Amount, 2) != draft.Amount))
        {
            throw new DomainException(OperationsPaymentErrors.AmountInvalid);
        }

        decimal total = parts.Sum(draft => draft.Amount);

        if (total > balance)
        {
            throw new DomainException(OperationsCreditErrors.PaymentAboveBalance);
        }

        List<OperationsTenderDraft> cash = parts.Where(draft => draft.Method == OperationsPaymentMethod.Cash).ToList();

        if (cash.Count > 1)
        {
            throw new DomainException(OperationsPaymentErrors.OneCashTender);
        }

        if (cash.Count == 1)
        {
            if (drawer is not { Status: OperationsCashDrawerStatus.Open } || drawer.WarehouseId != warehouseId || drawer.UserId != takenBy)
            {
                throw new DomainException(OperationsPaymentErrors.DrawerRequired);
            }

            if (cash[0].CashGiven is { } given && (given < cash[0].Amount || decimal.Round(given, 2) != given))
            {
                throw new DomainException(OperationsPaymentErrors.CashGivenTooLow);
            }
        }

        if (parts.Any(draft => draft.Method == OperationsPaymentMethod.Zelle) && !zelleTermsAccepted)
        {
            throw new DomainException(OperationsPaymentErrors.ZelleTermsRequired);
        }

        OperationsAccountPayment payment = new(tenantId, utcNow)
        {
            Number = number,
            CustomerId = customerId,
            WarehouseId = warehouseId,
            Channel = channel,
            TakenByUserId = takenBy,
            TakenUtc = utcNow,
            CurrencyCode = currencyCode,
            Total = total,
            BalanceBefore = balance,
            RequestKey = requestKey
        };

        foreach (OperationsTenderDraft draft in parts)
        {
            payment._tenders.Add(new OperationsAccountPaymentTender(draft.Method, draft.Amount, draft.Method == OperationsPaymentMethod.Cash ? draft.CashGiven : null,
                OperationsBillingLimits.Text(draft.Reference, 60, OperationsPaymentErrors.TextInvalid)));
        }

        return payment;
    }

    // A-4: interest first (oldest first), then the charges by due date, then by the day charged and the number; the last one can be partly paid.
    public static IReadOnlyList<(OperationsInvoice Invoice, decimal Amount)> Allocate(decimal total, IEnumerable<OperationsInvoice> invoices)
    {
        ArgumentNullException.ThrowIfNull(invoices);
        List<(OperationsInvoice, decimal)> shares = new();
        decimal left = total;

        foreach (OperationsInvoice invoice in invoices
            .Where(invoice => invoice.ChargedToAccount && invoice.Owed > 0m)
            .OrderBy(invoice => invoice.Kind == OperationsInvoiceKind.Interest ? 0 : 1)
            .ThenBy(invoice => invoice.DueOn ?? DateOnly.MaxValue)
            .ThenBy(invoice => invoice.ChargedOn ?? invoice.IssuedOn)
            .ThenBy(invoice => invoice.Number, StringComparer.Ordinal))
        {
            if (left <= 0m)
            {
                break;
            }

            decimal share = Math.Min(left, invoice.Owed);
            shares.Add((invoice, share));
            left -= share;
        }

        return left > 0m ? throw new DomainException(OperationsCreditErrors.PaymentAboveBalance) : shares;
    }

    // The payment lines, in order, split over the invoices paid: the first line fills the first invoices, and so on.
    public IReadOnlyList<IReadOnlyList<OperationsTenderDraft>> Split(IReadOnlyList<(OperationsInvoice Invoice, decimal Amount)> shares)
    {
        ArgumentNullException.ThrowIfNull(shares);
        List<IReadOnlyList<OperationsTenderDraft>> parts = new();
        int line = 0;
        decimal lineLeft = _tenders.Count > 0 ? _tenders[0].Amount : 0m;

        foreach ((OperationsInvoice _, decimal amount) in shares)
        {
            List<OperationsTenderDraft> part = new();
            decimal need = amount;

            while (need > 0m && line < _tenders.Count)
            {
                decimal take = Math.Min(need, lineLeft);
                part.Add(new OperationsTenderDraft(_tenders[line].Method, take, null, _tenders[line].Reference));
                (need, lineLeft) = (need - take, lineLeft - take);

                if (lineLeft == 0m && ++line < _tenders.Count)
                {
                    lineLeft = _tenders[line].Amount;
                }
            }

            parts.Add(part);
        }

        return parts;
    }
}
