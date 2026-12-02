using Vixly.Operations.Application.Ports;
using Vixly.Operations.Domain.Collections;

namespace Vixly.Operations.Application.Tests.Fakes;

// =========================================================
// FILE: FakeCollectionAreas.cs
//
// PURPOSE:
// An in-memory store of pickup areas (door pickup, 2026-12-01) for use case tests.
//
// RESPONSIBILITIES:
// - Keep, list and find the areas added
//
// IMPORTANT NOTES:
// - No company filter: one company per test
// =========================================================
internal sealed class FakeCollectionAreas : IOperationsCollectionAreaRepository
{
    public List<OperationsCollectionArea> Areas { get; } = new();

    public void Add(OperationsCollectionArea area) => Areas.Add(area);

    public Task<IReadOnlyList<OperationsCollectionArea>> ListAsync(CancellationToken cancellationToken) =>
        Task.FromResult<IReadOnlyList<OperationsCollectionArea>>(Areas.OrderBy(area => area.Name, StringComparer.Ordinal).ToList());

    public Task<OperationsCollectionArea?> GetAsync(Guid areaId, CancellationToken cancellationToken) => Task.FromResult(Areas.FirstOrDefault(area => area.Id == areaId));

    public Task<bool> AnyActiveAsync(CancellationToken cancellationToken) => Task.FromResult(Areas.Any(area => area.IsActive));
}
