using Vixly.Operations.Domain.Common;
using Vixly.Shared.Kernel.Domain;

namespace Vixly.Operations.Domain.Mail;

// =========================================================
// FILE: OperationsHeldEmail.cs
//
// PURPOSE:
// An email the company's mail server could not take, kept to be sent once it works again (owner, 2026-12-03).
//
// RESPONSIBILITIES:
// - Hold the email as written: recipient, sender name, language, subject, text, button words, footer lines, reply address and file
// - Sent once, or dropped when its time is over (a code, a link that expires, or at most 7 days)
//
// IMPORTANT NOTES:
// - Bound to its tenant by OperationsEntity; deleted with the company's data
// - The company's look (logo and colour) is read again when it is sent
// =========================================================
public sealed class OperationsHeldEmail : OperationsEntity
{
    private OperationsHeldEmail()
    {
        Kind = string.Empty;
        ToAddress = string.Empty;
        ToName = string.Empty;
        FromName = string.Empty;
        Language = string.Empty;
        Subject = string.Empty;
        Body = string.Empty;
        Footer = string.Empty;
    }

    private OperationsHeldEmail(Guid tenantId, DateTimeOffset utcNow)
        : base(tenantId, utcNow)
    {
        Kind = string.Empty;
        ToAddress = string.Empty;
        ToName = string.Empty;
        FromName = string.Empty;
        Language = string.Empty;
        Subject = string.Empty;
        Body = string.Empty;
        Footer = string.Empty;
    }

    public string Kind { get; private set; }

    public string ToAddress { get; private set; }

    public string ToName { get; private set; }

    public string FromName { get; private set; }

    public string Language { get; private set; }

    public string Subject { get; private set; }

    public string Body { get; private set; }

    public string? Button { get; private set; }

    // One line per footer line.
    public string Footer { get; private set; }

    public string? ReplyTo { get; private set; }

    public string? AttachmentName { get; private set; }

    public string? AttachmentType { get; private set; }

    public byte[]? AttachmentContent { get; private set; }

    public DateTimeOffset ExpiresUtc { get; private set; }

    public OperationsHeldEmailStatus Status { get; private set; }

    public DateTimeOffset? DoneUtc { get; private set; }

    public static OperationsHeldEmail Hold(Guid tenantId, string kind, string toAddress, string toName, string fromName, string language, string subject, string body, string? button,
        IReadOnlyList<string> footer, string? replyTo, (string Name, string ContentType, byte[] Content)? attachment, TimeSpan keptFor, DateTimeOffset utcNow)
    {
        ArgumentNullException.ThrowIfNull(footer);
        ArgumentException.ThrowIfNullOrWhiteSpace(toAddress);
        TimeSpan kept = keptFor <= TimeSpan.Zero || keptFor > OperationsCompanyMailLimits.KeptAtMost ? OperationsCompanyMailLimits.KeptAtMost : keptFor;

        if (attachment is { } file && file.Content.Length > OperationsCompanyMailLimits.MaxAttachmentBytes)
        {
            throw new DomainException(OperationsCompanyMailErrors.ServerInvalid);
        }

        return new OperationsHeldEmail(tenantId, utcNow)
        {
            Kind = Cut(kind, OperationsCompanyMailLimits.KindMaxLength),
            ToAddress = toAddress.Trim(),
            ToName = toName ?? string.Empty,
            FromName = fromName ?? string.Empty,
            Language = language,
            Subject = Cut(subject, OperationsCompanyMailLimits.SubjectMaxLength),
            Body = body ?? string.Empty,
            Button = button,
            Footer = string.Join("\n", footer),
            ReplyTo = replyTo,
            AttachmentName = attachment?.Name,
            AttachmentType = attachment?.ContentType,
            AttachmentContent = attachment?.Content,
            ExpiresUtc = utcNow.Add(kept),
            Status = OperationsHeldEmailStatus.Held
        };
    }

    public IReadOnlyList<string> FooterLines => Footer.Split('\n', StringSplitOptions.RemoveEmptyEntries);

    public bool Expired(DateTimeOffset utcNow) => ExpiresUtc <= utcNow;

    public void Sent(DateTimeOffset utcNow)
    {
        Status = OperationsHeldEmailStatus.Sent;
        DoneUtc = utcNow;
        AttachmentContent = null;
        Body = string.Empty;
        MarkAsModified(utcNow);
    }

    // Too old to be useful: the recipient's address and the subject stay listed for the company; the text is removed.
    public void Drop(DateTimeOffset utcNow)
    {
        Status = OperationsHeldEmailStatus.Dropped;
        DoneUtc = utcNow;
        AttachmentContent = null;
        Body = string.Empty;
        MarkAsModified(utcNow);
    }

    private static string Cut(string? value, int max)
    {
        string text = value ?? string.Empty;
        return text.Length > max ? text[..max] : text;
    }
}
