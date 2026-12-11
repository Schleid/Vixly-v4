using Vixly.Operations.Domain.Common;

namespace Vixly.Operations.Domain.Insurance;

// =========================================================
// FILE: OperationsInsuranceCertificate.cs
//
// PURPOSE:
// The proof that a customer insured a shipment: its number, the cover and policy it sits under, when the terms were accepted (Slice 5B, design section 4).
//
// RESPONSIBILITIES:
// - Issue a certificate when the customer insures; void it when the customer drops the cover or the shipment is cancelled
// - Keep the declared value and premium once final
// - Go on one declaration to the insurer, once final (claims step 3, 2026-11-08)
//
// IMPORTANT NOTES:
// - One live certificate per shipment
// - While provisional, the value and premium shown are those of the shipment today; they are fixed when it leaves (Slice 5)
// =========================================================
public sealed class OperationsInsuranceCertificate : OperationsEntity
{
    private OperationsInsuranceCertificate()
    {
        Number = string.Empty;
    }

    private OperationsInsuranceCertificate(Guid tenantId, DateTimeOffset utcNow)
        : base(tenantId, utcNow)
    {
        Number = string.Empty;
    }

    public string Number { get; private set; }

    public Guid ShipmentId { get; private set; }

    public Guid CustomerId { get; private set; }

    public Guid PlanId { get; private set; }

    public Guid? PolicyId { get; private set; }

    public Vixly.Operations.Domain.Charges.OperationsTransportMode Mode { get; private set; }

    public DateTimeOffset AcceptedUtc { get; private set; }

    // Owner, 2026-12-03 (legal package 7b): the insurance version accepted, the language shown and the fingerprint of its terms text.
    // Certificates issued before 4.0.321 carry the version in effect on the acceptance date, marked inferred, with no language or fingerprint.
    public Guid? TermsVersionId { get; private set; }

    public string? TermsLanguage { get; private set; }

    public string? TermsSha256 { get; private set; }

    public bool TermsInferred { get; private set; }

    public void RecordTerms(Guid? versionId, string? language, string? sha256)
    {
        (TermsVersionId, TermsLanguage, TermsSha256, TermsInferred) = (versionId, versionId is null ? null : language, versionId is null ? null : sha256, false);
    }

    public OperationsCertificateStatus Status { get; private set; }

    public decimal? DeclaredValue { get; private set; }

    public decimal? Premium { get; private set; }

    public string? CurrencyCode { get; private set; }

    public DateTimeOffset? VoidedUtc { get; private set; }

    // The declaration to the insurer it went on (claims step 3, 2026-11-08); once only.
    public Guid? DeclarationId { get; private set; }

    public bool IsLive => Status != OperationsCertificateStatus.Void;

    public static OperationsInsuranceCertificate Issue(Guid tenantId, string number, Guid shipmentId, Guid customerId, Guid planId, Guid? policyId,
        Vixly.Operations.Domain.Charges.OperationsTransportMode mode, DateTimeOffset acceptedUtc, DateTimeOffset utcNow)
    {
        ArgumentException.ThrowIfNullOrWhiteSpace(number);
        return new OperationsInsuranceCertificate(tenantId, utcNow)
        {
            Number = number, ShipmentId = shipmentId, CustomerId = customerId, PlanId = planId, PolicyId = policyId, Mode = mode, AcceptedUtc = acceptedUtc,
            Status = OperationsCertificateStatus.Provisional
        };
    }

    // The customer accepted the terms again (a change of the shipment): the cover and policy in force now.
    public void Renew(Guid planId, Guid? policyId, Vixly.Operations.Domain.Charges.OperationsTransportMode mode, DateTimeOffset acceptedUtc, DateTimeOffset utcNow)
    {
        if (Status == OperationsCertificateStatus.Provisional)
        {
            (PlanId, PolicyId, Mode, AcceptedUtc) = (planId, policyId, mode, acceptedUtc);
            MarkAsModified(utcNow);
        }
    }

    public void Void(DateTimeOffset utcNow)
    {
        if (Status == OperationsCertificateStatus.Provisional)
        {
            (Status, VoidedUtc) = (OperationsCertificateStatus.Void, utcNow);
            MarkAsModified(utcNow);
        }
    }

    // The shipment was booked: its value and premium are fixed (design section 4). Nothing changes them after.
    public void MakeFinal(decimal declaredValue, decimal premium, string currencyCode, DateTimeOffset utcNow)
    {
        ArgumentException.ThrowIfNullOrWhiteSpace(currencyCode);

        if (Status == OperationsCertificateStatus.Provisional)
        {
            (Status, DeclaredValue, Premium, CurrencyCode) = (OperationsCertificateStatus.Final, Math.Max(0m, declaredValue), Math.Max(0m, premium), currencyCode.Trim().ToUpperInvariant());
            MarkAsModified(utcNow);
        }
    }

    // On a declaration to the insurer: only a final certificate, and only once.
    internal void Declare(Guid declarationId, DateTimeOffset utcNow)
    {
        if (Status != OperationsCertificateStatus.Final || DeclarationId is not null || declarationId == Guid.Empty)
        {
            throw new Vixly.Shared.Kernel.Domain.DomainException(OperationsInsuranceErrors.DeclarationInvalid);
        }

        DeclarationId = declarationId;
        MarkAsModified(utcNow);
    }
}
