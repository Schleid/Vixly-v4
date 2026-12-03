using Vixly.Operations.Application.Charges;
using Vixly.Operations.Application.Ports;
using Vixly.Operations.Domain.Billing;
using Vixly.Operations.Domain.Charges;
using Vixly.Operations.Domain.EmployeeDiscounts;
using Vixly.Operations.Domain.Locations;
using Vixly.Operations.Domain.Settings;

namespace Vixly.Operations.Application.EmployeeDiscounts;

// =========================================================
// FILE: OperationsEmployeeDiscounting.cs
//
// PURPOSE:
// An employee's discount on the invoice of a shipment sent from their own account (owner, 2026-11-05, E-4 to E-8, E-10).
//
// RESPONSIBILITIES:
// - Discount the freight and the company's own fees by the level's percent, within what the month's cap still allows
// - Say whether a person is the employee of a customer account (separation of duties, E-7)
//
// IMPORTANT NOTES:
// - Never taxes, insurance, government, destination charges or supplies (E-5)
// - None while the company has them off, for a suspended or removed employee (E-8), a retired level,
//   or a shipment priced by a quote or the customer's own rate card: the special price stands (E-10)
// - The month's use is written on the employee's discount in the same save as the invoice (E-6)
// =========================================================
public sealed class OperationsEmployeeDiscounting
{
    private readonly IOperationsEmployeeDiscountRepository _discounts;

    private readonly IOperationsUserRepository _users;

    private readonly IOperationsSettingsRepository _settings;

    public OperationsEmployeeDiscounting(IOperationsEmployeeDiscountRepository discounts, IOperationsUserRepository users, IOperationsSettingsRepository settings)
    {
        _discounts = discounts ?? throw new ArgumentNullException(nameof(discounts));
        _users = users ?? throw new ArgumentNullException(nameof(users));
        _settings = settings ?? throw new ArgumentNullException(nameof(settings));
    }

    // The freight and the company's own fees (E-5).
    public static bool Eligible(OperationsChargeLineKind? kind) => kind is OperationsChargeLineKind.Freight or OperationsChargeLineKind.SmallPackage or OperationsChargeLineKind.Item
        or OperationsChargeLineKind.Minimum or OperationsChargeLineKind.ServiceFee or OperationsChargeLineKind.Consolidation or OperationsChargeLineKind.Extra
        or OperationsChargeLineKind.ShipmentFreight;

    // This person is the employee whose own account this is (E-7).
    public async Task<bool> IsOwnAsync(Guid userId, Guid customerId, CancellationToken cancellationToken) =>
        await _discounts.FindByCustomerAsync(customerId, cancellationToken) is { } discount && discount.UserId == userId;

    public async Task<(IReadOnlyList<OperationsInvoiceLine> Lines, OperationsEmployeeDiscountGiven? Given)> ApplyAsync(Guid customerId, OperationsRating rating,
        IReadOnlyList<OperationsInvoiceLine> lines, DateTimeOffset utcNow, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(rating);
        ArgumentNullException.ThrowIfNull(lines);

        if (await _settings.FindAsync(cancellationToken) is not { EmployeeDiscounts: true } settings
            || rating.CustomerCard || rating.Lines.Any(line => line.Kind == OperationsChargeLineKind.Preferred)
            || await _discounts.FindByCustomerAsync(customerId, cancellationToken) is not { } discount
            || await _users.GetAsync(discount.UserId, cancellationToken) is not { Account.IsActive: true }
            || await _discounts.GetLevelAsync(discount.LevelId, cancellationToken) is not { IsRetired: false } level)
        {
            return (lines, null);
        }

        List<(int Index, decimal Wanted)> wanted = lines.Select((line, index) => (index, Eligible(line.ChargeKind) && line.Taxed && line.Discount == 0m && line.Gross > 0m
            ? decimal.Round(line.Gross * level.Percent / 100m, 2, MidpointRounding.AwayFromZero) : 0m)).Where(item => item.Item2 > 0m).ToList();
        decimal total = wanted.Sum(item => item.Wanted);

        if (total <= 0m)
        {
            return (lines, null);
        }

        decimal taken = discount.Use(OperationsTimeZones.Today(utcNow, settings.TimeZone), total, level.MonthlyCap, utcNow);

        if (taken <= 0m)
        {
            return (lines, new OperationsEmployeeDiscountGiven(discount.UserId, level.Name, level.Percent, 0m, true));
        }

        // Within the cap: each line its share; the last takes what is left, so the total is exact to the cent.
        List<OperationsInvoiceLine> discounted = lines.ToList();
        decimal left = taken;

        for (int position = 0; position < wanted.Count; position++)
        {
            (int index, decimal want) = wanted[position];
            decimal share = position == wanted.Count - 1 ? left : Math.Min(left, decimal.Round(want * taken / total, 2, MidpointRounding.ToZero));
            left -= share;
            OperationsInvoiceLine line = lines[index];
            discounted[index] = new OperationsInvoiceLine(line.ChargeKind, line.SupplyId, line.Code, line.Label, line.Piece, line.Quantity, line.Basis, line.UnitPrice, line.Gross,
                line.Gross == 0m ? 0m : decimal.Round(share * 100m / line.Gross, 2), share, line.TaxKind, line.Taxed);
        }

        return (discounted, new OperationsEmployeeDiscountGiven(discount.UserId, level.Name, level.Percent, taken, taken < total));
    }
}
