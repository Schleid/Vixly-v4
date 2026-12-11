/* =========================================================
   FILE: 2026-11-06-remove-test-registrations.sql

   PURPOSE:
   Removes the companies made by test registrations on the public site (owner, 2026-11-06: "I am going to
   perform some fake registration to confirm everything works as intended I will therefore need a cleanup
   script since I will testing production env"; "let the script delete registration based on TenantCode
   and TenantID so we can be sure no error goes through").

   HOW TO USE (SSMS, against the Vixly V4 database: db_ac936e_vixlyv4 on production):
   1. Register with owner emails you can recognise, for example strangley+vxtest1@gmail.com,
      strangley+vxtest2@gmail.com (Gmail delivers them all to strangley@gmail.com).
   2. Run this script as it is. It changes nothing: it LISTS every company made by a registration (newest
      first) with its code and id, and the registrations that never became a company (the email was never
      confirmed) with their registration id.
   3. In section 0, copy the code AND the id of each test company into @Companies, and the registration id
      AND the owner email of each unconfirmed test registration into @Registrations. Both values of a line
      must belong to the same company (or registration), or nothing is removed.
   4. Run it again: it SHOWS what it would remove, table by table, and still changes nothing.
      Check "Refused" is empty.
   5. Set @Delete = 1 and run it again. Then delete the folders it lists under the Operations files root
      (OperationsFiles:Root), if they exist (only when a logo, photo or document was uploaded).

   WHAT IS REMOVED, for each company given (everything, in Control and in Operations):
   - Its registrations, their links and its company address (free to use again)
   - The company in Control: contacts, tags, subscription, invoices and their lines, payments, card and
     Zelle records, devices and licences, terms acceptances, notes, history, events
   - All of its Operations data: staff, settings, branches, warehouses, customers, shipments, everything
   - Its waiting messages (emails and notices not yet sent), and the contact-form requests sent from the
     owner emails of the registrations removed

   WHAT STAYS:
   - Control's own activity history (platform.AuditEntries): who did what stays on record, by design
   - Number sequences: an invoice number given to a test invoice is not given again (a gap in numbering)
   - Promotion and offer use counts, if a test used a promotion code or an offer
   - Anything outside the database: Stripe (customers, payments), emails already delivered

   SAFETY:
   - Removes only what is named twice: a company by its code and its id, a registration by its id and its
     owner email. A line whose two values do not belong together is refused.
   - Refuses a company that Control staff created (only self-registrations), and more than @MaxCompanies.
   - Refuses a company with money on record (a payment, a card transaction or a Zelle claim) unless
     @IncludeMoney = 1: refund it in Stripe (or decline the Zelle claim) first, then set it.
   - Refuses when the database has a table this script does not know: ask for a new version then.
   - One transaction: all or nothing.
   ========================================================= */
SET NOCOUNT ON;
SET XACT_ABORT OFF; -- a delete refused for a reference is tried again after the rows that point to it
SET QUOTED_IDENTIFIER ON;
SET ANSI_NULLS ON;

-- =========================================================
-- 0. SETTINGS (edit here only)
-- =========================================================
-- The test companies, copied from the first list: code and id of the same company, one line each.
DECLARE @Companies TABLE (TenantCode nvarchar(50) NOT NULL, TenantId uniqueidentifier NOT NULL);
-- INSERT INTO @Companies (TenantCode, TenantId) VALUES
--     (N'paste the code', 'paste the id'),
--     (N'paste the code', 'paste the id');

-- The test registrations that never became a company, from the second list: registration id and owner email.
DECLARE @Registrations TABLE (RegistrationId uniqueidentifier NOT NULL, OwnerEmail nvarchar(320) NOT NULL);
-- INSERT INTO @Registrations (RegistrationId, OwnerEmail) VALUES
--     ('paste the registration id', N'paste the owner email');

-- 1 = also remove companies with a payment, card transaction or Zelle claim (refund them first).
DECLARE @IncludeMoney bit = 0;
-- 0 = show only; 1 = remove.
DECLARE @Delete bit = 0;
-- Never more companies and registrations than this in one run.
DECLARE @MaxCompanies int = 10;

-- =========================================================
-- 1. NOTHING GIVEN YET: THE LISTS TO CHOOSE FROM
-- =========================================================
IF NOT EXISTS (SELECT 1 FROM @Companies) AND NOT EXISTS (SELECT 1 FROM @Registrations)
BEGIN
    SELECT t.[TenantCode] AS [Company code], t.[Id] AS [Company id], t.[CurrentSlug] AS [Company address],
           ISNULL(t.[TradingName], t.[LegalName]) AS [Company name],
           (SELECT STRING_AGG(r.[OwnerEmail], N', ') FROM [platform].[TenantRegistrations] AS r WHERE r.[PlatformTenantId] = t.[Id]) AS [Owner email],
           CASE t.[Status] WHEN 0 THEN N'Draft' WHEN 1 THEN N'Pending activation' WHEN 2 THEN N'Active' WHEN 3 THEN N'Suspended'
                WHEN 4 THEN N'Deactivated' WHEN 5 THEN N'Banned' ELSE CONVERT(nvarchar(10), t.[Status]) END AS [Status],
           CASE WHEN EXISTS (SELECT 1 FROM [platform].[Payments] AS p INNER JOIN [platform].[Invoices] AS i ON i.[Id] = p.[PlatformInvoiceId] WHERE i.[PlatformTenantId] = t.[Id])
                  OR EXISTS (SELECT 1 FROM [platform].[CardTransactions] AS c WHERE c.[PlatformTenantId] = t.[Id])
                  OR EXISTS (SELECT 1 FROM [platform].[ZelleClaims] AS z WHERE z.[PlatformTenantId] = t.[Id])
                THEN N'Yes' ELSE N'No' END AS [Money on record],
           t.[CreatedUtc] AS [Created (UTC)]
    FROM [platform].[Tenants] AS t
    WHERE t.[Origin] = 0
    ORDER BY t.[CreatedUtc] DESC;

    SELECT r.[Id] AS [Registration id], r.[OwnerEmail] AS [Owner email], r.[Slug] AS [Company address asked], r.[OwnerName] AS [Owner],
           CASE r.[Status] WHEN 0 THEN N'Waiting for the email' WHEN 6 THEN N'Cancelled' WHEN 7 THEN N'Expired' ELSE CONVERT(nvarchar(10), r.[Status]) END AS [Registration],
           r.[CreatedUtc] AS [Registered (UTC)]
    FROM [platform].[TenantRegistrations] AS r
    WHERE r.[PlatformTenantId] IS NULL
    ORDER BY r.[CreatedUtc] DESC;

    PRINT N'Nothing given in section 0: these are the lists to choose from. Nothing was changed.';
    RETURN;
END;

-- =========================================================
-- 2. WHAT WAS GIVEN BELONGS TOGETHER
-- =========================================================
DECLARE @Refused TABLE (Reason nvarchar(500));

IF OBJECT_ID(N'tempdb..#Registrations') IS NOT NULL DROP TABLE #Registrations;
IF OBJECT_ID(N'tempdb..#Tenants') IS NOT NULL DROP TABLE #Tenants;
IF OBJECT_ID(N'tempdb..#Plan') IS NOT NULL DROP TABLE #Plan;
IF OBJECT_ID(N'tempdb..#UsedKeys') IS NOT NULL DROP TABLE #UsedKeys;
CREATE TABLE #Registrations (Id uniqueidentifier PRIMARY KEY, PlatformTenantId uniqueidentifier NULL);
CREATE TABLE #Tenants (Id uniqueidentifier PRIMARY KEY);

INSERT INTO @Refused
SELECT N'No company has both the code ' + c.[TenantCode] + N' and the id ' + CONVERT(nvarchar(36), c.[TenantId]) + N'.'
FROM @Companies AS c
WHERE NOT EXISTS (SELECT 1 FROM [platform].[Tenants] AS t WHERE t.[Id] = c.[TenantId] AND t.[TenantCode] = LTRIM(RTRIM(c.[TenantCode])));

INSERT INTO @Refused
SELECT N'Company ' + t.[TenantCode] + N' (' + ISNULL(t.[CurrentSlug], N'') + N') was created by Control staff, not by a registration.'
FROM [platform].[Tenants] AS t
INNER JOIN @Companies AS c ON c.[TenantId] = t.[Id]
WHERE t.[Origin] <> 0;

INSERT INTO @Refused
SELECT N'No registration has both the id ' + CONVERT(nvarchar(36), g.[RegistrationId]) + N' and the owner email ' + g.[OwnerEmail] + N'.'
FROM @Registrations AS g
WHERE NOT EXISTS (SELECT 1 FROM [platform].[TenantRegistrations] AS r WHERE r.[Id] = g.[RegistrationId] AND r.[OwnerEmail] = LTRIM(RTRIM(g.[OwnerEmail])));

INSERT INTO @Refused
SELECT N'Registration ' + CONVERT(nvarchar(36), r.[Id]) + N' became company ' + t.[TenantCode] + N': give that company in @Companies instead.'
FROM [platform].[TenantRegistrations] AS r
INNER JOIN @Registrations AS g ON g.[RegistrationId] = r.[Id]
INNER JOIN [platform].[Tenants] AS t ON t.[Id] = r.[PlatformTenantId];

IF (SELECT COUNT(DISTINCT [TenantId]) FROM @Companies) + (SELECT COUNT(DISTINCT [RegistrationId]) FROM @Registrations) > @MaxCompanies
    INSERT INTO @Refused VALUES (N'More than ' + CONVERT(nvarchar(10), @MaxCompanies) + N' companies and registrations given (raise @MaxCompanies if that is right).');

IF NOT EXISTS (SELECT 1 FROM @Refused)
BEGIN
    INSERT INTO #Tenants (Id) SELECT DISTINCT [TenantId] FROM @Companies;

    INSERT INTO #Registrations (Id, PlatformTenantId)
    SELECT r.[Id], r.[PlatformTenantId]
    FROM [platform].[TenantRegistrations] AS r
    WHERE r.[PlatformTenantId] IN (SELECT [Id] FROM #Tenants)
       OR r.[Id] IN (SELECT [RegistrationId] FROM @Registrations);
END;

-- Money on record.
DECLARE @Money TABLE (TenantCode nvarchar(50), Kind nvarchar(30), Amount decimal(18, 2), Currency nvarchar(10), StatusCode int, AtUtc datetimeoffset NULL);

INSERT INTO @Money
SELECT t.[TenantCode], N'Payment', p.[Amount], i.[CurrencyCode], p.[Status], p.[ReceivedUtc]
FROM [platform].[Payments] AS p
INNER JOIN [platform].[Invoices] AS i ON i.[Id] = p.[PlatformInvoiceId]
INNER JOIN [platform].[Tenants] AS t ON t.[Id] = i.[PlatformTenantId]
WHERE i.[PlatformTenantId] IN (SELECT [Id] FROM #Tenants);

INSERT INTO @Money
SELECT t.[TenantCode], N'Card transaction', c.[Amount], c.[CurrencyCode], c.[Status], c.[CreatedUtc]
FROM [platform].[CardTransactions] AS c
INNER JOIN [platform].[Tenants] AS t ON t.[Id] = c.[PlatformTenantId]
WHERE c.[PlatformTenantId] IN (SELECT [Id] FROM #Tenants);

INSERT INTO @Money
SELECT t.[TenantCode], N'Zelle claim', z.[Amount], N'USD', z.[Status], z.[CreatedUtc]
FROM [platform].[ZelleClaims] AS z
INNER JOIN [platform].[Tenants] AS t ON t.[Id] = z.[PlatformTenantId]
WHERE z.[PlatformTenantId] IN (SELECT [Id] FROM #Tenants);

IF EXISTS (SELECT 1 FROM @Money) AND @IncludeMoney = 0
    INSERT INTO @Refused VALUES (N'Money is on record for these companies (list "Money"). Refund it in Stripe or decline the Zelle claim, then set @IncludeMoney = 1.');

-- =========================================================
-- 3. WHAT TO REMOVE, TABLE BY TABLE (read from the database itself)
-- =========================================================
-- Every table with the company's column; then, through their references, the tables without one
-- (an invoice's lines, a device's challenges) and the rows of a registration that never became a company.
CREATE TABLE #Plan (ObjectId int PRIMARY KEY, Name nvarchar(300), Cond nvarchar(max), Derived bit, [Rows] int NULL, Removed int NULL, Done bit NOT NULL DEFAULT 0);
CREATE TABLE #UsedKeys (ForeignKeyId int PRIMARY KEY);

INSERT INTO #Plan (ObjectId, Name, Cond, Derived)
SELECT t.[object_id], QUOTENAME(s.[name]) + N'.' + QUOTENAME(t.[name]), QUOTENAME(c.[name]) + N' IN (SELECT [Id] FROM #Tenants)', 0
FROM sys.tables AS t
INNER JOIN sys.schemas AS s ON s.[schema_id] = t.[schema_id]
INNER JOIN sys.columns AS c ON c.[object_id] = t.[object_id]
   AND c.[name] = CASE s.[name] WHEN N'ops' THEN N'TenantId' WHEN N'platform' THEN N'PlatformTenantId' END
WHERE s.[name] IN (N'ops', N'platform');

INSERT INTO #Plan (ObjectId, Name, Cond, Derived)
VALUES (OBJECT_ID(N'[platform].[Tenants]'), N'[platform].[Tenants]', N'[Id] IN (SELECT [Id] FROM #Tenants)', 0);

UPDATE #Plan SET Cond = N'(' + Cond + N') OR [Id] IN (SELECT [Id] FROM #Registrations)'
WHERE ObjectId = OBJECT_ID(N'[platform].[TenantRegistrations]');

DECLARE @Round int = 0, @Added int = 1;

WHILE @Added > 0 AND @Round < 8
BEGIN
    SET @Round += 1;

    IF OBJECT_ID(N'tempdb..#Step') IS NOT NULL DROP TABLE #Step;

    SELECT fk.[object_id] AS ForeignKeyId, fk.[parent_object_id] AS Child, p.Name AS ParentName, p.Cond AS ParentCond,
           QUOTENAME(cc.[name]) + N' IN (SELECT ' + QUOTENAME(pc.[name]) + N' FROM ' + p.Name + N' WHERE ' + p.Cond + N')' AS Piece,
           QUOTENAME(OBJECT_SCHEMA_NAME(fk.[parent_object_id])) + N'.' + QUOTENAME(OBJECT_NAME(fk.[parent_object_id])) AS ChildName
    INTO #Step
    FROM sys.foreign_keys AS fk
    INNER JOIN sys.foreign_key_columns AS fkc ON fkc.[constraint_object_id] = fk.[object_id]
    INNER JOIN sys.columns AS cc ON cc.[object_id] = fkc.[parent_object_id] AND cc.[column_id] = fkc.[parent_column_id]
    INNER JOIN sys.columns AS pc ON pc.[object_id] = fkc.[referenced_object_id] AND pc.[column_id] = fkc.[referenced_column_id]
    INNER JOIN #Plan AS p ON p.ObjectId = fk.[referenced_object_id]
    WHERE fk.[parent_object_id] <> fk.[referenced_object_id]
      AND OBJECT_SCHEMA_NAME(fk.[parent_object_id]) IN (N'ops', N'platform')
      AND (SELECT COUNT(*) FROM sys.foreign_key_columns AS x WHERE x.[constraint_object_id] = fk.[object_id]) = 1
      AND fk.[object_id] NOT IN (SELECT ForeignKeyId FROM #UsedKeys)
      AND (NOT EXISTS (SELECT 1 FROM #Plan AS own WHERE own.ObjectId = fk.[parent_object_id] AND own.Derived = 0)
           OR fk.[referenced_object_id] = OBJECT_ID(N'[platform].[TenantRegistrations]'));

    SET @Added = (SELECT COUNT(*) FROM #Step);

    INSERT INTO #UsedKeys (ForeignKeyId) SELECT ForeignKeyId FROM #Step;

    -- A table reached again: one more way to its rows.
    UPDATE p SET Cond = N'(' + p.Cond + N') OR ' + s.Pieces
    FROM #Plan AS p
    INNER JOIN (SELECT Child, STRING_AGG(CONVERT(nvarchar(max), Piece), N' OR ') AS Pieces FROM #Step GROUP BY Child) AS s ON s.Child = p.ObjectId;

    INSERT INTO #Plan (ObjectId, Name, Cond, Derived)
    SELECT s.Child, MIN(s.ChildName), STRING_AGG(CONVERT(nvarchar(max), s.Piece), N' OR '), 1
    FROM #Step AS s
    WHERE s.Child NOT IN (SELECT ObjectId FROM #Plan)
    GROUP BY s.Child;
END;

-- Tables that hold no company's data (Control's own set-up and staff, shared keys, history of Control's own work).
DECLARE @Known TABLE (Name nvarchar(300) PRIMARY KEY);
INSERT INTO @Known (Name) VALUES
    (N'[customer].[__EFMigrationsHistory]'), (N'[customer].[DataProtectionKeys]'),
    (N'[ops].[__EFMigrationsHistory]'), (N'[ops].[DataProtectionKeys]'), (N'[ops].[JobRuns]'), (N'[ops].[PlatformFeedPositions]'),
    (N'[platform].[__EFMigrationsHistory]'), (N'[platform].[AccountTokens]'), (N'[platform].[AuditEntries]'), (N'[platform].[BillingSettings]'),
    (N'[platform].[BillingTexts]'), (N'[platform].[CollectionsSettings]'), (N'[platform].[CompanyProfile]'), (N'[platform].[DataProtectionKeys]'),
    (N'[platform].[Departments]'), (N'[platform].[JobRuns]'), (N'[platform].[LegalDocumentFiles]'), (N'[platform].[LegalDocumentParts]'),
    (N'[platform].[LegalDocuments]'), (N'[platform].[MaintenanceWindows]'), (N'[platform].[MerchantAccounts]'), (N'[platform].[NumberSequences]'),
    (N'[platform].[OfferCharges]'), (N'[platform].[Offers]'), (N'[platform].[OutboxMessages]'), (N'[platform].[PasskeyCeremonies]'),
    (N'[platform].[PasswordResetRequests]'), (N'[platform].[Plans]'), (N'[platform].[PlanTranslations]'), (N'[platform].[PlanVersionFeatures]'),
    (N'[platform].[PlanVersionLimits]'), (N'[platform].[PlanVersions]'), (N'[platform].[PromotionNames]'), (N'[platform].[PromotionPlans]'),
    (N'[platform].[Promotions]'), (N'[platform].[ProviderEvents]'), (N'[platform].[RoleAssignments]'), (N'[platform].[RolePermissions]'),
    (N'[platform].[Roles]'), (N'[platform].[SalesFeedState]'), (N'[platform].[SalesFixedLimits]'), (N'[platform].[SalesLeads]'),
    (N'[platform].[SalesSettings]'), (N'[platform].[SecuritySettings]'), (N'[platform].[SignInChallenges]'), (N'[platform].[TaxRates]'),
    (N'[platform].[UserAccounts]'), (N'[platform].[UserAuthenticatorApps]'), (N'[platform].[UserDepartments]'), (N'[platform].[UserPasskeys]'),
    (N'[platform].[UserRecoveryCodes]'), (N'[platform].[Users]'), (N'[platform].[UserSessions]'), (N'[platform].[ZelleAccounts]');

INSERT INTO @Refused
SELECT N'The database has a table this script does not know: ' + QUOTENAME(s.[name]) + N'.' + QUOTENAME(t.[name]) + N'. Ask for a new version of this script.'
FROM sys.tables AS t
INNER JOIN sys.schemas AS s ON s.[schema_id] = t.[schema_id]
WHERE s.[name] IN (N'ops', N'platform', N'customer')
  AND t.[object_id] NOT IN (SELECT ObjectId FROM #Plan)
  AND QUOTENAME(s.[name]) + N'.' + QUOTENAME(t.[name]) NOT IN (SELECT Name FROM @Known);

-- How many rows each table would lose.
DECLARE @Id int, @Name nvarchar(300), @Cond nvarchar(max), @Sql nvarchar(max), @Count int;
DECLARE counting CURSOR LOCAL FAST_FORWARD FOR SELECT ObjectId, Name, Cond FROM #Plan;
OPEN counting;
FETCH NEXT FROM counting INTO @Id, @Name, @Cond;

WHILE @@FETCH_STATUS = 0
BEGIN
    SET @Sql = N'SELECT @n = COUNT(*) FROM ' + @Name + N' WHERE ' + @Cond + N';';
    EXEC sp_executesql @Sql, N'@n int OUTPUT', @n = @Count OUTPUT;
    UPDATE #Plan SET [Rows] = @Count WHERE ObjectId = @Id;
    FETCH NEXT FROM counting INTO @Id, @Name, @Cond;
END;

CLOSE counting;
DEALLOCATE counting;

DECLARE @Outbox int = (SELECT COUNT(*) FROM [platform].[OutboxMessages] WHERE [ProcessedUtc] IS NULL
    AND ([StreamId] IN (SELECT [Id] FROM #Tenants) OR [StreamId] IN (SELECT [Id] FROM #Registrations)));
DECLARE @Emails TABLE (Email nvarchar(320) PRIMARY KEY);
INSERT INTO @Emails (Email) SELECT DISTINCT [OwnerEmail] FROM [platform].[TenantRegistrations] WHERE [Id] IN (SELECT [Id] FROM #Registrations);
DECLARE @Leads int = (SELECT COUNT(*) FROM [platform].[SalesLeads] WHERE [Email] IN (SELECT Email FROM @Emails));

-- =========================================================
-- 4. WHAT WAS FOUND
-- =========================================================
SELECT r.[Slug] AS [Company address], r.[OwnerEmail] AS [Owner email], r.[OwnerName] AS [Owner],
       CASE r.[Status] WHEN 0 THEN N'Waiting for the email' WHEN 1 THEN N'Choosing a plan' WHEN 2 THEN N'Waiting for payment'
            WHEN 3 THEN N'Setting up the account' WHEN 4 THEN N'Registering the first device' WHEN 5 THEN N'Completed'
            WHEN 6 THEN N'Cancelled' WHEN 7 THEN N'Expired' ELSE CONVERT(nvarchar(10), r.[Status]) END AS [Registration],
       t.[TenantCode] AS [Company code],
       CASE t.[Status] WHEN 0 THEN N'Draft' WHEN 1 THEN N'Pending activation' WHEN 2 THEN N'Active' WHEN 3 THEN N'Suspended'
            WHEN 4 THEN N'Deactivated' WHEN 5 THEN N'Banned' ELSE NULL END AS [Company status],
       r.[CreatedUtc] AS [Registered (UTC)],
       CASE WHEN t.[Id] IS NULL THEN NULL ELSE REPLACE(LOWER(CONVERT(nvarchar(36), t.[Id])), N'-', N'') END AS [Files folder (under OperationsFiles:Root)]
FROM [platform].[TenantRegistrations] AS r
LEFT JOIN [platform].[Tenants] AS t ON t.[Id] = r.[PlatformTenantId]
WHERE r.[Id] IN (SELECT [Id] FROM #Registrations)
ORDER BY r.[CreatedUtc];

SELECT Reason AS [Refused] FROM @Refused;

SELECT TenantCode AS [Money: company], Kind, Amount, Currency, StatusCode AS [Status code], AtUtc AS [At (UTC)] FROM @Money;

SELECT Name AS [Table], [Rows] AS [Rows to remove] FROM #Plan WHERE [Rows] > 0
UNION ALL SELECT N'[platform].[OutboxMessages] (not sent yet)', @Outbox WHERE @Outbox > 0
UNION ALL SELECT N'[platform].[SalesLeads] (contact form)', @Leads WHERE @Leads > 0
ORDER BY 1;

-- =========================================================
-- 5. REMOVE (only with @Delete = 1 and nothing refused)
-- =========================================================
IF @Delete = 1 AND EXISTS (SELECT 1 FROM @Refused)
BEGIN
    RAISERROR (N'Nothing removed: see "Refused".', 16, 1);
    RETURN;
END;


IF @Delete = 1
BEGIN
    BEGIN TRANSACTION;

    DECLARE @Progress bit = 1, @Pass int = 0;

    WHILE @Progress = 1 AND EXISTS (SELECT 1 FROM #Plan WHERE Done = 0 AND [Rows] > 0)
    BEGIN
        SET @Progress = 0;
        SET @Pass += 1;

        -- Tables reached through a reference first: their rows are found through the rows they point to.
        DECLARE removing CURSOR LOCAL FAST_FORWARD FOR SELECT ObjectId, Name, Cond FROM #Plan WHERE Done = 0 AND [Rows] > 0 ORDER BY Derived DESC, Name;
        OPEN removing;
        FETCH NEXT FROM removing INTO @Id, @Name, @Cond;

        WHILE @@FETCH_STATUS = 0
        BEGIN
            BEGIN TRY
                SET @Sql = N'DELETE FROM ' + @Name + N' WHERE ' + @Cond + N'; SET @n = @@ROWCOUNT;';
                EXEC sp_executesql @Sql, N'@n int OUTPUT', @n = @Count OUTPUT;
                UPDATE #Plan SET Done = 1, Removed = @Count WHERE ObjectId = @Id;
                SET @Progress = 1;
            END TRY
            BEGIN CATCH
                -- 547: still pointed to by rows removed later in this pass or the next one.
                IF ERROR_NUMBER() <> 547 OR XACT_STATE() <> 1
                BEGIN
                    IF XACT_STATE() <> 0 ROLLBACK TRANSACTION;
                    THROW;
                END;
            END CATCH;

            FETCH NEXT FROM removing INTO @Id, @Name, @Cond;
        END;

        CLOSE removing;
        DEALLOCATE removing;
    END;

    IF EXISTS (SELECT 1 FROM #Plan WHERE Done = 0 AND [Rows] > 0)
    BEGIN
        DECLARE @Stuck nvarchar(max) = (SELECT STRING_AGG(Name, N', ') FROM #Plan WHERE Done = 0 AND [Rows] > 0);
        ROLLBACK TRANSACTION;
        RAISERROR (N'Nothing removed: these tables are still referenced by other data: %s', 16, 1, @Stuck);
        RETURN;
    END;

    DELETE FROM [platform].[OutboxMessages]
    WHERE [ProcessedUtc] IS NULL AND ([StreamId] IN (SELECT [Id] FROM #Tenants) OR [StreamId] IN (SELECT [Id] FROM #Registrations));
    SET @Outbox = @@ROWCOUNT;

    DELETE FROM [platform].[SalesLeads] WHERE [Email] IN (SELECT Email FROM @Emails);
    SET @Leads = @@ROWCOUNT;

    COMMIT TRANSACTION;

    SELECT Name AS [Table], Removed AS [Rows removed] FROM #Plan WHERE Removed > 0
    UNION ALL SELECT N'[platform].[OutboxMessages] (not sent yet)', @Outbox WHERE @Outbox > 0
    UNION ALL SELECT N'[platform].[SalesLeads] (contact form)', @Leads WHERE @Leads > 0
    ORDER BY 1;

    PRINT N'Removed in ' + CONVERT(nvarchar(10), @Pass) + N' passes. Now delete the files folders listed above, if they exist.';
END;
