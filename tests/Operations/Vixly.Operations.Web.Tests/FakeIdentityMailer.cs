using Vixly.Operations.Application.Ports;

namespace Vixly.Operations.Web.Tests;

// =========================================================
// FILE: FakeIdentityMailer.cs
//
// PURPOSE:
// Keeps the staff emails the host would send.
//
// RESPONSIBILITIES:
// - Record each invitation
// - Refuse invitations while FailInvitations is set, as a mail server with a wrong password would (owner, 2026-11-05)
//
// IMPORTANT NOTES:
// - Tests only
// =========================================================
internal sealed class FakeIdentityMailer : IOperationsIdentityMailer
{
    public List<OperationsOwnerInvitationMail> Invitations { get; } = new();

    public List<OperationsPasswordResetMail> Resets { get; } = new();

    public List<OperationsDeviceBlockedMail> Blocked { get; } = new();

    public Task SendDeviceBlockedAsync(OperationsDeviceBlockedMail mail, CancellationToken cancellationToken)
    {
        Blocked.Add(mail);
        return Task.CompletedTask;
    }

    // Owner, 2026-12-03: the company's mail server is not working.
    public List<OperationsMailProblemMail> MailProblems { get; } = new();

    public Task SendMailProblemAsync(OperationsMailProblemMail mail, CancellationToken cancellationToken)
    {
        MailProblems.Add(mail);
        return Task.CompletedTask;
    }

    public List<OperationsTicketEscalatedMail> Escalated { get; } = new();

    public List<OperationsShipmentCapMail> ShipmentCaps { get; } = new();

    public List<OperationsDataExportMail> DataExports { get; } = new();

    public Task SendDataExportAsync(OperationsDataExportMail mail, CancellationToken cancellationToken)
    {
        DataExports.Add(mail);
        return Task.CompletedTask;
    }

    public Task SendShipmentCapAsync(OperationsShipmentCapMail mail, CancellationToken cancellationToken)
    {
        ShipmentCaps.Add(mail);
        return Task.CompletedTask;
    }

    public Task SendTicketEscalatedAsync(OperationsTicketEscalatedMail mail, CancellationToken cancellationToken)
    {
        Escalated.Add(mail);
        return Task.CompletedTask;
    }

    public Task SendPasswordResetAsync(OperationsPasswordResetMail mail, CancellationToken cancellationToken)
    {
        Resets.Add(mail);
        return Task.CompletedTask;
    }

    public bool FailInvitations { get; set; }

    public Task SendOwnerInvitationAsync(OperationsOwnerInvitationMail mail, CancellationToken cancellationToken)
    {
        if (FailInvitations)
        {
            throw new System.Net.Mail.SmtpException(System.Net.Mail.SmtpStatusCode.MailboxUnavailable, "authentication failed");
        }

        Invitations.Add(mail);
        return Task.CompletedTask;
    }
}
