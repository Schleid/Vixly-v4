using System.Globalization;
using System.Text;
using Vixly.Platform.Application.Queries;
using Vixly.Platform.Domain.Legal;

namespace Vixly.Platform.Application.Legal;

// =========================================================
// FILE: PlatformAcceptanceCsv.cs
//
// PURPOSE:
// Writes the companies' Terms acceptances as a CSV file for the legal team (owner, 2026-12-03).
//
// RESPONSIBILITIES:
// - One line per acceptance: company, code, version, language, source, when (UTC), who, staff, IP, browser, evidence, fingerprint, document
// - Quote every cell; neutralise cells a spreadsheet would read as a formula
//
// IMPORTANT NOTES:
// - UTF-8 with a byte order mark so spreadsheets open accents correctly
// - Column titles come from the caller in the reader's language
// =========================================================
public static class PlatformAcceptanceCsv
{
    public static IReadOnlyList<string> Columns { get; } = new[]
    {
        "company", "code", "version", "language", "source", "accepted_utc", "accepted_by", "recorded_by", "ip", "browser", "evidence", "sha256", "document"
    };

    public static byte[] Write(IReadOnlyList<PlatformAcceptanceRow> rows, IReadOnlyList<string> headers, Func<PlatformTermsAcceptanceSource, string> source, string yes)
    {
        ArgumentNullException.ThrowIfNull(rows);
        ArgumentNullException.ThrowIfNull(headers);
        ArgumentNullException.ThrowIfNull(source);
        StringBuilder csv = new();
        csv.Append(string.Join(',', headers.Select(Cell))).Append("\r\n");

        foreach (PlatformAcceptanceRow row in rows)
        {
            string[] cells =
            {
                row.TenantName, row.TenantCode, row.Version, row.Language, source(row.Source),
                row.AcceptedUtc.UtcDateTime.ToString("yyyy-MM-dd'T'HH:mm:ss'Z'", CultureInfo.InvariantCulture),
                row.ActorName ?? string.Empty, row.RecordedByName ?? string.Empty, row.ClientIp ?? string.Empty, row.UserAgent ?? string.Empty,
                row.HasEvidence ? yes : string.Empty, row.Sha256, row.DocumentId.ToString("D")
            };
            csv.Append(string.Join(',', cells.Select(Cell))).Append("\r\n");
        }

        return Encoding.UTF8.GetPreamble().Concat(Encoding.UTF8.GetBytes(csv.ToString())).ToArray();
    }

    // A quoted cell; a leading =, +, -, @, tab or carriage return is prefixed so a spreadsheet shows it as text.
    public static string Cell(string? value)
    {
        string text = value ?? string.Empty;

        if (text.Length > 0 && "=+-@\t\r".Contains(text[0], StringComparison.Ordinal))
        {
            text = "'" + text;
        }

        return "\"" + text.Replace("\"", "\"\"", StringComparison.Ordinal) + "\"";
    }
}
