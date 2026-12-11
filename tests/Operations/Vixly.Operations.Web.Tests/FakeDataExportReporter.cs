using Vixly.Operations.Application.Exports;
using Vixly.Operations.Application.Ports;

namespace Vixly.Operations.Web.Tests;

// =========================================================
// FILE: FakeDataExportReporter.cs
//
// PURPOSE:
// Stands in for the report to Control about a data export (owner, 2026-11-26).
//
// RESPONSIBILITIES:
// - Keep each report for the test to check
//
// IMPORTANT NOTES:
// - Answers yes unless told Platform is down
// =========================================================
internal sealed class FakeDataExportReporter : IOperationsDataExportReporter
{
    public List<(Guid TenantId, OperationsDataExportReport Report)> Reports { get; } = new();

    public bool Down { get; set; }

    public Task<bool> ReportAsync(Guid tenantId, OperationsDataExportReport report, CancellationToken cancellationToken)
    {
        if (Down)
        {
            return Task.FromResult(false);
        }

        Reports.Add((tenantId, report));
        return Task.FromResult(true);
    }
}
