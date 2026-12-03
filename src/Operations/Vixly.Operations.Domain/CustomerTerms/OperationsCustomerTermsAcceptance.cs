using Vixly.Operations.Domain.Common;
using Vixly.Shared.Kernel.Domain;

namespace Vixly.Operations.Domain.CustomerTerms;

// =========================================================
// FILE: OperationsCustomerTermsAcceptance.cs
//
// PURPOSE:
// A customer's acceptance of one version of the company's terms (owner, 2026-11-25).
//
// RESPONSIBILITIES:
// - Record the version, language and exact text accepted, when and how
//
// IMPORTANT NOTES:
// - Online: the address and browser; at the counter or on paper: the staff member and the signature or scan
// - Never changed once written
// =========================================================
public sealed class OperationsCustomerTermsAcceptance : OperationsEntity
{
    private OperationsCustomerTermsAcceptance()
    {
        Version = string.Empty;
        Language = string.Empty;
        Sha256 = string.Empty;
    }

    private OperationsCustomerTermsAcceptance(Guid tenantId, Guid customerId, OperationsCustomerTermsDocument terms, string? language, OperationsCustomerTermsSource source, DateTimeOffset utcNow)
        : base(tenantId, utcNow)
    {
        if (customerId == Guid.Empty)
        {
            throw new DomainException(OperationsCustomerTermsErrors.NotFound);
        }

        if (terms.Kind != OperationsCustomerTermsKind.Terms || !terms.IsInEffect(utcNow))
        {
            throw new DomainException(OperationsCustomerTermsErrors.NotInEffect);
        }

        CustomerId = customerId;
        DocumentId = terms.Id;
        Version = terms.Version;
        Language = terms.Shown(language);
        Sha256 = terms.Sha256(Language);
        Source = source;
        AcceptedUtc = utcNow;
    }

    public Guid CustomerId { get; private set; }

    public Guid DocumentId { get; private set; }

    public string Version { get; private set; }

    public string Language { get; private set; }

    public string Sha256 { get; private set; }

    public OperationsCustomerTermsSource Source { get; private set; }

    public DateTimeOffset AcceptedUtc { get; private set; }

    public string? ClientIp { get; private set; }

    public string? UserAgent { get; private set; }

    public Guid? RecordedByUserId { get; private set; }

    // The signature or the scanned paper in the file store.
    public string? EvidenceKey { get; private set; }

    public static OperationsCustomerTermsAcceptance Online(Guid tenantId, Guid customerId, OperationsCustomerTermsDocument terms, string? language, bool atSignUp, string? clientIp, string? userAgent,
        DateTimeOffset utcNow)
    {
        ArgumentNullException.ThrowIfNull(terms);
        return new OperationsCustomerTermsAcceptance(tenantId, customerId, terms, language, atSignUp ? OperationsCustomerTermsSource.SignUp : OperationsCustomerTermsSource.SignIn, utcNow)
        {
            ClientIp = Cut(clientIp, OperationsCustomerTermsLimits.IpMaxLength),
            UserAgent = Cut(userAgent, OperationsCustomerTermsLimits.UserAgentMaxLength)
        };
    }

    public static OperationsCustomerTermsAcceptance ByStaff(Guid tenantId, Guid customerId, OperationsCustomerTermsDocument terms, string? language, bool onPaper, Guid staffUserId, string? evidenceKey,
        DateTimeOffset utcNow)
    {
        ArgumentNullException.ThrowIfNull(terms);

        if (staffUserId == Guid.Empty)
        {
            throw new DomainException(OperationsCustomerTermsErrors.ActorRequired);
        }

        return new OperationsCustomerTermsAcceptance(tenantId, customerId, terms, language, onPaper ? OperationsCustomerTermsSource.Paper : OperationsCustomerTermsSource.Counter, utcNow)
        {
            RecordedByUserId = staffUserId,
            EvidenceKey = Cut(evidenceKey, OperationsCustomerTermsLimits.EvidenceKeyMaxLength)
        };
    }

    private static string? Cut(string? value, int max)
    {
        string? text = string.IsNullOrWhiteSpace(value) ? null : new string(value.Trim().Where(character => !char.IsControl(character)).ToArray());
        return text is { Length: > 0 } ? text[..Math.Min(text.Length, max)] : null;
    }
}
