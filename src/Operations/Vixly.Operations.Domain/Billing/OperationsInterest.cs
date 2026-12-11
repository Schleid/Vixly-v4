namespace Vixly.Operations.Domain.Billing;

// =========================================================
// FILE: OperationsInterest.cs
//
// PURPOSE:
// Works out a month's interest on a credit account (credit accounts, owner, 2026-11-11, A-8).
//
// RESPONSIBILITIES:
// - Day by day: each day a charge is past its due date, what is still owed on it at the end of the day earns the daily rate
// - Daily rate: the monthly rate × 12 ÷ 365; no grace period
// - The month's total rounded to the cent once; when above zero but below the minimum, the minimum
//
// IMPORTANT NOTES:
// - Simple interest, only on the overdue part
// =========================================================
public static class OperationsInterest
{
    public static decimal DailyRate(decimal monthlyPercent) => monthlyPercent / 100m * 12m / 365m;

    public static decimal ForMonth(IEnumerable<OperationsInterestCharge> charges, DateOnly firstDay, decimal monthlyPercent, decimal? minimum)
    {
        ArgumentNullException.ThrowIfNull(charges);
        DateOnly lastDay = firstDay.AddMonths(1).AddDays(-1);
        decimal daily = DailyRate(monthlyPercent);
        decimal total = 0m;

        foreach (OperationsInterestCharge charge in charges)
        {
            for (DateOnly day = charge.DueOn.AddDays(1) > firstDay ? charge.DueOn.AddDays(1) : firstDay; day <= lastDay; day = day.AddDays(1))
            {
                total += Math.Max(0m, charge.OwedAtEndOf(day)) * daily;
            }
        }

        decimal rounded = decimal.Round(total, 2, MidpointRounding.AwayFromZero);
        return rounded > 0m && minimum is { } floor && rounded < floor ? floor : rounded;
    }
}
