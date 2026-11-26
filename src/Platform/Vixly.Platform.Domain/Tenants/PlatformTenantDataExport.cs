using Vixly.Shared.Kernel.Domain;

namespace Vixly.Platform.Domain.Tenants;

// =========================================================
// FILE: PlatformTenantDataExport.cs
//
// PURPOSE:
// A data export Control asked Operations for, for a company whose account ended (owner, 2026-11-26).
//
// RESPONSIBILITIES:
// - Hold who asked and when, and what Operations reported: sent to whom and until when, or why it failed
// - Say whether one is still open, so only one runs at a time
//
// IMPORTANT NOTES:
// - Control never holds the data or the link, only this record
// - Asked within 30 days after the account ended (the terms with companies, §5.4)
// - A report for a request already answered changes nothing, so a retried report is harmless
// =========================================================
public sealed class PlatformTenantDataExport : AuditableEntity
{
    public const int WindowDays = 30;

    public const int AddressMaxLength = 320;

    public const int CodeMaxLength = 100;

    private PlatformTenantDataExport()
    {
    }

    private PlatformTenantDataExport(Guid platformTenantId, Guid requestedByUserId, DateTimeOffset utcNow)
        : base(utcNow)
    {
        PlatformTenantId = platformTenantId;
        RequestedByUserId = requestedByUserId;
        Status = PlatformTenantDataExportStatus.Requested;
    }

    public Guid PlatformTenantId { get; private set; }

    public Guid RequestedByUserId { get; private set; }

    public PlatformTenantDataExportStatus Status { get; private set; }

    public string? SentTo { get; private set; }

    public DateTimeOffset? ExpiresUtc { get; private set; }

    public DateTimeOffset? ReportedUtc { get; private set; }

    public string? FailureCode { get; private set; }

    // Still being prepared, or its link still works.
    public bool IsOpen(DateTimeOffset utcNow) => Status == PlatformTenantDataExportStatus.Requested || (Status == PlatformTenantDataExportStatus.Ready && ExpiresUtc > utcNow);

    public static PlatformTenantDataExport Request(Guid platformTenantId, Guid requestedByUserId, DateTimeOffset utcNow)
    {
        if (platformTenantId == Guid.Empty || requestedByUserId == Guid.Empty)
        {
            throw new DomainException(PlatformTenantErrors.TenantRequired);
        }

        return new PlatformTenantDataExport(platformTenantId, requestedByUserId, utcNow);
    }

    // Returns false when the request was already answered.
    public bool Report(bool ready, string? sentTo, DateTimeOffset? expiresUtc, string? failureCode, DateTimeOffset utcNow)
    {
        if (Status != PlatformTenantDataExportStatus.Requested)
        {
            return false;
        }

        string? address = string.IsNullOrWhiteSpace(sentTo) ? null : sentTo.Trim();
        string? code = string.IsNullOrWhiteSpace(failureCode) ? null : failureCode.Trim();

        if (ready ? address is null || expiresUtc is null : code is null)
        {
            throw new DomainException(PlatformTenantDataExportErrors.ResultInvalid);
        }

        if (address?.Length > AddressMaxLength || code?.Length > CodeMaxLength)
        {
            throw new DomainException(PlatformTenantDataExportErrors.ResultInvalid);
        }

        Status = ready ? PlatformTenantDataExportStatus.Ready : PlatformTenantDataExportStatus.Failed;
        SentTo = ready ? address : null;
        ExpiresUtc = ready ? expiresUtc : null;
        FailureCode = ready ? null : code;
        ReportedUtc = utcNow;
        MarkAsModified(utcNow);
        return true;
    }
}
