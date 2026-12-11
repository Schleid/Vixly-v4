using Microsoft.Extensions.Localization;
using Microsoft.Extensions.Logging;
using Vixly.Operations.Application.Ports;
using Vixly.Operations.Domain.Mail;
using Vixly.Operations.Resources;
using Vixly.Shared.Kernel.Localization;
using Vixly.Shared.Localization;

namespace Vixly.Operations.Infrastructure.Mail;

// =========================================================
// FILE: OperationsCompanyMailServer.cs
//
// PURPOSE:
// A test email through the company's own server, and a held email sent again (owner, 2026-12-03).
//
// RESPONSIBILITIES:
// - Test: a short email in the person's language, from the company's address, through its server
// - Held: the email as it was written, through the company's server, or Vixly's when the company no longer uses its own
// - Answer null when it went, else the reason
//
// IMPORTANT NOTES:
// - A refused recipient is reported too (the held email is tried again later, then dropped when its time is over)
// =========================================================
public sealed class OperationsCompanyMailServer : IOperationsCompanyMailServer
{
    private readonly OperationsMailSender _sender;

    private readonly IStringLocalizer<OperationsText> _text;

    private readonly ILogger<OperationsCompanyMailServer> _logger;

    public OperationsCompanyMailServer(OperationsMailSender sender, IStringLocalizer<OperationsText> text, ILogger<OperationsCompanyMailServer> logger)
    {
        _sender = sender ?? throw new ArgumentNullException(nameof(sender));
        _text = text ?? throw new ArgumentNullException(nameof(text));
        _logger = logger ?? throw new ArgumentNullException(nameof(logger));
    }

    public async Task<string?> TestAsync(OperationsCompanyMail settings, string toAddress, string toName, string companyName, LanguageCode language, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(settings);
        ArgumentNullException.ThrowIfNull(language);
        System.Globalization.CultureInfo previous = System.Globalization.CultureInfo.CurrentUICulture;
        string subject;
        string body;
        string footer;

        try
        {
            System.Globalization.CultureInfo.CurrentUICulture = System.Globalization.CultureInfo.GetCultureInfo(language.Value);
            Dictionary<string, object> values = new(StringComparer.Ordinal) { ["name"] = toName, ["company"] = companyName, ["address"] = settings.FromAddress, ["server"] = settings.Host };
            subject = VixlyText.Format(_text, "email.company_mail_test.subject", values);
            body = VixlyText.Format(_text, "email.company_mail_test.body", values);
            footer = VixlyText.Format(_text, "email.layout.footer", "company", companyName);
        }
        finally
        {
            System.Globalization.CultureInfo.CurrentUICulture = previous;
        }

        return await TryAsync(new OperationsMailParts("company_mail_test", toAddress, toName, companyName, language.Value, subject, body, null, new[] { footer }, settings.ReplyTo, null),
            settings, cancellationToken);
    }

    public Task<string?> SendHeldAsync(OperationsCompanyMail? settings, OperationsHeldEmail held, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(held);
        (string Name, string ContentType, byte[] Content)? attachment = held.AttachmentContent is { } content && held.AttachmentName is { } name
            ? (name, held.AttachmentType ?? "application/octet-stream", content) : null;
        return TryAsync(new OperationsMailParts(held.Kind, held.ToAddress, held.ToName, held.FromName, held.Language, held.Subject, held.Body, held.Button, held.FooterLines, held.ReplyTo,
            attachment), settings, cancellationToken);
    }

    private async Task<string?> TryAsync(OperationsMailParts parts, OperationsCompanyMail? settings, CancellationToken cancellationToken)
    {
        try
        {
            await _sender.DeliverAsync(parts, settings, cancellationToken);
            return null;
        }
        catch (Exception exception) when (exception is not OperationCanceledException)
        {
            _logger.LogWarning("An email through the company's mail server failed: {Reason}", OperationsCompanyMailStore.Reason(exception));
            return OperationsCompanyMailStore.Reason(exception);
        }
    }
}
