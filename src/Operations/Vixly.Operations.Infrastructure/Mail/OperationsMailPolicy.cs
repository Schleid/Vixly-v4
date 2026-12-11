using System.Net.Mail;
using Microsoft.Extensions.Options;
using Vixly.Operations.Application.Ports;

namespace Vixly.Operations.Infrastructure.Mail;

// =========================================================
// FILE: OperationsMailPolicy.cs
//
// PURPOSE:
// The sender domains a company may not use for its own mail server (owner, 2026-12-03).
//
// RESPONSIBILITIES:
// - Read the refused domains from the settings and add the default sender's
//
// IMPORTANT NOTES:
// - From the settings (OperationsMail:RefusedSenderDomains, comma-separated) and the domain of Vixly's own sender
// =========================================================
public sealed class OperationsMailPolicy : IOperationsMailPolicy
{
    public OperationsMailPolicy(IOptions<OperationsMailOptions> options)
    {
        OperationsMailOptions mail = options?.Value ?? throw new ArgumentNullException(nameof(options));
        List<string> domains = (mail.RefusedSenderDomains ?? string.Empty).Split(new[] { ',', ';', ' ' }, StringSplitOptions.RemoveEmptyEntries)
            .Select(domain => domain.Trim().ToLowerInvariant()).ToList();

        if (MailAddress.TryCreate(mail.FromAddress, out MailAddress? own))
        {
            domains.Add(own.Host.ToLowerInvariant());
        }

        RefusedSenderDomains = domains.Distinct(StringComparer.Ordinal).ToArray();
    }

    public IReadOnlyCollection<string> RefusedSenderDomains { get; }
}
