using System.Collections.Concurrent;
using Vixly.Operations.Application.Ports;

namespace Vixly.Operations.Web.Tests;

// =========================================================
// FILE: FakeDataExportAllowance.cs
//
// PURPOSE:
// Control’s answer on the Owner’s export, set by a test (owner, 2026-11-27).
//
// RESPONSIBILITIES:
// - Answer allowed unless a test says otherwise for a company
//
// IMPORTANT NOTES:
// - Test double; no network
// =========================================================
internal sealed class FakeDataExportAllowance : IOperationsDataExportAllowance
{
    public ConcurrentDictionary<Guid, OperationsDataExportAllowance> Answers { get; } = new();

    public Task<OperationsDataExportAllowance> CheckAsync(Guid tenantId, CancellationToken cancellationToken) =>
        Task.FromResult(Answers.TryGetValue(tenantId, out OperationsDataExportAllowance? answer) ? answer : OperationsDataExportAllowance.Yes);
}
