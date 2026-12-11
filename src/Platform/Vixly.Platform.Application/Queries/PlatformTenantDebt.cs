namespace Vixly.Platform.Application.Queries;

// =========================================================
// FILE: PlatformTenantDebt.cs
//
// PURPOSE:
// What a company owes Vixly, for the payment rule on its data (owner, 2026-11-27).
//
// RESPONSIBILITIES:
// - Carry the unpaid balance and the overdue part per currency, and when the account was last settled
//
// IMPORTANT NOTES:
// - Owed: issued invoices with a balance; Overdue: those past their due date and grace
// - LastSettledUtc: the latest payment, credit note or void on its invoices
// =========================================================
public sealed record PlatformTenantDebt(IReadOnlyList<PlatformMoneyItem> Owed, IReadOnlyList<PlatformMoneyItem> Overdue, DateTimeOffset? LastSettledUtc)
{
    public bool OwesAnything => Owed.Count > 0;

    public bool HasOverdue => Overdue.Count > 0;

    public static string Text(IEnumerable<PlatformMoneyItem> amounts) =>
        string.Join(", ", amounts.Select(item => item.Amount.ToString("0.00", System.Globalization.CultureInfo.InvariantCulture) + " " + item.CurrencyCode));
}
