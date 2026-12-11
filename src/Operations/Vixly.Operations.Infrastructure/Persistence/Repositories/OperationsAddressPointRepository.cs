using Microsoft.EntityFrameworkCore;
using Vixly.Operations.Application.Ports;
using Vixly.Operations.Domain.Locations;

namespace Vixly.Operations.Infrastructure.Persistence.Repositories;

// =========================================================
// FILE: OperationsAddressPointRepository.cs
//
// PURPOSE:
// Where the company's addresses are on the map (driver and customer apps design 2026-12-10).
//
// RESPONSIBILITIES:
// - Implement IOperationsAddressPointRepository with EF Core
//
// IMPORTANT NOTES:
// - Tenant scoping comes from the context's query filters
// - Tracked, so a place looked up again is saved with the caller's change
// =========================================================
internal sealed class OperationsAddressPointRepository : IOperationsAddressPointRepository
{
    private readonly OperationsDbContext _context;

    public OperationsAddressPointRepository(OperationsDbContext context)
    {
        _context = context ?? throw new ArgumentNullException(nameof(context));
    }

    public async Task<IReadOnlyList<OperationsAddressPoint>> ListAsync(IReadOnlyCollection<string> addressKeys, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(addressKeys);

        if (addressKeys.Count == 0)
        {
            return Array.Empty<OperationsAddressPoint>();
        }

        List<string> keys = addressKeys.Distinct().ToList();
        return await _context.AddressPoints.Where(item => keys.Contains(item.AddressKey)).ToListAsync(cancellationToken);
    }

    public void Add(OperationsAddressPoint point) => _context.AddressPoints.Add(point ?? throw new ArgumentNullException(nameof(point)));
}
