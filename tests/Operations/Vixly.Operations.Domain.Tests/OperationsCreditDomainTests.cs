using Vixly.Operations.Domain.Billing;
using Vixly.Operations.Domain.Charges;
using Vixly.Operations.Domain.Settings;
using Vixly.Shared.Kernel.Domain;

namespace Vixly.Operations.Domain.Tests;

// =========================================================
// FILE: OperationsCreditDomainTests.cs
//
// PURPOSE:
// Proves the credit account rules (Slice 5F step 2b, K-1 to K-5).
//
// RESPONSIBILITIES:
// - An account's limit, terms and state; closed only when nothing is owed
// - A charge releases the invoice and keeps it owed; above the limit it waits for another person
// - Where an account stands: owed, available, overdue, by age
// - A payment on the account: up to the balance, the oldest due date first, its lines split over the invoices (owner, 2026-11-11)
//
// IMPORTANT NOTES:
// - Pure domain; no database
// =========================================================
public sealed class OperationsCreditDomainTests
{
    private static readonly Guid Tenant = Guid.NewGuid();

    private static readonly Guid Cashier = Guid.NewGuid();

    private static readonly Guid Credit = Guid.NewGuid();

    private static readonly DateTimeOffset Now = new(2026, 10, 21, 12, 0, 0, TimeSpan.Zero);

    private static readonly DateOnly Today = new(2026, 10, 21);

    private static OperationsInvoice Invoice(decimal amount, Guid customer)
    {
        OperationsInvoiceLine[] lines = { new(OperationsChargeLineKind.Freight, null, null, null, 1, 1m, 10m, 4m, amount, 0m, 0m, OperationsTaxKind.Freight, true) };
        return OperationsInvoice.Issue(Tenant, "INV" + amount, new OperationsInvoiceDraft(OperationsInvoiceKind.Shipment, customer, Guid.NewGuid(), Guid.NewGuid(), null, "SH1", null, null, "USD", "en",
            new OperationsInvoiceParty("Galaxy Freight", null, "Miami", "C1", "Ana", null, "+1", "a@example.com"), lines, null, false, OperationsTaxRates.None, null), Today, Now);
    }

    [Fact]
    public void AnAccount_HasALimitTermsAndAState_AndClosesOnlyWhenNothingIsOwed()
    {
        Assert.Equal(OperationsCreditErrors.LimitInvalid, Assert.Throws<DomainException>(() => OperationsCreditAccount.Open(Tenant, Guid.NewGuid(), -1m, null, Credit, Now)).Error);
        Assert.Equal(OperationsCreditErrors.LimitInvalid, Assert.Throws<DomainException>(() => OperationsCreditAccount.Open(Tenant, Guid.NewGuid(), 10.001m, null, Credit, Now)).Error);
        Assert.Equal(OperationsCreditErrors.TermsInvalid, Assert.Throws<DomainException>(() => OperationsCreditAccount.Open(Tenant, Guid.NewGuid(), 100m, 400, Credit, Now)).Error);

        OperationsCreditAccount account = OperationsCreditAccount.Open(Tenant, Guid.NewGuid(), 500m, null, Credit, Now);
        Assert.Equal((OperationsCreditAccountStatus.Active, 30, 15), (account.Status, account.TermsOr(30), OperationsCreditAccount.Open(Tenant, Guid.NewGuid(), 1m, 15, Credit, Now).TermsOr(30)));

        Assert.Equal(OperationsCreditErrors.ReasonRequired, Assert.Throws<DomainException>(() => account.Change(500m, null, OperationsCreditAccountStatus.OnHold, " ", 0m, Credit, Now)).Error);
        account.Change(800m, 45, OperationsCreditAccountStatus.OnHold, "Two invoices overdue", 0m, Credit, Now);
        Assert.Equal((800m, 45, OperationsCreditAccountStatus.OnHold, "Two invoices overdue", false), (account.Limit, account.TermsDays!.Value, account.Status, account.Reason, account.IsActive));

        Assert.Equal(OperationsCreditErrors.BalanceOpen, Assert.Throws<DomainException>(() => account.Change(800m, 45, OperationsCreditAccountStatus.Closed, "Moved away", 12m, Credit, Now)).Error);
        account.Change(800m, 45, OperationsCreditAccountStatus.Active, null, 12m, Credit, Now);
        Assert.Equal((OperationsCreditAccountStatus.Active, (string?)null), (account.Status, account.Reason));
        account.Change(0m, null, OperationsCreditAccountStatus.Closed, "Moved away", 0m, Credit, Now);
        Assert.Equal(OperationsCreditAccountStatus.Closed, account.Status);
    }

    [Fact]
    public void ACharge_ReleasesTheInvoice_AndKeepsItOwed_UntilPaid()
    {
        OperationsInvoice invoice = Invoice(40m, Guid.NewGuid());
        Assert.False(invoice.Released);

        invoice.ChargeToAccount(true, Today.AddDays(30), Cashier, Now);
        Assert.Equal((OperationsPaymentState.OnAccount, true, 40m, Today.AddDays(30)), (invoice.PaymentState, invoice.Released, invoice.Owed, invoice.DueOn!.Value));
        Assert.Equal(OperationsCreditErrors.AlreadyOnAccount, Assert.Throws<DomainException>(() => invoice.ChargeToAccount(true, Today, Cashier, Now)).Error);

        // Paid at the cashier later: off the account, paid.
        OperationsCashDrawer drawer = OperationsCashDrawer.Open(Tenant, invoice.WarehouseId, Cashier, 0m, Now);
        OperationsPayment.Take(Tenant, invoice, "PAY1", new[] { new OperationsTenderDraft(OperationsPaymentMethod.Cash, 40m, null, null) }, drawer, false, Cashier, Guid.NewGuid(), Now);
        Assert.Equal((OperationsPaymentState.Paid, true, 0m), (invoice.PaymentState, invoice.Released, invoice.Owed));

        // Paid in full by Zelle: while finance checks it, the shipment stays released (review).
        OperationsInvoice zelle = Invoice(30m, Guid.NewGuid());
        zelle.ChargeToAccount(true, Today.AddDays(30), Cashier, Now);
        OperationsPayment.Take(Tenant, zelle, "PAY2", new[] { new OperationsTenderDraft(OperationsPaymentMethod.Zelle, 30m, null, "ZL1") }, null, true, Cashier, Guid.NewGuid(), Now);
        Assert.Equal((OperationsPaymentState.OnAccount, true, 0m), (zelle.PaymentState, zelle.Released, zelle.Owed));
    }

    [Fact]
    public void AboveTheLimit_TheChargeWaits_ForAnotherPersonOfTheCreditDepartment()
    {
        OperationsInvoice invoice = Invoice(40m, Guid.NewGuid());
        invoice.ChargeToAccount(false, Today.AddDays(30), Cashier, Now);
        Assert.Equal((OperationsPaymentState.AwaitingCredit, false, (DateOnly?)null), (invoice.PaymentState, invoice.Released, invoice.DueOn));

        Assert.Equal(OperationsCreditErrors.OwnRequest, Assert.Throws<DomainException>(() => invoice.DecideCharge(true, Today.AddDays(30), Cashier, Now)).Error);
        invoice.DecideCharge(true, Today.AddDays(30), Credit, Now);
        Assert.Equal((OperationsPaymentState.OnAccount, Credit), (invoice.PaymentState, invoice.AccountDecidedByUserId!.Value));
        Assert.Equal(OperationsCreditErrors.NotAwaiting, Assert.Throws<DomainException>(() => invoice.DecideCharge(false, Today, Credit, Now)).Error);

        // Paid at the cashier while waiting: nothing left to decide (review).
        OperationsInvoice paid = Invoice(20m, Guid.NewGuid());
        paid.ChargeToAccount(false, Today, Cashier, Now);
        OperationsPayment.Take(Tenant, paid, "PAY3", new[] { new OperationsTenderDraft(OperationsPaymentMethod.Cash, 20m, null, null) },
            OperationsCashDrawer.Open(Tenant, paid.WarehouseId, Cashier, 0m, Now), false, Cashier, Guid.NewGuid(), Now);
        Assert.Equal(OperationsCreditErrors.NothingOwed, Assert.Throws<DomainException>(() => paid.DecideCharge(true, Today, Credit, Now)).Error);

        OperationsInvoice refused = Invoice(10m, Guid.NewGuid());
        refused.ChargeToAccount(false, Today, Cashier, Now);
        refused.DecideCharge(false, Today, Credit, Now);
        Assert.Equal((OperationsPaymentState.Unpaid, OperationsAccountCharge.None), (refused.PaymentState, refused.OnAccount));
    }

    [Fact]
    public void AnAccount_StandsByItsOpenItems_OwedAvailableOverdueAndByAge()
    {
        Guid customer = Guid.NewGuid();
        OperationsCreditAccount account = OperationsCreditAccount.Open(Tenant, customer, 200m, null, Credit, Now);
        OperationsInvoice current = Charged(Invoice(50m, customer), Today.AddDays(10));
        OperationsInvoice late = Charged(Invoice(30m, customer), Today.AddDays(-45));
        OperationsInvoice veryLate = Charged(Invoice(20m, customer), Today.AddDays(-100));
        OperationsInvoice waiting = Invoice(25m, customer);
        waiting.ChargeToAccount(false, Today, Cashier, Now);

        OperationsCreditPosition position = OperationsCreditPosition.Of(account, new[] { current, late, veryLate, waiting }, Today);
        Assert.Equal((100m, 25m, 75m, 50m), (position.Owed, position.Awaiting, position.Available, position.Overdue));
        Assert.Equal(new[] { 50m, 0m, 30m, 0m, 20m }, position.Ages);

        Assert.Equal(0m, OperationsCreditPosition.Of(OperationsCreditAccount.Open(Tenant, customer, 50m, null, Credit, Now), new[] { current, late, veryLate }, Today).Available);
    }

    // Credit accounts (owner, 2026-11-11, A-3, A-4): a payment of any amount up to the balance, the oldest due date first, its lines split over the invoices.
    [Fact]
    public void APaymentOnTheAccount_GoesToTheOldestDueDateFirst_AndSplitsItsLines()
    {
        Guid customer = Guid.NewGuid();
        Guid warehouse = Guid.NewGuid();
        OperationsInvoice later = Charged(Invoice(60m, customer), Today.AddDays(20));
        OperationsInvoice older = Charged(Invoice(40m, customer), Today.AddDays(-5));
        OperationsInvoice notCharged = Invoice(70m, customer);
        Assert.Equal((40m, Today), (older.ChargedAmount!.Value, older.ChargedOn!.Value));
        Assert.True(older.ChargedToAccount);
        Assert.False(notCharged.ChargedToAccount);

        OperationsCashDrawer drawer = OperationsCashDrawer.Open(Tenant, warehouse, Cashier, 20m, Now);
        OperationsTenderDraft[] lines = { new(OperationsPaymentMethod.Cash, 30m, 50m, null), new(OperationsPaymentMethod.Cheque, 25m, null, "CHK 1001") };
        Assert.Equal(OperationsCreditErrors.PaymentAboveBalance, Assert.Throws<DomainException>(() => OperationsAccountPayment.Receive(Tenant, customer, "RCP1", "USD", warehouse, lines, 50m, drawer,
            false, OperationsAccountPaymentChannel.Staff, Cashier, Guid.NewGuid(), Now)).Error);
        Assert.Equal(OperationsPaymentErrors.DrawerRequired, Assert.Throws<DomainException>(() => OperationsAccountPayment.Receive(Tenant, customer, "RCP1", "USD", Guid.NewGuid(), lines, 100m,
            drawer, false, OperationsAccountPaymentChannel.Staff, Cashier, Guid.NewGuid(), Now)).Error);
        Assert.Equal(OperationsPaymentErrors.ZelleTermsRequired, Assert.Throws<DomainException>(() => OperationsAccountPayment.Receive(Tenant, customer, "RCP1", "USD", warehouse,
            new[] { new OperationsTenderDraft(OperationsPaymentMethod.Zelle, 10m, null, null) }, 100m, null, false, OperationsAccountPaymentChannel.Staff, Cashier, Guid.NewGuid(), Now)).Error);

        OperationsAccountPayment payment = OperationsAccountPayment.Receive(Tenant, customer, "RCP1", "USD", warehouse, lines, 100m, drawer, false, OperationsAccountPaymentChannel.Staff, Cashier,
            Guid.NewGuid(), Now);
        Assert.Equal((55m, 100m, 20m), (payment.Total, payment.BalanceBefore, payment.Change));

        IReadOnlyList<(OperationsInvoice Invoice, decimal Amount)> shares = OperationsAccountPayment.Allocate(payment.Total, new[] { later, notCharged, older });
        Assert.Equal(new[] { (older.Id, 40m), (later.Id, 15m) }, shares.Select(share => (share.Invoice.Id, share.Amount)));
        Assert.Equal(OperationsCreditErrors.PaymentAboveBalance, Assert.Throws<DomainException>(() => OperationsAccountPayment.Allocate(101m, new[] { later, older })).Error);

        IReadOnlyList<IReadOnlyList<OperationsTenderDraft>> split = payment.Split(shares);
        Assert.Equal(new[] { (OperationsPaymentMethod.Cash, 30m), (OperationsPaymentMethod.Cheque, 10m) }, split[0].Select(part => (part.Method, part.Amount)));
        Assert.Equal(new[] { (OperationsPaymentMethod.Cheque, 15m) }, split[1].Select(part => (part.Method, part.Amount)));

        OperationsPayment first = OperationsPayment.TakeOnAccount(Tenant, older, "PAY1", split[0], drawer, false, Cashier, payment.Id, warehouse, Now);
        OperationsPayment second = OperationsPayment.TakeOnAccount(Tenant, later, "PAY2", split[1], drawer, false, Cashier, payment.Id, warehouse, Now);
        Assert.Equal((0m, 45m, 50m), (older.Owed, later.Owed, drawer.Expected));
        Assert.Equal((payment.Id, payment.Id), (first.AccountPaymentId!.Value, second.AccountPaymentId!.Value));
        Assert.Equal(OperationsPaymentErrors.AmountInvalid, Assert.Throws<DomainException>(() => OperationsPayment.TakeOnAccount(Tenant, notCharged, "PAY3",
            new[] { new OperationsTenderDraft(OperationsPaymentMethod.Cheque, 5m, null, null) }, null, false, Cashier, payment.Id, warehouse, Now)).Error);
    }

    // The credit contract (owner, 2026-11-11, section 8): a new account waits for the signature; new figures wait too, a lower limit applies at once.
    [Fact]
    public void AnAccount_WaitsForTheSignature_AndNewFiguresWaitUntilSigned()
    {
        OperationsCreditContract contract = OperationsCreditContract.Upload(Tenant, 1, "en.pdf", null, "es.pdf", false, Credit, Now);
        Assert.Equal(("es", "es.pdf"), contract.FileFor("es"));
        Assert.Equal(("en", "en.pdf"), contract.FileFor("fr"));
        Assert.Equal(OperationsCreditErrors.ContractFileInvalid, Assert.Throws<DomainException>(() => OperationsCreditContract.Upload(Tenant, 1, null, null, null, false, Credit, Now)).Error);
        Assert.False(OperationsCreditContract.LooksLikePdf(System.Text.Encoding.ASCII.GetBytes(new string('x', 200))));
        Assert.True(OperationsCreditContract.LooksLikePdf(System.Text.Encoding.ASCII.GetBytes("%PDF-1.7\n" + new string(' ', 100) + "\n%%EOF\n")));

        OperationsCreditAccount account = OperationsCreditAccount.Open(Tenant, Guid.NewGuid(), 1000m, 30, Credit, Now, signature: true);
        Assert.Equal((OperationsCreditAccountStatus.AwaitingSignature, false, true), (account.Status, account.IsActive, account.AwaitsSignature));
        Assert.Equal(OperationsCreditErrors.NotActive, Assert.Throws<DomainException>(() => account.Change(1000m, 30, OperationsCreditAccountStatus.Active, null, 0m, Credit, Now, true)).Error);
        Assert.Equal(OperationsCreditErrors.SignatureInvalid, Assert.Throws<DomainException>(() =>
            OperationsCreditSignature.Sign(Tenant, account, contract, "en", 1000m, 30, null, null, "Ana", false, null, null, Now)).Error);

        OperationsCreditSignature signature = OperationsCreditSignature.Sign(Tenant, account, contract, "en", 1000m, 30, null, null, " Ana Pierre ", true, "203.0.113.9", "Browser", Now);
        account.Signed(signature.Id, Now);
        Assert.Equal((OperationsCreditAccountStatus.Active, false, "Ana Pierre"), (account.Status, account.AwaitsSignature, signature.TypedName));
        Assert.Equal(OperationsCreditErrors.NothingToSign, Assert.Throws<DomainException>(() => account.Signed(signature.Id, Now)).Error);

        // A higher limit waits for the signature; the account keeps its signed figures meanwhile.
        account.Change(2000m, 45, OperationsCreditAccountStatus.Active, null, 0m, Credit, Now, true);
        Assert.Equal((1000m, 30, true, 2000m, 45), (account.Limit, account.TermsDays!.Value, account.AwaitsSignature, account.FiguresToSign.Limit, account.FiguresToSign.TermsDays!.Value));
        account.Signed(Guid.NewGuid(), Now);
        Assert.Equal((2000m, 45, false), (account.Limit, account.TermsDays!.Value, account.HasPendingTerms));

        // A lower limit applies at once, and is still sent for signature.
        account.Change(500m, 45, OperationsCreditAccountStatus.Active, null, 0m, Credit, Now, true);
        Assert.Equal((500m, true, false), (account.Limit, account.AwaitsSignature, account.HasPendingTerms));

        // Without a contract, as before: at once.
        OperationsCreditAccount old = OperationsCreditAccount.Open(Tenant, Guid.NewGuid(), 100m, null, Credit, Now);
        old.Change(300m, 10, OperationsCreditAccountStatus.Active, null, 0m, Credit, Now);
        Assert.Equal((300m, 10, false, OperationsCreditAccountStatus.Active), (old.Limit, old.TermsDays!.Value, old.AwaitsSignature, old.Status));
    }

    // Interest (owner, 2026-11-11, A-8): the design's example; the minimum when the month's interest is below it.
    [Fact]
    public void Interest_IsCountedDayByDay_OnTheOverduePart_WithAMinimum()
    {
        DateOnly october = new(2026, 10, 1);
        OperationsInterestCharge[] charges =
        {
            new(new DateOnly(2026, 10, 5), _ => 2500m),
            new(new DateOnly(2026, 10, 20), _ => 1000m),
            new(new DateOnly(2026, 11, 3), _ => 9999m)
        };
        // 32.0548 + 5.4247, the month rounded once (the design rounded each charge: 37.47).
        Assert.Equal(37.48m, OperationsInterest.ForMonth(charges, october, 1.5m, null));
        Assert.Equal(37.48m, OperationsInterest.ForMonth(charges, october, 1.5m, 1m));
        Assert.Equal(1.00m, OperationsInterest.ForMonth(new[] { new OperationsInterestCharge(new DateOnly(2026, 9, 30), _ => 40m) }, october, 1.5m, 1m));
        Assert.Equal(0m, OperationsInterest.ForMonth(new[] { new OperationsInterestCharge(new DateOnly(2026, 9, 30), _ => 0m) }, october, 1.5m, 1m));

        // Paid on the 10th: interest only until then on what was owed each day.
        Assert.Equal(decimal.Round(2500m * OperationsInterest.DailyRate(1.5m) * 4m + 37.47m * OperationsInterest.DailyRate(1.5m) * 22m, 2),
            OperationsInterest.ForMonth(new[] { new OperationsInterestCharge(new DateOnly(2026, 10, 5), day => day.Day < 10 ? 2500m : 37.47m) }, october, 1.5m, null));

        OperationsTenantSettings settings = OperationsTenantSettings.CreateDefault(Tenant, Now);
        Assert.Equal(OperationsCreditErrors.SettingsInvalid, Assert.Throws<DomainException>(() => settings.ChangeInterest(true, null, null, Now)).Error);
        Assert.Equal(OperationsCreditErrors.SettingsInvalid, Assert.Throws<DomainException>(() => settings.ChangeInterest(true, 12m, null, Now)).Error);
        settings.ChangeInterest(true, 1.5m, 0m, Now);
        Assert.Equal((true, 1.5m, (decimal?)null), (settings.ChargeInterest, settings.InterestMonthlyRate!.Value, settings.InterestMinimum));
    }

    private static OperationsInvoice Charged(OperationsInvoice invoice, DateOnly due)
    {
        invoice.ChargeToAccount(true, due, Cashier, Now);
        return invoice;
    }

    [Fact]
    public void TheCompany_SetsItsTerms_WhatAChargeAboveTheLimitDoes_AndTheMonthlyStatement()
    {
        OperationsTenantSettings settings = OperationsTenantSettings.CreateDefault(Tenant, Now);
        Assert.Equal((30, OperationsCreditOverLimit.Refuse, true), (settings.CreditTermsDays, settings.CreditOverLimit, settings.CreditStatements));

        settings.ChangeCredit(15, OperationsCreditOverLimit.AskCreditDepartment, false, Now);
        Assert.Equal((15, OperationsCreditOverLimit.AskCreditDepartment, false), (settings.CreditTermsDays, settings.CreditOverLimit, settings.CreditStatements));
        Assert.Equal(OperationsCreditErrors.SettingsInvalid, Assert.Throws<DomainException>(() => settings.ChangeCredit(-1, OperationsCreditOverLimit.Refuse, true, Now)).Error);
    }
}
