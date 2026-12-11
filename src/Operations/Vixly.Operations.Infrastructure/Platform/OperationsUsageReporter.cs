using Microsoft.Extensions.Logging;
using Vixly.Contracts.Platform.Internal.Entitlements;
using Vixly.Operations.Application.Platform;
using Vixly.Operations.Application.Ports;
using Vixly.Operations.Application.Usage;

namespace Vixly.Operations.Infrastructure.Platform;

// =========================================================
// FILE: OperationsUsageReporter.cs
//
// PURPOSE:
// Sends a company's monthly shipments to Platform (shipment cap, owner 2026-10-29), and its daily counts (usage counts, owner 2026-12-09).
//
// RESPONSIBILITIES:
// - Post the month, the count and whether the month is over
// - Post the daily counts and read Control's answer
//
// IMPORTANT NOTES:
// - False when Platform cannot be reached or refuses; the hourly job tries again
// =========================================================
public sealed class OperationsUsageReporter : IOperationsUsageReporter
{
    private readonly OperationsPlatformSender _sender;

    private readonly ILogger<OperationsUsageReporter> _logger;

    public OperationsUsageReporter(OperationsPlatformSender sender, ILogger<OperationsUsageReporter> logger)
    {
        _sender = sender ?? throw new ArgumentNullException(nameof(sender));
        _logger = logger ?? throw new ArgumentNullException(nameof(logger));
    }

    public async Task<bool> ReportShipmentsAsync(Guid tenantId, string month, int shipments, bool isFinal, CancellationToken cancellationToken)
    {
        try
        {
            (_, string? refused) = await _sender.SendAsync<object>(HttpMethod.Post, "internal/v1/tenant/usage/shipments", tenantId, null,
                new PlatformShipmentUsageBody(month, shipments, isFinal), cancellationToken);

            if (refused is not null)
            {
                _logger.LogWarning("Platform refused the shipment count of {Month}: {Code}.", month, refused);
            }

            return refused is null;
        }
        catch (OperationsPlatformUnavailableException exception)
        {
            _logger.LogWarning(exception, "The shipment count could not be sent to Platform; it is sent again next hour.");
            return false;
        }
    }

    public async Task<OperationsUsageCountsReceipt?> ReportCountsAsync(Guid tenantId, IReadOnlyList<OperationsUsageDayCounts> days, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(days);

        try
        {
            (PlatformUsageCountsReceipt? receipt, string? refused) = await _sender.SendAsync<PlatformUsageCountsReceipt>(HttpMethod.Post, "internal/v1/tenant/usage/counts", tenantId, null,
                new PlatformUsageCountsBody(days.Select(day => new PlatformUsageDayBody(day.Day, day.Staff, day.Invited, day.ActiveStaff30, day.Agents,
                    day.Customers, day.PortalCustomers, day.NewCustomers, day.Shipments, day.LastStaffSignInUtc)).ToList()), cancellationToken);

            if (refused is not null || receipt is null)
            {
                _logger.LogWarning("Platform refused the usage counts: {Code}.", refused ?? "no answer");
                return null;
            }

            return new OperationsUsageCountsReceipt(receipt.CountCustomers, receipt.Missing ?? Array.Empty<DateOnly>());
        }
        catch (OperationsPlatformUnavailableException exception)
        {
            _logger.LogWarning(exception, "The usage counts could not be sent to Platform; they are sent again next hour.");
            return null;
        }
    }
}
