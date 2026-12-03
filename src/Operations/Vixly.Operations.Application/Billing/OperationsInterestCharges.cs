using System.Globalization;
using Vixly.Operations.Application.Ports;
using Vixly.Operations.Application.Settings;
using Vixly.Operations.Domain.Billing;
using Vixly.Operations.Domain.Charges;
using Vixly.Operations.Domain.Locations;
using Vixly.Operations.Domain.Settings;
using OperationsInvoice = Vixly.Operations.Domain.Billing.OperationsInvoice;

namespace Vixly.Operations.Application.Billing;

// =========================================================
// FILE: OperationsInterestCharges.cs
//
// PURPOSE:
// Charges a month's interest to credit accounts, on the 1st (company's day) for the month before (credit accounts, owner, 2026-11-11, A-8, A-9).
//
// RESPONSIBILITIES:
// - Each account once per month: the rate and minimum of the account terms the customer signed, never the company's current ones
// - Day by day over the month: what was still owed on each overdue charge at the end of the day
// - The interest as its own invoice "Interest for October 2026", charged to the account and due at once
//
// IMPORTANT NOTES:
// - No signed rate, no interest, even when the company turns interest on
// - Interest is never counted on interest
// - Run every hour by the statement worker; each account is marked with the month worked out
// =========================================================
public sealed class OperationsInterestCharges
{
    private const int Batch = 500;

    private readonly IOperationsCreditRepository _credit;

    private readonly IOperationsPaymentRepository _payments;

    private readonly IOperationsBillingRepository _billing;

    private readonly IOperationsSettingsRepository _settings;

    private readonly OperationsNumbering _numbering;

    private readonly IOperationsUnitOfWork _unitOfWork;

    public OperationsInterestCharges(IOperationsCreditRepository credit, IOperationsPaymentRepository payments, IOperationsBillingRepository billing, IOperationsSettingsRepository settings,
        OperationsNumbering numbering, IOperationsUnitOfWork unitOfWork)
    {
        _credit = credit ?? throw new ArgumentNullException(nameof(credit));
        _payments = payments ?? throw new ArgumentNullException(nameof(payments));
        _billing = billing ?? throw new ArgumentNullException(nameof(billing));
        _settings = settings ?? throw new ArgumentNullException(nameof(settings));
        _numbering = numbering ?? throw new ArgumentNullException(nameof(numbering));
        _unitOfWork = unitOfWork ?? throw new ArgumentNullException(nameof(unitOfWork));
    }

    // The number of interest invoices charged.
    public async Task<int> ChargeAsync(Guid tenantId, DateTimeOffset utcNow, CancellationToken cancellationToken)
    {
        OperationsTenantSettings settings = await _settings.FindAsync(cancellationToken) ?? OperationsTenantSettings.CreateDefault(tenantId, utcNow);
        DateOnly today = OperationsCreditBook.Today(settings, utcNow);
        DateOnly firstDay = new DateOnly(today.Year, today.Month, 1).AddMonths(-1);
        string month = firstDay.ToString("yyyy-MM", CultureInfo.InvariantCulture);
        int charged = 0;

        foreach (OperationsCreditAccount account in (await _credit.ListOpenAccountsAsync(10_000, cancellationToken))
            .Where(account => account.SignatureId is not null && string.CompareOrdinal(account.InterestMonth ?? string.Empty, month) < 0).Take(Batch))
        {
            account.InterestWorkedOut(month, utcNow);

            if (await _credit.GetSignatureAsync(account.SignatureId!.Value, cancellationToken) is not { InterestRate: { } rate } signature
                || await InterestAsync(account.CustomerId, firstDay, rate, signature.InterestMinimum, DateOnly.FromDateTime(signature.SignedUtc.UtcDateTime), cancellationToken)
                    is not ({ } amount, { } latest) || amount <= 0m)
            {
                continue;
            }

            OperationsInvoiceLine line = new(OperationsChargeLineKind.Interest, null, month, null, null, 1m, null, amount, amount, 0m, 0m, OperationsTaxKind.Charges, false);
            OperationsInvoiceDraft draft = new(OperationsInvoiceKind.Interest, account.CustomerId, latest.WarehouseId, null, null, "INT-" + month, null, null, latest.CurrencyCode,
                latest.Language, latest.Party, new[] { line }, null, false, OperationsTaxRates.None, null);
            OperationsInvoice invoice = OperationsInvoice.Issue(tenantId, await _numbering.NextAsync(OperationsNumberKind.Invoice, cancellationToken), draft, today, utcNow);
            invoice.ChargeToAccount(true, today, Guid.Empty, utcNow);
            _billing.Add(invoice);
            charged++;
        }

        await _unitOfWork.SaveChangesAsync(cancellationToken);
        return charged;
    }

    // The month's interest and the newest charge (whose warehouse, language and parties the interest invoice takes); none when nothing was overdue.
    // Only the days from the signature on: interest comes from the signed terms (A-9).
    private async Task<(decimal? Amount, OperationsInvoice? Latest)> InterestAsync(Guid customerId, DateOnly firstDay, decimal rate, decimal? minimum, DateOnly signedOn,
        CancellationToken cancellationToken)
    {
        DateOnly lastDay = firstDay.AddMonths(1).AddDays(-1);
        IReadOnlyList<OperationsInvoice> charges = await _credit.ListChargesForInterestAsync(customerId, lastDay,
            new DateTimeOffset(firstDay.ToDateTime(TimeOnly.MinValue), TimeSpan.Zero).AddDays(-1), cancellationToken);

        if (charges.Count == 0)
        {
            return (null, null);
        }

        List<OperationsInterestCharge> overdue = new();

        foreach (OperationsInvoice invoice in charges)
        {
            // What it owes now, plus what was paid after a day: what it still owed that day (never more than was charged).
            IReadOnlyList<(DateOnly Day, decimal Amount)> paid = (await _payments.ListInvoicePaymentsAsync(invoice.Id, cancellationToken))
                .Select(payment => (DateOnly.FromDateTime(payment.TakenUtc.UtcDateTime),
                    payment.Tenders.Where(tender => tender.Status != OperationsTenderStatus.NotReceived).Sum(tender => tender.Amount)))
                .ToList();
            decimal owedNow = Math.Max(0m, invoice.Owed);
            decimal ceiling = invoice.ChargedAmount ?? invoice.Total;
            DateOnly from = invoice.DueOn!.Value < signedOn.AddDays(-1) ? signedOn.AddDays(-1) : invoice.DueOn.Value;
            overdue.Add(new OperationsInterestCharge(from, day => Math.Min(ceiling, owedNow + paid.Where(item => item.Day > day).Sum(item => item.Amount))));
        }

        return (OperationsInterest.ForMonth(overdue, firstDay, rate, minimum), charges.MaxBy(invoice => invoice.IssuedOn));
    }
}
