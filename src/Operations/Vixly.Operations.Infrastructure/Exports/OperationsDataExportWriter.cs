using System.Data;
using System.Data.Common;
using System.Globalization;
using System.IO.Compression;
using System.Text;
using Microsoft.Data.SqlClient;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata;
using Microsoft.Extensions.Localization;
using Vixly.Operations.Application.Ports;
using Vixly.Operations.Infrastructure.Persistence;
using Vixly.Operations.Resources;
using Vixly.Shared.Localization;

namespace Vixly.Operations.Infrastructure.Exports;

// =========================================================
// FILE: OperationsDataExportWriter.cs
//
// PURPOSE:
// Writes the company's data as one ZIP of CSV files with a README (owner, 2026-11-26).
//
// RESPONSIBILITIES:
// - Read every table of the database model that holds the company's rows, and write one CSV per table
// - Write a README in the Owner's language: the format, each file with its rows and columns, and what is left out
//
// IMPORTANT NOTES:
// - Built from the model, so a table added later is exported too; secrets and files are left out (OperationsDataExportRules)
// - Every query is filtered by the company's id; a table without it is read through its parent
// - CSV: UTF-8 with BOM, comma, one header row; dates ISO 8601 in UTC; numbers with a dot
// =========================================================
internal sealed class OperationsDataExportWriter : IOperationsDataExportWriter
{
    private const string TenantColumn = "TenantId";

    private readonly OperationsDbContext _context;

    private readonly IStringLocalizer<OperationsText> _text;

    public OperationsDataExportWriter(OperationsDbContext context, IStringLocalizer<OperationsText> text)
    {
        _context = context ?? throw new ArgumentNullException(nameof(context));
        _text = text ?? throw new ArgumentNullException(nameof(text));
    }

    public async Task<OperationsDataExportFile> WriteAsync(Guid tenantId, string language, string companyName, DateTimeOffset utcNow, CancellationToken cancellationToken)
    {
        List<(string File, long Rows, IReadOnlyList<string> Columns)> written = [];
        using MemoryStream buffer = new();

        using (ZipArchive zip = new(buffer, ZipArchiveMode.Create, leaveOpen: true))
        {
            DbConnection connection = _context.Database.GetDbConnection();
            bool opened = connection.State != ConnectionState.Open;

            if (opened)
            {
                await connection.OpenAsync(cancellationToken);
            }

            try
            {
                foreach (ExportTable table in Tables())
                {
                    long rows = await WriteTableAsync(zip, connection, table, tenantId, cancellationToken);
                    written.Add((table.Name + ".csv", rows, table.Columns));
                }
            }
            finally
            {
                if (opened)
                {
                    await connection.CloseAsync();
                }
            }

            await WriteReadmeAsync(zip, language, companyName, utcNow, written);
        }

        return new OperationsDataExportFile(buffer.ToArray(), written.Count, written.Sum(item => item.Rows));
    }

    // The tables of the model that hold the company's rows, with the columns that may leave; public to the tests through the rules.
    internal IReadOnlyList<ExportTable> Tables()
    {
        List<ExportTable> tables = [];
        IRelationalModel model = _context.Model.GetRelationalModel();

        foreach (ITable table in model.Tables.Where(item => !OperationsDataExportRules.SkippedTables.Contains(item.Name)).OrderBy(item => item.Name, StringComparer.Ordinal))
        {
            List<string> columns = table.Columns
                .Where(column => OperationsDataExportRules.Exported(table.Name, column.Name, column.StoreType.Contains("binary", StringComparison.OrdinalIgnoreCase)
                    || column.StoreType.Contains("rowversion", StringComparison.OrdinalIgnoreCase)))
                .Select(column => column.Name).OrderBy(name => name == "Id" ? 0 : 1).ThenBy(name => name, StringComparer.Ordinal).ToList();

            if (table.FindColumn(TenantColumn) is not null)
            {
                tables.Add(new ExportTable(table.Name, table.Schema ?? "ops", columns, null));
                continue;
            }

            // A child table without the company's id is read through its parent.
            if (table.ForeignKeyConstraints.FirstOrDefault(key => key.PrincipalTable.FindColumn(TenantColumn) is not null && key.Columns.Count == 1) is { } parent)
            {
                tables.Add(new ExportTable(table.Name, table.Schema ?? "ops", columns,
                    new ExportParent(parent.PrincipalTable.Name, parent.PrincipalTable.Schema ?? "ops", parent.Columns[0].Name, parent.PrincipalColumns[0].Name)));
            }
        }

        return tables;
    }

    private static async Task<long> WriteTableAsync(ZipArchive zip, DbConnection connection, ExportTable table, Guid tenantId, CancellationToken cancellationToken)
    {
        string select = string.Join(", ", table.Columns.Select(column => "t." + Quote(column)));
        string from = Quote(table.Schema) + "." + Quote(table.Name) + " AS t";
        string sql = table.Parent is { } parent
            ? $"SELECT {select} FROM {from} INNER JOIN {Quote(parent.Schema)}.{Quote(parent.Table)} AS p ON p.{Quote(parent.PrincipalColumn)} = t.{Quote(parent.Column)} WHERE p.{Quote(TenantColumn)} = @tenant"
            : $"SELECT {select} FROM {from} WHERE t.{Quote(TenantColumn)} = @tenant";

        await using DbCommand command = connection.CreateCommand();
        command.CommandText = sql;
        command.CommandTimeout = 600;
        command.Parameters.Add(new SqlParameter("@tenant", SqlDbType.UniqueIdentifier) { Value = tenantId });

        ZipArchiveEntry entry = zip.CreateEntry(table.Name + ".csv", CompressionLevel.Optimal);
        await using Stream stream = entry.Open();
        await using StreamWriter writer = new(stream, new UTF8Encoding(encoderShouldEmitUTF8Identifier: true));
        await writer.WriteLineAsync(string.Join(",", table.Columns.Select(Csv)));
        long rows = 0;

        await using DbDataReader reader = await command.ExecuteReaderAsync(CommandBehavior.SequentialAccess, cancellationToken);
        object[] values = new object[table.Columns.Count];

        while (await reader.ReadAsync(cancellationToken))
        {
            reader.GetValues(values);
            await writer.WriteLineAsync(string.Join(",", values.Select(value => Csv(Text(value)))));
            rows++;
        }

        return rows;
    }

    private async Task WriteReadmeAsync(ZipArchive zip, string language, string companyName, DateTimeOffset utcNow, IReadOnlyList<(string File, long Rows, IReadOnlyList<string> Columns)> written)
    {
        CultureInfo previous = CultureInfo.CurrentUICulture;

        try
        {
            CultureInfo.CurrentUICulture = CultureInfo.GetCultureInfo(language is "fr" or "es" ? language : "en");
            StringBuilder readme = new();
            readme.AppendLine(VixlyText.Format(_text, "ops.exports.readme.title", new Dictionary<string, object>(StringComparer.Ordinal)
            {
                ["company"] = companyName,
                ["date"] = utcNow.ToString("yyyy-MM-dd HH:mm 'UTC'", CultureInfo.InvariantCulture)
            }));
            readme.AppendLine();
            readme.AppendLine(_text["ops.exports.readme.format"].Value);
            readme.AppendLine();
            readme.AppendLine(_text["ops.exports.readme.names"].Value);
            readme.AppendLine();
            readme.AppendLine(_text["ops.exports.readme.left_out"].Value);
            readme.AppendLine();
            readme.AppendLine(_text["ops.exports.readme.files"].Value);

            foreach ((string file, long rows, IReadOnlyList<string> columns) in written)
            {
                readme.AppendLine();
                readme.AppendLine(file + " (" + rows.ToString(CultureInfo.InvariantCulture) + ")");
                readme.AppendLine("  " + string.Join(", ", columns));
            }

            ZipArchiveEntry entry = zip.CreateEntry("README.txt", CompressionLevel.Optimal);
            await using Stream stream = entry.Open();
            await using StreamWriter writer = new(stream, new UTF8Encoding(encoderShouldEmitUTF8Identifier: true));
            await writer.WriteAsync(readme.ToString().Replace("\r\n", "\n", StringComparison.Ordinal).Replace("\n", "\r\n", StringComparison.Ordinal));
        }
        finally
        {
            CultureInfo.CurrentUICulture = previous;
        }
    }

    private static string Text(object value) => value switch
    {
        DBNull or null => string.Empty,
        DateTimeOffset moment => moment.ToUniversalTime().ToString("yyyy-MM-dd'T'HH:mm:ss.fffffff'Z'", CultureInfo.InvariantCulture),
        DateTime moment => moment.ToString("yyyy-MM-dd'T'HH:mm:ss.fffffff", CultureInfo.InvariantCulture),
        DateOnly day => day.ToString("yyyy-MM-dd", CultureInfo.InvariantCulture),
        TimeOnly time => time.ToString("HH:mm:ss", CultureInfo.InvariantCulture),
        TimeSpan span => span.ToString("c", CultureInfo.InvariantCulture),
        bool flag => flag ? "true" : "false",
        IFormattable number => number.ToString(null, CultureInfo.InvariantCulture),
        _ => value.ToString() ?? string.Empty
    };

    // RFC 4180 quoting; a value starting with =, +, - or @ gets a leading apostrophe, so a spreadsheet never runs it as a formula.
    private static string Csv(string value)
    {
        string text = value.Length > 0 && value[0] is '=' or '+' or '-' or '@' or '\t' or '\r' && !decimal.TryParse(value, NumberStyles.Number, CultureInfo.InvariantCulture, out _)
            ? "'" + value
            : value;
        return text.IndexOfAny(['"', ',', '\n', '\r']) >= 0 ? "\"" + text.Replace("\"", "\"\"", StringComparison.Ordinal) + "\"" : text;
    }

    private static string Quote(string name) => "[" + name.Replace("]", "]]", StringComparison.Ordinal) + "]";

    internal sealed record ExportTable(string Name, string Schema, IReadOnlyList<string> Columns, ExportParent? Parent);

    internal sealed record ExportParent(string Table, string Schema, string Column, string PrincipalColumn);
}
