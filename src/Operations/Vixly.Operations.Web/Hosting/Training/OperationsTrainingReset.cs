using Microsoft.Data.SqlClient;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata;
using Vixly.Operations.Infrastructure.Persistence;

namespace Vixly.Operations.Web.Hosting.Training;

// =========================================================
// FILE: OperationsTrainingReset.cs
//
// PURPOSE:
// Puts a training company back to the start (owner, 2026-11-06, design section 6), before the story is loaded again.
//
// RESPONSIBILITIES:
// - Keep the company, the trainees' staff accounts, roles and rights, its brand and site, its branches and warehouses
// - Clear everything else the company owns in Operations, the fictional staff included
// - Delete only that company's rows, in one transaction: all or nothing
//
// IMPORTANT NOTES:
// - The tables come from the database model, so a new table is cleared without being listed here; the test
//   OperationsTrainingResetTests fails when a table is neither cleared nor kept
// - Rows are deleted in the order the tables depend on each other, found by trying (a table refused for a reference is tried again)
// - The site's own database user may not delete the history (activity, tracking events, warehouse receipts: append-only, global
//   script section 5b). The reset uses its own login, ConnectionStrings:OperationsTrainingReset, set on staging only, with
//   SELECT and DELETE on the ops schema and nothing else (owner, 2026-11-06: no one needs to be near the database to reset).
//   It must be the site's own database. Without it, the site's user is used, which works only where the ban was lifted by hand
//   (build/scripts/sql/one-off/2026-11-06-staging-allow-training-reset.sql, the backup)
// =========================================================
public sealed class OperationsTrainingReset
{
    // Kept: the company's people and rights, its look, its places and set-up rows the story saves again.
    public static readonly IReadOnlySet<string> Kept = new HashSet<string>(StringComparer.Ordinal)
    {
        "Users", "UserAccounts", "UserAuthenticatorApps", "UserRecoveryCodes", "UserSessions", "AccountTokens", "SignInChallenges", "StaffBadges", "StaffPins",
        "DeviceBlocks", "DevicePeople", "Roles", "RoleGrants", "Branches", "Warehouses", "TenantSettings", "TenantBrands", "SiteImages", "SiteTexts", "SiteTestimonials",
        "CountryContacts", "ShippingServiceSetups", "EventReasons", "LabelPrinters", "PrintAgents", "PrintPairings", "CardProviders", "CardReaders", "TextProviders",
        "ApiKeys", "WebhookEndpoints", "ReportSchedules"
    };

    // Not one company's data at all.
    public static readonly IReadOnlySet<string> Shared = new HashSet<string>(StringComparer.Ordinal) { "DataProtectionKeys", "JobRuns", "PlatformFeedPositions" };

    // The fictional staff's own rows go with them, whatever the table.
    private static readonly string[] PersonTables = { "UserAccounts", "UserAuthenticatorApps", "UserRecoveryCodes", "UserSessions", "AccountTokens", "SignInChallenges",
        "StaffBadges", "StaffPins", "DevicePeople", "RoleGrants" };

    private readonly OperationsDbContext _context;

    private readonly Guid _tenantId;

    // The reset's own login (staging only); none: the site's own database user.
    private readonly string? _resetConnection;

    // Owner, 2026-12-10: the progress bar (tables emptied, tables in all).
    private readonly Action<int, int>? _progress;

    public OperationsTrainingReset(OperationsDbContext context, Guid tenantId, Guid byUserId, string? resetConnection = null, Action<int, int>? progress = null)
    {
        _progress = progress;
        _context = context ?? throw new ArgumentNullException(nameof(context));
        _tenantId = tenantId;
        _ = byUserId;
        _resetConnection = string.IsNullOrWhiteSpace(resetConnection) ? null : resetConnection;
    }

    // Each table to clear and the statement that clears this company's rows from it.
    public static IReadOnlyList<(string Table, string Sql)> Plan(IModel model)
    {
        ArgumentNullException.ThrowIfNull(model);
        List<(string Table, string Sql)> plan = new();

        foreach (IEntityType entity in model.GetEntityTypes().Where(item => !item.IsOwned() && item.GetTableName() is not null)
            .GroupBy(item => item.GetTableName()!).Select(group => group.First()))
        {
            string table = entity.GetTableName()!;

            if (Kept.Contains(table) || Shared.Contains(table))
            {
                continue;
            }

            StoreObjectIdentifier store = StoreObjectIdentifier.Table(table, entity.GetSchema());
            string name = Quote(entity.GetSchema()) + "." + Quote(table);

            if (entity.FindProperty("TenantId") is { } tenant)
            {
                plan.Add((table, "DELETE FROM " + name + " WHERE " + Quote(tenant.GetColumnName(store)!) + " = @tenant"));
                continue;
            }

            // A row with no company of its own belongs to the row it points to.
            IForeignKey? owner = entity.GetForeignKeys().FirstOrDefault(key => key.PrincipalEntityType.FindProperty("TenantId") is not null && key.Properties.Count == 1);

            if (owner is null)
            {
                throw new InvalidOperationException("Training reset: " + table + " has no company and points to none; keep it, share it or clear it.");
            }

            IEntityType principal = owner.PrincipalEntityType;
            StoreObjectIdentifier principalStore = StoreObjectIdentifier.Table(principal.GetTableName()!, principal.GetSchema());
            plan.Add((table, "DELETE FROM " + name + " WHERE " + Quote(owner.Properties[0].GetColumnName(store)!) + " IN (SELECT " +
                Quote(owner.PrincipalKey.Properties[0].GetColumnName(principalStore)!) + " FROM " + Quote(principal.GetSchema()) + "." + Quote(principal.GetTableName()!) +
                " WHERE " + Quote(principal.FindProperty("TenantId")!.GetColumnName(principalStore)!) + " = @tenant)"));
        }

        return plan;
    }

    // Owner, 2026-12-10: a load that stopped part way leaves set-up rows (shelves...) in a company that still looks empty;
    // the next load empties those first instead of meeting them. Read with the site's own user (SELECT only).
    public async Task<bool> HasLeftoversAsync(CancellationToken cancellationToken)
    {
        IEntityType users = _context.Model.GetEntityTypes().Single(item => item.GetTableName() == "Users" && !item.IsOwned());
        IEnumerable<string> checks = Plan(_context.Model).Select(item => "SELECT TOP (1) 1 AS [Value] FROM " + item.Sql["DELETE FROM ".Length..])
            .Append("SELECT TOP (1) 1 AS [Value] FROM " + Quote(users.GetSchema()) + ".[Users] WHERE [TenantId] = @tenant AND [Email] LIKE '%@" + OperationsTrainingSteps.Domain + "'");

        foreach (string sql in checks)
        {
            if (await _context.Database.SqlQueryRaw<int>(sql, new SqlParameter("@tenant", _tenantId)).AnyAsync(cancellationToken))
            {
                return true;
            }
        }

        return false;
    }

    public async Task RunAsync(CancellationToken cancellationToken)
    {
        List<(string Table, string Sql)> pending = Plan(_context.Model).ToList();
        IEntityType users = _context.Model.GetEntityTypes().Single(item => item.GetTableName() == "Users" && !item.IsOwned());
        string schema = Quote(users.GetSchema());
        string fictional = "SELECT [Id] FROM " + schema + ".[Users] WHERE [TenantId] = @tenant AND [Email] LIKE '%@" + OperationsTrainingSteps.Domain + "'";

        // The fictional staff and what is theirs, after the rest (their names are on the rest).
        foreach (string table in PersonTables.Where(table => _context.Model.GetEntityTypes().Any(item => item.GetTableName() == table)))
        {
            IEntityType entity = _context.Model.GetEntityTypes().First(item => item.GetTableName() == table);
            string column = entity.FindProperty("UserId") is not null ? "UserId" : entity.FindProperty("PersonId") is not null ? "PersonId" : string.Empty;

            if (column.Length > 0)
            {
                pending.Add((table + " (fictional staff)", "DELETE FROM " + Quote(entity.GetSchema()) + "." + Quote(table) + " WHERE [" + column + "] IN (" + fictional + ")"));
            }
        }

        pending.Add(("Users (fictional staff)", "DELETE FROM " + schema + ".[Users] WHERE [Id] IN (" + fictional + ")"));

        if (_resetConnection is null)
        {
            await using Microsoft.EntityFrameworkCore.Storage.IDbContextTransaction own = await _context.Database.BeginTransactionAsync(cancellationToken);
            await DeleteAsync(pending, (sql, ct) => _context.Database.ExecuteSqlRawAsync(sql, new[] { new SqlParameter("@tenant", _tenantId) }, ct), false, cancellationToken);
            await own.CommitAsync(cancellationToken);
            return;
        }

        await using SqlConnection connection = new(_resetConnection);

        try
        {
            await connection.OpenAsync(cancellationToken);
        }
        catch (SqlException)
        {
            throw new OperationsTrainingStopped("reset", OperationsTrainingErrors.ResetLoginFailed.Code);
        }

        // The same database as the site's, or nothing is touched.
        if (!string.Equals(connection.Database, _context.Database.GetDbConnection().Database, StringComparison.OrdinalIgnoreCase))
        {
            throw new OperationsTrainingStopped("reset", OperationsTrainingErrors.ResetOtherDatabase.Code);
        }

        await using SqlTransaction transaction = (SqlTransaction)await connection.BeginTransactionAsync(cancellationToken);
        await DeleteAsync(pending, async (sql, ct) =>
        {
            await using SqlCommand command = new(sql, connection, transaction);
            command.Parameters.Add(new SqlParameter("@tenant", _tenantId));
            return await command.ExecuteNonQueryAsync(ct);
        }, true, cancellationToken);
        await transaction.CommitAsync(cancellationToken);
    }

    // Deletes in the order the references allow; a ban on deleting stops the reset, in words.
    private async Task DeleteAsync(List<(string Table, string Sql)> pending, Func<string, CancellationToken, Task<int>> run, bool ownLogin,
        CancellationToken cancellationToken)
    {
        int total = pending.Count;
        int emptied = 0;
        _progress?.Invoke(0, total);

        while (pending.Count > 0)
        {
            List<(string Table, string Sql)> refused = new();

            foreach ((string table, string sql) in pending)
            {
                try
                {
                    await run(sql, cancellationToken);
                    _progress?.Invoke(++emptied, total);
                }
                catch (SqlException exception) when (exception.Number == 547)
                {
                    refused.Add((table, sql));
                }
                catch (SqlException exception) when (exception.Number == 229)
                {
                    throw new OperationsTrainingStopped("reset " + table, ownLogin ? OperationsTrainingErrors.ResetLoginRefused.Code : OperationsTrainingErrors.ResetNotAllowed.Code);
                }
            }

            if (refused.Count == pending.Count)
            {
                throw new OperationsTrainingStopped("reset " + string.Join(", ", refused.Select(item => item.Table)), "still referenced");
            }

            pending = refused;
        }
    }

    private static string Quote(string? name) => "[" + (name ?? "dbo").Replace("]", "]]", StringComparison.Ordinal) + "]";
}
