using Vixly.Platform.Application.Messaging;
using Vixly.Platform.Application.Security;
using Vixly.Platform.Application.Tests.Fakes;
using Vixly.Platform.Application.UseCases.Billing;
using Vixly.Platform.Application.UseCases.Billing.RecordPlatformPayment;
using Vixly.Platform.Application.UseCases.Subscriptions;
using Vixly.Platform.Domain.Billing;
using Vixly.Platform.Domain.Messaging;
using Vixly.Platform.Domain.Subscriptions;
using Vixly.Platform.Domain.Tenants;
using Vixly.Shared.Kernel.ValueObjects;

namespace Vixly.Platform.Application.Tests;

// =========================================================
// FILE: PlatformTrialBillingTests.cs
//
// PURPOSE:
// Proves the trial's invoice (owner, 2026-11-27): issued when the trial starts, due when it ends, following the trial.
//
// RESPONSIBILITIES:
// - Issued at the start, due at the trial's end; moved when the trial is extended; issued again after a change; voided on cancel
// - Paid during the trial: the paid period starts when the trial ends, and nothing is billed again
// - Bought during the trial: due at once, the trial ends when paid, the trial's invoice is voided
// - A trial that ended before the rule: billed as before, full access until its invoice is due
// - The reminder a few days before the due date, once
//
// IMPORTANT NOTES:
// - The handler is called directly with the message the subscription would write
// =========================================================
public sealed class PlatformTrialBillingTests
{
    private readonly SubscriptionTestKit _kit = new();

    private readonly FakeBillingStore _billing = new();

    public PlatformTrialBillingTests()
    {
        _billing.Profile = PlatformCompanyProfile.Create(
            PlatformCompanyDetails.Create("TechCrafters Inc.", "Vixly", EmailAddress.Create("billing@vixly.example"), PhoneNumber.Create("+1 305 555 0100"),
                PlatformPostalAddress.Create("100 Biscayne Blvd", null, "Miami", "FL", "33132", "US")),
            null, null, Guid.NewGuid(), _kit.Now);
        PlatformBillingSettings settings = PlatformBillingSettings.Create(_kit.Now);
        settings.Update(14, "INV", "CN", "RCT", PlatformPaperSize.A4, true, new Dictionary<Vixly.Shared.Kernel.Localization.LanguageCode, (string?, string?)>(), Guid.NewGuid(), _kit.Now);
        _billing.Settings = settings;
    }

    private PlatformBillingAdministration Billing() => new(
        _kit.Tenants.Gate(),
        new PlatformStepUpGuard(_kit.Tenants.Store, _kit.Tenants.Clock),
        _kit.Tenants.Store,
        _billing,
        _billing,
        _billing,
        _kit.Tenants.Audit(),
        _kit.Tenants.Outbox(),
        _kit.Tenants.Clock);

    private async Task BillAsync(PlatformSubscription subscription, PlatformPlan plan, PlatformSubscriptionEvent change, decimal chargeNow = 0m)
    {
        PlatformBillingAdministration billing = Billing();
        PlatformSubscriptionStatusBillingHandler handler = new(_kit.Store, _kit.Store, _kit.Tenants.Tenants, billing, new PlatformInvoiceIssuer(billing), _kit.Tenants.Store);
        _kit.Tenants.Outbox().Write(PlatformSubscriptionAdministration.MessageTypeFor(change.EventCode), subscription.PlatformTenantId,
            PlatformSubscriptionAdministration.Message(subscription, plan, change, chargeNow));
        await handler.HandleAsync(_kit.Tenants.Tenants.Outbox.Last(), CancellationToken.None);
    }

    private (PlatformPlan Plan, PlatformSubscription Subscription, PlatformSubscriptionEvent Started) Trial()
    {
        PlatformTenant tenant = _kit.Tenants.Tenant();
        PlatformPlan plan = _kit.Plan(monthly: 10m);
        PlatformSubscriptionStart start = PlatformSubscription.Start(tenant.Id, plan, PlatformSubscriptionTerm.Monthly, 3, 10, true, null, _kit.Now);
        _kit.Store.Subscriptions.Add(start.Subscription);
        return (plan, start.Subscription, start.Event);
    }

    private Task<RecordPlatformPaymentResponse> PayAsync(PlatformInvoice invoice) =>
        new RecordPlatformPaymentUseCase(Billing(), _kit.Subscriptions(), _kit.Tenants.Store).ExecuteAsync(
            _kit.Staff(PlatformPermissions.BillingRecordPayments),
            new RecordPlatformPaymentRequest { PlatformInvoiceId = invoice.Id, Amount = invoice.Balance, Method = PlatformPaymentMethod.BankTransfer, ReceivedUtc = _kit.Tenants.Clock.UtcNow, Reference = "WIRE" },
            CancellationToken.None);

    [Fact]
    public async Task TheTrialsInvoice_IsIssuedAtTheStart_AndFollowsTheTrial()
    {
        (PlatformPlan plan, PlatformSubscription subscription, PlatformSubscriptionEvent started) = Trial();

        await BillAsync(subscription, plan, started);
        await BillAsync(subscription, plan, started);

        PlatformInvoice first = Assert.Single(_billing.Invoices);
        Assert.Equal((PlatformInvoiceKind.FirstPeriod, subscription.TrialEndsUtc!.Value), (first.Kind, first.DueUtc));
        Assert.Equal(30m + 50m, first.NetTotal);
        Assert.Equal(subscription.TrialEndsUtc, subscription.PaymentDueUtc);
        Assert.Equal(PlatformSubscriptionAccess.Full, subscription.AccessAt(_kit.Now.AddDays(1), new PlatformSubscriptionAccessRules(TimeSpan.FromDays(7), null)));
        Assert.Contains(_kit.Tenants.Tenants.Outbox, message => message.Type == PlatformMessageTypes.BillingDocumentIssued);

        // Extended: the invoice moves with the trial.
        DateTimeOffset longer = _kit.Now.AddDays(40);
        await BillAsync(subscription, plan, subscription.ExtendTrial(longer, "Pilot", Guid.NewGuid(), _kit.Now.AddDays(1)));
        Assert.Equal(longer, first.DueUtc);

        // Changed by staff: the invoice is issued again for the new licences, still due when the trial ends.
        PlatformSubscriptionQuote quote = subscription.Quote(plan, plan, PlatformSubscriptionTerm.Monthly, 4, 10, 0, _kit.Now.AddDays(2));
        await BillAsync(subscription, plan, subscription.Apply(quote, plan.Code, Guid.NewGuid(), _kit.Now.AddDays(2)));
        Assert.Equal(PlatformInvoiceStatus.Void, first.Status);
        PlatformInvoice second = Assert.Single(_billing.Invoices, invoice => invoice.Status == PlatformInvoiceStatus.Issued);
        Assert.Equal((40m + 50m, longer), (second.NetTotal, second.DueUtc));

        // Cancelled during the trial: nothing is owed.
        await BillAsync(subscription, plan, subscription.RequestCancellation("Not for us", null, _kit.Now.AddDays(3)));
        Assert.All(_billing.Invoices, invoice => Assert.Equal(PlatformInvoiceStatus.Void, invoice.Status));
        Assert.Contains(_billing.Invoices.SelectMany(invoice => invoice.Credits), credit => credit.Reason == PlatformInvoice.TrialCancelled);
    }

    [Fact]
    public async Task PaidDuringTheTrial_ThePeriodStartsWhenItEnds_AndNothingIsBilledAgain()
    {
        (PlatformPlan plan, PlatformSubscription subscription, PlatformSubscriptionEvent started) = Trial();
        await BillAsync(subscription, plan, started);
        PlatformInvoice invoice = Assert.Single(_billing.Invoices);
        DateTimeOffset trialEnd = subscription.TrialEndsUtc!.Value;

        _kit.Tenants.Clock.Advance(TimeSpan.FromDays(5));
        Assert.True((await PayAsync(invoice)).Succeeded);
        Assert.Equal(PlatformSubscriptionStatus.Trialing, subscription.Status);
        Assert.NotNull(subscription.PaidAheadUtc);

        PlatformSubscriptionEvent converted = subscription.ExpireTrialIfDue(trialEnd.AddMinutes(10))!;
        await BillAsync(subscription, plan, converted);

        Assert.Equal((PlatformSubscriptionStatus.Active, trialEnd), (subscription.Status, subscription.PeriodStartUtc));
        Assert.Single(_billing.Invoices);
    }

    [Fact]
    public async Task BoughtDuringTheTrial_IsDueAtOnce_AndReplacesTheTrialsInvoice_WhenPaid()
    {
        (PlatformPlan plan, PlatformSubscription subscription, PlatformSubscriptionEvent started) = Trial();
        await BillAsync(subscription, plan, started);
        PlatformInvoice trialInvoice = Assert.Single(_billing.Invoices);

        PlatformSubscriptionQuote quote = subscription.Quote(plan, plan, PlatformSubscriptionTerm.Monthly, 6, 10, 0, _kit.Now, byCompany: true);
        await BillAsync(subscription, plan, subscription.Apply(quote, plan.Code, null, _kit.Now, payFirst: true), quote.ChargeNow);

        PlatformInvoice bought = Assert.Single(_billing.Invoices, invoice => invoice.Kind == PlatformInvoiceKind.Change);
        Assert.Equal((60m + 50m, bought.IssuedUtc), (bought.NetTotal, bought.DueUtc));
        Assert.Equal((PlatformSubscriptionStatus.Trialing, 3), (subscription.Status, subscription.Licences));

        Assert.True((await PayAsync(bought)).Succeeded);

        Assert.Equal((PlatformSubscriptionStatus.Active, 6), (subscription.Status, subscription.Licences));
        Assert.Equal(PlatformInvoiceStatus.Void, trialInvoice.Status);
        Assert.Equal(PlatformInvoice.TrialReplaced, Assert.Single(trialInvoice.Credits).Reason);
    }

    [Fact]
    public async Task ATrialThatStartedBeforeTheRule_IsBilledAtItsEnd_WithFullAccessUntilItsInvoiceIsDue()
    {
        (PlatformPlan plan, PlatformSubscription subscription, _) = Trial();
        DateTimeOffset trialEnd = subscription.TrialEndsUtc!.Value;
        _kit.Tenants.Clock.Advance(trialEnd - _kit.Now);

        await BillAsync(subscription, plan, subscription.ExpireTrialIfDue(trialEnd)!);

        PlatformInvoice invoice = Assert.Single(_billing.Invoices);
        Assert.Equal(trialEnd.AddDays(14), invoice.DueUtc);
        Assert.Equal(invoice.DueUtc, subscription.PaymentDueUtc);
        Assert.Equal(PlatformSubscriptionAccess.Full, subscription.AccessAt(trialEnd.AddDays(10), new PlatformSubscriptionAccessRules(TimeSpan.FromDays(7), null)));
    }

    [Fact]
    public async Task TheReminder_GoesOnceAFewDaysBeforeTheDueDate()
    {
        (PlatformPlan plan, PlatformSubscription subscription, PlatformSubscriptionEvent started) = Trial();
        await BillAsync(subscription, plan, started);
        PlatformBillingClock Clock() => new(Billing(), _kit.Subscriptions(), _kit.Tenants.Store);
        int Reminders() => _kit.Tenants.Tenants.Outbox.Count(message => message.Type == PlatformMessageTypes.BillingDocumentIssued
            && PlatformOutboxWriter.Read<PlatformBillingDocumentIssued>(message).Reminder);

        _kit.Tenants.Clock.Advance(subscription.TrialEndsUtc!.Value.AddDays(-4) - _kit.Now);
        await Clock().ProcessOverdueAsync(CancellationToken.None);
        Assert.Equal(0, Reminders());

        _kit.Tenants.Clock.Advance(TimeSpan.FromDays(2));
        await Clock().ProcessOverdueAsync(CancellationToken.None);
        await Clock().ProcessOverdueAsync(CancellationToken.None);
        Assert.Equal(1, Reminders());
    }
}
