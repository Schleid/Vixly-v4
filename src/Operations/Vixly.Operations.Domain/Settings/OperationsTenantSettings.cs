using Vixly.Operations.Domain.Common;
using Vixly.Shared.Kernel.Domain;

namespace Vixly.Operations.Domain.Settings;

// =========================================================
// FILE: OperationsTenantSettings.cs
//
// PURPOSE:
// The tenant's working settings (Slice 1E; design section 2).
//
// RESPONSIBILITIES:
// - Billing currency, display units, payment gate, delivery modes, staff security and number prefixes
// - Refuse a currency change once an invoice exists (ADR-0018)
//
// IMPORTANT NOTES:
// - One row per tenant; defaults until the first save
// - Weights and dimensions are always stored in kilograms and centimetres (D-O8)
// =========================================================
public sealed class OperationsTenantSettings : OperationsEntity
{
    public const string DefaultCurrency = "USD";

    private OperationsTenantSettings()
    {
        CurrencyCode = DefaultCurrency;
        ShipmentPrefix = "SH";
        ReceivingPrefix = "RC";
        InvoicePrefix = "INV";
        PaymentPrefix = "PAY";
        CustomerPrefix = "C";
        ParcelPrefix = "PK";
        SupplyOrderPrefix = "SO";
        CreditNotePrefix = "CN";
        BundlePrefix = "BD";
        BoxPrefix = "CB";
        DispatchPrefix = "DSP";
        InspectionPercent = DefaultInspectionPercent;
        UnclaimedDays = Vixly.Operations.Domain.Holds.OperationsHoldLimits.DefaultUnclaimedDays;
    }

    private OperationsTenantSettings(Guid tenantId, DateTimeOffset createdUtc)
        : base(tenantId, createdUtc)
    {
        PrivacyBeforeSignUp = true;
        CurrencyCode = DefaultCurrency;
        WeightUnit = OperationsWeightUnit.Kilogram;
        DimensionUnit = OperationsDimensionUnit.Centimetre;
        DeliveryModes = OperationsDeliveryModes.Pickup;
        ShipmentPrefix = "SH";
        ReceivingPrefix = "RC";
        InvoicePrefix = "INV";
        PaymentPrefix = "PAY";
        CustomerPrefix = "C";
        ParcelPrefix = "PK";
        SupplyOrderPrefix = "SO";
        CreditNotePrefix = "CN";
        BundlePrefix = "BD";
        BoxPrefix = "CB";
        DispatchPrefix = "DSP";
        InspectionPercent = DefaultInspectionPercent;
        UnclaimedDays = Vixly.Operations.Domain.Holds.OperationsHoldLimits.DefaultUnclaimedDays;
    }

    // The random share of compliance inspection, in percent (Slice 3C, D-R4).
    public const int DefaultInspectionPercent = 5;

    public string CurrencyCode { get; private set; }

    public OperationsWeightUnit WeightUnit { get; private set; }

    public OperationsDimensionUnit DimensionUnit { get; private set; }

    // Paid first unless the tenant allows Collect or credit (ADR-0018).
    public bool AllowCollect { get; private set; }

    public bool AllowCredit { get; private set; }

    public OperationsDeliveryModes DeliveryModes { get; private set; }

    // Slice 4B: the company's IANA time zone; new prices start at midnight there.
    public string? TimeZone { get; private set; }

    // Slice 11 (owner, 2026-10-22: on time is a company setting): a leg that departs more than this after its planned time is late.
    public int DispatchGraceHours { get; private set; }

    public const int DispatchGraceHoursLimit = 72;

    // No longer used (owner, 2026-11-06): Require MFA now covers every staff member. The column stays so nothing is lost.
    public bool RequireSecondFactorForAllStaff { get; private set; }

    // Require MFA (owner, 2026-10-22), the same for everyone, current and future staff (owner, 2026-11-06). Yes: every staff
    // member uses an authenticator app; whoever has none sets one up at the next sign-in. No: nobody is asked for a code.
    public bool RequireMfa { get; private set; } = true;

    // Inactivity sign-out, set by the company's security administrator (owner, 2026-10-27); it was fixed in the code.
    public int StaffIdleMinutes { get; private set; } = OperationsSettingsLimits.StaffIdleMinutesDefault;

    public int CustomerIdleMinutes { get; private set; } = OperationsSettingsLimits.CustomerIdleMinutesDefault;

    // How long before the sign-out the warning with its countdown shows, for staff and customers.
    public int IdleWarnMinutes { get; private set; } = OperationsSettingsLimits.IdleWarnMinutesDefault;

    // Slice 5D (D-6): staff may change the insurance of an open shipment, with the customer's acceptance; the company's policy (owner, 2026-10-20).
    public bool StaffMayChangeInsurance { get; private set; } = true;

    public void ChangeInsuranceAtCounter(bool staffMayChange, DateTimeOffset utcNow)
    {
        StaffMayChangeInsurance = staffMayChange;
        MarkAsModified(utcNow);
    }

    // Claims (Slice 5B step 2, owner I-2 and I-5, all optional): the amount a handler settles without approval (none: every settlement is approved),
    // and the deadline to claim per kind, in days (none: no deadline). A late claim is accepted and flagged.
    public decimal? ClaimApprovalLimit { get; private set; }

    public int? ClaimLossDays { get; private set; }

    public int? ClaimDamageDays { get; private set; }

    public int? ClaimShortageDays { get; private set; }

    public int? ClaimDelayDays { get; private set; }

    // Claims step 3 (owner, 2026-11-08): whether customers may open claims on the portal; off until the company turns it on.
    // Customers always see, and answer, the claims staff opened for them.
    public bool ClaimsOnPortal { get; private set; }

    public void ChangeClaims(decimal? approvalLimit, int? lossDays, int? damageDays, int? shortageDays, int? delayDays, bool claimsOnPortal, DateTimeOffset utcNow)
    {
        if (approvalLimit is < 0 or > Vixly.Operations.Domain.Claims.OperationsClaimLimits.MaxAmount
            || new[] { lossDays, damageDays, shortageDays, delayDays }.Any(days => days is < 1 or > Vixly.Operations.Domain.Claims.OperationsClaimLimits.MaxDeadlineDays))
        {
            throw new DomainException(Vixly.Operations.Domain.Claims.OperationsClaimErrors.SettingsInvalid);
        }

        (ClaimApprovalLimit, ClaimLossDays, ClaimDamageDays, ClaimShortageDays, ClaimDelayDays, ClaimsOnPortal) = (approvalLimit, lossDays, damageDays, shortageDays, delayDays, claimsOnPortal);
        MarkAsModified(utcNow);
    }

    public int? ClaimDays(Vixly.Operations.Domain.Claims.OperationsClaimKind kind) => kind switch
    {
        Vixly.Operations.Domain.Claims.OperationsClaimKind.Loss => ClaimLossDays,
        Vixly.Operations.Domain.Claims.OperationsClaimKind.Damage => ClaimDamageDays,
        Vixly.Operations.Domain.Claims.OperationsClaimKind.Shortage => ClaimShortageDays,
        _ => ClaimDelayDays
    };

    // Slice 5E (S-9): whether the company counts its supplies stock, and what the counter does when an item has none left.
    public bool CountSupplyStock { get; private set; } = true;

    public Vixly.Operations.Domain.Supplies.OperationsSupplyStockOut SupplyStockOut { get; private set; } = Vixly.Operations.Domain.Supplies.OperationsSupplyStockOut.AllowWithWarning;

    // Slice 5E (S-17): whether clerks may discount supplies, the largest discount without approval per line and per order, and whether a reason is required.
    public bool SupplyDiscountsAllowed { get; private set; } = true;

    public decimal SupplyDiscountLinePercent { get; private set; } = 10m;

    public decimal SupplyDiscountOrderPercent { get; private set; } = 10m;

    public bool SupplyDiscountReasonRequired { get; private set; } = true;

    public void ChangeSupplyDiscounts(bool allowed, decimal linePercent, decimal orderPercent, bool reasonRequired, DateTimeOffset utcNow)
    {
        if (linePercent is < 0m or >= 100m || orderPercent is < 0m or >= 100m || decimal.Round(linePercent, 2) != linePercent || decimal.Round(orderPercent, 2) != orderPercent)
        {
            throw new DomainException(Vixly.Operations.Domain.Supplies.OperationsSupplySaleErrors.DiscountInvalid);
        }

        (SupplyDiscountsAllowed, SupplyDiscountLinePercent, SupplyDiscountOrderPercent, SupplyDiscountReasonRequired) = (allowed, linePercent, orderPercent, reasonRequired);
        MarkAsModified(utcNow);
    }

    // Slice 5F (F-5, I-4 and I-10): the tax on invoices and the note at their foot.
    public string? TaxName { get; private set; }

    public string? TaxNumber { get; private set; }

    public decimal FreightTaxPercent { get; private set; }

    public decimal InsuranceTaxPercent { get; private set; }

    public decimal SuppliesTaxPercent { get; private set; }

    public decimal ChargesTaxPercent { get; private set; }

    // One tax line per kind on the invoice; otherwise a single line (default).
    public bool TaxPerKind { get; private set; }

    public string? InvoiceNoteEn { get; private set; }

    public string? InvoiceNoteFr { get; private set; }

    public string? InvoiceNoteEs { get; private set; }

    public Vixly.Operations.Domain.Billing.OperationsTaxRates TaxRates => new(FreightTaxPercent, InsuranceTaxPercent, SuppliesTaxPercent, ChargesTaxPercent);

    // The note in a language, English when that one is empty.
    public string? InvoiceNote(string? language) => language switch
    {
        "fr" => InvoiceNoteFr ?? InvoiceNoteEn,
        "es" => InvoiceNoteEs ?? InvoiceNoteEn,
        _ => InvoiceNoteEn
    };

    public void ChangeInvoicing(string? taxName, string? taxNumber, Vixly.Operations.Domain.Billing.OperationsTaxRates rates, bool taxPerKind, string? noteEn, string? noteFr, string? noteEs,
        DateTimeOffset utcNow)
    {
        ArgumentNullException.ThrowIfNull(rates);
        Vixly.Operations.Domain.Billing.OperationsTaxRates checkedRates = rates.Checked();
        Shared.Kernel.Errors.Error invalid = Vixly.Operations.Domain.Billing.OperationsBillingErrors.TextInvalid;
        TaxName = Vixly.Operations.Domain.Billing.OperationsBillingLimits.Text(taxName, Vixly.Operations.Domain.Billing.OperationsBillingLimits.TaxNameMaxLength, invalid);
        TaxNumber = Vixly.Operations.Domain.Billing.OperationsBillingLimits.Text(taxNumber, Vixly.Operations.Domain.Billing.OperationsBillingLimits.TaxNumberMaxLength, invalid);
        (FreightTaxPercent, InsuranceTaxPercent, SuppliesTaxPercent, ChargesTaxPercent, TaxPerKind) =
            (checkedRates.Freight, checkedRates.Insurance, checkedRates.Supplies, checkedRates.Charges, taxPerKind);
        InvoiceNoteEn = Vixly.Operations.Domain.Billing.OperationsBillingLimits.Text(noteEn, Vixly.Operations.Domain.Billing.OperationsBillingLimits.NoteMaxLength, invalid);
        InvoiceNoteFr = Vixly.Operations.Domain.Billing.OperationsBillingLimits.Text(noteFr, Vixly.Operations.Domain.Billing.OperationsBillingLimits.NoteMaxLength, invalid);
        InvoiceNoteEs = Vixly.Operations.Domain.Billing.OperationsBillingLimits.Text(noteEs, Vixly.Operations.Domain.Billing.OperationsBillingLimits.NoteMaxLength, invalid);
        MarkAsModified(utcNow);
    }

    // Slice 5F step 2b (K-2): the company's credit terms in days, what a charge above the limit does, and the monthly statement notice.
    public int CreditTermsDays { get; private set; } = 30;

    public Vixly.Operations.Domain.Billing.OperationsCreditOverLimit CreditOverLimit { get; private set; } = Vixly.Operations.Domain.Billing.OperationsCreditOverLimit.Refuse;

    public bool CreditStatements { get; private set; } = true;

    // Slice 8: bills are approved by someone other than who entered them (default); off, a bill counts as soon as it is entered.
    public bool BillsNeedApproval { get; private set; } = true;

    // Slice 9: the notices sent by SMS or WhatsApp to customers who chose them (owner, 2026-10-22: the company picks the events); none by default.
    public Vixly.Operations.Domain.Texts.OperationsTextNotices TextNotices { get; private set; }

    public void ChangeTextNotices(Vixly.Operations.Domain.Texts.OperationsTextNotices notices, DateTimeOffset utcNow)
    {
        const Vixly.Operations.Domain.Texts.OperationsTextNotices all = (Vixly.Operations.Domain.Texts.OperationsTextNotices)1023;
        TextNotices = notices & all;
        MarkAsModified(utcNow);
    }

    public void ChangeBills(bool needApproval, DateTimeOffset utcNow)
    {
        BillsNeedApproval = needApproval;
        MarkAsModified(utcNow);
    }

    public void ChangeCredit(int termsDays, Vixly.Operations.Domain.Billing.OperationsCreditOverLimit overLimit, bool statements, DateTimeOffset utcNow)
    {
        if (termsDays is < 0 or > Vixly.Operations.Domain.Billing.OperationsCreditAccount.MaxTermsDays || !Enum.IsDefined(overLimit))
        {
            throw new DomainException(Vixly.Operations.Domain.Billing.OperationsCreditErrors.SettingsInvalid);
        }

        (CreditTermsDays, CreditOverLimit, CreditStatements) = (termsDays, overLimit, statements);
        MarkAsModified(utcNow);
    }

    // Credit accounts (owner, 2026-11-11, A-8): interest on overdue amounts, a monthly percentage and a minimum charge (none: no minimum). Off by default.
    public bool ChargeInterest { get; private set; }

    public decimal? InterestMonthlyRate { get; private set; }

    public decimal? InterestMinimum { get; private set; }

    public const decimal MaxInterestMonthlyRate = 10m;

    public void ChangeInterest(bool charge, decimal? monthlyRate, decimal? minimum, DateTimeOffset utcNow)
    {
        if ((charge && monthlyRate is null)
            || monthlyRate is { } rate && (rate <= 0m || rate > MaxInterestMonthlyRate || decimal.Round(rate, 3) != rate)
            || minimum is { } floor && (floor < 0m || floor > 100_000m || decimal.Round(floor, 2) != floor))
        {
            throw new DomainException(Vixly.Operations.Domain.Billing.OperationsCreditErrors.SettingsInvalid);
        }

        (ChargeInterest, InterestMonthlyRate, InterestMinimum) = (charge, monthlyRate, minimum is 0m ? null : minimum);
        MarkAsModified(utcNow);
    }

    // Slice 5F (C-1): the payment methods the company accepts; cash on by default.
    public bool AcceptCash { get; private set; } = true;

    public bool AcceptZelle { get; private set; }

    public bool AcceptCheque { get; private set; }

    public bool AcceptBankTransfer { get; private set; }

    // The company's own methods by name (MonCash, Natcash...); none: not offered.
    public string? OtherMethod1 { get; private set; }

    public string? OtherMethod2 { get; private set; }

    public string? OtherMethod3 { get; private set; }

    // Zelle (P-8): the QR picture the company uploads, its tag, the email or phone enrolled, the name shown, and its terms.
    public string? ZelleQrKey { get; private set; }

    public string? ZelleTag { get; private set; }

    public string? ZelleContact { get; private set; }

    public string? ZelleName { get; private set; }

    public string? ZelleTermsEn { get; private set; }

    public string? ZelleTermsFr { get; private set; }

    public string? ZelleTermsEs { get; private set; }

    // The customer portal (owner, 2026-10-27): the electronic methods the company offers there, each with its own switch.
    // Zelle and bank transfer wait for finance; a card is paid at once. Cash and cheque are never offered there.
    public bool PortalZelle { get; private set; }

    public bool PortalBankTransfer { get; private set; }

    public bool PortalCard { get; private set; }

    // What customers are told to do for a bank transfer: the account, the bank, the reference to give.
    public string? BankTransferInstructionsEn { get; private set; }

    public string? BankTransferInstructionsFr { get; private set; }

    public string? BankTransferInstructionsEs { get; private set; }

    public string? BankTransferInstructions(string? language) => language switch
    {
        "fr" => BankTransferInstructionsFr ?? BankTransferInstructionsEn,
        "es" => BankTransferInstructionsEs ?? BankTransferInstructionsEn,
        _ => BankTransferInstructionsEn
    };

    // Shown on the portal only when switched on, accepted by the company and fully set up; the card also needs the connected account.
    public bool OffersOnPortal(Vixly.Operations.Domain.Billing.OperationsPaymentMethod method, bool cardConnected) => method switch
    {
        Vixly.Operations.Domain.Billing.OperationsPaymentMethod.Zelle =>
            PortalZelle && AcceptZelle && (ZelleTag is not null || ZelleContact is not null) && ZelleName is not null && ZelleTermsEn is not null,
        Vixly.Operations.Domain.Billing.OperationsPaymentMethod.BankTransfer => PortalBankTransfer && AcceptBankTransfer && BankTransferInstructionsEn is not null,
        Vixly.Operations.Domain.Billing.OperationsPaymentMethod.Card => PortalCard && AcceptCard && cardConnected,
        _ => false
    };

    public void ChangePortal(bool zelle, bool bankTransfer, bool card, string? bankEn, string? bankFr, string? bankEs, DateTimeOffset utcNow)
    {
        Shared.Kernel.Errors.Error invalid = Vixly.Operations.Domain.Billing.OperationsPaymentErrors.TextInvalid;
        string? Long(string? value) => Vixly.Operations.Domain.Billing.OperationsBillingLimits.Text(value, 2000, invalid);
        (BankTransferInstructionsEn, BankTransferInstructionsFr, BankTransferInstructionsEs) = (Long(bankEn), Long(bankFr), Long(bankEs));

        // Offered on the portal only once customers can be told whom to pay.
        if (zelle && ZelleName is null)
        {
            throw new DomainException(Vixly.Operations.Domain.Billing.OperationsPaymentErrors.ZelleNameRequired);
        }

        if (bankTransfer && BankTransferInstructionsEn is null)
        {
            throw new DomainException(Vixly.Operations.Domain.Billing.OperationsPaymentErrors.BankInstructionsRequired);
        }

        (PortalZelle, PortalBankTransfer, PortalCard) = (zelle, bankTransfer, card);
        MarkAsModified(utcNow);
    }

    public bool Accepts(Vixly.Operations.Domain.Billing.OperationsPaymentMethod method) => method switch
    {
        Vixly.Operations.Domain.Billing.OperationsPaymentMethod.Cash => AcceptCash,
        Vixly.Operations.Domain.Billing.OperationsPaymentMethod.Zelle => AcceptZelle,
        Vixly.Operations.Domain.Billing.OperationsPaymentMethod.Cheque => AcceptCheque,
        Vixly.Operations.Domain.Billing.OperationsPaymentMethod.BankTransfer => AcceptBankTransfer,
        Vixly.Operations.Domain.Billing.OperationsPaymentMethod.Other1 => OtherMethod1 is not null,
        Vixly.Operations.Domain.Billing.OperationsPaymentMethod.Other2 => OtherMethod2 is not null,
        Vixly.Operations.Domain.Billing.OperationsPaymentMethod.Other3 => OtherMethod3 is not null,
        Vixly.Operations.Domain.Billing.OperationsPaymentMethod.Card => AcceptCard,
        _ => false
    };

    // Slice 5F step 4: cards through the company's Stripe account; on only while the account is connected (the use case checks).
    public bool AcceptCard { get; private set; }

    public void ChangeCard(bool accept, DateTimeOffset utcNow)
    {
        AcceptCard = accept;
        MarkAsModified(utcNow);
    }

    // Owner, 2026-11-05 (E-1): employee discounts apply only while the company has them on.
    public bool EmployeeDiscounts { get; private set; }

    public void ChangeEmployeeDiscounts(bool on, DateTimeOffset utcNow)
    {
        EmployeeDiscounts = on;
        MarkAsModified(utcNow);
    }

    // Customer reviews (owner, 2026-11-03): the portal asks customers for a review only when the company turns this on.
    public bool AskForReviews { get; private set; }

    public void ChangeAskForReviews(bool ask, DateTimeOffset utcNow)
    {
        AskForReviews = ask;
        MarkAsModified(utcNow);
    }

    // The company's own name of one of its other methods.
    public string? OtherName(Vixly.Operations.Domain.Billing.OperationsPaymentMethod method) => method switch
    {
        Vixly.Operations.Domain.Billing.OperationsPaymentMethod.Other1 => OtherMethod1,
        Vixly.Operations.Domain.Billing.OperationsPaymentMethod.Other2 => OtherMethod2,
        Vixly.Operations.Domain.Billing.OperationsPaymentMethod.Other3 => OtherMethod3,
        _ => null
    };

    public string? ZelleTerms(string? language) => language switch
    {
        "fr" => ZelleTermsFr ?? ZelleTermsEn,
        "es" => ZelleTermsEs ?? ZelleTermsEn,
        _ => ZelleTermsEn
    };

    public void ChangePayments(bool cash, bool zelle, bool cheque, bool bankTransfer, string? other1, string? other2, string? other3, DateTimeOffset utcNow)
    {
        Shared.Kernel.Errors.Error named = Vixly.Operations.Domain.Billing.OperationsPaymentErrors.MethodNameInvalid;
        string?[] others = { Vixly.Operations.Domain.Billing.OperationsBillingLimits.Text(other1, 30, named), Vixly.Operations.Domain.Billing.OperationsBillingLimits.Text(other2, 30, named), Vixly.Operations.Domain.Billing.OperationsBillingLimits.Text(other3, 30, named) };

        if (others.Where(name => name is not null).Distinct(StringComparer.OrdinalIgnoreCase).Count() != others.Count(name => name is not null))
        {
            throw new DomainException(named);
        }

        // Zelle is offered only with a way to pay (a tag or an email or phone) and the terms the customer accepts (P-9).
        if (zelle && ((ZelleTag is null && ZelleContact is null) || ZelleTermsEn is null))
        {
            throw new DomainException(Vixly.Operations.Domain.Billing.OperationsPaymentErrors.ZelleIncomplete);
        }

        (AcceptCash, AcceptZelle, AcceptCheque, AcceptBankTransfer) = (cash, zelle, cheque, bankTransfer);
        (OtherMethod1, OtherMethod2, OtherMethod3) = (others[0], others[1], others[2]);
        MarkAsModified(utcNow);
    }

    // Owner, 2026-12-03 (legal package 7b): the Zelle terms are written and published under Terms and privacy; the version in effect is copied here,
    // where the payment panels, the customer screen and the portal read it.
    public void UseZelleTerms(string? termsEn, string? termsFr, string? termsEs, DateTimeOffset utcNow)
    {
        Shared.Kernel.Errors.Error invalid = Vixly.Operations.Domain.Billing.OperationsPaymentErrors.TextInvalid;
        string? Long(string? value) => Vixly.Operations.Domain.Billing.OperationsBillingLimits.Text(value, Vixly.Operations.Domain.CustomerTerms.OperationsCustomerTermsLimits.ZelleBodyMaxLength, invalid);
        (ZelleTermsEn, ZelleTermsFr, ZelleTermsEs) = (Long(termsEn), Long(termsFr), Long(termsEs));
        MarkAsModified(utcNow);
    }

    public void ChangeZelle(string? tag, string? contact, string? name, string? termsEn, string? termsFr, string? termsEs, DateTimeOffset utcNow)
    {
        Shared.Kernel.Errors.Error invalid = Vixly.Operations.Domain.Billing.OperationsPaymentErrors.TextInvalid;
        string? Short(string? value) => Vixly.Operations.Domain.Billing.OperationsBillingLimits.Text(value, 120, invalid);
        string? Long(string? value) => Vixly.Operations.Domain.Billing.OperationsBillingLimits.Text(value, 2000, invalid);
        (ZelleTag, ZelleContact, ZelleName) = (Short(tag), Short(contact), Short(name));
        (ZelleTermsEn, ZelleTermsFr, ZelleTermsEs) = (Long(termsEn), Long(termsFr), Long(termsEs));

        // Whether Zelle can be offered with these details is checked by ChangePayments, called after with the new choice.
        MarkAsModified(utcNow);
    }

    // The stored picture's key; null removes it. Returns the key it replaces, for the file to be removed.
    public string? ChangeZelleQr(string? key, DateTimeOffset utcNow)
    {
        string? before = ZelleQrKey;
        ZelleQrKey = key;
        MarkAsModified(utcNow);
        return before;
    }

    // Owner, 2026-10-29 (ticket desk): the managers are told when nobody takes a ticket in this many hours, and when it is still not resolved after this many days.
    public int TicketTakeHours { get; private set; } = Vixly.Operations.Domain.Tickets.OperationsTicket.TakeHoursDefault;

    public int TicketResolveDays { get; private set; } = Vixly.Operations.Domain.Tickets.OperationsTicket.ResolveDaysDefault;

    public void ChangeTickets(int takeHours, int resolveDays, DateTimeOffset utcNow)
    {
        if (takeHours is < 1 or > Vixly.Operations.Domain.Tickets.OperationsTicket.TakeHoursMax || resolveDays is < 1 or > Vixly.Operations.Domain.Tickets.OperationsTicket.ResolveDaysMax)
        {
            throw new DomainException(Vixly.Operations.Domain.Tickets.OperationsTicketErrors.LimitsInvalid);
        }

        (TicketTakeHours, TicketResolveDays) = (takeHours, resolveDays);
        MarkAsModified(utcNow);
    }

    // Shipment cap (owner, 2026-10-29): the warning already sent this month (80, 100, 125 or 150 percent), and the month the one-time grace was used.
    public string? ShipmentCapNoticeMonth { get; private set; }

    public int ShipmentCapNoticeLevel { get; private set; }

    public string? ShipmentGraceMonth { get; private set; }

    // True when this level is higher than any warning already sent this month; the caller then sends it.
    public bool RecordShipmentCapNotice(string month, int level, DateTimeOffset utcNow)
    {
        ArgumentException.ThrowIfNullOrWhiteSpace(month);

        if (ShipmentCapNoticeMonth == month && ShipmentCapNoticeLevel >= level)
        {
            return false;
        }

        (ShipmentCapNoticeMonth, ShipmentCapNoticeLevel) = (month, level);
        MarkAsModified(utcNow);
        return true;
    }

    // Owner, 2026-11-01: from this moment a parcel needs a customs code and a country of origin on every item before it goes into a bundle or leaves on a dispatch;
    // parcels created earlier are exempt. None: not required.
    public DateTimeOffset? ItemsRequiredSinceUtc { get; private set; }

    // The starter item catalogue was loaded once; never again, even if the company removes every entry.
    public bool ItemCatalogueLoaded { get; private set; }

    public void RequireItems(bool required, DateTimeOffset utcNow)
    {
        if (required == ItemsRequiredSinceUtc.HasValue)
        {
            return;
        }

        ItemsRequiredSinceUtc = required ? utcNow : null;
        MarkAsModified(utcNow);
    }

    public void ItemCatalogueWasLoaded(DateTimeOffset utcNow)
    {
        ItemCatalogueLoaded = true;
        MarkAsModified(utcNow);
    }

    // Once per company (owner, C-6): the first month above 150 percent is not stopped.
    public bool MayUseShipmentGrace(string month) => ShipmentGraceMonth is null || ShipmentGraceMonth == month;

    public void UseShipmentGrace(string month, DateTimeOffset utcNow)
    {
        ArgumentException.ThrowIfNullOrWhiteSpace(month);

        if (ShipmentGraceMonth is null)
        {
            ShipmentGraceMonth = month;
            MarkAsModified(utcNow);
        }
    }

    public void ChangeSupplyStock(bool count, Vixly.Operations.Domain.Supplies.OperationsSupplyStockOut stockOut, DateTimeOffset utcNow)
    {
        SupplyStockOut = Enum.IsDefined(stockOut) ? stockOut : throw new DomainException(Vixly.Operations.Domain.Supplies.OperationsSupplyStockErrors.ChoiceInvalid);
        CountSupplyStock = count;
        MarkAsModified(utcNow);
    }

    public string ShipmentPrefix { get; private set; }

    public string ReceivingPrefix { get; private set; }

    public string InvoicePrefix { get; private set; }

    public string PaymentPrefix { get; private set; }

    // Customer codes: the prefix and at least five digits, for example C00042 (Slice 2, D-C1).
    public string CustomerPrefix { get; private set; }

    // The parcel ID barcode (Slice 3B, D-R3).
    public string ParcelPrefix { get; private set; }

    // Slice 5E: orders of supplies on their own.
    public string SupplyOrderPrefix { get; private set; }

    // Slice 5F (I-6): an approved credit note (CN by default).
    public string CreditNotePrefix { get; private set; }

    // Slice 6A (D-1): bundles and repack boxes.
    public string BundlePrefix { get; private set; }

    public string BoxPrefix { get; private set; }

    // Slice 6B: dispatches.
    public string DispatchPrefix { get; private set; }

    // Owner, 2026-10-28: the two letters in front of the shipments' tracking numbers (VX by default; a white-label company may choose its own).
    public string TrackingPrefix { get; private set; } = Vixly.Operations.Domain.Shipments.OperationsTrackingNumbers.DefaultPrefix;

    // Owner, 2026-10-28: the logo on the company's documents (a PNG) and its black and white copy for labels; who put it there and when.
    public Guid? DocumentLogoImageId { get; private set; }

    public Guid? LabelLogoImageId { get; private set; }

    public DateTimeOffset? DocumentLogoUtc { get; private set; }

    public Guid? DocumentLogoByUserId { get; private set; }

    public void ChangeDocumentLogo(Guid? logoImageId, Guid? labelImageId, Guid userId, DateTimeOffset utcNow)
    {
        if ((logoImageId is null) != (labelImageId is null))
        {
            throw new ArgumentException("The logo and its label copy go together.");
        }

        (DocumentLogoImageId, LabelLogoImageId, DocumentLogoUtc, DocumentLogoByUserId) = (logoImageId, labelImageId, utcNow, userId);
        MarkAsModified(utcNow);
    }

    // Numbers already given keep their letters; only new ones change.
    public void ChangeTrackingPrefix(string? prefix, DateTimeOffset utcNow)
    {
        string value = (prefix ?? string.Empty).Trim().ToUpperInvariant();

        if (!Vixly.Operations.Domain.Shipments.OperationsTrackingNumbers.IsPrefix(value))
        {
            throw new DomainException(OperationsSettingsErrors.TrackingPrefixInvalid);
        }

        if (value != TrackingPrefix)
        {
            TrackingPrefix = value;
            MarkAsModified(utcNow);
        }
    }

    // Slice 6C (E-3, E-5): the standard causes the company switched off (comma list), and whether customers get an email for a delay or an exception.
    public string? DisabledEventCauses { get; private set; }

    public bool EventEmails { get; private set; } = true;

    // Slice 7 (R-1): whether customers get an email when their shipment is ready for pickup.
    public bool PickupEmails { get; private set; } = true;

    // Slice 7 step 2 (R-4, R-5, R-10): the proof asked at the pickup counter (ID and signature by default), destination charges and storage (off by default).
    public Vixly.Operations.Domain.Pickup.OperationsPickupProofs PickupProofs { get; private set; } = Vixly.Operations.Domain.Pickup.OperationsPickupProofs.Default;

    public bool DestinationCharges { get; private set; }

    public bool DestinationStorage { get; private set; }

    public int DestinationStorageFreeDays { get; private set; } = 7;

    public decimal? DestinationStorageFeePerDay { get; private set; }

    // Owner, 2026-12-03 (email check E-2d): the days of the four reminders for packages waiting for the customer's answer
    // and shipments waiting at the pickup counter, the last one the final notice. Stored as "7,14,21,25".
    // Owner, 2026-12-03 (company policy, industry standard): customers sign up only once the company's privacy notice is published.
    // On for a new company; an existing company keeps it off until the Owner turns it on (no sign-up closed overnight).
    public bool PrivacyBeforeSignUp { get; private set; }

    // Owner, 2026-12-03: days the company gives itself to answer a person's data request (Legal: 30 by default).
    public int DataRequestDays { get; private set; } = Vixly.Operations.Domain.Legal.OperationsLegalLimits.DefaultAnswerDays;

    public void ChangeLegal(bool privacyBeforeSignUp, int dataRequestDays, DateTimeOffset utcNow)
    {
        if (dataRequestDays < 1 || dataRequestDays > Vixly.Operations.Domain.Legal.OperationsLegalLimits.MaxAnswerDays)
        {
            throw new DomainException(Vixly.Operations.Domain.Legal.OperationsPrivacyErrors.AnswerDaysInvalid);
        }

        PrivacyBeforeSignUp = privacyBeforeSignUp;
        DataRequestDays = dataRequestDays;
        MarkAsModified(utcNow);
    }

    // Owner, 2026-12-03 (keeping data): months each kind of data is kept; empty means kept until the company chooses.
    public int? KeepClosedAccountsMonths { get; private set; }

    public int? KeepPhotosMonths { get; private set; }

    public int? KeepConversationsMonths { get; private set; }

    public int? KeepTextLogMonths { get; private set; }

    public bool KeepsAnyPeriod => KeepClosedAccountsMonths is not null || KeepPhotosMonths is not null || KeepConversationsMonths is not null || KeepTextLogMonths is not null;

    public void ChangeRetention(int? closedAccounts, int? photos, int? conversations, int? textLog, DateTimeOffset utcNow)
    {
        if (new[] { closedAccounts, photos, conversations, textLog }.Any(months => months is < 1 or > Vixly.Operations.Domain.Legal.OperationsLegalLimits.MaxKeepMonths))
        {
            throw new DomainException(Vixly.Operations.Domain.Legal.OperationsPrivacyErrors.KeepMonthsInvalid);
        }

        (KeepClosedAccountsMonths, KeepPhotosMonths, KeepConversationsMonths, KeepTextLogMonths) = (closedAccounts, photos, conversations, textLog);
        MarkAsModified(utcNow);
    }

    public string ReminderDaysText { get; private set; } = Vixly.Operations.Domain.Holds.OperationsHoldLimits.DefaultReminderDaysText;

    public IReadOnlyList<int> ReminderDays =>
        Vixly.Operations.Domain.Holds.OperationsHoldLimits.ParseReminderDays(ReminderDaysText) ?? Vixly.Operations.Domain.Holds.OperationsHoldLimits.ReminderDays;

    public void ChangeReminderDays(string? days, DateTimeOffset utcNow)
    {
        int[] parsed = Vixly.Operations.Domain.Holds.OperationsHoldLimits.ParseReminderDays(days)
            ?? throw new DomainException(OperationsSettingsErrors.ReminderDaysInvalid);
        ReminderDaysText = string.Join(",", parsed.Select(day => day.ToString(System.Globalization.CultureInfo.InvariantCulture)));
        MarkAsModified(utcNow);
    }

    public void ChangePickup(Vixly.Operations.Domain.Pickup.OperationsPickupProofs proofs, bool charges, bool storage, int freeDays, decimal? feePerDay, DateTimeOffset utcNow)
    {
        if ((proofs & ~Vixly.Operations.Domain.Pickup.OperationsPickupProofs.All) != 0 || freeDays is < 0 or > 365 || feePerDay is < 0m or > 10_000m
            || (storage && feePerDay is not > 0m) || feePerDay is { } fee && decimal.Round(fee, 2) != fee)
        {
            throw new DomainException(Vixly.Operations.Domain.Pickup.OperationsPickupErrors.SettingsInvalid);
        }

        (PickupProofs, DestinationCharges, DestinationStorage, DestinationStorageFreeDays, DestinationStorageFeePerDay) = (proofs, charges, storage, freeDays, feePerDay);
        MarkAsModified(utcNow);
    }

    // Slice 7 step 3 (R-12 to R-15): how drivers record their stops, cash on delivery, the tries before the parcel waits or goes back, the proof at the door.
    public Vixly.Operations.Domain.Delivery.OperationsDeliveryRecording DeliveryRecording { get; private set; } = Vixly.Operations.Domain.Delivery.OperationsDeliveryRecording.Phone;

    public bool CashOnDelivery { get; private set; }

    public int DeliveryTries { get; private set; } = 3;

    public Vixly.Operations.Domain.Delivery.OperationsAfterFailedDelivery AfterFailedDelivery { get; private set; } = Vixly.Operations.Domain.Delivery.OperationsAfterFailedDelivery.WaitForPickup;

    public Vixly.Operations.Domain.Delivery.OperationsDeliveryProofs DeliveryProofs { get; private set; } = Vixly.Operations.Domain.Delivery.OperationsDeliveryProofs.Default;

    // The customer is emailed when their shipment goes out for delivery (always when a delivery code is asked: it carries the code).
    public bool DeliveryEmails { get; private set; } = true;

    public void ChangeDelivery(Vixly.Operations.Domain.Delivery.OperationsDeliveryRecording recording, bool cashOnDelivery, int tries,
        Vixly.Operations.Domain.Delivery.OperationsAfterFailedDelivery afterFailed, Vixly.Operations.Domain.Delivery.OperationsDeliveryProofs proofs, bool emails, DateTimeOffset utcNow)
    {
        if (!Enum.IsDefined(recording) || !Enum.IsDefined(afterFailed) || tries is < 1 or > 10 || (proofs & ~Vixly.Operations.Domain.Delivery.OperationsDeliveryProofs.All) != 0)
        {
            throw new DomainException(Vixly.Operations.Domain.Delivery.OperationsDeliveryErrors.SettingsInvalid);
        }

        (DeliveryRecording, CashOnDelivery, DeliveryTries, AfterFailedDelivery, DeliveryProofs, DeliveryEmails) = (recording, cashOnDelivery, tries, afterFailed, proofs, emails);
        MarkAsModified(utcNow);
    }

    // Driver and customer apps (2026-12-10, A-3, A-13, A-14): the customer is told once when the driver is about N minutes from their stop (deliveries and pickups).
    public const int DriverNearbyMinutesMin = 2;

    public const int DriverNearbyMinutesMax = 30;

    public bool DriverNearby { get; private set; } = true;

    public int DriverNearbyMinutes { get; private set; } = 5;

    // By text the notice also goes by email (A-14 "both"); whether it goes by text at all is the text notice DriverNearby, under Settings → Text messages.
    public bool DriverNearbyAlsoEmail { get; private set; }

    public Vixly.Operations.Domain.Delivery.OperationsDriverNearbyChannel DriverNearbyChannel =>
        !TextNotices.HasFlag(Vixly.Operations.Domain.Texts.OperationsTextNotices.DriverNearby) ? Vixly.Operations.Domain.Delivery.OperationsDriverNearbyChannel.Email
        : DriverNearbyAlsoEmail ? Vixly.Operations.Domain.Delivery.OperationsDriverNearbyChannel.Both : Vixly.Operations.Domain.Delivery.OperationsDriverNearbyChannel.Text;

    public void ChangeDriverNearby(bool on, int minutes, Vixly.Operations.Domain.Delivery.OperationsDriverNearbyChannel channel, DateTimeOffset utcNow)
    {
        if (minutes is < DriverNearbyMinutesMin or > DriverNearbyMinutesMax || !Enum.IsDefined(channel))
        {
            throw new DomainException(Vixly.Operations.Domain.Delivery.OperationsDeliveryErrors.SettingsInvalid);
        }

        (DriverNearby, DriverNearbyMinutes, DriverNearbyAlsoEmail) = (on, minutes, channel == Vixly.Operations.Domain.Delivery.OperationsDriverNearbyChannel.Both);
        TextNotices = channel == Vixly.Operations.Domain.Delivery.OperationsDriverNearbyChannel.Email
            ? TextNotices & ~Vixly.Operations.Domain.Texts.OperationsTextNotices.DriverNearby
            : TextNotices | Vixly.Operations.Domain.Texts.OperationsTextNotices.DriverNearby;
        MarkAsModified(utcNow);
    }

    // Door pickup (owner, 2026-12-01): the company picks up at the sender's address in its pickup areas; off until the company turns it on (and its plan has it).
    public bool DoorPickupOffered { get; private set; }

    // Owner, 2026-12-02: the door pickup progress emails, one switch each under Settings → Events (all on by default; booking, moving and cancelling are always emailed).
    public Vixly.Operations.Domain.Collections.OperationsDoorPickupNotices DoorPickupNotices { get; private set; } = Vixly.Operations.Domain.Collections.OperationsDoorPickupNotices.All;

    // Owner, 2026-12-02: a company policy; the driver collects the pickup fee at the door (off by default: the fee goes on the shipment's invoice).
    public bool DoorPickupCashAtDoor { get; private set; }

    public void ChangeDoorPickup(bool offered, DateTimeOffset utcNow)
    {
        DoorPickupOffered = offered;
        MarkAsModified(utcNow);
    }

    public void ChangeDoorPickup(bool offered, bool cashAtDoor, DateTimeOffset utcNow)
    {
        (DoorPickupOffered, DoorPickupCashAtDoor) = (offered, cashAtDoor);
        MarkAsModified(utcNow);
    }

    public void ChangeDoorPickupNotices(Vixly.Operations.Domain.Collections.OperationsDoorPickupNotices notices, DateTimeOffset utcNow)
    {
        DoorPickupNotices = notices & Vixly.Operations.Domain.Collections.OperationsDoorPickupNotices.All;
        MarkAsModified(utcNow);
    }

    // Prices on the public website (owner, 2026-10-21): the price lists marked to publish, while this is on. The customer portal always shows prices.
    public bool PublicPricing { get; private set; }

    public void ChangePublicPricing(bool published, DateTimeOffset utcNow)
    {
        PublicPricing = published;
        MarkAsModified(utcNow);
    }

    public void ChangePickupEmails(bool emails, DateTimeOffset utcNow)
    {
        PickupEmails = emails;
        MarkAsModified(utcNow);
    }

    public IReadOnlyList<string> DisabledEventCauseList() =>
        string.IsNullOrEmpty(DisabledEventCauses) ? Array.Empty<string>() : DisabledEventCauses.Split(',', StringSplitOptions.RemoveEmptyEntries);

    public void ChangeEvents(bool emails, IEnumerable<string>? disabledCauses, DateTimeOffset utcNow)
    {
        List<string> disabled = (disabledCauses ?? Array.Empty<string>()).Select(code => code.Trim()).Distinct(StringComparer.Ordinal).Order(StringComparer.Ordinal).ToList();

        if (disabled.Any(code => !Vixly.Operations.Domain.Events.OperationsEventReasons.IsStandard(code)))
        {
            throw new DomainException(Vixly.Operations.Domain.Events.OperationsEventErrors.ReasonRequired);
        }

        (EventEmails, DisabledEventCauses) = (emails, disabled.Count == 0 ? null : string.Join(',', disabled));
        MarkAsModified(utcNow);
    }

    // Slice 6A (D-1): the company's bundle types, one per line (none: bundles have no type); what a target does; how consolidated shipments travel.
    public string? BundleTypes { get; private set; }

    public Vixly.Operations.Domain.Bundles.OperationsBundleTargetRule BundleTargetRule { get; private set; } = Vixly.Operations.Domain.Bundles.OperationsBundleTargetRule.Warn;

    public Vixly.Operations.Domain.Bundles.OperationsConsolidationWay ConsolidationWay { get; private set; } = Vixly.Operations.Domain.Bundles.OperationsConsolidationWay.Repack;

    public IReadOnlyList<string> BundleTypeList() =>
        BundleTypes is null ? Array.Empty<string>() : BundleTypes.Split('\n', StringSplitOptions.RemoveEmptyEntries | StringSplitOptions.TrimEntries);

    public void ChangeBundles(IEnumerable<string?> types, Vixly.Operations.Domain.Bundles.OperationsBundleTargetRule rule, Vixly.Operations.Domain.Bundles.OperationsConsolidationWay way,
        DateTimeOffset utcNow)
    {
        ArgumentNullException.ThrowIfNull(types);
        List<string> names = types.Select(Vixly.Operations.Domain.Bundles.OperationsBundle.TypeText).OfType<string>().ToList();

        if (!Enum.IsDefined(rule) || !Enum.IsDefined(way) || names.Count > Vixly.Operations.Domain.Bundles.OperationsBundleLimits.MaxTypes
            || names.Distinct(StringComparer.OrdinalIgnoreCase).Count() != names.Count)
        {
            throw new DomainException(Vixly.Operations.Domain.Bundles.OperationsBundleErrors.SettingsInvalid);
        }

        (BundleTypes, BundleTargetRule, ConsolidationWay) = (names.Count == 0 ? null : string.Join('\n', names), rule, way);
        MarkAsModified(utcNow);
    }

    // About this many parcels in a hundred are opened at random, on top of the company's rules (0 to 100).
    public int InspectionPercent { get; private set; }

    // After this many days a package still waiting for its customer, or unidentified, goes to the decision list (Slice 3E, Q-R6).
    public int UnclaimedDays { get; private set; }

    // Slice 4D step 3 (Q-D3): days a package waits free of charge, then the storage fee per day (none by default).
    public int StorageFreeDays { get; private set; } = Vixly.Operations.Domain.Holds.OperationsHoldLimits.DefaultUnclaimedDays;

    public decimal? StorageFeePerDay { get; private set; }

    // The defaults a tenant starts with; not saved until the first change.
    public static OperationsTenantSettings CreateDefault(Guid tenantId, DateTimeOffset utcNow) => new(tenantId, utcNow);

    public string Prefix(OperationsNumberKind kind) => kind switch
    {
        OperationsNumberKind.Shipment => ShipmentPrefix,
        OperationsNumberKind.Receiving => ReceivingPrefix,
        OperationsNumberKind.Invoice => InvoicePrefix,
        OperationsNumberKind.Payment => PaymentPrefix,
        OperationsNumberKind.Customer => CustomerPrefix,
        OperationsNumberKind.Parcel => ParcelPrefix,
        OperationsNumberKind.SupplyOrder => SupplyOrderPrefix,
        OperationsNumberKind.CreditNote => CreditNotePrefix,
        OperationsNumberKind.Bundle => BundlePrefix,
        OperationsNumberKind.Box => BoxPrefix,
        OperationsNumberKind.Dispatch => DispatchPrefix,
        OperationsNumberKind.Quote => "QT",
        OperationsNumberKind.Certificate => "IC",
        OperationsNumberKind.Route => "RT",
        OperationsNumberKind.Claim => "CL",
        OperationsNumberKind.AccountPayment => "RCP",
        OperationsNumberKind.Pickup => "PU",
        _ => throw new ArgumentOutOfRangeException(nameof(kind))
    };

    public void ChangeCurrency(string? currencyCode, bool anyInvoiceExists, DateTimeOffset utcNow)
    {
        string code = OperationsCurrencies.Normalize(currencyCode);

        if (code == CurrencyCode)
        {
            return;
        }

        if (anyInvoiceExists)
        {
            throw new DomainException(OperationsSettingsErrors.CurrencyLocked);
        }

        CurrencyCode = code;
        MarkAsModified(utcNow);
    }

    public void ChangeWork(OperationsWeightUnit weightUnit, OperationsDimensionUnit dimensionUnit, bool allowCollect, bool allowCredit, OperationsDeliveryModes deliveryModes, DateTimeOffset utcNow)
    {
        if (!Enum.IsDefined(weightUnit) || !Enum.IsDefined(dimensionUnit))
        {
            throw new DomainException(OperationsSettingsErrors.UnitInvalid);
        }

        if ((deliveryModes & (OperationsDeliveryModes.Pickup | OperationsDeliveryModes.HomeDelivery)) == OperationsDeliveryModes.None
            || (deliveryModes & ~(OperationsDeliveryModes.Pickup | OperationsDeliveryModes.HomeDelivery)) != OperationsDeliveryModes.None)
        {
            throw new DomainException(OperationsSettingsErrors.DeliveryModeRequired);
        }

        WeightUnit = weightUnit;
        DimensionUnit = dimensionUnit;
        AllowCollect = allowCollect;
        AllowCredit = allowCredit;
        DeliveryModes = deliveryModes;
        MarkAsModified(utcNow);
    }

    public void ChangeReportRules(int dispatchGraceHours, DateTimeOffset utcNow)
    {
        if (dispatchGraceHours is < 0 or > DispatchGraceHoursLimit)
        {
            throw new DomainException(Vixly.Operations.Domain.Reports.OperationsReportErrors.RulesInvalid);
        }

        DispatchGraceHours = dispatchGraceHours;
        MarkAsModified(utcNow);
    }

    public void ChangeTimeZone(string? timeZone, DateTimeOffset utcNow)
    {
        TimeZone = Vixly.Operations.Domain.Locations.OperationsTimeZones.Optional(timeZone);
        MarkAsModified(utcNow);
    }

    public void ChangePrefixes(string? shipment, string? receiving, string? invoice, string? payment, DateTimeOffset utcNow) =>
        ChangePrefixes(shipment, receiving, invoice, payment, CustomerPrefix, ParcelPrefix, SupplyOrderPrefix, utcNow);

    public void ChangePrefixes(string? shipment, string? receiving, string? invoice, string? payment, string? customer, DateTimeOffset utcNow) =>
        ChangePrefixes(shipment, receiving, invoice, payment, customer, ParcelPrefix, SupplyOrderPrefix, utcNow);

    public void ChangePrefixes(string? shipment, string? receiving, string? invoice, string? payment, string? customer, string? parcel, DateTimeOffset utcNow) =>
        ChangePrefixes(shipment, receiving, invoice, payment, customer, parcel, SupplyOrderPrefix, utcNow);

    public void ChangePrefixes(string? shipment, string? receiving, string? invoice, string? payment, string? customer, string? parcel, string? supplyOrder, DateTimeOffset utcNow) =>
        ChangePrefixes(shipment, receiving, invoice, payment, customer, parcel, supplyOrder, CreditNotePrefix, utcNow);

    public void ChangePrefixes(string? shipment, string? receiving, string? invoice, string? payment, string? customer, string? parcel, string? supplyOrder, string? creditNote,
        DateTimeOffset utcNow) =>
        ChangePrefixes(shipment, receiving, invoice, payment, customer, parcel, supplyOrder, creditNote, BundlePrefix, BoxPrefix, utcNow);

    public void ChangePrefixes(string? shipment, string? receiving, string? invoice, string? payment, string? customer, string? parcel, string? supplyOrder, string? creditNote,
        string? bundle, string? box, DateTimeOffset utcNow) =>
        ChangePrefixes(shipment, receiving, invoice, payment, customer, parcel, supplyOrder, creditNote, bundle, box, DispatchPrefix, utcNow);

    // All eleven together, so two prefixes can swap in one save.
    public void ChangePrefixes(string? shipment, string? receiving, string? invoice, string? payment, string? customer, string? parcel, string? supplyOrder, string? creditNote,
        string? bundle, string? box, string? dispatch, DateTimeOffset utcNow)
    {
        string[] prefixes =
        {
            CheckPrefix(shipment), CheckPrefix(receiving), CheckPrefix(invoice), CheckPrefix(payment), CheckPrefix(customer), CheckPrefix(parcel), CheckPrefix(supplyOrder), CheckPrefix(creditNote),
            CheckPrefix(bundle), CheckPrefix(box), CheckPrefix(dispatch)
        };

        if (prefixes.Distinct(StringComparer.Ordinal).Count() != prefixes.Length)
        {
            throw new DomainException(OperationsSettingsErrors.PrefixesMustDiffer);
        }

        (ShipmentPrefix, ReceivingPrefix, InvoicePrefix, PaymentPrefix, CustomerPrefix, ParcelPrefix, SupplyOrderPrefix, CreditNotePrefix, BundlePrefix, BoxPrefix, DispatchPrefix) =
            (prefixes[0], prefixes[1], prefixes[2], prefixes[3], prefixes[4], prefixes[5], prefixes[6], prefixes[7], prefixes[8], prefixes[9], prefixes[10]);
        MarkAsModified(utcNow);
    }

    public void ChangeInspectionPercent(int percent, DateTimeOffset utcNow)
    {
        InspectionPercent = percent is >= 0 and <= 100 ? percent : throw new DomainException(Vixly.Operations.Domain.Inspection.OperationsInspectionErrors.ShareInvalid);
        MarkAsModified(utcNow);
    }

    public void ChangeUnclaimedDays(int days, DateTimeOffset utcNow)
    {
        UnclaimedDays = days is >= Vixly.Operations.Domain.Holds.OperationsHoldLimits.MinUnclaimedDays and <= Vixly.Operations.Domain.Holds.OperationsHoldLimits.MaxUnclaimedDays
            ? days
            : throw new DomainException(Vixly.Operations.Domain.Holds.OperationsHoldErrors.DaysInvalid);
        MarkAsModified(utcNow);
    }

    public void ChangeStorageFee(int freeDays, decimal? feePerDay, DateTimeOffset utcNow)
    {
        if (freeDays is < 0 or > Vixly.Operations.Domain.Holds.OperationsHoldLimits.MaxUnclaimedDays || feePerDay is < 0m or > 1000m || (feePerDay is { } fee && decimal.Round(fee, 2) != fee))
        {
            throw new DomainException(Vixly.Operations.Domain.Holds.OperationsHoldErrors.StorageFeeInvalid);
        }

        (StorageFreeDays, StorageFeePerDay) = (freeDays, feePerDay is 0m ? null : feePerDay);
        MarkAsModified(utcNow);
    }

    public void RequireSecondFactor(bool forAllStaff, DateTimeOffset utcNow)
    {
        RequireSecondFactorForAllStaff = forAllStaff;
        MarkAsModified(utcNow);
    }

    public void ChangeRequireMfa(bool requireMfa, DateTimeOffset utcNow)
    {
        RequireMfa = requireMfa;
        MarkAsModified(utcNow);
    }

    public void ChangeIdle(int staffMinutes, int customerMinutes, int warnMinutes, DateTimeOffset utcNow)
    {
        if (staffMinutes is < OperationsSettingsLimits.StaffIdleMinutesMin or > OperationsSettingsLimits.StaffIdleMinutesMax)
        {
            throw new DomainException(OperationsSettingsErrors.StaffIdleInvalid);
        }

        if (customerMinutes is < OperationsSettingsLimits.CustomerIdleMinutesMin or > OperationsSettingsLimits.CustomerIdleMinutesMax)
        {
            throw new DomainException(OperationsSettingsErrors.CustomerIdleInvalid);
        }

        // The warning always comes before the sign-out: at most 5 minutes, and less than the shortest time.
        if (warnMinutes is < OperationsSettingsLimits.IdleWarnMinutesMin or > OperationsSettingsLimits.IdleWarnMinutesMax || warnMinutes >= staffMinutes)
        {
            throw new DomainException(OperationsSettingsErrors.IdleWarnInvalid);
        }

        (StaffIdleMinutes, CustomerIdleMinutes, IdleWarnMinutes) = (staffMinutes, customerMinutes, warnMinutes);
        MarkAsModified(utcNow);
    }

    // One to six capital letters or digits, starting with a letter.
    private static string CheckPrefix(string? prefix)
    {
        string value = prefix?.Trim().ToUpperInvariant() ?? string.Empty;

        return value.Length is >= 1 and <= OperationsSettingsLimits.PrefixMaxLength && char.IsAsciiLetterUpper(value[0]) && value.All(character => char.IsAsciiLetterUpper(character) || char.IsAsciiDigit(character))
            ? value
            : throw new DomainException(OperationsSettingsErrors.PrefixInvalid);
    }
}
