using Microsoft.Extensions.Logging;
using Vixly.Contracts.Platform.Internal.Tenant;
using Vixly.Operations.Application.Platform;
using Vixly.Operations.Application.Ports;

namespace Vixly.Operations.Infrastructure.Platform;

// =========================================================
// FILE: OperationsDataExportAllowanceClient.cs
//
// PURPOSE:
// Asks Control whether the Owner may export the company’s data now (owner, 2026-11-27).
//
// RESPONSIBILITIES:
// - Call GET internal/v1/tenant/data-export/allowance for the company
//
// IMPORTANT NOTES:
// - Not answered or refused: the export is not started
// =========================================================
public sealed class OperationsDataExportAllowanceClient : IOperationsDataExportAllowance
{
    private readonly OperationsPlatformSender _sender;

    private readonly ILogger<OperationsDataExportAllowanceClient> _logger;

    public OperationsDataExportAllowanceClient(OperationsPlatformSender sender, ILogger<OperationsDataExportAllowanceClient> logger)
    {
        _sender = sender ?? throw new ArgumentNullException(nameof(sender));
        _logger = logger ?? throw new ArgumentNullException(nameof(logger));
    }

    public async Task<OperationsDataExportAllowance> CheckAsync(Guid tenantId, CancellationToken cancellationToken)
    {
        try
        {
            (PlatformDataExportAllowanceInfo? info, string? refused) = await _sender.SendAsync<PlatformDataExportAllowanceInfo>(HttpMethod.Get, "internal/v1/tenant/data-export/allowance", tenantId,
                null, null, cancellationToken);

            if (info is null || refused is not null)
            {
                _logger.LogWarning("Platform did not answer the data export allowance: {Code}.", refused);
                return OperationsDataExportAllowance.NotAnswered;
            }

            return new OperationsDataExportAllowance(info.Allowed, (info.Overdue ?? []).Select(item => new OperationsDataExportOverdue(item.CurrencyCode, item.Amount)).ToList(), false);
        }
        catch (OperationsPlatformUnavailableException exception)
        {
            _logger.LogWarning(exception, "The data export allowance could not be read from Platform.");
            return OperationsDataExportAllowance.NotAnswered;
        }
    }
}
