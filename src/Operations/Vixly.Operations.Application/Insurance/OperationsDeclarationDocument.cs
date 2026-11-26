namespace Vixly.Operations.Application.Insurance;

// =========================================================
// FILE: OperationsDeclarationDocument.cs
//
// PURPOSE:
// A declaration to the insurer as a file: the company, the policy, the period and one row per insured shipment (claims step 3, 2026-11-08).
//
// RESPONSIBILITIES:
// - Carry what the CSV and the PDF show
//
// IMPORTANT NOTES:
// - Rows: certificate, shipment, booked on, route, mode, declared value, premium, currency (design section 4); never the customer
// =========================================================
public sealed record OperationsDeclarationDocument(string CompanyName, string Policy, string? PolicyNumber, string? InsurerName, DateOnly PeriodFrom, DateOnly PeriodTo,
    DateTimeOffset PreparedUtc, DateTimeOffset? SentUtc, IReadOnlyList<OperationsDeclarationRow> Rows)
{
    // The totals by currency, as the rows give them.
    public IReadOnlyList<(string CurrencyCode, decimal Value, decimal Premium)> Totals =>
        Rows.GroupBy(row => row.CurrencyCode).OrderBy(group => group.Key, StringComparer.Ordinal)
            .Select(group => (group.Key, group.Sum(row => row.DeclaredValue), group.Sum(row => row.Premium))).ToList();
}
