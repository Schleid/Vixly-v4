using Vixly.Operations.Application.Messaging;
using Vixly.Operations.Application.Ports;
using Vixly.Operations.Domain.Common;
using Vixly.Operations.Domain.Messaging;
using Vixly.Shared.Kernel.Domain;

namespace Vixly.Operations.Application.Deletions;

// =========================================================
// FILE: OperationsDataDeletionReportHandler.cs
//
// PURPOSE:
// Sends Control the report that a company’s data is deleted (owner, 2026-11-27).
//
// RESPONSIBILITIES:
// - Post the report
//
// IMPORTANT NOTES:
// - Throws when Control does not take it, so the outbox retries
// =========================================================
public sealed class OperationsDataDeletionReportHandler : IOperationsOutboxHandler
{
    private readonly IOperationsDataDeletionReporter _reporter;

    public OperationsDataDeletionReportHandler(IOperationsDataDeletionReporter reporter)
    {
        _reporter = reporter ?? throw new ArgumentNullException(nameof(reporter));
    }

    public string MessageType => OperationsDataDeletionMessages.Report;

    public async Task HandleAsync(OperationsOutboxMessage message, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(message);
        Guid tenantId = message.TenantId ?? throw new DomainException(OperationsCommonErrors.TenantRequired);

        if (!await _reporter.ReportAsync(tenantId, OperationsOutboxWriter.Read<OperationsDataDeletionReport>(message), cancellationToken))
        {
            throw new DomainException(OperationsCommonErrors.PlatformUnavailable);
        }
    }
}
