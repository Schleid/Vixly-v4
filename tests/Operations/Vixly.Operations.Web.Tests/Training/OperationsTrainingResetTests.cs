using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata;
using Vixly.Operations.Infrastructure.Persistence;
using Vixly.Operations.Web.Hosting.Training;

namespace Vixly.Operations.Web.Tests;

// =========================================================
// FILE: OperationsTrainingResetTests.cs
//
// PURPOSE:
// Proves the training reset forgets no table (owner, 2026-11-06, design section 6).
//
// RESPONSIBILITIES:
// - Every table is cleared, kept or shared; a new table that is none of them fails the build
// - Every table named as kept or shared still exists
//
// IMPORTANT NOTES:
// - The database model only: no database needed
// =========================================================
public sealed class OperationsTrainingResetTests
{
    [Fact]
    public void EveryTable_IsClearedKeptOrShared()
    {
        IModel model = Model();
        IReadOnlyList<(string Table, string Sql)> plan = OperationsTrainingReset.Plan(model);
        HashSet<string> tables = model.GetEntityTypes().Where(item => !item.IsOwned() && item.GetTableName() is not null).Select(item => item.GetTableName()!).ToHashSet();

        foreach (string table in tables)
        {
            Assert.True(plan.Any(item => item.Table == table) || OperationsTrainingReset.Kept.Contains(table) || OperationsTrainingReset.Shared.Contains(table), table);
        }

        // Owned rows (a user's account, a site's texts) go with their owner.
        HashSet<string> all = model.GetEntityTypes().Where(item => item.GetTableName() is not null).Select(item => item.GetTableName()!).ToHashSet();
        Assert.All(OperationsTrainingReset.Kept.Concat(OperationsTrainingReset.Shared), table => Assert.Contains(table, all));
        Assert.All(plan, item => Assert.Contains("@tenant", item.Sql, StringComparison.Ordinal));
        Assert.Contains(plan, item => item.Table == "Shipments");
        Assert.DoesNotContain(plan, item => item.Table is "Users" or "Warehouses" or "Roles");
    }

    private static IModel Model()
    {
        DbContextOptions<OperationsDbContext> options = new DbContextOptionsBuilder<OperationsDbContext>()
            .UseSqlServer("Server=127.0.0.1,1;Database=None;User Id=none;Password=none;TrustServerCertificate=True").Options;
        using OperationsDbContext context = new(options, new OperationsTenantScope());
        return context.Model;
    }
}
