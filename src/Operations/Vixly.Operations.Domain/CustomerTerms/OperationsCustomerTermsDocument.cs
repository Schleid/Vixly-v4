using System.Security.Cryptography;
using System.Text;
using Vixly.Operations.Domain.Common;
using Vixly.Shared.Kernel.Domain;
using Vixly.Shared.Kernel.Localization;

namespace Vixly.Operations.Domain.CustomerTerms;

// =========================================================
// FILE: OperationsCustomerTermsDocument.cs
//
// PURPOSE:
// One version of the company's terms of service or privacy notice for its customers (owner, 2026-11-25).
//
// RESPONSIBILITIES:
// - Hold the version, the dates and the text in English, French and Spanish
// - Change a draft; publish it once English is written and no point is left open
//
// IMPORTANT NOTES:
// - A published version never changes: a change is a new version
// - Text is Markdown, rendered without raw HTML; a missing language shows the English text
// - The privacy notice is never accepted, only shown
// =========================================================
public sealed class OperationsCustomerTermsDocument : OperationsEntity
{
    private OperationsCustomerTermsDocument()
    {
        Version = string.Empty;
    }

    private OperationsCustomerTermsDocument(Guid tenantId, OperationsCustomerTermsKind kind, string version, Guid actorUserId, DateTimeOffset utcNow)
        : base(tenantId, utcNow)
    {
        Kind = kind;
        Version = version;
        Status = OperationsCustomerTermsStatus.Draft;
        AcceptanceRequired = kind == OperationsCustomerTermsKind.Terms;
        CreatedByUserId = actorUserId;
    }

    public OperationsCustomerTermsKind Kind { get; private set; }

    public string Version { get; private set; }

    public OperationsCustomerTermsStatus Status { get; private set; }

    // Terms only: false is "notice only", for a small change (a typo, a new phone number).
    public bool AcceptanceRequired { get; private set; }

    // Null on a draft: it takes effect when it is published.
    public DateTimeOffset? EffectiveUtc { get; private set; }

    public DateTimeOffset? PublishedUtc { get; private set; }

    public Guid? PublishedByUserId { get; private set; }

    public Guid CreatedByUserId { get; private set; }

    public string? BodyEn { get; private set; }

    public string? BodyFr { get; private set; }

    public string? BodyEs { get; private set; }

    public string? SummaryEn { get; private set; }

    public string? SummaryFr { get; private set; }

    public string? SummaryEs { get; private set; }

    // Asked at publish: tell the active customers by email once it takes effect. The cursor lets the sending resume where it stopped.
    public bool EmailCustomers { get; private set; }

    public Guid? EmailCursor { get; private set; }

    public DateTimeOffset? EmailedUtc { get; private set; }

    public bool IsDraft => Status == OperationsCustomerTermsStatus.Draft;

    // Owner, 2026-12-03: the staff notice and the partner agreement are for the company's own people, never shown on its website or emailed to customers.
    public bool IsForStaff => Kind is OperationsCustomerTermsKind.StaffNotice or OperationsCustomerTermsKind.PartnerAgreement;

    // Owner, 2026-12-03 (legal package 7b): the waybill conditions, one per transport mode.
    public bool IsWaybill => Kind is OperationsCustomerTermsKind.WaybillAir or OperationsCustomerTermsKind.WaybillOcean or OperationsCustomerTermsKind.WaybillGround;

    // The Zelle terms and the waybill conditions are short texts, never emailed to customers.
    public bool IsShortText => Kind == OperationsCustomerTermsKind.ZelleTerms || IsWaybill;

    public static OperationsCustomerTermsKind WaybillFor(Vixly.Operations.Domain.Charges.OperationsTransportMode mode) => mode switch
    {
        Vixly.Operations.Domain.Charges.OperationsTransportMode.Ocean => OperationsCustomerTermsKind.WaybillOcean,
        Vixly.Operations.Domain.Charges.OperationsTransportMode.Air => OperationsCustomerTermsKind.WaybillAir,
        _ => OperationsCustomerTermsKind.WaybillGround
    };

    public bool NeedsAcceptance => Kind == OperationsCustomerTermsKind.Terms && AcceptanceRequired;

    public bool IsInEffect(DateTimeOffset utcNow) => Status == OperationsCustomerTermsStatus.Published && EffectiveUtc is { } effective && effective <= utcNow;

    public static OperationsCustomerTermsDocument CreateDraft(Guid tenantId, OperationsCustomerTermsKind kind, string? version, Guid actorUserId, DateTimeOffset utcNow)
    {
        if (!Enum.IsDefined(kind))
        {
            throw new DomainException(OperationsCustomerTermsErrors.KindInvalid);
        }

        if (actorUserId == Guid.Empty)
        {
            throw new DomainException(OperationsCustomerTermsErrors.ActorRequired);
        }

        return new OperationsCustomerTermsDocument(tenantId, kind, Label(version), actorUserId, utcNow);
    }

    public void ChangeDraft(string? version, bool acceptanceRequired, DateTimeOffset? effectiveUtc, DateTimeOffset utcNow)
    {
        EnsureDraft();
        Version = Label(version);
        AcceptanceRequired = Kind == OperationsCustomerTermsKind.Terms && acceptanceRequired;
        EffectiveUtc = effectiveUtc?.ToUniversalTime();
        MarkAsModified(utcNow);
    }

    public void ChangeText(string? language, string? body, string? summary, DateTimeOffset utcNow)
    {
        EnsureDraft();
        string text = Clean(body);

        if (text.Length > OperationsCustomerTermsLimits.BodyMaxLength)
        {
            throw new DomainException(OperationsCustomerTermsErrors.TextTooLong);
        }

        string? brief = string.IsNullOrWhiteSpace(summary) ? null : summary.Trim().Replace("\r\n", "\n", StringComparison.Ordinal);

        if (brief is { Length: > OperationsCustomerTermsLimits.SummaryMaxLength } || (brief?.Any(character => char.IsControl(character) && character != '\n') ?? false))
        {
            throw new DomainException(OperationsCustomerTermsErrors.SummaryInvalid);
        }

        string? stored = text.Length == 0 ? null : text;

        switch (Language(language))
        {
            case "fr":
                (BodyFr, SummaryFr) = (stored, brief);
                break;
            case "es":
                (BodyEs, SummaryEs) = (stored, brief);
                break;
            default:
                (BodyEn, SummaryEn) = (stored, brief);
                break;
        }

        MarkAsModified(utcNow);
    }

    public void Publish(Guid actorUserId, DateTimeOffset utcNow, bool emailCustomers = false)
    {
        EnsureDraft();

        if (actorUserId == Guid.Empty)
        {
            throw new DomainException(OperationsCustomerTermsErrors.ActorRequired);
        }

        if (string.IsNullOrWhiteSpace(BodyEn))
        {
            throw new DomainException(OperationsCustomerTermsErrors.EnglishRequired);
        }

        if (HasOpenPoints)
        {
            throw new DomainException(OperationsCustomerTermsErrors.MarkersLeft);
        }

        int shortLimit = Kind == OperationsCustomerTermsKind.ZelleTerms ? OperationsCustomerTermsLimits.ZelleBodyMaxLength : OperationsCustomerTermsLimits.WaybillBodyMaxLength;

        if (IsShortText && new[] { BodyEn, BodyFr, BodyEs }.Any(body => body is { } text && text.Length > shortLimit))
        {
            throw new DomainException(OperationsCustomerTermsErrors.ShortTextTooLong);
        }

        Status = OperationsCustomerTermsStatus.Published;
        // The Zelle terms take effect when published: the payment panels show the terms in effect, never a coming version.
        EffectiveUtc = Kind != OperationsCustomerTermsKind.ZelleTerms && EffectiveUtc is { } effective && effective > utcNow ? effective : utcNow;
        PublishedUtc = utcNow;
        PublishedByUserId = actorUserId;
        EmailCustomers = emailCustomers && !IsForStaff && !IsShortText;
        MarkAsModified(utcNow);
    }

    public bool EmailDue(DateTimeOffset utcNow) => EmailCustomers && EmailedUtc is null && IsInEffect(utcNow);

    // The customers are emailed in the order of their id; the last one done is kept, and the end is marked once.
    public void EmailProgress(Guid? lastCustomerId, bool finished, DateTimeOffset utcNow)
    {
        if (!EmailCustomers || EmailedUtc is not null)
        {
            return;
        }

        EmailCursor = lastCustomerId ?? EmailCursor;
        EmailedUtc = finished ? utcNow : null;
        MarkAsModified(utcNow);
    }

    // A point the company must decide is written [[ … ]] in the template; none may be published.
    public bool HasOpenPoints => new[] { BodyEn, BodyFr, BodyEs, SummaryEn, SummaryFr, SummaryEs }
        .Any(text => text?.Contains(OperationsCustomerTermsLimits.OpenMarker, StringComparison.Ordinal) == true);

    public bool Has(string? language) => Lenient(language) switch
    {
        "fr" => BodyFr is not null,
        "es" => BodyEs is not null,
        _ => BodyEn is not null
    };

    // The language a customer reads: theirs when written, otherwise English.
    public string Shown(string? language) => Has(language) ? Lenient(language) : "en";

    public string Body(string? language) => Shown(language) switch
    {
        "fr" => BodyFr!,
        "es" => BodyEs!,
        _ => BodyEn ?? string.Empty
    };

    public string? Summary(string? language) => Shown(language) switch
    {
        "fr" => SummaryFr,
        "es" => SummaryEs,
        _ => SummaryEn
    };

    // What a customer was shown, so an acceptance proves the exact text.
    public string Sha256(string? language) =>
        Convert.ToHexString(SHA256.HashData(Encoding.UTF8.GetBytes(Body(language)))).ToLowerInvariant();

    private void EnsureDraft()
    {
        if (!IsDraft)
        {
            throw new DomainException(OperationsCustomerTermsErrors.NotDraft);
        }
    }

    private static string Language(string? language) =>
        LanguageCode.TryCreate(language, out LanguageCode? code) && code!.Value is "en" or "fr" or "es" ? code.Value : throw new DomainException(OperationsCustomerTermsErrors.LanguageInvalid);

    private static string Lenient(string? language) =>
        LanguageCode.TryCreate(language, out LanguageCode? code) && code.Value is "en" or "fr" or "es" ? code.Value : "en";

    private static string Clean(string? body) => (body ?? string.Empty).Replace("\r\n", "\n", StringComparison.Ordinal).Replace('\0', ' ').Trim();

    private static string Label(string? version)
    {
        string text = version?.Trim() ?? string.Empty;

        if (text.Length is 0 or > OperationsCustomerTermsLimits.VersionMaxLength
            || text.Any(character => !(char.IsLetterOrDigit(character) || character is '.' or '-' or '_' or ' ')))
        {
            throw new DomainException(OperationsCustomerTermsErrors.VersionInvalid);
        }

        return text;
    }
}
