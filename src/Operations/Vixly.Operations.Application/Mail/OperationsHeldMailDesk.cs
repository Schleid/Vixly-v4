using Vixly.Operations.Application.Messaging;
using Vixly.Operations.Application.Ports;
using Vixly.Operations.Domain.Mail;

namespace Vixly.Operations.Application.Mail;

// =========================================================
// FILE: OperationsHeldMailDesk.cs
//
// PURPOSE:
// Sends again the emails held for the company's mail server, and tells the administrators while it fails (owner, 2026-12-03).
//
// RESPONSIBILITIES:
// - Drop the held emails whose time is over
// - Server in use: try the oldest held email; when it goes, the rest follow in order and the problem ends; when it fails, try again in 15 minutes
// - Server failing with nothing held: a test email to the company's own address tells whether it works again
// - Server no longer used (turned off or being changed): the held emails go through Vixly's server
// - Alert the administrators when the problem starts, then once a day while it lasts
//
// IMPORTANT NOTES:
// - Runs in the company's scope (the worker enters it); one save per round
// =========================================================
public sealed class OperationsHeldMailDesk
{
    public const int Batch = 50;

    private readonly IOperationsCompanyMailRepository _mail;

    private readonly IOperationsCompanyMailServer _server;

    private readonly IOperationsBrandRepository _brands;

    private readonly OperationsOutboxWriter _outbox;

    private readonly IOperationsUnitOfWork _unitOfWork;

    public OperationsHeldMailDesk(IOperationsCompanyMailRepository mail, IOperationsCompanyMailServer server, IOperationsBrandRepository brands, OperationsOutboxWriter outbox,
        IOperationsUnitOfWork unitOfWork)
    {
        _mail = mail ?? throw new ArgumentNullException(nameof(mail));
        _server = server ?? throw new ArgumentNullException(nameof(server));
        _brands = brands ?? throw new ArgumentNullException(nameof(brands));
        _outbox = outbox ?? throw new ArgumentNullException(nameof(outbox));
        _unitOfWork = unitOfWork ?? throw new ArgumentNullException(nameof(unitOfWork));
    }

    // One round for the company in scope; how many held emails went out.
    public async Task<int> RunAsync(Guid tenantId, string portalSlug, DateTimeOffset utcNow, CancellationToken cancellationToken)
    {
        OperationsCompanyMail? settings = await _mail.GetAsync(cancellationToken);
        IReadOnlyList<OperationsHeldEmail> held = await _mail.ListHeldAsync(Batch, cancellationToken);
        List<OperationsHeldEmail> waiting = new();

        foreach (OperationsHeldEmail email in held)
        {
            if (email.Expired(utcNow))
            {
                email.Drop(utcNow);
            }
            else
            {
                waiting.Add(email);
            }
        }

        int sent = 0;
        bool sends = settings is { Sends: true };
        bool due = settings is not { State: OperationsCompanyMailState.Problem, NextTryUtc: { } next } || next <= utcNow;

        if (sends && due)
        {
            string? failure = null;

            if (waiting.Count == 0 && settings!.State == OperationsCompanyMailState.Problem)
            {
                string company = (await _brands.FindDisplayNameAsync(cancellationToken)) ?? string.Empty;
                failure = await _server.TestAsync(settings, settings.FromAddress, company, company, Vixly.Shared.Kernel.Localization.LanguageCode.Default, cancellationToken);
            }

            foreach (OperationsHeldEmail email in waiting)
            {
                failure = await _server.SendHeldAsync(settings, email, cancellationToken);

                if (failure is not null)
                {
                    break;
                }

                email.Sent(utcNow);
                sent++;
            }

            if (failure is null)
            {
                settings!.Recovered(utcNow);
            }
            else
            {
                settings!.Failed(failure, utcNow);
            }
        }
        else if (!sends)
        {
            // The company no longer uses its own server: what waited goes through Vixly's server.
            foreach (OperationsHeldEmail email in waiting)
            {
                if (await _server.SendHeldAsync(null, email, cancellationToken) is not null)
                {
                    break;
                }

                email.Sent(utcNow);
                sent++;
            }
        }

        if (settings is not null && settings.AlertDue(utcNow) && !string.IsNullOrWhiteSpace(portalSlug))
        {
            _outbox.Write(OperationsMailProblemNotice.MessageType, tenantId, settings.Id, new OperationsMailProblemNotice(portalSlug));
            settings.Alerted(utcNow);
        }

        await _unitOfWork.SaveChangesAsync(cancellationToken);
        return sent;
    }
}
