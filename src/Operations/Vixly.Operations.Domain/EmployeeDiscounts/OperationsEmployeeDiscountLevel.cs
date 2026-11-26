using Vixly.Operations.Domain.Common;
using Vixly.Shared.Kernel.Domain;

namespace Vixly.Operations.Domain.EmployeeDiscounts;

// =========================================================
// FILE: OperationsEmployeeDiscountLevel.cs
//
// PURPOSE:
// One of the company's employee discount levels (owner, 2026-11-05, E-2): a name, a percentage and a monthly cap.
//
// RESPONSIBILITIES:
// - Check its values; be changed, or retired when no longer offered
//
// IMPORTANT NOTES:
// - A level in use is retired, never deleted; a change counts from the next invoice
// - The cap is the most discount a month may give one employee, in the company's currency
// =========================================================
public sealed class OperationsEmployeeDiscountLevel : OperationsEntity
{
    private OperationsEmployeeDiscountLevel()
    {
        Name = string.Empty;
    }

    private OperationsEmployeeDiscountLevel(Guid tenantId, DateTimeOffset utcNow)
        : base(tenantId, utcNow)
    {
        Name = string.Empty;
    }

    public string Name { get; private set; }

    public decimal Percent { get; private set; }

    public decimal MonthlyCap { get; private set; }

    public bool IsRetired { get; private set; }

    public static OperationsEmployeeDiscountLevel Create(Guid tenantId, string? name, decimal percent, decimal monthlyCap, DateTimeOffset utcNow)
    {
        OperationsEmployeeDiscountLevel level = new(tenantId, utcNow);
        level.Set(name, percent, monthlyCap);
        return level;
    }

    public void Change(string? name, decimal percent, decimal monthlyCap, DateTimeOffset utcNow)
    {
        Set(name, percent, monthlyCap);
        MarkAsModified(utcNow);
    }

    public void Retire(DateTimeOffset utcNow)
    {
        IsRetired = true;
        MarkAsModified(utcNow);
    }

    private void Set(string? name, decimal percent, decimal monthlyCap)
    {
        string text = name?.Trim() ?? string.Empty;

        if (text.Length is 0 or > OperationsEmployeeDiscountLimits.NameMaxLength || text.Any(char.IsControl) || text.IndexOfAny(['<', '>']) >= 0
            || percent is <= 0m or > 100m || decimal.Round(percent, 2) != percent || monthlyCap is <= 0m or > OperationsEmployeeDiscountLimits.MaxCap
            || decimal.Round(monthlyCap, 2) != monthlyCap)
        {
            throw new DomainException(OperationsEmployeeDiscountErrors.LevelInvalid);
        }

        (Name, Percent, MonthlyCap) = (text, percent, monthlyCap);
    }
}
