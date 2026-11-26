using Vixly.Operations.Domain.Common;
using Vixly.Shared.Kernel.Domain;

namespace Vixly.Operations.Domain.EmployeeDiscounts;

// =========================================================
// FILE: OperationsEmployeeDiscount.cs
//
// PURPOSE:
// An employee's discount (owner, 2026-11-05, E-3, E-4, E-6): their level, the customer account of their own it applies to, and the month's use.
//
// RESPONSIBILITIES:
// - Take a month's discount within the level's cap, and say how much is left
// - Be changed to another level by an administrator other than the employee
//
// IMPORTANT NOTES:
// - One per employee and one per customer account; only that account, as sender, gets it
// - The month's use is kept here so two invoices at once clash on this row's version (E-6, risks)
// =========================================================
public sealed class OperationsEmployeeDiscount : OperationsEntity
{
    private OperationsEmployeeDiscount()
    {
    }

    private OperationsEmployeeDiscount(Guid tenantId, DateTimeOffset utcNow)
        : base(tenantId, utcNow)
    {
    }

    public Guid UserId { get; private set; }

    public Guid CustomerId { get; private set; }

    public Guid LevelId { get; private set; }

    public Guid GivenByUserId { get; private set; }

    // The month (year × 12 + month) the use below counts for, and the discount given in it so far.
    public int Month { get; private set; }

    public decimal MonthUsed { get; private set; }

    public static OperationsEmployeeDiscount Give(Guid tenantId, Guid userId, Guid customerId, Guid levelId, Guid givenBy, DateTimeOffset utcNow)
    {
        if (userId == givenBy)
        {
            throw new DomainException(OperationsEmployeeDiscountErrors.OwnLevel);
        }

        return new OperationsEmployeeDiscount(tenantId, utcNow) { UserId = userId, CustomerId = customerId, LevelId = levelId, GivenByUserId = givenBy };
    }

    public void Change(Guid customerId, Guid levelId, Guid givenBy, DateTimeOffset utcNow)
    {
        if (UserId == givenBy)
        {
            throw new DomainException(OperationsEmployeeDiscountErrors.OwnLevel);
        }

        (CustomerId, LevelId, GivenByUserId) = (customerId, levelId, givenBy);
        MarkAsModified(utcNow);
    }

    public static int MonthOf(DateOnly day) => day.Year * 12 + day.Month;

    // What the cap still allows this month.
    public decimal Left(DateOnly today, decimal cap) => Math.Max(0m, cap - (Month == MonthOf(today) ? MonthUsed : 0m));

    // Up to what is left this month; returns what was taken.
    public decimal Use(DateOnly today, decimal wanted, decimal cap, DateTimeOffset utcNow)
    {
        int month = MonthOf(today);

        if (Month != month)
        {
            (Month, MonthUsed) = (month, 0m);
        }

        decimal taken = Math.Min(Math.Max(0m, wanted), Left(today, cap));
        MonthUsed += taken;
        MarkAsModified(utcNow);
        return taken;
    }
}
