using System.Data;
using System.Data.Common;
using System.Globalization;
using System.IO.Compression;
using System.Text;
using Microsoft.Data.SqlClient;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata;
using Vixly.Operations.Application.Ports;
using Vixly.Operations.Domain.Billing;
using Vixly.Operations.Domain.Claims;
using Vixly.Operations.Domain.Legal;
using Vixly.Operations.Domain.Shipments;
using Vixly.Operations.Infrastructure.Exports;
using Vixly.Operations.Infrastructure.Persistence;
using Vixly.Shared.Kernel.Errors;

namespace Vixly.Operations.Infrastructure.Legal;

// =========================================================
// FILE: OperationsPersonData.cs
//
// PURPOSE:
// One customer's data across the company's records, for a data request (owner, 2026-12-03).
//
// RESPONSIBILITIES:
// - Say what stops anonymising: a shipment not delivered or picked up, an invoice not fully paid, a claim not settled or closed
// - Export the customer's rows: the customer, every table with a CustomerId column, and their child tables; the same column rules as the company export
// - Remove the account's traces: portal sessions, sign-in links and the text message log
//
// IMPORTANT NOTES:
// - Every read and change is limited to the company in scope and to this customer
// - Files (photos, signatures) are not exported: data only, as the company export
// =========================================================
internal sealed class OperationsPersonData : IOperationsPersonData
{
    private const string TenantColumn = "TenantId";

    private const string CustomerColumn = "CustomerId";

    private readonly OperationsDbContext _context;

    public OperationsPersonData(OperationsDbContext context)
    {
        _context = context ?? throw new ArgumentNullException(nameof(context));
    }

    public async Task<IReadOnlyList<Error>> BlockersAsync(Guid customerId, CancellationToken cancellationToken)
    {
        List<Error> blockers = new();

        if (await _context.Shipments.AsNoTracking().AnyAsync(item => item.CustomerId == customerId && item.Status != OperationsShipmentStatus.Cancelled
                && item.DeliveredUtc == null && item.PickedUpUtc == null, cancellationToken))
        {
            blockers.Add(OperationsPrivacyErrors.OpenShipment);
        }

        if (await _context.Invoices.AsNoTracking().AnyAsync(item => item.CustomerId == customerId && item.Status == OperationsInvoiceStatus.Issued
                && (item.PendingTotal > 0m || item.Total - item.CreditedTotal - item.PaidTotal + item.RefundedTotal > 0.005m), cancellationToken))
        {
            blockers.Add(OperationsPrivacyErrors.AmountOwed);
        }

        if (await _context.Claims.AsNoTracking().AnyAsync(item => item.CustomerId == customerId && item.Status != OperationsClaimStatus.Settled
                && item.Status != OperationsClaimStatus.Closed, cancellationToken))
        {
            blockers.Add(OperationsPrivacyErrors.OpenClaim);
        }

        return blockers;
    }

    public async Task<byte[]> ExportAsync(Guid customerId, string language, string companyName, DateTimeOffset utcNow, CancellationToken cancellationToken)
    {
        Guid tenantId = _context.TenantFilterId;
        using MemoryStream buffer = new();
        List<(string File, long Rows)> written = new();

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
                foreach ((ITable table, string where, IReadOnlyList<string> columns) in Tables())
                {
                    written.Add((table.Name + ".csv", await WriteAsync(zip, connection, table, where, columns, tenantId, customerId, cancellationToken)));
                }
            }
            finally
            {
                if (opened)
                {
                    await connection.CloseAsync();
                }
            }

            ZipArchiveEntry readme = zip.CreateEntry("README.txt", CompressionLevel.Optimal);
            await using StreamWriter writer = new(readme.Open(), new UTF8Encoding(true));
            await writer.WriteLineAsync(companyName + " - " + utcNow.ToString("yyyy-MM-dd HH:mm 'UTC'", CultureInfo.InvariantCulture) + " - " + language);

            foreach ((string file, long rows) in written.Where(item => item.Rows > 0))
            {
                await writer.WriteLineAsync(file + " (" + rows.ToString(CultureInfo.InvariantCulture) + ")");
            }
        }

        return buffer.ToArray();
    }

    public async Task RemoveTracesAsync(Guid customerId, CancellationToken cancellationToken)
    {
        await _context.Database.ExecuteSqlInterpolatedAsync($"DELETE FROM [ops].[CustomerSessions] WHERE [CustomerId] = {customerId} AND [TenantId] = {_context.TenantFilterId}", cancellationToken);
        await _context.Database.ExecuteSqlInterpolatedAsync($"DELETE FROM [ops].[CustomerTokens] WHERE [CustomerId] = {customerId} AND [TenantId] = {_context.TenantFilterId}", cancellationToken);
        await _context.Database.ExecuteSqlInterpolatedAsync($"DELETE FROM [ops].[TextMessages] WHERE [CustomerId] = {customerId} AND [TenantId] = {_context.TenantFilterId}", cancellationToken);
    }

    // The customer itself, every table with the customer's id, and the child tables of those (read through their parent).
    private IEnumerable<(ITable Table, string Where, IReadOnlyList<string> Columns)> Tables()
    {
        IRelationalModel model = _context.Model.GetRelationalModel();
        List<ITable> tables = model.Tables.Where(item => !OperationsDataExportRules.SkippedTables.Contains(item.Name)).OrderBy(item => item.Name, StringComparer.Ordinal).ToList();
        HashSet<string> withCustomer = tables.Where(item => item.FindColumn(CustomerColumn) is not null && item.FindColumn(TenantColumn) is not null)
            .Select(item => item.Name).ToHashSet(StringComparer.Ordinal);

        foreach (ITable table in tables)
        {
            IReadOnlyList<string> columns = Columns(table);

            if (table.Name == "Customers")
            {
                yield return (table, "t.[Id] = @customer AND t.[TenantId] = @tenant", columns);
            }
            else if (withCustomer.Contains(table.Name))
            {
                yield return (table, "t.[CustomerId] = @customer AND t.[TenantId] = @tenant", columns);
            }
            else if (table.ForeignKeyConstraints.FirstOrDefault(key => withCustomer.Contains(key.PrincipalTable.Name) && key.Columns.Count == 1) is { } parent)
            {
                yield return (table, $"t.[{parent.Columns[0].Name}] IN (SELECT p.[{parent.PrincipalColumns[0].Name}] FROM [{parent.PrincipalTable.Schema ?? "ops"}].[{parent.PrincipalTable.Name}] AS p "
                    + "WHERE p.[CustomerId] = @customer AND p.[TenantId] = @tenant)", columns);
            }
        }
    }

    private static IReadOnlyList<string> Columns(ITable table) => table.Columns
        .Where(column => OperationsDataExportRules.Exported(table.Name, column.Name, column.StoreType.Contains("binary", StringComparison.OrdinalIgnoreCase)
            || column.StoreType.Contains("rowversion", StringComparison.OrdinalIgnoreCase)))
        .Select(column => column.Name).OrderBy(name => name == "Id" ? 0 : 1).ThenBy(name => name, StringComparer.Ordinal).ToList();

    private static async Task<long> WriteAsync(ZipArchive zip, DbConnection connection, ITable table, string where, IReadOnlyList<string> columns, Guid tenantId, Guid customerId,
        CancellationToken cancellationToken)
    {
        await using DbCommand command = connection.CreateCommand();
        command.CommandText = $"SELECT {string.Join(", ", columns.Select(column => "t.[" + column + "]"))} FROM [{table.Schema ?? "ops"}].[{table.Name}] AS t WHERE {where}";
        command.CommandTimeout = 300;
        command.Parameters.Add(new SqlParameter("@tenant", SqlDbType.UniqueIdentifier) { Value = tenantId });
        command.Parameters.Add(new SqlParameter("@customer", SqlDbType.UniqueIdentifier) { Value = customerId });
        StringBuilder csv = new();
        csv.AppendLine(string.Join(",", columns.Select(Cell)));
        long rows = 0;

        await using (DbDataReader reader = await command.ExecuteReaderAsync(CommandBehavior.SequentialAccess, cancellationToken))
        {
            object[] values = new object[columns.Count];

            while (await reader.ReadAsync(cancellationToken))
            {
                reader.GetValues(values);
                csv.AppendLine(string.Join(",", values.Select(value => Cell(Text(value)))));
                rows++;
            }
        }

        if (rows > 0)
        {
            ZipArchiveEntry entry = zip.CreateEntry(table.Name + ".csv", CompressionLevel.Optimal);
            await using StreamWriter writer = new(entry.Open(), new UTF8Encoding(true));
            await writer.WriteAsync(csv.ToString());
        }

        return rows;
    }

    private static string Text(object value) => value switch
    {
        DBNull => string.Empty,
        DateTimeOffset moment => moment.UtcDateTime.ToString("yyyy-MM-dd'T'HH:mm:ss'Z'", CultureInfo.InvariantCulture),
        DateTime day => day.ToString("yyyy-MM-dd'T'HH:mm:ss", CultureInfo.InvariantCulture),
        IFormattable number => number.ToString(null, CultureInfo.InvariantCulture),
        _ => value.ToString() ?? string.Empty
    };

    // Quoted; a leading =, +, -, @ is prefixed so a spreadsheet shows it as text.
    private static string Cell(string value)
    {
        string text = value.Length > 0 && "=+-@\t\r".Contains(value[0], StringComparison.Ordinal) ? "'" + value : value;
        return "\"" + text.Replace("\"", "\"\"", StringComparison.Ordinal) + "\"";
    }
}
