using Microsoft.EntityFrameworkCore;
using Vixly.Operations.Application.Ports;
using Vixly.Operations.Domain.EmployeeDiscounts;

namespace Vixly.Operations.Infrastructure.Persistence.Repositories;

// =========================================================
// FILE: OperationsEmployeeDiscountRepository.cs
//
// PURPOSE:
// Employee discount levels and each employee's discount (owner, 2026-11-05, E-2 to E-4).
//
// RESPONSIBILITIES:
// - Implement IOperationsEmployeeDiscountRepository with EF Core
//
// IMPORTANT NOTES:
// - Scoped to the tenant by the context's filters
// =========================================================
internal sealed class OperationsEmployeeDiscountRepository : IOperationsEmployeeDiscountRepository
{
    private readonly OperationsDbContext _context;

    public OperationsEmployeeDiscountRepository(OperationsDbContext context)
    {
        _context = context ?? throw new ArgumentNullException(nameof(context));
    }

    public void Add(OperationsEmployeeDiscountLevel level) => _context.EmployeeDiscountLevels.Add(level ?? throw new ArgumentNullException(nameof(level)));

    public void Add(OperationsEmployeeDiscount discount) => _context.EmployeeDiscounts.Add(discount ?? throw new ArgumentNullException(nameof(discount)));

    public void Remove(OperationsEmployeeDiscount discount) => _context.EmployeeDiscounts.Remove(discount ?? throw new ArgumentNullException(nameof(discount)));

    public async Task<IReadOnlyList<OperationsEmployeeDiscountLevel>> ListLevelsAsync(CancellationToken cancellationToken) =>
        await _context.EmployeeDiscountLevels.OrderBy(level => level.IsRetired).ThenBy(level => level.Percent).Take(OperationsEmployeeDiscountLimits.MaxLevels * 5).ToListAsync(cancellationToken);

    public Task<OperationsEmployeeDiscountLevel?> GetLevelAsync(Guid levelId, CancellationToken cancellationToken) =>
        _context.EmployeeDiscountLevels.FirstOrDefaultAsync(level => level.Id == levelId, cancellationToken);

    public Task<OperationsEmployeeDiscount?> FindByUserAsync(Guid userId, CancellationToken cancellationToken) =>
        _context.EmployeeDiscounts.FirstOrDefaultAsync(item => item.UserId == userId, cancellationToken);

    public Task<OperationsEmployeeDiscount?> FindByCustomerAsync(Guid customerId, CancellationToken cancellationToken) =>
        _context.EmployeeDiscounts.FirstOrDefaultAsync(item => item.CustomerId == customerId, cancellationToken);

    public async Task<IReadOnlyList<OperationsEmployeeDiscount>> ListAsync(CancellationToken cancellationToken) =>
        await _context.EmployeeDiscounts.AsNoTracking().Take(5000).ToListAsync(cancellationToken);
}
