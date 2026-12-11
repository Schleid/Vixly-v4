using Vixly.Operations.Domain.Common;
using Vixly.Shared.Kernel.Domain;

namespace Vixly.Operations.Domain.CustomerTerms;

// =========================================================
// FILE: OperationsStaffDocumentAcceptance.cs
//
// PURPOSE:
// A staff member read the staff notice, or a partner or support agent accepted the agreement (owner, 2026-12-03, legal package 7a).
//
// RESPONSIBILITIES:
// - Record the version, language and exact text (fingerprint), when, from where
//
// IMPORTANT NOTES:
// - Never changed once written
// - Only a published version in effect, and only the staff kinds
// =========================================================
public sealed class OperationsStaffDocumentAcceptance : OperationsEntity
{
    private OperationsStaffDocumentAcceptance()
    {
        Version = string.Empty;
        Language = string.Empty;
        Sha256 = string.Empty;
    }

    private OperationsStaffDocumentAcceptance(Guid tenantId, DateTimeOffset utcNow)
        : base(tenantId, utcNow)
    {
        Version = string.Empty;
        Language = string.Empty;
        Sha256 = string.Empty;
    }

    public Guid UserId { get; private set; }

    public Guid DocumentId { get; private set; }

    public OperationsCustomerTermsKind Kind { get; private set; }

    public string Version { get; private set; }

    public string Language { get; private set; }

    public string Sha256 { get; private set; }

    public DateTimeOffset AcceptedUtc { get; private set; }

    public string? ClientIp { get; private set; }

    public string? UserAgent { get; private set; }

    public static OperationsStaffDocumentAcceptance Record(Guid tenantId, Guid userId, OperationsCustomerTermsDocument document, string? language, string? clientIp, string? userAgent,
        DateTimeOffset utcNow)
    {
        ArgumentNullException.ThrowIfNull(document);

        if (userId == Guid.Empty)
        {
            throw new DomainException(OperationsCustomerTermsErrors.ActorRequired);
        }

        if (!document.IsForStaff || !document.IsInEffect(utcNow))
        {
            throw new DomainException(OperationsCustomerTermsErrors.NotInEffect);
        }

        string shown = document.Shown(language);
        return new OperationsStaffDocumentAcceptance(tenantId, utcNow)
        {
            UserId = userId,
            DocumentId = document.Id,
            Kind = document.Kind,
            Version = document.Version,
            Language = shown,
            Sha256 = document.Sha256(shown),
            AcceptedUtc = utcNow,
            ClientIp = Cut(clientIp, OperationsCustomerTermsLimits.IpMaxLength),
            UserAgent = Cut(userAgent, OperationsCustomerTermsLimits.UserAgentMaxLength)
        };
    }

    private static string? Cut(string? value, int max)
    {
        string? text = string.IsNullOrWhiteSpace(value) ? null : new string(value.Trim().Where(character => !char.IsControl(character)).ToArray());
        return text is { Length: > 0 } ? text[..Math.Min(text.Length, max)] : null;
    }
}
