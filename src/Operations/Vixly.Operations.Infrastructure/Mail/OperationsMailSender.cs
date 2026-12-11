using System.Globalization;
using System.Net;
using System.Net.Mail;
using Microsoft.Extensions.Localization;
using Microsoft.Extensions.Options;
using Vixly.Operations.Domain.Branding;
using Vixly.Operations.Resources;
using Vixly.Shared.Kernel.Localization;
using Vixly.Shared.Localization;

namespace Vixly.Operations.Infrastructure.Mail;

// =========================================================
// FILE: OperationsMailSender.cs
//
// PURPOSE:
// Sends one email in the recipient language, under the company's name: the text, and the same text designed.
//
// RESPONSIBILITIES:
// - Compose under the recipient culture
// - Add the designed version: the company's name as the header, the main link as a button with the link to
//   copy, a footer naming the company (owner, 2026-10-25; Shared.Localization VixlyEmail)
// - With the company's published website look: its logo in the header and its main colour (OperationsMailBrandReader)
// - Deliver through SMTP, or to a pickup folder in development; with a file attached when given (Slice 11)
//
// IMPORTANT NOTES:
// - White label: these emails go to a company's customers and staff; they never show Vixly
// - The button words are the email's own "email.x.button" text, else "email.layout.button"
// - Never logs addresses or bodies (S-11)
// - A colour too light for white text falls back to the plain colours
// - Scoped: the company comes from the request's or the worker's tenant scope
// =========================================================
public sealed class OperationsMailSender
{
    private readonly IStringLocalizer<OperationsText> _text;

    private const string PlainHeader = "#0F172A";

    private const string PlainButton = "#2563EB";

    private readonly OperationsMailOptions _mail;

    private readonly OperationsMailBrandReader? _brands;

    private readonly Func<OperationsMailContact?>? _contact;

    private readonly OperationsCompanyMailStore? _company;

    // contact: a fixed answer instead of the brand reader (tests and tools only).
    // company: the company's own mail server (owner, 2026-12-03); without it every email goes through Vixly's server.
    public OperationsMailSender(IStringLocalizer<OperationsText> text, IOptions<OperationsMailOptions> mail, OperationsMailBrandReader? brands = null,
        Func<OperationsMailContact?>? contact = null, OperationsCompanyMailStore? company = null)
    {
        _contact = contact;
        _company = company;
        _text = text ?? throw new ArgumentNullException(nameof(text));
        _mail = mail?.Value ?? throw new ArgumentNullException(nameof(mail));
        _brands = brands;
    }

    // customerLink: a link of the email on the company's website, given for emails to its customers (owner, 2026-12-03, email check E-1):
    // replies go to the company's contact email, and the footer adds how to reach it and its privacy notice.
    // route: Company for the company's emails to its customers and its own staff's work emails, which use the company's own mail server
    // when it has one (and wait while it fails); Vixly for staff sign-in and the company's Vixly notices (owner, 2026-12-03).
    // keptFor: how long such an email is worth holding (a code or a link that expires sooner); kind names it in the held list.
    public async Task SendAsync(string toAddress, string toName, string fromName, LanguageCode language, Func<IStringLocalizer, (string Subject, string Body)> compose, CancellationToken cancellationToken,
        (string Name, string ContentType, byte[] Content)? attachment = null, string? customerLink = null, OperationsMailRoute route = OperationsMailRoute.Vixly,
        TimeSpan? keptFor = null, string? kind = null)
    {
        ArgumentException.ThrowIfNullOrWhiteSpace(toAddress);
        ArgumentNullException.ThrowIfNull(language);
        ArgumentNullException.ThrowIfNull(compose);

        // A reserved, never deliverable address (RFC 2606), such as the company's own account (owner, 2026-11-05, C-9): nothing is sent.
        if (toAddress.Trim().EndsWith(".invalid", StringComparison.OrdinalIgnoreCase))
        {
            return;
        }

        OperationsMailContact? contact = customerLink is null ? null : await ContactAsync(cancellationToken);
        CultureInfo previous = CultureInfo.CurrentUICulture;
        (string Subject, string Body, string? Button) content;
        VixlyEmailWords words;

        try
        {
            CultureInfo.CurrentUICulture = CultureInfo.GetCultureInfo(language.Value);
            content = VixlyEmail.Compose(_text, compose);
            words = new VixlyEmailWords(
                _text["email.layout.button"].Value,
                _text["email.layout.copy_link"].Value,
                Footer(fromName, contact, customerLink, language.Value));
        }
        finally
        {
            CultureInfo.CurrentUICulture = previous;
        }

        OperationsMailParts parts = new(kind ?? "email", toAddress.Trim(), toName, fromName, language.Value, content.Subject, content.Body, content.Button, words.Footer, contact?.Email,
            attachment);

        // The company's own server: used while on, and every email waits while it fails (no fallback, owner 2026-12-03).
        if (route == OperationsMailRoute.Company && _company is not null && await _company.FindAsync(cancellationToken) is { Sends: true } server)
        {
            TimeSpan kept = keptFor ?? Vixly.Operations.Domain.Mail.OperationsCompanyMailLimits.KeptAtMost;

            if (server.State == Vixly.Operations.Domain.Mail.OperationsCompanyMailState.Problem)
            {
                await _company.HoldAsync(server.TenantId, parts, kept, null, cancellationToken);
                return;
            }

            try
            {
                await DeliverAsync(parts, server, cancellationToken);
            }
            catch (Exception exception) when (OperationsCompanyMailStore.IsServerFailure(exception))
            {
                await _company.HoldAsync(server.TenantId, parts, kept, OperationsCompanyMailStore.Reason(exception), cancellationToken);
            }

            return;
        }

        await DeliverAsync(parts, null, cancellationToken);
    }

    // One email, composed, through the company's server (given) or Vixly's (null).
    public async Task DeliverAsync(OperationsMailParts parts, Vixly.Operations.Domain.Mail.OperationsCompanyMail? server, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(parts);
        string senderName = server is { FromName.Length: > 0 } ? server.FromName : parts.FromName;

        using MailMessage message = new()
        {
            From = new MailAddress(server?.FromAddress ?? _mail.FromAddress, senderName)
        };
        message.To.Add(new MailAddress(parts.ToAddress, parts.ToName));

        if ((server?.ReplyTo ?? parts.ReplyTo) is { } replyTo && MailAddress.TryCreate(replyTo, senderName, out MailAddress? reply))
        {
            message.ReplyToList.Add(reply);
        }

        CultureInfo previous = CultureInfo.CurrentUICulture;
        VixlyEmailWords words;

        try
        {
            CultureInfo.CurrentUICulture = CultureInfo.GetCultureInfo(parts.Language);
            words = new VixlyEmailWords(_text["email.layout.button"].Value, _text["email.layout.copy_link"].Value, parts.Footer);
        }
        finally
        {
            CultureInfo.CurrentUICulture = previous;
        }

        VixlyEmail.Fill(message, parts.Subject, parts.Body, await BrandAsync(parts.FromName, cancellationToken), words, parts.Language, parts.Button);

        // Slice 11: a scheduled report's file.
        if (parts.Attachment is { } file)
        {
            message.Attachments.Add(new Attachment(new MemoryStream(file.Content), file.Name, file.ContentType));
        }

        using SmtpClient client = server is null || _company is null ? CreateClient() : _company.CreateClient(server, _mail.PickupDirectory);
        await client.SendMailAsync(message, cancellationToken);
    }

    // The footer lines: who sent it; for a customer, how to reach the company and its privacy notice when one is in effect.
    private string[] Footer(string fromName, OperationsMailContact? contact, string? customerLink, string language)
    {
        List<string> lines = new() { VixlyText.Format(_text, "email.layout.footer", "company", fromName) };
        string reach = string.Join(" · ", new[] { contact?.Email, contact?.Phone }.Where(value => !string.IsNullOrWhiteSpace(value)));

        if (reach.Length > 0)
        {
            lines.Add(VixlyText.Format(_text, "email.layout.footer_contact", "contact", reach));
        }

        if (contact is { PrivacyPublished: true } && Origin(customerLink) is { } origin)
        {
            lines.Add(VixlyText.Format(_text, "email.layout.footer_privacy", "link", origin + "/" + language + "/privacy"));
        }

        return lines.ToArray();
    }

    // The company's website (scheme and host) from a link of the email; none for anything else.
    public static string? Origin(string? link) =>
        Uri.TryCreate(link, UriKind.Absolute, out Uri? uri) && (uri.Scheme == Uri.UriSchemeHttps || uri.Scheme == Uri.UriSchemeHttp) ? uri.GetLeftPart(UriPartial.Authority) : null;

    private async Task<OperationsMailContact?> ContactAsync(CancellationToken cancellationToken)
    {
        if (_contact is not null)
        {
            return _contact();
        }

        if (_brands is null)
        {
            return null;
        }

        try
        {
            return await _brands.ReadContactAsync(DateTimeOffset.UtcNow, cancellationToken);
        }
        catch (Exception exception) when (exception is not OperationCanceledException)
        {
            return null;
        }
    }

    // The company's look when it has one; any trouble reading it keeps the plain header.
    private async Task<VixlyEmailBrand> BrandAsync(string fromName, CancellationToken cancellationToken)
    {
        (string? Colour, VixlyEmailLogo? Logo)? look = null;
        if (_brands is not null)
        {
            try
            {
                look = await _brands.ReadAsync(cancellationToken);
            }
            catch (Exception exception) when (exception is not OperationCanceledException)
            {
                look = null;
            }
        }

        string colour = Readable(look?.Colour) ?? PlainHeader;
        return new VixlyEmailBrand(fromName, colour, Readable(look?.Colour) ?? PlainButton, null, look?.Logo);
    }

    // White text must stay readable on the colour (WCAG AA, 4.5:1).
    public static string? Readable(string? colour)
    {
        try
        {
            return colour is null ? null : OperationsColour.Contrast(colour, OperationsColour.White) >= 4.5 ? OperationsColour.Normalize(colour) : null;
        }
        catch (Vixly.Shared.Kernel.Domain.DomainException)
        {
            return null;
        }
    }

    private SmtpClient CreateClient()
    {
        if (!string.IsNullOrWhiteSpace(_mail.PickupDirectory))
        {
            Directory.CreateDirectory(_mail.PickupDirectory);
            return new SmtpClient
            {
                DeliveryMethod = SmtpDeliveryMethod.SpecifiedPickupDirectory,
                PickupDirectoryLocation = Path.GetFullPath(_mail.PickupDirectory),
                DeliveryFormat = SmtpDeliveryFormat.International
            };
        }

        SmtpClient client = new(_mail.SmtpHost, _mail.SmtpPort) { EnableSsl = _mail.UseSsl, DeliveryFormat = SmtpDeliveryFormat.International };

        if (!string.IsNullOrEmpty(_mail.UserName))
        {
            client.Credentials = new NetworkCredential(_mail.UserName, _mail.Password);
        }

        return client;
    }
}
