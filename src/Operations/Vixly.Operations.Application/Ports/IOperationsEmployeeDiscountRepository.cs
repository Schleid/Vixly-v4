using Vixly.Operations.Domain.EmployeeDiscounts;

namespace Vixly.Operations.Application.Ports;

// =========================================================
// FILE: IOperationsEmployeeDiscountRepository.cs
//
// PURPOSE:
// Employee discount levels and each employee's discount (owner, 2026-11-05, E-2 to E-4).
//
// RESPONSIBILITIES:
// - Read and add levels and discounts
//
// IMPORTANT NOTES:
// - Tracked unless said; the caller saves through the unit of work
// =========================================================
public interface IOperationsEmployeeDiscountRepository
{
    void Add(OperationsEmployeeDiscountLevel level);

    void Add(OperationsEmployeeDiscount discount);

    void Remove(OperationsEmployeeDiscount discount);

    Task<IReadOnlyList<OperationsEmployeeDiscountLevel>> ListLevelsAsync(CancellationToken cancellationToken);

    Task<OperationsEmployeeDiscountLevel?> GetLevelAsync(Guid levelId, CancellationToken cancellationToken);

    Task<OperationsEmployeeDiscount?> FindByUserAsync(Guid userId, CancellationToken cancellationToken);

    Task<OperationsEmployeeDiscount?> FindByCustomerAsync(Guid customerId, CancellationToken cancellationToken);

    // Read only.
    Task<IReadOnlyList<OperationsEmployeeDiscount>> ListAsync(CancellationToken cancellationToken);
}
