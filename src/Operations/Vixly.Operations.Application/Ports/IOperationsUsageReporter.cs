using Vixly.Operations.Application.Usage;

namespace Vixly.Operations.Application.Ports;

// =========================================================
// FILE: IOperationsUsageReporter.cs
//
// PURPOSE:
// Sends a company's shipments of one month to Platform (shipment cap, owner 2026-10-29), and its daily counts (usage counts, owner 2026-12-09).
//
// RESPONSIBILITIES:
// - Report the month ("2026-10"), the count and whether the month is over
// - Report one or more days of counts and return Control's answer
//
// IMPORTANT NOTES:
// - Implemented in Infrastructure; false (or no answer) when Platform cannot be reached or refuses (the next hour tries again)
// =========================================================
public interface IOperationsUsageReporter
{
    Task<bool> ReportShipmentsAsync(Guid tenantId, string month, int shipments, bool isFinal, CancellationToken cancellationToken);

    Task<OperationsUsageCountsReceipt?> ReportCountsAsync(Guid tenantId, IReadOnlyList<OperationsUsageDayCounts> days, CancellationToken cancellationToken);
}
