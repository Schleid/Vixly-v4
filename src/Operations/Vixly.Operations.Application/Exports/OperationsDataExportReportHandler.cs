using Vixly.Operations.Application.Messaging;
using Vixly.Operations.Application.Ports;
using Vixly.Operations.Domain.Common;
using Vixly.Operations.Domain.Messaging;
using Vixly.Shared.Kernel.Domain;

namespace Vixly.Operations.Application.Exports;

// =========================================================
// FILE: OperationsDataExportReportHandler.cs
//
// PURPOSE:
// Tells Control how the data export it asked for went (owner, 2026-11-26).
//
// RESPONSIBILITIES:
// - Send the report to Platform; fail the message when Platform cannot take it, so the outbox tries again
//
// IMPORTANT NOTES:
// - Runs in the company’s scope, from the outbox
// =========================================================
public sealed class OperationsDataExportReportHandler : IOperationsOutboxHandler
{
    private readonly IOperationsDataExportReporter _reporter;

    public OperationsDataExportReportHandler(IOperationsDataExportReporter reporter)
    {
        _reporter = reporter ?? throw new ArgumentNullException(nameof(reporter));
    }

    public string MessageType => OperationsDataExportMessages.Report;

    public async Task HandleAsync(OperationsOutboxMessage message, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(message);
        Guid tenantId = message.TenantId ?? throw new DomainException(OperationsCommonErrors.TenantRequired);

        if (!await _reporter.ReportAsync(tenantId, OperationsOutboxWriter.Read<OperationsDataExportReport>(message), cancellationToken))
        {
            throw new DomainException(OperationsCommonErrors.PlatformUnavailable);
        }
    }
}
