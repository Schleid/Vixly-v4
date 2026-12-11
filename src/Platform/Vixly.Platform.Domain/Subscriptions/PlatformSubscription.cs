using System.Globalization;
using Vixly.Shared.Kernel.Domain;

namespace Vixly.Platform.Domain.Subscriptions;

// =========================================================
// FILE: PlatformSubscription.cs
//
// PURPOSE:
// A tenant's subscription to a plan (D-S3 to D-S6, D-S12).
//
// RESPONSIBILITIES:
// - Start in a trial or awaiting payment
// - Quote and apply plan, term and licence changes: now or at the period end (D-S4, D-S5)
// - Run trials, payments, renewals, cancellation and the reactions to tenant status (D-S10)
// - Say what the tenant may do (D-S14)
//
// IMPORTANT NOTES:
// - Aggregate root. Each move returns its history event; the use case saves it with the audit entry and the outbox message (D-2)
// - One current subscription per tenant: the use case checks, a filtered unique index guarantees (D-S3)
// - The subscription keeps its plan version for the whole period; renewal moves it to the current version (owner, D-S2)
// - Owner, 2026-12-10: staff may give it the newest version's modules and limits before renewal (ModulesVersionId); the price stays
//   the period's (PlanVersionId) until renewal, and only when the newest version takes nothing away
// - Cancellation is a flag: the subscription stays Active until the period end
// - One active discount at a time, plus at most one waiting for approval (D-S18, D-S24).
//   A discount applies to periods that start while it is active
// =========================================================
public sealed class PlatformSubscription : AuditableEntity
{
    private const int MaxRenewalsAtOnce = 24;

    private readonly List<PlatformSubscriptionDiscount> _discounts = new();

    private readonly List<PlatformOneTimeCharge> _charges = new();

    private PlatformSubscription()
    {
    }

    private PlatformSubscription(
        Guid platformTenantId,
        Guid platformPlanId,
        Guid planVersionId,
        PlatformSubscriptionTerm term,
        int licences,
        DateTimeOffset createdUtc)
        : base(createdUtc)
    {
        PlatformTenantId = platformTenantId;
        PlatformPlanId = platformPlanId;
        PlanVersionId = planVersionId;
        Term = term;
        Licences = licences;
        StatusChangedUtc = createdUtc;
    }

    public Guid PlatformTenantId { get; private set; }

    public Guid PlatformPlanId { get; private set; }

    public Guid PlanVersionId { get; private set; }

    // Owner, 2026-12-10: the version whose modules and limits apply, when staff moved the company to it before renewal; null: PlanVersionId.
    public Guid? ModulesVersionId { get; private set; }

    // The version whose modules and limits the company has now (prices always come from PlanVersionId).
    public Guid EntitledVersionId => ModulesVersionId ?? PlanVersionId;

    public PlatformSubscriptionTerm Term { get; private set; }

    public int Licences { get; private set; }

    public PlatformSubscriptionStatus Status { get; private set; }

    public DateTimeOffset StatusChangedUtc { get; private set; }

    public DateTimeOffset? TrialEndsUtc { get; private set; }

    public DateTimeOffset? PeriodStartUtc { get; private set; }

    public DateTimeOffset? PeriodEndUtc { get; private set; }

    public bool SetupFeeCharged { get; private set; }

    public bool CancelAtPeriodEnd { get; private set; }

    public DateTimeOffset? CancellationRequestedUtc { get; private set; }

    public PlatformSubscriptionStatus? StatusBeforeSuspension { get; private set; }

    public PlatformSubscriptionStatus? StatusBeforeBlock { get; private set; }

    public DateTimeOffset? BlockedUtc { get; private set; }

    public DateTimeOffset? EndedUtc { get; private set; }

    public PlatformSubscriptionEndReason? EndReason { get; private set; }

    public PlatformSubscriptionScheduledChange? ScheduledChange { get; private set; }

    // Plan and licences (owner, 2026-11-19, P-2, P-3): a change the company asked for, applied once its invoice is paid.
    public PlatformSubscriptionScheduledChange? PendingChange { get; private set; }

    public decimal? SetupFeeOverride { get; private set; }

    // Owner, 2026-11-27: the first invoice is issued when the trial starts and is due when it ends. Until this date
    // a subscription waiting for payment keeps full access; the read-only days count from it.
    public DateTimeOffset? PaymentDueUtc { get; private set; }

    // Owner, 2026-11-27: the first invoice was paid during the trial.
    public DateTimeOffset? PaidAheadUtc { get; private set; }

    // Owner, 2026-11-27: the reminder sent a few days before the trial's invoice is due (once per trial).
    public DateTimeOffset? TrialReminderUtc { get; private set; }

    public const int TrialReminderDays = 3;

    // The period end the renewal reminder was sent for (once per renewal, 2026-11-02).
    public DateTimeOffset? RenewalRemindedForUtc { get; private set; }

    // Owner, 2026-11-19 (P-10): the over-limit notices sent before a renewal: 1 at once, 2 at 14 days, 3 at 3 days.
    public int LicenceNoticeStage { get; private set; }

    public DateTimeOffset? LicenceNoticeForUtc { get; private set; }

    public const int LicenceNoticeFirstDays = 14;

    public const int LicenceNoticeLastDays = 3;

    public IReadOnlyList<PlatformSubscriptionDiscount> Discounts => _discounts;

    public IReadOnlyList<PlatformOneTimeCharge> Charges => _charges;

    public PlatformSubscriptionDiscount? ActiveDiscount => _discounts.FirstOrDefault(item => item.IsActive);

    public PlatformSubscriptionDiscount? PendingDiscount => _discounts.FirstOrDefault(item => item.IsPending);

    public bool IsCurrent => Status != PlatformSubscriptionStatus.Ended;

    // =====================================================
    // METHOD: START
    // =====================================================
    public static PlatformSubscriptionStart Start(
        Guid platformTenantId,
        PlatformPlan plan,
        PlatformSubscriptionTerm term,
        int licences,
        int maxLicences,
        bool startTrial,
        Guid? actorUserId,
        DateTimeOffset utcNow)
    {
        ArgumentNullException.ThrowIfNull(plan);

        if (platformTenantId == Guid.Empty)
        {
            throw new DomainException(PlatformSubscriptionErrors.TenantRequired);
        }

        PlatformPlanVersion version = Chosen(plan);
        CheckTermAndLicences(version, term, licences, maxLicences, activeLicences: 0);

        if (startTrial && !version.OffersTrial)
        {
            throw new DomainException(PlatformSubscriptionErrors.TrialNotOffered);
        }

        PlatformSubscription subscription = new(platformTenantId, plan.Id, version.Id, term, licences, utcNow);
        Dictionary<string, string> arguments = Describe(plan.Code, version.Number, term, licences);

        if (startTrial)
        {
            subscription.Status = PlatformSubscriptionStatus.Trialing;
            subscription.TrialEndsUtc = utcNow.AddDays(version.TrialDays!.Value);
            arguments["trialEnds"] = Stamp(subscription.TrialEndsUtc.Value);

            return new PlatformSubscriptionStart(
                subscription,
                PlatformSubscriptionEvent.Record(subscription, PlatformSubscriptionEventCodes.StartedTrial, null, actorUserId, utcNow, arguments: arguments));
        }

        subscription.Status = PlatformSubscriptionStatus.PendingPayment;

        return new PlatformSubscriptionStart(
            subscription,
            PlatformSubscriptionEvent.Record(subscription, PlatformSubscriptionEventCodes.StartedAwaitingPayment, null, actorUserId, utcNow, arguments: arguments));
    }

    // =====================================================
    // METHOD: ACCESS (D-S14)
    // =====================================================
    // Unpaid (Pending payment or Blocked): read-only for the period in settings, then payment
    // required. Suspended (account) and Ended: none. Customers are never affected (D-C4).
    // Returns false when the reminder for this period end was already sent.
    public bool MarkRenewalReminded(DateTimeOffset utcNow)
    {
        if (PeriodEndUtc is not { } periodEnd || RenewalRemindedForUtc == periodEnd)
        {
            return false;
        }

        RenewalRemindedForUtc = periodEnd;
        MarkAsModified(utcNow);
        return true;
    }

    // P-10: the notice due now when more devices hold a licence than the limit allows; null when none is due.
    public int? MarkLicenceNoticeDue(int seatsInUse, int licenceLimit, DateTimeOffset utcNow)
    {
        if (seatsInUse <= licenceLimit || PeriodEndUtc is not { } periodEnd || CancelAtPeriodEnd
            || Status is not (PlatformSubscriptionStatus.Active or PlatformSubscriptionStatus.PastDue))
        {
            return null;
        }

        TimeSpan left = periodEnd - utcNow;
        int wanted = left <= TimeSpan.FromDays(LicenceNoticeLastDays) ? 3 : left <= TimeSpan.FromDays(LicenceNoticeFirstDays) ? 2 : 1;
        int sent = LicenceNoticeForUtc == periodEnd ? LicenceNoticeStage : 0;

        if (wanted <= sent)
        {
            return null;
        }

        LicenceNoticeStage = wanted;
        LicenceNoticeForUtc = periodEnd;
        MarkAsModified(utcNow);
        return wanted;
    }

    public PlatformSubscriptionAccess AccessAt(DateTimeOffset utcNow, PlatformSubscriptionAccessRules rules)
    {
        ArgumentNullException.ThrowIfNull(rules);

        return Status switch
        {
            PlatformSubscriptionStatus.Trialing or PlatformSubscriptionStatus.Active or PlatformSubscriptionStatus.PastDue => PlatformSubscriptionAccess.Full,
            PlatformSubscriptionStatus.PendingPayment when utcNow < UnpaidFromUtc => PlatformSubscriptionAccess.Full,
            PlatformSubscriptionStatus.PendingPayment => utcNow < UnpaidFromUtc.Add(rules.UnpaidReadOnly)
                ? PlatformSubscriptionAccess.ReadOnly
                : PlatformSubscriptionAccess.PaymentRequired,
            PlatformSubscriptionStatus.BlockedForNonPayment => rules.BlockedReadOnly is not { } period || utcNow < (BlockedUtc ?? StatusChangedUtc).Add(period)
                ? PlatformSubscriptionAccess.ReadOnly
                : PlatformSubscriptionAccess.PaymentRequired,
            _ => PlatformSubscriptionAccess.None
        };
    }

    // Unpaid only (Pending payment or Blocked): when changes stopped, and when only paying is left (null: read-only until paid).
    // The same dates AccessAt uses, so the tenant's banner and the access always agree (owner, 2026-11-08).
    public DateTimeOffset? UnpaidSinceUtc => Status switch
    {
        PlatformSubscriptionStatus.PendingPayment => UnpaidFromUtc,
        PlatformSubscriptionStatus.BlockedForNonPayment => BlockedUtc ?? StatusChangedUtc,
        _ => null
    };

    // Owner, 2026-11-27: waiting for payment counts from the later of the day it started and the day the invoice is due.
    private DateTimeOffset UnpaidFromUtc => PaymentDueUtc is { } due && due > StatusChangedUtc ? due : StatusChangedUtc;

    public DateTimeOffset? PaymentRequiredFromUtc(PlatformSubscriptionAccessRules rules)
    {
        ArgumentNullException.ThrowIfNull(rules);

        return Status switch
        {
            PlatformSubscriptionStatus.PendingPayment => UnpaidFromUtc.Add(rules.UnpaidReadOnly),
            PlatformSubscriptionStatus.BlockedForNonPayment when rules.BlockedReadOnly is { } period => (BlockedUtc ?? StatusChangedUtc).Add(period),
            _ => null
        };
    }

    // =====================================================
    // METHOD: NON-PAYMENT (Slice 6, D-C4, D-C5, D-C7)
    // =====================================================
    public PlatformSubscriptionEvent? BlockForNonPayment(string? invoiceNumber, DateTimeOffset utcNow)
    {
        if (Status is not (PlatformSubscriptionStatus.Active or PlatformSubscriptionStatus.PastDue or PlatformSubscriptionStatus.PendingPayment))
        {
            return null;
        }

        PlatformSubscriptionStatus from = Status;
        StatusBeforeBlock = from;
        BlockedUtc = utcNow;
        MoveTo(PlatformSubscriptionStatus.BlockedForNonPayment, utcNow);

        Dictionary<string, string> arguments = new(StringComparer.Ordinal);

        if (invoiceNumber is not null)
        {
            arguments["invoice"] = invoiceNumber;
        }

        return PlatformSubscriptionEvent.Record(this, PlatformSubscriptionEventCodes.BlockedForNonPayment, from, null, utcNow, arguments: arguments);
    }

    // An extension lifts the block while it runs; the status before the block comes back.
    public PlatformSubscriptionEvent? LiftBlockForExtension(DateTime extendedThrough, Guid actorUserId, DateTimeOffset utcNow)
    {
        if (Status != PlatformSubscriptionStatus.BlockedForNonPayment)
        {
            return null;
        }

        PlatformSubscriptionStatus target = StatusBeforeBlock ?? PlatformSubscriptionStatus.PastDue;
        StatusBeforeBlock = null;
        BlockedUtc = null;
        MoveTo(target, utcNow);

        return PlatformSubscriptionEvent.Record(this, PlatformSubscriptionEventCodes.BlockLifted, PlatformSubscriptionStatus.BlockedForNonPayment, actorUserId, utcNow,
            arguments: new Dictionary<string, string>(StringComparer.Ordinal) { ["through"] = extendedThrough.ToString("yyyy-MM-dd", System.Globalization.CultureInfo.InvariantCulture) });
    }

    // =====================================================
    // METHOD: PAYMENT
    // =====================================================
    public PlatformSubscriptionEvent RecordOfflinePayment(string? reason, Guid actorUserId, DateTimeOffset utcNow)
    {
        string why = PlatformSubscriptionText.Reason(reason);
        Guid actor = PlatformSubscriptionText.Actor(actorUserId);

        return Activate(PlatformSubscriptionEventCodes.OfflinePaymentRecorded, actor, why, utcNow);
    }

    // Billing (Slice 4): the invoice this subscription waits for is paid. Activates a
    // subscription awaiting payment, or clears Past due once nothing else is overdue (D-B8).
    public PlatformSubscriptionEvent? InvoicePaid(string invoiceNumber, bool otherInvoicesOverdue, DateTimeOffset utcNow, bool firstPeriod = false)
    {
        // Owner, 2026-11-27: paying the first invoice during the trial does not shorten it; the paid period starts when it ends.
        if (Status == PlatformSubscriptionStatus.Trialing)
        {
            if (!firstPeriod || PaidAheadUtc is not null)
            {
                return null;
            }

            PaidAheadUtc = utcNow;
            MarkAsModified(utcNow);

            return PlatformSubscriptionEvent.Record(this, PlatformSubscriptionEventCodes.PaidAhead, Status, null, utcNow,
                arguments: new Dictionary<string, string>(StringComparer.Ordinal) { ["invoice"] = invoiceNumber, ["trialEnds"] = Stamp(TrialEndsUtc!.Value) });
        }

        if (Status == PlatformSubscriptionStatus.PendingPayment
            || (Status is PlatformSubscriptionStatus.PastDue or PlatformSubscriptionStatus.BlockedForNonPayment && !otherInvoicesOverdue))
        {
            return Activate(PlatformSubscriptionEventCodes.InvoicePaid, null, null, utcNow, invoiceNumber);
        }

        return null;
    }

    // Billing (Slice 4): a renewal or change invoice is unpaid after its due date (D-B8).
    public PlatformSubscriptionEvent? MarkPastDue(string invoiceNumber, DateTimeOffset utcNow)
    {
        if (Status != PlatformSubscriptionStatus.Active)
        {
            return null;
        }

        MoveTo(PlatformSubscriptionStatus.PastDue, utcNow);

        return PlatformSubscriptionEvent.Record(
            this,
            PlatformSubscriptionEventCodes.PastDue,
            PlatformSubscriptionStatus.Active,
            null,
            utcNow,
            arguments: new Dictionary<string, string>(StringComparer.Ordinal) { ["invoice"] = invoiceNumber });
    }

    public IReadOnlyList<PlatformOneTimeCharge> PendingCharges => _charges.Where(item => item.Status == PlatformOneTimeChargeStatus.Pending).ToArray();

    // Billing (Slice 4): the pending charges went onto an invoice.
    public void MarkChargesBilled(IEnumerable<Guid> chargeIds, DateTimeOffset utcNow)
    {
        ArgumentNullException.ThrowIfNull(chargeIds);

        foreach (Guid chargeId in chargeIds)
        {
            (_charges.FirstOrDefault(item => item.Id == chargeId) ?? throw new DomainException(PlatformDiscountErrors.ChargeNotFound)).MarkBilled(utcNow);
        }

        MarkAsModified(utcNow);
    }

    public PlatformSubscriptionEvent Activate(string eventCode, Guid? actorUserId, string? reason, DateTimeOffset utcNow, string? invoiceNumber = null) =>
        Activate(eventCode, actorUserId, reason, utcNow, utcNow, invoiceNumber);

    // The paid period starts at periodStartUtc: the trial's end when the first invoice was paid during the trial.
    private PlatformSubscriptionEvent Activate(string eventCode, Guid? actorUserId, string? reason, DateTimeOffset periodStartUtc, DateTimeOffset utcNow, string? invoiceNumber)
    {
        PlatformSubscriptionStatus from = Status;

        if (from is not (PlatformSubscriptionStatus.PendingPayment or PlatformSubscriptionStatus.PastDue or PlatformSubscriptionStatus.BlockedForNonPayment))
        {
            throw new DomainException(PlatformSubscriptionErrors.NotAwaitingPayment);
        }

        // Paying clears a block (D-C6): it continues from the status before the block.
        PlatformSubscriptionStatus effective = from == PlatformSubscriptionStatus.BlockedForNonPayment
            ? StatusBeforeBlock ?? PlatformSubscriptionStatus.PastDue
            : from;
        StatusBeforeBlock = null;
        BlockedUtc = null;

        Dictionary<string, string> arguments = new(StringComparer.Ordinal);

        if (invoiceNumber is not null)
        {
            arguments["invoice"] = invoiceNumber;
        }

        if (effective == PlatformSubscriptionStatus.PendingPayment)
        {
            arguments["setupFee"] = SetupFeeCharged ? "false" : "true";
            SetupFeeCharged = true;
            PeriodStartUtc = periodStartUtc;
            PeriodEndUtc = PlatformPricing.PeriodEnd(periodStartUtc, Term);
            PaymentDueUtc = null;
            arguments["periodEnd"] = Stamp(PeriodEndUtc.Value);

            if (ActiveDiscount is { } discount && discount.AppliesToPeriodStarting(periodStartUtc))
            {
                discount.UsePeriod(periodStartUtc, utcNow);
            }
        }

        MoveTo(PlatformSubscriptionStatus.Active, utcNow);

        return PlatformSubscriptionEvent.Record(this, eventCode, from, actorUserId, utcNow, reason, arguments);
    }

    // =====================================================
    // METHOD: TRIAL (D-S12)
    // =====================================================
    public PlatformSubscriptionEvent ExtendTrial(DateTimeOffset newEndUtc, string? reason, Guid actorUserId, DateTimeOffset utcNow)
    {
        string why = PlatformSubscriptionText.Reason(reason);
        Guid actor = PlatformSubscriptionText.Actor(actorUserId);
        RequireTrialing();

        if (newEndUtc <= utcNow || newEndUtc > utcNow.Add(PlatformSubscriptionLimits.MaxTrialExtension) || newEndUtc.Offset != TimeSpan.Zero)
        {
            throw new DomainException(PlatformSubscriptionErrors.TrialEndInvalid);
        }

        Dictionary<string, string> arguments = new(StringComparer.Ordinal)
        {
            ["from"] = Stamp(TrialEndsUtc!.Value),
            ["to"] = Stamp(newEndUtc)
        };

        TrialEndsUtc = newEndUtc;

        if (PaymentDueUtc is not null)
        {
            PaymentDueUtc = newEndUtc;
        }

        MarkAsModified(utcNow);

        return PlatformSubscriptionEvent.Record(this, PlatformSubscriptionEventCodes.TrialExtended, Status, actor, utcNow, why, arguments);
    }

    public PlatformSubscriptionEvent EndTrial(string? reason, Guid actorUserId, DateTimeOffset utcNow)
    {
        string why = PlatformSubscriptionText.Reason(reason);
        Guid actor = PlatformSubscriptionText.Actor(actorUserId);
        RequireTrialing();

        TrialEndsUtc = utcNow;

        if (PaidAheadUtc is not null)
        {
            return Convert(actor, why, utcNow);
        }

        if (PaymentDueUtc is not null)
        {
            PaymentDueUtc = utcNow;
        }

        MoveTo(PlatformSubscriptionStatus.PendingPayment, utcNow);

        return PlatformSubscriptionEvent.Record(this, PlatformSubscriptionEventCodes.TrialEnded, PlatformSubscriptionStatus.Trialing, actor, utcNow, why);
    }

    // Owner, 2026-11-27: the trial ends with its invoice already paid: the paid period starts when the trial ends.
    private PlatformSubscriptionEvent Convert(Guid? actorUserId, string? reason, DateTimeOffset utcNow)
    {
        DateTimeOffset start = TrialEndsUtc ?? utcNow;
        Status = PlatformSubscriptionStatus.PendingPayment;
        return Activate(PlatformSubscriptionEventCodes.TrialConverted, actorUserId, reason, start, utcNow, null);
    }

    // Owner, 2026-11-27: the trial's invoice was issued; it is due when the trial ends.
    public void FirstPeriodBilled(DateTimeOffset dueUtc, DateTimeOffset utcNow)
    {
        if (Status is not (PlatformSubscriptionStatus.Trialing or PlatformSubscriptionStatus.PendingPayment) || PaymentDueUtc == dueUtc)
        {
            return;
        }

        PaymentDueUtc = dueUtc;
        MarkAsModified(utcNow);
    }

    // Owner, 2026-11-27: a reminder a few days before the trial's invoice is due, once, when it is not paid.
    public bool MarkTrialReminderDue(DateTimeOffset utcNow)
    {
        if (Status != PlatformSubscriptionStatus.Trialing || PaidAheadUtc is not null || TrialReminderUtc is not null
            || PaymentDueUtc is not { } due || utcNow < due.AddDays(-TrialReminderDays) || utcNow >= due)
        {
            return false;
        }

        TrialReminderUtc = utcNow;
        MarkAsModified(utcNow);
        return true;
    }

    public PlatformSubscriptionEvent? ExpireTrialIfDue(DateTimeOffset utcNow)
    {
        if (Status != PlatformSubscriptionStatus.Trialing || TrialEndsUtc > utcNow)
        {
            return null;
        }

        if (PaidAheadUtc is not null)
        {
            return Convert(null, null, utcNow);
        }

        MoveTo(PlatformSubscriptionStatus.PendingPayment, utcNow);

        return PlatformSubscriptionEvent.Record(this, PlatformSubscriptionEventCodes.TrialExpired, PlatformSubscriptionStatus.Trialing, null, utcNow);
    }

    // =====================================================
    // METHOD: CHANGES (D-S4, D-S5)
    // =====================================================
    public PlatformSubscriptionQuote Quote(
        PlatformPlan currentPlan,
        PlatformPlan targetPlan,
        PlatformSubscriptionTerm term,
        int licences,
        int maxLicences,
        int activeLicences,
        DateTimeOffset utcNow,
        bool byCompany = false)
    {
        ArgumentNullException.ThrowIfNull(currentPlan);
        ArgumentNullException.ThrowIfNull(targetPlan);
        RequireChangeable();

        PlatformPlanVersion currentVersion = currentPlan.Version(PlanVersionId);
        bool samePlan = targetPlan.Id == PlatformPlanId;
        bool paid = Status is PlatformSubscriptionStatus.Active or PlatformSubscriptionStatus.PastDue;

        if (!samePlan && !targetPlan.CanBeChosen)
        {
            throw new DomainException(PlatformSubscriptionErrors.PlanNotAvailable);
        }

        if (PendingChange is not null)
        {
            throw new DomainException(PlatformSubscriptionErrors.ChangeAwaitingPayment);
        }

        PlatformPlanVersion immediateVersion = samePlan ? currentVersion : Chosen(targetPlan);

        // Owner, 2026-11-19 (P-4): a decrease is scheduled for the renewal even while too many devices hold a licence; the renewal checks it again.
        CheckTermAndLicences(immediateVersion, term, licences, maxLicences, 0);

        if (samePlan && term == Term && licences == Licences)
        {
            throw new DomainException(PlatformSubscriptionErrors.NothingToChange);
        }

        bool now = !paid
            || (term == Term
                && licences >= Licences
                && (samePlan || immediateVersion.PricePerLicence(term) > currentVersion.PricePerLicence(Term)));

        if (now)
        {
            if (licences < activeLicences)
            {
                throw new DomainException(PlatformSubscriptionErrors.BelowActiveLicences(activeLicences));
            }

            decimal charge = 0m;

            if (paid)
            {
                decimal ratio = PlatformPricing.RemainingRatio(PeriodStartUtc!.Value, PeriodEndUtc!.Value, utcNow);
                charge = samePlan
                    ? PlatformPricing.AddedLicencesCharge(currentVersion.PricePerLicence(Term), licences - Licences, ratio)
                    : PlatformPricing.UpgradeCharge(
                        PlatformPricing.PeriodAmount(currentVersion, Term, Licences),
                        PlatformPricing.PeriodAmount(immediateVersion, term, licences),
                        ratio);

                if (ActiveDiscount is { } current && current.AppliedToPeriod(PeriodStartUtc))
                {
                    charge = current.Terms.ReduceCharge(charge);
                }
            }

            decimal next = PlatformPricing.PeriodAmount(immediateVersion, term, licences);

            // Owner, 2026-11-27: a company that buys more during its trial pays now; the trial ends when it has paid.
            // A decrease, or a change made by Control staff, keeps the trial; its invoice is issued again.
            bool buysNow = byCompany && Status == PlatformSubscriptionStatus.Trialing && next > PlatformPricing.PeriodAmount(currentVersion, Term, Licences);

            if (buysNow)
            {
                charge = next - NextPeriodOff(next, utcNow) - (PaidAheadUtc is null ? 0m : PlatformPricing.PeriodAmount(currentVersion, Term, Licences));
            }

            return new PlatformSubscriptionQuote(
                PlatformSubscriptionChangeTiming.Now,
                targetPlan.Id,
                targetPlan.Code,
                immediateVersion.Id,
                immediateVersion.Number,
                term,
                licences,
                charge,
                next,
                immediateVersion.CurrencyCode,
                utcNow,
                buysNow,
                next - NextPeriodOff(next, utcNow));
        }

        PlatformPlanVersion laterVersion = Chosen(targetPlan, fallback: samePlan ? currentVersion : null);
        CheckTermAndLicences(laterVersion, term, licences, maxLicences, 0);
        decimal later = PlatformPricing.PeriodAmount(laterVersion, term, licences);

        return new PlatformSubscriptionQuote(
            PlatformSubscriptionChangeTiming.AtPeriodEnd,
            targetPlan.Id,
            targetPlan.Code,
            laterVersion.Id,
            laterVersion.Number,
            term,
            licences,
            0m,
            later,
            laterVersion.CurrencyCode,
            PeriodEndUtc!.Value,
            false,
            later - NextPeriodOff(later, utcNow));
    }

    // Owner, 2026-11-19 (P-2, P-3): payFirst, for a change the company asks for itself: a charged change waits for its invoice to be paid.
    public PlatformSubscriptionEvent Apply(PlatformSubscriptionQuote quote, string currentPlanCode, Guid? actorUserId, DateTimeOffset utcNow, bool payFirst = false)
    {
        ArgumentNullException.ThrowIfNull(quote);
        RequireChangeable();

        PlatformSubscriptionStatus from = Status;
        Dictionary<string, string> arguments = Describe(quote.TargetPlanCode, quote.TargetVersionNumber, quote.TargetTerm, quote.TargetLicences);
        arguments["fromPlan"] = currentPlanCode;
        arguments["fromLicences"] = Licences.ToString(CultureInfo.InvariantCulture);
        arguments["fromTerm"] = Term.ToString();

        if (quote.Timing == PlatformSubscriptionChangeTiming.AtPeriodEnd)
        {
            ScheduledChange = new PlatformSubscriptionScheduledChange(
                quote.TargetPlanId,
                quote.TargetVersionId,
                quote.TargetTerm,
                quote.TargetLicences,
                quote.EffectiveUtc,
                actorUserId,
                utcNow);
            arguments["effective"] = Stamp(quote.EffectiveUtc);
            MarkAsModified(utcNow);

            return PlatformSubscriptionEvent.Record(this, PlatformSubscriptionEventCodes.ChangeScheduled, from, actorUserId, utcNow, arguments: arguments);
        }

        if (payFirst && quote.ChargeNow > 0m && (Status is PlatformSubscriptionStatus.Active or PlatformSubscriptionStatus.PastDue || quote.EndsTrial))
        {
            PendingChange = new PlatformSubscriptionScheduledChange(quote.TargetPlanId, quote.TargetVersionId, quote.TargetTerm, quote.TargetLicences, utcNow, actorUserId, utcNow);
            arguments["charge"] = quote.ChargeNow.ToString(CultureInfo.InvariantCulture);
            MarkAsModified(utcNow);

            return PlatformSubscriptionEvent.Record(this, PlatformSubscriptionEventCodes.ChangeAwaitingPayment, from, actorUserId, utcNow, arguments: arguments);
        }

        MovePlan(quote.TargetPlanId, quote.TargetVersionId);
        Term = quote.TargetTerm;
        Licences = quote.TargetLicences;
        ScheduledChange = null;
        arguments["charge"] = (Status == PlatformSubscriptionStatus.Trialing ? 0m : quote.ChargeNow).ToString(CultureInfo.InvariantCulture);
        MarkAsModified(utcNow);

        return PlatformSubscriptionEvent.Record(this, PlatformSubscriptionEventCodes.Changed, from, actorUserId, utcNow, arguments: arguments);
    }

    // Billing (owner, 2026-11-19): the change invoice is paid; the change applies now (its charge is already billed).
    public PlatformSubscriptionEvent? ApplyPendingChange(string invoiceNumber, string currentPlanCode, string planCode, int versionNumber, DateTimeOffset utcNow)
    {
        if (PendingChange is not { } pending || Status is not (PlatformSubscriptionStatus.Active or PlatformSubscriptionStatus.PastDue or PlatformSubscriptionStatus.Trialing))
        {
            return null;
        }

        // Owner, 2026-11-27: bought during the trial: the change applies, the trial ends and the paid period starts now.
        if (Status == PlatformSubscriptionStatus.Trialing)
        {
            MovePlan(pending.TargetPlanId, pending.TargetVersionId);
            Term = pending.TargetTerm;
            Licences = pending.TargetLicences;
            PendingChange = null;
            ScheduledChange = null;
            TrialEndsUtc = utcNow;
            PaidAheadUtc = null;
            Status = PlatformSubscriptionStatus.PendingPayment;
            return Activate(PlatformSubscriptionEventCodes.TrialConverted, null, null, utcNow, utcNow, invoiceNumber);
        }

        PlatformSubscriptionStatus from = Status;
        Dictionary<string, string> arguments = Describe(planCode, versionNumber, pending.TargetTerm, pending.TargetLicences);
        arguments["fromPlan"] = currentPlanCode;
        arguments["fromLicences"] = Licences.ToString(CultureInfo.InvariantCulture);
        arguments["fromTerm"] = Term.ToString();
        arguments["invoice"] = invoiceNumber;
        arguments["charge"] = "0";
        MovePlan(pending.TargetPlanId, pending.TargetVersionId);
        Term = pending.TargetTerm;
        Licences = pending.TargetLicences;
        PendingChange = null;
        ScheduledChange = null;
        MarkAsModified(utcNow);

        return PlatformSubscriptionEvent.Record(this, PlatformSubscriptionEventCodes.Changed, from, null, utcNow, arguments: arguments);
    }

    // Billing (owner, 2026-11-19): the change invoice is not paid by its due date; nothing changes.
    public PlatformSubscriptionEvent? LapsePendingChange(string invoiceNumber, DateTimeOffset utcNow)
    {
        if (PendingChange is null)
        {
            return null;
        }

        PendingChange = null;
        MarkAsModified(utcNow);

        return PlatformSubscriptionEvent.Record(this, PlatformSubscriptionEventCodes.PendingChangeLapsed, Status, null, utcNow,
            arguments: new Dictionary<string, string>(StringComparer.Ordinal) { ["invoice"] = invoiceNumber });
    }

    public PlatformSubscriptionEvent CancelScheduledChange(Guid? actorUserId, DateTimeOffset utcNow)
    {
        if (ScheduledChange is null)
        {
            throw new DomainException(PlatformSubscriptionErrors.NoScheduledChange);
        }

        ScheduledChange = null;
        MarkAsModified(utcNow);

        return PlatformSubscriptionEvent.Record(this, PlatformSubscriptionEventCodes.ScheduledChangeCancelled, Status, actorUserId, utcNow);
    }

    // =====================================================
    // METHOD: RENEWAL (owner, D-S2)
    // =====================================================
    // Owner, 2026-11-26: a subscription cancelled at the period end ends on that day whatever its payment state (blocked or waiting for payment too);
    // what it owes stays owed. Unpaid and not cancelled, it is on hold: no new period starts until it is paid.
    public bool IsRenewalDue(DateTimeOffset utcNow)
    {
        return PeriodEndUtc <= utcNow
            && (Status is PlatformSubscriptionStatus.Active or PlatformSubscriptionStatus.PastDue
                || (CancelAtPeriodEnd && Status is PlatformSubscriptionStatus.BlockedForNonPayment or PlatformSubscriptionStatus.PendingPayment));
    }

    // Owner, 2026-11-19 (P-5, P-11): seatsInUse, the devices holding a licence; licenceLimit, the company's limit on the plan it renews on.
    public PlatformSubscriptionRenewal? RenewIfDue(PlatformPlan currentPlan, PlatformPlan? scheduledPlan, DateTimeOffset utcNow, int seatsInUse = 0, int licenceLimit = int.MaxValue)
    {
        ArgumentNullException.ThrowIfNull(currentPlan);

        if (!IsRenewalDue(utcNow))
        {
            return null;
        }

        PlatformSubscriptionStatus from = Status;
        DateTimeOffset boundary = PeriodEndUtc!.Value;

        if (CancelAtPeriodEnd)
        {
            PlatformSubscriptionEvent ended = End(PlatformSubscriptionEndReason.Cancelled, boundary, null, null, utcNow);

            return new PlatformSubscriptionRenewal(ended, true, PlanVersionId, null, null, 0m, currentPlan.CurrencyCode);
        }

        PlatformPlan plan = currentPlan;
        PlatformSubscriptionEvent? dropped = null;

        // P-5: a scheduled decrease while too many devices still hold a licence is dropped; the company renews as it is.
        if (ScheduledChange is { } tooFew && tooFew.TargetLicences < seatsInUse)
        {
            ScheduledChange = null;
            dropped = PlatformSubscriptionEvent.Record(this, PlatformSubscriptionEventCodes.ScheduledChangeDropped, from, null, utcNow,
                arguments: new Dictionary<string, string>(StringComparer.Ordinal)
                {
                    ["licences"] = tooFew.TargetLicences.ToString(CultureInfo.InvariantCulture),
                    ["inUse"] = seatsInUse.ToString(CultureInfo.InvariantCulture)
                });
        }

        // The change waiting for payment belonged to the period that ends.
        PendingChange = null;
        bool applied = ScheduledChange is not null;

        if (ScheduledChange is { } change)
        {
            plan = scheduledPlan is not null && scheduledPlan.Id == change.TargetPlanId
                ? scheduledPlan
                : throw new DomainException(PlatformSubscriptionErrors.PlanNotAvailable);
            PlatformPlanId = change.TargetPlanId;
            PlanVersionId = (plan.Current ?? plan.Version(change.TargetVersionId)).Id;
            ModulesVersionId = null;
            Term = change.TargetTerm;
            Licences = change.TargetLicences;
            ScheduledChange = null;
        }
        else
        {
            PlanVersionId = (plan.Current ?? plan.Version(PlanVersionId)).Id;
            ModulesVersionId = null;
        }

        // P-11: above the limit (an override ended), the licences not in use are dropped and those in use above the limit are billed.
        PlatformSubscriptionEvent? trueUp = null;

        if (!applied && Licences > licenceLimit)
        {
            int kept = Math.Max(licenceLimit, seatsInUse);
            trueUp = PlatformSubscriptionEvent.Record(this, PlatformSubscriptionEventCodes.LicencesTrueUp, from, null, utcNow,
                arguments: new Dictionary<string, string>(StringComparer.Ordinal)
                {
                    ["fromLicences"] = Licences.ToString(CultureInfo.InvariantCulture),
                    ["licences"] = kept.ToString(CultureInfo.InvariantCulture),
                    ["limit"] = licenceLimit.ToString(CultureInfo.InvariantCulture),
                    ["extra"] = (kept - licenceLimit).ToString(CultureInfo.InvariantCulture)
                });
            Licences = kept;
        }

        int periods = 0;
        PlatformSubscriptionEvent? discountEnded = null;

        while (PeriodEndUtc <= utcNow && periods < MaxRenewalsAtOnce)
        {
            PeriodStartUtc = PeriodEndUtc;
            PeriodEndUtc = PlatformPricing.PeriodEnd(PeriodStartUtc!.Value, Term);
            periods++;

            if (ActiveDiscount is { } discount)
            {
                if (discount.AppliesToPeriodStarting(PeriodStartUtc.Value))
                {
                    discount.UsePeriod(PeriodStartUtc.Value, utcNow);
                }
                else
                {
                    discount.End(PlatformDiscountEndReason.Completed, utcNow);
                    discountEnded = PlatformSubscriptionEvent.Record(
                        this,
                        PlatformSubscriptionEventCodes.DiscountEnded,
                        from,
                        null,
                        utcNow,
                        arguments: new Dictionary<string, string>(StringComparer.Ordinal) { ["endReason"] = nameof(PlatformDiscountEndReason.Completed) });
                }
            }
        }

        MarkAsModified(utcNow);

        PlatformPlanVersion version = plan.Version(PlanVersionId);
        decimal amount = PlatformPricing.PeriodAmount(version, Term, Licences);
        decimal off = CurrentPeriodOff(amount);
        Dictionary<string, string> arguments = Describe(plan.Code, version.Number, Term, Licences);
        arguments["periodEnd"] = Stamp(PeriodEndUtc!.Value);
        arguments["amount"] = (amount - off).ToString(CultureInfo.InvariantCulture);

        return new PlatformSubscriptionRenewal(
            PlatformSubscriptionEvent.Record(this, PlatformSubscriptionEventCodes.Renewed, from, null, utcNow, arguments: arguments),
            false,
            PlanVersionId,
            PeriodStartUtc,
            PeriodEndUtc,
            amount,
            version.CurrencyCode,
            off,
            discountEnded)
        {
            ChangeDropped = dropped,
            TrueUp = trueUp
        };
    }

    // =====================================================
    // METHOD: CANCELLATION
    // =====================================================
    public PlatformSubscriptionEvent RequestCancellation(string? reason, Guid? actorUserId, DateTimeOffset utcNow)
    {
        string why = PlatformSubscriptionText.Reason(reason);
        RequireNotEnded();

        if (Status is PlatformSubscriptionStatus.Trialing or PlatformSubscriptionStatus.PendingPayment)
        {
            return End(PlatformSubscriptionEndReason.Cancelled, utcNow, actorUserId, why, utcNow);
        }

        if (Status == PlatformSubscriptionStatus.Suspended)
        {
            throw new DomainException(PlatformSubscriptionErrors.NotAllowedInStatus(Status));
        }

        if (CancelAtPeriodEnd)
        {
            throw new DomainException(PlatformSubscriptionErrors.CancellationAlreadyRequested);
        }

        CancelAtPeriodEnd = true;
        CancellationRequestedUtc = utcNow;
        ScheduledChange = null;
        MarkAsModified(utcNow);

        return PlatformSubscriptionEvent.Record(
            this,
            PlatformSubscriptionEventCodes.CancellationRequested,
            Status,
            actorUserId,
            utcNow,
            why,
            new Dictionary<string, string>(StringComparer.Ordinal) { ["effective"] = Stamp(PeriodEndUtc!.Value) });
    }

    public PlatformSubscriptionEvent Resume(Guid? actorUserId, DateTimeOffset utcNow)
    {
        RequireNotEnded();

        if (!CancelAtPeriodEnd)
        {
            throw new DomainException(PlatformSubscriptionErrors.NoCancellationRequested);
        }

        CancelAtPeriodEnd = false;
        CancellationRequestedUtc = null;
        MarkAsModified(utcNow);

        return PlatformSubscriptionEvent.Record(this, PlatformSubscriptionEventCodes.Resumed, Status, actorUserId, utcNow);
    }

    public PlatformSubscriptionEvent EndNow(string? reason, Guid actorUserId, DateTimeOffset utcNow)
    {
        string why = PlatformSubscriptionText.Reason(reason);
        Guid actor = PlatformSubscriptionText.Actor(actorUserId);
        RequireNotEnded();

        return End(PlatformSubscriptionEndReason.EndedByStaff, utcNow, actor, why, utcNow);
    }

    // =====================================================
    // METHOD: TENANT STATUS (D-S10)
    // =====================================================
    public PlatformSubscriptionEvent? SuspendWithTenant(DateTimeOffset utcNow)
    {
        if (Status is PlatformSubscriptionStatus.Ended or PlatformSubscriptionStatus.Suspended)
        {
            return null;
        }

        PlatformSubscriptionStatus from = Status;
        StatusBeforeSuspension = from;
        MoveTo(PlatformSubscriptionStatus.Suspended, utcNow);

        return PlatformSubscriptionEvent.Record(this, PlatformSubscriptionEventCodes.SuspendedWithTenant, from, null, utcNow);
    }

    public PlatformSubscriptionEvent? RestoreWithTenant(DateTimeOffset utcNow)
    {
        if (Status != PlatformSubscriptionStatus.Suspended)
        {
            return null;
        }

        PlatformSubscriptionStatus target = StatusBeforeSuspension ?? PlatformSubscriptionStatus.Active;
        StatusBeforeSuspension = null;
        MoveTo(target, utcNow);

        return PlatformSubscriptionEvent.Record(this, PlatformSubscriptionEventCodes.RestoredWithTenant, PlatformSubscriptionStatus.Suspended, null, utcNow);
    }

    public PlatformSubscriptionEvent? EndWithTenant(DateTimeOffset utcNow)
    {
        return Status == PlatformSubscriptionStatus.Ended
            ? null
            : End(PlatformSubscriptionEndReason.TenantClosed, utcNow, null, null, utcNow);
    }

    // =====================================================
    // METHOD: DISCOUNTS (D-S18 to D-S24)
    // =====================================================
    public PlatformSubscriptionEvent RequestDiscount(
        PlatformDiscountTerms terms,
        PlatformDiscountSource source,
        Guid? sourceId,
        string? reason,
        bool needsApproval,
        Guid? actorUserId,
        DateTimeOffset utcNow)
    {
        ArgumentNullException.ThrowIfNull(terms);
        string why = PlatformSubscriptionText.Reason(reason);
        RequireChangeable();

        if (PendingDiscount is not null)
        {
            throw new DomainException(PlatformDiscountErrors.AlreadyPending);
        }

        PlatformSubscriptionDiscount discount = new(Id, terms, source, sourceId, why, actorUserId, needsApproval, utcNow);
        _discounts.Add(discount);
        Dictionary<string, string> arguments = terms.Describe();
        arguments["source"] = source.ToString();

        if (needsApproval)
        {
            MarkAsModified(utcNow);

            return PlatformSubscriptionEvent.Record(this, PlatformSubscriptionEventCodes.DiscountRequested, Status, actorUserId, utcNow, why, arguments);
        }

        Activate(discount, utcNow);

        return PlatformSubscriptionEvent.Record(this, PlatformSubscriptionEventCodes.DiscountApplied, Status, actorUserId, utcNow, why, arguments);
    }

    public PlatformSubscriptionEvent ApproveDiscount(Guid discountId, string? reason, Guid actorUserId, DateTimeOffset utcNow)
    {
        Guid actor = PlatformSubscriptionText.Actor(actorUserId);
        RequireChangeable();
        PlatformSubscriptionDiscount discount = Discount(discountId);
        string? why = string.IsNullOrWhiteSpace(reason) ? null : PlatformSubscriptionText.Reason(reason);
        discount.Approve(actor, why, utcNow);
        Activate(discount, utcNow);

        return PlatformSubscriptionEvent.Record(this, PlatformSubscriptionEventCodes.DiscountApproved, Status, actor, utcNow, why, discount.Terms.Describe());
    }

    public PlatformSubscriptionEvent RejectDiscount(Guid discountId, string? reason, Guid actorUserId, DateTimeOffset utcNow)
    {
        Guid actor = PlatformSubscriptionText.Actor(actorUserId);
        string why = PlatformSubscriptionText.Reason(reason);
        PlatformSubscriptionDiscount discount = Discount(discountId);
        discount.Reject(actor, why, utcNow);
        MarkAsModified(utcNow);

        return PlatformSubscriptionEvent.Record(this, PlatformSubscriptionEventCodes.DiscountRejected, Status, actor, utcNow, why, discount.Terms.Describe());
    }

    public PlatformSubscriptionEvent EndDiscount(string? reason, Guid actorUserId, DateTimeOffset utcNow)
    {
        Guid actor = PlatformSubscriptionText.Actor(actorUserId);
        string why = PlatformSubscriptionText.Reason(reason);
        PlatformSubscriptionDiscount discount = ActiveDiscount ?? throw new DomainException(PlatformDiscountErrors.NoActiveDiscount);
        discount.End(PlatformDiscountEndReason.EndedByStaff, utcNow);
        MarkAsModified(utcNow);

        return PlatformSubscriptionEvent.Record(
            this,
            PlatformSubscriptionEventCodes.DiscountEnded,
            Status,
            actor,
            utcNow,
            why,
            new Dictionary<string, string>(StringComparer.Ordinal) { ["endReason"] = nameof(PlatformDiscountEndReason.EndedByStaff) });
    }

    // The discount on the period in progress (0 when none applied to it).
    public decimal CurrentPeriodOff(decimal periodAmount)
    {
        return ActiveDiscount is { } discount && discount.AppliedToPeriod(PeriodStartUtc)
            ? discount.Terms.Off(periodAmount)
            : 0m;
    }

    // The discount on the next period: the first paid period while in a trial
    // or awaiting payment, otherwise the period after the current one.
    public decimal NextPeriodOff(decimal periodAmount, DateTimeOffset utcNow)
    {
        DateTimeOffset start = PeriodEndUtc ?? utcNow;

        return ActiveDiscount is { } discount && discount.AppliesToPeriodStarting(start)
            ? discount.Terms.Off(periodAmount)
            : 0m;
    }

    // =====================================================
    // METHOD: ONE-TIME CHARGES AND SETUP FEE (D-S23)
    // =====================================================
    public decimal SetupFeeFor(PlatformPlanVersion version)
    {
        ArgumentNullException.ThrowIfNull(version);

        return SetupFeeOverride ?? version.SetupFee;
    }

    public PlatformSubscriptionEvent ChangeSetupFee(decimal? amount, PlatformPlanVersion version, string? reason, Guid actorUserId, DateTimeOffset utcNow)
    {
        ArgumentNullException.ThrowIfNull(version);
        Guid actor = PlatformSubscriptionText.Actor(actorUserId);
        string why = PlatformSubscriptionText.Reason(reason);
        RequireNotEnded();

        if (SetupFeeCharged)
        {
            throw new DomainException(PlatformDiscountErrors.SetupFeeCharged);
        }

        if (amount is decimal value && (value < 0m || value > PlatformSubscriptionLimits.MaxPrice || decimal.Round(value, PlatformSubscriptionLimits.MoneyScale) != value))
        {
            throw new DomainException(PlatformDiscountErrors.AmountInvalid);
        }

        decimal before = SetupFeeFor(version);
        SetupFeeOverride = amount;
        MarkAsModified(utcNow);

        return PlatformSubscriptionEvent.Record(
            this,
            PlatformSubscriptionEventCodes.SetupFeeChanged,
            Status,
            actor,
            utcNow,
            why,
            new Dictionary<string, string>(StringComparer.Ordinal)
            {
                ["from"] = before.ToString(CultureInfo.InvariantCulture),
                ["to"] = SetupFeeFor(version).ToString(CultureInfo.InvariantCulture),
                ["currency"] = version.CurrencyCode
            });
    }

    // Shipment cap (owner, 2026-10-29): added by Platform itself when a month closes, so no staff member is named.
    public PlatformSubscriptionEvent AddShipmentCharge(string month, int extraShipments, decimal pricePerShipment, string currencyCode, DateTimeOffset utcNow)
    {
        RequireNotEnded();

        if (extraShipments <= 0 || pricePerShipment <= 0m)
        {
            throw new DomainException(PlatformDiscountErrors.AmountInvalid);
        }

        decimal amount = decimal.Round(extraShipments * pricePerShipment, PlatformSubscriptionLimits.MoneyScale, MidpointRounding.AwayFromZero);

        if (amount <= 0m || amount > PlatformSubscriptionLimits.MaxPrice)
        {
            throw new DomainException(PlatformDiscountErrors.AmountInvalid);
        }

        string text = "Extra shipments " + month + ": " + extraShipments.ToString(CultureInfo.InvariantCulture)
            + " x " + pricePerShipment.ToString("0.00##", CultureInfo.InvariantCulture) + " " + currencyCode;
        PlatformOneTimeCharge charge = new(Id, text, amount, currencyCode, "Shipments above the plan's monthly cap", null, utcNow);
        _charges.Add(charge);
        MarkAsModified(utcNow);

        return PlatformSubscriptionEvent.Record(
            this,
            PlatformSubscriptionEventCodes.ShipmentsCharged,
            Status,
            null,
            utcNow,
            null,
            new Dictionary<string, string>(StringComparer.Ordinal)
            {
                ["month"] = month,
                ["extra"] = extraShipments.ToString(CultureInfo.InvariantCulture),
                ["amount"] = amount.ToString(CultureInfo.InvariantCulture),
                ["currency"] = currencyCode
            });
    }

    public PlatformSubscriptionEvent AddCharge(string? description, decimal amount, string currencyCode, string? reason, Guid actorUserId, DateTimeOffset utcNow)
    {
        Guid actor = PlatformSubscriptionText.Actor(actorUserId);
        string why = PlatformSubscriptionText.Reason(reason);
        RequireNotEnded();
        string text = description?.Trim() ?? string.Empty;

        if (text.Length == 0)
        {
            throw new DomainException(PlatformDiscountErrors.ChargeDescriptionRequired);
        }

        if (text.Length > PlatformDiscountTerms.ChargeDescriptionMaxLength)
        {
            throw new DomainException(PlatformDiscountErrors.ChargeDescriptionTooLong);
        }

        if (amount <= 0m || amount > PlatformSubscriptionLimits.MaxPrice || decimal.Round(amount, PlatformSubscriptionLimits.MoneyScale) != amount)
        {
            throw new DomainException(PlatformDiscountErrors.AmountInvalid);
        }

        PlatformOneTimeCharge charge = new(Id, text, amount, currencyCode, why, actor, utcNow);
        _charges.Add(charge);
        MarkAsModified(utcNow);

        return PlatformSubscriptionEvent.Record(
            this,
            PlatformSubscriptionEventCodes.ChargeAdded,
            Status,
            actor,
            utcNow,
            why,
            new Dictionary<string, string>(StringComparer.Ordinal)
            {
                ["description"] = text,
                ["amount"] = amount.ToString(CultureInfo.InvariantCulture),
                ["currency"] = currencyCode
            });
    }

    public PlatformSubscriptionEvent CancelCharge(Guid chargeId, string? reason, Guid actorUserId, DateTimeOffset utcNow)
    {
        Guid actor = PlatformSubscriptionText.Actor(actorUserId);
        string why = PlatformSubscriptionText.Reason(reason);
        PlatformOneTimeCharge charge = _charges.FirstOrDefault(item => item.Id == chargeId)
            ?? throw new DomainException(PlatformDiscountErrors.ChargeNotFound);
        charge.Cancel(actor, utcNow);
        MarkAsModified(utcNow);

        return PlatformSubscriptionEvent.Record(
            this,
            PlatformSubscriptionEventCodes.ChargeCancelled,
            Status,
            actor,
            utcNow,
            why,
            new Dictionary<string, string>(StringComparer.Ordinal)
            {
                ["description"] = charge.Description,
                ["amount"] = charge.Amount.ToString(CultureInfo.InvariantCulture),
                ["currency"] = charge.CurrencyCode
            });
    }

    // A subscription awaiting payment with nothing to pay (free first period,
    // no setup fee, no pending charge) starts at once: free months need no payment.
    public PlatformSubscriptionEvent? ActivateIfNothingDue(PlatformPlanVersion version, DateTimeOffset utcNow)
    {
        ArgumentNullException.ThrowIfNull(version);

        if (Status != PlatformSubscriptionStatus.PendingPayment)
        {
            return null;
        }

        decimal first = PlatformPricing.PeriodAmount(version, Term, Licences);
        bool nothingDue = first - NextPeriodOff(first, utcNow) == 0m
            && (SetupFeeCharged || SetupFeeFor(version) == 0m)
            && !_charges.Any(item => item.Status == PlatformOneTimeChargeStatus.Pending);

        return nothingDue ? Activate(PlatformSubscriptionEventCodes.ActivatedNothingDue, null, null, utcNow) : null;
    }

    // =====================================================
    // METHOD: HELPERS
    // =====================================================
    private void Activate(PlatformSubscriptionDiscount discount, DateTimeOffset utcNow)
    {
        foreach (PlatformSubscriptionDiscount other in _discounts.Where(item => item.IsActive && item.Id != discount.Id).ToArray())
        {
            other.End(PlatformDiscountEndReason.Replaced, utcNow);
        }

        MarkAsModified(utcNow);
    }

    private PlatformSubscriptionDiscount Discount(Guid discountId)
    {
        return _discounts.FirstOrDefault(item => item.Id == discountId)
            ?? throw new DomainException(PlatformDiscountErrors.DiscountNotFound);
    }

    private PlatformSubscriptionEvent End(
        PlatformSubscriptionEndReason endReason,
        DateTimeOffset endedUtc,
        Guid? actorUserId,
        string? reason,
        DateTimeOffset utcNow)
    {
        PlatformSubscriptionStatus from = Status;
        EndedUtc = endedUtc;
        EndReason = endReason;
        ScheduledChange = null;
        CancelAtPeriodEnd = false;
        StatusBeforeSuspension = null;
        StatusBeforeBlock = null;
        BlockedUtc = null;

        foreach (PlatformSubscriptionDiscount discount in _discounts.Where(item => item.IsActive || item.IsPending))
        {
            discount.End(PlatformDiscountEndReason.SubscriptionEnded, utcNow);
        }

        MoveTo(PlatformSubscriptionStatus.Ended, utcNow);

        return PlatformSubscriptionEvent.Record(
            this,
            PlatformSubscriptionEventCodes.Ended,
            from,
            actorUserId,
            utcNow,
            reason,
            new Dictionary<string, string>(StringComparer.Ordinal) { ["endReason"] = endReason.ToString(), ["duringTrial"] = (from == PlatformSubscriptionStatus.Trialing).ToString() });
    }

    private void MoveTo(PlatformSubscriptionStatus status, DateTimeOffset utcNow)
    {
        Status = status;
        StatusChangedUtc = utcNow;
        MarkAsModified(utcNow);
    }

    private void RequireTrialing()
    {
        if (Status != PlatformSubscriptionStatus.Trialing)
        {
            throw new DomainException(PlatformSubscriptionErrors.NotTrialing);
        }
    }

    private void RequireNotEnded()
    {
        if (Status == PlatformSubscriptionStatus.Ended)
        {
            throw new DomainException(PlatformSubscriptionErrors.Ended);
        }
    }

    // =====================================================
    // METHOD: NEWEST VERSION NOW (owner, 2026-12-10)
    // =====================================================
    // The plan's newest version, when the company may get its modules and limits now: newer than what it has, and taking nothing away.
    public Vixly.Shared.Kernel.Errors.Error? NewestVersionRefusal(PlatformPlan plan)
    {
        ArgumentNullException.ThrowIfNull(plan);

        if (plan.Id != PlatformPlanId || plan.Current is not { } newest || newest.Id == EntitledVersionId)
        {
            return PlatformSubscriptionErrors.AlreadyNewestVersion;
        }

        PlatformPlanVersion now = plan.Version(EntitledVersionId);

        if (newest.Number <= now.Number)
        {
            return PlatformSubscriptionErrors.AlreadyNewestVersion;
        }

        return TakesAway(now, newest) ? PlatformSubscriptionErrors.NewestVersionTakesAway : null;
    }

    public PlatformSubscriptionEvent MoveToNewestVersion(PlatformPlan plan, string? reason, Guid actorUserId, DateTimeOffset utcNow)
    {
        ArgumentNullException.ThrowIfNull(plan);
        string why = PlatformSubscriptionText.Reason(reason);
        Guid actor = PlatformSubscriptionText.Actor(actorUserId);
        RequireChangeable();

        if (NewestVersionRefusal(plan) is { } refused)
        {
            throw new DomainException(refused);
        }

        PlatformPlanVersion from = plan.Version(EntitledVersionId);
        PlatformPlanVersion newest = plan.Current!;
        ModulesVersionId = newest.Id == PlanVersionId ? null : newest.Id;
        MarkAsModified(utcNow);

        return PlatformSubscriptionEvent.Record(
            this,
            PlatformSubscriptionEventCodes.MovedToNewestVersion,
            Status,
            actor,
            utcNow,
            why,
            new Dictionary<string, string>(StringComparer.Ordinal)
            {
                ["plan"] = plan.Code,
                ["fromVersion"] = from.Number.ToString(CultureInfo.InvariantCulture),
                ["version"] = newest.Number.ToString(CultureInfo.InvariantCulture)
            });
    }

    // A module the company has and the newest version lacks, or a limit lowered (0 means no limit).
    private static bool TakesAway(PlatformPlanVersion now, PlatformPlanVersion newest)
    {
        if (now.Features.Any(item => !newest.Includes(item.Feature)))
        {
            return true;
        }

        return Enum.GetValues<PlatformPlanLimitKind>().Any(kind =>
        {
            int before = now.Limit(kind);
            int after = newest.Limit(kind);
            return after != 0 && (before == 0 || after < before);
        });
    }

    // A move to another plan, or to the version the modules already come from, ends the early move.
    private void MovePlan(Guid planId, Guid versionId)
    {
        if (planId != PlatformPlanId || versionId == ModulesVersionId)
        {
            ModulesVersionId = null;
        }

        PlatformPlanId = planId;
        PlanVersionId = versionId;
    }

    private void RequireChangeable()
    {
        RequireNotEnded();

        if (Status is PlatformSubscriptionStatus.Suspended or PlatformSubscriptionStatus.BlockedForNonPayment)
        {
            throw new DomainException(PlatformSubscriptionErrors.NotAllowedInStatus(Status));
        }
    }

    private static PlatformPlanVersion Chosen(PlatformPlan plan, PlatformPlanVersion? fallback = null)
    {
        if (plan.CanBeChosen)
        {
            return plan.Current!;
        }

        return fallback ?? throw new DomainException(PlatformSubscriptionErrors.PlanNotAvailable);
    }

    private static void CheckTermAndLicences(PlatformPlanVersion version, PlatformSubscriptionTerm term, int licences, int maxLicences, int activeLicences)
    {
        if (!Enum.IsDefined(term))
        {
            throw new DomainException(PlatformSubscriptionErrors.TermInvalid);
        }

        if (!version.Offers(term))
        {
            throw new DomainException(PlatformSubscriptionErrors.TermNotOffered);
        }

        if (licences < 1 || licences > PlatformSubscriptionLimits.MaxLicences)
        {
            throw new DomainException(PlatformSubscriptionErrors.LicencesInvalid);
        }

        if (licences < version.MinimumLicences)
        {
            throw new DomainException(PlatformSubscriptionErrors.BelowMinimum(version.MinimumLicences));
        }

        if (licences > maxLicences)
        {
            throw new DomainException(PlatformSubscriptionErrors.AboveLimit(maxLicences));
        }

        if (licences < activeLicences)
        {
            throw new DomainException(PlatformSubscriptionErrors.BelowActiveLicences(activeLicences));
        }
    }

    private static Dictionary<string, string> Describe(string planCode, int versionNumber, PlatformSubscriptionTerm term, int licences)
    {
        return new Dictionary<string, string>(StringComparer.Ordinal)
        {
            ["plan"] = planCode,
            ["version"] = versionNumber.ToString(CultureInfo.InvariantCulture),
            ["term"] = term.ToString(),
            ["licences"] = licences.ToString(CultureInfo.InvariantCulture)
        };
    }

    private static string Stamp(DateTimeOffset value)
    {
        return value.ToString("O", CultureInfo.InvariantCulture);
    }
}
