using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata;
using Microsoft.Extensions.Localization;
using Microsoft.Extensions.Logging.Abstractions;
using Microsoft.Extensions.Options;
using Vixly.Operations.Infrastructure.Exports;
using Vixly.Operations.Infrastructure.Persistence;
using Vixly.Operations.Resources;

namespace Vixly.Operations.Infrastructure.Tests;

// =========================================================
// FILE: OperationsDataExportRulesTests.cs
//
// PURPOSE:
// Proves the company data export never lets a secret out and misses no table (owner, 2026-11-26).
//
// RESPONSIBILITIES:
// - Every column whose name looks secret is either left out or marked safe, so a new one needs a decision
// - Every name in the lists exists in the model
// - Every table without the company id is skipped or read through its parent
// - No exported table holds a left-out column
//
// IMPORTANT NOTES:
// - Builds the model only; no database
// =========================================================
public sealed class OperationsDataExportRulesTests
{
    [Fact]
    public void EverySecretLookingColumn_IsLeftOutOrMarkedSafe()
    {
        using OperationsDbContext context = NewContext();
        List<string> undecided = [];

        foreach (ITable table in context.Model.GetRelationalModel().Tables.Where(item => !OperationsDataExportRules.SkippedTables.Contains(item.Name)))
        {
            foreach (IColumn column in table.Columns.Where(item => OperationsDataExportRules.LooksSecret(item.Name)))
            {
                string name = table.Name + "." + column.Name;

                if (!OperationsDataExportRules.LeftOutColumns.Contains(name) && !OperationsDataExportRules.SafeColumns.Contains(name))
                {
                    undecided.Add(name);
                }
            }
        }

        Assert.Empty(undecided);
    }

    [Fact]
    public void EveryListedName_ExistsInTheModel()
    {
        using OperationsDbContext context = NewContext();
        IRelationalModel model = context.Model.GetRelationalModel();
        HashSet<string> tables = model.Tables.Select(table => table.Name).ToHashSet(StringComparer.Ordinal);
        HashSet<string> columns = model.Tables.SelectMany(table => table.Columns.Select(column => table.Name + "." + column.Name)).ToHashSet(StringComparer.Ordinal);

        List<string> unknown = OperationsDataExportRules.SkippedTables.Where(name => !tables.Contains(name))
            .Concat(OperationsDataExportRules.LeftOutColumns.Where(name => !columns.Contains(name)))
            .Concat(OperationsDataExportRules.SafeColumns.Where(name => !columns.Contains(name))).ToList();

        Assert.Empty(unknown);
    }

    [Fact]
    public void EveryTable_IsExportedOrSkipped_AndNoLeftOutColumnLeaves()
    {
        using OperationsDbContext context = NewContext();
        IReadOnlyList<OperationsDataExportWriter.ExportTable> exported = Writer(context).Tables();
        HashSet<string> names = exported.Select(table => table.Name).ToHashSet(StringComparer.Ordinal);

        List<string> missed = context.Model.GetRelationalModel().Tables
            .Where(table => !OperationsDataExportRules.SkippedTables.Contains(table.Name) && !names.Contains(table.Name))
            .Select(table => table.Name).ToList();

        Assert.Empty(missed);
        Assert.Contains(exported, table => table.Name == "BillAllocations" && table.Parent is { Table: "Bills" });
        Assert.DoesNotContain(exported, table => table.Columns.Any(column => OperationsDataExportRules.LeftOutColumns.Contains(table.Name + "." + column)));
        Assert.DoesNotContain(exported, table => table.Columns.Count == 0);
        Assert.Contains(exported, table => table.Name == "Customers" && !table.Columns.Contains("PasswordHash") && table.Columns.Contains("Id"));
    }

    private static OperationsDataExportWriter Writer(OperationsDbContext context) =>
        new(context, new StringLocalizer<OperationsText>(new ResourceManagerStringLocalizerFactory(Options.Create(new LocalizationOptions()), NullLoggerFactory.Instance)));

    private static OperationsDbContext NewContext()
    {
        OperationsTenantScope scope = new();
        scope.EnterSystem();
        DbContextOptions<OperationsDbContext> options = new DbContextOptionsBuilder<OperationsDbContext>()
            .UseSqlServer("Server=placeholder;Database=Model;Integrated Security=true")
            .Options;

        return new OperationsDbContext(options, scope);
    }
}
