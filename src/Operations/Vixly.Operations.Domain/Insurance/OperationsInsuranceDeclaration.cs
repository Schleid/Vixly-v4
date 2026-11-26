using Vixly.Operations.Domain.Common;
using Vixly.Shared.Kernel.Domain;

namespace Vixly.Operations.Domain.Insurance;

// =========================================================
// FILE: OperationsInsuranceDeclaration.cs
//
// PURPOSE:
// A declaration to the insurer (the bordereau): the insured shipments of one period under one policy (Slice 5B design sections 3 and 4; claims step 3, 2026-11-08).
//
// RESPONSIBILITIES:
// - Gather the final certificates of the period that were never declared, and mark each one as declared here
// - Record who prepared it, and when it was sent to the insurer
//
// IMPORTANT NOTES:
// - Only for a customer-shipments policy that asks for declarations (monthly or quarterly), once its period has ended; one declaration per policy and period
// - A certificate goes on one declaration only: one finished late goes on the next declaration
// - Prepared, it does not change; the file is built from its certificates
// =========================================================
public sealed class OperationsInsuranceDeclaration : OperationsEntity
{
    private OperationsInsuranceDeclaration()
    {
    }

    private OperationsInsuranceDeclaration(Guid tenantId, DateTimeOffset utcNow)
        : base(tenantId, utcNow)
    {
    }

    public Guid PolicyId { get; private set; }

    public DateOnly PeriodFrom { get; private set; }

    public DateOnly PeriodTo { get; private set; }

    public int Count { get; private set; }

    public Guid PreparedByUserId { get; private set; }

    public DateTimeOffset? SentUtc { get; private set; }

    public Guid? SentByUserId { get; private set; }

    public bool IsSent => SentUtc is not null;

    // The period that ended last before this day: the previous month or quarter.
    public static (DateOnly From, DateOnly To)? LastPeriod(OperationsDeclarationFrequency frequency, DateOnly today)
    {
        DateOnly month = new(today.Year, today.Month, 1);
        DateOnly quarter = new(today.Year, ((today.Month - 1) / 3 * 3) + 1, 1);

        return frequency switch
        {
            OperationsDeclarationFrequency.Monthly => (month.AddMonths(-1), month.AddDays(-1)),
            OperationsDeclarationFrequency.Quarterly => (quarter.AddMonths(-3), quarter.AddDays(-1)),
            _ => null
        };
    }

    // Today is the company's day: the period must have ended.
    public static OperationsInsuranceDeclaration Prepare(Guid tenantId, OperationsInsurancePolicy policy, DateOnly from, DateOnly to, IReadOnlyList<OperationsInsuranceCertificate> certificates,
        Guid userId, DateOnly today, DateTimeOffset utcNow)
    {
        ArgumentNullException.ThrowIfNull(policy);
        ArgumentNullException.ThrowIfNull(certificates);

        if (policy.Scope != OperationsPolicyScope.CustomerShipments || policy.Declarations == OperationsDeclarationFrequency.None
            || to < from || to >= today || policy.StartsOn > to)
        {
            throw new DomainException(OperationsInsuranceErrors.DeclarationNotDue);
        }

        if (userId == Guid.Empty || certificates.Any(certificate => certificate.PolicyId != policy.Id))
        {
            throw new DomainException(OperationsInsuranceErrors.DeclarationInvalid);
        }

        OperationsInsuranceDeclaration declaration = new(tenantId, utcNow)
        {
            PolicyId = policy.Id, PeriodFrom = from, PeriodTo = to, Count = certificates.Count, PreparedByUserId = userId
        };

        foreach (OperationsInsuranceCertificate certificate in certificates)
        {
            certificate.Declare(declaration.Id, utcNow);
        }

        return declaration;
    }

    public void MarkSent(Guid userId, DateTimeOffset utcNow)
    {
        if (IsSent)
        {
            throw new DomainException(OperationsInsuranceErrors.DeclarationSent);
        }

        if (userId == Guid.Empty)
        {
            throw new DomainException(OperationsInsuranceErrors.DeclarationInvalid);
        }

        (SentUtc, SentByUserId) = (utcNow, userId);
        MarkAsModified(utcNow);
    }
}
