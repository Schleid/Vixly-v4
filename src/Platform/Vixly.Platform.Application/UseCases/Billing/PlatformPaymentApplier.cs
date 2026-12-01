using Vixly.Platform.Application.Security;
using Vixly.Platform.Application.UseCases.Subscriptions;
using Vixly.Platform.Domain.Billing;
using Vixly.Platform.Domain.Subscriptions;

namespace Vixly.Platform.Application.UseCases.Billing;

// =========================================================
// FILE: PlatformPaymentApplier.cs
//
// PURPOSE:
// Records a payment on an invoice and everything that follows from it, for staff and for the card provider.
//
// RESPONSIBILITIES:
// - Take a receipt number, record the payment and its history and audit, store the receipt
// - When the invoice becomes paid, announce it and activate or clear the waiting subscription
//
// IMPORTANT NOTES:
// - One place for Slice 4 hand payments and Slice 5 card payments, so both behave the same
// - The caller saves
// =========================================================
public sealed class PlatformPaymentApplier
{
    private readonly PlatformBillingAdministration _billing;

    private readonly PlatformSubscriptionAdministration _subscriptions;

    public PlatformPaymentApplier(PlatformBillingAdministration billing, PlatformSubscriptionAdministration subscriptions)
    {
        _billing = billing ?? throw new ArgumentNullException(nameof(billing));
        _subscriptions = subscriptions ?? throw new ArgumentNullException(nameof(subscriptions));
    }

    public async Task<PlatformInvoicePaymentResult> ApplyAsync(
        PlatformAuthorizationContext? context,
        PlatformInvoice invoice,
        decimal amount,
        PlatformPaymentMethod method,
        DateTimeOffset receivedUtc,
        string? reference,
        string? note,
        string? permissionCode,
        CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(invoice);

        DateTimeOffset utcNow = _billing.UtcNow;
        string receipt = await _billing.NextNumberAsync(PlatformBillingDocumentKind.Receipt, cancellationToken);
        PlatformInvoicePaymentResult result = invoice.RecordPayment(receipt, amount, method, receivedUtc, reference, note, context?.PlatformUserId, utcNow);
        _billing.Record(context, invoice, result.Event, "platform.billing.payment_recorded", permissionCode);
        await _billing.StoreReceiptDocumentAsync(invoice, result.Payment, cancellationToken);

        if (result.BecamePaid)
        {
            _billing.AnnouncePaid(invoice);

            if (invoice.PlatformSubscriptionId is Guid subscriptionId
                && await _subscriptions.Subscriptions.GetAsync(subscriptionId, cancellationToken) is { } subscription
                && await _subscriptions.Plans.GetAsync(subscription.PlatformPlanId, cancellationToken) is { } plan
                && subscription.InvoicePaid(invoice.Number, await _billing.Invoices.HasOverdueAsync(subscriptionId, invoice.Id, utcNow, cancellationToken), utcNow,
                    invoice.Kind == PlatformInvoiceKind.FirstPeriod) is { } paid)
            {
                _subscriptions.RecordChange(context, subscription, plan, paid, permissionCode, "platform.subscriptions.invoice_paid");
            }

            // Owner, 2026-11-19 (P-2, P-3): the change the company asked for applies once its invoice is paid.
            if (invoice.Kind == PlatformInvoiceKind.Change && invoice.PlatformSubscriptionId is Guid changedId
                && await _subscriptions.Subscriptions.GetAsync(changedId, cancellationToken) is { PendingChange: { } pending } changing
                && invoice.IssuedUtc >= pending.RequestedUtc
                && await _subscriptions.Plans.GetAsync(pending.TargetPlanId, cancellationToken) is { } target
                && (changing.PlatformPlanId == target.Id ? target : await _subscriptions.Plans.GetAsync(changing.PlatformPlanId, cancellationToken)) is { } before
                && changing.ApplyPendingChange(invoice.Number, before.Code, target.Code, target.Version(pending.TargetVersionId).Number, utcNow) is { } applied)
            {
                _subscriptions.RecordChange(context, changing, target, applied, permissionCode, "platform.subscriptions.changed");

                // Owner, 2026-11-27: bought during the trial: this invoice replaces the trial's own.
                if (applied.EventCode == PlatformSubscriptionEventCodes.TrialConverted)
                {
                    foreach (PlatformInvoice trial in (await _billing.Invoices.ListFirstPeriodAsync(changing.Id, cancellationToken)).Where(item => item.Status == PlatformInvoiceStatus.Issued))
                    {
                        if (trial.VoidUnpaidFirstPeriod(await _billing.NextNumberAsync(PlatformBillingDocumentKind.CreditNote, cancellationToken), PlatformInvoice.TrialReplaced, utcNow) is { } voided)
                        {
                            _billing.Record(null, trial, voided.Event, "platform.billing.invoice_voided", null);
                            await _billing.StoreCreditDocumentAsync(trial, voided.Credit, cancellationToken);
                        }
                    }
                }
            }
        }

        return result;
    }
}
