using Vixly.Operations.Application.Deletions;
using Vixly.Operations.Application.Ports;

namespace Vixly.Operations.Web.Tests;

// =========================================================
// FILE: FakeDataDeletionReporter.cs
//
// PURPOSE:
// Control’s side of the deletion report, in memory (owner, 2026-11-27).
//
// RESPONSIBILITIES:
// - Record each report
//
// IMPORTANT NOTES:
// - Test double
// =========================================================
internal sealed class FakeDataDeletionReporter : IOperationsDataDeletionReporter
{
    public List<(Guid TenantId, OperationsDataDeletionReport Report)> Reports { get; } = new();

    public Task<bool> ReportAsync(Guid tenantId, OperationsDataDeletionReport report, CancellationToken cancellationToken)
    {
        Reports.Add((tenantId, report));
        return Task.FromResult(true);
    }
}
