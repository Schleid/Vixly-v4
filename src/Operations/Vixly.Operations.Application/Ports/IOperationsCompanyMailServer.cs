using Vixly.Operations.Domain.Mail;
using Vixly.Shared.Kernel.Localization;

namespace Vixly.Operations.Application.Ports;

// =========================================================
// FILE: IOperationsCompanyMailServer.cs
//
// PURPOSE:
// Talks to the company's own mail server: a test email, a held email sent again (owner, 2026-12-03).
//
// RESPONSIBILITIES:
// - Send a test email; send a held email again
//
// IMPORTANT NOTES:
// - Each call answers null when the server took the email, else its reason in plain words (never the password)
// - A held email with no server (null) goes through Vixly's server: the company turned its own off
// =========================================================
public interface IOperationsCompanyMailServer
{
    Task<string?> TestAsync(OperationsCompanyMail settings, string toAddress, string toName, string companyName, LanguageCode language, CancellationToken cancellationToken);

    Task<string?> SendHeldAsync(OperationsCompanyMail? settings, OperationsHeldEmail held, CancellationToken cancellationToken);
}
