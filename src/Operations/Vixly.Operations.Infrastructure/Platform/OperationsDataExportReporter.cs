using Microsoft.Extensions.Logging;
using Vixly.Contracts.Platform.Internal.Tenant;
using Vixly.Operations.Application.Exports;
using Vixly.Operations.Application.Platform;
using Vixly.Operations.Application.Ports;

namespace Vixly.Operations.Infrastructure.Platform;

// =========================================================
// FILE: OperationsDataExportReporter.cs
//
// PURPOSE:
// Tells Control how the data export it asked for went (owner, 2026-11-26).
//
// RESPONSIBILITIES:
// - Post the result of one request: ready (to whom, until when) or failed (why)
//
// IMPORTANT NOTES:
// - False when Platform cannot be reached or refuses; the outbox tries again
// - Never sends the link or the data
// =========================================================
public sealed class OperationsDataExportReporter : IOperationsDataExportReporter
{
    private readonly OperationsPlatformSender _sender;

    private readonly ILogger<OperationsDataExportReporter> _logger;

    public OperationsDataExportReporter(OperationsPlatformSender sender, ILogger<OperationsDataExportReporter> logger)
    {
        _sender = sender ?? throw new ArgumentNullException(nameof(sender));
        _logger = logger ?? throw new ArgumentNullException(nameof(logger));
    }

    public async Task<bool> ReportAsync(Guid tenantId, OperationsDataExportReport report, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(report);

        try
        {
            (_, string? refused) = await _sender.SendAsync<object>(HttpMethod.Post, "internal/v1/tenant/data-exports/" + report.RequestId.ToString("D") + "/result", tenantId, null,
                new PlatformDataExportResultBody(report.Status, report.SentTo, report.ExpiresUtc, report.FailureCode), cancellationToken);

            if (refused is not null)
            {
                _logger.LogWarning("Platform refused the data export result {RequestId}: {Code}.", report.RequestId, refused);
            }

            return refused is null;
        }
        catch (OperationsPlatformUnavailableException exception)
        {
            _logger.LogWarning(exception, "The data export result could not be sent to Platform; it is sent again later.");
            return false;
        }
    }
}
