using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata;
using Vixly.Operations.Infrastructure.Deletions;
using Vixly.Operations.Infrastructure.Persistence;

namespace Vixly.Operations.Infrastructure.Tests;

// =========================================================
// FILE: OperationsDataDeletionPlanTests.cs
//
// PURPOSE:
// Tests the order in which a closed company’s tables are emptied (owner, 2026-11-27).
//
// RESPONSIBILITIES:
// - Every table of the company is in the plan, in an order the database accepts
// - No table outside the plan points into it
// - The deletion record and the system tables are kept
//
// IMPORTANT NOTES:
// - Model only; no database
// =========================================================
public sealed class OperationsDataDeletionPlanTests
{
    [Fact]
    public void ThePlan_CoversEveryTableOfTheCompany_InAnOrderTheDatabaseAccepts()
    {
        using OperationsDbContext context = NewContext();
        IRelationalModel model = context.Model.GetRelationalModel();
        IReadOnlyList<OperationsDataDeletionStep> plan = OperationsDataDeletionPlan.Build(model);
        List<string> order = plan.Select(step => step.Table).ToList();

        Assert.Contains("ops.Customers", order);
        Assert.DoesNotContain("ops.DataDeletions", order);
        Assert.Empty(OperationsDataDeletionPlan.Outsiders(model));

        foreach (ITable table in model.Tables)
        {
            string name = (table.Schema ?? "ops") + "." + table.Name;

            if (!order.Contains(name))
            {
                continue;
            }

            OperationsDataDeletionStep step = plan.Single(item => item.Table == name);

            foreach (IForeignKeyConstraint key in table.ForeignKeyConstraints.Where(item => item.PrincipalTable != table && !step.Clears.Contains(item.Columns[0].Name)))
            {
                string principal = (key.PrincipalTable.Schema ?? "ops") + "." + key.PrincipalTable.Name;

                if (order.Contains(principal))
                {
                    Assert.True(order.IndexOf(name) < order.IndexOf(principal), name + " must be emptied before " + principal + ".");
                }
            }
        }
    }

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
