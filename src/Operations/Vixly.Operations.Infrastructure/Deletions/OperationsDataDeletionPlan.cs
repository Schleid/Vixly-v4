using Microsoft.EntityFrameworkCore.Metadata;

namespace Vixly.Operations.Infrastructure.Deletions;

// =========================================================
// FILE: OperationsDataDeletionPlan.cs
//
// PURPOSE:
// Which tables hold a company’s rows and in which order they are emptied (owner, 2026-11-27).
//
// RESPONSIBILITIES:
// - Read the tables from the database model: every table with the company’s id, and every table that hangs from one without it
// - Clear the optional links first, then order the tables so a row is never deleted before the rows that point to it
//
// IMPORTANT NOTES:
// - Built from the model, not a hand-made list: a table added later is deleted without anyone remembering it
// - Kept: the deletion records themselves, and the system’s own tables
// - The build tests fail when a table cannot be placed
// =========================================================
internal static class OperationsDataDeletionPlan
{
    public const string TenantColumn = "TenantId";

    // The system's own tables, and the record of the deletion itself.
    public static IReadOnlySet<string> KeptTables { get; } = new HashSet<string>(StringComparer.Ordinal)
    {
        "DataDeletions", "DataProtectionKeys", "JobRuns", "PlatformFeedPositions"
    };

    public static IReadOnlyList<OperationsDataDeletionStep> Build(IRelationalModel model)
    {
        ArgumentNullException.ThrowIfNull(model);
        Dictionary<ITable, OperationsDataDeletionStep> steps = new();

        foreach (ITable table in model.Tables.Where(item => !KeptTables.Contains(item.Name)))
        {
            if (table.FindColumn(TenantColumn) is not null)
            {
                steps[table] = new OperationsDataDeletionStep(Name(table), null, null, null, [], SelfLinked(table));
            }
        }

        // A table without the company's id is reached through a parent that has it.
        foreach (ITable table in model.Tables.Where(item => !KeptTables.Contains(item.Name) && !steps.ContainsKey(item)))
        {
            if (table.ForeignKeyConstraints.FirstOrDefault(key => key.Columns.Count == 1 && key.PrincipalTable != table && key.PrincipalTable.FindColumn(TenantColumn) is not null
                    && steps.ContainsKey(key.PrincipalTable)) is { } parent)
            {
                steps[table] = new OperationsDataDeletionStep(Name(table), Name(parent.PrincipalTable), parent.Columns[0].Name, parent.PrincipalColumns[0].Name, [],
                    SelfLinked(table));
            }
        }

        // Order: a dependent before its principal, along every link. A loop of tables is broken by clearing its optional links first
        // (only those: clearing a link that is part of a unique index could make two rows equal).
        List<ITable> pending = steps.Keys.OrderBy(Name, StringComparer.Ordinal).ToList();
        HashSet<IForeignKeyConstraint> cleared = [];
        List<ITable> order = [];

        while (pending.Count > 0)
        {
            ITable? next = pending.FirstOrDefault(principal => !pending.Any(dependent => dependent != principal && Points(dependent, principal, cleared)));

            if (next is not null)
            {
                order.Add(next);
                pending.Remove(next);
                continue;
            }

            List<IForeignKeyConstraint> loop = pending.SelectMany(table => table.ForeignKeyConstraints)
                .Where(key => key.PrincipalTable != key.Table && pending.Contains(key.PrincipalTable) && !cleared.Contains(key) && key.Columns.Count == 1 && key.Columns[0].IsNullable)
                .ToList();

            if (loop.Count == 0)
            {
                throw new InvalidOperationException("The company's tables cannot be ordered for deletion: " + string.Join(", ", pending.Select(Name)));
            }

            cleared.UnionWith(loop);
        }

        return order.Select(table => steps[table] with
        {
            Clears = table.ForeignKeyConstraints.Where(cleared.Contains).Select(key => key.Columns[0].Name).Distinct(StringComparer.Ordinal).ToList()
        }).ToList();
    }

    // The tables that point to a table of the plan from outside it: they would stop the deletion.
    public static IReadOnlyList<string> Outsiders(IRelationalModel model)
    {
        HashSet<string> planned = Build(model).Select(step => step.Table).ToHashSet(StringComparer.Ordinal);
        return model.Tables.Where(table => !planned.Contains(Name(table)))
            .Where(table => table.ForeignKeyConstraints.Any(key => planned.Contains(Name(key.PrincipalTable))))
            .Select(Name).Order(StringComparer.Ordinal).ToList();
    }

    // dependent still points to principal through a link that is not cleared first.
    private static bool Points(ITable dependent, ITable principal, IReadOnlySet<IForeignKeyConstraint> cleared) =>
        dependent.ForeignKeyConstraints.Any(key => key.PrincipalTable == principal && !cleared.Contains(key));

    // A table linked to its own rows is emptied in one statement, so a row and the rows that point to it go together.
    private static bool SelfLinked(ITable table) => table.ForeignKeyConstraints.Any(key => key.PrincipalTable == table);

    private static string Name(ITable table) => (table.Schema ?? "ops") + "." + table.Name;
}
