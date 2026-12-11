using Vixly.Shared.Kernel.Domain;

namespace Vixly.Platform.Domain.CompanyData;

// =========================================================
// FILE: PlatformTenantDeletion.cs
//
// PURPOSE:
// The deletion of a closed company’s data, from the day its account ended (owner, 2026-11-27).
//
// RESPONSIBILITIES:
// - Fix the deletion day and the latest day for an unpaid company when scheduled
// - Move between scheduled, waiting for payment, on hold and ready to delete
// - Cancel when the company is reopened
//
// IMPORTANT NOTES:
// - A hold stops everything, the one-year limit too, until it is lifted
// - Operations deletes the data (package 3); Control only decides when
// - A company closed long before the switch was turned on still gets its reminder before anything is deleted
// =========================================================
public sealed class PlatformTenantDeletion : AuditableEntity
{
    public const int ReasonMaxLength = 500;

    private PlatformTenantDeletion()
    {
    }

    private PlatformTenantDeletion(Guid platformTenantId, DateTimeOffset closedUtc, DateTimeOffset dueUtc, DateTimeOffset limitUtc, DateTimeOffset utcNow)
        : base(utcNow)
    {
        PlatformTenantId = platformTenantId;
        ClosedUtc = closedUtc;
        DueUtc = dueUtc;
        LimitUtc = limitUtc;
        Status = PlatformTenantDeletionStatus.Scheduled;
        StatusChangedUtc = utcNow;
    }

    public Guid PlatformTenantId { get; private set; }

    // The day the account ended.
    public DateTimeOffset ClosedUtc { get; private set; }

    public DateTimeOffset DueUtc { get; private set; }

    // With the payment rule on: the latest day an unpaid company's data is kept.
    public DateTimeOffset LimitUtc { get; private set; }

    public PlatformTenantDeletionStatus Status { get; private set; }

    public DateTimeOffset StatusChangedUtc { get; private set; }

    public string? HoldReason { get; private set; }

    public Guid? HeldByUserId { get; private set; }

    public DateTimeOffset? NoticeSentUtc { get; private set; }

    public DateTimeOffset? ReminderSentUtc { get; private set; }

    // Owner, 2026-11-27: what Operations removed, and when.
    public DateTimeOffset? DeletedUtc { get; private set; }

    public long DeletedRows { get; private set; }

    public int DeletedFiles { get; private set; }

    // When Control removed its own copy of the company's details (package 4).
    public DateTimeOffset? CleanedUtc { get; private set; }

    public bool IsOpen => Status is not (PlatformTenantDeletionStatus.Deleted or PlatformTenantDeletionStatus.Cancelled);

    // Scheduled at least a reminder ahead, so a company closed long ago is warned before anything is deleted.
    public static PlatformTenantDeletion Schedule(Guid platformTenantId, DateTimeOffset closedUtc, PlatformCompanyDataSettings settings, DateTimeOffset utcNow)
    {
        ArgumentNullException.ThrowIfNull(settings);

        if (platformTenantId == Guid.Empty)
        {
            throw new DomainException(PlatformCompanyDataErrors.DeletionNotFound);
        }

        DateTimeOffset due = Later(closedUtc.AddDays(settings.DeleteAfterDays), utcNow.AddDays(settings.ReminderDays));
        return new PlatformTenantDeletion(platformTenantId, closedUtc, due, Later(closedUtc.AddDays(settings.UnpaidKeepDays), due), utcNow);
    }

    // Where it stands now; true when it moved. owes: the payment rule is on and the company owes money.
    public bool Advance(bool owes, DateTimeOffset utcNow)
    {
        if (Status is not (PlatformTenantDeletionStatus.Scheduled or PlatformTenantDeletionStatus.WaitingForPayment))
        {
            return false;
        }

        PlatformTenantDeletionStatus next = utcNow < DueUtc
            ? PlatformTenantDeletionStatus.Scheduled
            : owes && utcNow < LimitUtc ? PlatformTenantDeletionStatus.WaitingForPayment : PlatformTenantDeletionStatus.ReadyToDelete;
        return MoveTo(next, utcNow);
    }

    public void Hold(string? reason, Guid actorUserId, DateTimeOffset utcNow)
    {
        string why = reason?.Trim() ?? string.Empty;

        if (why.Length == 0 || why.Length > ReasonMaxLength)
        {
            throw new DomainException(PlatformCompanyDataErrors.ReasonRequired);
        }

        if (Status is not (PlatformTenantDeletionStatus.Scheduled or PlatformTenantDeletionStatus.WaitingForPayment or PlatformTenantDeletionStatus.ReadyToDelete))
        {
            throw new DomainException(PlatformCompanyDataErrors.CannotHold);
        }

        HoldReason = why;
        HeldByUserId = actorUserId;
        MoveTo(PlatformTenantDeletionStatus.OnHold, utcNow);
    }

    // Back to scheduled; the next run works out where it stands.
    public void Release(DateTimeOffset utcNow)
    {
        if (Status != PlatformTenantDeletionStatus.OnHold)
        {
            throw new DomainException(PlatformCompanyDataErrors.NotHeld);
        }

        HoldReason = null;
        HeldByUserId = null;
        MoveTo(PlatformTenantDeletionStatus.Scheduled, utcNow);
    }

    // The company was reopened before its data was deleted.
    public bool Cancel(DateTimeOffset utcNow) =>
        Status is not (PlatformTenantDeletionStatus.Deleting or PlatformTenantDeletionStatus.Deleted or PlatformTenantDeletionStatus.Cancelled)
        && MoveTo(PlatformTenantDeletionStatus.Cancelled, utcNow);

    // Ready, and nothing holds it: Operations is asked to delete.
    public bool StartDeleting(DateTimeOffset utcNow) => Status == PlatformTenantDeletionStatus.ReadyToDelete && MoveTo(PlatformTenantDeletionStatus.Deleting, utcNow);

    // Operations reports that nothing of the company is left; false when already recorded.
    public bool Deleted(long rows, int files, DateTimeOffset utcNow)
    {
        if (Status != PlatformTenantDeletionStatus.Deleting)
        {
            return false;
        }

        DeletedRows = Math.Max(0, rows);
        DeletedFiles = Math.Max(0, files);
        DeletedUtc = utcNow;
        return MoveTo(PlatformTenantDeletionStatus.Deleted, utcNow);
    }

    public void Cleaned(DateTimeOffset utcNow)
    {
        CleanedUtc ??= utcNow;
        MarkAsModified(utcNow);
    }

    public void NoticeSent(DateTimeOffset utcNow)
    {
        NoticeSentUtc ??= utcNow;
        MarkAsModified(utcNow);
    }

    public bool ReminderDue(int reminderDays, DateTimeOffset utcNow) =>
        ReminderSentUtc is null && Status == PlatformTenantDeletionStatus.Scheduled && utcNow >= DueUtc.AddDays(-reminderDays);

    public void ReminderSent(DateTimeOffset utcNow)
    {
        ReminderSentUtc ??= utcNow;
        MarkAsModified(utcNow);
    }

    private bool MoveTo(PlatformTenantDeletionStatus status, DateTimeOffset utcNow)
    {
        if (Status == status)
        {
            return false;
        }

        Status = status;
        StatusChangedUtc = utcNow;
        MarkAsModified(utcNow);
        return true;
    }

    private static DateTimeOffset Later(DateTimeOffset first, DateTimeOffset second) => first > second ? first : second;
}
