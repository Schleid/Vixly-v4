/* =========================================================
   FILE: 2026-11-06-staging-allow-training-reset.sql

   PURPOSE:
   Lets the training data reset work on STAGING (owner, 2026-11-06: "2. for now, put it in the repository
   then if everything works fine no more error we build 1 as the final solutions while keep 2 as a backup").

   WHY:
   The global script makes three history tables append-only for the Operations app's database user: the
   activity history (AuditEntries), the parcel tracking events (TrackingEvents) and the warehouse receipts
   (WarehouseReceipts). The app may add to them, never delete. The training reset clears a training company
   completely, those rows included, so it is refused:
   "The DELETE permission was denied on the object 'AuditEntries'".

   WHAT IT DOES:
   - @Mode = 'show'    : (default) changes nothing. Shows the database it runs in, every database user
                         banned from deleting in those three tables, and who may write in the ops schema.
   - @Mode = 'allow'   : removes the DELETE ban from every database user that has it on those three tables.
                         The UPDATE ban stays: nothing can be changed once written.
   - @Mode = 'restore' : puts the DELETE ban back on every database user that may write in the ops schema
                         (the Operations app's user), as the global script does.

   HOW TO USE (SSMS, on the STAGING database only):
   1. Choose the database the STAGING Operations site uses (the Database= of its connection string; your
      own development database may have the same name on another server).
   2. Run it as it is. "Banned from deleting" must list a user: that is the staging site's database user.
      If it lists nobody, this is not the database the staging site uses: nothing to do here.
   3. Set @Mode = 'allow' and run it again.
   4. In Operations: Settings -> Training data -> Reset training data (type the company's address).
   5. Optional: @Mode = 'restore' makes staging match production again. A reset then needs step 3 again.

   IMPORTANT NOTES:
   - Never on production. The script refuses the production database (db_ac936e_vixlyv4).
   - The next run of the global script (vixly-v4-database.sql, section 5b) puts the ban back by itself:
     run this script with @Mode = 'allow' again before the next reset.
   - The backup since 2026-11-06 (release notes section 62): the reset now uses its own login
     (ConnectionStrings__OperationsTrainingReset, made by 2026-11-06-staging-training-reset-login.sql), so the
     app's user keeps every ban. Use this script only while that login is not set up.
   ========================================================= */

SET NOCOUNT ON;

DECLARE @Mode nvarchar(10) = N'show';   -- 'show', 'allow' or 'restore'

IF DB_NAME() = N'db_ac936e_vixlyv4'
BEGIN
    RAISERROR(N'This is the production database (%s). This script is for staging only: nothing was changed.', 16, 1, N'db_ac936e_vixlyv4');
    RETURN;
END

IF @Mode NOT IN (N'show', N'allow', N'restore')
BEGIN
    RAISERROR(N'@Mode must be ''show'', ''allow'' or ''restore''. Nothing was changed.', 16, 1);
    RETURN;
END

DECLARE @Tables TABLE (Name sysname PRIMARY KEY);
INSERT INTO @Tables (Name) VALUES (N'AuditEntries'), (N'TrackingEvents'), (N'WarehouseReceipts');

DECLARE @Sql nvarchar(max) = N'';

IF @Mode = N'allow'
BEGIN
    SELECT @Sql += N'REVOKE DELETE ON OBJECT::[ops].' + QUOTENAME(OBJECT_NAME(permission.major_id)) + N' TO ' + QUOTENAME(grantee.name) + N';' + CHAR(10)
    FROM sys.database_permissions AS permission
    JOIN sys.database_principals  AS grantee ON grantee.principal_id = permission.grantee_principal_id
    WHERE permission.class = 1
      AND permission.permission_name = N'DELETE'
      AND permission.state = 'D'
      AND OBJECT_SCHEMA_NAME(permission.major_id) = N'ops'
      AND OBJECT_NAME(permission.major_id) IN (SELECT Name FROM @Tables);

    IF @Sql = N''
        PRINT N'Nobody is banned from deleting in ' + DB_NAME() + N'. If the reset is still refused, the staging site uses another database: check the Database= of its connection string.';
    ELSE
    BEGIN
        EXEC sys.sp_executesql @Sql;
        PRINT N'Allowed in ' + DB_NAME() + N': the training reset may now clear the three history tables. The UPDATE ban stays.';
    END
END

IF @Mode = N'restore'
BEGIN
    SELECT @Sql += N'DENY DELETE ON OBJECT::[ops].' + QUOTENAME(t.Name) + N' TO ' + QUOTENAME(grantee.name) + N';' + CHAR(10)
    FROM sys.database_permissions AS permission
    JOIN sys.database_principals  AS grantee ON grantee.principal_id = permission.grantee_principal_id
    CROSS JOIN @Tables AS t
    WHERE permission.class = 3
      AND permission.major_id = SCHEMA_ID(N'ops')
      AND permission.permission_name = N'DELETE'
      AND permission.state IN ('G', 'W')
      AND grantee.name <> N'dbo';

    IF @Sql = N''
        PRINT N'Nobody in ' + DB_NAME() + N' is given DELETE on the ops schema: nothing to ban (the site uses the database''s own user).';
    ELSE
    BEGIN
        EXEC sys.sp_executesql @Sql;
        PRINT N'Restored in ' + DB_NAME() + N': the three history tables are append-only again, as on production.';
    END
END

PRINT N'Database: ' + DB_NAME() + N' on ' + @@SERVERNAME;

-- Banned from deleting (or changing) in the three tables, and allowed by the schema.
SELECT N'Banned' AS [Kind], grantee.name AS [Database user], OBJECT_NAME(permission.major_id) AS [Table], permission.permission_name AS [Permission]
FROM sys.database_permissions AS permission
JOIN sys.database_principals  AS grantee ON grantee.principal_id = permission.grantee_principal_id
WHERE permission.class = 1
  AND permission.state = 'D'
  AND OBJECT_SCHEMA_NAME(permission.major_id) = N'ops'
  AND OBJECT_NAME(permission.major_id) IN (SELECT Name FROM @Tables)
UNION ALL
SELECT N'Writes in ops', grantee.name, N'(whole ops schema)', permission.permission_name
FROM sys.database_permissions AS permission
JOIN sys.database_principals  AS grantee ON grantee.principal_id = permission.grantee_principal_id
WHERE permission.class = 3
  AND permission.major_id = SCHEMA_ID(N'ops')
  AND permission.permission_name = N'DELETE'
  AND permission.state IN ('G', 'W')
ORDER BY [Kind], [Database user], [Table], [Permission];
