using Microsoft.Extensions.Logging;
using Vixly.Contracts.Platform.Internal.Tenant;
using Vixly.Operations.Application.Deletions;
using Vixly.Operations.Application.Platform;
using Vixly.Operations.Application.Ports;

namespace Vixly.Operations.Infrastructure.Platform;

// =========================================================
// FILE: OperationsDataDeletionReporter.cs
//
// PURPOSE:
// Tells Control that a closed company’s data is deleted (owner, 2026-11-27).
//
// RESPONSIBILITIES:
// - POST internal/v1/tenant/data-deletions/{{id}}/result
//
// IMPORTANT NOTES:
// - Not taken: false, and the outbox retries
// =========================================================
public sealed class OperationsDataDeletionReporter : IOperationsDataDeletionReporter
{
    private readonly OperationsPlatformSender _sender;

    private readonly ILogger<OperationsDataDeletionReporter> _logger;

    public OperationsDataDeletionReporter(OperationsPlatformSender sender, ILogger<OperationsDataDeletionReporter> logger)
    {
        _sender = sender ?? throw new ArgumentNullException(nameof(sender));
        _logger = logger ?? throw new ArgumentNullException(nameof(logger));
    }

    public async Task<bool> ReportAsync(Guid tenantId, OperationsDataDeletionReport report, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(report);

        try
        {
            (_, string? refused) = await _sender.SendAsync<object>(HttpMethod.Post, "internal/v1/tenant/data-deletions/" + report.RequestId.ToString("D") + "/result", tenantId, null,
                new PlatformDataDeletionResultBody(report.Rows, report.Files), cancellationToken);

            if (refused is not null)
            {
                _logger.LogWarning("Platform refused the data deletion result {RequestId}: {Code}.", report.RequestId, refused);
            }

            return refused is null;
        }
        catch (OperationsPlatformUnavailableException exception)
        {
            _logger.LogWarning(exception, "The data deletion result could not be sent to Platform; it is sent again later.");
            return false;
        }
    }
}
