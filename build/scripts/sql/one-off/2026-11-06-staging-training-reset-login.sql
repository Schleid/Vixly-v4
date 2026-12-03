/* =========================================================
   FILE: 2026-11-06-staging-training-reset-login.sql

   PURPOSE:
   Creates the login the training data reset uses on STAGING, so a reset needs nobody near the database
   (owner, 2026-11-06: "keep access to the db as limited as possible ... a setting that we enable which allow
   data to be reset without having someone near the db").

   WHY:
   The site's own database user may never delete the history (activity, tracking events, warehouse receipts:
   append-only, global script section 5b). The training reset must clear a training company completely. It
   now uses its own login for that, given in one setting on the staging Operations Web site:
   ConnectionStrings__OperationsTrainingReset.

   WHAT IT CREATES (on the database you run it in):
   - A SQL login vixly_training_reset (server level) with the password you give, or a new password if it exists.
   - Its user in this database, with SELECT and DELETE on the ops schema. Nothing else: it cannot add or change
     a row, and it cannot see Control (platform) or the customer portal (customer) data.

   HOW TO USE (SSMS, once, by the person who manages the staging server):
   1. Choose the database the STAGING Operations site uses (the Database= of its connection string).
   2. Type a long password in @Password below (20 characters or more). Do not save the script with it.
   3. Run it. It prints the connection string to set, without the password.
   4. On the staging Operations Web site, add the environment variable ConnectionStrings__OperationsTrainingReset
      with that connection string and the password, the same way as the site's other secrets (never in
      web.config). Recycle the site.
   5. Optional, to make staging match production again: run 2026-11-06-staging-allow-training-reset.sql with
      @Mode = 'restore'. The site's user is then banned from deleting the history again; the reset no longer
      needs it.
   From then on, Settings -> Training data -> Reset works with nobody near the database.

   IMPORTANT NOTES:
   - Never on production: the training data does not exist there. The script refuses the production database
     (db_ac936e_vixlyv4).
   - The server must accept SQL Server logins (mixed mode). Check: SELECT SERVERPROPERTY('IsIntegratedSecurityOnly')
     (0 = mixed mode, fine; 1 = Windows sign-in only). On a Windows-only server the login is created but can never
     sign in, and the reset stops with "The reset login could not connect". Then either turn on mixed mode (server
     Properties -> Security; restart the SQL Server service; make sure sa is disabled or has a strong password), or
     keep using 2026-11-06-staging-allow-training-reset.sql. A Windows account does NOT work instead: the reset runs
     inside the site, so Integrated Security would connect as the site's own identity, the one banned from deleting.
   - Running it again changes the password (step 4 again) and keeps the rights as they are.
   ========================================================= */

SET NOCOUNT ON;

DECLARE @Password nvarchar(128) = N'';   -- type it here, run, then remove it

IF DB_NAME() = N'db_ac936e_vixlyv4'
BEGIN
    RAISERROR(N'This is the production database (%s). The training reset login is for staging only: nothing was changed.', 16, 1, N'db_ac936e_vixlyv4');
    RETURN;
END

DECLARE @Database sysname = DB_NAME();

IF SCHEMA_ID(N'ops') IS NULL
BEGIN
    RAISERROR(N'This database (%s) has no ops schema: it is not a Vixly V4 database. Nothing was changed.', 16, 1, @Database);
    RETURN;
END

IF LEN(@Password) < 20
BEGIN
    RAISERROR(N'Type a password of 20 characters or more in @Password. Nothing was changed.', 16, 1);
    RETURN;
END

DECLARE @Sql nvarchar(max);

IF SUSER_ID(N'vixly_training_reset') IS NULL
BEGIN
    SET @Sql = N'CREATE LOGIN [vixly_training_reset] WITH PASSWORD = ' + QUOTENAME(@Password, '''') + N', CHECK_POLICY = ON, CHECK_EXPIRATION = OFF, DEFAULT_DATABASE = ' + QUOTENAME(DB_NAME()) + N';';
    EXEC sys.sp_executesql @Sql;
    PRINT N'Login vixly_training_reset created.';
END
ELSE
BEGIN
    SET @Sql = N'ALTER LOGIN [vixly_training_reset] WITH PASSWORD = ' + QUOTENAME(@Password, '''') + N';';
    EXEC sys.sp_executesql @Sql;
    PRINT N'Login vixly_training_reset exists: its password was changed.';
END

IF DATABASE_PRINCIPAL_ID(N'vixly_training_reset') IS NULL
BEGIN
    CREATE USER [vixly_training_reset] FOR LOGIN [vixly_training_reset];
    PRINT N'User vixly_training_reset created in ' + DB_NAME() + N'.';
END

GRANT SELECT, DELETE ON SCHEMA::[ops] TO [vixly_training_reset];
PRINT N'vixly_training_reset may read and delete in the ops schema of ' + DB_NAME() + N', nothing else.';

PRINT N'';
PRINT N'Set this on the staging Operations Web site, as the environment variable ConnectionStrings__OperationsTrainingReset (with your password):';
PRINT N'Server=' + @@SERVERNAME + N';Database=' + DB_NAME() + N';User Id=vixly_training_reset;Password=<the password>;Encrypt=True;TrustServerCertificate=True';
PRINT N'(Use the same Server= as the site''s own connection string if the server is reached by another name.)';

-- What vixly_training_reset may do now.
SELECT permission.class_desc AS [On], ISNULL(SCHEMA_NAME(permission.major_id), N'') AS [Schema], permission.permission_name AS [Permission], permission.state_desc AS [State]
FROM sys.database_permissions AS permission
WHERE permission.grantee_principal_id = DATABASE_PRINCIPAL_ID(N'vixly_training_reset')
ORDER BY [On], [Schema], [Permission];
