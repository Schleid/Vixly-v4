using System.Globalization;
using System.Text;
using Vixly.Operations.Application.Reports;
using Vixly.Operations.Domain.CustomerTerms;

namespace Vixly.Operations.Application.CustomerTerms;

// =========================================================
// FILE: OperationsCustomerTermsAcceptanceCsv.cs
//
// PURPOSE:
// The acceptances of the company’s terms as a CSV file (owner, 2026-11-26).
//
// RESPONSIBILITIES:
// - Name the columns; write one line per acceptance, headers in the reader’s language
//
// IMPORTANT NOTES:
// - UTF-8 with its mark; cells guarded against formulas (OperationsReportCsv.Cell)
// - Times in UTC, ISO 8601; the browser as the customer’s browser sent it
// =========================================================
public static class OperationsCustomerTermsAcceptanceCsv
{
    public const int MaxRows = 50_000;

    public static IReadOnlyList<string> Columns { get; } = new[] { "customer", "number", "version", "accepted_utc", "how", "language", "ip", "browser", "sha256" };

    public static byte[] Write(IReadOnlyList<OperationsCustomerTermsAcceptanceLine> lines, IReadOnlyList<string> headers, Func<OperationsCustomerTermsSource, string> how)
    {
        ArgumentNullException.ThrowIfNull(lines);
        ArgumentNullException.ThrowIfNull(headers);
        ArgumentNullException.ThrowIfNull(how);
        StringBuilder csv = new();
        csv.Append(string.Join(',', headers.Select(OperationsReportCsv.Cell))).Append("\r\n");

        foreach (OperationsCustomerTermsAcceptanceLine line in lines)
        {
            string[] cells =
            {
                line.CustomerName, line.CustomerCode ?? string.Empty, line.Version, line.AcceptedUtc.UtcDateTime.ToString("yyyy-MM-dd'T'HH:mm:ss'Z'", CultureInfo.InvariantCulture),
                how(line.Source), line.Language, line.ClientIp ?? string.Empty, line.UserAgent ?? string.Empty, line.Sha256
            };
            csv.Append(string.Join(',', cells.Select(OperationsReportCsv.Cell))).Append("\r\n");
        }

        return Encoding.UTF8.GetPreamble().Concat(Encoding.UTF8.GetBytes(csv.ToString())).ToArray();
    }
}
