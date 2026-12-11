using Vixly.Operations.Application.Ports;
using Vixly.Operations.Domain.Mail;
using Vixly.Shared.Kernel.Localization;

namespace Vixly.Operations.Web.Tests;

// =========================================================
// FILE: FakeCompanyMailServer.cs
//
// PURPOSE:
// Stands in for a company's own mail server and the domain lookup (owner, 2026-12-03).
//
// RESPONSIBILITIES:
// - Keep each test and each held email sent, with the server it went through (null: the default one)
// - Answer Failure for every email while it is set, as a server that refuses the sign-in would
//
// IMPORTANT NOTES:
// - Tests only
// =========================================================
internal sealed class FakeCompanyMailServer : IOperationsCompanyMailServer, IOperationsDomainRecords
{
    public string? Failure { get; set; }

    public List<(string To, string Server)> Tests { get; } = new();

    public List<(string To, string Subject, string? Server)> Sent { get; } = new();

    public Task<string?> TestAsync(OperationsCompanyMail settings, string toAddress, string toName, string companyName, LanguageCode language, CancellationToken cancellationToken)
    {
        if (Failure is null)
        {
            Tests.Add((toAddress, settings.Host));
        }

        return Task.FromResult(Failure);
    }

    public Task<string?> SendHeldAsync(OperationsCompanyMail? settings, OperationsHeldEmail held, CancellationToken cancellationToken)
    {
        if (Failure is not null && settings is not null)
        {
            return Task.FromResult<string?>(Failure);
        }

        Sent.Add((held.ToAddress, held.Subject, settings?.Host));
        return Task.FromResult<string?>(null);
    }

    public Task<OperationsDomainRecordsAnswer> ReadAsync(string domain, CancellationToken cancellationToken) =>
        Task.FromResult(new OperationsDomainRecordsAnswer(true, "v=spf1 include:mail.example -all", null));
}
