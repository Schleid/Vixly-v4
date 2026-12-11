using System.Globalization;
using System.Text;
using Vixly.Platform.Application.Legal;
using Vixly.Platform.Application.Queries;
using Vixly.Platform.Domain.Subscriptions;

namespace Vixly.Platform.Application.Usage;

// =========================================================
// FILE: PlatformUsageCsv.cs
//
// PURPOSE:
// Writes the Usage page's figures for a range as a CSV file (usage counts, owner 2026-12-09).
//
// RESPONSIBILITIES:
// - A first line with the overall figures, then one line per company, the same figures as the page
// - Quote every text cell and neutralise formulas; numbers are written plain
//
// IMPORTANT NOTES:
// - UTF-8 with a byte order mark so spreadsheets open accents correctly
// - Column titles and words come from the caller in the reader's language
// - Counts only: no contact or other company detail
// =========================================================
public static class PlatformUsageCsv
{
    public static IReadOnlyList<string> Columns { get; } = new[]
    {
        "company", "code", "country", "plan", "status", "trial_ends", "staff", "staff_change", "active_staff", "agents", "invited",
        "customers", "customers_change", "portal_customers", "new_customers", "shipments", "days_missing", "last_day"
    };

    public static byte[] Write(PlatformUsageFilter filter, DateOnly today, IReadOnlyList<PlatformUsageRow> rows, PlatformUsageTotals totals, IReadOnlyList<string> headers,
        string allCompanies, Func<PlatformSubscriptionStatus?, string> status)
    {
        ArgumentNullException.ThrowIfNull(filter);
        ArgumentNullException.ThrowIfNull(rows);
        ArgumentNullException.ThrowIfNull(totals);
        ArgumentNullException.ThrowIfNull(headers);
        ArgumentNullException.ThrowIfNull(status);

        StringBuilder csv = new();
        csv.Append(string.Join(',', headers.Select(PlatformAcceptanceCsv.Cell))).Append("\r\n");
        Line(csv, new[]
        {
            PlatformAcceptanceCsv.Cell(allCompanies), Number(totals.Companies), string.Empty, string.Empty, string.Empty, string.Empty,
            Number(totals.Staff), Number(totals.StaffChange), Number(totals.ActiveStaff30), Number(totals.Agents), Number(totals.Invited),
            Number(totals.Customers), Number(totals.CustomersChange), Number(totals.PortalCustomers), Number(totals.NewCustomers), Number(totals.Shipments),
            string.Empty, string.Empty
        });

        foreach (PlatformUsageRow row in rows)
        {
            Line(csv, new[]
            {
                PlatformAcceptanceCsv.Cell(row.TenantName), PlatformAcceptanceCsv.Cell(row.TenantCode), PlatformAcceptanceCsv.Cell(row.CountryCode),
                PlatformAcceptanceCsv.Cell(row.PlanName), PlatformAcceptanceCsv.Cell(status(row.SubscriptionStatus)),
                row.SubscriptionStatus == PlatformSubscriptionStatus.Trialing && row.TrialEndsUtc is { } ends ? ends.UtcDateTime.ToString("yyyy-MM-dd", CultureInfo.InvariantCulture) : string.Empty,
                Number(row.Last?.Staff), Number(row.Last is null ? null : row.Last.Staff - row.First!.Staff), Number(row.Last?.ActiveStaff30), Number(row.Last?.Agents),
                Number(row.Last?.Invited), Number(row.Last?.Customers),
                Number(row.Last?.Customers is { } customers ? customers - (row.First!.Customers ?? customers) : null), Number(row.Last?.PortalCustomers),
                Number(row.NewCustomers), Number(row.Shipments), Number(PlatformUsageFilters.MissingDays(row, filter, today)),
                row.Last is null ? string.Empty : row.Last.Day.ToString("yyyy-MM-dd", CultureInfo.InvariantCulture)
            });
        }

        return Encoding.UTF8.GetPreamble().Concat(Encoding.UTF8.GetBytes(csv.ToString())).ToArray();
    }

    private static void Line(StringBuilder csv, IEnumerable<string> cells) => csv.Append(string.Join(',', cells)).Append("\r\n");

    private static string Number(int? value) => value?.ToString(CultureInfo.InvariantCulture) ?? string.Empty;
}
