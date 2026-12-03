using System.Data;
using System.Data.Common;
using Microsoft.Data.SqlClient;
using Microsoft.EntityFrameworkCore;
using Vixly.Operations.Application.Ports;
using Vixly.Operations.Infrastructure.Persistence;

namespace Vixly.Operations.Infrastructure.Deletions;

// =========================================================
// FILE: OperationsTenantDataEraser.cs
//
// PURPOSE:
// Deletes a closed company’s rows from the database, in rounds (owner, 2026-11-27).
//
// RESPONSIBILITIES:
// - Clear the optional links, then empty each table of the plan in order, a few thousand rows at a time
//
// IMPORTANT NOTES:
// - Every statement is filtered by the company’s id, directly or through the parent table
// - Table and column names come from the model and are quoted; only the company’s id is a parameter
// =========================================================
internal sealed class OperationsTenantDataEraser : IOperationsTenantDataEraser
{
    private const int Batch = 2000;

    private readonly OperationsDbContext _context;

    public OperationsTenantDataEraser(OperationsDbContext context)
    {
        _context = context ?? throw new ArgumentNullException(nameof(context));
    }

    public async Task<(long Rows, bool Finished)> EraseAsync(Guid tenantId, int maxRows, CancellationToken cancellationToken)
    {
        if (tenantId == Guid.Empty)
        {
            throw new ArgumentException("A company is required.", nameof(tenantId));
        }

        IReadOnlyList<OperationsDataDeletionStep> plan = OperationsDataDeletionPlan.Build(_context.Model.GetRelationalModel());
        DbConnection connection = _context.Database.GetDbConnection();
        bool opened = connection.State != ConnectionState.Open;

        if (opened)
        {
            await connection.OpenAsync(cancellationToken);
        }

        try
        {
            foreach (OperationsDataDeletionStep step in plan)
            {
                foreach (string column in step.Clears)
                {
                    await RunAsync(connection, Update(step, column), tenantId, cancellationToken);
                }
            }

            long rows = 0;

            foreach (OperationsDataDeletionStep step in plan)
            {
                while (true)
                {
                    int deleted = await RunAsync(connection, Delete(step), tenantId, cancellationToken);
                    rows += deleted;

                    if (rows >= maxRows)
                    {
                        return (rows, false);
                    }

                    if (step.SelfLinked || deleted < Batch)
                    {
                        break;
                    }
                }
            }

            return (rows, true);
        }
        finally
        {
            if (opened)
            {
                await connection.CloseAsync();
            }
        }
    }

    internal static string Update(OperationsDataDeletionStep step, string column) => step.ParentTable is null
        ? $"UPDATE {Quote(step.Table)} SET {Quote(column)} = NULL WHERE {Quote(OperationsDataDeletionPlan.TenantColumn)} = @tenant AND {Quote(column)} IS NOT NULL"
        : $"UPDATE c SET c.{Quote(column)} = NULL FROM {Quote(step.Table)} AS c INNER JOIN {Quote(step.ParentTable)} AS p ON p.{Quote(step.ParentKey!)} = c.{Quote(step.ParentColumn!)} "
            + $"WHERE p.{Quote(OperationsDataDeletionPlan.TenantColumn)} = @tenant AND c.{Quote(column)} IS NOT NULL";

    internal static string Delete(OperationsDataDeletionStep step, bool batched = true)
    {
        string top = step.SelfLinked || !batched ? string.Empty : $"TOP ({Batch}) ";
        return step.ParentTable is null
            ? $"DELETE {top}FROM {Quote(step.Table)} WHERE {Quote(OperationsDataDeletionPlan.TenantColumn)} = @tenant"
            : $"DELETE {top}c FROM {Quote(step.Table)} AS c INNER JOIN {Quote(step.ParentTable)} AS p ON p.{Quote(step.ParentKey!)} = c.{Quote(step.ParentColumn!)} "
                + $"WHERE p.{Quote(OperationsDataDeletionPlan.TenantColumn)} = @tenant";
    }

    private static async Task<int> RunAsync(DbConnection connection, string sql, Guid tenantId, CancellationToken cancellationToken)
    {
        await using DbCommand command = connection.CreateCommand();
        command.CommandText = sql;
        command.CommandTimeout = 600;
        command.Parameters.Add(new SqlParameter("@tenant", SqlDbType.UniqueIdentifier) { Value = tenantId });
        return await command.ExecuteNonQueryAsync(cancellationToken);
    }

    // schema.table or column, each part in brackets.
    private static string Quote(string name) => string.Join('.', name.Split('.').Select(part => "[" + part.Replace("]", "]]", StringComparison.Ordinal) + "]"));
}
