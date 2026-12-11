using Vixly.Operations.Application.Messaging;
using Vixly.Operations.Application.Ports;
using Vixly.Operations.Domain.Identity;
using Vixly.Operations.Domain.Mail;
using Vixly.Operations.Domain.Messaging;

namespace Vixly.Operations.Application.Mail;

// =========================================================
// FILE: OperationsMailProblemHandler.cs
//
// PURPOSE:
// Emails every administrator that the company's mail server is not working and its emails are held (owner, 2026-12-03).
//
// RESPONSIBILITIES:
// - Read the settings; nothing when the problem is over
// - Send each administrator (the Owner and the Administrator role) the reason, since when, how many emails wait, and the settings link
//
// IMPORTANT NOTES:
// - Through Vixly's server (the identity mailer), since the company's server is the one failing
// =========================================================
public sealed class OperationsMailProblemHandler : IOperationsOutboxHandler
{
    private readonly IOperationsCompanyMailRepository _mail;

    private readonly IOperationsUserRepository _users;

    private readonly IOperationsBrandRepository _brands;

    private readonly IOperationsIdentityMailer _mailer;

    private readonly IOperationsPortalLinks _links;

    public OperationsMailProblemHandler(IOperationsCompanyMailRepository mail, IOperationsUserRepository users, IOperationsBrandRepository brands, IOperationsIdentityMailer mailer,
        IOperationsPortalLinks links)
    {
        _mail = mail ?? throw new ArgumentNullException(nameof(mail));
        _users = users ?? throw new ArgumentNullException(nameof(users));
        _brands = brands ?? throw new ArgumentNullException(nameof(brands));
        _mailer = mailer ?? throw new ArgumentNullException(nameof(mailer));
        _links = links ?? throw new ArgumentNullException(nameof(links));
    }

    public string MessageType => OperationsMailProblemNotice.MessageType;

    public async Task HandleAsync(OperationsOutboxMessage message, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(message);
        OperationsMailProblemNotice notice = OperationsOutboxWriter.Read<OperationsMailProblemNotice>(message);

        if (await _mail.GetAsync(cancellationToken) is not { State: OperationsCompanyMailState.Problem } settings || string.IsNullOrWhiteSpace(notice.PortalSlug))
        {
            return;
        }

        string company = (await _brands.FindDisplayNameAsync(cancellationToken)) ?? string.Empty;
        int held = await _mail.CountHeldAsync(cancellationToken);
        string link = _links.Page(notice.PortalSlug, "/staff/settings/email");

        foreach (OperationsUser administrator in await _users.ListAdministratorsAsync(cancellationToken))
        {
            await _mailer.SendMailProblemAsync(new OperationsMailProblemMail(administrator.Email.Value, administrator.FullName, administrator.PreferredLanguage, company,
                settings.ProblemReason ?? "-", settings.StateUtc, held, link), cancellationToken);
        }
    }
}
