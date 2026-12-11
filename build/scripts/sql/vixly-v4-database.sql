-- =========================================================
-- FILE: vixly-v4-database.sql
--
-- PURPOSE:
-- The one script that creates or upgrades the Vixly V4
-- database: database, schemas, tables, indexes, migration
-- history and (optionally) the SQL logins and grants.
--
-- HOW TO RUN (the same for development, staging and production)
-- - SSMS: open this file, connect to the server, choose the
--   database in the toolbar (VixlyV4 on a developer machine or
--   staging; db_ac936e_vixlyv4 on production), press Execute.
--   SQLCMD mode is not needed.
-- - Command line: name the database with -d, for example
--     sqlcmd -S GDELL\SQLEXPRESS -E -C -d VixlyV4 -i vixly-v4-database.sql
-- - Started from master, it creates VixlyV4 if needed and stops:
--   choose VixlyV4 and run it again.
-- - Shared hosting (SmarterASP.net): the database exists already
--   (made in the control panel); nothing is created outside it.
--
-- SAFE TO RUN AGAIN
-- - Every step checks first. Migrations already applied are
--   skipped (recorded in each schema's __EFMigrationsHistory).
--   Run the newest version of this file after every pull.
--
-- SECTIONS
--   0. Settings (edit here only)
--   1. Database
--   2. Platform plane, schema [platform] (EF migrations, generated)
--   3. Operations plane, schema [ops] (EF migrations, generated)
--   4. Customer plane, schema [customer] (EF migrations, generated)
--   5. Logins (only when their passwords are given) and grants
--      (every run, for the app users that exist)
--
-- IMPORTANT NOTES
-- - Sections 2, 3 and 4 are generated from the EF migrations
--   and rebuilt with every new migration; never edit them by hand.
-- - Never save real passwords in this file (S-11). Type them
--   in section 0 before running and do not commit them.
-- - Shared setup: every plane in one database, VixlyV4, each
--   in its own schema (D-1, ADR-0010). For the separate
--   setup, run each plane's section against its own database.
-- =========================================================

-- Session options that indexed and filtered objects need.
-- SSMS sets them by default; sqlcmd and some tools do not.
SET ANSI_NULLS ON;
SET QUOTED_IDENTIFIER ON;
SET ANSI_PADDING ON;
SET ANSI_WARNINGS ON;
SET ARITHABORT ON;
SET CONCAT_NULL_YIELDS_NULL ON;
SET NUMERIC_ROUNDABORT OFF;
SET XACT_ABORT ON;
GO

-- =========================================================
-- 0. SETTINGS
-- One script for every database: development, staging and
-- production, new or being updated. Choose the database in
-- the toolbar and run it; it skips what is already there.
-- Passwords: only to CREATE the app logins, on a server you
-- control, once. Leave them empty otherwise: on shared hosting
-- (no logins allowed; the sites use the database's own user)
-- and for every update (existing logins are kept, and their
-- grants are refreshed without the passwords).
-- =========================================================
EXEC sys.sp_set_session_context @key = N'vixly.platform_app_pwd',    @value = N'';
EXEC sys.sp_set_session_context @key = N'vixly.platform_migr_pwd',   @value = N'';
EXEC sys.sp_set_session_context @key = N'vixly.operations_app_pwd',  @value = N'';
EXEC sys.sp_set_session_context @key = N'vixly.operations_migr_pwd', @value = N'';
EXEC sys.sp_set_session_context @key = N'vixly.customer_app_pwd',    @value = N'';
GO

-- =========================================================
-- 1. DATABASE
-- The script works in the CURRENT database: choose it in the
-- SSMS toolbar (or connect with -d on the command line) before
-- Execute. Shared hosting: the database the control panel
-- created, for example db_xxxx_vixlyv4.
-- Started from master (developer machine, staging): it creates
-- VixlyV4 if needed and stops; choose VixlyV4 and run it again.
-- (USE cannot be made conditional: SQL Server checks the name
-- before running the batch.)
-- =========================================================
IF DB_NAME() = N'master'
BEGIN
    IF DB_ID(N'VixlyV4') IS NULL
    BEGIN
        CREATE DATABASE [VixlyV4];
        PRINT N'Created database VixlyV4.';
    END

    RAISERROR(N'The current database is master. Nothing was changed in it. Choose the V4 database in the toolbar (VixlyV4, or the one the control panel created), then run the script again.', 16, 1);
    SET NOEXEC ON;
END
ELSE
    PRINT N'Working in database ' + DB_NAME() + N'.';
GO

-- =========================================================
-- 2. PLATFORM PLANE (schema [platform])
-- Generated from the EF migrations of
-- Vixly.Platform.Infrastructure: InitialIdentity, SecondFactorsSessionsAudit, DataProtectionKeys, SignInChallenges, SessionStepUpFailures, PasskeyCeremonies, Tenants, Subscriptions, CommercialFlexibility, Billing, Payments, Collections, Licensing, Zelle, Legal, Contracts, Leads, TenantChanges, OwnerSupport, DeviceOriginAndSignInCountry, SecuritySettings, JobRuns, MaintenanceWindows, EmployeeNumbers, IdleSettings, ShipmentCap, PlanModules, SalesFeedAndCheckout, PlanAndLicences, TenantDataExports, CompanyDataSettings, TenantDeletions, TenantDeletionResults, TenantDataDeleted, TrialInvoices, LegalWorkspace, ComplianceRecords, UsageCounts, TrialEmails, SubscriptionModulesVersion
-- =========================================================
IF OBJECT_ID(N'[platform].[__EFMigrationsHistory]') IS NULL
BEGIN
    IF SCHEMA_ID(N'platform') IS NULL EXEC(N'CREATE SCHEMA [platform];');
    CREATE TABLE [platform].[__EFMigrationsHistory] (
        [MigrationId] nvarchar(150) NOT NULL,
        [ProductVersion] nvarchar(32) NOT NULL,
        CONSTRAINT [PK___EFMigrationsHistory] PRIMARY KEY ([MigrationId])
    );
END;
GO

BEGIN TRANSACTION;
IF NOT EXISTS (
    SELECT * FROM [platform].[__EFMigrationsHistory]
    WHERE [MigrationId] = N'20261014010824_InitialIdentity'
)
BEGIN
    IF SCHEMA_ID(N'platform') IS NULL EXEC(N'CREATE SCHEMA [platform];');
END;

IF NOT EXISTS (
    SELECT * FROM [platform].[__EFMigrationsHistory]
    WHERE [MigrationId] = N'20261014010824_InitialIdentity'
)
BEGIN
    CREATE TABLE [platform].[Departments] (
        [Id] uniqueidentifier NOT NULL,
        [Name] nvarchar(100) NOT NULL,
        [Description] nvarchar(500) NULL,
        [IsActive] bit NOT NULL,
        [RowVersion] rowversion NULL,
        [CreatedUtc] datetimeoffset NOT NULL,
        [LastModifiedUtc] datetimeoffset NULL,
        CONSTRAINT [PK_Departments] PRIMARY KEY ([Id])
    );
END;

IF NOT EXISTS (
    SELECT * FROM [platform].[__EFMigrationsHistory]
    WHERE [MigrationId] = N'20261014010824_InitialIdentity'
)
BEGIN
    CREATE TABLE [platform].[Roles] (
        [Id] uniqueidentifier NOT NULL,
        [Name] nvarchar(100) NOT NULL,
        [SystemKey] nvarchar(50) NULL,
        [IsActive] bit NOT NULL,
        [RowVersion] rowversion NULL,
        [CreatedUtc] datetimeoffset NOT NULL,
        [LastModifiedUtc] datetimeoffset NULL,
        CONSTRAINT [PK_Roles] PRIMARY KEY ([Id])
    );
END;

IF NOT EXISTS (
    SELECT * FROM [platform].[__EFMigrationsHistory]
    WHERE [MigrationId] = N'20261014010824_InitialIdentity'
)
BEGIN
    CREATE TABLE [platform].[Users] (
        [Id] uniqueidentifier NOT NULL,
        [FirstName] nvarchar(100) NOT NULL,
        [LastName] nvarchar(100) NOT NULL,
        [Email] nvarchar(254) NOT NULL,
        [EmployeeNumber] nvarchar(50) NULL,
        [PhoneNumber] nvarchar(16) NULL,
        [PreferredLanguage] nvarchar(8) NOT NULL,
        [AuthorityLevel] int NOT NULL,
        [RowVersion] rowversion NULL,
        [CreatedUtc] datetimeoffset NOT NULL,
        [LastModifiedUtc] datetimeoffset NULL,
        CONSTRAINT [PK_Users] PRIMARY KEY ([Id])
    );
END;

IF NOT EXISTS (
    SELECT * FROM [platform].[__EFMigrationsHistory]
    WHERE [MigrationId] = N'20261014010824_InitialIdentity'
)
BEGIN
    CREATE TABLE [platform].[RolePermissions] (
        [Id] uniqueidentifier NOT NULL,
        [PlatformRoleId] uniqueidentifier NOT NULL,
        [PermissionCode] varchar(100) NOT NULL,
        [CreatedUtc] datetimeoffset NOT NULL,
        [LastModifiedUtc] datetimeoffset NULL,
        CONSTRAINT [PK_RolePermissions] PRIMARY KEY ([Id]),
        CONSTRAINT [FK_RolePermissions_Roles_PlatformRoleId] FOREIGN KEY ([PlatformRoleId]) REFERENCES [platform].[Roles] ([Id]) ON DELETE CASCADE
    );
END;

IF NOT EXISTS (
    SELECT * FROM [platform].[__EFMigrationsHistory]
    WHERE [MigrationId] = N'20261014010824_InitialIdentity'
)
BEGIN
    CREATE TABLE [platform].[RoleAssignments] (
        [Id] uniqueidentifier NOT NULL,
        [PlatformUserId] uniqueidentifier NOT NULL,
        [PlatformRoleId] uniqueidentifier NOT NULL,
        [AssignedByUserId] uniqueidentifier NOT NULL,
        [ExpiresUtc] datetimeoffset NULL,
        [RevokedByUserId] uniqueidentifier NULL,
        [RevokedUtc] datetimeoffset NULL,
        [CreatedUtc] datetimeoffset NOT NULL,
        [LastModifiedUtc] datetimeoffset NULL,
        CONSTRAINT [PK_RoleAssignments] PRIMARY KEY ([Id]),
        CONSTRAINT [FK_RoleAssignments_Roles_PlatformRoleId] FOREIGN KEY ([PlatformRoleId]) REFERENCES [platform].[Roles] ([Id]) ON DELETE NO ACTION,
        CONSTRAINT [FK_RoleAssignments_Users_PlatformUserId] FOREIGN KEY ([PlatformUserId]) REFERENCES [platform].[Users] ([Id]) ON DELETE NO ACTION
    );
END;

IF NOT EXISTS (
    SELECT * FROM [platform].[__EFMigrationsHistory]
    WHERE [MigrationId] = N'20261014010824_InitialIdentity'
)
BEGIN
    CREATE TABLE [platform].[UserAccounts] (
        [Id] uniqueidentifier NOT NULL,
        [PlatformUserId] uniqueidentifier NOT NULL,
        [Status] int NOT NULL,
        [PasswordHash] nvarchar(200) NULL,
        [FailedSignInCount] int NOT NULL,
        [SignInLockoutEndsUtc] datetimeoffset NULL,
        [LastSignInUtc] datetimeoffset NULL,
        [ActivatedUtc] datetimeoffset NULL,
        [StatusReason] nvarchar(500) NULL,
        [StatusChangedByUserId] uniqueidentifier NULL,
        [StatusChangedUtc] datetimeoffset NULL,
        [CreatedUtc] datetimeoffset NOT NULL,
        [LastModifiedUtc] datetimeoffset NULL,
        CONSTRAINT [PK_UserAccounts] PRIMARY KEY ([Id]),
        CONSTRAINT [FK_UserAccounts_Users_PlatformUserId] FOREIGN KEY ([PlatformUserId]) REFERENCES [platform].[Users] ([Id]) ON DELETE CASCADE
    );
END;

IF NOT EXISTS (
    SELECT * FROM [platform].[__EFMigrationsHistory]
    WHERE [MigrationId] = N'20261014010824_InitialIdentity'
)
BEGIN
    CREATE TABLE [platform].[UserDepartments] (
        [Id] uniqueidentifier NOT NULL,
        [PlatformUserId] uniqueidentifier NOT NULL,
        [PlatformDepartmentId] uniqueidentifier NOT NULL,
        [IsPrimary] bit NOT NULL,
        [CreatedUtc] datetimeoffset NOT NULL,
        [LastModifiedUtc] datetimeoffset NULL,
        CONSTRAINT [PK_UserDepartments] PRIMARY KEY ([Id]),
        CONSTRAINT [FK_UserDepartments_Departments_PlatformDepartmentId] FOREIGN KEY ([PlatformDepartmentId]) REFERENCES [platform].[Departments] ([Id]) ON DELETE NO ACTION,
        CONSTRAINT [FK_UserDepartments_Users_PlatformUserId] FOREIGN KEY ([PlatformUserId]) REFERENCES [platform].[Users] ([Id]) ON DELETE CASCADE
    );
END;

IF NOT EXISTS (
    SELECT * FROM [platform].[__EFMigrationsHistory]
    WHERE [MigrationId] = N'20261014010824_InitialIdentity'
)
BEGIN
    CREATE UNIQUE INDEX [IX_Departments_Name] ON [platform].[Departments] ([Name]);
END;

IF NOT EXISTS (
    SELECT * FROM [platform].[__EFMigrationsHistory]
    WHERE [MigrationId] = N'20261014010824_InitialIdentity'
)
BEGIN
    CREATE INDEX [IX_RoleAssignments_PlatformRoleId] ON [platform].[RoleAssignments] ([PlatformRoleId]);
END;

IF NOT EXISTS (
    SELECT * FROM [platform].[__EFMigrationsHistory]
    WHERE [MigrationId] = N'20261014010824_InitialIdentity'
)
BEGIN
    CREATE INDEX [IX_RoleAssignments_PlatformUserId_PlatformRoleId] ON [platform].[RoleAssignments] ([PlatformUserId], [PlatformRoleId]);
END;

IF NOT EXISTS (
    SELECT * FROM [platform].[__EFMigrationsHistory]
    WHERE [MigrationId] = N'20261014010824_InitialIdentity'
)
BEGIN
    CREATE INDEX [IX_RolePermissions_PermissionCode] ON [platform].[RolePermissions] ([PermissionCode]);
END;

IF NOT EXISTS (
    SELECT * FROM [platform].[__EFMigrationsHistory]
    WHERE [MigrationId] = N'20261014010824_InitialIdentity'
)
BEGIN
    CREATE UNIQUE INDEX [IX_RolePermissions_PlatformRoleId_PermissionCode] ON [platform].[RolePermissions] ([PlatformRoleId], [PermissionCode]);
END;

IF NOT EXISTS (
    SELECT * FROM [platform].[__EFMigrationsHistory]
    WHERE [MigrationId] = N'20261014010824_InitialIdentity'
)
BEGIN
    CREATE UNIQUE INDEX [IX_Roles_Name] ON [platform].[Roles] ([Name]);
END;

IF NOT EXISTS (
    SELECT * FROM [platform].[__EFMigrationsHistory]
    WHERE [MigrationId] = N'20261014010824_InitialIdentity'
)
BEGIN
    EXEC(N'CREATE UNIQUE INDEX [IX_Roles_SystemKey] ON [platform].[Roles] ([SystemKey]) WHERE [SystemKey] IS NOT NULL');
END;

IF NOT EXISTS (
    SELECT * FROM [platform].[__EFMigrationsHistory]
    WHERE [MigrationId] = N'20261014010824_InitialIdentity'
)
BEGIN
    CREATE UNIQUE INDEX [IX_UserAccounts_PlatformUserId] ON [platform].[UserAccounts] ([PlatformUserId]);
END;

IF NOT EXISTS (
    SELECT * FROM [platform].[__EFMigrationsHistory]
    WHERE [MigrationId] = N'20261014010824_InitialIdentity'
)
BEGIN
    CREATE INDEX [IX_UserDepartments_PlatformDepartmentId] ON [platform].[UserDepartments] ([PlatformDepartmentId]);
END;

IF NOT EXISTS (
    SELECT * FROM [platform].[__EFMigrationsHistory]
    WHERE [MigrationId] = N'20261014010824_InitialIdentity'
)
BEGIN
    CREATE UNIQUE INDEX [IX_UserDepartments_PlatformUserId_PlatformDepartmentId] ON [platform].[UserDepartments] ([PlatformUserId], [PlatformDepartmentId]);
END;

IF NOT EXISTS (
    SELECT * FROM [platform].[__EFMigrationsHistory]
    WHERE [MigrationId] = N'20261014010824_InitialIdentity'
)
BEGIN
    CREATE UNIQUE INDEX [IX_Users_Email] ON [platform].[Users] ([Email]);
END;

IF NOT EXISTS (
    SELECT * FROM [platform].[__EFMigrationsHistory]
    WHERE [MigrationId] = N'20261014010824_InitialIdentity'
)
BEGIN
    INSERT INTO [platform].[__EFMigrationsHistory] ([MigrationId], [ProductVersion])
    VALUES (N'20261014010824_InitialIdentity', N'10.0.15');
END;

COMMIT;
GO

BEGIN TRANSACTION;
IF NOT EXISTS (
    SELECT * FROM [platform].[__EFMigrationsHistory]
    WHERE [MigrationId] = N'20261014011657_SecondFactorsSessionsAudit'
)
BEGIN
    CREATE TABLE [platform].[AccountTokens] (
        [Id] uniqueidentifier NOT NULL,
        [PlatformUserId] uniqueidentifier NOT NULL,
        [Purpose] int NOT NULL,
        [TokenHash] char(64) NOT NULL,
        [ExpiresUtc] datetimeoffset NOT NULL,
        [UsedUtc] datetimeoffset NULL,
        [RevokedUtc] datetimeoffset NULL,
        [CreatedUtc] datetimeoffset NOT NULL,
        [LastModifiedUtc] datetimeoffset NULL,
        CONSTRAINT [PK_AccountTokens] PRIMARY KEY ([Id]),
        CONSTRAINT [FK_AccountTokens_Users_PlatformUserId] FOREIGN KEY ([PlatformUserId]) REFERENCES [platform].[Users] ([Id]) ON DELETE NO ACTION
    );
END;

IF NOT EXISTS (
    SELECT * FROM [platform].[__EFMigrationsHistory]
    WHERE [MigrationId] = N'20261014011657_SecondFactorsSessionsAudit'
)
BEGIN
    CREATE TABLE [platform].[AuditEntries] (
        [Id] uniqueidentifier NOT NULL,
        [ActorUserId] uniqueidentifier NULL,
        [ActionCode] varchar(100) NOT NULL,
        [PermissionCode] varchar(100) NULL,
        [TargetType] varchar(100) NOT NULL,
        [TargetId] uniqueidentifier NULL,
        [ArgumentsJson] nvarchar(max) NULL,
        [BeforeJson] nvarchar(max) NULL,
        [AfterJson] nvarchar(max) NULL,
        [Reason] nvarchar(500) NULL,
        [IpAddress] varchar(45) NULL,
        [UserAgent] nvarchar(512) NULL,
        [CorrelationId] varchar(64) NULL,
        [CreatedUtc] datetimeoffset NOT NULL,
        [LastModifiedUtc] datetimeoffset NULL,
        CONSTRAINT [PK_AuditEntries] PRIMARY KEY ([Id])
    );
END;

IF NOT EXISTS (
    SELECT * FROM [platform].[__EFMigrationsHistory]
    WHERE [MigrationId] = N'20261014011657_SecondFactorsSessionsAudit'
)
BEGIN
    CREATE TABLE [platform].[PasswordResetRequests] (
        [Id] uniqueidentifier NOT NULL,
        [Email] nvarchar(254) NOT NULL,
        [IpAddress] varchar(45) NULL,
        [LinkSent] bit NOT NULL,
        [CreatedUtc] datetimeoffset NOT NULL,
        [LastModifiedUtc] datetimeoffset NULL,
        CONSTRAINT [PK_PasswordResetRequests] PRIMARY KEY ([Id])
    );
END;

IF NOT EXISTS (
    SELECT * FROM [platform].[__EFMigrationsHistory]
    WHERE [MigrationId] = N'20261014011657_SecondFactorsSessionsAudit'
)
BEGIN
    CREATE TABLE [platform].[UserAuthenticatorApps] (
        [Id] uniqueidentifier NOT NULL,
        [PlatformUserId] uniqueidentifier NOT NULL,
        [EncryptedSecret] varchar(1000) NOT NULL,
        [ConfirmedUtc] datetimeoffset NULL,
        [LastAcceptedTimeStep] bigint NOT NULL,
        [CreatedUtc] datetimeoffset NOT NULL,
        [LastModifiedUtc] datetimeoffset NULL,
        CONSTRAINT [PK_UserAuthenticatorApps] PRIMARY KEY ([Id]),
        CONSTRAINT [FK_UserAuthenticatorApps_Users_PlatformUserId] FOREIGN KEY ([PlatformUserId]) REFERENCES [platform].[Users] ([Id]) ON DELETE CASCADE
    );
END;

IF NOT EXISTS (
    SELECT * FROM [platform].[__EFMigrationsHistory]
    WHERE [MigrationId] = N'20261014011657_SecondFactorsSessionsAudit'
)
BEGIN
    CREATE TABLE [platform].[UserPasskeys] (
        [Id] uniqueidentifier NOT NULL,
        [PlatformUserId] uniqueidentifier NOT NULL,
        [CredentialId] varbinary(1023) NOT NULL,
        [PublicKey] varbinary(2048) NOT NULL,
        [SignatureCounter] bigint NOT NULL,
        [Aaguid] uniqueidentifier NOT NULL,
        [Name] nvarchar(100) NOT NULL,
        [LastUsedUtc] datetimeoffset NULL,
        [CreatedUtc] datetimeoffset NOT NULL,
        [LastModifiedUtc] datetimeoffset NULL,
        CONSTRAINT [PK_UserPasskeys] PRIMARY KEY ([Id]),
        CONSTRAINT [FK_UserPasskeys_Users_PlatformUserId] FOREIGN KEY ([PlatformUserId]) REFERENCES [platform].[Users] ([Id]) ON DELETE CASCADE
    );
END;

IF NOT EXISTS (
    SELECT * FROM [platform].[__EFMigrationsHistory]
    WHERE [MigrationId] = N'20261014011657_SecondFactorsSessionsAudit'
)
BEGIN
    CREATE TABLE [platform].[UserRecoveryCodes] (
        [Id] uniqueidentifier NOT NULL,
        [PlatformUserId] uniqueidentifier NOT NULL,
        [CodeHash] char(64) NOT NULL,
        [UsedUtc] datetimeoffset NULL,
        [CreatedUtc] datetimeoffset NOT NULL,
        [LastModifiedUtc] datetimeoffset NULL,
        CONSTRAINT [PK_UserRecoveryCodes] PRIMARY KEY ([Id]),
        CONSTRAINT [FK_UserRecoveryCodes_Users_PlatformUserId] FOREIGN KEY ([PlatformUserId]) REFERENCES [platform].[Users] ([Id]) ON DELETE CASCADE
    );
END;

IF NOT EXISTS (
    SELECT * FROM [platform].[__EFMigrationsHistory]
    WHERE [MigrationId] = N'20261014011657_SecondFactorsSessionsAudit'
)
BEGIN
    CREATE TABLE [platform].[UserSessions] (
        [Id] uniqueidentifier NOT NULL,
        [PlatformUserId] uniqueidentifier NOT NULL,
        [TokenHash] char(64) NOT NULL,
        [IpAddress] varchar(45) NULL,
        [UserAgent] nvarchar(512) NULL,
        [LastSeenUtc] datetimeoffset NOT NULL,
        [SecondFactorUtc] datetimeoffset NOT NULL,
        [ExpiresUtc] datetimeoffset NOT NULL,
        [EndedUtc] datetimeoffset NULL,
        [EndReason] int NULL,
        [CreatedUtc] datetimeoffset NOT NULL,
        [LastModifiedUtc] datetimeoffset NULL,
        CONSTRAINT [PK_UserSessions] PRIMARY KEY ([Id]),
        CONSTRAINT [FK_UserSessions_Users_PlatformUserId] FOREIGN KEY ([PlatformUserId]) REFERENCES [platform].[Users] ([Id]) ON DELETE NO ACTION
    );
END;

IF NOT EXISTS (
    SELECT * FROM [platform].[__EFMigrationsHistory]
    WHERE [MigrationId] = N'20261014011657_SecondFactorsSessionsAudit'
)
BEGIN
    CREATE INDEX [IX_AccountTokens_PlatformUserId_Purpose] ON [platform].[AccountTokens] ([PlatformUserId], [Purpose]);
END;

IF NOT EXISTS (
    SELECT * FROM [platform].[__EFMigrationsHistory]
    WHERE [MigrationId] = N'20261014011657_SecondFactorsSessionsAudit'
)
BEGIN
    CREATE UNIQUE INDEX [IX_AccountTokens_TokenHash] ON [platform].[AccountTokens] ([TokenHash]);
END;

IF NOT EXISTS (
    SELECT * FROM [platform].[__EFMigrationsHistory]
    WHERE [MigrationId] = N'20261014011657_SecondFactorsSessionsAudit'
)
BEGIN
    CREATE INDEX [IX_AuditEntries_ActionCode_CreatedUtc] ON [platform].[AuditEntries] ([ActionCode], [CreatedUtc]);
END;

IF NOT EXISTS (
    SELECT * FROM [platform].[__EFMigrationsHistory]
    WHERE [MigrationId] = N'20261014011657_SecondFactorsSessionsAudit'
)
BEGIN
    CREATE INDEX [IX_AuditEntries_ActorUserId_CreatedUtc] ON [platform].[AuditEntries] ([ActorUserId], [CreatedUtc]);
END;

IF NOT EXISTS (
    SELECT * FROM [platform].[__EFMigrationsHistory]
    WHERE [MigrationId] = N'20261014011657_SecondFactorsSessionsAudit'
)
BEGIN
    CREATE INDEX [IX_AuditEntries_CreatedUtc] ON [platform].[AuditEntries] ([CreatedUtc]);
END;

IF NOT EXISTS (
    SELECT * FROM [platform].[__EFMigrationsHistory]
    WHERE [MigrationId] = N'20261014011657_SecondFactorsSessionsAudit'
)
BEGIN
    CREATE INDEX [IX_AuditEntries_TargetId_CreatedUtc] ON [platform].[AuditEntries] ([TargetId], [CreatedUtc]);
END;

IF NOT EXISTS (
    SELECT * FROM [platform].[__EFMigrationsHistory]
    WHERE [MigrationId] = N'20261014011657_SecondFactorsSessionsAudit'
)
BEGIN
    CREATE INDEX [IX_PasswordResetRequests_Email_CreatedUtc] ON [platform].[PasswordResetRequests] ([Email], [CreatedUtc]);
END;

IF NOT EXISTS (
    SELECT * FROM [platform].[__EFMigrationsHistory]
    WHERE [MigrationId] = N'20261014011657_SecondFactorsSessionsAudit'
)
BEGIN
    CREATE INDEX [IX_PasswordResetRequests_IpAddress_CreatedUtc] ON [platform].[PasswordResetRequests] ([IpAddress], [CreatedUtc]);
END;

IF NOT EXISTS (
    SELECT * FROM [platform].[__EFMigrationsHistory]
    WHERE [MigrationId] = N'20261014011657_SecondFactorsSessionsAudit'
)
BEGIN
    CREATE UNIQUE INDEX [IX_UserAuthenticatorApps_PlatformUserId] ON [platform].[UserAuthenticatorApps] ([PlatformUserId]);
END;

IF NOT EXISTS (
    SELECT * FROM [platform].[__EFMigrationsHistory]
    WHERE [MigrationId] = N'20261014011657_SecondFactorsSessionsAudit'
)
BEGIN
    CREATE UNIQUE INDEX [IX_UserPasskeys_CredentialId] ON [platform].[UserPasskeys] ([CredentialId]);
END;

IF NOT EXISTS (
    SELECT * FROM [platform].[__EFMigrationsHistory]
    WHERE [MigrationId] = N'20261014011657_SecondFactorsSessionsAudit'
)
BEGIN
    CREATE INDEX [IX_UserPasskeys_PlatformUserId] ON [platform].[UserPasskeys] ([PlatformUserId]);
END;

IF NOT EXISTS (
    SELECT * FROM [platform].[__EFMigrationsHistory]
    WHERE [MigrationId] = N'20261014011657_SecondFactorsSessionsAudit'
)
BEGIN
    CREATE INDEX [IX_UserRecoveryCodes_PlatformUserId] ON [platform].[UserRecoveryCodes] ([PlatformUserId]);
END;

IF NOT EXISTS (
    SELECT * FROM [platform].[__EFMigrationsHistory]
    WHERE [MigrationId] = N'20261014011657_SecondFactorsSessionsAudit'
)
BEGIN
    CREATE INDEX [IX_UserSessions_PlatformUserId_EndedUtc] ON [platform].[UserSessions] ([PlatformUserId], [EndedUtc]);
END;

IF NOT EXISTS (
    SELECT * FROM [platform].[__EFMigrationsHistory]
    WHERE [MigrationId] = N'20261014011657_SecondFactorsSessionsAudit'
)
BEGIN
    CREATE UNIQUE INDEX [IX_UserSessions_TokenHash] ON [platform].[UserSessions] ([TokenHash]);
END;

IF NOT EXISTS (
    SELECT * FROM [platform].[__EFMigrationsHistory]
    WHERE [MigrationId] = N'20261014011657_SecondFactorsSessionsAudit'
)
BEGIN
    INSERT INTO [platform].[__EFMigrationsHistory] ([MigrationId], [ProductVersion])
    VALUES (N'20261014011657_SecondFactorsSessionsAudit', N'10.0.15');
END;

COMMIT;
GO

BEGIN TRANSACTION;
IF NOT EXISTS (
    SELECT * FROM [platform].[__EFMigrationsHistory]
    WHERE [MigrationId] = N'20261014012923_DataProtectionKeys'
)
BEGIN
    CREATE TABLE [platform].[DataProtectionKeys] (
        [Id] int NOT NULL IDENTITY,
        [FriendlyName] nvarchar(max) NULL,
        [Xml] nvarchar(max) NULL,
        CONSTRAINT [PK_DataProtectionKeys] PRIMARY KEY ([Id])
    );
END;

IF NOT EXISTS (
    SELECT * FROM [platform].[__EFMigrationsHistory]
    WHERE [MigrationId] = N'20261014012923_DataProtectionKeys'
)
BEGIN
    INSERT INTO [platform].[__EFMigrationsHistory] ([MigrationId], [ProductVersion])
    VALUES (N'20261014012923_DataProtectionKeys', N'10.0.15');
END;

COMMIT;
GO

BEGIN TRANSACTION;
IF NOT EXISTS (
    SELECT * FROM [platform].[__EFMigrationsHistory]
    WHERE [MigrationId] = N'20261014014008_SignInChallenges'
)
BEGIN
    CREATE TABLE [platform].[SignInChallenges] (
        [Id] uniqueidentifier NOT NULL,
        [PlatformUserId] uniqueidentifier NOT NULL,
        [TokenHash] char(64) NOT NULL,
        [Stage] int NOT NULL,
        [ExpiresUtc] datetimeoffset NOT NULL,
        [FailedAttempts] int NOT NULL,
        [CompletedUtc] datetimeoffset NULL,
        [CreatedUtc] datetimeoffset NOT NULL,
        [LastModifiedUtc] datetimeoffset NULL,
        CONSTRAINT [PK_SignInChallenges] PRIMARY KEY ([Id]),
        CONSTRAINT [FK_SignInChallenges_Users_PlatformUserId] FOREIGN KEY ([PlatformUserId]) REFERENCES [platform].[Users] ([Id]) ON DELETE NO ACTION
    );
END;

IF NOT EXISTS (
    SELECT * FROM [platform].[__EFMigrationsHistory]
    WHERE [MigrationId] = N'20261014014008_SignInChallenges'
)
BEGIN
    CREATE INDEX [IX_SignInChallenges_ExpiresUtc] ON [platform].[SignInChallenges] ([ExpiresUtc]);
END;

IF NOT EXISTS (
    SELECT * FROM [platform].[__EFMigrationsHistory]
    WHERE [MigrationId] = N'20261014014008_SignInChallenges'
)
BEGIN
    CREATE INDEX [IX_SignInChallenges_PlatformUserId] ON [platform].[SignInChallenges] ([PlatformUserId]);
END;

IF NOT EXISTS (
    SELECT * FROM [platform].[__EFMigrationsHistory]
    WHERE [MigrationId] = N'20261014014008_SignInChallenges'
)
BEGIN
    CREATE UNIQUE INDEX [IX_SignInChallenges_TokenHash] ON [platform].[SignInChallenges] ([TokenHash]);
END;

IF NOT EXISTS (
    SELECT * FROM [platform].[__EFMigrationsHistory]
    WHERE [MigrationId] = N'20261014014008_SignInChallenges'
)
BEGIN
    INSERT INTO [platform].[__EFMigrationsHistory] ([MigrationId], [ProductVersion])
    VALUES (N'20261014014008_SignInChallenges', N'10.0.15');
END;

COMMIT;
GO

BEGIN TRANSACTION;
IF NOT EXISTS (
    SELECT * FROM [platform].[__EFMigrationsHistory]
    WHERE [MigrationId] = N'20261014023639_SessionStepUpFailures'
)
BEGIN
    ALTER TABLE [platform].[UserSessions] ADD [FailedStepUpCount] int NOT NULL DEFAULT 0;
END;

IF NOT EXISTS (
    SELECT * FROM [platform].[__EFMigrationsHistory]
    WHERE [MigrationId] = N'20261014023639_SessionStepUpFailures'
)
BEGIN
    INSERT INTO [platform].[__EFMigrationsHistory] ([MigrationId], [ProductVersion])
    VALUES (N'20261014023639_SessionStepUpFailures', N'10.0.15');
END;

COMMIT;
GO

BEGIN TRANSACTION;
IF NOT EXISTS (
    SELECT * FROM [platform].[__EFMigrationsHistory]
    WHERE [MigrationId] = N'20261014031417_PasskeyCeremonies'
)
BEGIN
    CREATE TABLE [platform].[PasskeyCeremonies] (
        [Id] uniqueidentifier NOT NULL,
        [TokenHash] char(64) NOT NULL,
        [Purpose] int NOT NULL,
        [PlatformUserId] uniqueidentifier NULL,
        [OptionsJson] varchar(max) NOT NULL,
        [ExpiresUtc] datetimeoffset NOT NULL,
        [CompletedUtc] datetimeoffset NULL,
        [CreatedUtc] datetimeoffset NOT NULL,
        [LastModifiedUtc] datetimeoffset NULL,
        CONSTRAINT [PK_PasskeyCeremonies] PRIMARY KEY ([Id]),
        CONSTRAINT [FK_PasskeyCeremonies_Users_PlatformUserId] FOREIGN KEY ([PlatformUserId]) REFERENCES [platform].[Users] ([Id]) ON DELETE NO ACTION
    );
END;

IF NOT EXISTS (
    SELECT * FROM [platform].[__EFMigrationsHistory]
    WHERE [MigrationId] = N'20261014031417_PasskeyCeremonies'
)
BEGIN
    CREATE INDEX [IX_PasskeyCeremonies_ExpiresUtc] ON [platform].[PasskeyCeremonies] ([ExpiresUtc]);
END;

IF NOT EXISTS (
    SELECT * FROM [platform].[__EFMigrationsHistory]
    WHERE [MigrationId] = N'20261014031417_PasskeyCeremonies'
)
BEGIN
    CREATE INDEX [IX_PasskeyCeremonies_PlatformUserId] ON [platform].[PasskeyCeremonies] ([PlatformUserId]);
END;

IF NOT EXISTS (
    SELECT * FROM [platform].[__EFMigrationsHistory]
    WHERE [MigrationId] = N'20261014031417_PasskeyCeremonies'
)
BEGIN
    CREATE UNIQUE INDEX [IX_PasskeyCeremonies_TokenHash] ON [platform].[PasskeyCeremonies] ([TokenHash]);
END;

IF NOT EXISTS (
    SELECT * FROM [platform].[__EFMigrationsHistory]
    WHERE [MigrationId] = N'20261014031417_PasskeyCeremonies'
)
BEGIN
    INSERT INTO [platform].[__EFMigrationsHistory] ([MigrationId], [ProductVersion])
    VALUES (N'20261014031417_PasskeyCeremonies', N'10.0.15');
END;

COMMIT;
GO

BEGIN TRANSACTION;
IF NOT EXISTS (
    SELECT * FROM [platform].[__EFMigrationsHistory]
    WHERE [MigrationId] = N'20261014085528_Tenants'
)
BEGIN
    CREATE TABLE [platform].[OutboxMessages] (
        [Id] uniqueidentifier NOT NULL,
        [Type] varchar(100) NOT NULL,
        [StreamId] uniqueidentifier NOT NULL,
        [Payload] nvarchar(max) NOT NULL,
        [ProcessedUtc] datetimeoffset NULL,
        [Attempts] int NOT NULL,
        [NextAttemptUtc] datetimeoffset NULL,
        [LastErrorCode] varchar(100) NULL,
        [LeasedUntilUtc] datetimeoffset NULL,
        [CreatedUtc] datetimeoffset NOT NULL,
        [LastModifiedUtc] datetimeoffset NULL,
        CONSTRAINT [PK_OutboxMessages] PRIMARY KEY ([Id])
    );
END;

IF NOT EXISTS (
    SELECT * FROM [platform].[__EFMigrationsHistory]
    WHERE [MigrationId] = N'20261014085528_Tenants'
)
BEGIN
    CREATE TABLE [platform].[Tenants] (
        [Id] uniqueidentifier NOT NULL,
        [TenantCode] varchar(50) NOT NULL,
        [CurrentSlug] varchar(63) NOT NULL,
        [Status] int NOT NULL,
        [StatusChangedUtc] datetimeoffset NOT NULL,
        [ActivatedUtc] datetimeoffset NULL,
        [Origin] int NOT NULL,
        [CreatedByUserId] uniqueidentifier NULL,
        [DefaultLanguage] varchar(8) NOT NULL,
        [TimeZone] varchar(64) NOT NULL,
        [AccountManagerUserId] uniqueidentifier NULL,
        [RowVersion] rowversion NULL,
        [CompanyEmail] nvarchar(254) NOT NULL,
        [LegalName] nvarchar(200) NOT NULL,
        [CompanyPhone] varchar(16) NOT NULL,
        [TradingName] nvarchar(200) NULL,
        [City] nvarchar(100) NOT NULL,
        [CountryCode] char(2) NOT NULL,
        [AddressLine1] nvarchar(200) NOT NULL,
        [AddressLine2] nvarchar(200) NULL,
        [PostalCode] nvarchar(20) NULL,
        [StateProvince] nvarchar(100) NULL,
        [CreatedUtc] datetimeoffset NOT NULL,
        [LastModifiedUtc] datetimeoffset NULL,
        CONSTRAINT [PK_Tenants] PRIMARY KEY ([Id]),
        CONSTRAINT [FK_Tenants_Users_AccountManagerUserId] FOREIGN KEY ([AccountManagerUserId]) REFERENCES [platform].[Users] ([Id]) ON DELETE NO ACTION,
        CONSTRAINT [FK_Tenants_Users_CreatedByUserId] FOREIGN KEY ([CreatedByUserId]) REFERENCES [platform].[Users] ([Id]) ON DELETE NO ACTION
    );
END;

IF NOT EXISTS (
    SELECT * FROM [platform].[__EFMigrationsHistory]
    WHERE [MigrationId] = N'20261014085528_Tenants'
)
BEGIN
    CREATE TABLE [platform].[TenantContacts] (
        [Id] uniqueidentifier NOT NULL,
        [PlatformTenantId] uniqueidentifier NOT NULL,
        [Role] int NOT NULL,
        [Name] nvarchar(200) NOT NULL,
        [Email] nvarchar(254) NOT NULL,
        [Phone] varchar(16) NULL,
        [CreatedUtc] datetimeoffset NOT NULL,
        [LastModifiedUtc] datetimeoffset NULL,
        CONSTRAINT [PK_TenantContacts] PRIMARY KEY ([Id]),
        CONSTRAINT [FK_TenantContacts_Tenants_PlatformTenantId] FOREIGN KEY ([PlatformTenantId]) REFERENCES [platform].[Tenants] ([Id]) ON DELETE CASCADE
    );
END;

IF NOT EXISTS (
    SELECT * FROM [platform].[__EFMigrationsHistory]
    WHERE [MigrationId] = N'20261014085528_Tenants'
)
BEGIN
    CREATE TABLE [platform].[TenantLifecycleEvents] (
        [Id] uniqueidentifier NOT NULL,
        [PlatformTenantId] uniqueidentifier NOT NULL,
        [EventCode] varchar(100) NOT NULL,
        [FromStatus] int NULL,
        [ToStatus] int NOT NULL,
        [Category] int NULL,
        [Reason] nvarchar(500) NULL,
        [ActorUserId] uniqueidentifier NULL,
        [Arguments] nvarchar(max) NOT NULL,
        [CreatedUtc] datetimeoffset NOT NULL,
        [LastModifiedUtc] datetimeoffset NULL,
        CONSTRAINT [PK_TenantLifecycleEvents] PRIMARY KEY ([Id]),
        CONSTRAINT [FK_TenantLifecycleEvents_Tenants_PlatformTenantId] FOREIGN KEY ([PlatformTenantId]) REFERENCES [platform].[Tenants] ([Id]) ON DELETE NO ACTION
    );
END;

IF NOT EXISTS (
    SELECT * FROM [platform].[__EFMigrationsHistory]
    WHERE [MigrationId] = N'20261014085528_Tenants'
)
BEGIN
    CREATE TABLE [platform].[TenantNotes] (
        [Id] uniqueidentifier NOT NULL,
        [PlatformTenantId] uniqueidentifier NOT NULL,
        [Body] nvarchar(4000) NOT NULL,
        [AuthorUserId] uniqueidentifier NOT NULL,
        [CreatedUtc] datetimeoffset NOT NULL,
        [LastModifiedUtc] datetimeoffset NULL,
        CONSTRAINT [PK_TenantNotes] PRIMARY KEY ([Id]),
        CONSTRAINT [FK_TenantNotes_Tenants_PlatformTenantId] FOREIGN KEY ([PlatformTenantId]) REFERENCES [platform].[Tenants] ([Id]) ON DELETE NO ACTION,
        CONSTRAINT [FK_TenantNotes_Users_AuthorUserId] FOREIGN KEY ([AuthorUserId]) REFERENCES [platform].[Users] ([Id]) ON DELETE NO ACTION
    );
END;

IF NOT EXISTS (
    SELECT * FROM [platform].[__EFMigrationsHistory]
    WHERE [MigrationId] = N'20261014085528_Tenants'
)
BEGIN
    CREATE TABLE [platform].[TenantRegistrations] (
        [Id] uniqueidentifier NOT NULL,
        [Status] int NOT NULL,
        [OwnerName] nvarchar(200) NOT NULL,
        [OwnerEmail] nvarchar(254) NOT NULL,
        [OwnerPhone] varchar(16) NOT NULL,
        [Language] varchar(8) NOT NULL,
        [TimeZone] varchar(64) NOT NULL,
        [Slug] varchar(63) NOT NULL,
        [PlatformTenantId] uniqueidentifier NULL,
        [AccessTokenHash] char(64) NOT NULL,
        [AccessExpiresUtc] datetimeoffset NOT NULL,
        [TermsVersion] nvarchar(50) NOT NULL,
        [PrivacyVersion] nvarchar(50) NOT NULL,
        [ConsentIpAddress] varchar(45) NULL,
        [LastVerificationSentUtc] datetimeoffset NULL,
        [VerificationWindowStartUtc] datetimeoffset NULL,
        [VerificationSendsInWindow] int NOT NULL,
        [EmailVerifiedUtc] datetimeoffset NULL,
        [ClosedUtc] datetimeoffset NULL,
        [CancelledByUserId] uniqueidentifier NULL,
        [CancellationReason] nvarchar(500) NULL,
        [RowVersion] rowversion NULL,
        [CompanyEmail] nvarchar(254) NOT NULL,
        [LegalName] nvarchar(200) NOT NULL,
        [CompanyPhone] varchar(16) NOT NULL,
        [TradingName] nvarchar(200) NULL,
        [City] nvarchar(100) NOT NULL,
        [CountryCode] char(2) NOT NULL,
        [AddressLine1] nvarchar(200) NOT NULL,
        [AddressLine2] nvarchar(200) NULL,
        [PostalCode] nvarchar(20) NULL,
        [StateProvince] nvarchar(100) NULL,
        [CreatedUtc] datetimeoffset NOT NULL,
        [LastModifiedUtc] datetimeoffset NULL,
        CONSTRAINT [PK_TenantRegistrations] PRIMARY KEY ([Id]),
        CONSTRAINT [FK_TenantRegistrations_Tenants_PlatformTenantId] FOREIGN KEY ([PlatformTenantId]) REFERENCES [platform].[Tenants] ([Id]) ON DELETE NO ACTION,
        CONSTRAINT [FK_TenantRegistrations_Users_CancelledByUserId] FOREIGN KEY ([CancelledByUserId]) REFERENCES [platform].[Users] ([Id]) ON DELETE NO ACTION
    );
END;

IF NOT EXISTS (
    SELECT * FROM [platform].[__EFMigrationsHistory]
    WHERE [MigrationId] = N'20261014085528_Tenants'
)
BEGIN
    CREATE TABLE [platform].[TenantSuspensions] (
        [Id] uniqueidentifier NOT NULL,
        [PlatformTenantId] uniqueidentifier NOT NULL,
        [Category] int NOT NULL,
        [Reason] nvarchar(500) NOT NULL,
        [SuspendedByUserId] uniqueidentifier NOT NULL,
        [ResolvedByUserId] uniqueidentifier NULL,
        [ResolvedUtc] datetimeoffset NULL,
        [ResolutionReason] nvarchar(500) NULL,
        [CreatedUtc] datetimeoffset NOT NULL,
        [LastModifiedUtc] datetimeoffset NULL,
        CONSTRAINT [PK_TenantSuspensions] PRIMARY KEY ([Id]),
        CONSTRAINT [FK_TenantSuspensions_Tenants_PlatformTenantId] FOREIGN KEY ([PlatformTenantId]) REFERENCES [platform].[Tenants] ([Id]) ON DELETE CASCADE
    );
END;

IF NOT EXISTS (
    SELECT * FROM [platform].[__EFMigrationsHistory]
    WHERE [MigrationId] = N'20261014085528_Tenants'
)
BEGIN
    CREATE TABLE [platform].[TenantTags] (
        [Id] uniqueidentifier NOT NULL,
        [PlatformTenantId] uniqueidentifier NOT NULL,
        [Value] varchar(32) NOT NULL,
        [CreatedUtc] datetimeoffset NOT NULL,
        [LastModifiedUtc] datetimeoffset NULL,
        CONSTRAINT [PK_TenantTags] PRIMARY KEY ([Id]),
        CONSTRAINT [FK_TenantTags_Tenants_PlatformTenantId] FOREIGN KEY ([PlatformTenantId]) REFERENCES [platform].[Tenants] ([Id]) ON DELETE CASCADE
    );
END;

IF NOT EXISTS (
    SELECT * FROM [platform].[__EFMigrationsHistory]
    WHERE [MigrationId] = N'20261014085528_Tenants'
)
BEGIN
    CREATE TABLE [platform].[PortalSlugs] (
        [Id] uniqueidentifier NOT NULL,
        [Slug] varchar(63) NOT NULL,
        [State] int NOT NULL,
        [PlatformTenantId] uniqueidentifier NULL,
        [PlatformTenantRegistrationId] uniqueidentifier NULL,
        [HeldUntilUtc] datetimeoffset NULL,
        [RowVersion] rowversion NULL,
        [CreatedUtc] datetimeoffset NOT NULL,
        [LastModifiedUtc] datetimeoffset NULL,
        CONSTRAINT [PK_PortalSlugs] PRIMARY KEY ([Id]),
        CONSTRAINT [FK_PortalSlugs_TenantRegistrations_PlatformTenantRegistrationId] FOREIGN KEY ([PlatformTenantRegistrationId]) REFERENCES [platform].[TenantRegistrations] ([Id]) ON DELETE NO ACTION,
        CONSTRAINT [FK_PortalSlugs_Tenants_PlatformTenantId] FOREIGN KEY ([PlatformTenantId]) REFERENCES [platform].[Tenants] ([Id]) ON DELETE NO ACTION
    );
END;

IF NOT EXISTS (
    SELECT * FROM [platform].[__EFMigrationsHistory]
    WHERE [MigrationId] = N'20261014085528_Tenants'
)
BEGIN
    CREATE TABLE [platform].[RegistrationTokens] (
        [Id] uniqueidentifier NOT NULL,
        [PlatformTenantRegistrationId] uniqueidentifier NOT NULL,
        [TokenHash] char(64) NOT NULL,
        [ExpiresUtc] datetimeoffset NOT NULL,
        [UsedUtc] datetimeoffset NULL,
        [RevokedUtc] datetimeoffset NULL,
        [CreatedUtc] datetimeoffset NOT NULL,
        [LastModifiedUtc] datetimeoffset NULL,
        CONSTRAINT [PK_RegistrationTokens] PRIMARY KEY ([Id]),
        CONSTRAINT [FK_RegistrationTokens_TenantRegistrations_PlatformTenantRegistrationId] FOREIGN KEY ([PlatformTenantRegistrationId]) REFERENCES [platform].[TenantRegistrations] ([Id]) ON DELETE CASCADE
    );
END;

IF NOT EXISTS (
    SELECT * FROM [platform].[__EFMigrationsHistory]
    WHERE [MigrationId] = N'20261014085528_Tenants'
)
BEGIN
    EXEC(N'CREATE INDEX [IX_OutboxMessages_NextAttemptUtc_CreatedUtc] ON [platform].[OutboxMessages] ([NextAttemptUtc], [CreatedUtc]) WHERE [ProcessedUtc] IS NULL');
END;

IF NOT EXISTS (
    SELECT * FROM [platform].[__EFMigrationsHistory]
    WHERE [MigrationId] = N'20261014085528_Tenants'
)
BEGIN
    EXEC(N'CREATE INDEX [IX_OutboxMessages_StreamId_CreatedUtc] ON [platform].[OutboxMessages] ([StreamId], [CreatedUtc]) WHERE [ProcessedUtc] IS NULL');
END;

IF NOT EXISTS (
    SELECT * FROM [platform].[__EFMigrationsHistory]
    WHERE [MigrationId] = N'20261014085528_Tenants'
)
BEGIN
    CREATE INDEX [IX_PortalSlugs_PlatformTenantId] ON [platform].[PortalSlugs] ([PlatformTenantId]);
END;

IF NOT EXISTS (
    SELECT * FROM [platform].[__EFMigrationsHistory]
    WHERE [MigrationId] = N'20261014085528_Tenants'
)
BEGIN
    CREATE INDEX [IX_PortalSlugs_PlatformTenantRegistrationId] ON [platform].[PortalSlugs] ([PlatformTenantRegistrationId]);
END;

IF NOT EXISTS (
    SELECT * FROM [platform].[__EFMigrationsHistory]
    WHERE [MigrationId] = N'20261014085528_Tenants'
)
BEGIN
    CREATE UNIQUE INDEX [IX_PortalSlugs_Slug] ON [platform].[PortalSlugs] ([Slug]);
END;

IF NOT EXISTS (
    SELECT * FROM [platform].[__EFMigrationsHistory]
    WHERE [MigrationId] = N'20261014085528_Tenants'
)
BEGIN
    CREATE INDEX [IX_RegistrationTokens_PlatformTenantRegistrationId_UsedUtc_RevokedUtc] ON [platform].[RegistrationTokens] ([PlatformTenantRegistrationId], [UsedUtc], [RevokedUtc]);
END;

IF NOT EXISTS (
    SELECT * FROM [platform].[__EFMigrationsHistory]
    WHERE [MigrationId] = N'20261014085528_Tenants'
)
BEGIN
    CREATE UNIQUE INDEX [IX_RegistrationTokens_TokenHash] ON [platform].[RegistrationTokens] ([TokenHash]);
END;

IF NOT EXISTS (
    SELECT * FROM [platform].[__EFMigrationsHistory]
    WHERE [MigrationId] = N'20261014085528_Tenants'
)
BEGIN
    CREATE INDEX [IX_TenantContacts_Email] ON [platform].[TenantContacts] ([Email]);
END;

IF NOT EXISTS (
    SELECT * FROM [platform].[__EFMigrationsHistory]
    WHERE [MigrationId] = N'20261014085528_Tenants'
)
BEGIN
    CREATE UNIQUE INDEX [IX_TenantContacts_PlatformTenantId_Role] ON [platform].[TenantContacts] ([PlatformTenantId], [Role]);
END;

IF NOT EXISTS (
    SELECT * FROM [platform].[__EFMigrationsHistory]
    WHERE [MigrationId] = N'20261014085528_Tenants'
)
BEGIN
    CREATE INDEX [IX_TenantLifecycleEvents_PlatformTenantId_CreatedUtc] ON [platform].[TenantLifecycleEvents] ([PlatformTenantId], [CreatedUtc]);
END;

IF NOT EXISTS (
    SELECT * FROM [platform].[__EFMigrationsHistory]
    WHERE [MigrationId] = N'20261014085528_Tenants'
)
BEGIN
    CREATE INDEX [IX_TenantNotes_AuthorUserId] ON [platform].[TenantNotes] ([AuthorUserId]);
END;

IF NOT EXISTS (
    SELECT * FROM [platform].[__EFMigrationsHistory]
    WHERE [MigrationId] = N'20261014085528_Tenants'
)
BEGIN
    CREATE INDEX [IX_TenantNotes_PlatformTenantId_CreatedUtc] ON [platform].[TenantNotes] ([PlatformTenantId], [CreatedUtc]);
END;

IF NOT EXISTS (
    SELECT * FROM [platform].[__EFMigrationsHistory]
    WHERE [MigrationId] = N'20261014085528_Tenants'
)
BEGIN
    CREATE UNIQUE INDEX [IX_TenantRegistrations_AccessTokenHash] ON [platform].[TenantRegistrations] ([AccessTokenHash]);
END;

IF NOT EXISTS (
    SELECT * FROM [platform].[__EFMigrationsHistory]
    WHERE [MigrationId] = N'20261014085528_Tenants'
)
BEGIN
    CREATE INDEX [IX_TenantRegistrations_CancelledByUserId] ON [platform].[TenantRegistrations] ([CancelledByUserId]);
END;

IF NOT EXISTS (
    SELECT * FROM [platform].[__EFMigrationsHistory]
    WHERE [MigrationId] = N'20261014085528_Tenants'
)
BEGIN
    CREATE INDEX [IX_TenantRegistrations_OwnerEmail] ON [platform].[TenantRegistrations] ([OwnerEmail]);
END;

IF NOT EXISTS (
    SELECT * FROM [platform].[__EFMigrationsHistory]
    WHERE [MigrationId] = N'20261014085528_Tenants'
)
BEGIN
    CREATE INDEX [IX_TenantRegistrations_PlatformTenantId] ON [platform].[TenantRegistrations] ([PlatformTenantId]);
END;

IF NOT EXISTS (
    SELECT * FROM [platform].[__EFMigrationsHistory]
    WHERE [MigrationId] = N'20261014085528_Tenants'
)
BEGIN
    CREATE INDEX [IX_TenantRegistrations_Status_CreatedUtc] ON [platform].[TenantRegistrations] ([Status], [CreatedUtc]);
END;

IF NOT EXISTS (
    SELECT * FROM [platform].[__EFMigrationsHistory]
    WHERE [MigrationId] = N'20261014085528_Tenants'
)
BEGIN
    CREATE INDEX [IX_Tenants_AccountManagerUserId] ON [platform].[Tenants] ([AccountManagerUserId]);
END;

IF NOT EXISTS (
    SELECT * FROM [platform].[__EFMigrationsHistory]
    WHERE [MigrationId] = N'20261014085528_Tenants'
)
BEGIN
    CREATE INDEX [IX_Tenants_CreatedByUserId] ON [platform].[Tenants] ([CreatedByUserId]);
END;

IF NOT EXISTS (
    SELECT * FROM [platform].[__EFMigrationsHistory]
    WHERE [MigrationId] = N'20261014085528_Tenants'
)
BEGIN
    CREATE UNIQUE INDEX [IX_Tenants_CurrentSlug] ON [platform].[Tenants] ([CurrentSlug]);
END;

IF NOT EXISTS (
    SELECT * FROM [platform].[__EFMigrationsHistory]
    WHERE [MigrationId] = N'20261014085528_Tenants'
)
BEGIN
    CREATE INDEX [IX_Tenants_Status_CreatedUtc] ON [platform].[Tenants] ([Status], [CreatedUtc]);
END;

IF NOT EXISTS (
    SELECT * FROM [platform].[__EFMigrationsHistory]
    WHERE [MigrationId] = N'20261014085528_Tenants'
)
BEGIN
    CREATE UNIQUE INDEX [IX_Tenants_TenantCode] ON [platform].[Tenants] ([TenantCode]);
END;

IF NOT EXISTS (
    SELECT * FROM [platform].[__EFMigrationsHistory]
    WHERE [MigrationId] = N'20261014085528_Tenants'
)
BEGIN
    CREATE INDEX [IX_TenantSuspensions_PlatformTenantId_ResolvedUtc] ON [platform].[TenantSuspensions] ([PlatformTenantId], [ResolvedUtc]);
END;

IF NOT EXISTS (
    SELECT * FROM [platform].[__EFMigrationsHistory]
    WHERE [MigrationId] = N'20261014085528_Tenants'
)
BEGIN
    CREATE UNIQUE INDEX [IX_TenantTags_PlatformTenantId_Value] ON [platform].[TenantTags] ([PlatformTenantId], [Value]);
END;

IF NOT EXISTS (
    SELECT * FROM [platform].[__EFMigrationsHistory]
    WHERE [MigrationId] = N'20261014085528_Tenants'
)
BEGIN
    CREATE INDEX [IX_TenantTags_Value] ON [platform].[TenantTags] ([Value]);
END;

IF NOT EXISTS (
    SELECT * FROM [platform].[__EFMigrationsHistory]
    WHERE [MigrationId] = N'20261014085528_Tenants'
)
BEGIN
    INSERT INTO [platform].[__EFMigrationsHistory] ([MigrationId], [ProductVersion])
    VALUES (N'20261014085528_Tenants', N'10.0.15');
END;

COMMIT;
GO

BEGIN TRANSACTION;
IF NOT EXISTS (
    SELECT * FROM [platform].[__EFMigrationsHistory]
    WHERE [MigrationId] = N'20261014162220_Subscriptions'
)
BEGIN
    CREATE TABLE [platform].[Plans] (
        [Id] uniqueidentifier NOT NULL,
        [Code] varchar(32) NOT NULL,
        [Status] int NOT NULL,
        [IsPublic] bit NOT NULL,
        [DisplayOrder] int NOT NULL,
        [CreatedByUserId] uniqueidentifier NOT NULL,
        [RowVersion] rowversion NULL,
        [CreatedUtc] datetimeoffset NOT NULL,
        [LastModifiedUtc] datetimeoffset NULL,
        CONSTRAINT [PK_Plans] PRIMARY KEY ([Id]),
        CONSTRAINT [FK_Plans_Users_CreatedByUserId] FOREIGN KEY ([CreatedByUserId]) REFERENCES [platform].[Users] ([Id]) ON DELETE NO ACTION
    );
END;

IF NOT EXISTS (
    SELECT * FROM [platform].[__EFMigrationsHistory]
    WHERE [MigrationId] = N'20261014162220_Subscriptions'
)
BEGIN
    CREATE TABLE [platform].[TenantLimitOverrides] (
        [Id] uniqueidentifier NOT NULL,
        [PlatformTenantId] uniqueidentifier NOT NULL,
        [Kind] int NOT NULL,
        [Value] int NOT NULL,
        [Reason] nvarchar(500) NOT NULL,
        [EndsUtc] datetimeoffset NULL,
        [SetByUserId] uniqueidentifier NOT NULL,
        [RemovedUtc] datetimeoffset NULL,
        [RemovedByUserId] uniqueidentifier NULL,
        [CreatedUtc] datetimeoffset NOT NULL,
        [LastModifiedUtc] datetimeoffset NULL,
        CONSTRAINT [PK_TenantLimitOverrides] PRIMARY KEY ([Id]),
        CONSTRAINT [FK_TenantLimitOverrides_Tenants_PlatformTenantId] FOREIGN KEY ([PlatformTenantId]) REFERENCES [platform].[Tenants] ([Id]) ON DELETE NO ACTION,
        CONSTRAINT [FK_TenantLimitOverrides_Users_RemovedByUserId] FOREIGN KEY ([RemovedByUserId]) REFERENCES [platform].[Users] ([Id]) ON DELETE NO ACTION,
        CONSTRAINT [FK_TenantLimitOverrides_Users_SetByUserId] FOREIGN KEY ([SetByUserId]) REFERENCES [platform].[Users] ([Id]) ON DELETE NO ACTION
    );
END;

IF NOT EXISTS (
    SELECT * FROM [platform].[__EFMigrationsHistory]
    WHERE [MigrationId] = N'20261014162220_Subscriptions'
)
BEGIN
    CREATE TABLE [platform].[PlanTranslations] (
        [PlatformPlanId] uniqueidentifier NOT NULL,
        [Language] varchar(8) NOT NULL,
        [Name] nvarchar(100) NOT NULL,
        [Description] nvarchar(1000) NULL,
        CONSTRAINT [PK_PlanTranslations] PRIMARY KEY ([PlatformPlanId], [Language]),
        CONSTRAINT [FK_PlanTranslations_Plans_PlatformPlanId] FOREIGN KEY ([PlatformPlanId]) REFERENCES [platform].[Plans] ([Id]) ON DELETE CASCADE
    );
END;

IF NOT EXISTS (
    SELECT * FROM [platform].[__EFMigrationsHistory]
    WHERE [MigrationId] = N'20261014162220_Subscriptions'
)
BEGIN
    CREATE TABLE [platform].[PlanVersions] (
        [Id] uniqueidentifier NOT NULL,
        [PlatformPlanId] uniqueidentifier NOT NULL,
        [Number] int NOT NULL,
        [Status] int NOT NULL,
        [CurrencyCode] char(3) NOT NULL,
        [MonthlyPricePerLicence] decimal(19,4) NOT NULL,
        [AnnualPricePerLicence] decimal(19,4) NOT NULL,
        [SetupFee] decimal(19,4) NOT NULL,
        [MinimumLicences] int NOT NULL,
        [TrialDays] int NULL,
        [PublishedUtc] datetimeoffset NULL,
        [PublishedByUserId] uniqueidentifier NULL,
        [CreatedUtc] datetimeoffset NOT NULL,
        [LastModifiedUtc] datetimeoffset NULL,
        CONSTRAINT [PK_PlanVersions] PRIMARY KEY ([Id]),
        CONSTRAINT [FK_PlanVersions_Plans_PlatformPlanId] FOREIGN KEY ([PlatformPlanId]) REFERENCES [platform].[Plans] ([Id]) ON DELETE CASCADE,
        CONSTRAINT [FK_PlanVersions_Users_PublishedByUserId] FOREIGN KEY ([PublishedByUserId]) REFERENCES [platform].[Users] ([Id]) ON DELETE NO ACTION
    );
END;

IF NOT EXISTS (
    SELECT * FROM [platform].[__EFMigrationsHistory]
    WHERE [MigrationId] = N'20261014162220_Subscriptions'
)
BEGIN
    CREATE TABLE [platform].[PlanVersionFeatures] (
        [Feature] int NOT NULL,
        [PlanVersionId] uniqueidentifier NOT NULL,
        CONSTRAINT [PK_PlanVersionFeatures] PRIMARY KEY ([PlanVersionId], [Feature]),
        CONSTRAINT [FK_PlanVersionFeatures_PlanVersions_PlanVersionId] FOREIGN KEY ([PlanVersionId]) REFERENCES [platform].[PlanVersions] ([Id]) ON DELETE CASCADE
    );
END;

IF NOT EXISTS (
    SELECT * FROM [platform].[__EFMigrationsHistory]
    WHERE [MigrationId] = N'20261014162220_Subscriptions'
)
BEGIN
    CREATE TABLE [platform].[PlanVersionLimits] (
        [Kind] int NOT NULL,
        [PlanVersionId] uniqueidentifier NOT NULL,
        [Value] int NOT NULL,
        CONSTRAINT [PK_PlanVersionLimits] PRIMARY KEY ([PlanVersionId], [Kind]),
        CONSTRAINT [FK_PlanVersionLimits_PlanVersions_PlanVersionId] FOREIGN KEY ([PlanVersionId]) REFERENCES [platform].[PlanVersions] ([Id]) ON DELETE CASCADE
    );
END;

IF NOT EXISTS (
    SELECT * FROM [platform].[__EFMigrationsHistory]
    WHERE [MigrationId] = N'20261014162220_Subscriptions'
)
BEGIN
    CREATE TABLE [platform].[Subscriptions] (
        [Id] uniqueidentifier NOT NULL,
        [PlatformTenantId] uniqueidentifier NOT NULL,
        [PlatformPlanId] uniqueidentifier NOT NULL,
        [PlanVersionId] uniqueidentifier NOT NULL,
        [Term] int NOT NULL,
        [Licences] int NOT NULL,
        [Status] int NOT NULL,
        [StatusChangedUtc] datetimeoffset NOT NULL,
        [TrialEndsUtc] datetimeoffset NULL,
        [PeriodStartUtc] datetimeoffset NULL,
        [PeriodEndUtc] datetimeoffset NULL,
        [SetupFeeCharged] bit NOT NULL,
        [CancelAtPeriodEnd] bit NOT NULL,
        [CancellationRequestedUtc] datetimeoffset NULL,
        [StatusBeforeSuspension] int NULL,
        [EndedUtc] datetimeoffset NULL,
        [EndReason] int NULL,
        [ScheduledPlanId] uniqueidentifier NULL,
        [ScheduledVersionId] uniqueidentifier NULL,
        [ScheduledTerm] int NULL,
        [ScheduledLicences] int NULL,
        [ScheduledEffectiveUtc] datetimeoffset NULL,
        [ScheduledByUserId] uniqueidentifier NULL,
        [ScheduledUtc] datetimeoffset NULL,
        [RowVersion] rowversion NULL,
        [CreatedUtc] datetimeoffset NOT NULL,
        [LastModifiedUtc] datetimeoffset NULL,
        CONSTRAINT [PK_Subscriptions] PRIMARY KEY ([Id]),
        CONSTRAINT [FK_Subscriptions_PlanVersions_PlanVersionId] FOREIGN KEY ([PlanVersionId]) REFERENCES [platform].[PlanVersions] ([Id]) ON DELETE NO ACTION,
        CONSTRAINT [FK_Subscriptions_Plans_PlatformPlanId] FOREIGN KEY ([PlatformPlanId]) REFERENCES [platform].[Plans] ([Id]) ON DELETE NO ACTION,
        CONSTRAINT [FK_Subscriptions_Tenants_PlatformTenantId] FOREIGN KEY ([PlatformTenantId]) REFERENCES [platform].[Tenants] ([Id]) ON DELETE NO ACTION
    );
END;

IF NOT EXISTS (
    SELECT * FROM [platform].[__EFMigrationsHistory]
    WHERE [MigrationId] = N'20261014162220_Subscriptions'
)
BEGIN
    CREATE TABLE [platform].[SubscriptionEvents] (
        [Id] uniqueidentifier NOT NULL,
        [PlatformSubscriptionId] uniqueidentifier NOT NULL,
        [PlatformTenantId] uniqueidentifier NOT NULL,
        [EventCode] varchar(100) NOT NULL,
        [FromStatus] int NULL,
        [ToStatus] int NOT NULL,
        [Reason] nvarchar(500) NULL,
        [ActorUserId] uniqueidentifier NULL,
        [Arguments] nvarchar(max) NOT NULL,
        [CreatedUtc] datetimeoffset NOT NULL,
        [LastModifiedUtc] datetimeoffset NULL,
        CONSTRAINT [PK_SubscriptionEvents] PRIMARY KEY ([Id]),
        CONSTRAINT [FK_SubscriptionEvents_Subscriptions_PlatformSubscriptionId] FOREIGN KEY ([PlatformSubscriptionId]) REFERENCES [platform].[Subscriptions] ([Id]) ON DELETE NO ACTION
    );
END;

IF NOT EXISTS (
    SELECT * FROM [platform].[__EFMigrationsHistory]
    WHERE [MigrationId] = N'20261014162220_Subscriptions'
)
BEGIN
    CREATE UNIQUE INDEX [IX_Plans_Code] ON [platform].[Plans] ([Code]);
END;

IF NOT EXISTS (
    SELECT * FROM [platform].[__EFMigrationsHistory]
    WHERE [MigrationId] = N'20261014162220_Subscriptions'
)
BEGIN
    CREATE INDEX [IX_Plans_CreatedByUserId] ON [platform].[Plans] ([CreatedByUserId]);
END;

IF NOT EXISTS (
    SELECT * FROM [platform].[__EFMigrationsHistory]
    WHERE [MigrationId] = N'20261014162220_Subscriptions'
)
BEGIN
    CREATE INDEX [IX_Plans_Status_IsPublic_DisplayOrder] ON [platform].[Plans] ([Status], [IsPublic], [DisplayOrder]);
END;

IF NOT EXISTS (
    SELECT * FROM [platform].[__EFMigrationsHistory]
    WHERE [MigrationId] = N'20261014162220_Subscriptions'
)
BEGIN
    EXEC(N'CREATE UNIQUE INDEX [IX_PlanVersions_OneDraft] ON [platform].[PlanVersions] ([PlatformPlanId]) WHERE [Status] = 0');
END;

IF NOT EXISTS (
    SELECT * FROM [platform].[__EFMigrationsHistory]
    WHERE [MigrationId] = N'20261014162220_Subscriptions'
)
BEGIN
    CREATE UNIQUE INDEX [IX_PlanVersions_PlatformPlanId_Number] ON [platform].[PlanVersions] ([PlatformPlanId], [Number]);
END;

IF NOT EXISTS (
    SELECT * FROM [platform].[__EFMigrationsHistory]
    WHERE [MigrationId] = N'20261014162220_Subscriptions'
)
BEGIN
    CREATE INDEX [IX_PlanVersions_PublishedByUserId] ON [platform].[PlanVersions] ([PublishedByUserId]);
END;

IF NOT EXISTS (
    SELECT * FROM [platform].[__EFMigrationsHistory]
    WHERE [MigrationId] = N'20261014162220_Subscriptions'
)
BEGIN
    CREATE INDEX [IX_SubscriptionEvents_PlatformSubscriptionId_CreatedUtc] ON [platform].[SubscriptionEvents] ([PlatformSubscriptionId], [CreatedUtc]);
END;

IF NOT EXISTS (
    SELECT * FROM [platform].[__EFMigrationsHistory]
    WHERE [MigrationId] = N'20261014162220_Subscriptions'
)
BEGIN
    CREATE INDEX [IX_SubscriptionEvents_PlatformTenantId_CreatedUtc] ON [platform].[SubscriptionEvents] ([PlatformTenantId], [CreatedUtc]);
END;

IF NOT EXISTS (
    SELECT * FROM [platform].[__EFMigrationsHistory]
    WHERE [MigrationId] = N'20261014162220_Subscriptions'
)
BEGIN
    EXEC(N'CREATE UNIQUE INDEX [IX_Subscriptions_OneCurrentPerTenant] ON [platform].[Subscriptions] ([PlatformTenantId]) WHERE [Status] <> 5');
END;

IF NOT EXISTS (
    SELECT * FROM [platform].[__EFMigrationsHistory]
    WHERE [MigrationId] = N'20261014162220_Subscriptions'
)
BEGIN
    CREATE INDEX [IX_Subscriptions_PlanVersionId] ON [platform].[Subscriptions] ([PlanVersionId]);
END;

IF NOT EXISTS (
    SELECT * FROM [platform].[__EFMigrationsHistory]
    WHERE [MigrationId] = N'20261014162220_Subscriptions'
)
BEGIN
    CREATE INDEX [IX_Subscriptions_PlatformPlanId_Status] ON [platform].[Subscriptions] ([PlatformPlanId], [Status]);
END;

IF NOT EXISTS (
    SELECT * FROM [platform].[__EFMigrationsHistory]
    WHERE [MigrationId] = N'20261014162220_Subscriptions'
)
BEGIN
    CREATE INDEX [IX_Subscriptions_Status_PeriodEndUtc] ON [platform].[Subscriptions] ([Status], [PeriodEndUtc]);
END;

IF NOT EXISTS (
    SELECT * FROM [platform].[__EFMigrationsHistory]
    WHERE [MigrationId] = N'20261014162220_Subscriptions'
)
BEGIN
    CREATE INDEX [IX_Subscriptions_Status_TrialEndsUtc] ON [platform].[Subscriptions] ([Status], [TrialEndsUtc]);
END;

IF NOT EXISTS (
    SELECT * FROM [platform].[__EFMigrationsHistory]
    WHERE [MigrationId] = N'20261014162220_Subscriptions'
)
BEGIN
    EXEC(N'CREATE UNIQUE INDEX [IX_TenantLimitOverrides_OneOpen] ON [platform].[TenantLimitOverrides] ([PlatformTenantId], [Kind]) WHERE [RemovedUtc] IS NULL');
END;

IF NOT EXISTS (
    SELECT * FROM [platform].[__EFMigrationsHistory]
    WHERE [MigrationId] = N'20261014162220_Subscriptions'
)
BEGIN
    CREATE INDEX [IX_TenantLimitOverrides_RemovedByUserId] ON [platform].[TenantLimitOverrides] ([RemovedByUserId]);
END;

IF NOT EXISTS (
    SELECT * FROM [platform].[__EFMigrationsHistory]
    WHERE [MigrationId] = N'20261014162220_Subscriptions'
)
BEGIN
    CREATE INDEX [IX_TenantLimitOverrides_SetByUserId] ON [platform].[TenantLimitOverrides] ([SetByUserId]);
END;

IF NOT EXISTS (
    SELECT * FROM [platform].[__EFMigrationsHistory]
    WHERE [MigrationId] = N'20261014162220_Subscriptions'
)
BEGIN
    INSERT INTO [platform].[__EFMigrationsHistory] ([MigrationId], [ProductVersion])
    VALUES (N'20261014162220_Subscriptions', N'10.0.15');
END;

COMMIT;
GO

BEGIN TRANSACTION;
IF NOT EXISTS (
    SELECT * FROM [platform].[__EFMigrationsHistory]
    WHERE [MigrationId] = N'20261014183204_CommercialFlexibility'
)
BEGIN
    DROP INDEX [IX_PlanVersions_OneDraft] ON [platform].[PlanVersions];
END;

IF NOT EXISTS (
    SELECT * FROM [platform].[__EFMigrationsHistory]
    WHERE [MigrationId] = N'20261014183204_CommercialFlexibility'
)
BEGIN
    ALTER TABLE [platform].[Subscriptions] ADD [SetupFeeOverride] decimal(19,4) NULL;
END;

IF NOT EXISTS (
    SELECT * FROM [platform].[__EFMigrationsHistory]
    WHERE [MigrationId] = N'20261014183204_CommercialFlexibility'
)
BEGIN
    ALTER TABLE [platform].[PlanVersions] ADD [RejectedByUserId] uniqueidentifier NULL;
END;

IF NOT EXISTS (
    SELECT * FROM [platform].[__EFMigrationsHistory]
    WHERE [MigrationId] = N'20261014183204_CommercialFlexibility'
)
BEGIN
    ALTER TABLE [platform].[PlanVersions] ADD [RejectionReason] nvarchar(500) NULL;
END;

IF NOT EXISTS (
    SELECT * FROM [platform].[__EFMigrationsHistory]
    WHERE [MigrationId] = N'20261014183204_CommercialFlexibility'
)
BEGIN
    ALTER TABLE [platform].[PlanVersions] ADD [SubmittedByUserId] uniqueidentifier NULL;
END;

IF NOT EXISTS (
    SELECT * FROM [platform].[__EFMigrationsHistory]
    WHERE [MigrationId] = N'20261014183204_CommercialFlexibility'
)
BEGIN
    ALTER TABLE [platform].[PlanVersions] ADD [SubmittedUtc] datetimeoffset NULL;
END;

IF NOT EXISTS (
    SELECT * FROM [platform].[__EFMigrationsHistory]
    WHERE [MigrationId] = N'20261014183204_CommercialFlexibility'
)
BEGIN
    CREATE TABLE [platform].[Offers] (
        [Id] uniqueidentifier NOT NULL,
        [TokenHash] varchar(128) NULL,
        [BoundEmail] nvarchar(254) NULL,
        [CompanyName] nvarchar(200) NOT NULL,
        [Reason] nvarchar(500) NOT NULL,
        [PlatformPlanId] uniqueidentifier NOT NULL,
        [Term] int NOT NULL,
        [Licences] int NOT NULL,
        [DiscountKind] int NULL,
        [DiscountValue] decimal(19,4) NULL,
        [DiscountDuration] int NULL,
        [DiscountPeriods] int NULL,
        [DiscountEndsUtc] datetimeoffset NULL,
        [SetupFeeOverride] decimal(19,4) NULL,
        [StartTrial] bit NOT NULL,
        [ExpiresUtc] datetimeoffset NOT NULL,
        [UsesAllowed] int NOT NULL,
        [Uses] int NOT NULL,
        [Status] int NOT NULL,
        [PreparedByUserId] uniqueidentifier NOT NULL,
        [SubmittedUtc] datetimeoffset NULL,
        [DecidedByUserId] uniqueidentifier NULL,
        [DecidedUtc] datetimeoffset NULL,
        [DecisionReason] nvarchar(500) NULL,
        [IssuedUtc] datetimeoffset NULL,
        [RevokedByUserId] uniqueidentifier NULL,
        [RevokedUtc] datetimeoffset NULL,
        [RowVersion] rowversion NULL,
        [CreatedUtc] datetimeoffset NOT NULL,
        [LastModifiedUtc] datetimeoffset NULL,
        CONSTRAINT [PK_Offers] PRIMARY KEY ([Id]),
        CONSTRAINT [FK_Offers_Plans_PlatformPlanId] FOREIGN KEY ([PlatformPlanId]) REFERENCES [platform].[Plans] ([Id]) ON DELETE NO ACTION,
        CONSTRAINT [FK_Offers_Users_DecidedByUserId] FOREIGN KEY ([DecidedByUserId]) REFERENCES [platform].[Users] ([Id]) ON DELETE NO ACTION,
        CONSTRAINT [FK_Offers_Users_PreparedByUserId] FOREIGN KEY ([PreparedByUserId]) REFERENCES [platform].[Users] ([Id]) ON DELETE NO ACTION,
        CONSTRAINT [FK_Offers_Users_RevokedByUserId] FOREIGN KEY ([RevokedByUserId]) REFERENCES [platform].[Users] ([Id]) ON DELETE NO ACTION
    );
END;

IF NOT EXISTS (
    SELECT * FROM [platform].[__EFMigrationsHistory]
    WHERE [MigrationId] = N'20261014183204_CommercialFlexibility'
)
BEGIN
    CREATE TABLE [platform].[OneTimeCharges] (
        [Id] uniqueidentifier NOT NULL,
        [PlatformSubscriptionId] uniqueidentifier NOT NULL,
        [Description] nvarchar(200) NOT NULL,
        [Amount] decimal(19,4) NOT NULL,
        [CurrencyCode] char(3) NOT NULL,
        [Reason] nvarchar(500) NOT NULL,
        [AddedByUserId] uniqueidentifier NULL,
        [Status] int NOT NULL,
        [CancelledByUserId] uniqueidentifier NULL,
        [CancelledUtc] datetimeoffset NULL,
        [CreatedUtc] datetimeoffset NOT NULL,
        [LastModifiedUtc] datetimeoffset NULL,
        CONSTRAINT [PK_OneTimeCharges] PRIMARY KEY ([Id]),
        CONSTRAINT [FK_OneTimeCharges_Subscriptions_PlatformSubscriptionId] FOREIGN KEY ([PlatformSubscriptionId]) REFERENCES [platform].[Subscriptions] ([Id]) ON DELETE CASCADE,
        CONSTRAINT [FK_OneTimeCharges_Users_AddedByUserId] FOREIGN KEY ([AddedByUserId]) REFERENCES [platform].[Users] ([Id]) ON DELETE NO ACTION,
        CONSTRAINT [FK_OneTimeCharges_Users_CancelledByUserId] FOREIGN KEY ([CancelledByUserId]) REFERENCES [platform].[Users] ([Id]) ON DELETE NO ACTION
    );
END;

IF NOT EXISTS (
    SELECT * FROM [platform].[__EFMigrationsHistory]
    WHERE [MigrationId] = N'20261014183204_CommercialFlexibility'
)
BEGIN
    CREATE TABLE [platform].[Promotions] (
        [Id] uniqueidentifier NOT NULL,
        [Code] varchar(32) NOT NULL,
        [DiscountKind] int NOT NULL,
        [DiscountValue] decimal(19,4) NOT NULL,
        [DiscountDuration] int NOT NULL,
        [DiscountPeriods] int NULL,
        [DiscountEndsUtc] datetimeoffset NULL,
        [ValidFromUtc] datetimeoffset NOT NULL,
        [ValidToUtc] datetimeoffset NULL,
        [Term] int NULL,
        [AtRegistration] bit NOT NULL,
        [ByStaff] bit NOT NULL,
        [RedemptionLimit] int NULL,
        [Redemptions] int NOT NULL,
        [Status] int NOT NULL,
        [DesignedByUserId] uniqueidentifier NOT NULL,
        [SubmittedByUserId] uniqueidentifier NULL,
        [DecidedByUserId] uniqueidentifier NULL,
        [DecidedUtc] datetimeoffset NULL,
        [DecisionReason] nvarchar(500) NULL,
        [RowVersion] rowversion NULL,
        [CreatedUtc] datetimeoffset NOT NULL,
        [LastModifiedUtc] datetimeoffset NULL,
        CONSTRAINT [PK_Promotions] PRIMARY KEY ([Id]),
        CONSTRAINT [FK_Promotions_Users_DecidedByUserId] FOREIGN KEY ([DecidedByUserId]) REFERENCES [platform].[Users] ([Id]) ON DELETE NO ACTION,
        CONSTRAINT [FK_Promotions_Users_DesignedByUserId] FOREIGN KEY ([DesignedByUserId]) REFERENCES [platform].[Users] ([Id]) ON DELETE NO ACTION,
        CONSTRAINT [FK_Promotions_Users_SubmittedByUserId] FOREIGN KEY ([SubmittedByUserId]) REFERENCES [platform].[Users] ([Id]) ON DELETE NO ACTION
    );
END;

IF NOT EXISTS (
    SELECT * FROM [platform].[__EFMigrationsHistory]
    WHERE [MigrationId] = N'20261014183204_CommercialFlexibility'
)
BEGIN
    CREATE TABLE [platform].[SalesSettings] (
        [Id] uniqueidentifier NOT NULL,
        [Key] varchar(20) NOT NULL,
        [MaxPercentWithoutApproval] decimal(5,2) NULL,
        [NoEndWithoutApproval] bit NOT NULL,
        [MaxOfferValidityDays] int NULL,
        [DiscountEndNoticeDays] int NULL,
        [PromotionCodesAtRegistration] bit NOT NULL,
        [UpdatedByUserId] uniqueidentifier NULL,
        [RowVersion] rowversion NULL,
        [CreatedUtc] datetimeoffset NOT NULL,
        [LastModifiedUtc] datetimeoffset NULL,
        CONSTRAINT [PK_SalesSettings] PRIMARY KEY ([Id]),
        CONSTRAINT [FK_SalesSettings_Users_UpdatedByUserId] FOREIGN KEY ([UpdatedByUserId]) REFERENCES [platform].[Users] ([Id]) ON DELETE NO ACTION
    );
END;

IF NOT EXISTS (
    SELECT * FROM [platform].[__EFMigrationsHistory]
    WHERE [MigrationId] = N'20261014183204_CommercialFlexibility'
)
BEGIN
    CREATE TABLE [platform].[SubscriptionDiscounts] (
        [Id] uniqueidentifier NOT NULL,
        [PlatformSubscriptionId] uniqueidentifier NOT NULL,
        [DiscountKind] int NOT NULL,
        [DiscountValue] decimal(19,4) NOT NULL,
        [DiscountDuration] int NOT NULL,
        [DiscountPeriods] int NULL,
        [DiscountEndsUtc] datetimeoffset NULL,
        [Source] int NOT NULL,
        [SourceId] uniqueidentifier NULL,
        [Reason] nvarchar(500) NOT NULL,
        [GrantedByUserId] uniqueidentifier NULL,
        [Status] int NOT NULL,
        [DecidedByUserId] uniqueidentifier NULL,
        [DecidedUtc] datetimeoffset NULL,
        [DecisionReason] nvarchar(500) NULL,
        [PeriodsUsed] int NOT NULL,
        [LastPeriodStartUtc] datetimeoffset NULL,
        [EndedUtc] datetimeoffset NULL,
        [EndReason] int NULL,
        [EndNoticeSentUtc] datetimeoffset NULL,
        [CreatedUtc] datetimeoffset NOT NULL,
        [LastModifiedUtc] datetimeoffset NULL,
        CONSTRAINT [PK_SubscriptionDiscounts] PRIMARY KEY ([Id]),
        CONSTRAINT [FK_SubscriptionDiscounts_Subscriptions_PlatformSubscriptionId] FOREIGN KEY ([PlatformSubscriptionId]) REFERENCES [platform].[Subscriptions] ([Id]) ON DELETE CASCADE,
        CONSTRAINT [FK_SubscriptionDiscounts_Users_DecidedByUserId] FOREIGN KEY ([DecidedByUserId]) REFERENCES [platform].[Users] ([Id]) ON DELETE NO ACTION,
        CONSTRAINT [FK_SubscriptionDiscounts_Users_GrantedByUserId] FOREIGN KEY ([GrantedByUserId]) REFERENCES [platform].[Users] ([Id]) ON DELETE NO ACTION
    );
END;

IF NOT EXISTS (
    SELECT * FROM [platform].[__EFMigrationsHistory]
    WHERE [MigrationId] = N'20261014183204_CommercialFlexibility'
)
BEGIN
    CREATE TABLE [platform].[OfferCharges] (
        [Id] int NOT NULL IDENTITY,
        [Description] nvarchar(200) NOT NULL,
        [Amount] decimal(19,4) NOT NULL,
        [OfferId] uniqueidentifier NOT NULL,
        CONSTRAINT [PK_OfferCharges] PRIMARY KEY ([Id]),
        CONSTRAINT [FK_OfferCharges_Offers_OfferId] FOREIGN KEY ([OfferId]) REFERENCES [platform].[Offers] ([Id]) ON DELETE CASCADE
    );
END;

IF NOT EXISTS (
    SELECT * FROM [platform].[__EFMigrationsHistory]
    WHERE [MigrationId] = N'20261014183204_CommercialFlexibility'
)
BEGIN
    CREATE TABLE [platform].[PromotionNames] (
        [Language] varchar(10) NOT NULL,
        [PromotionId] uniqueidentifier NOT NULL,
        [Name] nvarchar(100) NOT NULL,
        CONSTRAINT [PK_PromotionNames] PRIMARY KEY ([PromotionId], [Language]),
        CONSTRAINT [FK_PromotionNames_Promotions_PromotionId] FOREIGN KEY ([PromotionId]) REFERENCES [platform].[Promotions] ([Id]) ON DELETE CASCADE
    );
END;

IF NOT EXISTS (
    SELECT * FROM [platform].[__EFMigrationsHistory]
    WHERE [MigrationId] = N'20261014183204_CommercialFlexibility'
)
BEGIN
    CREATE TABLE [platform].[PromotionPlans] (
        [PlatformPlanId] uniqueidentifier NOT NULL,
        [PromotionId] uniqueidentifier NOT NULL,
        CONSTRAINT [PK_PromotionPlans] PRIMARY KEY ([PromotionId], [PlatformPlanId]),
        CONSTRAINT [FK_PromotionPlans_Plans_PlatformPlanId] FOREIGN KEY ([PlatformPlanId]) REFERENCES [platform].[Plans] ([Id]) ON DELETE NO ACTION,
        CONSTRAINT [FK_PromotionPlans_Promotions_PromotionId] FOREIGN KEY ([PromotionId]) REFERENCES [platform].[Promotions] ([Id]) ON DELETE CASCADE
    );
END;

IF NOT EXISTS (
    SELECT * FROM [platform].[__EFMigrationsHistory]
    WHERE [MigrationId] = N'20261014183204_CommercialFlexibility'
)
BEGIN
    CREATE TABLE [platform].[SalesFixedLimits] (
        [CurrencyCode] char(3) NOT NULL,
        [SalesSettingsId] uniqueidentifier NOT NULL,
        [Amount] decimal(19,4) NOT NULL,
        CONSTRAINT [PK_SalesFixedLimits] PRIMARY KEY ([SalesSettingsId], [CurrencyCode]),
        CONSTRAINT [FK_SalesFixedLimits_SalesSettings_SalesSettingsId] FOREIGN KEY ([SalesSettingsId]) REFERENCES [platform].[SalesSettings] ([Id]) ON DELETE CASCADE
    );
END;

IF NOT EXISTS (
    SELECT * FROM [platform].[__EFMigrationsHistory]
    WHERE [MigrationId] = N'20261014183204_CommercialFlexibility'
)
BEGIN
    EXEC(N'CREATE UNIQUE INDEX [IX_PlanVersions_OneDraft] ON [platform].[PlanVersions] ([PlatformPlanId]) WHERE [Status] IN (0, 3)');
END;

IF NOT EXISTS (
    SELECT * FROM [platform].[__EFMigrationsHistory]
    WHERE [MigrationId] = N'20261014183204_CommercialFlexibility'
)
BEGIN
    CREATE INDEX [IX_PlanVersions_RejectedByUserId] ON [platform].[PlanVersions] ([RejectedByUserId]);
END;

IF NOT EXISTS (
    SELECT * FROM [platform].[__EFMigrationsHistory]
    WHERE [MigrationId] = N'20261014183204_CommercialFlexibility'
)
BEGIN
    CREATE INDEX [IX_PlanVersions_SubmittedByUserId] ON [platform].[PlanVersions] ([SubmittedByUserId]);
END;

IF NOT EXISTS (
    SELECT * FROM [platform].[__EFMigrationsHistory]
    WHERE [MigrationId] = N'20261014183204_CommercialFlexibility'
)
BEGIN
    CREATE INDEX [IX_OfferCharges_OfferId] ON [platform].[OfferCharges] ([OfferId]);
END;

IF NOT EXISTS (
    SELECT * FROM [platform].[__EFMigrationsHistory]
    WHERE [MigrationId] = N'20261014183204_CommercialFlexibility'
)
BEGIN
    CREATE INDEX [IX_Offers_DecidedByUserId] ON [platform].[Offers] ([DecidedByUserId]);
END;

IF NOT EXISTS (
    SELECT * FROM [platform].[__EFMigrationsHistory]
    WHERE [MigrationId] = N'20261014183204_CommercialFlexibility'
)
BEGIN
    CREATE INDEX [IX_Offers_PlatformPlanId] ON [platform].[Offers] ([PlatformPlanId]);
END;

IF NOT EXISTS (
    SELECT * FROM [platform].[__EFMigrationsHistory]
    WHERE [MigrationId] = N'20261014183204_CommercialFlexibility'
)
BEGIN
    CREATE INDEX [IX_Offers_PreparedByUserId] ON [platform].[Offers] ([PreparedByUserId]);
END;

IF NOT EXISTS (
    SELECT * FROM [platform].[__EFMigrationsHistory]
    WHERE [MigrationId] = N'20261014183204_CommercialFlexibility'
)
BEGIN
    CREATE INDEX [IX_Offers_RevokedByUserId] ON [platform].[Offers] ([RevokedByUserId]);
END;

IF NOT EXISTS (
    SELECT * FROM [platform].[__EFMigrationsHistory]
    WHERE [MigrationId] = N'20261014183204_CommercialFlexibility'
)
BEGIN
    CREATE INDEX [IX_Offers_Status_ExpiresUtc] ON [platform].[Offers] ([Status], [ExpiresUtc]);
END;

IF NOT EXISTS (
    SELECT * FROM [platform].[__EFMigrationsHistory]
    WHERE [MigrationId] = N'20261014183204_CommercialFlexibility'
)
BEGIN
    EXEC(N'CREATE UNIQUE INDEX [IX_Offers_TokenHash] ON [platform].[Offers] ([TokenHash]) WHERE [TokenHash] IS NOT NULL');
END;

IF NOT EXISTS (
    SELECT * FROM [platform].[__EFMigrationsHistory]
    WHERE [MigrationId] = N'20261014183204_CommercialFlexibility'
)
BEGIN
    CREATE INDEX [IX_OneTimeCharges_AddedByUserId] ON [platform].[OneTimeCharges] ([AddedByUserId]);
END;

IF NOT EXISTS (
    SELECT * FROM [platform].[__EFMigrationsHistory]
    WHERE [MigrationId] = N'20261014183204_CommercialFlexibility'
)
BEGIN
    CREATE INDEX [IX_OneTimeCharges_CancelledByUserId] ON [platform].[OneTimeCharges] ([CancelledByUserId]);
END;

IF NOT EXISTS (
    SELECT * FROM [platform].[__EFMigrationsHistory]
    WHERE [MigrationId] = N'20261014183204_CommercialFlexibility'
)
BEGIN
    CREATE INDEX [IX_OneTimeCharges_PlatformSubscriptionId] ON [platform].[OneTimeCharges] ([PlatformSubscriptionId]);
END;

IF NOT EXISTS (
    SELECT * FROM [platform].[__EFMigrationsHistory]
    WHERE [MigrationId] = N'20261014183204_CommercialFlexibility'
)
BEGIN
    CREATE INDEX [IX_OneTimeCharges_Status] ON [platform].[OneTimeCharges] ([Status]);
END;

IF NOT EXISTS (
    SELECT * FROM [platform].[__EFMigrationsHistory]
    WHERE [MigrationId] = N'20261014183204_CommercialFlexibility'
)
BEGIN
    CREATE INDEX [IX_PromotionPlans_PlatformPlanId] ON [platform].[PromotionPlans] ([PlatformPlanId]);
END;

IF NOT EXISTS (
    SELECT * FROM [platform].[__EFMigrationsHistory]
    WHERE [MigrationId] = N'20261014183204_CommercialFlexibility'
)
BEGIN
    CREATE UNIQUE INDEX [IX_Promotions_Code] ON [platform].[Promotions] ([Code]);
END;

IF NOT EXISTS (
    SELECT * FROM [platform].[__EFMigrationsHistory]
    WHERE [MigrationId] = N'20261014183204_CommercialFlexibility'
)
BEGIN
    CREATE INDEX [IX_Promotions_DecidedByUserId] ON [platform].[Promotions] ([DecidedByUserId]);
END;

IF NOT EXISTS (
    SELECT * FROM [platform].[__EFMigrationsHistory]
    WHERE [MigrationId] = N'20261014183204_CommercialFlexibility'
)
BEGIN
    CREATE INDEX [IX_Promotions_DesignedByUserId] ON [platform].[Promotions] ([DesignedByUserId]);
END;

IF NOT EXISTS (
    SELECT * FROM [platform].[__EFMigrationsHistory]
    WHERE [MigrationId] = N'20261014183204_CommercialFlexibility'
)
BEGIN
    CREATE INDEX [IX_Promotions_Status] ON [platform].[Promotions] ([Status]);
END;

IF NOT EXISTS (
    SELECT * FROM [platform].[__EFMigrationsHistory]
    WHERE [MigrationId] = N'20261014183204_CommercialFlexibility'
)
BEGIN
    CREATE INDEX [IX_Promotions_SubmittedByUserId] ON [platform].[Promotions] ([SubmittedByUserId]);
END;

IF NOT EXISTS (
    SELECT * FROM [platform].[__EFMigrationsHistory]
    WHERE [MigrationId] = N'20261014183204_CommercialFlexibility'
)
BEGIN
    CREATE UNIQUE INDEX [IX_SalesSettings_Key] ON [platform].[SalesSettings] ([Key]);
END;

IF NOT EXISTS (
    SELECT * FROM [platform].[__EFMigrationsHistory]
    WHERE [MigrationId] = N'20261014183204_CommercialFlexibility'
)
BEGIN
    CREATE INDEX [IX_SalesSettings_UpdatedByUserId] ON [platform].[SalesSettings] ([UpdatedByUserId]);
END;

IF NOT EXISTS (
    SELECT * FROM [platform].[__EFMigrationsHistory]
    WHERE [MigrationId] = N'20261014183204_CommercialFlexibility'
)
BEGIN
    CREATE INDEX [IX_SubscriptionDiscounts_DecidedByUserId] ON [platform].[SubscriptionDiscounts] ([DecidedByUserId]);
END;

IF NOT EXISTS (
    SELECT * FROM [platform].[__EFMigrationsHistory]
    WHERE [MigrationId] = N'20261014183204_CommercialFlexibility'
)
BEGIN
    CREATE INDEX [IX_SubscriptionDiscounts_GrantedByUserId] ON [platform].[SubscriptionDiscounts] ([GrantedByUserId]);
END;

IF NOT EXISTS (
    SELECT * FROM [platform].[__EFMigrationsHistory]
    WHERE [MigrationId] = N'20261014183204_CommercialFlexibility'
)
BEGIN
    EXEC(N'CREATE UNIQUE INDEX [IX_SubscriptionDiscounts_OnePending] ON [platform].[SubscriptionDiscounts] ([PlatformSubscriptionId]) WHERE [Status] = 0');
END;

IF NOT EXISTS (
    SELECT * FROM [platform].[__EFMigrationsHistory]
    WHERE [MigrationId] = N'20261014183204_CommercialFlexibility'
)
BEGIN
    CREATE INDEX [IX_SubscriptionDiscounts_PlatformSubscriptionId_Status] ON [platform].[SubscriptionDiscounts] ([PlatformSubscriptionId], [Status]);
END;

IF NOT EXISTS (
    SELECT * FROM [platform].[__EFMigrationsHistory]
    WHERE [MigrationId] = N'20261014183204_CommercialFlexibility'
)
BEGIN
    CREATE INDEX [IX_SubscriptionDiscounts_Source_SourceId] ON [platform].[SubscriptionDiscounts] ([Source], [SourceId]);
END;

IF NOT EXISTS (
    SELECT * FROM [platform].[__EFMigrationsHistory]
    WHERE [MigrationId] = N'20261014183204_CommercialFlexibility'
)
BEGIN
    ALTER TABLE [platform].[PlanVersions] ADD CONSTRAINT [FK_PlanVersions_Users_RejectedByUserId] FOREIGN KEY ([RejectedByUserId]) REFERENCES [platform].[Users] ([Id]) ON DELETE NO ACTION;
END;

IF NOT EXISTS (
    SELECT * FROM [platform].[__EFMigrationsHistory]
    WHERE [MigrationId] = N'20261014183204_CommercialFlexibility'
)
BEGIN
    ALTER TABLE [platform].[PlanVersions] ADD CONSTRAINT [FK_PlanVersions_Users_SubmittedByUserId] FOREIGN KEY ([SubmittedByUserId]) REFERENCES [platform].[Users] ([Id]) ON DELETE NO ACTION;
END;

IF NOT EXISTS (
    SELECT * FROM [platform].[__EFMigrationsHistory]
    WHERE [MigrationId] = N'20261014183204_CommercialFlexibility'
)
BEGIN
    INSERT INTO [platform].[__EFMigrationsHistory] ([MigrationId], [ProductVersion])
    VALUES (N'20261014183204_CommercialFlexibility', N'10.0.15');
END;

COMMIT;
GO

BEGIN TRANSACTION;
IF NOT EXISTS (
    SELECT * FROM [platform].[__EFMigrationsHistory]
    WHERE [MigrationId] = N'20261016013712_Billing'
)
BEGIN
    ALTER TABLE [platform].[Tenants] ADD [TaxExempt] bit NOT NULL DEFAULT CAST(0 AS bit);
END;

IF NOT EXISTS (
    SELECT * FROM [platform].[__EFMigrationsHistory]
    WHERE [MigrationId] = N'20261016013712_Billing'
)
BEGIN
    ALTER TABLE [platform].[Tenants] ADD [TaxExemptionReason] nvarchar(500) NULL;
END;

IF NOT EXISTS (
    SELECT * FROM [platform].[__EFMigrationsHistory]
    WHERE [MigrationId] = N'20261016013712_Billing'
)
BEGIN
    ALTER TABLE [platform].[Tenants] ADD [TaxExemptionReference] nvarchar(100) NULL;
END;

IF NOT EXISTS (
    SELECT * FROM [platform].[__EFMigrationsHistory]
    WHERE [MigrationId] = N'20261016013712_Billing'
)
BEGIN
    ALTER TABLE [platform].[Tenants] ADD [TaxId] nvarchar(40) NULL;
END;

IF NOT EXISTS (
    SELECT * FROM [platform].[__EFMigrationsHistory]
    WHERE [MigrationId] = N'20261016013712_Billing'
)
BEGIN
    CREATE TABLE [platform].[BillingSettings] (
        [Id] uniqueidentifier NOT NULL,
        [Key] varchar(16) NOT NULL,
        [PaymentTermsDays] int NULL,
        [InvoicePrefix] varchar(8) NOT NULL,
        [CreditNotePrefix] varchar(8) NOT NULL,
        [ReceiptPrefix] varchar(8) NOT NULL,
        [PaperSize] int NOT NULL,
        [EmailDocuments] bit NOT NULL,
        [UpdatedByUserId] uniqueidentifier NULL,
        [RowVersion] rowversion NULL,
        [CreatedUtc] datetimeoffset NOT NULL,
        [LastModifiedUtc] datetimeoffset NULL,
        CONSTRAINT [PK_BillingSettings] PRIMARY KEY ([Id]),
        CONSTRAINT [FK_BillingSettings_Users_UpdatedByUserId] FOREIGN KEY ([UpdatedByUserId]) REFERENCES [platform].[Users] ([Id]) ON DELETE NO ACTION
    );
END;

IF NOT EXISTS (
    SELECT * FROM [platform].[__EFMigrationsHistory]
    WHERE [MigrationId] = N'20261016013712_Billing'
)
BEGIN
    CREATE TABLE [platform].[CompanyProfile] (
        [Id] uniqueidentifier NOT NULL,
        [Key] varchar(16) NOT NULL,
        [TaxId] nvarchar(40) NULL,
        [Website] nvarchar(200) NULL,
        [Logo] varbinary(max) NULL,
        [LogoContentType] varchar(16) NULL,
        [UpdatedByUserId] uniqueidentifier NULL,
        [RowVersion] rowversion NULL,
        [Email] nvarchar(254) NOT NULL,
        [LegalName] nvarchar(200) NOT NULL,
        [Phone] varchar(16) NOT NULL,
        [TradingName] nvarchar(200) NULL,
        [City] nvarchar(100) NOT NULL,
        [CountryCode] char(2) NOT NULL,
        [AddressLine1] nvarchar(200) NOT NULL,
        [AddressLine2] nvarchar(200) NULL,
        [PostalCode] nvarchar(20) NULL,
        [StateProvince] nvarchar(100) NULL,
        [CreatedUtc] datetimeoffset NOT NULL,
        [LastModifiedUtc] datetimeoffset NULL,
        CONSTRAINT [PK_CompanyProfile] PRIMARY KEY ([Id]),
        CONSTRAINT [FK_CompanyProfile_Users_UpdatedByUserId] FOREIGN KEY ([UpdatedByUserId]) REFERENCES [platform].[Users] ([Id]) ON DELETE NO ACTION
    );
END;

IF NOT EXISTS (
    SELECT * FROM [platform].[__EFMigrationsHistory]
    WHERE [MigrationId] = N'20261016013712_Billing'
)
BEGIN
    CREATE TABLE [platform].[Invoices] (
        [Id] uniqueidentifier NOT NULL,
        [PlatformTenantId] uniqueidentifier NOT NULL,
        [PlatformSubscriptionId] uniqueidentifier NULL,
        [Kind] int NOT NULL,
        [Number] varchar(32) NOT NULL,
        [SourceKey] varchar(120) NOT NULL,
        [Status] int NOT NULL,
        [CurrencyCode] char(3) NOT NULL,
        [Language] varchar(8) NOT NULL,
        [IssuedUtc] datetimeoffset NOT NULL,
        [DueUtc] datetimeoffset NOT NULL,
        [PeriodStartUtc] datetimeoffset NULL,
        [PeriodEndUtc] datetimeoffset NULL,
        [NetTotal] decimal(18,2) NOT NULL,
        [DiscountTotal] decimal(18,2) NOT NULL,
        [TaxTotal] decimal(18,2) NOT NULL,
        [Total] decimal(18,2) NOT NULL,
        [PaidTotal] decimal(18,2) NOT NULL,
        [CreditedTotal] decimal(18,2) NOT NULL,
        [Balance] decimal(18,2) NOT NULL,
        [PastDueUtc] datetimeoffset NULL,
        [RowVersion] rowversion NULL,
        [CustomerAddress] nvarchar(600) NOT NULL,
        [CustomerEmail] nvarchar(254) NOT NULL,
        [CustomerName] nvarchar(200) NOT NULL,
        [CustomerTaxId] nvarchar(40) NULL,
        [CreatedUtc] datetimeoffset NOT NULL,
        [LastModifiedUtc] datetimeoffset NULL,
        CONSTRAINT [PK_Invoices] PRIMARY KEY ([Id]),
        CONSTRAINT [FK_Invoices_Subscriptions_PlatformSubscriptionId] FOREIGN KEY ([PlatformSubscriptionId]) REFERENCES [platform].[Subscriptions] ([Id]) ON DELETE NO ACTION,
        CONSTRAINT [FK_Invoices_Tenants_PlatformTenantId] FOREIGN KEY ([PlatformTenantId]) REFERENCES [platform].[Tenants] ([Id]) ON DELETE NO ACTION
    );
END;

IF NOT EXISTS (
    SELECT * FROM [platform].[__EFMigrationsHistory]
    WHERE [MigrationId] = N'20261016013712_Billing'
)
BEGIN
    CREATE TABLE [platform].[NumberSequences] (
        [Id] uniqueidentifier NOT NULL,
        [Kind] int NOT NULL,
        [Year] int NOT NULL,
        [NextValue] int NOT NULL,
        [RowVersion] rowversion NULL,
        [CreatedUtc] datetimeoffset NOT NULL,
        [LastModifiedUtc] datetimeoffset NULL,
        CONSTRAINT [PK_NumberSequences] PRIMARY KEY ([Id])
    );
END;

IF NOT EXISTS (
    SELECT * FROM [platform].[__EFMigrationsHistory]
    WHERE [MigrationId] = N'20261016013712_Billing'
)
BEGIN
    CREATE TABLE [platform].[TaxRates] (
        [Id] uniqueidentifier NOT NULL,
        [CountryCode] char(2) NOT NULL,
        [RegionCode] nvarchar(64) NULL,
        [Rate] decimal(9,4) NOT NULL,
        [Label] nvarchar(40) NOT NULL,
        [ValidFromUtc] datetimeoffset NOT NULL,
        [CreatedByUserId] uniqueidentifier NOT NULL,
        [CreatedUtc] datetimeoffset NOT NULL,
        [LastModifiedUtc] datetimeoffset NULL,
        CONSTRAINT [PK_TaxRates] PRIMARY KEY ([Id]),
        CONSTRAINT [FK_TaxRates_Users_CreatedByUserId] FOREIGN KEY ([CreatedByUserId]) REFERENCES [platform].[Users] ([Id]) ON DELETE NO ACTION
    );
END;

IF NOT EXISTS (
    SELECT * FROM [platform].[__EFMigrationsHistory]
    WHERE [MigrationId] = N'20261016013712_Billing'
)
BEGIN
    CREATE TABLE [platform].[BillingTexts] (
        [Id] int NOT NULL IDENTITY,
        [Language] varchar(8) NOT NULL,
        [PaymentInstructions] nvarchar(1000) NULL,
        [Footer] nvarchar(1000) NULL,
        [BillingSettingsId] uniqueidentifier NOT NULL,
        CONSTRAINT [PK_BillingTexts] PRIMARY KEY ([Id]),
        CONSTRAINT [FK_BillingTexts_BillingSettings_BillingSettingsId] FOREIGN KEY ([BillingSettingsId]) REFERENCES [platform].[BillingSettings] ([Id]) ON DELETE CASCADE
    );
END;

IF NOT EXISTS (
    SELECT * FROM [platform].[__EFMigrationsHistory]
    WHERE [MigrationId] = N'20261016013712_Billing'
)
BEGIN
    CREATE TABLE [platform].[BillingDocuments] (
        [Id] uniqueidentifier NOT NULL,
        [Kind] int NOT NULL,
        [PlatformInvoiceId] uniqueidentifier NOT NULL,
        [OwnerId] uniqueidentifier NOT NULL,
        [Number] varchar(32) NOT NULL,
        [Language] varchar(8) NOT NULL,
        [Content] varbinary(max) NOT NULL,
        [Sha256] char(64) NOT NULL,
        [CreatedUtc] datetimeoffset NOT NULL,
        [LastModifiedUtc] datetimeoffset NULL,
        CONSTRAINT [PK_BillingDocuments] PRIMARY KEY ([Id]),
        CONSTRAINT [FK_BillingDocuments_Invoices_PlatformInvoiceId] FOREIGN KEY ([PlatformInvoiceId]) REFERENCES [platform].[Invoices] ([Id]) ON DELETE NO ACTION
    );
END;

IF NOT EXISTS (
    SELECT * FROM [platform].[__EFMigrationsHistory]
    WHERE [MigrationId] = N'20261016013712_Billing'
)
BEGIN
    CREATE TABLE [platform].[CreditNotes] (
        [Id] uniqueidentifier NOT NULL,
        [PlatformInvoiceId] uniqueidentifier NOT NULL,
        [Number] varchar(32) NULL,
        [Amount] decimal(18,2) NOT NULL,
        [TaxPart] decimal(18,2) NOT NULL,
        [IsVoid] bit NOT NULL,
        [Reason] nvarchar(500) NOT NULL,
        [Status] int NOT NULL,
        [RequestedByUserId] uniqueidentifier NOT NULL,
        [DecidedByUserId] uniqueidentifier NULL,
        [DecidedUtc] datetimeoffset NULL,
        [DecisionReason] nvarchar(500) NULL,
        [CreatedUtc] datetimeoffset NOT NULL,
        [LastModifiedUtc] datetimeoffset NULL,
        CONSTRAINT [PK_CreditNotes] PRIMARY KEY ([Id]),
        CONSTRAINT [FK_CreditNotes_Invoices_PlatformInvoiceId] FOREIGN KEY ([PlatformInvoiceId]) REFERENCES [platform].[Invoices] ([Id]) ON DELETE CASCADE,
        CONSTRAINT [FK_CreditNotes_Users_DecidedByUserId] FOREIGN KEY ([DecidedByUserId]) REFERENCES [platform].[Users] ([Id]) ON DELETE NO ACTION,
        CONSTRAINT [FK_CreditNotes_Users_RequestedByUserId] FOREIGN KEY ([RequestedByUserId]) REFERENCES [platform].[Users] ([Id]) ON DELETE NO ACTION
    );
END;

IF NOT EXISTS (
    SELECT * FROM [platform].[__EFMigrationsHistory]
    WHERE [MigrationId] = N'20261016013712_Billing'
)
BEGIN
    CREATE TABLE [platform].[InvoiceEvents] (
        [Id] uniqueidentifier NOT NULL,
        [PlatformInvoiceId] uniqueidentifier NOT NULL,
        [EventCode] varchar(100) NOT NULL,
        [ActorUserId] uniqueidentifier NULL,
        [Reason] nvarchar(500) NULL,
        [Arguments] nvarchar(max) NOT NULL,
        [CreatedUtc] datetimeoffset NOT NULL,
        [LastModifiedUtc] datetimeoffset NULL,
        CONSTRAINT [PK_InvoiceEvents] PRIMARY KEY ([Id]),
        CONSTRAINT [FK_InvoiceEvents_Invoices_PlatformInvoiceId] FOREIGN KEY ([PlatformInvoiceId]) REFERENCES [platform].[Invoices] ([Id]) ON DELETE NO ACTION
    );
END;

IF NOT EXISTS (
    SELECT * FROM [platform].[__EFMigrationsHistory]
    WHERE [MigrationId] = N'20261016013712_Billing'
)
BEGIN
    CREATE TABLE [platform].[InvoiceLines] (
        [Id] uniqueidentifier NOT NULL,
        [PlatformInvoiceId] uniqueidentifier NOT NULL,
        [Position] int NOT NULL,
        [Kind] int NOT NULL,
        [TextKey] varchar(100) NOT NULL,
        [Arguments] nvarchar(max) NOT NULL,
        [Quantity] decimal(18,2) NOT NULL,
        [UnitPrice] decimal(18,2) NOT NULL,
        [Net] decimal(18,2) NOT NULL,
        [TaxRate] decimal(9,4) NOT NULL,
        [TaxLabel] nvarchar(40) NULL,
        [Tax] decimal(18,2) NOT NULL,
        [SourceId] uniqueidentifier NULL,
        [CreatedUtc] datetimeoffset NOT NULL,
        [LastModifiedUtc] datetimeoffset NULL,
        CONSTRAINT [PK_InvoiceLines] PRIMARY KEY ([Id]),
        CONSTRAINT [FK_InvoiceLines_Invoices_PlatformInvoiceId] FOREIGN KEY ([PlatformInvoiceId]) REFERENCES [platform].[Invoices] ([Id]) ON DELETE CASCADE
    );
END;

IF NOT EXISTS (
    SELECT * FROM [platform].[__EFMigrationsHistory]
    WHERE [MigrationId] = N'20261016013712_Billing'
)
BEGIN
    CREATE TABLE [platform].[Payments] (
        [Id] uniqueidentifier NOT NULL,
        [PlatformInvoiceId] uniqueidentifier NOT NULL,
        [ReceiptNumber] varchar(32) NOT NULL,
        [Amount] decimal(18,2) NOT NULL,
        [Method] int NOT NULL,
        [ReceivedUtc] datetimeoffset NOT NULL,
        [Reference] nvarchar(100) NULL,
        [Note] nvarchar(500) NULL,
        [RecordedByUserId] uniqueidentifier NULL,
        [Status] int NOT NULL,
        [ReversedByUserId] uniqueidentifier NULL,
        [ReversedUtc] datetimeoffset NULL,
        [ReversalReason] nvarchar(500) NULL,
        [CreatedUtc] datetimeoffset NOT NULL,
        [LastModifiedUtc] datetimeoffset NULL,
        CONSTRAINT [PK_Payments] PRIMARY KEY ([Id]),
        CONSTRAINT [FK_Payments_Invoices_PlatformInvoiceId] FOREIGN KEY ([PlatformInvoiceId]) REFERENCES [platform].[Invoices] ([Id]) ON DELETE CASCADE,
        CONSTRAINT [FK_Payments_Users_RecordedByUserId] FOREIGN KEY ([RecordedByUserId]) REFERENCES [platform].[Users] ([Id]) ON DELETE NO ACTION,
        CONSTRAINT [FK_Payments_Users_ReversedByUserId] FOREIGN KEY ([ReversedByUserId]) REFERENCES [platform].[Users] ([Id]) ON DELETE NO ACTION
    );
END;

IF NOT EXISTS (
    SELECT * FROM [platform].[__EFMigrationsHistory]
    WHERE [MigrationId] = N'20261016013712_Billing'
)
BEGIN
    CREATE UNIQUE INDEX [IX_BillingDocuments_Kind_OwnerId] ON [platform].[BillingDocuments] ([Kind], [OwnerId]);
END;

IF NOT EXISTS (
    SELECT * FROM [platform].[__EFMigrationsHistory]
    WHERE [MigrationId] = N'20261016013712_Billing'
)
BEGIN
    CREATE INDEX [IX_BillingDocuments_PlatformInvoiceId] ON [platform].[BillingDocuments] ([PlatformInvoiceId]);
END;

IF NOT EXISTS (
    SELECT * FROM [platform].[__EFMigrationsHistory]
    WHERE [MigrationId] = N'20261016013712_Billing'
)
BEGIN
    CREATE UNIQUE INDEX [IX_BillingSettings_Key] ON [platform].[BillingSettings] ([Key]);
END;

IF NOT EXISTS (
    SELECT * FROM [platform].[__EFMigrationsHistory]
    WHERE [MigrationId] = N'20261016013712_Billing'
)
BEGIN
    CREATE INDEX [IX_BillingSettings_UpdatedByUserId] ON [platform].[BillingSettings] ([UpdatedByUserId]);
END;

IF NOT EXISTS (
    SELECT * FROM [platform].[__EFMigrationsHistory]
    WHERE [MigrationId] = N'20261016013712_Billing'
)
BEGIN
    CREATE INDEX [IX_BillingTexts_BillingSettingsId] ON [platform].[BillingTexts] ([BillingSettingsId]);
END;

IF NOT EXISTS (
    SELECT * FROM [platform].[__EFMigrationsHistory]
    WHERE [MigrationId] = N'20261016013712_Billing'
)
BEGIN
    CREATE UNIQUE INDEX [IX_CompanyProfile_Key] ON [platform].[CompanyProfile] ([Key]);
END;

IF NOT EXISTS (
    SELECT * FROM [platform].[__EFMigrationsHistory]
    WHERE [MigrationId] = N'20261016013712_Billing'
)
BEGIN
    CREATE INDEX [IX_CompanyProfile_UpdatedByUserId] ON [platform].[CompanyProfile] ([UpdatedByUserId]);
END;

IF NOT EXISTS (
    SELECT * FROM [platform].[__EFMigrationsHistory]
    WHERE [MigrationId] = N'20261016013712_Billing'
)
BEGIN
    CREATE INDEX [IX_CreditNotes_DecidedByUserId] ON [platform].[CreditNotes] ([DecidedByUserId]);
END;

IF NOT EXISTS (
    SELECT * FROM [platform].[__EFMigrationsHistory]
    WHERE [MigrationId] = N'20261016013712_Billing'
)
BEGIN
    EXEC(N'CREATE UNIQUE INDEX [IX_CreditNotes_Number] ON [platform].[CreditNotes] ([Number]) WHERE [Number] IS NOT NULL');
END;

IF NOT EXISTS (
    SELECT * FROM [platform].[__EFMigrationsHistory]
    WHERE [MigrationId] = N'20261016013712_Billing'
)
BEGIN
    EXEC(N'CREATE UNIQUE INDEX [IX_CreditNotes_OnePending] ON [platform].[CreditNotes] ([PlatformInvoiceId]) WHERE [Status] = 0');
END;

IF NOT EXISTS (
    SELECT * FROM [platform].[__EFMigrationsHistory]
    WHERE [MigrationId] = N'20261016013712_Billing'
)
BEGIN
    CREATE INDEX [IX_CreditNotes_RequestedByUserId] ON [platform].[CreditNotes] ([RequestedByUserId]);
END;

IF NOT EXISTS (
    SELECT * FROM [platform].[__EFMigrationsHistory]
    WHERE [MigrationId] = N'20261016013712_Billing'
)
BEGIN
    CREATE INDEX [IX_InvoiceEvents_PlatformInvoiceId_CreatedUtc] ON [platform].[InvoiceEvents] ([PlatformInvoiceId], [CreatedUtc]);
END;

IF NOT EXISTS (
    SELECT * FROM [platform].[__EFMigrationsHistory]
    WHERE [MigrationId] = N'20261016013712_Billing'
)
BEGIN
    CREATE INDEX [IX_InvoiceLines_PlatformInvoiceId] ON [platform].[InvoiceLines] ([PlatformInvoiceId]);
END;

IF NOT EXISTS (
    SELECT * FROM [platform].[__EFMigrationsHistory]
    WHERE [MigrationId] = N'20261016013712_Billing'
)
BEGIN
    CREATE UNIQUE INDEX [IX_Invoices_Number] ON [platform].[Invoices] ([Number]);
END;

IF NOT EXISTS (
    SELECT * FROM [platform].[__EFMigrationsHistory]
    WHERE [MigrationId] = N'20261016013712_Billing'
)
BEGIN
    CREATE INDEX [IX_Invoices_PlatformSubscriptionId_Status] ON [platform].[Invoices] ([PlatformSubscriptionId], [Status]);
END;

IF NOT EXISTS (
    SELECT * FROM [platform].[__EFMigrationsHistory]
    WHERE [MigrationId] = N'20261016013712_Billing'
)
BEGIN
    CREATE INDEX [IX_Invoices_PlatformTenantId_IssuedUtc] ON [platform].[Invoices] ([PlatformTenantId], [IssuedUtc]);
END;

IF NOT EXISTS (
    SELECT * FROM [platform].[__EFMigrationsHistory]
    WHERE [MigrationId] = N'20261016013712_Billing'
)
BEGIN
    CREATE UNIQUE INDEX [IX_Invoices_SourceKey] ON [platform].[Invoices] ([SourceKey]);
END;

IF NOT EXISTS (
    SELECT * FROM [platform].[__EFMigrationsHistory]
    WHERE [MigrationId] = N'20261016013712_Billing'
)
BEGIN
    CREATE INDEX [IX_Invoices_Status_DueUtc] ON [platform].[Invoices] ([Status], [DueUtc]);
END;

IF NOT EXISTS (
    SELECT * FROM [platform].[__EFMigrationsHistory]
    WHERE [MigrationId] = N'20261016013712_Billing'
)
BEGIN
    CREATE UNIQUE INDEX [IX_NumberSequences_Kind_Year] ON [platform].[NumberSequences] ([Kind], [Year]);
END;

IF NOT EXISTS (
    SELECT * FROM [platform].[__EFMigrationsHistory]
    WHERE [MigrationId] = N'20261016013712_Billing'
)
BEGIN
    CREATE INDEX [IX_Payments_PlatformInvoiceId] ON [platform].[Payments] ([PlatformInvoiceId]);
END;

IF NOT EXISTS (
    SELECT * FROM [platform].[__EFMigrationsHistory]
    WHERE [MigrationId] = N'20261016013712_Billing'
)
BEGIN
    CREATE UNIQUE INDEX [IX_Payments_ReceiptNumber] ON [platform].[Payments] ([ReceiptNumber]);
END;

IF NOT EXISTS (
    SELECT * FROM [platform].[__EFMigrationsHistory]
    WHERE [MigrationId] = N'20261016013712_Billing'
)
BEGIN
    CREATE INDEX [IX_Payments_ReceivedUtc] ON [platform].[Payments] ([ReceivedUtc]);
END;

IF NOT EXISTS (
    SELECT * FROM [platform].[__EFMigrationsHistory]
    WHERE [MigrationId] = N'20261016013712_Billing'
)
BEGIN
    CREATE INDEX [IX_Payments_RecordedByUserId] ON [platform].[Payments] ([RecordedByUserId]);
END;

IF NOT EXISTS (
    SELECT * FROM [platform].[__EFMigrationsHistory]
    WHERE [MigrationId] = N'20261016013712_Billing'
)
BEGIN
    CREATE INDEX [IX_Payments_ReversedByUserId] ON [platform].[Payments] ([ReversedByUserId]);
END;

IF NOT EXISTS (
    SELECT * FROM [platform].[__EFMigrationsHistory]
    WHERE [MigrationId] = N'20261016013712_Billing'
)
BEGIN
    CREATE INDEX [IX_TaxRates_CountryCode_RegionCode_ValidFromUtc] ON [platform].[TaxRates] ([CountryCode], [RegionCode], [ValidFromUtc]);
END;

IF NOT EXISTS (
    SELECT * FROM [platform].[__EFMigrationsHistory]
    WHERE [MigrationId] = N'20261016013712_Billing'
)
BEGIN
    CREATE INDEX [IX_TaxRates_CreatedByUserId] ON [platform].[TaxRates] ([CreatedByUserId]);
END;

IF NOT EXISTS (
    SELECT * FROM [platform].[__EFMigrationsHistory]
    WHERE [MigrationId] = N'20261016013712_Billing'
)
BEGIN
    INSERT INTO [platform].[__EFMigrationsHistory] ([MigrationId], [ProductVersion])
    VALUES (N'20261016013712_Billing', N'10.0.15');
END;

COMMIT;
GO

BEGIN TRANSACTION;
IF NOT EXISTS (
    SELECT * FROM [platform].[__EFMigrationsHistory]
    WHERE [MigrationId] = N'20261016041409_Payments'
)
BEGIN
    ALTER TABLE [platform].[Invoices] ADD [RefundedTotal] decimal(18,2) NOT NULL DEFAULT 0.0;
END;

IF NOT EXISTS (
    SELECT * FROM [platform].[__EFMigrationsHistory]
    WHERE [MigrationId] = N'20261016041409_Payments'
)
BEGIN
    CREATE TABLE [platform].[MerchantAccounts] (
        [Id] uniqueidentifier NOT NULL,
        [Key] varchar(20) NOT NULL,
        [Provider] int NOT NULL,
        [Mode] int NOT NULL,
        [PublishableKey] varchar(255) NULL,
        [AcceptedCurrencies] varchar(40) NOT NULL,
        [CardPaymentsEnabled] bit NOT NULL,
        [LastCheckedUtc] datetimeoffset NULL,
        [LastCheckSucceeded] bit NOT NULL,
        [LastCheckCode] varchar(60) NULL,
        [UpdatedByUserId] uniqueidentifier NULL,
        [RowVersion] rowversion NULL,
        [CreatedUtc] datetimeoffset NOT NULL,
        [LastModifiedUtc] datetimeoffset NULL,
        CONSTRAINT [PK_MerchantAccounts] PRIMARY KEY ([Id]),
        CONSTRAINT [FK_MerchantAccounts_Users_UpdatedByUserId] FOREIGN KEY ([UpdatedByUserId]) REFERENCES [platform].[Users] ([Id]) ON DELETE NO ACTION
    );
END;

IF NOT EXISTS (
    SELECT * FROM [platform].[__EFMigrationsHistory]
    WHERE [MigrationId] = N'20261016041409_Payments'
)
BEGIN
    CREATE TABLE [platform].[PaymentLinks] (
        [Id] uniqueidentifier NOT NULL,
        [Kind] int NOT NULL,
        [PlatformTenantId] uniqueidentifier NOT NULL,
        [PlatformInvoiceId] uniqueidentifier NULL,
        [TokenHash] char(64) NOT NULL,
        [ExpiresUtc] datetimeoffset NOT NULL,
        [UsedUtc] datetimeoffset NULL,
        [CreatedByUserId] uniqueidentifier NULL,
        [CreatedUtc] datetimeoffset NOT NULL,
        [LastModifiedUtc] datetimeoffset NULL,
        CONSTRAINT [PK_PaymentLinks] PRIMARY KEY ([Id]),
        CONSTRAINT [FK_PaymentLinks_Invoices_PlatformInvoiceId] FOREIGN KEY ([PlatformInvoiceId]) REFERENCES [platform].[Invoices] ([Id]) ON DELETE NO ACTION,
        CONSTRAINT [FK_PaymentLinks_Tenants_PlatformTenantId] FOREIGN KEY ([PlatformTenantId]) REFERENCES [platform].[Tenants] ([Id]) ON DELETE NO ACTION,
        CONSTRAINT [FK_PaymentLinks_Users_CreatedByUserId] FOREIGN KEY ([CreatedByUserId]) REFERENCES [platform].[Users] ([Id]) ON DELETE NO ACTION
    );
END;

IF NOT EXISTS (
    SELECT * FROM [platform].[__EFMigrationsHistory]
    WHERE [MigrationId] = N'20261016041409_Payments'
)
BEGIN
    CREATE TABLE [platform].[ProviderEvents] (
        [Id] uniqueidentifier NOT NULL,
        [Provider] int NOT NULL,
        [ProviderEventId] varchar(255) NOT NULL,
        [EventType] varchar(100) NOT NULL,
        [ObjectId] varchar(255) NULL,
        [ProcessedUtc] datetimeoffset NULL,
        [Outcome] varchar(40) NULL,
        [CreatedUtc] datetimeoffset NOT NULL,
        [LastModifiedUtc] datetimeoffset NULL,
        CONSTRAINT [PK_ProviderEvents] PRIMARY KEY ([Id])
    );
END;

IF NOT EXISTS (
    SELECT * FROM [platform].[__EFMigrationsHistory]
    WHERE [MigrationId] = N'20261016041409_Payments'
)
BEGIN
    CREATE TABLE [platform].[SavedCards] (
        [Id] uniqueidentifier NOT NULL,
        [PlatformTenantId] uniqueidentifier NOT NULL,
        [Provider] int NOT NULL,
        [ProviderPaymentMethodId] varchar(255) NOT NULL,
        [Brand] varchar(20) NOT NULL,
        [Last4] char(4) NOT NULL,
        [ExpiryMonth] int NOT NULL,
        [ExpiryYear] int NOT NULL,
        [AddedVia] int NOT NULL,
        [Status] int NOT NULL,
        [IsDefault] bit NOT NULL,
        [RemovedByUserId] uniqueidentifier NULL,
        [RemovedUtc] datetimeoffset NULL,
        [CreatedUtc] datetimeoffset NOT NULL,
        [LastModifiedUtc] datetimeoffset NULL,
        CONSTRAINT [PK_SavedCards] PRIMARY KEY ([Id]),
        CONSTRAINT [FK_SavedCards_Tenants_PlatformTenantId] FOREIGN KEY ([PlatformTenantId]) REFERENCES [platform].[Tenants] ([Id]) ON DELETE NO ACTION,
        CONSTRAINT [FK_SavedCards_Users_RemovedByUserId] FOREIGN KEY ([RemovedByUserId]) REFERENCES [platform].[Users] ([Id]) ON DELETE NO ACTION
    );
END;

IF NOT EXISTS (
    SELECT * FROM [platform].[__EFMigrationsHistory]
    WHERE [MigrationId] = N'20261016041409_Payments'
)
BEGIN
    CREATE TABLE [platform].[TenantCardProfiles] (
        [Id] uniqueidentifier NOT NULL,
        [PlatformTenantId] uniqueidentifier NOT NULL,
        [Provider] int NOT NULL,
        [Mode] int NOT NULL,
        [ProviderCustomerId] varchar(255) NOT NULL,
        [AutoCharge] bit NOT NULL,
        [ConsentEmail] nvarchar(254) NULL,
        [ConsentTextVersion] varchar(20) NULL,
        [ConsentUtc] datetimeoffset NULL,
        [AutoChargeOffByUserId] uniqueidentifier NULL,
        [AutoChargeOffUtc] datetimeoffset NULL,
        [RowVersion] rowversion NULL,
        [CreatedUtc] datetimeoffset NOT NULL,
        [LastModifiedUtc] datetimeoffset NULL,
        CONSTRAINT [PK_TenantCardProfiles] PRIMARY KEY ([Id]),
        CONSTRAINT [FK_TenantCardProfiles_Tenants_PlatformTenantId] FOREIGN KEY ([PlatformTenantId]) REFERENCES [platform].[Tenants] ([Id]) ON DELETE NO ACTION,
        CONSTRAINT [FK_TenantCardProfiles_Users_AutoChargeOffByUserId] FOREIGN KEY ([AutoChargeOffByUserId]) REFERENCES [platform].[Users] ([Id]) ON DELETE NO ACTION
    );
END;

IF NOT EXISTS (
    SELECT * FROM [platform].[__EFMigrationsHistory]
    WHERE [MigrationId] = N'20261016041409_Payments'
)
BEGIN
    CREATE TABLE [platform].[CardTransactions] (
        [Id] uniqueidentifier NOT NULL,
        [PlatformTenantId] uniqueidentifier NOT NULL,
        [PlatformInvoiceId] uniqueidentifier NOT NULL,
        [Kind] int NOT NULL,
        [Origin] int NOT NULL,
        [Provider] int NOT NULL,
        [Amount] decimal(18,2) NOT NULL,
        [CurrencyCode] char(3) NOT NULL,
        [Status] int NOT NULL,
        [IdempotencyKey] varchar(60) NOT NULL,
        [ProviderCheckoutId] varchar(255) NULL,
        [ProviderPaymentId] varchar(255) NULL,
        [ProviderRefundId] varchar(255) NULL,
        [SavedCardId] uniqueidentifier NULL,
        [CreditNoteId] uniqueidentifier NULL,
        [ChargeTransactionId] uniqueidentifier NULL,
        [PlatformPaymentId] uniqueidentifier NULL,
        [FailureCode] varchar(60) NULL,
        [CreatedByUserId] uniqueidentifier NULL,
        [CompletedUtc] datetimeoffset NULL,
        [Dispute] int NULL,
        [RowVersion] rowversion NULL,
        [CreatedUtc] datetimeoffset NOT NULL,
        [LastModifiedUtc] datetimeoffset NULL,
        CONSTRAINT [PK_CardTransactions] PRIMARY KEY ([Id]),
        CONSTRAINT [FK_CardTransactions_CardTransactions_ChargeTransactionId] FOREIGN KEY ([ChargeTransactionId]) REFERENCES [platform].[CardTransactions] ([Id]) ON DELETE NO ACTION,
        CONSTRAINT [FK_CardTransactions_Invoices_PlatformInvoiceId] FOREIGN KEY ([PlatformInvoiceId]) REFERENCES [platform].[Invoices] ([Id]) ON DELETE NO ACTION,
        CONSTRAINT [FK_CardTransactions_SavedCards_SavedCardId] FOREIGN KEY ([SavedCardId]) REFERENCES [platform].[SavedCards] ([Id]) ON DELETE NO ACTION,
        CONSTRAINT [FK_CardTransactions_Tenants_PlatformTenantId] FOREIGN KEY ([PlatformTenantId]) REFERENCES [platform].[Tenants] ([Id]) ON DELETE NO ACTION,
        CONSTRAINT [FK_CardTransactions_Users_CreatedByUserId] FOREIGN KEY ([CreatedByUserId]) REFERENCES [platform].[Users] ([Id]) ON DELETE NO ACTION
    );
END;

IF NOT EXISTS (
    SELECT * FROM [platform].[__EFMigrationsHistory]
    WHERE [MigrationId] = N'20261016041409_Payments'
)
BEGIN
    CREATE INDEX [IX_CardTransactions_ChargeTransactionId] ON [platform].[CardTransactions] ([ChargeTransactionId]);
END;

IF NOT EXISTS (
    SELECT * FROM [platform].[__EFMigrationsHistory]
    WHERE [MigrationId] = N'20261016041409_Payments'
)
BEGIN
    CREATE INDEX [IX_CardTransactions_CreatedByUserId] ON [platform].[CardTransactions] ([CreatedByUserId]);
END;

IF NOT EXISTS (
    SELECT * FROM [platform].[__EFMigrationsHistory]
    WHERE [MigrationId] = N'20261016041409_Payments'
)
BEGIN
    CREATE UNIQUE INDEX [IX_CardTransactions_IdempotencyKey] ON [platform].[CardTransactions] ([IdempotencyKey]);
END;

IF NOT EXISTS (
    SELECT * FROM [platform].[__EFMigrationsHistory]
    WHERE [MigrationId] = N'20261016041409_Payments'
)
BEGIN
    EXEC(N'CREATE UNIQUE INDEX [IX_CardTransactions_OneOpenChargePerInvoice] ON [platform].[CardTransactions] ([PlatformInvoiceId]) WHERE [Kind] = 1 AND [Status] IN (1, 2, 3)');
END;

IF NOT EXISTS (
    SELECT * FROM [platform].[__EFMigrationsHistory]
    WHERE [MigrationId] = N'20261016041409_Payments'
)
BEGIN
    CREATE INDEX [IX_CardTransactions_PlatformInvoiceId_CreatedUtc] ON [platform].[CardTransactions] ([PlatformInvoiceId], [CreatedUtc]);
END;

IF NOT EXISTS (
    SELECT * FROM [platform].[__EFMigrationsHistory]
    WHERE [MigrationId] = N'20261016041409_Payments'
)
BEGIN
    CREATE INDEX [IX_CardTransactions_PlatformTenantId_CreatedUtc] ON [platform].[CardTransactions] ([PlatformTenantId], [CreatedUtc]);
END;

IF NOT EXISTS (
    SELECT * FROM [platform].[__EFMigrationsHistory]
    WHERE [MigrationId] = N'20261016041409_Payments'
)
BEGIN
    EXEC(N'CREATE INDEX [IX_CardTransactions_ProviderCheckoutId] ON [platform].[CardTransactions] ([ProviderCheckoutId]) WHERE [ProviderCheckoutId] IS NOT NULL');
END;

IF NOT EXISTS (
    SELECT * FROM [platform].[__EFMigrationsHistory]
    WHERE [MigrationId] = N'20261016041409_Payments'
)
BEGIN
    EXEC(N'CREATE INDEX [IX_CardTransactions_ProviderPaymentId] ON [platform].[CardTransactions] ([ProviderPaymentId]) WHERE [ProviderPaymentId] IS NOT NULL');
END;

IF NOT EXISTS (
    SELECT * FROM [platform].[__EFMigrationsHistory]
    WHERE [MigrationId] = N'20261016041409_Payments'
)
BEGIN
    EXEC(N'CREATE INDEX [IX_CardTransactions_ProviderRefundId] ON [platform].[CardTransactions] ([ProviderRefundId]) WHERE [ProviderRefundId] IS NOT NULL');
END;

IF NOT EXISTS (
    SELECT * FROM [platform].[__EFMigrationsHistory]
    WHERE [MigrationId] = N'20261016041409_Payments'
)
BEGIN
    CREATE INDEX [IX_CardTransactions_SavedCardId] ON [platform].[CardTransactions] ([SavedCardId]);
END;

IF NOT EXISTS (
    SELECT * FROM [platform].[__EFMigrationsHistory]
    WHERE [MigrationId] = N'20261016041409_Payments'
)
BEGIN
    CREATE INDEX [IX_CardTransactions_Status_LastModifiedUtc] ON [platform].[CardTransactions] ([Status], [LastModifiedUtc]);
END;

IF NOT EXISTS (
    SELECT * FROM [platform].[__EFMigrationsHistory]
    WHERE [MigrationId] = N'20261016041409_Payments'
)
BEGIN
    CREATE UNIQUE INDEX [IX_MerchantAccounts_Key] ON [platform].[MerchantAccounts] ([Key]);
END;

IF NOT EXISTS (
    SELECT * FROM [platform].[__EFMigrationsHistory]
    WHERE [MigrationId] = N'20261016041409_Payments'
)
BEGIN
    CREATE INDEX [IX_MerchantAccounts_UpdatedByUserId] ON [platform].[MerchantAccounts] ([UpdatedByUserId]);
END;

IF NOT EXISTS (
    SELECT * FROM [platform].[__EFMigrationsHistory]
    WHERE [MigrationId] = N'20261016041409_Payments'
)
BEGIN
    CREATE INDEX [IX_PaymentLinks_CreatedByUserId] ON [platform].[PaymentLinks] ([CreatedByUserId]);
END;

IF NOT EXISTS (
    SELECT * FROM [platform].[__EFMigrationsHistory]
    WHERE [MigrationId] = N'20261016041409_Payments'
)
BEGIN
    CREATE INDEX [IX_PaymentLinks_PlatformInvoiceId] ON [platform].[PaymentLinks] ([PlatformInvoiceId]);
END;

IF NOT EXISTS (
    SELECT * FROM [platform].[__EFMigrationsHistory]
    WHERE [MigrationId] = N'20261016041409_Payments'
)
BEGIN
    CREATE INDEX [IX_PaymentLinks_PlatformTenantId_Kind] ON [platform].[PaymentLinks] ([PlatformTenantId], [Kind]);
END;

IF NOT EXISTS (
    SELECT * FROM [platform].[__EFMigrationsHistory]
    WHERE [MigrationId] = N'20261016041409_Payments'
)
BEGIN
    CREATE UNIQUE INDEX [IX_PaymentLinks_TokenHash] ON [platform].[PaymentLinks] ([TokenHash]);
END;

IF NOT EXISTS (
    SELECT * FROM [platform].[__EFMigrationsHistory]
    WHERE [MigrationId] = N'20261016041409_Payments'
)
BEGIN
    CREATE UNIQUE INDEX [IX_ProviderEvents_Provider_ProviderEventId] ON [platform].[ProviderEvents] ([Provider], [ProviderEventId]);
END;

IF NOT EXISTS (
    SELECT * FROM [platform].[__EFMigrationsHistory]
    WHERE [MigrationId] = N'20261016041409_Payments'
)
BEGIN
    CREATE INDEX [IX_SavedCards_PlatformTenantId_Status] ON [platform].[SavedCards] ([PlatformTenantId], [Status]);
END;

IF NOT EXISTS (
    SELECT * FROM [platform].[__EFMigrationsHistory]
    WHERE [MigrationId] = N'20261016041409_Payments'
)
BEGIN
    CREATE UNIQUE INDEX [IX_SavedCards_ProviderPaymentMethodId] ON [platform].[SavedCards] ([ProviderPaymentMethodId]);
END;

IF NOT EXISTS (
    SELECT * FROM [platform].[__EFMigrationsHistory]
    WHERE [MigrationId] = N'20261016041409_Payments'
)
BEGIN
    CREATE INDEX [IX_SavedCards_RemovedByUserId] ON [platform].[SavedCards] ([RemovedByUserId]);
END;

IF NOT EXISTS (
    SELECT * FROM [platform].[__EFMigrationsHistory]
    WHERE [MigrationId] = N'20261016041409_Payments'
)
BEGIN
    EXEC(N'CREATE INDEX [IX_TenantCardProfiles_AutoCharge] ON [platform].[TenantCardProfiles] ([AutoCharge]) WHERE [AutoCharge] = 1');
END;

IF NOT EXISTS (
    SELECT * FROM [platform].[__EFMigrationsHistory]
    WHERE [MigrationId] = N'20261016041409_Payments'
)
BEGIN
    CREATE INDEX [IX_TenantCardProfiles_AutoChargeOffByUserId] ON [platform].[TenantCardProfiles] ([AutoChargeOffByUserId]);
END;

IF NOT EXISTS (
    SELECT * FROM [platform].[__EFMigrationsHistory]
    WHERE [MigrationId] = N'20261016041409_Payments'
)
BEGIN
    CREATE UNIQUE INDEX [IX_TenantCardProfiles_PlatformTenantId] ON [platform].[TenantCardProfiles] ([PlatformTenantId]);
END;

IF NOT EXISTS (
    SELECT * FROM [platform].[__EFMigrationsHistory]
    WHERE [MigrationId] = N'20261016041409_Payments'
)
BEGIN
    INSERT INTO [platform].[__EFMigrationsHistory] ([MigrationId], [ProductVersion])
    VALUES (N'20261016041409_Payments', N'10.0.15');
END;

COMMIT;
GO

BEGIN TRANSACTION;
IF NOT EXISTS (
    SELECT * FROM [platform].[__EFMigrationsHistory]
    WHERE [MigrationId] = N'20261016055942_Collections'
)
BEGIN
    ALTER TABLE [platform].[Subscriptions] ADD [BlockedUtc] datetimeoffset NULL;
END;

IF NOT EXISTS (
    SELECT * FROM [platform].[__EFMigrationsHistory]
    WHERE [MigrationId] = N'20261016055942_Collections'
)
BEGIN
    ALTER TABLE [platform].[Subscriptions] ADD [StatusBeforeBlock] int NULL;
END;

IF NOT EXISTS (
    SELECT * FROM [platform].[__EFMigrationsHistory]
    WHERE [MigrationId] = N'20261016055942_Collections'
)
BEGIN
    CREATE TABLE [platform].[CollectionCases] (
        [Id] uniqueidentifier NOT NULL,
        [PlatformTenantId] uniqueidentifier NOT NULL,
        [PlatformSubscriptionId] uniqueidentifier NULL,
        [Status] int NOT NULL,
        [Stage] int NOT NULL,
        [OldestDueUtc] datetimeoffset NOT NULL,
        [PlannedBlockUtc] datetimeoffset NULL,
        [BlockedUtc] datetimeoffset NULL,
        [NoAccessUtc] datetimeoffset NULL,
        [ExtensionUntilUtc] datetimeoffset NULL,
        [ExtensionsUsed] int NOT NULL,
        [ExtensionEndingNoticeSent] bit NOT NULL,
        [Held] bit NOT NULL,
        [LastStepUtc] datetimeoffset NULL,
        [LastCheckedUtc] datetimeoffset NULL,
        [ClosedUtc] datetimeoffset NULL,
        [CloseReason] int NULL,
        [RowVersion] rowversion NULL,
        [CreatedUtc] datetimeoffset NOT NULL,
        [LastModifiedUtc] datetimeoffset NULL,
        CONSTRAINT [PK_CollectionCases] PRIMARY KEY ([Id]),
        CONSTRAINT [FK_CollectionCases_Subscriptions_PlatformSubscriptionId] FOREIGN KEY ([PlatformSubscriptionId]) REFERENCES [platform].[Subscriptions] ([Id]) ON DELETE NO ACTION,
        CONSTRAINT [FK_CollectionCases_Tenants_PlatformTenantId] FOREIGN KEY ([PlatformTenantId]) REFERENCES [platform].[Tenants] ([Id]) ON DELETE NO ACTION
    );
END;

IF NOT EXISTS (
    SELECT * FROM [platform].[__EFMigrationsHistory]
    WHERE [MigrationId] = N'20261016055942_Collections'
)
BEGIN
    CREATE TABLE [platform].[CollectionsSettings] (
        [Id] uniqueidentifier NOT NULL,
        [Key] varchar(20) NOT NULL,
        [Enabled] bit NOT NULL,
        [Reminder1Day] int NOT NULL,
        [Reminder2Day] int NOT NULL,
        [FinalWarningDay] int NOT NULL,
        [BlockDay] int NOT NULL,
        [RetryDays] varchar(40) NOT NULL,
        [MinimumNoticeDays] int NOT NULL,
        [BlockedReadOnlyDays] int NULL,
        [ExtensionMaxDays] int NOT NULL,
        [ExtensionsPerCase] int NOT NULL,
        [PendingPaymentReadOnlyDays] int NOT NULL,
        [LongBlockDays] int NOT NULL,
        [UpdatedByUserId] uniqueidentifier NULL,
        [RowVersion] rowversion NULL,
        [CreatedUtc] datetimeoffset NOT NULL,
        [LastModifiedUtc] datetimeoffset NULL,
        CONSTRAINT [PK_CollectionsSettings] PRIMARY KEY ([Id]),
        CONSTRAINT [FK_CollectionsSettings_Users_UpdatedByUserId] FOREIGN KEY ([UpdatedByUserId]) REFERENCES [platform].[Users] ([Id]) ON DELETE NO ACTION
    );
END;

IF NOT EXISTS (
    SELECT * FROM [platform].[__EFMigrationsHistory]
    WHERE [MigrationId] = N'20261016055942_Collections'
)
BEGIN
    CREATE TABLE [platform].[CollectionCaseEvents] (
        [Id] uniqueidentifier NOT NULL,
        [PlatformCollectionCaseId] uniqueidentifier NOT NULL,
        [PlatformTenantId] uniqueidentifier NOT NULL,
        [EventCode] varchar(100) NOT NULL,
        [ActorUserId] uniqueidentifier NULL,
        [Note] nvarchar(1000) NULL,
        [RetryKey] varchar(80) NULL,
        [Arguments] nvarchar(max) NOT NULL,
        [CreatedUtc] datetimeoffset NOT NULL,
        [LastModifiedUtc] datetimeoffset NULL,
        CONSTRAINT [PK_CollectionCaseEvents] PRIMARY KEY ([Id]),
        CONSTRAINT [FK_CollectionCaseEvents_CollectionCases_PlatformCollectionCaseId] FOREIGN KEY ([PlatformCollectionCaseId]) REFERENCES [platform].[CollectionCases] ([Id]) ON DELETE NO ACTION,
        CONSTRAINT [FK_CollectionCaseEvents_Tenants_PlatformTenantId] FOREIGN KEY ([PlatformTenantId]) REFERENCES [platform].[Tenants] ([Id]) ON DELETE NO ACTION,
        CONSTRAINT [FK_CollectionCaseEvents_Users_ActorUserId] FOREIGN KEY ([ActorUserId]) REFERENCES [platform].[Users] ([Id]) ON DELETE NO ACTION
    );
END;

IF NOT EXISTS (
    SELECT * FROM [platform].[__EFMigrationsHistory]
    WHERE [MigrationId] = N'20261016055942_Collections'
)
BEGIN
    CREATE INDEX [IX_CollectionCaseEvents_ActorUserId] ON [platform].[CollectionCaseEvents] ([ActorUserId]);
END;

IF NOT EXISTS (
    SELECT * FROM [platform].[__EFMigrationsHistory]
    WHERE [MigrationId] = N'20261016055942_Collections'
)
BEGIN
    CREATE INDEX [IX_CollectionCaseEvents_PlatformCollectionCaseId_CreatedUtc] ON [platform].[CollectionCaseEvents] ([PlatformCollectionCaseId], [CreatedUtc]);
END;

IF NOT EXISTS (
    SELECT * FROM [platform].[__EFMigrationsHistory]
    WHERE [MigrationId] = N'20261016055942_Collections'
)
BEGIN
    CREATE INDEX [IX_CollectionCaseEvents_PlatformTenantId] ON [platform].[CollectionCaseEvents] ([PlatformTenantId]);
END;

IF NOT EXISTS (
    SELECT * FROM [platform].[__EFMigrationsHistory]
    WHERE [MigrationId] = N'20261016055942_Collections'
)
BEGIN
    EXEC(N'CREATE UNIQUE INDEX [IX_CollectionCaseEvents_RetryKey] ON [platform].[CollectionCaseEvents] ([RetryKey]) WHERE [RetryKey] IS NOT NULL');
END;

IF NOT EXISTS (
    SELECT * FROM [platform].[__EFMigrationsHistory]
    WHERE [MigrationId] = N'20261016055942_Collections'
)
BEGIN
    EXEC(N'CREATE UNIQUE INDEX [IX_CollectionCases_OneOpenCasePerTenant] ON [platform].[CollectionCases] ([PlatformTenantId]) WHERE [Status] = 1');
END;

IF NOT EXISTS (
    SELECT * FROM [platform].[__EFMigrationsHistory]
    WHERE [MigrationId] = N'20261016055942_Collections'
)
BEGIN
    CREATE INDEX [IX_CollectionCases_PlatformSubscriptionId] ON [platform].[CollectionCases] ([PlatformSubscriptionId]);
END;

IF NOT EXISTS (
    SELECT * FROM [platform].[__EFMigrationsHistory]
    WHERE [MigrationId] = N'20261016055942_Collections'
)
BEGIN
    CREATE INDEX [IX_CollectionCases_Status_Stage] ON [platform].[CollectionCases] ([Status], [Stage]);
END;

IF NOT EXISTS (
    SELECT * FROM [platform].[__EFMigrationsHistory]
    WHERE [MigrationId] = N'20261016055942_Collections'
)
BEGIN
    CREATE UNIQUE INDEX [IX_CollectionsSettings_Key] ON [platform].[CollectionsSettings] ([Key]);
END;

IF NOT EXISTS (
    SELECT * FROM [platform].[__EFMigrationsHistory]
    WHERE [MigrationId] = N'20261016055942_Collections'
)
BEGIN
    CREATE INDEX [IX_CollectionsSettings_UpdatedByUserId] ON [platform].[CollectionsSettings] ([UpdatedByUserId]);
END;

IF NOT EXISTS (
    SELECT * FROM [platform].[__EFMigrationsHistory]
    WHERE [MigrationId] = N'20261016055942_Collections'
)
BEGIN
    INSERT INTO [platform].[__EFMigrationsHistory] ([MigrationId], [ProductVersion])
    VALUES (N'20261016055942_Collections', N'10.0.15');
END;

COMMIT;
GO

BEGIN TRANSACTION;
IF NOT EXISTS (
    SELECT * FROM [platform].[__EFMigrationsHistory]
    WHERE [MigrationId] = N'20261016074231_Licensing'
)
BEGIN
    CREATE TABLE [platform].[DeviceLinks] (
        [Id] uniqueidentifier NOT NULL,
        [Kind] int NOT NULL,
        [PlatformTenantId] uniqueidentifier NOT NULL,
        [PlatformTenantRegistrationId] uniqueidentifier NULL,
        [TokenHash] varchar(64) NOT NULL,
        [ExpiresUtc] datetimeoffset NOT NULL,
        [UsedUtc] datetimeoffset NULL,
        [VoidedUtc] datetimeoffset NULL,
        [Tries] int NOT NULL,
        [RowVersion] rowversion NULL,
        [CreatedUtc] datetimeoffset NOT NULL,
        [LastModifiedUtc] datetimeoffset NULL,
        CONSTRAINT [PK_DeviceLinks] PRIMARY KEY ([Id]),
        CONSTRAINT [FK_DeviceLinks_TenantRegistrations_PlatformTenantRegistrationId] FOREIGN KEY ([PlatformTenantRegistrationId]) REFERENCES [platform].[TenantRegistrations] ([Id]) ON DELETE NO ACTION,
        CONSTRAINT [FK_DeviceLinks_Tenants_PlatformTenantId] FOREIGN KEY ([PlatformTenantId]) REFERENCES [platform].[Tenants] ([Id]) ON DELETE NO ACTION
    );
END;

IF NOT EXISTS (
    SELECT * FROM [platform].[__EFMigrationsHistory]
    WHERE [MigrationId] = N'20261016074231_Licensing'
)
BEGIN
    CREATE TABLE [platform].[Devices] (
        [Id] uniqueidentifier NOT NULL,
        [PlatformTenantId] uniqueidentifier NOT NULL,
        [Number] varchar(12) NOT NULL,
        [Name] nvarchar(80) NOT NULL,
        [Kind] int NOT NULL,
        [Proof] int NOT NULL,
        [PublicKey] varchar(200) NULL,
        [SecretHash] varchar(64) NULL,
        [SecretIssuedUtc] datetimeoffset NULL,
        [PreviousSecretHash] varchar(64) NULL,
        [PreviousSecretValidUntilUtc] datetimeoffset NULL,
        [Status] int NOT NULL,
        [SeatHeld] bit NOT NULL,
        [Reason] int NULL,
        [RequestedByReference] nvarchar(100) NULL,
        [RequestedByName] nvarchar(120) NULL,
        [ApprovedUtc] datetimeoffset NULL,
        [ReleaseRequestedUtc] datetimeoffset NULL,
        [EndedUtc] datetimeoffset NULL,
        [EndedByTenant] bit NOT NULL,
        [LastSeenUtc] datetimeoffset NULL,
        [RowVersion] rowversion NULL,
        [CreatedUtc] datetimeoffset NOT NULL,
        [LastModifiedUtc] datetimeoffset NULL,
        CONSTRAINT [PK_Devices] PRIMARY KEY ([Id]),
        CONSTRAINT [FK_Devices_Tenants_PlatformTenantId] FOREIGN KEY ([PlatformTenantId]) REFERENCES [platform].[Tenants] ([Id]) ON DELETE NO ACTION
    );
END;

IF NOT EXISTS (
    SELECT * FROM [platform].[__EFMigrationsHistory]
    WHERE [MigrationId] = N'20261016074231_Licensing'
)
BEGIN
    CREATE TABLE [platform].[TenantLicensing] (
        [Id] uniqueidentifier NOT NULL,
        [PlatformTenantId] uniqueidentifier NOT NULL,
        [SeatsInUse] int NOT NULL,
        [LastDeviceNumber] int NOT NULL,
        [RowVersion] rowversion NULL,
        [CreatedUtc] datetimeoffset NOT NULL,
        [LastModifiedUtc] datetimeoffset NULL,
        CONSTRAINT [PK_TenantLicensing] PRIMARY KEY ([Id]),
        CONSTRAINT [FK_TenantLicensing_Tenants_PlatformTenantId] FOREIGN KEY ([PlatformTenantId]) REFERENCES [platform].[Tenants] ([Id]) ON DELETE NO ACTION
    );
END;

IF NOT EXISTS (
    SELECT * FROM [platform].[__EFMigrationsHistory]
    WHERE [MigrationId] = N'20261016074231_Licensing'
)
BEGIN
    CREATE TABLE [platform].[DeviceChallenges] (
        [Id] uniqueidentifier NOT NULL,
        [PlatformDeviceId] uniqueidentifier NOT NULL,
        [ChallengeHash] varchar(64) NOT NULL,
        [ExpiresUtc] datetimeoffset NOT NULL,
        [UsedUtc] datetimeoffset NULL,
        [CreatedUtc] datetimeoffset NOT NULL,
        [LastModifiedUtc] datetimeoffset NULL,
        CONSTRAINT [PK_DeviceChallenges] PRIMARY KEY ([Id]),
        CONSTRAINT [FK_DeviceChallenges_Devices_PlatformDeviceId] FOREIGN KEY ([PlatformDeviceId]) REFERENCES [platform].[Devices] ([Id]) ON DELETE NO ACTION
    );
END;

IF NOT EXISTS (
    SELECT * FROM [platform].[__EFMigrationsHistory]
    WHERE [MigrationId] = N'20261016074231_Licensing'
)
BEGIN
    CREATE TABLE [platform].[DeviceEvents] (
        [Id] uniqueidentifier NOT NULL,
        [PlatformTenantId] uniqueidentifier NOT NULL,
        [PlatformDeviceId] uniqueidentifier NULL,
        [EventCode] varchar(100) NOT NULL,
        [ActorReference] nvarchar(100) NULL,
        [ActorName] nvarchar(120) NULL,
        [ActorUserId] uniqueidentifier NULL,
        [Reason] int NULL,
        [Note] nvarchar(500) NULL,
        [Arguments] nvarchar(max) NOT NULL,
        [CreatedUtc] datetimeoffset NOT NULL,
        [LastModifiedUtc] datetimeoffset NULL,
        CONSTRAINT [PK_DeviceEvents] PRIMARY KEY ([Id]),
        CONSTRAINT [FK_DeviceEvents_Devices_PlatformDeviceId] FOREIGN KEY ([PlatformDeviceId]) REFERENCES [platform].[Devices] ([Id]) ON DELETE NO ACTION,
        CONSTRAINT [FK_DeviceEvents_Tenants_PlatformTenantId] FOREIGN KEY ([PlatformTenantId]) REFERENCES [platform].[Tenants] ([Id]) ON DELETE NO ACTION,
        CONSTRAINT [FK_DeviceEvents_Users_ActorUserId] FOREIGN KEY ([ActorUserId]) REFERENCES [platform].[Users] ([Id]) ON DELETE NO ACTION
    );
END;

IF NOT EXISTS (
    SELECT * FROM [platform].[__EFMigrationsHistory]
    WHERE [MigrationId] = N'20261016074231_Licensing'
)
BEGIN
    CREATE UNIQUE INDEX [IX_DeviceChallenges_ChallengeHash] ON [platform].[DeviceChallenges] ([ChallengeHash]);
END;

IF NOT EXISTS (
    SELECT * FROM [platform].[__EFMigrationsHistory]
    WHERE [MigrationId] = N'20261016074231_Licensing'
)
BEGIN
    CREATE INDEX [IX_DeviceChallenges_PlatformDeviceId] ON [platform].[DeviceChallenges] ([PlatformDeviceId]);
END;

IF NOT EXISTS (
    SELECT * FROM [platform].[__EFMigrationsHistory]
    WHERE [MigrationId] = N'20261016074231_Licensing'
)
BEGIN
    CREATE INDEX [IX_DeviceEvents_ActorUserId] ON [platform].[DeviceEvents] ([ActorUserId]);
END;

IF NOT EXISTS (
    SELECT * FROM [platform].[__EFMigrationsHistory]
    WHERE [MigrationId] = N'20261016074231_Licensing'
)
BEGIN
    CREATE INDEX [IX_DeviceEvents_PlatformDeviceId_CreatedUtc] ON [platform].[DeviceEvents] ([PlatformDeviceId], [CreatedUtc]);
END;

IF NOT EXISTS (
    SELECT * FROM [platform].[__EFMigrationsHistory]
    WHERE [MigrationId] = N'20261016074231_Licensing'
)
BEGIN
    CREATE INDEX [IX_DeviceEvents_PlatformTenantId_EventCode_CreatedUtc] ON [platform].[DeviceEvents] ([PlatformTenantId], [EventCode], [CreatedUtc]);
END;

IF NOT EXISTS (
    SELECT * FROM [platform].[__EFMigrationsHistory]
    WHERE [MigrationId] = N'20261016074231_Licensing'
)
BEGIN
    CREATE INDEX [IX_DeviceLinks_PlatformTenantId_Kind] ON [platform].[DeviceLinks] ([PlatformTenantId], [Kind]);
END;

IF NOT EXISTS (
    SELECT * FROM [platform].[__EFMigrationsHistory]
    WHERE [MigrationId] = N'20261016074231_Licensing'
)
BEGIN
    CREATE INDEX [IX_DeviceLinks_PlatformTenantRegistrationId] ON [platform].[DeviceLinks] ([PlatformTenantRegistrationId]);
END;

IF NOT EXISTS (
    SELECT * FROM [platform].[__EFMigrationsHistory]
    WHERE [MigrationId] = N'20261016074231_Licensing'
)
BEGIN
    CREATE UNIQUE INDEX [IX_DeviceLinks_TokenHash] ON [platform].[DeviceLinks] ([TokenHash]);
END;

IF NOT EXISTS (
    SELECT * FROM [platform].[__EFMigrationsHistory]
    WHERE [MigrationId] = N'20261016074231_Licensing'
)
BEGIN
    CREATE UNIQUE INDEX [IX_Devices_PlatformTenantId_Number] ON [platform].[Devices] ([PlatformTenantId], [Number]);
END;

IF NOT EXISTS (
    SELECT * FROM [platform].[__EFMigrationsHistory]
    WHERE [MigrationId] = N'20261016074231_Licensing'
)
BEGIN
    CREATE INDEX [IX_Devices_PlatformTenantId_Status] ON [platform].[Devices] ([PlatformTenantId], [Status]);
END;

IF NOT EXISTS (
    SELECT * FROM [platform].[__EFMigrationsHistory]
    WHERE [MigrationId] = N'20261016074231_Licensing'
)
BEGIN
    EXEC(N'CREATE INDEX [IX_Devices_SecretHash] ON [platform].[Devices] ([SecretHash]) WHERE [SecretHash] IS NOT NULL');
END;

IF NOT EXISTS (
    SELECT * FROM [platform].[__EFMigrationsHistory]
    WHERE [MigrationId] = N'20261016074231_Licensing'
)
BEGIN
    CREATE INDEX [IX_Devices_Status_CreatedUtc] ON [platform].[Devices] ([Status], [CreatedUtc]);
END;

IF NOT EXISTS (
    SELECT * FROM [platform].[__EFMigrationsHistory]
    WHERE [MigrationId] = N'20261016074231_Licensing'
)
BEGIN
    CREATE UNIQUE INDEX [IX_TenantLicensing_PlatformTenantId] ON [platform].[TenantLicensing] ([PlatformTenantId]);
END;

IF NOT EXISTS (
    SELECT * FROM [platform].[__EFMigrationsHistory]
    WHERE [MigrationId] = N'20261016074231_Licensing'
)
BEGIN
    INSERT INTO [platform].[__EFMigrationsHistory] ([MigrationId], [ProductVersion])
    VALUES (N'20261016074231_Licensing', N'10.0.15');
END;

COMMIT;
GO

BEGIN TRANSACTION;
IF NOT EXISTS (
    SELECT * FROM [platform].[__EFMigrationsHistory]
    WHERE [MigrationId] = N'20261016083010_Zelle'
)
BEGIN
    CREATE TABLE [platform].[ZelleAccounts] (
        [Id] uniqueidentifier NOT NULL,
        [Key] varchar(20) NOT NULL,
        [Enabled] bit NOT NULL,
        [RecipientName] nvarchar(100) NOT NULL,
        [Email] nvarchar(254) NULL,
        [Tag] nvarchar(50) NULL,
        [Phone] varchar(32) NULL,
        [QrCode] varbinary(max) NULL,
        [QrCodeContentType] varchar(20) NULL,
        [QrCodeVersion] int NOT NULL,
        [UpdatedByUserId] uniqueidentifier NULL,
        [RowVersion] rowversion NULL,
        [CreatedUtc] datetimeoffset NOT NULL,
        [LastModifiedUtc] datetimeoffset NULL,
        CONSTRAINT [PK_ZelleAccounts] PRIMARY KEY ([Id]),
        CONSTRAINT [FK_ZelleAccounts_Users_UpdatedByUserId] FOREIGN KEY ([UpdatedByUserId]) REFERENCES [platform].[Users] ([Id]) ON DELETE NO ACTION
    );
END;

IF NOT EXISTS (
    SELECT * FROM [platform].[__EFMigrationsHistory]
    WHERE [MigrationId] = N'20261016083010_Zelle'
)
BEGIN
    CREATE TABLE [platform].[ZelleClaims] (
        [Id] uniqueidentifier NOT NULL,
        [PlatformTenantId] uniqueidentifier NOT NULL,
        [PlatformInvoiceId] uniqueidentifier NOT NULL,
        [InvoiceNumber] varchar(32) NOT NULL,
        [CurrencyCode] char(3) NOT NULL,
        [Amount] decimal(18,2) NOT NULL,
        [SentOn] date NOT NULL,
        [SenderName] nvarchar(100) NOT NULL,
        [Reference] nvarchar(60) NOT NULL,
        [Source] int NOT NULL,
        [Status] int NOT NULL,
        [ReceivedAmount] decimal(18,2) NULL,
        [ReceivedUtc] datetimeoffset NULL,
        [PlatformPaymentId] uniqueidentifier NULL,
        [RejectReason] nvarchar(500) NULL,
        [StaffNote] nvarchar(1000) NULL,
        [DecidedByUserId] uniqueidentifier NULL,
        [DecidedUtc] datetimeoffset NULL,
        [RowVersion] rowversion NULL,
        [CreatedUtc] datetimeoffset NOT NULL,
        [LastModifiedUtc] datetimeoffset NULL,
        CONSTRAINT [PK_ZelleClaims] PRIMARY KEY ([Id]),
        CONSTRAINT [FK_ZelleClaims_Invoices_PlatformInvoiceId] FOREIGN KEY ([PlatformInvoiceId]) REFERENCES [platform].[Invoices] ([Id]) ON DELETE NO ACTION,
        CONSTRAINT [FK_ZelleClaims_Tenants_PlatformTenantId] FOREIGN KEY ([PlatformTenantId]) REFERENCES [platform].[Tenants] ([Id]) ON DELETE NO ACTION,
        CONSTRAINT [FK_ZelleClaims_Users_DecidedByUserId] FOREIGN KEY ([DecidedByUserId]) REFERENCES [platform].[Users] ([Id]) ON DELETE NO ACTION
    );
END;

IF NOT EXISTS (
    SELECT * FROM [platform].[__EFMigrationsHistory]
    WHERE [MigrationId] = N'20261016083010_Zelle'
)
BEGIN
    CREATE UNIQUE INDEX [IX_ZelleAccounts_Key] ON [platform].[ZelleAccounts] ([Key]);
END;

IF NOT EXISTS (
    SELECT * FROM [platform].[__EFMigrationsHistory]
    WHERE [MigrationId] = N'20261016083010_Zelle'
)
BEGIN
    CREATE INDEX [IX_ZelleAccounts_UpdatedByUserId] ON [platform].[ZelleAccounts] ([UpdatedByUserId]);
END;

IF NOT EXISTS (
    SELECT * FROM [platform].[__EFMigrationsHistory]
    WHERE [MigrationId] = N'20261016083010_Zelle'
)
BEGIN
    CREATE INDEX [IX_ZelleClaims_DecidedByUserId] ON [platform].[ZelleClaims] ([DecidedByUserId]);
END;

IF NOT EXISTS (
    SELECT * FROM [platform].[__EFMigrationsHistory]
    WHERE [MigrationId] = N'20261016083010_Zelle'
)
BEGIN
    EXEC(N'CREATE UNIQUE INDEX [IX_ZelleClaims_OneWaiting] ON [platform].[ZelleClaims] ([PlatformInvoiceId]) WHERE [Status] = 1');
END;

IF NOT EXISTS (
    SELECT * FROM [platform].[__EFMigrationsHistory]
    WHERE [MigrationId] = N'20261016083010_Zelle'
)
BEGIN
    CREATE INDEX [IX_ZelleClaims_PlatformTenantId_Status] ON [platform].[ZelleClaims] ([PlatformTenantId], [Status]);
END;

IF NOT EXISTS (
    SELECT * FROM [platform].[__EFMigrationsHistory]
    WHERE [MigrationId] = N'20261016083010_Zelle'
)
BEGIN
    CREATE INDEX [IX_ZelleClaims_Status_CreatedUtc] ON [platform].[ZelleClaims] ([Status], [CreatedUtc]);
END;

IF NOT EXISTS (
    SELECT * FROM [platform].[__EFMigrationsHistory]
    WHERE [MigrationId] = N'20261016083010_Zelle'
)
BEGIN
    INSERT INTO [platform].[__EFMigrationsHistory] ([MigrationId], [ProductVersion])
    VALUES (N'20261016083010_Zelle', N'10.0.15');
END;

COMMIT;
GO

BEGIN TRANSACTION;
IF NOT EXISTS (
    SELECT * FROM [platform].[__EFMigrationsHistory]
    WHERE [MigrationId] = N'20261016091612_Legal'
)
BEGIN
    ALTER TABLE [platform].[CompanyProfile] ADD [SupportEmail] nvarchar(254) NULL;
END;

IF NOT EXISTS (
    SELECT * FROM [platform].[__EFMigrationsHistory]
    WHERE [MigrationId] = N'20261016091612_Legal'
)
BEGIN
    ALTER TABLE [platform].[CompanyProfile] ADD [SupportPhone] varchar(32) NULL;
END;

IF NOT EXISTS (
    SELECT * FROM [platform].[__EFMigrationsHistory]
    WHERE [MigrationId] = N'20261016091612_Legal'
)
BEGIN
    CREATE TABLE [platform].[LegalDocuments] (
        [Id] uniqueidentifier NOT NULL,
        [Kind] int NOT NULL,
        [Version] nvarchar(20) NOT NULL,
        [Status] int NOT NULL,
        [AcceptanceRequired] bit NOT NULL,
        [EffectiveUtc] datetimeoffset NULL,
        [DeadlineUtc] datetimeoffset NULL,
        [PublishedUtc] datetimeoffset NULL,
        [PublishedByUserId] uniqueidentifier NULL,
        [CreatedByUserId] uniqueidentifier NOT NULL,
        [RowVersion] rowversion NULL,
        [CreatedUtc] datetimeoffset NOT NULL,
        [LastModifiedUtc] datetimeoffset NULL,
        CONSTRAINT [PK_LegalDocuments] PRIMARY KEY ([Id]),
        CONSTRAINT [FK_LegalDocuments_Users_CreatedByUserId] FOREIGN KEY ([CreatedByUserId]) REFERENCES [platform].[Users] ([Id]) ON DELETE NO ACTION,
        CONSTRAINT [FK_LegalDocuments_Users_PublishedByUserId] FOREIGN KEY ([PublishedByUserId]) REFERENCES [platform].[Users] ([Id]) ON DELETE NO ACTION
    );
END;

IF NOT EXISTS (
    SELECT * FROM [platform].[__EFMigrationsHistory]
    WHERE [MigrationId] = N'20261016091612_Legal'
)
BEGIN
    CREATE TABLE [platform].[LegalDocumentFiles] (
        [Id] uniqueidentifier NOT NULL,
        [PlatformLegalDocumentId] uniqueidentifier NOT NULL,
        [Language] varchar(8) NOT NULL,
        [Content] varbinary(max) NOT NULL,
        [Sha256] char(64) NOT NULL,
        [SizeBytes] int NOT NULL,
        [Summary] nvarchar(2000) NULL,
        [CreatedUtc] datetimeoffset NOT NULL,
        [LastModifiedUtc] datetimeoffset NULL,
        CONSTRAINT [PK_LegalDocumentFiles] PRIMARY KEY ([Id]),
        CONSTRAINT [FK_LegalDocumentFiles_LegalDocuments_PlatformLegalDocumentId] FOREIGN KEY ([PlatformLegalDocumentId]) REFERENCES [platform].[LegalDocuments] ([Id]) ON DELETE CASCADE
    );
END;

IF NOT EXISTS (
    SELECT * FROM [platform].[__EFMigrationsHistory]
    WHERE [MigrationId] = N'20261016091612_Legal'
)
BEGIN
    CREATE TABLE [platform].[LegalDocumentParts] (
        [Id] int NOT NULL IDENTITY,
        [IncludedDocumentId] uniqueidentifier NOT NULL,
        [Kind] int NOT NULL,
        [Version] nvarchar(20) NOT NULL,
        [PlatformLegalDocumentId] uniqueidentifier NOT NULL,
        CONSTRAINT [PK_LegalDocumentParts] PRIMARY KEY ([Id]),
        CONSTRAINT [FK_LegalDocumentParts_LegalDocuments_IncludedDocumentId] FOREIGN KEY ([IncludedDocumentId]) REFERENCES [platform].[LegalDocuments] ([Id]) ON DELETE NO ACTION,
        CONSTRAINT [FK_LegalDocumentParts_LegalDocuments_PlatformLegalDocumentId] FOREIGN KEY ([PlatformLegalDocumentId]) REFERENCES [platform].[LegalDocuments] ([Id]) ON DELETE CASCADE
    );
END;

IF NOT EXISTS (
    SELECT * FROM [platform].[__EFMigrationsHistory]
    WHERE [MigrationId] = N'20261016091612_Legal'
)
BEGIN
    CREATE TABLE [platform].[TenantTermsAcceptances] (
        [Id] uniqueidentifier NOT NULL,
        [PlatformTenantId] uniqueidentifier NOT NULL,
        [PlatformLegalDocumentId] uniqueidentifier NOT NULL,
        [Version] nvarchar(20) NOT NULL,
        [Sha256] char(64) NOT NULL,
        [Language] varchar(8) NOT NULL,
        [Source] int NOT NULL,
        [AcceptedUtc] datetimeoffset NOT NULL,
        [ActorReference] nvarchar(100) NULL,
        [ActorName] nvarchar(120) NULL,
        [ActorRole] varchar(40) NULL,
        [ClientIp] varchar(45) NULL,
        [UserAgent] nvarchar(400) NULL,
        [PlatformTenantRegistrationId] uniqueidentifier NULL,
        [RecordedByUserId] uniqueidentifier NULL,
        [Reason] nvarchar(500) NULL,
        [Evidence] varbinary(max) NULL,
        [EvidenceContentType] varchar(40) NULL,
        [CreatedUtc] datetimeoffset NOT NULL,
        [LastModifiedUtc] datetimeoffset NULL,
        CONSTRAINT [PK_TenantTermsAcceptances] PRIMARY KEY ([Id]),
        CONSTRAINT [FK_TenantTermsAcceptances_LegalDocuments_PlatformLegalDocumentId] FOREIGN KEY ([PlatformLegalDocumentId]) REFERENCES [platform].[LegalDocuments] ([Id]) ON DELETE NO ACTION,
        CONSTRAINT [FK_TenantTermsAcceptances_TenantRegistrations_PlatformTenantRegistrationId] FOREIGN KEY ([PlatformTenantRegistrationId]) REFERENCES [platform].[TenantRegistrations] ([Id]) ON DELETE NO ACTION,
        CONSTRAINT [FK_TenantTermsAcceptances_Tenants_PlatformTenantId] FOREIGN KEY ([PlatformTenantId]) REFERENCES [platform].[Tenants] ([Id]) ON DELETE NO ACTION,
        CONSTRAINT [FK_TenantTermsAcceptances_Users_RecordedByUserId] FOREIGN KEY ([RecordedByUserId]) REFERENCES [platform].[Users] ([Id]) ON DELETE NO ACTION
    );
END;

IF NOT EXISTS (
    SELECT * FROM [platform].[__EFMigrationsHistory]
    WHERE [MigrationId] = N'20261016091612_Legal'
)
BEGIN
    CREATE TABLE [platform].[TermsReminders] (
        [Id] uniqueidentifier NOT NULL,
        [PlatformTenantId] uniqueidentifier NOT NULL,
        [PlatformLegalDocumentId] uniqueidentifier NOT NULL,
        [Step] int NOT NULL,
        [Language] varchar(8) NOT NULL,
        [SentByUserId] uniqueidentifier NULL,
        [Reason] nvarchar(500) NULL,
        [CreatedUtc] datetimeoffset NOT NULL,
        [LastModifiedUtc] datetimeoffset NULL,
        CONSTRAINT [PK_TermsReminders] PRIMARY KEY ([Id]),
        CONSTRAINT [FK_TermsReminders_LegalDocuments_PlatformLegalDocumentId] FOREIGN KEY ([PlatformLegalDocumentId]) REFERENCES [platform].[LegalDocuments] ([Id]) ON DELETE NO ACTION,
        CONSTRAINT [FK_TermsReminders_Tenants_PlatformTenantId] FOREIGN KEY ([PlatformTenantId]) REFERENCES [platform].[Tenants] ([Id]) ON DELETE NO ACTION,
        CONSTRAINT [FK_TermsReminders_Users_SentByUserId] FOREIGN KEY ([SentByUserId]) REFERENCES [platform].[Users] ([Id]) ON DELETE NO ACTION
    );
END;

IF NOT EXISTS (
    SELECT * FROM [platform].[__EFMigrationsHistory]
    WHERE [MigrationId] = N'20261016091612_Legal'
)
BEGIN
    CREATE UNIQUE INDEX [IX_LegalDocumentFiles_PlatformLegalDocumentId_Language] ON [platform].[LegalDocumentFiles] ([PlatformLegalDocumentId], [Language]);
END;

IF NOT EXISTS (
    SELECT * FROM [platform].[__EFMigrationsHistory]
    WHERE [MigrationId] = N'20261016091612_Legal'
)
BEGIN
    CREATE INDEX [IX_LegalDocumentParts_IncludedDocumentId] ON [platform].[LegalDocumentParts] ([IncludedDocumentId]);
END;

IF NOT EXISTS (
    SELECT * FROM [platform].[__EFMigrationsHistory]
    WHERE [MigrationId] = N'20261016091612_Legal'
)
BEGIN
    CREATE INDEX [IX_LegalDocumentParts_PlatformLegalDocumentId] ON [platform].[LegalDocumentParts] ([PlatformLegalDocumentId]);
END;

IF NOT EXISTS (
    SELECT * FROM [platform].[__EFMigrationsHistory]
    WHERE [MigrationId] = N'20261016091612_Legal'
)
BEGIN
    CREATE INDEX [IX_LegalDocuments_CreatedByUserId] ON [platform].[LegalDocuments] ([CreatedByUserId]);
END;

IF NOT EXISTS (
    SELECT * FROM [platform].[__EFMigrationsHistory]
    WHERE [MigrationId] = N'20261016091612_Legal'
)
BEGIN
    CREATE INDEX [IX_LegalDocuments_Kind_PublishedUtc] ON [platform].[LegalDocuments] ([Kind], [PublishedUtc]);
END;

IF NOT EXISTS (
    SELECT * FROM [platform].[__EFMigrationsHistory]
    WHERE [MigrationId] = N'20261016091612_Legal'
)
BEGIN
    CREATE UNIQUE INDEX [IX_LegalDocuments_Kind_Version] ON [platform].[LegalDocuments] ([Kind], [Version]);
END;

IF NOT EXISTS (
    SELECT * FROM [platform].[__EFMigrationsHistory]
    WHERE [MigrationId] = N'20261016091612_Legal'
)
BEGIN
    EXEC(N'CREATE UNIQUE INDEX [IX_LegalDocuments_OnePublished] ON [platform].[LegalDocuments] ([Kind]) WHERE [Status] = 2');
END;

IF NOT EXISTS (
    SELECT * FROM [platform].[__EFMigrationsHistory]
    WHERE [MigrationId] = N'20261016091612_Legal'
)
BEGIN
    CREATE INDEX [IX_LegalDocuments_PublishedByUserId] ON [platform].[LegalDocuments] ([PublishedByUserId]);
END;

IF NOT EXISTS (
    SELECT * FROM [platform].[__EFMigrationsHistory]
    WHERE [MigrationId] = N'20261016091612_Legal'
)
BEGIN
    CREATE INDEX [IX_TenantTermsAcceptances_PlatformLegalDocumentId] ON [platform].[TenantTermsAcceptances] ([PlatformLegalDocumentId]);
END;

IF NOT EXISTS (
    SELECT * FROM [platform].[__EFMigrationsHistory]
    WHERE [MigrationId] = N'20261016091612_Legal'
)
BEGIN
    CREATE UNIQUE INDEX [IX_TenantTermsAcceptances_PlatformTenantId_PlatformLegalDocumentId] ON [platform].[TenantTermsAcceptances] ([PlatformTenantId], [PlatformLegalDocumentId]);
END;

IF NOT EXISTS (
    SELECT * FROM [platform].[__EFMigrationsHistory]
    WHERE [MigrationId] = N'20261016091612_Legal'
)
BEGIN
    CREATE INDEX [IX_TenantTermsAcceptances_PlatformTenantRegistrationId] ON [platform].[TenantTermsAcceptances] ([PlatformTenantRegistrationId]);
END;

IF NOT EXISTS (
    SELECT * FROM [platform].[__EFMigrationsHistory]
    WHERE [MigrationId] = N'20261016091612_Legal'
)
BEGIN
    CREATE INDEX [IX_TenantTermsAcceptances_RecordedByUserId] ON [platform].[TenantTermsAcceptances] ([RecordedByUserId]);
END;

IF NOT EXISTS (
    SELECT * FROM [platform].[__EFMigrationsHistory]
    WHERE [MigrationId] = N'20261016091612_Legal'
)
BEGIN
    EXEC(N'CREATE UNIQUE INDEX [IX_TermsReminders_OncePerStep] ON [platform].[TermsReminders] ([PlatformTenantId], [PlatformLegalDocumentId], [Step]) WHERE [Step] <> 20');
END;

IF NOT EXISTS (
    SELECT * FROM [platform].[__EFMigrationsHistory]
    WHERE [MigrationId] = N'20261016091612_Legal'
)
BEGIN
    CREATE INDEX [IX_TermsReminders_PlatformLegalDocumentId] ON [platform].[TermsReminders] ([PlatformLegalDocumentId]);
END;

IF NOT EXISTS (
    SELECT * FROM [platform].[__EFMigrationsHistory]
    WHERE [MigrationId] = N'20261016091612_Legal'
)
BEGIN
    CREATE INDEX [IX_TermsReminders_PlatformTenantId_CreatedUtc] ON [platform].[TermsReminders] ([PlatformTenantId], [CreatedUtc]);
END;

IF NOT EXISTS (
    SELECT * FROM [platform].[__EFMigrationsHistory]
    WHERE [MigrationId] = N'20261016091612_Legal'
)
BEGIN
    CREATE INDEX [IX_TermsReminders_SentByUserId] ON [platform].[TermsReminders] ([SentByUserId]);
END;

IF NOT EXISTS (
    SELECT * FROM [platform].[__EFMigrationsHistory]
    WHERE [MigrationId] = N'20261016091612_Legal'
)
BEGIN
    INSERT INTO [platform].[__EFMigrationsHistory] ([MigrationId], [ProductVersion])
    VALUES (N'20261016091612_Legal', N'10.0.15');
END;

COMMIT;
GO

BEGIN TRANSACTION;
IF NOT EXISTS (
    SELECT * FROM [platform].[__EFMigrationsHistory]
    WHERE [MigrationId] = N'20261016110140_Contracts'
)
BEGIN
    CREATE TABLE [platform].[PublishedEvents] (
        [Id] uniqueidentifier NOT NULL,
        [Sequence] bigint NOT NULL IDENTITY,
        [Type] varchar(100) NOT NULL,
        [PlatformTenantId] uniqueidentifier NULL,
        [OutboxMessageId] uniqueidentifier NOT NULL,
        [Payload] nvarchar(max) NOT NULL,
        [OccurredUtc] datetimeoffset NOT NULL,
        [CreatedUtc] datetimeoffset NOT NULL,
        [LastModifiedUtc] datetimeoffset NULL,
        CONSTRAINT [PK_PublishedEvents] PRIMARY KEY ([Id])
    );
END;

IF NOT EXISTS (
    SELECT * FROM [platform].[__EFMigrationsHistory]
    WHERE [MigrationId] = N'20261016110140_Contracts'
)
BEGIN
    CREATE INDEX [IX_PublishedEvents_CreatedUtc] ON [platform].[PublishedEvents] ([CreatedUtc]);
END;

IF NOT EXISTS (
    SELECT * FROM [platform].[__EFMigrationsHistory]
    WHERE [MigrationId] = N'20261016110140_Contracts'
)
BEGIN
    CREATE UNIQUE INDEX [IX_PublishedEvents_OutboxMessageId_Type] ON [platform].[PublishedEvents] ([OutboxMessageId], [Type]);
END;

IF NOT EXISTS (
    SELECT * FROM [platform].[__EFMigrationsHistory]
    WHERE [MigrationId] = N'20261016110140_Contracts'
)
BEGIN
    CREATE UNIQUE INDEX [IX_PublishedEvents_Sequence] ON [platform].[PublishedEvents] ([Sequence]);
END;

IF NOT EXISTS (
    SELECT * FROM [platform].[__EFMigrationsHistory]
    WHERE [MigrationId] = N'20261016110140_Contracts'
)
BEGIN
    INSERT INTO [platform].[__EFMigrationsHistory] ([MigrationId], [ProductVersion])
    VALUES (N'20261016110140_Contracts', N'10.0.15');
END;

COMMIT;
GO

BEGIN TRANSACTION;
IF NOT EXISTS (
    SELECT * FROM [platform].[__EFMigrationsHistory]
    WHERE [MigrationId] = N'20261016175744_Leads'
)
BEGIN
    CREATE TABLE [platform].[SalesLeads] (
        [Id] uniqueidentifier NOT NULL,
        [CompanyName] nvarchar(200) NOT NULL,
        [ContactName] nvarchar(120) NOT NULL,
        [Email] nvarchar(254) NOT NULL,
        [Phone] varchar(40) NULL,
        [CountryCode] char(2) NULL,
        [Kind] int NOT NULL,
        [Message] nvarchar(2000) NULL,
        [Language] varchar(8) NOT NULL,
        [SourcePage] nvarchar(100) NULL,
        [ClientIp] varchar(45) NULL,
        [Status] int NOT NULL,
        [StatusChangedUtc] datetimeoffset NOT NULL,
        [StaffNote] nvarchar(1000) NULL,
        [HandledByUserId] uniqueidentifier NULL,
        [RowVersion] rowversion NULL,
        [CreatedUtc] datetimeoffset NOT NULL,
        [LastModifiedUtc] datetimeoffset NULL,
        CONSTRAINT [PK_SalesLeads] PRIMARY KEY ([Id]),
        CONSTRAINT [FK_SalesLeads_Users_HandledByUserId] FOREIGN KEY ([HandledByUserId]) REFERENCES [platform].[Users] ([Id]) ON DELETE NO ACTION
    );
END;

IF NOT EXISTS (
    SELECT * FROM [platform].[__EFMigrationsHistory]
    WHERE [MigrationId] = N'20261016175744_Leads'
)
BEGIN
    CREATE INDEX [IX_SalesLeads_HandledByUserId] ON [platform].[SalesLeads] ([HandledByUserId]);
END;

IF NOT EXISTS (
    SELECT * FROM [platform].[__EFMigrationsHistory]
    WHERE [MigrationId] = N'20261016175744_Leads'
)
BEGIN
    CREATE INDEX [IX_SalesLeads_Status_CreatedUtc] ON [platform].[SalesLeads] ([Status], [CreatedUtc]);
END;

IF NOT EXISTS (
    SELECT * FROM [platform].[__EFMigrationsHistory]
    WHERE [MigrationId] = N'20261016175744_Leads'
)
BEGIN
    CREATE INDEX [IX_SalesLeads_Status_StatusChangedUtc] ON [platform].[SalesLeads] ([Status], [StatusChangedUtc]);
END;

IF NOT EXISTS (
    SELECT * FROM [platform].[__EFMigrationsHistory]
    WHERE [MigrationId] = N'20261016175744_Leads'
)
BEGIN
    INSERT INTO [platform].[__EFMigrationsHistory] ([MigrationId], [ProductVersion])
    VALUES (N'20261016175744_Leads', N'10.0.15');
END;

COMMIT;
GO

BEGIN TRANSACTION;
IF NOT EXISTS (
    SELECT * FROM [platform].[__EFMigrationsHistory]
    WHERE [MigrationId] = N'20261016214930_TenantChanges'
)
BEGIN
    CREATE TABLE [platform].[TenantChangeRequests] (
        [Id] uniqueidentifier NOT NULL,
        [PlatformTenantId] uniqueidentifier NOT NULL,
        [Reason] nvarchar(1000) NOT NULL,
        [Status] int NOT NULL,
        [SubmittedByReference] nvarchar(200) NOT NULL,
        [SubmittedByName] nvarchar(200) NOT NULL,
        [DecidedUtc] datetimeoffset NULL,
        [DecidedByUserId] uniqueidentifier NULL,
        [DecisionNote] nvarchar(1000) NULL,
        [RowVersion] rowversion NULL,
        [PreviousEmail] nvarchar(254) NOT NULL,
        [PreviousLegalName] nvarchar(200) NOT NULL,
        [PreviousPhone] varchar(16) NOT NULL,
        [PreviousTradingName] nvarchar(200) NULL,
        [PreviousCity] nvarchar(100) NOT NULL,
        [PreviousCountryCode] char(2) NOT NULL,
        [PreviousAddressLine1] nvarchar(200) NOT NULL,
        [PreviousAddressLine2] nvarchar(200) NULL,
        [PreviousPostalCode] nvarchar(20) NULL,
        [PreviousStateProvince] nvarchar(100) NULL,
        [ProposedEmail] nvarchar(254) NOT NULL,
        [ProposedLegalName] nvarchar(200) NOT NULL,
        [ProposedPhone] varchar(16) NOT NULL,
        [ProposedTradingName] nvarchar(200) NULL,
        [ProposedCity] nvarchar(100) NOT NULL,
        [ProposedCountryCode] char(2) NOT NULL,
        [ProposedAddressLine1] nvarchar(200) NOT NULL,
        [ProposedAddressLine2] nvarchar(200) NULL,
        [ProposedPostalCode] nvarchar(20) NULL,
        [ProposedStateProvince] nvarchar(100) NULL,
        [CreatedUtc] datetimeoffset NOT NULL,
        [LastModifiedUtc] datetimeoffset NULL,
        CONSTRAINT [PK_TenantChangeRequests] PRIMARY KEY ([Id]),
        CONSTRAINT [FK_TenantChangeRequests_Tenants_PlatformTenantId] FOREIGN KEY ([PlatformTenantId]) REFERENCES [platform].[Tenants] ([Id]) ON DELETE NO ACTION,
        CONSTRAINT [FK_TenantChangeRequests_Users_DecidedByUserId] FOREIGN KEY ([DecidedByUserId]) REFERENCES [platform].[Users] ([Id]) ON DELETE NO ACTION
    );
END;

IF NOT EXISTS (
    SELECT * FROM [platform].[__EFMigrationsHistory]
    WHERE [MigrationId] = N'20261016214930_TenantChanges'
)
BEGIN
    CREATE TABLE [platform].[TenantChangeProofs] (
        [PlatformTenantChangeRequestId] uniqueidentifier NOT NULL,
        [FileName] nvarchar(200) NOT NULL,
        [ContentType] varchar(50) NOT NULL,
        [Content] varbinary(max) NOT NULL,
        [SizeBytes] int NOT NULL,
        [Sha256] char(64) NOT NULL,
        CONSTRAINT [PK_TenantChangeProofs] PRIMARY KEY ([PlatformTenantChangeRequestId]),
        CONSTRAINT [FK_TenantChangeProofs_TenantChangeRequests_PlatformTenantChangeRequestId] FOREIGN KEY ([PlatformTenantChangeRequestId]) REFERENCES [platform].[TenantChangeRequests] ([Id]) ON DELETE CASCADE
    );
END;

IF NOT EXISTS (
    SELECT * FROM [platform].[__EFMigrationsHistory]
    WHERE [MigrationId] = N'20261016214930_TenantChanges'
)
BEGIN
    CREATE INDEX [IX_TenantChangeRequests_DecidedByUserId] ON [platform].[TenantChangeRequests] ([DecidedByUserId]);
END;

IF NOT EXISTS (
    SELECT * FROM [platform].[__EFMigrationsHistory]
    WHERE [MigrationId] = N'20261016214930_TenantChanges'
)
BEGIN
    EXEC(N'CREATE UNIQUE INDEX [IX_TenantChangeRequests_OnePending] ON [platform].[TenantChangeRequests] ([PlatformTenantId]) WHERE [Status] = 1');
END;

IF NOT EXISTS (
    SELECT * FROM [platform].[__EFMigrationsHistory]
    WHERE [MigrationId] = N'20261016214930_TenantChanges'
)
BEGIN
    CREATE INDEX [IX_TenantChangeRequests_PlatformTenantId_CreatedUtc] ON [platform].[TenantChangeRequests] ([PlatformTenantId], [CreatedUtc]);
END;

IF NOT EXISTS (
    SELECT * FROM [platform].[__EFMigrationsHistory]
    WHERE [MigrationId] = N'20261016214930_TenantChanges'
)
BEGIN
    CREATE INDEX [IX_TenantChangeRequests_Status_CreatedUtc] ON [platform].[TenantChangeRequests] ([Status], [CreatedUtc]);
END;

IF NOT EXISTS (
    SELECT * FROM [platform].[__EFMigrationsHistory]
    WHERE [MigrationId] = N'20261016214930_TenantChanges'
)
BEGIN
    INSERT INTO [platform].[__EFMigrationsHistory] ([MigrationId], [ProductVersion])
    VALUES (N'20261016214930_TenantChanges', N'10.0.15');
END;

COMMIT;
GO

BEGIN TRANSACTION;
IF NOT EXISTS (
    SELECT * FROM [platform].[__EFMigrationsHistory]
    WHERE [MigrationId] = N'20261018071633_OwnerSupport'
)
BEGIN
    ALTER TABLE [platform].[DeviceLinks] ADD [SupportRequestId] uniqueidentifier NULL;
END;

IF NOT EXISTS (
    SELECT * FROM [platform].[__EFMigrationsHistory]
    WHERE [MigrationId] = N'20261018071633_OwnerSupport'
)
BEGIN
    CREATE TABLE [platform].[OwnerSupportRequests] (
        [Id] uniqueidentifier NOT NULL,
        [PlatformTenantId] uniqueidentifier NOT NULL,
        [Kind] int NOT NULL,
        [Reason] nvarchar(500) NOT NULL,
        [IdentityCheck] nvarchar(500) NOT NULL,
        [ReplaceDeviceId] uniqueidentifier NULL,
        [RequestedBy] uniqueidentifier NOT NULL,
        [RequestedUtc] datetimeoffset NOT NULL,
        [Status] int NOT NULL,
        [DecidedBy] uniqueidentifier NULL,
        [DecidedUtc] datetimeoffset NULL,
        [DecisionNote] nvarchar(500) NULL,
        [CompletedUtc] datetimeoffset NULL,
        [RowVersion] rowversion NULL,
        [CreatedUtc] datetimeoffset NOT NULL,
        [LastModifiedUtc] datetimeoffset NULL,
        CONSTRAINT [PK_OwnerSupportRequests] PRIMARY KEY ([Id]),
        CONSTRAINT [FK_OwnerSupportRequests_Devices_ReplaceDeviceId] FOREIGN KEY ([ReplaceDeviceId]) REFERENCES [platform].[Devices] ([Id]) ON DELETE NO ACTION,
        CONSTRAINT [FK_OwnerSupportRequests_Tenants_PlatformTenantId] FOREIGN KEY ([PlatformTenantId]) REFERENCES [platform].[Tenants] ([Id]) ON DELETE NO ACTION
    );
END;

IF NOT EXISTS (
    SELECT * FROM [platform].[__EFMigrationsHistory]
    WHERE [MigrationId] = N'20261018071633_OwnerSupport'
)
BEGIN
    CREATE INDEX [IX_DeviceLinks_SupportRequestId] ON [platform].[DeviceLinks] ([SupportRequestId]);
END;

IF NOT EXISTS (
    SELECT * FROM [platform].[__EFMigrationsHistory]
    WHERE [MigrationId] = N'20261018071633_OwnerSupport'
)
BEGIN
    CREATE INDEX [IX_OwnerSupportRequests_PlatformTenantId_Status] ON [platform].[OwnerSupportRequests] ([PlatformTenantId], [Status]);
END;

IF NOT EXISTS (
    SELECT * FROM [platform].[__EFMigrationsHistory]
    WHERE [MigrationId] = N'20261018071633_OwnerSupport'
)
BEGIN
    CREATE INDEX [IX_OwnerSupportRequests_ReplaceDeviceId] ON [platform].[OwnerSupportRequests] ([ReplaceDeviceId]);
END;

IF NOT EXISTS (
    SELECT * FROM [platform].[__EFMigrationsHistory]
    WHERE [MigrationId] = N'20261018071633_OwnerSupport'
)
BEGIN
    ALTER TABLE [platform].[DeviceLinks] ADD CONSTRAINT [FK_DeviceLinks_OwnerSupportRequests_SupportRequestId] FOREIGN KEY ([SupportRequestId]) REFERENCES [platform].[OwnerSupportRequests] ([Id]) ON DELETE NO ACTION;
END;

IF NOT EXISTS (
    SELECT * FROM [platform].[__EFMigrationsHistory]
    WHERE [MigrationId] = N'20261018071633_OwnerSupport'
)
BEGIN
    INSERT INTO [platform].[__EFMigrationsHistory] ([MigrationId], [ProductVersion])
    VALUES (N'20261018071633_OwnerSupport', N'10.0.15');
END;

COMMIT;
GO

BEGIN TRANSACTION;
IF NOT EXISTS (
    SELECT * FROM [platform].[__EFMigrationsHistory]
    WHERE [MigrationId] = N'20261021220425_DeviceOriginAndSignInCountry'
)
BEGIN
    ALTER TABLE [platform].[UserSessions] ADD [Country] char(2) NULL;
END;

IF NOT EXISTS (
    SELECT * FROM [platform].[__EFMigrationsHistory]
    WHERE [MigrationId] = N'20261021220425_DeviceOriginAndSignInCountry'
)
BEGIN
    ALTER TABLE [platform].[Devices] ADD [ApprovedByName] nvarchar(120) NULL;
END;

IF NOT EXISTS (
    SELECT * FROM [platform].[__EFMigrationsHistory]
    WHERE [MigrationId] = N'20261021220425_DeviceOriginAndSignInCountry'
)
BEGIN
    ALTER TABLE [platform].[Devices] ADD [RegisteredCountry] char(2) NULL;
END;

IF NOT EXISTS (
    SELECT * FROM [platform].[__EFMigrationsHistory]
    WHERE [MigrationId] = N'20261021220425_DeviceOriginAndSignInCountry'
)
BEGIN
    ALTER TABLE [platform].[Devices] ADD [RegisteredIp] varchar(45) NULL;
END;

IF NOT EXISTS (
    SELECT * FROM [platform].[__EFMigrationsHistory]
    WHERE [MigrationId] = N'20261021220425_DeviceOriginAndSignInCountry'
)
BEGIN
    ALTER TABLE [platform].[Devices] ADD [RegisteredUserAgent] nvarchar(512) NULL;
END;

IF NOT EXISTS (
    SELECT * FROM [platform].[__EFMigrationsHistory]
    WHERE [MigrationId] = N'20261021220425_DeviceOriginAndSignInCountry'
)
BEGIN
    CREATE INDEX [IX_UserSessions_CreatedUtc] ON [platform].[UserSessions] ([CreatedUtc]);
END;

IF NOT EXISTS (
    SELECT * FROM [platform].[__EFMigrationsHistory]
    WHERE [MigrationId] = N'20261021220425_DeviceOriginAndSignInCountry'
)
BEGIN
    EXEC(N'UPDATE d SET [ApprovedByName] = e.[ActorName] FROM [platform].[Devices] d CROSS APPLY (SELECT TOP 1 x.[ActorName] FROM [platform].[DeviceEvents] x WHERE x.[PlatformDeviceId] = d.[Id] AND x.[EventCode] = N''platform.device_history.approved'' ORDER BY x.[CreatedUtc] DESC) e WHERE d.[ApprovedByName] IS NULL AND d.[ApprovedUtc] IS NOT NULL');
END;

IF NOT EXISTS (
    SELECT * FROM [platform].[__EFMigrationsHistory]
    WHERE [MigrationId] = N'20261021220425_DeviceOriginAndSignInCountry'
)
BEGIN
    INSERT INTO [platform].[__EFMigrationsHistory] ([MigrationId], [ProductVersion])
    VALUES (N'20261021220425_DeviceOriginAndSignInCountry', N'10.0.15');
END;

COMMIT;
GO

BEGIN TRANSACTION;
IF NOT EXISTS (
    SELECT * FROM [platform].[__EFMigrationsHistory]
    WHERE [MigrationId] = N'20261022205239_SecuritySettings'
)
BEGIN
    CREATE TABLE [platform].[SecuritySettings] (
        [Id] uniqueidentifier NOT NULL,
        [Key] varchar(20) NOT NULL,
        [RequireMfa] bit NOT NULL,
        [UpdatedByUserId] uniqueidentifier NULL,
        [RowVersion] rowversion NULL,
        [CreatedUtc] datetimeoffset NOT NULL,
        [LastModifiedUtc] datetimeoffset NULL,
        CONSTRAINT [PK_SecuritySettings] PRIMARY KEY ([Id]),
        CONSTRAINT [FK_SecuritySettings_Users_UpdatedByUserId] FOREIGN KEY ([UpdatedByUserId]) REFERENCES [platform].[Users] ([Id]) ON DELETE NO ACTION
    );
END;

IF NOT EXISTS (
    SELECT * FROM [platform].[__EFMigrationsHistory]
    WHERE [MigrationId] = N'20261022205239_SecuritySettings'
)
BEGIN
    CREATE UNIQUE INDEX [IX_SecuritySettings_Key] ON [platform].[SecuritySettings] ([Key]);
END;

IF NOT EXISTS (
    SELECT * FROM [platform].[__EFMigrationsHistory]
    WHERE [MigrationId] = N'20261022205239_SecuritySettings'
)
BEGIN
    CREATE INDEX [IX_SecuritySettings_UpdatedByUserId] ON [platform].[SecuritySettings] ([UpdatedByUserId]);
END;

IF NOT EXISTS (
    SELECT * FROM [platform].[__EFMigrationsHistory]
    WHERE [MigrationId] = N'20261022205239_SecuritySettings'
)
BEGIN
    INSERT INTO [platform].[__EFMigrationsHistory] ([MigrationId], [ProductVersion])
    VALUES (N'20261022205239_SecuritySettings', N'10.0.15');
END;

COMMIT;
GO

BEGIN TRANSACTION;
IF NOT EXISTS (
    SELECT * FROM [platform].[__EFMigrationsHistory]
    WHERE [MigrationId] = N'20261023080255_JobRuns'
)
BEGIN
    CREATE TABLE [platform].[JobRuns] (
        [Id] uniqueidentifier NOT NULL,
        [Job] varchar(100) NOT NULL,
        [FinishedUtc] datetimeoffset NULL,
        [Handled] int NOT NULL,
        [Failed] int NOT NULL,
        [ErrorCode] varchar(200) NULL,
        [CreatedUtc] datetimeoffset NOT NULL,
        [LastModifiedUtc] datetimeoffset NULL,
        CONSTRAINT [PK_JobRuns] PRIMARY KEY ([Id])
    );
END;

IF NOT EXISTS (
    SELECT * FROM [platform].[__EFMigrationsHistory]
    WHERE [MigrationId] = N'20261023080255_JobRuns'
)
BEGIN
    CREATE INDEX [IX_JobRuns_CreatedUtc] ON [platform].[JobRuns] ([CreatedUtc]);
END;

IF NOT EXISTS (
    SELECT * FROM [platform].[__EFMigrationsHistory]
    WHERE [MigrationId] = N'20261023080255_JobRuns'
)
BEGIN
    CREATE INDEX [IX_JobRuns_Job_CreatedUtc] ON [platform].[JobRuns] ([Job], [CreatedUtc]);
END;

IF NOT EXISTS (
    SELECT * FROM [platform].[__EFMigrationsHistory]
    WHERE [MigrationId] = N'20261023080255_JobRuns'
)
BEGIN
    INSERT INTO [platform].[__EFMigrationsHistory] ([MigrationId], [ProductVersion])
    VALUES (N'20261023080255_JobRuns', N'10.0.15');
END;

COMMIT;
GO

BEGIN TRANSACTION;
IF NOT EXISTS (
    SELECT * FROM [platform].[__EFMigrationsHistory]
    WHERE [MigrationId] = N'20261023081422_MaintenanceWindows'
)
BEGIN
    CREATE TABLE [platform].[MaintenanceWindows] (
        [Id] uniqueidentifier NOT NULL,
        [StartsUtc] datetimeoffset NOT NULL,
        [EndsUtc] datetimeoffset NOT NULL,
        [Sites] int NOT NULL,
        [NoticeHours] int NOT NULL,
        [MessageEn] nvarchar(500) NULL,
        [MessageFr] nvarchar(500) NULL,
        [MessageEs] nvarchar(500) NULL,
        [PassHash] varchar(128) NOT NULL,
        [CreatedByUserId] uniqueidentifier NULL,
        [CancelledUtc] datetimeoffset NULL,
        [EndedEarlyUtc] datetimeoffset NULL,
        [StoppedByUserId] uniqueidentifier NULL,
        [RowVersion] rowversion NULL,
        [CreatedUtc] datetimeoffset NOT NULL,
        [LastModifiedUtc] datetimeoffset NULL,
        CONSTRAINT [PK_MaintenanceWindows] PRIMARY KEY ([Id])
    );
END;

IF NOT EXISTS (
    SELECT * FROM [platform].[__EFMigrationsHistory]
    WHERE [MigrationId] = N'20261023081422_MaintenanceWindows'
)
BEGIN
    CREATE INDEX [IX_MaintenanceWindows_EndsUtc] ON [platform].[MaintenanceWindows] ([EndsUtc]);
END;

IF NOT EXISTS (
    SELECT * FROM [platform].[__EFMigrationsHistory]
    WHERE [MigrationId] = N'20261023081422_MaintenanceWindows'
)
BEGIN
    CREATE UNIQUE INDEX [IX_MaintenanceWindows_PassHash] ON [platform].[MaintenanceWindows] ([PassHash]);
END;

IF NOT EXISTS (
    SELECT * FROM [platform].[__EFMigrationsHistory]
    WHERE [MigrationId] = N'20261023081422_MaintenanceWindows'
)
BEGIN
    INSERT INTO [platform].[__EFMigrationsHistory] ([MigrationId], [ProductVersion])
    VALUES (N'20261023081422_MaintenanceWindows', N'10.0.15');
END;

COMMIT;
GO

BEGIN TRANSACTION;
IF NOT EXISTS (
    SELECT * FROM [platform].[__EFMigrationsHistory]
    WHERE [MigrationId] = N'20261025065710_EmployeeNumbers'
)
BEGIN
    CREATE SEQUENCE [platform].[EmployeeNumbers] START WITH 1 INCREMENT BY 1 NO CYCLE;
END;

IF NOT EXISTS (
    SELECT * FROM [platform].[__EFMigrationsHistory]
    WHERE [MigrationId] = N'20261025065710_EmployeeNumbers'
)
BEGIN

    WITH numbered AS (
        SELECT [Id], ROW_NUMBER() OVER (ORDER BY [CreatedUtc], [Id]) AS [N]
        FROM [platform].[Users]
    )
    UPDATE u SET [EmployeeNumber] = 'TC-' + RIGHT('0000' + CAST(n.[N] AS varchar(20)), CASE WHEN n.[N] > 9999 THEN LEN(CAST(n.[N] AS varchar(20))) ELSE 4 END)
    FROM [platform].[Users] u JOIN numbered n ON n.[Id] = u.[Id];

    DECLARE @restart nvarchar(200) = N'ALTER SEQUENCE [platform].[EmployeeNumbers] RESTART WITH '
        + CAST((SELECT COUNT(*) + 1 FROM [platform].[Users]) AS nvarchar(20));
    EXEC (@restart);

END;

IF NOT EXISTS (
    SELECT * FROM [platform].[__EFMigrationsHistory]
    WHERE [MigrationId] = N'20261025065710_EmployeeNumbers'
)
BEGIN
    EXEC(N'CREATE UNIQUE INDEX [IX_Users_EmployeeNumber] ON [platform].[Users] ([EmployeeNumber]) WHERE [EmployeeNumber] IS NOT NULL');
END;

IF NOT EXISTS (
    SELECT * FROM [platform].[__EFMigrationsHistory]
    WHERE [MigrationId] = N'20261025065710_EmployeeNumbers'
)
BEGIN
    INSERT INTO [platform].[__EFMigrationsHistory] ([MigrationId], [ProductVersion])
    VALUES (N'20261025065710_EmployeeNumbers', N'10.0.15');
END;

COMMIT;
GO

BEGIN TRANSACTION;
IF NOT EXISTS (
    SELECT * FROM [platform].[__EFMigrationsHistory]
    WHERE [MigrationId] = N'20261027063428_IdleSettings'
)
BEGIN
    ALTER TABLE [platform].[SecuritySettings] ADD [IdleMinutes] int NOT NULL DEFAULT 5;
END;

IF NOT EXISTS (
    SELECT * FROM [platform].[__EFMigrationsHistory]
    WHERE [MigrationId] = N'20261027063428_IdleSettings'
)
BEGIN
    ALTER TABLE [platform].[SecuritySettings] ADD [IdleWarnMinutes] int NOT NULL DEFAULT 1;
END;

IF NOT EXISTS (
    SELECT * FROM [platform].[__EFMigrationsHistory]
    WHERE [MigrationId] = N'20261027063428_IdleSettings'
)
BEGIN
    INSERT INTO [platform].[__EFMigrationsHistory] ([MigrationId], [ProductVersion])
    VALUES (N'20261027063428_IdleSettings', N'10.0.15');
END;

COMMIT;
GO

BEGIN TRANSACTION;
IF NOT EXISTS (
    SELECT * FROM [platform].[__EFMigrationsHistory]
    WHERE [MigrationId] = N'20261030040445_ShipmentCap'
)
BEGIN
    ALTER TABLE [platform].[PlanVersions] ADD [ExtraShipmentPrice] decimal(19,4) NOT NULL DEFAULT 0.0;
END;

IF NOT EXISTS (
    SELECT * FROM [platform].[__EFMigrationsHistory]
    WHERE [MigrationId] = N'20261030040445_ShipmentCap'
)
BEGIN
    CREATE TABLE [platform].[TenantShipmentUsage] (
        [Id] uniqueidentifier NOT NULL,
        [PlatformTenantId] uniqueidentifier NOT NULL,
        [Month] char(7) NOT NULL,
        [Shipments] int NOT NULL,
        [IsFinal] bit NOT NULL,
        [ReportedUtc] datetimeoffset NOT NULL,
        [Cap] int NULL,
        [ExtraShipments] int NULL,
        [ChargedAmount] decimal(19,4) NULL,
        [CurrencyCode] char(3) NULL,
        [ChargedUtc] datetimeoffset NULL,
        [RowVersion] rowversion NULL,
        [CreatedUtc] datetimeoffset NOT NULL,
        [LastModifiedUtc] datetimeoffset NULL,
        CONSTRAINT [PK_TenantShipmentUsage] PRIMARY KEY ([Id]),
        CONSTRAINT [FK_TenantShipmentUsage_Tenants_PlatformTenantId] FOREIGN KEY ([PlatformTenantId]) REFERENCES [platform].[Tenants] ([Id]) ON DELETE NO ACTION
    );
END;

IF NOT EXISTS (
    SELECT * FROM [platform].[__EFMigrationsHistory]
    WHERE [MigrationId] = N'20261030040445_ShipmentCap'
)
BEGIN
    CREATE UNIQUE INDEX [IX_TenantShipmentUsage_OnePerMonth] ON [platform].[TenantShipmentUsage] ([PlatformTenantId], [Month]);
END;

IF NOT EXISTS (
    SELECT * FROM [platform].[__EFMigrationsHistory]
    WHERE [MigrationId] = N'20261030040445_ShipmentCap'
)
BEGIN
    INSERT INTO [platform].[__EFMigrationsHistory] ([MigrationId], [ProductVersion])
    VALUES (N'20261030040445_ShipmentCap', N'10.0.15');
END;

COMMIT;
GO

BEGIN TRANSACTION;
IF NOT EXISTS (
    SELECT * FROM [platform].[__EFMigrationsHistory]
    WHERE [MigrationId] = N'20261030050813_PlanModules'
)
BEGIN
    INSERT INTO [platform].[PlanVersionFeatures] ([PlanVersionId], [Feature])
    SELECT v.[Id], m.[Feature]
    FROM [platform].[PlanVersions] AS v
    CROSS JOIN (VALUES (12), (13), (14), (15), (16), (17), (18)) AS m([Feature])
    WHERE NOT EXISTS (SELECT 1 FROM [platform].[PlanVersionFeatures] AS f WHERE f.[PlanVersionId] = v.[Id] AND f.[Feature] = m.[Feature]);
END;

IF NOT EXISTS (
    SELECT * FROM [platform].[__EFMigrationsHistory]
    WHERE [MigrationId] = N'20261030050813_PlanModules'
)
BEGIN
    INSERT INTO [platform].[__EFMigrationsHistory] ([MigrationId], [ProductVersion])
    VALUES (N'20261030050813_PlanModules', N'10.0.15');
END;

COMMIT;
GO

BEGIN TRANSACTION;
IF NOT EXISTS (
    SELECT * FROM [platform].[__EFMigrationsHistory]
    WHERE [MigrationId] = N'20261102202423_SalesFeedAndCheckout'
)
BEGIN
    ALTER TABLE [platform].[Subscriptions] ADD [RenewalRemindedForUtc] datetimeoffset NULL;
END;

IF NOT EXISTS (
    SELECT * FROM [platform].[__EFMigrationsHistory]
    WHERE [MigrationId] = N'20261102202423_SalesFeedAndCheckout'
)
BEGIN
    ALTER TABLE [platform].[MerchantAccounts] ADD [CheckoutBackgroundColor] varchar(7) NULL;
END;

IF NOT EXISTS (
    SELECT * FROM [platform].[__EFMigrationsHistory]
    WHERE [MigrationId] = N'20261102202423_SalesFeedAndCheckout'
)
BEGIN
    ALTER TABLE [platform].[MerchantAccounts] ADD [CheckoutButtonColor] varchar(7) NULL;
END;

IF NOT EXISTS (
    SELECT * FROM [platform].[__EFMigrationsHistory]
    WHERE [MigrationId] = N'20261102202423_SalesFeedAndCheckout'
)
BEGIN
    ALTER TABLE [platform].[MerchantAccounts] ADD [CheckoutDisplayName] nvarchar(100) NULL;
END;

IF NOT EXISTS (
    SELECT * FROM [platform].[__EFMigrationsHistory]
    WHERE [MigrationId] = N'20261102202423_SalesFeedAndCheckout'
)
BEGIN
    ALTER TABLE [platform].[MerchantAccounts] ADD [CheckoutIconUrl] varchar(500) NULL;
END;

IF NOT EXISTS (
    SELECT * FROM [platform].[__EFMigrationsHistory]
    WHERE [MigrationId] = N'20261102202423_SalesFeedAndCheckout'
)
BEGIN
    ALTER TABLE [platform].[MerchantAccounts] ADD [CheckoutLogoUrl] varchar(500) NULL;
END;

IF NOT EXISTS (
    SELECT * FROM [platform].[__EFMigrationsHistory]
    WHERE [MigrationId] = N'20261102202423_SalesFeedAndCheckout'
)
BEGIN
    ALTER TABLE [platform].[MerchantAccounts] ADD [StatementPrefix] varchar(10) NULL;
END;

IF NOT EXISTS (
    SELECT * FROM [platform].[__EFMigrationsHistory]
    WHERE [MigrationId] = N'20261102202423_SalesFeedAndCheckout'
)
BEGIN
    ALTER TABLE [platform].[MerchantAccounts] ADD [StatementSuffix] varchar(22) NULL;
END;

IF NOT EXISTS (
    SELECT * FROM [platform].[__EFMigrationsHistory]
    WHERE [MigrationId] = N'20261102202423_SalesFeedAndCheckout'
)
BEGIN
    ALTER TABLE [platform].[CardTransactions] ADD [Delayed] bit NOT NULL DEFAULT CAST(0 AS bit);
END;

IF NOT EXISTS (
    SELECT * FROM [platform].[__EFMigrationsHistory]
    WHERE [MigrationId] = N'20261102202423_SalesFeedAndCheckout'
)
BEGIN
    ALTER TABLE [platform].[CardTransactions] ADD [Wallet] varchar(20) NULL;
END;

IF NOT EXISTS (
    SELECT * FROM [platform].[__EFMigrationsHistory]
    WHERE [MigrationId] = N'20261102202423_SalesFeedAndCheckout'
)
BEGIN
    CREATE TABLE [platform].[SalesFeedEvents] (
        [Id] uniqueidentifier NOT NULL,
        [Sequence] bigint NOT NULL,
        [EventType] varchar(40) NOT NULL,
        [Source] int NOT NULL,
        [SourceId] uniqueidentifier NULL,
        [TotalsDate] date NULL,
        [PlatformTenantId] uniqueidentifier NULL,
        [OccurredUtc] datetimeoffset NOT NULL,
        [Amount] decimal(18,2) NULL,
        [CurrencyCode] char(3) NULL,
        [Payload] nvarchar(max) NOT NULL,
        [Status] int NOT NULL,
        [LastError] nvarchar(200) NULL,
        [SentUtc] datetimeoffset NULL,
        [RowVersion] rowversion NULL,
        [CreatedUtc] datetimeoffset NOT NULL,
        [LastModifiedUtc] datetimeoffset NULL,
        CONSTRAINT [PK_SalesFeedEvents] PRIMARY KEY ([Id])
    );
END;

IF NOT EXISTS (
    SELECT * FROM [platform].[__EFMigrationsHistory]
    WHERE [MigrationId] = N'20261102202423_SalesFeedAndCheckout'
)
BEGIN
    CREATE TABLE [platform].[SalesFeedState] (
        [Id] uniqueidentifier NOT NULL,
        [Key] varchar(20) NOT NULL,
        [LastSuccessUtc] datetimeoffset NULL,
        [FailingSinceUtc] datetimeoffset NULL,
        [FailedAttempts] int NOT NULL,
        [NextAttemptUtc] datetimeoffset NULL,
        [LastFailure] varchar(40) NULL,
        [Problem] varchar(40) NULL,
        [ProblemUtc] datetimeoffset NULL,
        [AlertedUtc] datetimeoffset NULL,
        [RowVersion] rowversion NULL,
        [CreatedUtc] datetimeoffset NOT NULL,
        [LastModifiedUtc] datetimeoffset NULL,
        CONSTRAINT [PK_SalesFeedState] PRIMARY KEY ([Id])
    );
END;

IF NOT EXISTS (
    SELECT * FROM [platform].[__EFMigrationsHistory]
    WHERE [MigrationId] = N'20261102202423_SalesFeedAndCheckout'
)
BEGIN
    CREATE INDEX [IX_SalesFeedEvents_OccurredUtc] ON [platform].[SalesFeedEvents] ([OccurredUtc]);
END;

IF NOT EXISTS (
    SELECT * FROM [platform].[__EFMigrationsHistory]
    WHERE [MigrationId] = N'20261102202423_SalesFeedAndCheckout'
)
BEGIN
    CREATE UNIQUE INDEX [IX_SalesFeedEvents_Sequence] ON [platform].[SalesFeedEvents] ([Sequence]);
END;

IF NOT EXISTS (
    SELECT * FROM [platform].[__EFMigrationsHistory]
    WHERE [MigrationId] = N'20261102202423_SalesFeedAndCheckout'
)
BEGIN
    EXEC(N'CREATE UNIQUE INDEX [IX_SalesFeedEvents_Source_SourceId] ON [platform].[SalesFeedEvents] ([Source], [SourceId]) WHERE [SourceId] IS NOT NULL');
END;

IF NOT EXISTS (
    SELECT * FROM [platform].[__EFMigrationsHistory]
    WHERE [MigrationId] = N'20261102202423_SalesFeedAndCheckout'
)
BEGIN
    CREATE INDEX [IX_SalesFeedEvents_Status_Sequence] ON [platform].[SalesFeedEvents] ([Status], [Sequence]);
END;

IF NOT EXISTS (
    SELECT * FROM [platform].[__EFMigrationsHistory]
    WHERE [MigrationId] = N'20261102202423_SalesFeedAndCheckout'
)
BEGIN
    EXEC(N'CREATE UNIQUE INDEX [IX_SalesFeedEvents_TotalsDate] ON [platform].[SalesFeedEvents] ([TotalsDate]) WHERE [TotalsDate] IS NOT NULL');
END;

IF NOT EXISTS (
    SELECT * FROM [platform].[__EFMigrationsHistory]
    WHERE [MigrationId] = N'20261102202423_SalesFeedAndCheckout'
)
BEGIN
    CREATE UNIQUE INDEX [IX_SalesFeedState_Key] ON [platform].[SalesFeedState] ([Key]);
END;

IF NOT EXISTS (
    SELECT * FROM [platform].[__EFMigrationsHistory]
    WHERE [MigrationId] = N'20261102202423_SalesFeedAndCheckout'
)
BEGIN
    EXEC(N'UPDATE [platform].[MerchantAccounts] SET [StatementSuffix] = ''VIXLY'' WHERE [StatementSuffix] IS NULL;');
END;

IF NOT EXISTS (
    SELECT * FROM [platform].[__EFMigrationsHistory]
    WHERE [MigrationId] = N'20261102202423_SalesFeedAndCheckout'
)
BEGIN
    INSERT INTO [platform].[__EFMigrationsHistory] ([MigrationId], [ProductVersion])
    VALUES (N'20261102202423_SalesFeedAndCheckout', N'10.0.15');
END;

COMMIT;
GO

BEGIN TRANSACTION;
IF NOT EXISTS (
    SELECT * FROM [platform].[__EFMigrationsHistory]
    WHERE [MigrationId] = N'20261119135123_PlanAndLicences'
)
BEGIN
    ALTER TABLE [platform].[Subscriptions] ADD [LicenceNoticeForUtc] datetimeoffset NULL;
END;

IF NOT EXISTS (
    SELECT * FROM [platform].[__EFMigrationsHistory]
    WHERE [MigrationId] = N'20261119135123_PlanAndLicences'
)
BEGIN
    ALTER TABLE [platform].[Subscriptions] ADD [LicenceNoticeStage] int NOT NULL DEFAULT 0;
END;

IF NOT EXISTS (
    SELECT * FROM [platform].[__EFMigrationsHistory]
    WHERE [MigrationId] = N'20261119135123_PlanAndLicences'
)
BEGIN
    ALTER TABLE [platform].[Subscriptions] ADD [PendingByUserId] uniqueidentifier NULL;
END;

IF NOT EXISTS (
    SELECT * FROM [platform].[__EFMigrationsHistory]
    WHERE [MigrationId] = N'20261119135123_PlanAndLicences'
)
BEGIN
    ALTER TABLE [platform].[Subscriptions] ADD [PendingEffectiveUtc] datetimeoffset NULL;
END;

IF NOT EXISTS (
    SELECT * FROM [platform].[__EFMigrationsHistory]
    WHERE [MigrationId] = N'20261119135123_PlanAndLicences'
)
BEGIN
    ALTER TABLE [platform].[Subscriptions] ADD [PendingLicences] int NULL;
END;

IF NOT EXISTS (
    SELECT * FROM [platform].[__EFMigrationsHistory]
    WHERE [MigrationId] = N'20261119135123_PlanAndLicences'
)
BEGIN
    ALTER TABLE [platform].[Subscriptions] ADD [PendingPlanId] uniqueidentifier NULL;
END;

IF NOT EXISTS (
    SELECT * FROM [platform].[__EFMigrationsHistory]
    WHERE [MigrationId] = N'20261119135123_PlanAndLicences'
)
BEGIN
    ALTER TABLE [platform].[Subscriptions] ADD [PendingTerm] int NULL;
END;

IF NOT EXISTS (
    SELECT * FROM [platform].[__EFMigrationsHistory]
    WHERE [MigrationId] = N'20261119135123_PlanAndLicences'
)
BEGIN
    ALTER TABLE [platform].[Subscriptions] ADD [PendingUtc] datetimeoffset NULL;
END;

IF NOT EXISTS (
    SELECT * FROM [platform].[__EFMigrationsHistory]
    WHERE [MigrationId] = N'20261119135123_PlanAndLicences'
)
BEGIN
    ALTER TABLE [platform].[Subscriptions] ADD [PendingVersionId] uniqueidentifier NULL;
END;

IF NOT EXISTS (
    SELECT * FROM [platform].[__EFMigrationsHistory]
    WHERE [MigrationId] = N'20261119135123_PlanAndLicences'
)
BEGIN
    INSERT INTO [platform].[__EFMigrationsHistory] ([MigrationId], [ProductVersion])
    VALUES (N'20261119135123_PlanAndLicences', N'10.0.15');
END;

COMMIT;
GO

BEGIN TRANSACTION;
IF NOT EXISTS (
    SELECT * FROM [platform].[__EFMigrationsHistory]
    WHERE [MigrationId] = N'20261126173242_TenantDataExports'
)
BEGIN
    CREATE TABLE [platform].[TenantDataExports] (
        [Id] uniqueidentifier NOT NULL,
        [PlatformTenantId] uniqueidentifier NOT NULL,
        [RequestedByUserId] uniqueidentifier NOT NULL,
        [Status] int NOT NULL,
        [SentTo] nvarchar(320) NULL,
        [ExpiresUtc] datetimeoffset NULL,
        [ReportedUtc] datetimeoffset NULL,
        [FailureCode] nvarchar(100) NULL,
        [CreatedUtc] datetimeoffset NOT NULL,
        [LastModifiedUtc] datetimeoffset NULL,
        CONSTRAINT [PK_TenantDataExports] PRIMARY KEY ([Id]),
        CONSTRAINT [FK_TenantDataExports_Tenants_PlatformTenantId] FOREIGN KEY ([PlatformTenantId]) REFERENCES [platform].[Tenants] ([Id]) ON DELETE NO ACTION,
        CONSTRAINT [FK_TenantDataExports_Users_RequestedByUserId] FOREIGN KEY ([RequestedByUserId]) REFERENCES [platform].[Users] ([Id]) ON DELETE NO ACTION
    );
END;

IF NOT EXISTS (
    SELECT * FROM [platform].[__EFMigrationsHistory]
    WHERE [MigrationId] = N'20261126173242_TenantDataExports'
)
BEGIN
    CREATE INDEX [IX_TenantDataExports_PlatformTenantId_CreatedUtc] ON [platform].[TenantDataExports] ([PlatformTenantId], [CreatedUtc]);
END;

IF NOT EXISTS (
    SELECT * FROM [platform].[__EFMigrationsHistory]
    WHERE [MigrationId] = N'20261126173242_TenantDataExports'
)
BEGIN
    CREATE INDEX [IX_TenantDataExports_RequestedByUserId] ON [platform].[TenantDataExports] ([RequestedByUserId]);
END;

IF NOT EXISTS (
    SELECT * FROM [platform].[__EFMigrationsHistory]
    WHERE [MigrationId] = N'20261126173242_TenantDataExports'
)
BEGIN
    INSERT INTO [platform].[__EFMigrationsHistory] ([MigrationId], [ProductVersion])
    VALUES (N'20261126173242_TenantDataExports', N'10.0.15');
END;

COMMIT;
GO

BEGIN TRANSACTION;
IF NOT EXISTS (
    SELECT * FROM [platform].[__EFMigrationsHistory]
    WHERE [MigrationId] = N'20261127060032_CompanyDataSettings'
)
BEGIN
    CREATE TABLE [platform].[CompanyDataSettings] (
        [Id] uniqueidentifier NOT NULL,
        [Key] varchar(20) NOT NULL,
        [PaymentRuleOn] bit NOT NULL,
        [ExportWindowDays] int NOT NULL,
        [UpdatedByUserId] uniqueidentifier NULL,
        [RowVersion] rowversion NULL,
        [CreatedUtc] datetimeoffset NOT NULL,
        [LastModifiedUtc] datetimeoffset NULL,
        CONSTRAINT [PK_CompanyDataSettings] PRIMARY KEY ([Id]),
        CONSTRAINT [FK_CompanyDataSettings_Users_UpdatedByUserId] FOREIGN KEY ([UpdatedByUserId]) REFERENCES [platform].[Users] ([Id]) ON DELETE NO ACTION
    );
END;

IF NOT EXISTS (
    SELECT * FROM [platform].[__EFMigrationsHistory]
    WHERE [MigrationId] = N'20261127060032_CompanyDataSettings'
)
BEGIN
    CREATE UNIQUE INDEX [IX_CompanyDataSettings_Key] ON [platform].[CompanyDataSettings] ([Key]);
END;

IF NOT EXISTS (
    SELECT * FROM [platform].[__EFMigrationsHistory]
    WHERE [MigrationId] = N'20261127060032_CompanyDataSettings'
)
BEGIN
    CREATE INDEX [IX_CompanyDataSettings_UpdatedByUserId] ON [platform].[CompanyDataSettings] ([UpdatedByUserId]);
END;

IF NOT EXISTS (
    SELECT * FROM [platform].[__EFMigrationsHistory]
    WHERE [MigrationId] = N'20261127060032_CompanyDataSettings'
)
BEGIN
    INSERT INTO [platform].[__EFMigrationsHistory] ([MigrationId], [ProductVersion])
    VALUES (N'20261127060032_CompanyDataSettings', N'10.0.15');
END;

COMMIT;
GO

BEGIN TRANSACTION;
IF NOT EXISTS (
    SELECT * FROM [platform].[__EFMigrationsHistory]
    WHERE [MigrationId] = N'20261127063043_TenantDeletions'
)
BEGIN
    ALTER TABLE [platform].[CompanyDataSettings] ADD [CloseAfterSubscriptionEndedDays] int NOT NULL DEFAULT 30;
END;

IF NOT EXISTS (
    SELECT * FROM [platform].[__EFMigrationsHistory]
    WHERE [MigrationId] = N'20261127063043_TenantDeletions'
)
BEGIN
    ALTER TABLE [platform].[CompanyDataSettings] ADD [DeleteAfterDays] int NOT NULL DEFAULT 90;
END;

IF NOT EXISTS (
    SELECT * FROM [platform].[__EFMigrationsHistory]
    WHERE [MigrationId] = N'20261127063043_TenantDeletions'
)
BEGIN
    ALTER TABLE [platform].[CompanyDataSettings] ADD [DeletionOn] bit NOT NULL DEFAULT CAST(0 AS bit);
END;

IF NOT EXISTS (
    SELECT * FROM [platform].[__EFMigrationsHistory]
    WHERE [MigrationId] = N'20261127063043_TenantDeletions'
)
BEGIN
    ALTER TABLE [platform].[CompanyDataSettings] ADD [ReminderDays] int NOT NULL DEFAULT 7;
END;

IF NOT EXISTS (
    SELECT * FROM [platform].[__EFMigrationsHistory]
    WHERE [MigrationId] = N'20261127063043_TenantDeletions'
)
BEGIN
    ALTER TABLE [platform].[CompanyDataSettings] ADD [UnpaidKeepDays] int NOT NULL DEFAULT 365;
END;

IF NOT EXISTS (
    SELECT * FROM [platform].[__EFMigrationsHistory]
    WHERE [MigrationId] = N'20261127063043_TenantDeletions'
)
BEGIN
    CREATE TABLE [platform].[TenantDeletions] (
        [Id] uniqueidentifier NOT NULL,
        [PlatformTenantId] uniqueidentifier NOT NULL,
        [ClosedUtc] datetimeoffset NOT NULL,
        [DueUtc] datetimeoffset NOT NULL,
        [LimitUtc] datetimeoffset NOT NULL,
        [Status] int NOT NULL,
        [StatusChangedUtc] datetimeoffset NOT NULL,
        [HoldReason] nvarchar(500) NULL,
        [HeldByUserId] uniqueidentifier NULL,
        [NoticeSentUtc] datetimeoffset NULL,
        [ReminderSentUtc] datetimeoffset NULL,
        [RowVersion] rowversion NULL,
        [CreatedUtc] datetimeoffset NOT NULL,
        [LastModifiedUtc] datetimeoffset NULL,
        CONSTRAINT [PK_TenantDeletions] PRIMARY KEY ([Id]),
        CONSTRAINT [FK_TenantDeletions_Tenants_PlatformTenantId] FOREIGN KEY ([PlatformTenantId]) REFERENCES [platform].[Tenants] ([Id]) ON DELETE NO ACTION,
        CONSTRAINT [FK_TenantDeletions_Users_HeldByUserId] FOREIGN KEY ([HeldByUserId]) REFERENCES [platform].[Users] ([Id]) ON DELETE NO ACTION
    );
END;

IF NOT EXISTS (
    SELECT * FROM [platform].[__EFMigrationsHistory]
    WHERE [MigrationId] = N'20261127063043_TenantDeletions'
)
BEGIN
    CREATE INDEX [IX_TenantDeletions_HeldByUserId] ON [platform].[TenantDeletions] ([HeldByUserId]);
END;

IF NOT EXISTS (
    SELECT * FROM [platform].[__EFMigrationsHistory]
    WHERE [MigrationId] = N'20261127063043_TenantDeletions'
)
BEGIN
    CREATE INDEX [IX_TenantDeletions_PlatformTenantId_Status] ON [platform].[TenantDeletions] ([PlatformTenantId], [Status]);
END;

IF NOT EXISTS (
    SELECT * FROM [platform].[__EFMigrationsHistory]
    WHERE [MigrationId] = N'20261127063043_TenantDeletions'
)
BEGIN
    CREATE INDEX [IX_TenantDeletions_Status_DueUtc] ON [platform].[TenantDeletions] ([Status], [DueUtc]);
END;

IF NOT EXISTS (
    SELECT * FROM [platform].[__EFMigrationsHistory]
    WHERE [MigrationId] = N'20261127063043_TenantDeletions'
)
BEGIN
    INSERT INTO [platform].[__EFMigrationsHistory] ([MigrationId], [ProductVersion])
    VALUES (N'20261127063043_TenantDeletions', N'10.0.15');
END;

COMMIT;
GO

BEGIN TRANSACTION;
IF NOT EXISTS (
    SELECT * FROM [platform].[__EFMigrationsHistory]
    WHERE [MigrationId] = N'20261127071439_TenantDeletionResults'
)
BEGIN
    ALTER TABLE [platform].[TenantDeletions] ADD [CleanedUtc] datetimeoffset NULL;
END;

IF NOT EXISTS (
    SELECT * FROM [platform].[__EFMigrationsHistory]
    WHERE [MigrationId] = N'20261127071439_TenantDeletionResults'
)
BEGIN
    ALTER TABLE [platform].[TenantDeletions] ADD [DeletedFiles] int NOT NULL DEFAULT 0;
END;

IF NOT EXISTS (
    SELECT * FROM [platform].[__EFMigrationsHistory]
    WHERE [MigrationId] = N'20261127071439_TenantDeletionResults'
)
BEGIN
    ALTER TABLE [platform].[TenantDeletions] ADD [DeletedRows] bigint NOT NULL DEFAULT CAST(0 AS bigint);
END;

IF NOT EXISTS (
    SELECT * FROM [platform].[__EFMigrationsHistory]
    WHERE [MigrationId] = N'20261127071439_TenantDeletionResults'
)
BEGIN
    ALTER TABLE [platform].[TenantDeletions] ADD [DeletedUtc] datetimeoffset NULL;
END;

IF NOT EXISTS (
    SELECT * FROM [platform].[__EFMigrationsHistory]
    WHERE [MigrationId] = N'20261127071439_TenantDeletionResults'
)
BEGIN
    INSERT INTO [platform].[__EFMigrationsHistory] ([MigrationId], [ProductVersion])
    VALUES (N'20261127071439_TenantDeletionResults', N'10.0.15');
END;

COMMIT;
GO

BEGIN TRANSACTION;
IF NOT EXISTS (
    SELECT * FROM [platform].[__EFMigrationsHistory]
    WHERE [MigrationId] = N'20261127075151_TenantDataDeleted'
)
BEGIN
    ALTER TABLE [platform].[Tenants] ADD [DataDeletedUtc] datetimeoffset NULL;
END;

IF NOT EXISTS (
    SELECT * FROM [platform].[__EFMigrationsHistory]
    WHERE [MigrationId] = N'20261127075151_TenantDataDeleted'
)
BEGIN
    INSERT INTO [platform].[__EFMigrationsHistory] ([MigrationId], [ProductVersion])
    VALUES (N'20261127075151_TenantDataDeleted', N'10.0.15');
END;

COMMIT;
GO

BEGIN TRANSACTION;
IF NOT EXISTS (
    SELECT * FROM [platform].[__EFMigrationsHistory]
    WHERE [MigrationId] = N'20261127161106_TrialInvoices'
)
BEGIN
    ALTER TABLE [platform].[Subscriptions] ADD [PaidAheadUtc] datetimeoffset NULL;
END;

IF NOT EXISTS (
    SELECT * FROM [platform].[__EFMigrationsHistory]
    WHERE [MigrationId] = N'20261127161106_TrialInvoices'
)
BEGIN
    ALTER TABLE [platform].[Subscriptions] ADD [PaymentDueUtc] datetimeoffset NULL;
END;

IF NOT EXISTS (
    SELECT * FROM [platform].[__EFMigrationsHistory]
    WHERE [MigrationId] = N'20261127161106_TrialInvoices'
)
BEGIN
    ALTER TABLE [platform].[Subscriptions] ADD [TrialReminderUtc] datetimeoffset NULL;
END;

IF NOT EXISTS (
    SELECT * FROM [platform].[__EFMigrationsHistory]
    WHERE [MigrationId] = N'20261127161106_TrialInvoices'
)
BEGIN

    EXEC(N'UPDATE s SET s.PaymentDueUtc = i.DueUtc
    FROM platform.Subscriptions s
    JOIN platform.Invoices i ON i.PlatformSubscriptionId = s.Id AND i.Kind = 1 AND i.Status = 1
        AND (i.SourceKey LIKE ''%:trial_expired:%'' OR i.SourceKey LIKE ''%:trial_ended:%'')
    WHERE s.Status = 1 AND s.PaymentDueUtc IS NULL;');
END;

IF NOT EXISTS (
    SELECT * FROM [platform].[__EFMigrationsHistory]
    WHERE [MigrationId] = N'20261127161106_TrialInvoices'
)
BEGIN
    INSERT INTO [platform].[__EFMigrationsHistory] ([MigrationId], [ProductVersion])
    VALUES (N'20261127161106_TrialInvoices', N'10.0.15');
END;

COMMIT;
GO

BEGIN TRANSACTION;
IF NOT EXISTS (
    SELECT * FROM [platform].[__EFMigrationsHistory]
    WHERE [MigrationId] = N'20261203105332_LegalWorkspace'
)
BEGIN
    ALTER TABLE [platform].[TenantRegistrations] ADD [ConsentUserAgent] nvarchar(400) NULL;
END;

IF NOT EXISTS (
    SELECT * FROM [platform].[__EFMigrationsHistory]
    WHERE [MigrationId] = N'20261203105332_LegalWorkspace'
)
BEGIN
    CREATE TABLE [platform].[EmailReviews] (
        [Id] uniqueidentifier NOT NULL,
        [App] varchar(20) NOT NULL,
        [EmailKey] varchar(150) NOT NULL,
        [Fingerprint] char(64) NOT NULL,
        [Note] nvarchar(500) NULL,
        [ReviewedByUserId] uniqueidentifier NOT NULL,
        [CreatedUtc] datetimeoffset NOT NULL,
        [LastModifiedUtc] datetimeoffset NULL,
        CONSTRAINT [PK_EmailReviews] PRIMARY KEY ([Id]),
        CONSTRAINT [FK_EmailReviews_Users_ReviewedByUserId] FOREIGN KEY ([ReviewedByUserId]) REFERENCES [platform].[Users] ([Id]) ON DELETE NO ACTION
    );
END;

IF NOT EXISTS (
    SELECT * FROM [platform].[__EFMigrationsHistory]
    WHERE [MigrationId] = N'20261203105332_LegalWorkspace'
)
BEGIN
    CREATE INDEX [IX_EmailReviews_App_EmailKey_CreatedUtc] ON [platform].[EmailReviews] ([App], [EmailKey], [CreatedUtc]);
END;

IF NOT EXISTS (
    SELECT * FROM [platform].[__EFMigrationsHistory]
    WHERE [MigrationId] = N'20261203105332_LegalWorkspace'
)
BEGIN
    CREATE INDEX [IX_EmailReviews_ReviewedByUserId] ON [platform].[EmailReviews] ([ReviewedByUserId]);
END;

IF NOT EXISTS (
    SELECT * FROM [platform].[__EFMigrationsHistory]
    WHERE [MigrationId] = N'20261203105332_LegalWorkspace'
)
BEGIN
    INSERT INTO [platform].[__EFMigrationsHistory] ([MigrationId], [ProductVersion])
    VALUES (N'20261203105332_LegalWorkspace', N'10.0.15');
END;

COMMIT;
GO

BEGIN TRANSACTION;
IF NOT EXISTS (
    SELECT * FROM [platform].[__EFMigrationsHistory]
    WHERE [MigrationId] = N'20261203112353_ComplianceRecords'
)
BEGIN
    CREATE TABLE [platform].[ComplianceEntries] (
        [Id] uniqueidentifier NOT NULL,
        [Record] int NOT NULL,
        [RecordId] uniqueidentifier NOT NULL,
        [Kind] int NOT NULL,
        [Text] nvarchar(4000) NOT NULL,
        [CreatedByUserId] uniqueidentifier NOT NULL,
        [FileName] nvarchar(200) NULL,
        [FileContentType] varchar(40) NULL,
        [FileContent] varbinary(max) NULL,
        [CreatedUtc] datetimeoffset NOT NULL,
        [LastModifiedUtc] datetimeoffset NULL,
        CONSTRAINT [PK_ComplianceEntries] PRIMARY KEY ([Id]),
        CONSTRAINT [FK_ComplianceEntries_Users_CreatedByUserId] FOREIGN KEY ([CreatedByUserId]) REFERENCES [platform].[Users] ([Id]) ON DELETE NO ACTION
    );
END;

IF NOT EXISTS (
    SELECT * FROM [platform].[__EFMigrationsHistory]
    WHERE [MigrationId] = N'20261203112353_ComplianceRecords'
)
BEGIN
    CREATE TABLE [platform].[ComplianceSettings] (
        [Id] uniqueidentifier NOT NULL,
        [Key] varchar(20) NOT NULL,
        [ProviderNoticeDays] int NOT NULL,
        [DataRequestDays] int NOT NULL,
        [IncidentCompanyHours] int NOT NULL,
        [IncidentAuthorityDays] int NOT NULL,
        [CreatedUtc] datetimeoffset NOT NULL,
        [LastModifiedUtc] datetimeoffset NULL,
        CONSTRAINT [PK_ComplianceSettings] PRIMARY KEY ([Id])
    );
END;

IF NOT EXISTS (
    SELECT * FROM [platform].[__EFMigrationsHistory]
    WHERE [MigrationId] = N'20261203112353_ComplianceRecords'
)
BEGIN
    CREATE TABLE [platform].[DataRequests] (
        [Id] uniqueidentifier NOT NULL,
        [ReceivedOn] date NOT NULL,
        [RequesterName] nvarchar(120) NOT NULL,
        [RequesterContact] nvarchar(400) NULL,
        [Channel] int NOT NULL,
        [Kind] int NOT NULL,
        [PlatformTenantId] uniqueidentifier NULL,
        [Details] nvarchar(4000) NOT NULL,
        [DueOn] date NOT NULL,
        [Status] int NOT NULL,
        [CreatedByUserId] uniqueidentifier NOT NULL,
        [CreatedUtc] datetimeoffset NOT NULL,
        [LastModifiedUtc] datetimeoffset NULL,
        CONSTRAINT [PK_DataRequests] PRIMARY KEY ([Id]),
        CONSTRAINT [FK_DataRequests_Tenants_PlatformTenantId] FOREIGN KEY ([PlatformTenantId]) REFERENCES [platform].[Tenants] ([Id]) ON DELETE NO ACTION,
        CONSTRAINT [FK_DataRequests_Users_CreatedByUserId] FOREIGN KEY ([CreatedByUserId]) REFERENCES [platform].[Users] ([Id]) ON DELETE NO ACTION
    );
END;

IF NOT EXISTS (
    SELECT * FROM [platform].[__EFMigrationsHistory]
    WHERE [MigrationId] = N'20261203112353_ComplianceRecords'
)
BEGIN
    CREATE TABLE [platform].[Incidents] (
        [Id] uniqueidentifier NOT NULL,
        [FoundUtc] datetimeoffset NOT NULL,
        [Title] nvarchar(120) NOT NULL,
        [WhatHappened] nvarchar(4000) NOT NULL,
        [DataAffected] nvarchar(4000) NULL,
        [CompanyHours] int NOT NULL,
        [AuthorityDays] int NOT NULL,
        [ClosedUtc] datetimeoffset NULL,
        [CreatedByUserId] uniqueidentifier NOT NULL,
        [CreatedUtc] datetimeoffset NOT NULL,
        [LastModifiedUtc] datetimeoffset NULL,
        CONSTRAINT [PK_Incidents] PRIMARY KEY ([Id]),
        CONSTRAINT [FK_Incidents_Users_CreatedByUserId] FOREIGN KEY ([CreatedByUserId]) REFERENCES [platform].[Users] ([Id]) ON DELETE NO ACTION
    );
END;

IF NOT EXISTS (
    SELECT * FROM [platform].[__EFMigrationsHistory]
    WHERE [MigrationId] = N'20261203112353_ComplianceRecords'
)
BEGIN
    CREATE TABLE [platform].[ServiceProviders] (
        [Id] uniqueidentifier NOT NULL,
        [Name] nvarchar(120) NOT NULL,
        [Purpose] nvarchar(400) NOT NULL,
        [DataReceived] nvarchar(400) NULL,
        [Country] char(2) NOT NULL,
        [Account] int NOT NULL,
        [ContractLink] nvarchar(500) NULL,
        [ProcessesCompanyData] bit NOT NULL,
        [StartsOn] date NOT NULL,
        [EndsOn] date NULL,
        [NoticeSentUtc] datetimeoffset NULL,
        [CreatedByUserId] uniqueidentifier NOT NULL,
        [CreatedUtc] datetimeoffset NOT NULL,
        [LastModifiedUtc] datetimeoffset NULL,
        CONSTRAINT [PK_ServiceProviders] PRIMARY KEY ([Id]),
        CONSTRAINT [FK_ServiceProviders_Users_CreatedByUserId] FOREIGN KEY ([CreatedByUserId]) REFERENCES [platform].[Users] ([Id]) ON DELETE NO ACTION
    );
END;

IF NOT EXISTS (
    SELECT * FROM [platform].[__EFMigrationsHistory]
    WHERE [MigrationId] = N'20261203112353_ComplianceRecords'
)
BEGIN
    CREATE TABLE [platform].[IncidentCompanies] (
        [Id] uniqueidentifier NOT NULL,
        [PlatformIncidentId] uniqueidentifier NOT NULL,
        [PlatformTenantId] uniqueidentifier NOT NULL,
        [NotifiedUtc] datetimeoffset NULL,
        [NoticeText] nvarchar(4000) NULL,
        [CreatedUtc] datetimeoffset NOT NULL,
        [LastModifiedUtc] datetimeoffset NULL,
        CONSTRAINT [PK_IncidentCompanies] PRIMARY KEY ([Id]),
        CONSTRAINT [FK_IncidentCompanies_Incidents_PlatformIncidentId] FOREIGN KEY ([PlatformIncidentId]) REFERENCES [platform].[Incidents] ([Id]) ON DELETE NO ACTION,
        CONSTRAINT [FK_IncidentCompanies_Tenants_PlatformTenantId] FOREIGN KEY ([PlatformTenantId]) REFERENCES [platform].[Tenants] ([Id]) ON DELETE NO ACTION
    );
END;

IF NOT EXISTS (
    SELECT * FROM [platform].[__EFMigrationsHistory]
    WHERE [MigrationId] = N'20261203112353_ComplianceRecords'
)
BEGIN
    CREATE TABLE [platform].[ProviderObjections] (
        [Id] uniqueidentifier NOT NULL,
        [PlatformServiceProviderId] uniqueidentifier NOT NULL,
        [PlatformTenantId] uniqueidentifier NOT NULL,
        [Note] nvarchar(4000) NOT NULL,
        [RecordedByUserId] uniqueidentifier NOT NULL,
        [CreatedUtc] datetimeoffset NOT NULL,
        [LastModifiedUtc] datetimeoffset NULL,
        CONSTRAINT [PK_ProviderObjections] PRIMARY KEY ([Id]),
        CONSTRAINT [FK_ProviderObjections_ServiceProviders_PlatformServiceProviderId] FOREIGN KEY ([PlatformServiceProviderId]) REFERENCES [platform].[ServiceProviders] ([Id]) ON DELETE NO ACTION,
        CONSTRAINT [FK_ProviderObjections_Tenants_PlatformTenantId] FOREIGN KEY ([PlatformTenantId]) REFERENCES [platform].[Tenants] ([Id]) ON DELETE NO ACTION,
        CONSTRAINT [FK_ProviderObjections_Users_RecordedByUserId] FOREIGN KEY ([RecordedByUserId]) REFERENCES [platform].[Users] ([Id]) ON DELETE NO ACTION
    );
END;

IF NOT EXISTS (
    SELECT * FROM [platform].[__EFMigrationsHistory]
    WHERE [MigrationId] = N'20261203112353_ComplianceRecords'
)
BEGIN
    CREATE INDEX [IX_ComplianceEntries_CreatedByUserId] ON [platform].[ComplianceEntries] ([CreatedByUserId]);
END;

IF NOT EXISTS (
    SELECT * FROM [platform].[__EFMigrationsHistory]
    WHERE [MigrationId] = N'20261203112353_ComplianceRecords'
)
BEGIN
    CREATE INDEX [IX_ComplianceEntries_Record_RecordId_CreatedUtc] ON [platform].[ComplianceEntries] ([Record], [RecordId], [CreatedUtc]);
END;

IF NOT EXISTS (
    SELECT * FROM [platform].[__EFMigrationsHistory]
    WHERE [MigrationId] = N'20261203112353_ComplianceRecords'
)
BEGIN
    CREATE UNIQUE INDEX [IX_ComplianceSettings_Key] ON [platform].[ComplianceSettings] ([Key]);
END;

IF NOT EXISTS (
    SELECT * FROM [platform].[__EFMigrationsHistory]
    WHERE [MigrationId] = N'20261203112353_ComplianceRecords'
)
BEGIN
    CREATE INDEX [IX_DataRequests_CreatedByUserId] ON [platform].[DataRequests] ([CreatedByUserId]);
END;

IF NOT EXISTS (
    SELECT * FROM [platform].[__EFMigrationsHistory]
    WHERE [MigrationId] = N'20261203112353_ComplianceRecords'
)
BEGIN
    CREATE INDEX [IX_DataRequests_PlatformTenantId] ON [platform].[DataRequests] ([PlatformTenantId]);
END;

IF NOT EXISTS (
    SELECT * FROM [platform].[__EFMigrationsHistory]
    WHERE [MigrationId] = N'20261203112353_ComplianceRecords'
)
BEGIN
    CREATE INDEX [IX_DataRequests_Status_DueOn] ON [platform].[DataRequests] ([Status], [DueOn]);
END;

IF NOT EXISTS (
    SELECT * FROM [platform].[__EFMigrationsHistory]
    WHERE [MigrationId] = N'20261203112353_ComplianceRecords'
)
BEGIN
    CREATE UNIQUE INDEX [IX_IncidentCompanies_PlatformIncidentId_PlatformTenantId] ON [platform].[IncidentCompanies] ([PlatformIncidentId], [PlatformTenantId]);
END;

IF NOT EXISTS (
    SELECT * FROM [platform].[__EFMigrationsHistory]
    WHERE [MigrationId] = N'20261203112353_ComplianceRecords'
)
BEGIN
    CREATE INDEX [IX_IncidentCompanies_PlatformTenantId] ON [platform].[IncidentCompanies] ([PlatformTenantId]);
END;

IF NOT EXISTS (
    SELECT * FROM [platform].[__EFMigrationsHistory]
    WHERE [MigrationId] = N'20261203112353_ComplianceRecords'
)
BEGIN
    CREATE INDEX [IX_Incidents_CreatedByUserId] ON [platform].[Incidents] ([CreatedByUserId]);
END;

IF NOT EXISTS (
    SELECT * FROM [platform].[__EFMigrationsHistory]
    WHERE [MigrationId] = N'20261203112353_ComplianceRecords'
)
BEGIN
    CREATE INDEX [IX_Incidents_FoundUtc] ON [platform].[Incidents] ([FoundUtc]);
END;

IF NOT EXISTS (
    SELECT * FROM [platform].[__EFMigrationsHistory]
    WHERE [MigrationId] = N'20261203112353_ComplianceRecords'
)
BEGIN
    CREATE INDEX [IX_ProviderObjections_PlatformServiceProviderId] ON [platform].[ProviderObjections] ([PlatformServiceProviderId]);
END;

IF NOT EXISTS (
    SELECT * FROM [platform].[__EFMigrationsHistory]
    WHERE [MigrationId] = N'20261203112353_ComplianceRecords'
)
BEGIN
    CREATE INDEX [IX_ProviderObjections_PlatformTenantId] ON [platform].[ProviderObjections] ([PlatformTenantId]);
END;

IF NOT EXISTS (
    SELECT * FROM [platform].[__EFMigrationsHistory]
    WHERE [MigrationId] = N'20261203112353_ComplianceRecords'
)
BEGIN
    CREATE INDEX [IX_ProviderObjections_RecordedByUserId] ON [platform].[ProviderObjections] ([RecordedByUserId]);
END;

IF NOT EXISTS (
    SELECT * FROM [platform].[__EFMigrationsHistory]
    WHERE [MigrationId] = N'20261203112353_ComplianceRecords'
)
BEGIN
    CREATE INDEX [IX_ServiceProviders_CreatedByUserId] ON [platform].[ServiceProviders] ([CreatedByUserId]);
END;

IF NOT EXISTS (
    SELECT * FROM [platform].[__EFMigrationsHistory]
    WHERE [MigrationId] = N'20261203112353_ComplianceRecords'
)
BEGIN
    CREATE INDEX [IX_ServiceProviders_StartsOn] ON [platform].[ServiceProviders] ([StartsOn]);
END;

IF NOT EXISTS (
    SELECT * FROM [platform].[__EFMigrationsHistory]
    WHERE [MigrationId] = N'20261203112353_ComplianceRecords'
)
BEGIN
    INSERT INTO [platform].[__EFMigrationsHistory] ([MigrationId], [ProductVersion])
    VALUES (N'20261203112353_ComplianceRecords', N'10.0.15');
END;

IF NOT EXISTS (
    SELECT * FROM [platform].[__EFMigrationsHistory]
    WHERE [MigrationId] = N'20261209173533_UsageCounts'
)
BEGIN
    CREATE TABLE [platform].[TenantUsageCounts] (
        [Id] uniqueidentifier NOT NULL,
        [PlatformTenantId] uniqueidentifier NOT NULL,
        [Day] date NOT NULL,
        [Staff] int NOT NULL,
        [Invited] int NOT NULL,
        [ActiveStaff30] int NOT NULL,
        [Agents] int NOT NULL,
        [Customers] int NULL,
        [PortalCustomers] int NULL,
        [NewCustomers] int NULL,
        [Shipments] int NOT NULL,
        [ReportedUtc] datetimeoffset NOT NULL,
        [RowVersion] rowversion NULL,
        [CreatedUtc] datetimeoffset NOT NULL,
        [LastModifiedUtc] datetimeoffset NULL,
        CONSTRAINT [PK_TenantUsageCounts] PRIMARY KEY ([Id]),
        CONSTRAINT [FK_TenantUsageCounts_Tenants_PlatformTenantId] FOREIGN KEY ([PlatformTenantId]) REFERENCES [platform].[Tenants] ([Id]) ON DELETE NO ACTION
    );
END;

IF NOT EXISTS (
    SELECT * FROM [platform].[__EFMigrationsHistory]
    WHERE [MigrationId] = N'20261209173533_UsageCounts'
)
BEGIN
    CREATE TABLE [platform].[UsageSettings] (
        [Id] uniqueidentifier NOT NULL,
        [Key] varchar(20) NOT NULL,
        [CountCustomers] bit NOT NULL,
        [CountCustomersSinceUtc] datetimeoffset NULL,
        [UpdatedByUserId] uniqueidentifier NULL,
        [RowVersion] rowversion NULL,
        [CreatedUtc] datetimeoffset NOT NULL,
        [LastModifiedUtc] datetimeoffset NULL,
        CONSTRAINT [PK_UsageSettings] PRIMARY KEY ([Id]),
        CONSTRAINT [FK_UsageSettings_Users_UpdatedByUserId] FOREIGN KEY ([UpdatedByUserId]) REFERENCES [platform].[Users] ([Id]) ON DELETE NO ACTION
    );
END;

IF NOT EXISTS (
    SELECT * FROM [platform].[__EFMigrationsHistory]
    WHERE [MigrationId] = N'20261209173533_UsageCounts'
)
BEGIN
    CREATE INDEX [IX_TenantUsageCounts_Day] ON [platform].[TenantUsageCounts] ([Day]);
END;

IF NOT EXISTS (
    SELECT * FROM [platform].[__EFMigrationsHistory]
    WHERE [MigrationId] = N'20261209173533_UsageCounts'
)
BEGIN
    CREATE UNIQUE INDEX [IX_TenantUsageCounts_OnePerDay] ON [platform].[TenantUsageCounts] ([PlatformTenantId], [Day]);
END;

IF NOT EXISTS (
    SELECT * FROM [platform].[__EFMigrationsHistory]
    WHERE [MigrationId] = N'20261209173533_UsageCounts'
)
BEGIN
    CREATE UNIQUE INDEX [IX_UsageSettings_Key] ON [platform].[UsageSettings] ([Key]);
END;

IF NOT EXISTS (
    SELECT * FROM [platform].[__EFMigrationsHistory]
    WHERE [MigrationId] = N'20261209173533_UsageCounts'
)
BEGIN
    CREATE INDEX [IX_UsageSettings_UpdatedByUserId] ON [platform].[UsageSettings] ([UpdatedByUserId]);
END;

IF NOT EXISTS (
    SELECT * FROM [platform].[__EFMigrationsHistory]
    WHERE [MigrationId] = N'20261209173533_UsageCounts'
)
BEGIN
    INSERT INTO [platform].[__EFMigrationsHistory] ([MigrationId], [ProductVersion])
    VALUES (N'20261209173533_UsageCounts', N'10.0.15');
END;

IF NOT EXISTS (
    SELECT * FROM [platform].[__EFMigrationsHistory]
    WHERE [MigrationId] = N'20261209193112_TrialEmails'
)
BEGIN
    ALTER TABLE [platform].[UsageSettings] ADD [EndingSoonDays] int NOT NULL DEFAULT 3;
END;

IF NOT EXISTS (
    SELECT * FROM [platform].[__EFMigrationsHistory]
    WHERE [MigrationId] = N'20261209193112_TrialEmails'
)
BEGIN
    ALTER TABLE [platform].[UsageSettings] ADD [EndingSoonOn] bit NOT NULL DEFAULT CAST(1 AS bit);
END;

IF NOT EXISTS (
    SELECT * FROM [platform].[__EFMigrationsHistory]
    WHERE [MigrationId] = N'20261209193112_TrialEmails'
)
BEGIN
    ALTER TABLE [platform].[UsageSettings] ADD [GoingColdDays] int NOT NULL DEFAULT 5;
END;

IF NOT EXISTS (
    SELECT * FROM [platform].[__EFMigrationsHistory]
    WHERE [MigrationId] = N'20261209193112_TrialEmails'
)
BEGIN
    ALTER TABLE [platform].[UsageSettings] ADD [GoingColdOn] bit NOT NULL DEFAULT CAST(1 AS bit);
END;

IF NOT EXISTS (
    SELECT * FROM [platform].[__EFMigrationsHistory]
    WHERE [MigrationId] = N'20261209193112_TrialEmails'
)
BEGIN
    ALTER TABLE [platform].[UsageSettings] ADD [SummaryHour] int NOT NULL DEFAULT 8;
END;

IF NOT EXISTS (
    SELECT * FROM [platform].[__EFMigrationsHistory]
    WHERE [MigrationId] = N'20261209193112_TrialEmails'
)
BEGIN
    ALTER TABLE [platform].[UsageSettings] ADD [SummaryTimeZone] varchar(64) NOT NULL DEFAULT 'America/New_York';
END;

IF NOT EXISTS (
    SELECT * FROM [platform].[__EFMigrationsHistory]
    WHERE [MigrationId] = N'20261209193112_TrialEmails'
)
BEGIN
    ALTER TABLE [platform].[UsageSettings] ADD [TakingOffCustomers] int NOT NULL DEFAULT 10;
END;

IF NOT EXISTS (
    SELECT * FROM [platform].[__EFMigrationsHistory]
    WHERE [MigrationId] = N'20261209193112_TrialEmails'
)
BEGIN
    ALTER TABLE [platform].[UsageSettings] ADD [TakingOffOn] bit NOT NULL DEFAULT CAST(1 AS bit);
END;

IF NOT EXISTS (
    SELECT * FROM [platform].[__EFMigrationsHistory]
    WHERE [MigrationId] = N'20261209193112_TrialEmails'
)
BEGIN
    ALTER TABLE [platform].[UsageSettings] ADD [WeeklySummaryOn] bit NOT NULL DEFAULT CAST(1 AS bit);
END;

IF NOT EXISTS (
    SELECT * FROM [platform].[__EFMigrationsHistory]
    WHERE [MigrationId] = N'20261209193112_TrialEmails'
)
BEGIN
    ALTER TABLE [platform].[UsageSettings] ADD [WeeklySummarySentFor] date NULL;
END;

IF NOT EXISTS (
    SELECT * FROM [platform].[__EFMigrationsHistory]
    WHERE [MigrationId] = N'20261209193112_TrialEmails'
)
BEGIN
    ALTER TABLE [platform].[TenantUsageCounts] ADD [LastStaffSignInUtc] datetimeoffset NULL;
END;

IF NOT EXISTS (
    SELECT * FROM [platform].[__EFMigrationsHistory]
    WHERE [MigrationId] = N'20261209193112_TrialEmails'
)
BEGIN
    CREATE TABLE [platform].[UsageAlertRecipients] (
        [Id] uniqueidentifier NOT NULL,
        [PlatformUserId] uniqueidentifier NOT NULL,
        [CreatedUtc] datetimeoffset NOT NULL,
        [LastModifiedUtc] datetimeoffset NULL,
        CONSTRAINT [PK_UsageAlertRecipients] PRIMARY KEY ([Id]),
        CONSTRAINT [FK_UsageAlertRecipients_Users_PlatformUserId] FOREIGN KEY ([PlatformUserId]) REFERENCES [platform].[Users] ([Id]) ON DELETE NO ACTION
    );
END;

IF NOT EXISTS (
    SELECT * FROM [platform].[__EFMigrationsHistory]
    WHERE [MigrationId] = N'20261209193112_TrialEmails'
)
BEGIN
    CREATE TABLE [platform].[UsageAlerts] (
        [Id] uniqueidentifier NOT NULL,
        [PlatformTenantId] uniqueidentifier NOT NULL,
        [Kind] varchar(20) NOT NULL,
        [AlertKey] varchar(60) NOT NULL,
        [Recipients] int NOT NULL,
        [CreatedUtc] datetimeoffset NOT NULL,
        [LastModifiedUtc] datetimeoffset NULL,
        CONSTRAINT [PK_UsageAlerts] PRIMARY KEY ([Id]),
        CONSTRAINT [FK_UsageAlerts_Tenants_PlatformTenantId] FOREIGN KEY ([PlatformTenantId]) REFERENCES [platform].[Tenants] ([Id]) ON DELETE NO ACTION
    );
END;

IF NOT EXISTS (
    SELECT * FROM [platform].[__EFMigrationsHistory]
    WHERE [MigrationId] = N'20261209193112_TrialEmails'
)
BEGIN
    CREATE UNIQUE INDEX [IX_UsageAlertRecipients_OnePerUser] ON [platform].[UsageAlertRecipients] ([PlatformUserId]);
END;

IF NOT EXISTS (
    SELECT * FROM [platform].[__EFMigrationsHistory]
    WHERE [MigrationId] = N'20261209193112_TrialEmails'
)
BEGIN
    CREATE INDEX [IX_UsageAlerts_CreatedUtc] ON [platform].[UsageAlerts] ([CreatedUtc]);
END;

IF NOT EXISTS (
    SELECT * FROM [platform].[__EFMigrationsHistory]
    WHERE [MigrationId] = N'20261209193112_TrialEmails'
)
BEGIN
    CREATE UNIQUE INDEX [IX_UsageAlerts_OncePerKey] ON [platform].[UsageAlerts] ([PlatformTenantId], [Kind], [AlertKey]);
END;

IF NOT EXISTS (
    SELECT * FROM [platform].[__EFMigrationsHistory]
    WHERE [MigrationId] = N'20261209193112_TrialEmails'
)
BEGIN
    INSERT INTO [platform].[__EFMigrationsHistory] ([MigrationId], [ProductVersion])
    VALUES (N'20261209193112_TrialEmails', N'10.0.15');
END;

IF NOT EXISTS (
    SELECT * FROM [platform].[__EFMigrationsHistory]
    WHERE [MigrationId] = N'20261211012932_SubscriptionModulesVersion'
)
BEGIN
    ALTER TABLE [platform].[Subscriptions] ADD [ModulesVersionId] uniqueidentifier NULL;
END;

IF NOT EXISTS (
    SELECT * FROM [platform].[__EFMigrationsHistory]
    WHERE [MigrationId] = N'20261211012932_SubscriptionModulesVersion'
)
BEGIN
    CREATE INDEX [IX_Subscriptions_ModulesVersionId] ON [platform].[Subscriptions] ([ModulesVersionId]);
END;

IF NOT EXISTS (
    SELECT * FROM [platform].[__EFMigrationsHistory]
    WHERE [MigrationId] = N'20261211012932_SubscriptionModulesVersion'
)
BEGIN
    ALTER TABLE [platform].[Subscriptions] ADD CONSTRAINT [FK_Subscriptions_PlanVersions_ModulesVersionId] FOREIGN KEY ([ModulesVersionId]) REFERENCES [platform].[PlanVersions] ([Id]) ON DELETE NO ACTION;
END;

IF NOT EXISTS (
    SELECT * FROM [platform].[__EFMigrationsHistory]
    WHERE [MigrationId] = N'20261211012932_SubscriptionModulesVersion'
)
BEGIN
    INSERT INTO [platform].[__EFMigrationsHistory] ([MigrationId], [ProductVersion])
    VALUES (N'20261211012932_SubscriptionModulesVersion', N'10.0.16');
END;

COMMIT;
GO

-- =========================================================
-- 3. OPERATIONS PLANE (schema [ops])
-- Generated from the EF migrations of
-- Vixly.Operations.Infrastructure: OperationsFoundation, StaffSignIn, TenantSite, ContactPhones, StaffAndRoles, TenantSettings, ShippingServices, Customers, CustomersSelfService, TrackingCore, Receiving, ReceivingStations, CustomerShipments, InspectionAndHolds, HoldAnswersAndUnclaimed, ChargesEngine, ZonesAndPriceVersions, RoutesAndModes, OriginIntake, ShippingLabels, UndeclaredParcels, Tickets, ShipmentsDesk, InsuranceModule, FrontDeskCounter, InsuranceProducts, CounterSignature, SuppliesCatalogue, SuppliesStock, SuppliesAtCounter, InvoicesAndCreditNotes, CashierAndPayments, BundlesAndRepackBoxes, CreditAccounts, Dispatches, DispatchPapers, OperationalEvents, DestinationReceiving, PickupCounter, HomeDelivery, FreightCollect, BundleListsAndPricing, SignInPlaces, PartnerAgents, CustomersMailbox, CardPayments, CustomerScreens, Payables, TextMessages, CompanyApi, Reporting, DeviceBlocks, RequireMfa, QuickSignIn, DriverApps, HandheldsAndPrintHelper, CustomerHomeAddress, SplitCardPayments, IdleSettings, PortalPayments, CustomerWelcomeTour, TrackingAndDocumentLogo, BranchesAsCountries, CustomerLookup, SupportAgents, TicketDesk, WebsiteThemes, ShipmentCap, LandingMarketing, CustomerBans, ShippingLabelCodes, ParcelItems, CustomerReviews, HubBundles, CompanyShipments, EmployeeDiscounts, Claims, ClaimsOnPortal, InsuranceDeclarations, CreditAccountPayments, AccountCardPayments, CreditContracts, CreditInterest, SiteContact, CountryContactPhonesOnly, SiteContactHours, CustomerTerms, CustomerTermsEmails, CompanyDataExport, DataDeletions, DoorPickupAreas, DoorPickupRequests, DoorPickupRoutes, DoorPickupPolicy, ReminderDays, CompanyMail, DataRequests, Retention, StaffDocuments, VersionedTerms, AddressPoints, DriverNearby, PushTokens
-- =========================================================
IF OBJECT_ID(N'[ops].[__EFMigrationsHistory]') IS NULL
BEGIN
    IF SCHEMA_ID(N'ops') IS NULL EXEC(N'CREATE SCHEMA [ops];');
    CREATE TABLE [ops].[__EFMigrationsHistory] (
        [MigrationId] nvarchar(150) NOT NULL,
        [ProductVersion] nvarchar(32) NOT NULL,
        CONSTRAINT [PK___EFMigrationsHistory] PRIMARY KEY ([MigrationId])
    );
END;
GO

BEGIN TRANSACTION;
IF NOT EXISTS (
    SELECT * FROM [ops].[__EFMigrationsHistory]
    WHERE [MigrationId] = N'20261018024152_OperationsFoundation'
)
BEGIN
    IF SCHEMA_ID(N'ops') IS NULL EXEC(N'CREATE SCHEMA [ops];');
END;

IF NOT EXISTS (
    SELECT * FROM [ops].[__EFMigrationsHistory]
    WHERE [MigrationId] = N'20261018024152_OperationsFoundation'
)
BEGIN
    CREATE TABLE [ops].[DataProtectionKeys] (
        [Id] int NOT NULL IDENTITY,
        [FriendlyName] nvarchar(max) NULL,
        [Xml] nvarchar(max) NULL,
        CONSTRAINT [PK_DataProtectionKeys] PRIMARY KEY ([Id])
    );
END;

IF NOT EXISTS (
    SELECT * FROM [ops].[__EFMigrationsHistory]
    WHERE [MigrationId] = N'20261018024152_OperationsFoundation'
)
BEGIN
    CREATE TABLE [ops].[JobRuns] (
        [Id] uniqueidentifier NOT NULL,
        [Job] varchar(100) NOT NULL,
        [FinishedUtc] datetimeoffset NULL,
        [Handled] int NOT NULL,
        [Failed] int NOT NULL,
        [ErrorCode] varchar(100) NULL,
        [CreatedUtc] datetimeoffset NOT NULL,
        [LastModifiedUtc] datetimeoffset NULL,
        CONSTRAINT [PK_JobRuns] PRIMARY KEY ([Id])
    );
END;

IF NOT EXISTS (
    SELECT * FROM [ops].[__EFMigrationsHistory]
    WHERE [MigrationId] = N'20261018024152_OperationsFoundation'
)
BEGIN
    CREATE TABLE [ops].[OutboxMessages] (
        [Id] uniqueidentifier NOT NULL,
        [Type] varchar(100) NOT NULL,
        [TenantId] uniqueidentifier NULL,
        [StreamId] uniqueidentifier NOT NULL,
        [Payload] nvarchar(max) NOT NULL,
        [ProcessedUtc] datetimeoffset NULL,
        [Attempts] int NOT NULL,
        [NextAttemptUtc] datetimeoffset NULL,
        [LastErrorCode] varchar(100) NULL,
        [LeasedUntilUtc] datetimeoffset NULL,
        [CreatedUtc] datetimeoffset NOT NULL,
        [LastModifiedUtc] datetimeoffset NULL,
        CONSTRAINT [PK_OutboxMessages] PRIMARY KEY ([Id])
    );
END;

IF NOT EXISTS (
    SELECT * FROM [ops].[__EFMigrationsHistory]
    WHERE [MigrationId] = N'20261018024152_OperationsFoundation'
)
BEGIN
    CREATE TABLE [ops].[PlatformFeedPositions] (
        [Id] uniqueidentifier NOT NULL,
        [Feed] varchar(50) NOT NULL,
        [Position] bigint NOT NULL,
        [RowVersion] rowversion NULL,
        [CreatedUtc] datetimeoffset NOT NULL,
        [LastModifiedUtc] datetimeoffset NULL,
        CONSTRAINT [PK_PlatformFeedPositions] PRIMARY KEY ([Id])
    );
END;

IF NOT EXISTS (
    SELECT * FROM [ops].[__EFMigrationsHistory]
    WHERE [MigrationId] = N'20261018024152_OperationsFoundation'
)
BEGIN
    CREATE INDEX [IX_JobRuns_Job_CreatedUtc] ON [ops].[JobRuns] ([Job], [CreatedUtc]);
END;

IF NOT EXISTS (
    SELECT * FROM [ops].[__EFMigrationsHistory]
    WHERE [MigrationId] = N'20261018024152_OperationsFoundation'
)
BEGIN
    EXEC(N'CREATE INDEX [IX_OutboxMessages_NextAttemptUtc_CreatedUtc] ON [ops].[OutboxMessages] ([NextAttemptUtc], [CreatedUtc]) WHERE [ProcessedUtc] IS NULL');
END;

IF NOT EXISTS (
    SELECT * FROM [ops].[__EFMigrationsHistory]
    WHERE [MigrationId] = N'20261018024152_OperationsFoundation'
)
BEGIN
    EXEC(N'CREATE INDEX [IX_OutboxMessages_StreamId_CreatedUtc] ON [ops].[OutboxMessages] ([StreamId], [CreatedUtc]) WHERE [ProcessedUtc] IS NULL');
END;

IF NOT EXISTS (
    SELECT * FROM [ops].[__EFMigrationsHistory]
    WHERE [MigrationId] = N'20261018024152_OperationsFoundation'
)
BEGIN
    CREATE UNIQUE INDEX [IX_PlatformFeedPositions_Feed] ON [ops].[PlatformFeedPositions] ([Feed]);
END;

IF NOT EXISTS (
    SELECT * FROM [ops].[__EFMigrationsHistory]
    WHERE [MigrationId] = N'20261018024152_OperationsFoundation'
)
BEGIN
    INSERT INTO [ops].[__EFMigrationsHistory] ([MigrationId], [ProductVersion])
    VALUES (N'20261018024152_OperationsFoundation', N'10.0.15');
END;

COMMIT;
GO

BEGIN TRANSACTION;
IF NOT EXISTS (
    SELECT * FROM [ops].[__EFMigrationsHistory]
    WHERE [MigrationId] = N'20261018035749_StaffSignIn'
)
BEGIN
    CREATE TABLE [ops].[AuditEntries] (
        [Id] uniqueidentifier NOT NULL,
        [ActorUserId] uniqueidentifier NULL,
        [ActionCode] varchar(100) NOT NULL,
        [PermissionCode] varchar(100) NULL,
        [TargetType] varchar(100) NOT NULL,
        [TargetId] uniqueidentifier NULL,
        [ArgumentsJson] nvarchar(max) NULL,
        [BeforeJson] nvarchar(max) NULL,
        [AfterJson] nvarchar(max) NULL,
        [Reason] nvarchar(500) NULL,
        [IpAddress] varchar(45) NULL,
        [UserAgent] nvarchar(512) NULL,
        [CorrelationId] varchar(64) NULL,
        [CreatedUtc] datetimeoffset NOT NULL,
        [LastModifiedUtc] datetimeoffset NULL,
        [TenantId] uniqueidentifier NOT NULL,
        CONSTRAINT [PK_AuditEntries] PRIMARY KEY ([Id])
    );
END;

IF NOT EXISTS (
    SELECT * FROM [ops].[__EFMigrationsHistory]
    WHERE [MigrationId] = N'20261018035749_StaffSignIn'
)
BEGIN
    CREATE TABLE [ops].[TenantBrands] (
        [Id] uniqueidentifier NOT NULL,
        [DisplayName] nvarchar(150) NOT NULL,
        [RowVersion] rowversion NULL,
        [CreatedUtc] datetimeoffset NOT NULL,
        [LastModifiedUtc] datetimeoffset NULL,
        [TenantId] uniqueidentifier NOT NULL,
        CONSTRAINT [PK_TenantBrands] PRIMARY KEY ([Id])
    );
END;

IF NOT EXISTS (
    SELECT * FROM [ops].[__EFMigrationsHistory]
    WHERE [MigrationId] = N'20261018035749_StaffSignIn'
)
BEGIN
    CREATE TABLE [ops].[Users] (
        [Id] uniqueidentifier NOT NULL,
        [FullName] nvarchar(200) NOT NULL,
        [Email] nvarchar(254) NOT NULL,
        [PreferredLanguage] nvarchar(8) NOT NULL,
        [IsOwner] bit NOT NULL,
        [RowVersion] rowversion NULL,
        [CreatedUtc] datetimeoffset NOT NULL,
        [LastModifiedUtc] datetimeoffset NULL,
        [TenantId] uniqueidentifier NOT NULL,
        CONSTRAINT [PK_Users] PRIMARY KEY ([Id])
    );
END;

IF NOT EXISTS (
    SELECT * FROM [ops].[__EFMigrationsHistory]
    WHERE [MigrationId] = N'20261018035749_StaffSignIn'
)
BEGIN
    CREATE TABLE [ops].[AccountTokens] (
        [Id] uniqueidentifier NOT NULL,
        [UserId] uniqueidentifier NOT NULL,
        [Purpose] int NOT NULL,
        [TokenHash] char(64) NOT NULL,
        [ExpiresUtc] datetimeoffset NOT NULL,
        [UsedUtc] datetimeoffset NULL,
        [RevokedUtc] datetimeoffset NULL,
        [CreatedUtc] datetimeoffset NOT NULL,
        [LastModifiedUtc] datetimeoffset NULL,
        [TenantId] uniqueidentifier NOT NULL,
        CONSTRAINT [PK_AccountTokens] PRIMARY KEY ([Id]),
        CONSTRAINT [FK_AccountTokens_Users_UserId] FOREIGN KEY ([UserId]) REFERENCES [ops].[Users] ([Id]) ON DELETE NO ACTION
    );
END;

IF NOT EXISTS (
    SELECT * FROM [ops].[__EFMigrationsHistory]
    WHERE [MigrationId] = N'20261018035749_StaffSignIn'
)
BEGIN
    CREATE TABLE [ops].[SignInChallenges] (
        [Id] uniqueidentifier NOT NULL,
        [UserId] uniqueidentifier NOT NULL,
        [TokenHash] char(64) NOT NULL,
        [Stage] int NOT NULL,
        [ExpiresUtc] datetimeoffset NOT NULL,
        [FailedAttempts] int NOT NULL,
        [CompletedUtc] datetimeoffset NULL,
        [CreatedUtc] datetimeoffset NOT NULL,
        [LastModifiedUtc] datetimeoffset NULL,
        [TenantId] uniqueidentifier NOT NULL,
        CONSTRAINT [PK_SignInChallenges] PRIMARY KEY ([Id]),
        CONSTRAINT [FK_SignInChallenges_Users_UserId] FOREIGN KEY ([UserId]) REFERENCES [ops].[Users] ([Id]) ON DELETE NO ACTION
    );
END;

IF NOT EXISTS (
    SELECT * FROM [ops].[__EFMigrationsHistory]
    WHERE [MigrationId] = N'20261018035749_StaffSignIn'
)
BEGIN
    CREATE TABLE [ops].[UserAccounts] (
        [Id] uniqueidentifier NOT NULL,
        [UserId] uniqueidentifier NOT NULL,
        [Status] int NOT NULL,
        [PasswordHash] varchar(200) NULL,
        [FailedSignInCount] int NOT NULL,
        [SignInLockoutEndsUtc] datetimeoffset NULL,
        [LastSignInUtc] datetimeoffset NULL,
        [ActivatedUtc] datetimeoffset NULL,
        [CreatedUtc] datetimeoffset NOT NULL,
        [LastModifiedUtc] datetimeoffset NULL,
        [TenantId] uniqueidentifier NOT NULL,
        CONSTRAINT [PK_UserAccounts] PRIMARY KEY ([Id]),
        CONSTRAINT [FK_UserAccounts_Users_UserId] FOREIGN KEY ([UserId]) REFERENCES [ops].[Users] ([Id]) ON DELETE CASCADE
    );
END;

IF NOT EXISTS (
    SELECT * FROM [ops].[__EFMigrationsHistory]
    WHERE [MigrationId] = N'20261018035749_StaffSignIn'
)
BEGIN
    CREATE TABLE [ops].[UserAuthenticatorApps] (
        [Id] uniqueidentifier NOT NULL,
        [UserId] uniqueidentifier NOT NULL,
        [EncryptedSecret] varchar(1000) NOT NULL,
        [ConfirmedUtc] datetimeoffset NULL,
        [LastAcceptedTimeStep] bigint NOT NULL,
        [CreatedUtc] datetimeoffset NOT NULL,
        [LastModifiedUtc] datetimeoffset NULL,
        [TenantId] uniqueidentifier NOT NULL,
        CONSTRAINT [PK_UserAuthenticatorApps] PRIMARY KEY ([Id]),
        CONSTRAINT [FK_UserAuthenticatorApps_Users_UserId] FOREIGN KEY ([UserId]) REFERENCES [ops].[Users] ([Id]) ON DELETE CASCADE
    );
END;

IF NOT EXISTS (
    SELECT * FROM [ops].[__EFMigrationsHistory]
    WHERE [MigrationId] = N'20261018035749_StaffSignIn'
)
BEGIN
    CREATE TABLE [ops].[UserRecoveryCodes] (
        [Id] uniqueidentifier NOT NULL,
        [UserId] uniqueidentifier NOT NULL,
        [CodeHash] char(64) NOT NULL,
        [UsedUtc] datetimeoffset NULL,
        [CreatedUtc] datetimeoffset NOT NULL,
        [LastModifiedUtc] datetimeoffset NULL,
        [TenantId] uniqueidentifier NOT NULL,
        CONSTRAINT [PK_UserRecoveryCodes] PRIMARY KEY ([Id]),
        CONSTRAINT [FK_UserRecoveryCodes_Users_UserId] FOREIGN KEY ([UserId]) REFERENCES [ops].[Users] ([Id]) ON DELETE CASCADE
    );
END;

IF NOT EXISTS (
    SELECT * FROM [ops].[__EFMigrationsHistory]
    WHERE [MigrationId] = N'20261018035749_StaffSignIn'
)
BEGIN
    CREATE TABLE [ops].[UserSessions] (
        [Id] uniqueidentifier NOT NULL,
        [UserId] uniqueidentifier NOT NULL,
        [TokenHash] char(64) NOT NULL,
        [IpAddress] varchar(45) NULL,
        [UserAgent] nvarchar(512) NULL,
        [IsSetupSession] bit NOT NULL,
        [LastSeenUtc] datetimeoffset NOT NULL,
        [SecondFactorUtc] datetimeoffset NOT NULL,
        [ExpiresUtc] datetimeoffset NOT NULL,
        [EndedUtc] datetimeoffset NULL,
        [EndReason] int NULL,
        [CreatedUtc] datetimeoffset NOT NULL,
        [LastModifiedUtc] datetimeoffset NULL,
        [TenantId] uniqueidentifier NOT NULL,
        CONSTRAINT [PK_UserSessions] PRIMARY KEY ([Id]),
        CONSTRAINT [FK_UserSessions_Users_UserId] FOREIGN KEY ([UserId]) REFERENCES [ops].[Users] ([Id]) ON DELETE NO ACTION
    );
END;

IF NOT EXISTS (
    SELECT * FROM [ops].[__EFMigrationsHistory]
    WHERE [MigrationId] = N'20261018035749_StaffSignIn'
)
BEGIN
    CREATE INDEX [IX_AccountTokens_TenantId] ON [ops].[AccountTokens] ([TenantId]);
END;

IF NOT EXISTS (
    SELECT * FROM [ops].[__EFMigrationsHistory]
    WHERE [MigrationId] = N'20261018035749_StaffSignIn'
)
BEGIN
    CREATE UNIQUE INDEX [IX_AccountTokens_TokenHash] ON [ops].[AccountTokens] ([TokenHash]);
END;

IF NOT EXISTS (
    SELECT * FROM [ops].[__EFMigrationsHistory]
    WHERE [MigrationId] = N'20261018035749_StaffSignIn'
)
BEGIN
    CREATE INDEX [IX_AccountTokens_UserId_Purpose] ON [ops].[AccountTokens] ([UserId], [Purpose]);
END;

IF NOT EXISTS (
    SELECT * FROM [ops].[__EFMigrationsHistory]
    WHERE [MigrationId] = N'20261018035749_StaffSignIn'
)
BEGIN
    CREATE INDEX [IX_AuditEntries_TenantId] ON [ops].[AuditEntries] ([TenantId]);
END;

IF NOT EXISTS (
    SELECT * FROM [ops].[__EFMigrationsHistory]
    WHERE [MigrationId] = N'20261018035749_StaffSignIn'
)
BEGIN
    CREATE INDEX [IX_AuditEntries_TenantId_ActorUserId_CreatedUtc] ON [ops].[AuditEntries] ([TenantId], [ActorUserId], [CreatedUtc]);
END;

IF NOT EXISTS (
    SELECT * FROM [ops].[__EFMigrationsHistory]
    WHERE [MigrationId] = N'20261018035749_StaffSignIn'
)
BEGIN
    CREATE INDEX [IX_AuditEntries_TenantId_CreatedUtc] ON [ops].[AuditEntries] ([TenantId], [CreatedUtc]);
END;

IF NOT EXISTS (
    SELECT * FROM [ops].[__EFMigrationsHistory]
    WHERE [MigrationId] = N'20261018035749_StaffSignIn'
)
BEGIN
    CREATE INDEX [IX_AuditEntries_TenantId_TargetId_CreatedUtc] ON [ops].[AuditEntries] ([TenantId], [TargetId], [CreatedUtc]);
END;

IF NOT EXISTS (
    SELECT * FROM [ops].[__EFMigrationsHistory]
    WHERE [MigrationId] = N'20261018035749_StaffSignIn'
)
BEGIN
    CREATE INDEX [IX_SignInChallenges_ExpiresUtc] ON [ops].[SignInChallenges] ([ExpiresUtc]);
END;

IF NOT EXISTS (
    SELECT * FROM [ops].[__EFMigrationsHistory]
    WHERE [MigrationId] = N'20261018035749_StaffSignIn'
)
BEGIN
    CREATE INDEX [IX_SignInChallenges_TenantId] ON [ops].[SignInChallenges] ([TenantId]);
END;

IF NOT EXISTS (
    SELECT * FROM [ops].[__EFMigrationsHistory]
    WHERE [MigrationId] = N'20261018035749_StaffSignIn'
)
BEGIN
    CREATE UNIQUE INDEX [IX_SignInChallenges_TokenHash] ON [ops].[SignInChallenges] ([TokenHash]);
END;

IF NOT EXISTS (
    SELECT * FROM [ops].[__EFMigrationsHistory]
    WHERE [MigrationId] = N'20261018035749_StaffSignIn'
)
BEGIN
    CREATE INDEX [IX_SignInChallenges_UserId] ON [ops].[SignInChallenges] ([UserId]);
END;

IF NOT EXISTS (
    SELECT * FROM [ops].[__EFMigrationsHistory]
    WHERE [MigrationId] = N'20261018035749_StaffSignIn'
)
BEGIN
    CREATE UNIQUE INDEX [IX_TenantBrands_TenantId_One] ON [ops].[TenantBrands] ([TenantId]);
END;

IF NOT EXISTS (
    SELECT * FROM [ops].[__EFMigrationsHistory]
    WHERE [MigrationId] = N'20261018035749_StaffSignIn'
)
BEGIN
    CREATE INDEX [IX_UserAccounts_TenantId] ON [ops].[UserAccounts] ([TenantId]);
END;

IF NOT EXISTS (
    SELECT * FROM [ops].[__EFMigrationsHistory]
    WHERE [MigrationId] = N'20261018035749_StaffSignIn'
)
BEGIN
    CREATE UNIQUE INDEX [IX_UserAccounts_UserId] ON [ops].[UserAccounts] ([UserId]);
END;

IF NOT EXISTS (
    SELECT * FROM [ops].[__EFMigrationsHistory]
    WHERE [MigrationId] = N'20261018035749_StaffSignIn'
)
BEGIN
    CREATE INDEX [IX_UserAuthenticatorApps_TenantId] ON [ops].[UserAuthenticatorApps] ([TenantId]);
END;

IF NOT EXISTS (
    SELECT * FROM [ops].[__EFMigrationsHistory]
    WHERE [MigrationId] = N'20261018035749_StaffSignIn'
)
BEGIN
    CREATE UNIQUE INDEX [IX_UserAuthenticatorApps_UserId] ON [ops].[UserAuthenticatorApps] ([UserId]);
END;

IF NOT EXISTS (
    SELECT * FROM [ops].[__EFMigrationsHistory]
    WHERE [MigrationId] = N'20261018035749_StaffSignIn'
)
BEGIN
    CREATE INDEX [IX_UserRecoveryCodes_TenantId] ON [ops].[UserRecoveryCodes] ([TenantId]);
END;

IF NOT EXISTS (
    SELECT * FROM [ops].[__EFMigrationsHistory]
    WHERE [MigrationId] = N'20261018035749_StaffSignIn'
)
BEGIN
    CREATE INDEX [IX_UserRecoveryCodes_UserId] ON [ops].[UserRecoveryCodes] ([UserId]);
END;

IF NOT EXISTS (
    SELECT * FROM [ops].[__EFMigrationsHistory]
    WHERE [MigrationId] = N'20261018035749_StaffSignIn'
)
BEGIN
    CREATE UNIQUE INDEX [IX_Users_TenantId_Email] ON [ops].[Users] ([TenantId], [Email]);
END;

IF NOT EXISTS (
    SELECT * FROM [ops].[__EFMigrationsHistory]
    WHERE [MigrationId] = N'20261018035749_StaffSignIn'
)
BEGIN
    EXEC(N'CREATE UNIQUE INDEX [IX_Users_TenantId_Owner] ON [ops].[Users] ([TenantId]) WHERE [IsOwner] = 1');
END;

IF NOT EXISTS (
    SELECT * FROM [ops].[__EFMigrationsHistory]
    WHERE [MigrationId] = N'20261018035749_StaffSignIn'
)
BEGIN
    CREATE INDEX [IX_UserSessions_TenantId] ON [ops].[UserSessions] ([TenantId]);
END;

IF NOT EXISTS (
    SELECT * FROM [ops].[__EFMigrationsHistory]
    WHERE [MigrationId] = N'20261018035749_StaffSignIn'
)
BEGIN
    CREATE UNIQUE INDEX [IX_UserSessions_TokenHash] ON [ops].[UserSessions] ([TokenHash]);
END;

IF NOT EXISTS (
    SELECT * FROM [ops].[__EFMigrationsHistory]
    WHERE [MigrationId] = N'20261018035749_StaffSignIn'
)
BEGIN
    CREATE INDEX [IX_UserSessions_UserId_EndedUtc] ON [ops].[UserSessions] ([UserId], [EndedUtc]);
END;

IF NOT EXISTS (
    SELECT * FROM [ops].[__EFMigrationsHistory]
    WHERE [MigrationId] = N'20261018035749_StaffSignIn'
)
BEGIN
    INSERT INTO [ops].[__EFMigrationsHistory] ([MigrationId], [ProductVersion])
    VALUES (N'20261018035749_StaffSignIn', N'10.0.15');
END;

COMMIT;
GO

BEGIN TRANSACTION;
IF NOT EXISTS (
    SELECT * FROM [ops].[__EFMigrationsHistory]
    WHERE [MigrationId] = N'20261018044825_TenantSite'
)
BEGIN
    ALTER TABLE [ops].[TenantBrands] ADD [DraftChangedUtc] datetimeoffset NULL;
END;

IF NOT EXISTS (
    SELECT * FROM [ops].[__EFMigrationsHistory]
    WHERE [MigrationId] = N'20261018044825_TenantSite'
)
BEGIN
    ALTER TABLE [ops].[TenantBrands] ADD [Draft_AccentColour] char(7) NOT NULL DEFAULT '#0E7490';
END;

IF NOT EXISTS (
    SELECT * FROM [ops].[__EFMigrationsHistory]
    WHERE [MigrationId] = N'20261018044825_TenantSite'
)
BEGIN
    ALTER TABLE [ops].[TenantBrands] ADD [Draft_DisplayName] nvarchar(150) NOT NULL DEFAULT N'';
END;

IF NOT EXISTS (
    SELECT * FROM [ops].[__EFMigrationsHistory]
    WHERE [MigrationId] = N'20261018044825_TenantSite'
)
BEGIN
    ALTER TABLE [ops].[TenantBrands] ADD [Draft_FacebookUrl] nvarchar(300) NULL;
END;

IF NOT EXISTS (
    SELECT * FROM [ops].[__EFMigrationsHistory]
    WHERE [MigrationId] = N'20261018044825_TenantSite'
)
BEGIN
    ALTER TABLE [ops].[TenantBrands] ADD [Draft_FaviconImageId] uniqueidentifier NULL;
END;

IF NOT EXISTS (
    SELECT * FROM [ops].[__EFMigrationsHistory]
    WHERE [MigrationId] = N'20261018044825_TenantSite'
)
BEGIN
    ALTER TABLE [ops].[TenantBrands] ADD [Draft_HeroImageId] uniqueidentifier NULL;
END;

IF NOT EXISTS (
    SELECT * FROM [ops].[__EFMigrationsHistory]
    WHERE [MigrationId] = N'20261018044825_TenantSite'
)
BEGIN
    ALTER TABLE [ops].[TenantBrands] ADD [Draft_InstagramUrl] nvarchar(300) NULL;
END;

IF NOT EXISTS (
    SELECT * FROM [ops].[__EFMigrationsHistory]
    WHERE [MigrationId] = N'20261018044825_TenantSite'
)
BEGIN
    ALTER TABLE [ops].[TenantBrands] ADD [Draft_LinkedInUrl] nvarchar(300) NULL;
END;

IF NOT EXISTS (
    SELECT * FROM [ops].[__EFMigrationsHistory]
    WHERE [MigrationId] = N'20261018044825_TenantSite'
)
BEGIN
    ALTER TABLE [ops].[TenantBrands] ADD [Draft_LogoDarkImageId] uniqueidentifier NULL;
END;

IF NOT EXISTS (
    SELECT * FROM [ops].[__EFMigrationsHistory]
    WHERE [MigrationId] = N'20261018044825_TenantSite'
)
BEGIN
    ALTER TABLE [ops].[TenantBrands] ADD [Draft_LogoImageId] uniqueidentifier NULL;
END;

IF NOT EXISTS (
    SELECT * FROM [ops].[__EFMigrationsHistory]
    WHERE [MigrationId] = N'20261018044825_TenantSite'
)
BEGIN
    ALTER TABLE [ops].[TenantBrands] ADD [Draft_Preset] int NOT NULL DEFAULT 0;
END;

IF NOT EXISTS (
    SELECT * FROM [ops].[__EFMigrationsHistory]
    WHERE [MigrationId] = N'20261018044825_TenantSite'
)
BEGIN
    ALTER TABLE [ops].[TenantBrands] ADD [Draft_PrimaryColour] char(7) NOT NULL DEFAULT '#1D4ED8';
END;

IF NOT EXISTS (
    SELECT * FROM [ops].[__EFMigrationsHistory]
    WHERE [MigrationId] = N'20261018044825_TenantSite'
)
BEGIN
    ALTER TABLE [ops].[TenantBrands] ADD [Draft_Services] int NOT NULL DEFAULT 63;
END;

IF NOT EXISTS (
    SELECT * FROM [ops].[__EFMigrationsHistory]
    WHERE [MigrationId] = N'20261018044825_TenantSite'
)
BEGIN
    ALTER TABLE [ops].[TenantBrands] ADD [Draft_ShowFaq] bit NOT NULL DEFAULT CAST(0 AS bit);
END;

IF NOT EXISTS (
    SELECT * FROM [ops].[__EFMigrationsHistory]
    WHERE [MigrationId] = N'20261018044825_TenantSite'
)
BEGIN
    ALTER TABLE [ops].[TenantBrands] ADD [Draft_ShowSteps] bit NOT NULL DEFAULT CAST(1 AS bit);
END;

IF NOT EXISTS (
    SELECT * FROM [ops].[__EFMigrationsHistory]
    WHERE [MigrationId] = N'20261018044825_TenantSite'
)
BEGIN
    ALTER TABLE [ops].[TenantBrands] ADD [Draft_TikTokUrl] nvarchar(300) NULL;
END;

IF NOT EXISTS (
    SELECT * FROM [ops].[__EFMigrationsHistory]
    WHERE [MigrationId] = N'20261018044825_TenantSite'
)
BEGIN
    ALTER TABLE [ops].[TenantBrands] ADD [Draft_XUrl] nvarchar(300) NULL;
END;

IF NOT EXISTS (
    SELECT * FROM [ops].[__EFMigrationsHistory]
    WHERE [MigrationId] = N'20261018044825_TenantSite'
)
BEGIN
    ALTER TABLE [ops].[TenantBrands] ADD [Draft_YouTubeUrl] nvarchar(300) NULL;
END;

IF NOT EXISTS (
    SELECT * FROM [ops].[__EFMigrationsHistory]
    WHERE [MigrationId] = N'20261018044825_TenantSite'
)
BEGIN
    ALTER TABLE [ops].[TenantBrands] ADD [PublishedUtc] datetimeoffset NOT NULL DEFAULT '0001-01-01T00:00:00.0000000+00:00';
END;

IF NOT EXISTS (
    SELECT * FROM [ops].[__EFMigrationsHistory]
    WHERE [MigrationId] = N'20261018044825_TenantSite'
)
BEGIN
    ALTER TABLE [ops].[TenantBrands] ADD [PublishedVersion] int NOT NULL DEFAULT 0;
END;

IF NOT EXISTS (
    SELECT * FROM [ops].[__EFMigrationsHistory]
    WHERE [MigrationId] = N'20261018044825_TenantSite'
)
BEGIN
    ALTER TABLE [ops].[TenantBrands] ADD [Published_AccentColour] char(7) NOT NULL DEFAULT '#0E7490';
END;

IF NOT EXISTS (
    SELECT * FROM [ops].[__EFMigrationsHistory]
    WHERE [MigrationId] = N'20261018044825_TenantSite'
)
BEGIN
    ALTER TABLE [ops].[TenantBrands] ADD [Published_FacebookUrl] nvarchar(300) NULL;
END;

IF NOT EXISTS (
    SELECT * FROM [ops].[__EFMigrationsHistory]
    WHERE [MigrationId] = N'20261018044825_TenantSite'
)
BEGIN
    ALTER TABLE [ops].[TenantBrands] ADD [Published_FaviconImageId] uniqueidentifier NULL;
END;

IF NOT EXISTS (
    SELECT * FROM [ops].[__EFMigrationsHistory]
    WHERE [MigrationId] = N'20261018044825_TenantSite'
)
BEGIN
    ALTER TABLE [ops].[TenantBrands] ADD [Published_HeroImageId] uniqueidentifier NULL;
END;

IF NOT EXISTS (
    SELECT * FROM [ops].[__EFMigrationsHistory]
    WHERE [MigrationId] = N'20261018044825_TenantSite'
)
BEGIN
    ALTER TABLE [ops].[TenantBrands] ADD [Published_InstagramUrl] nvarchar(300) NULL;
END;

IF NOT EXISTS (
    SELECT * FROM [ops].[__EFMigrationsHistory]
    WHERE [MigrationId] = N'20261018044825_TenantSite'
)
BEGIN
    ALTER TABLE [ops].[TenantBrands] ADD [Published_LinkedInUrl] nvarchar(300) NULL;
END;

IF NOT EXISTS (
    SELECT * FROM [ops].[__EFMigrationsHistory]
    WHERE [MigrationId] = N'20261018044825_TenantSite'
)
BEGIN
    ALTER TABLE [ops].[TenantBrands] ADD [Published_LogoDarkImageId] uniqueidentifier NULL;
END;

IF NOT EXISTS (
    SELECT * FROM [ops].[__EFMigrationsHistory]
    WHERE [MigrationId] = N'20261018044825_TenantSite'
)
BEGIN
    ALTER TABLE [ops].[TenantBrands] ADD [Published_LogoImageId] uniqueidentifier NULL;
END;

IF NOT EXISTS (
    SELECT * FROM [ops].[__EFMigrationsHistory]
    WHERE [MigrationId] = N'20261018044825_TenantSite'
)
BEGIN
    ALTER TABLE [ops].[TenantBrands] ADD [Published_Preset] int NOT NULL DEFAULT 0;
END;

IF NOT EXISTS (
    SELECT * FROM [ops].[__EFMigrationsHistory]
    WHERE [MigrationId] = N'20261018044825_TenantSite'
)
BEGIN
    ALTER TABLE [ops].[TenantBrands] ADD [Published_PrimaryColour] char(7) NOT NULL DEFAULT '#1D4ED8';
END;

IF NOT EXISTS (
    SELECT * FROM [ops].[__EFMigrationsHistory]
    WHERE [MigrationId] = N'20261018044825_TenantSite'
)
BEGIN
    ALTER TABLE [ops].[TenantBrands] ADD [Published_Services] int NOT NULL DEFAULT 63;
END;

IF NOT EXISTS (
    SELECT * FROM [ops].[__EFMigrationsHistory]
    WHERE [MigrationId] = N'20261018044825_TenantSite'
)
BEGIN
    ALTER TABLE [ops].[TenantBrands] ADD [Published_ShowFaq] bit NOT NULL DEFAULT CAST(0 AS bit);
END;

IF NOT EXISTS (
    SELECT * FROM [ops].[__EFMigrationsHistory]
    WHERE [MigrationId] = N'20261018044825_TenantSite'
)
BEGIN
    ALTER TABLE [ops].[TenantBrands] ADD [Published_ShowSteps] bit NOT NULL DEFAULT CAST(1 AS bit);
END;

IF NOT EXISTS (
    SELECT * FROM [ops].[__EFMigrationsHistory]
    WHERE [MigrationId] = N'20261018044825_TenantSite'
)
BEGIN
    ALTER TABLE [ops].[TenantBrands] ADD [Published_TikTokUrl] nvarchar(300) NULL;
END;

IF NOT EXISTS (
    SELECT * FROM [ops].[__EFMigrationsHistory]
    WHERE [MigrationId] = N'20261018044825_TenantSite'
)
BEGIN
    ALTER TABLE [ops].[TenantBrands] ADD [Published_XUrl] nvarchar(300) NULL;
END;

IF NOT EXISTS (
    SELECT * FROM [ops].[__EFMigrationsHistory]
    WHERE [MigrationId] = N'20261018044825_TenantSite'
)
BEGIN
    ALTER TABLE [ops].[TenantBrands] ADD [Published_YouTubeUrl] nvarchar(300) NULL;
END;

IF NOT EXISTS (
    SELECT * FROM [ops].[__EFMigrationsHistory]
    WHERE [MigrationId] = N'20261018044825_TenantSite'
)
BEGIN
    EXEC(N'UPDATE [ops].[TenantBrands] SET [Draft_DisplayName] = [DisplayName] WHERE [Draft_DisplayName] = N''''');
END;

IF NOT EXISTS (
    SELECT * FROM [ops].[__EFMigrationsHistory]
    WHERE [MigrationId] = N'20261018044825_TenantSite'
)
BEGIN
    CREATE TABLE [ops].[Branches] (
        [Id] uniqueidentifier NOT NULL,
        [Code] varchar(12) NOT NULL,
        [Name] nvarchar(100) NOT NULL,
        [Address_Line1] nvarchar(200) NOT NULL,
        [Address_Line2] nvarchar(200) NULL,
        [Address_City] nvarchar(100) NOT NULL,
        [Address_Region] nvarchar(100) NULL,
        [Address_PostalCode] nvarchar(20) NULL,
        [Address_CountryCode] char(2) NOT NULL,
        [Phone] varchar(20) NULL,
        [Email] nvarchar(254) NULL,
        [OpeningHours] nvarchar(200) NULL,
        [Side] int NOT NULL,
        [Status] int NOT NULL,
        [ShowOnSite] bit NOT NULL,
        [RowVersion] rowversion NULL,
        [CreatedUtc] datetimeoffset NOT NULL,
        [LastModifiedUtc] datetimeoffset NULL,
        [TenantId] uniqueidentifier NOT NULL,
        CONSTRAINT [PK_Branches] PRIMARY KEY ([Id])
    );
END;

IF NOT EXISTS (
    SELECT * FROM [ops].[__EFMigrationsHistory]
    WHERE [MigrationId] = N'20261018044825_TenantSite'
)
BEGIN
    CREATE TABLE [ops].[CountryContacts] (
        [Id] uniqueidentifier NOT NULL,
        [CountryCode] char(2) NOT NULL,
        [Label] nvarchar(60) NULL,
        [Phone] varchar(20) NOT NULL,
        [WhatsApp] varchar(20) NULL,
        [Email] nvarchar(254) NULL,
        [Hours] nvarchar(200) NULL,
        [SortOrder] int NOT NULL,
        [CreatedUtc] datetimeoffset NOT NULL,
        [LastModifiedUtc] datetimeoffset NULL,
        [TenantId] uniqueidentifier NOT NULL,
        CONSTRAINT [PK_CountryContacts] PRIMARY KEY ([Id])
    );
END;

IF NOT EXISTS (
    SELECT * FROM [ops].[__EFMigrationsHistory]
    WHERE [MigrationId] = N'20261018044825_TenantSite'
)
BEGIN
    CREATE TABLE [ops].[SiteImages] (
        [Id] uniqueidentifier NOT NULL,
        [Kind] int NOT NULL,
        [ContentType] varchar(20) NOT NULL,
        [Content] varbinary(max) NOT NULL,
        [Width] int NOT NULL,
        [Height] int NOT NULL,
        [Sha256] char(64) NOT NULL,
        [CreatedUtc] datetimeoffset NOT NULL,
        [LastModifiedUtc] datetimeoffset NULL,
        [TenantId] uniqueidentifier NOT NULL,
        CONSTRAINT [PK_SiteImages] PRIMARY KEY ([Id])
    );
END;

IF NOT EXISTS (
    SELECT * FROM [ops].[__EFMigrationsHistory]
    WHERE [MigrationId] = N'20261018044825_TenantSite'
)
BEGIN
    CREATE TABLE [ops].[SiteTexts] (
        [Id] uniqueidentifier NOT NULL,
        [BrandId] uniqueidentifier NOT NULL,
        [Stage] int NOT NULL,
        [Language] varchar(8) NOT NULL,
        [Key] varchar(40) NOT NULL,
        [Value] nvarchar(600) NOT NULL,
        [CreatedUtc] datetimeoffset NOT NULL,
        [LastModifiedUtc] datetimeoffset NULL,
        [TenantId] uniqueidentifier NOT NULL,
        CONSTRAINT [PK_SiteTexts] PRIMARY KEY ([Id]),
        CONSTRAINT [FK_SiteTexts_TenantBrands_BrandId] FOREIGN KEY ([BrandId]) REFERENCES [ops].[TenantBrands] ([Id]) ON DELETE CASCADE
    );
END;

IF NOT EXISTS (
    SELECT * FROM [ops].[__EFMigrationsHistory]
    WHERE [MigrationId] = N'20261018044825_TenantSite'
)
BEGIN
    CREATE TABLE [ops].[Warehouses] (
        [Id] uniqueidentifier NOT NULL,
        [BranchId] uniqueidentifier NOT NULL,
        [Code] varchar(12) NOT NULL,
        [Name] nvarchar(100) NOT NULL,
        [Address_Line1] nvarchar(200) NOT NULL,
        [Address_Line2] nvarchar(200) NULL,
        [Address_City] nvarchar(100) NOT NULL,
        [Address_Region] nvarchar(100) NULL,
        [Address_PostalCode] nvarchar(20) NULL,
        [Address_CountryCode] char(2) NOT NULL,
        [Phone] varchar(20) NULL,
        [Email] nvarchar(254) NULL,
        [OpeningHours] nvarchar(200) NULL,
        [Roles] int NOT NULL,
        [AcceptingDeliveries] bit NOT NULL,
        [Status] int NOT NULL,
        [ShowOnSite] bit NOT NULL,
        [RowVersion] rowversion NULL,
        [CreatedUtc] datetimeoffset NOT NULL,
        [LastModifiedUtc] datetimeoffset NULL,
        [TenantId] uniqueidentifier NOT NULL,
        CONSTRAINT [PK_Warehouses] PRIMARY KEY ([Id]),
        CONSTRAINT [FK_Warehouses_Branches_BranchId] FOREIGN KEY ([BranchId]) REFERENCES [ops].[Branches] ([Id]) ON DELETE NO ACTION
    );
END;

IF NOT EXISTS (
    SELECT * FROM [ops].[__EFMigrationsHistory]
    WHERE [MigrationId] = N'20261018044825_TenantSite'
)
BEGIN
    CREATE INDEX [IX_Branches_TenantId] ON [ops].[Branches] ([TenantId]);
END;

IF NOT EXISTS (
    SELECT * FROM [ops].[__EFMigrationsHistory]
    WHERE [MigrationId] = N'20261018044825_TenantSite'
)
BEGIN
    CREATE UNIQUE INDEX [IX_Branches_TenantId_Code] ON [ops].[Branches] ([TenantId], [Code]);
END;

IF NOT EXISTS (
    SELECT * FROM [ops].[__EFMigrationsHistory]
    WHERE [MigrationId] = N'20261018044825_TenantSite'
)
BEGIN
    CREATE INDEX [IX_CountryContacts_TenantId] ON [ops].[CountryContacts] ([TenantId]);
END;

IF NOT EXISTS (
    SELECT * FROM [ops].[__EFMigrationsHistory]
    WHERE [MigrationId] = N'20261018044825_TenantSite'
)
BEGIN
    CREATE INDEX [IX_SiteImages_TenantId] ON [ops].[SiteImages] ([TenantId]);
END;

IF NOT EXISTS (
    SELECT * FROM [ops].[__EFMigrationsHistory]
    WHERE [MigrationId] = N'20261018044825_TenantSite'
)
BEGIN
    CREATE UNIQUE INDEX [IX_SiteTexts_BrandId_Stage_Language_Key] ON [ops].[SiteTexts] ([BrandId], [Stage], [Language], [Key]);
END;

IF NOT EXISTS (
    SELECT * FROM [ops].[__EFMigrationsHistory]
    WHERE [MigrationId] = N'20261018044825_TenantSite'
)
BEGIN
    CREATE INDEX [IX_SiteTexts_TenantId] ON [ops].[SiteTexts] ([TenantId]);
END;

IF NOT EXISTS (
    SELECT * FROM [ops].[__EFMigrationsHistory]
    WHERE [MigrationId] = N'20261018044825_TenantSite'
)
BEGIN
    CREATE INDEX [IX_Warehouses_BranchId] ON [ops].[Warehouses] ([BranchId]);
END;

IF NOT EXISTS (
    SELECT * FROM [ops].[__EFMigrationsHistory]
    WHERE [MigrationId] = N'20261018044825_TenantSite'
)
BEGIN
    CREATE INDEX [IX_Warehouses_TenantId] ON [ops].[Warehouses] ([TenantId]);
END;

IF NOT EXISTS (
    SELECT * FROM [ops].[__EFMigrationsHistory]
    WHERE [MigrationId] = N'20261018044825_TenantSite'
)
BEGIN
    CREATE UNIQUE INDEX [IX_Warehouses_TenantId_Code] ON [ops].[Warehouses] ([TenantId], [Code]);
END;

IF NOT EXISTS (
    SELECT * FROM [ops].[__EFMigrationsHistory]
    WHERE [MigrationId] = N'20261018044825_TenantSite'
)
BEGIN
    INSERT INTO [ops].[__EFMigrationsHistory] ([MigrationId], [ProductVersion])
    VALUES (N'20261018044825_TenantSite', N'10.0.15');
END;

COMMIT;
GO

BEGIN TRANSACTION;
IF NOT EXISTS (
    SELECT * FROM [ops].[__EFMigrationsHistory]
    WHERE [MigrationId] = N'20261018061716_ContactPhones'
)
BEGIN
    ALTER TABLE [ops].[CountryContacts] ADD [Phones] varchar(252) NOT NULL DEFAULT '';
END;

IF NOT EXISTS (
    SELECT * FROM [ops].[__EFMigrationsHistory]
    WHERE [MigrationId] = N'20261018061716_ContactPhones'
)
BEGIN
    EXEC(N'UPDATE [ops].[CountryContacts] SET [Phones] = [Phone] WHERE [Phones] = N''''');
END;

IF NOT EXISTS (
    SELECT * FROM [ops].[__EFMigrationsHistory]
    WHERE [MigrationId] = N'20261018061716_ContactPhones'
)
BEGIN
    DECLARE @var nvarchar(max);
    SELECT @var = QUOTENAME([d].[name])
    FROM [sys].[default_constraints] [d]
    INNER JOIN [sys].[columns] [c] ON [d].[parent_column_id] = [c].[column_id] AND [d].[parent_object_id] = [c].[object_id]
    WHERE ([d].[parent_object_id] = OBJECT_ID(N'[ops].[CountryContacts]') AND [c].[name] = N'Phone');
    IF @var IS NOT NULL EXEC(N'ALTER TABLE [ops].[CountryContacts] DROP CONSTRAINT ' + @var + ';');
    ALTER TABLE [ops].[CountryContacts] DROP COLUMN [Phone];
END;

IF NOT EXISTS (
    SELECT * FROM [ops].[__EFMigrationsHistory]
    WHERE [MigrationId] = N'20261018061716_ContactPhones'
)
BEGIN
    INSERT INTO [ops].[__EFMigrationsHistory] ([MigrationId], [ProductVersion])
    VALUES (N'20261018061716_ContactPhones', N'10.0.15');
END;

COMMIT;
GO

BEGIN TRANSACTION;
IF NOT EXISTS (
    SELECT * FROM [ops].[__EFMigrationsHistory]
    WHERE [MigrationId] = N'20261018073015_StaffAndRoles'
)
BEGIN
    ALTER TABLE [ops].[Users] ADD [IsAdministrator] bit NOT NULL DEFAULT CAST(0 AS bit);
END;

IF NOT EXISTS (
    SELECT * FROM [ops].[__EFMigrationsHistory]
    WHERE [MigrationId] = N'20261018073015_StaffAndRoles'
)
BEGIN
    ALTER TABLE [ops].[UserAccounts] ADD [StatusChangedUtc] datetimeoffset NULL;
END;

IF NOT EXISTS (
    SELECT * FROM [ops].[__EFMigrationsHistory]
    WHERE [MigrationId] = N'20261018073015_StaffAndRoles'
)
BEGIN
    ALTER TABLE [ops].[UserAccounts] ADD [StatusReason] nvarchar(300) NULL;
END;

IF NOT EXISTS (
    SELECT * FROM [ops].[__EFMigrationsHistory]
    WHERE [MigrationId] = N'20261018073015_StaffAndRoles'
)
BEGIN
    CREATE TABLE [ops].[RoleGrants] (
        [Id] uniqueidentifier NOT NULL,
        [UserId] uniqueidentifier NOT NULL,
        [RoleId] uniqueidentifier NOT NULL,
        [Scope] int NOT NULL,
        [ScopeId] uniqueidentifier NULL,
        [GrantedBy] uniqueidentifier NULL,
        [GrantedUtc] datetimeoffset NOT NULL,
        [RevokedBy] uniqueidentifier NULL,
        [RevokedUtc] datetimeoffset NULL,
        [RowVersion] rowversion NULL,
        [CreatedUtc] datetimeoffset NOT NULL,
        [LastModifiedUtc] datetimeoffset NULL,
        [TenantId] uniqueidentifier NOT NULL,
        CONSTRAINT [PK_RoleGrants] PRIMARY KEY ([Id])
    );
END;

IF NOT EXISTS (
    SELECT * FROM [ops].[__EFMigrationsHistory]
    WHERE [MigrationId] = N'20261018073015_StaffAndRoles'
)
BEGIN
    CREATE TABLE [ops].[Roles] (
        [Id] uniqueidentifier NOT NULL,
        [Name] nvarchar(60) NOT NULL,
        [IsAdministrator] bit NOT NULL,
        [IsActive] bit NOT NULL,
        [Permissions] varchar(2000) NOT NULL,
        [RowVersion] rowversion NULL,
        [CreatedUtc] datetimeoffset NOT NULL,
        [LastModifiedUtc] datetimeoffset NULL,
        [TenantId] uniqueidentifier NOT NULL,
        CONSTRAINT [PK_Roles] PRIMARY KEY ([Id])
    );
END;

IF NOT EXISTS (
    SELECT * FROM [ops].[__EFMigrationsHistory]
    WHERE [MigrationId] = N'20261018073015_StaffAndRoles'
)
BEGIN
    CREATE INDEX [IX_RoleGrants_TenantId] ON [ops].[RoleGrants] ([TenantId]);
END;

IF NOT EXISTS (
    SELECT * FROM [ops].[__EFMigrationsHistory]
    WHERE [MigrationId] = N'20261018073015_StaffAndRoles'
)
BEGIN
    CREATE INDEX [IX_RoleGrants_TenantId_RoleId] ON [ops].[RoleGrants] ([TenantId], [RoleId]);
END;

IF NOT EXISTS (
    SELECT * FROM [ops].[__EFMigrationsHistory]
    WHERE [MigrationId] = N'20261018073015_StaffAndRoles'
)
BEGIN
    CREATE INDEX [IX_RoleGrants_TenantId_UserId] ON [ops].[RoleGrants] ([TenantId], [UserId]);
END;

IF NOT EXISTS (
    SELECT * FROM [ops].[__EFMigrationsHistory]
    WHERE [MigrationId] = N'20261018073015_StaffAndRoles'
)
BEGIN
    EXEC(N'CREATE UNIQUE INDEX [IX_Roles_TenantId_Administrator] ON [ops].[Roles] ([TenantId]) WHERE [IsAdministrator] = 1');
END;

IF NOT EXISTS (
    SELECT * FROM [ops].[__EFMigrationsHistory]
    WHERE [MigrationId] = N'20261018073015_StaffAndRoles'
)
BEGIN
    CREATE UNIQUE INDEX [IX_Roles_TenantId_Name] ON [ops].[Roles] ([TenantId], [Name]);
END;

IF NOT EXISTS (
    SELECT * FROM [ops].[__EFMigrationsHistory]
    WHERE [MigrationId] = N'20261018073015_StaffAndRoles'
)
BEGIN
    INSERT INTO [ops].[__EFMigrationsHistory] ([MigrationId], [ProductVersion])
    VALUES (N'20261018073015_StaffAndRoles', N'10.0.15');
END;

COMMIT;
GO

BEGIN TRANSACTION;
IF NOT EXISTS (
    SELECT * FROM [ops].[__EFMigrationsHistory]
    WHERE [MigrationId] = N'20261018081207_TenantSettings'
)
BEGIN
    CREATE TABLE [ops].[NumberSequences] (
        [Id] uniqueidentifier NOT NULL,
        [Kind] int NOT NULL,
        [Year] int NOT NULL,
        [LastNumber] bigint NOT NULL,
        [CreatedUtc] datetimeoffset NOT NULL,
        [LastModifiedUtc] datetimeoffset NULL,
        [TenantId] uniqueidentifier NOT NULL,
        CONSTRAINT [PK_NumberSequences] PRIMARY KEY ([Id])
    );
END;

IF NOT EXISTS (
    SELECT * FROM [ops].[__EFMigrationsHistory]
    WHERE [MigrationId] = N'20261018081207_TenantSettings'
)
BEGIN
    CREATE TABLE [ops].[TenantSettings] (
        [Id] uniqueidentifier NOT NULL,
        [CurrencyCode] char(3) NOT NULL,
        [WeightUnit] int NOT NULL,
        [DimensionUnit] int NOT NULL,
        [AllowCollect] bit NOT NULL,
        [AllowCredit] bit NOT NULL,
        [DeliveryModes] int NOT NULL,
        [RequireSecondFactorForAllStaff] bit NOT NULL,
        [ShipmentPrefix] varchar(6) NOT NULL,
        [ReceivingPrefix] varchar(6) NOT NULL,
        [InvoicePrefix] varchar(6) NOT NULL,
        [PaymentPrefix] varchar(6) NOT NULL,
        [RowVersion] rowversion NULL,
        [CreatedUtc] datetimeoffset NOT NULL,
        [LastModifiedUtc] datetimeoffset NULL,
        [TenantId] uniqueidentifier NOT NULL,
        CONSTRAINT [PK_TenantSettings] PRIMARY KEY ([Id])
    );
END;

IF NOT EXISTS (
    SELECT * FROM [ops].[__EFMigrationsHistory]
    WHERE [MigrationId] = N'20261018081207_TenantSettings'
)
BEGIN
    CREATE INDEX [IX_NumberSequences_TenantId] ON [ops].[NumberSequences] ([TenantId]);
END;

IF NOT EXISTS (
    SELECT * FROM [ops].[__EFMigrationsHistory]
    WHERE [MigrationId] = N'20261018081207_TenantSettings'
)
BEGIN
    CREATE UNIQUE INDEX [IX_NumberSequences_TenantId_Kind_Year] ON [ops].[NumberSequences] ([TenantId], [Kind], [Year]);
END;

IF NOT EXISTS (
    SELECT * FROM [ops].[__EFMigrationsHistory]
    WHERE [MigrationId] = N'20261018081207_TenantSettings'
)
BEGIN
    CREATE UNIQUE INDEX [IX_TenantSettings_TenantId] ON [ops].[TenantSettings] ([TenantId]);
END;

IF NOT EXISTS (
    SELECT * FROM [ops].[__EFMigrationsHistory]
    WHERE [MigrationId] = N'20261018081207_TenantSettings'
)
BEGIN
    INSERT INTO [ops].[__EFMigrationsHistory] ([MigrationId], [ProductVersion])
    VALUES (N'20261018081207_TenantSettings', N'10.0.15');
END;

COMMIT;
GO

BEGIN TRANSACTION;
IF NOT EXISTS (
    SELECT * FROM [ops].[__EFMigrationsHistory]
    WHERE [MigrationId] = N'20261018131846_ShippingServices'
)
BEGIN
    CREATE TABLE [ops].[ShippingServiceSetups] (
        [Id] uniqueidentifier NOT NULL,
        [ServiceCode] varchar(40) NOT NULL,
        [Offered] bit NOT NULL,
        [Label] nvarchar(60) NULL,
        [MinDays] int NOT NULL,
        [MaxDays] int NOT NULL,
        [VolumetricDivisor] decimal(10,3) NULL,
        [RowVersion] rowversion NULL,
        [CreatedUtc] datetimeoffset NOT NULL,
        [LastModifiedUtc] datetimeoffset NULL,
        [TenantId] uniqueidentifier NOT NULL,
        CONSTRAINT [PK_ShippingServiceSetups] PRIMARY KEY ([Id])
    );
END;

IF NOT EXISTS (
    SELECT * FROM [ops].[__EFMigrationsHistory]
    WHERE [MigrationId] = N'20261018131846_ShippingServices'
)
BEGIN
    CREATE INDEX [IX_ShippingServiceSetups_TenantId] ON [ops].[ShippingServiceSetups] ([TenantId]);
END;

IF NOT EXISTS (
    SELECT * FROM [ops].[__EFMigrationsHistory]
    WHERE [MigrationId] = N'20261018131846_ShippingServices'
)
BEGIN
    CREATE UNIQUE INDEX [IX_ShippingServiceSetups_TenantId_ServiceCode] ON [ops].[ShippingServiceSetups] ([TenantId], [ServiceCode]);
END;

IF NOT EXISTS (
    SELECT * FROM [ops].[__EFMigrationsHistory]
    WHERE [MigrationId] = N'20261018131846_ShippingServices'
)
BEGIN
    INSERT INTO [ops].[__EFMigrationsHistory] ([MigrationId], [ProductVersion])
    VALUES (N'20261018131846_ShippingServices', N'10.0.15');
END;

COMMIT;
GO

BEGIN TRANSACTION;
IF NOT EXISTS (
    SELECT * FROM [ops].[__EFMigrationsHistory]
    WHERE [MigrationId] = N'20261018132848_Customers'
)
BEGIN
    ALTER TABLE [ops].[TenantSettings] ADD [CustomerPrefix] varchar(6) NOT NULL DEFAULT 'C';
END;

IF NOT EXISTS (
    SELECT * FROM [ops].[__EFMigrationsHistory]
    WHERE [MigrationId] = N'20261018132848_Customers'
)
BEGIN
    CREATE TABLE [ops].[Customers] (
        [Id] uniqueidentifier NOT NULL,
        [Code] varchar(20) NULL,
        [FirstName] nvarchar(100) NOT NULL,
        [LastName] nvarchar(100) NOT NULL,
        [CompanyName] nvarchar(150) NULL,
        [Email] nvarchar(254) NOT NULL,
        [Phone] varchar(20) NOT NULL,
        [PreferredLanguage] nvarchar(8) NOT NULL,
        [Status] int NOT NULL,
        [StatusReason] nvarchar(300) NULL,
        [StatusChangedUtc] datetimeoffset NULL,
        [CreditAllowed] bit NOT NULL,
        [CreditReason] nvarchar(300) NULL,
        [CreditChangedUtc] datetimeoffset NULL,
        [CreatedByUserId] uniqueidentifier NULL,
        [PasswordHash] varchar(200) NULL,
        [FailedSignInCount] int NOT NULL,
        [LockoutEndsUtc] datetimeoffset NULL,
        [EmailVerifiedUtc] datetimeoffset NULL,
        [LastSignInUtc] datetimeoffset NULL,
        [RowVersion] rowversion NULL,
        [CreatedUtc] datetimeoffset NOT NULL,
        [LastModifiedUtc] datetimeoffset NULL,
        [TenantId] uniqueidentifier NOT NULL,
        CONSTRAINT [PK_Customers] PRIMARY KEY ([Id])
    );
END;

IF NOT EXISTS (
    SELECT * FROM [ops].[__EFMigrationsHistory]
    WHERE [MigrationId] = N'20261018132848_Customers'
)
BEGIN
    CREATE TABLE [ops].[CustomerSessions] (
        [Id] uniqueidentifier NOT NULL,
        [CustomerId] uniqueidentifier NOT NULL,
        [TokenHash] char(64) NOT NULL,
        [IpAddress] varchar(45) NULL,
        [UserAgent] nvarchar(512) NULL,
        [LastSeenUtc] datetimeoffset NOT NULL,
        [ExpiresUtc] datetimeoffset NOT NULL,
        [EndedUtc] datetimeoffset NULL,
        [EndReason] int NULL,
        [CreatedUtc] datetimeoffset NOT NULL,
        [LastModifiedUtc] datetimeoffset NULL,
        [TenantId] uniqueidentifier NOT NULL,
        CONSTRAINT [PK_CustomerSessions] PRIMARY KEY ([Id]),
        CONSTRAINT [FK_CustomerSessions_Customers_CustomerId] FOREIGN KEY ([CustomerId]) REFERENCES [ops].[Customers] ([Id]) ON DELETE NO ACTION
    );
END;

IF NOT EXISTS (
    SELECT * FROM [ops].[__EFMigrationsHistory]
    WHERE [MigrationId] = N'20261018132848_Customers'
)
BEGIN
    CREATE TABLE [ops].[CustomerTokens] (
        [Id] uniqueidentifier NOT NULL,
        [CustomerId] uniqueidentifier NOT NULL,
        [Purpose] int NOT NULL,
        [TokenHash] char(64) NOT NULL,
        [ExpiresUtc] datetimeoffset NOT NULL,
        [UsedUtc] datetimeoffset NULL,
        [CreatedUtc] datetimeoffset NOT NULL,
        [LastModifiedUtc] datetimeoffset NULL,
        [TenantId] uniqueidentifier NOT NULL,
        CONSTRAINT [PK_CustomerTokens] PRIMARY KEY ([Id]),
        CONSTRAINT [FK_CustomerTokens_Customers_CustomerId] FOREIGN KEY ([CustomerId]) REFERENCES [ops].[Customers] ([Id]) ON DELETE NO ACTION
    );
END;

IF NOT EXISTS (
    SELECT * FROM [ops].[__EFMigrationsHistory]
    WHERE [MigrationId] = N'20261018132848_Customers'
)
BEGIN
    CREATE INDEX [IX_Customers_TenantId] ON [ops].[Customers] ([TenantId]);
END;

IF NOT EXISTS (
    SELECT * FROM [ops].[__EFMigrationsHistory]
    WHERE [MigrationId] = N'20261018132848_Customers'
)
BEGIN
    EXEC(N'CREATE UNIQUE INDEX [IX_Customers_TenantId_Code] ON [ops].[Customers] ([TenantId], [Code]) WHERE [Code] IS NOT NULL');
END;

IF NOT EXISTS (
    SELECT * FROM [ops].[__EFMigrationsHistory]
    WHERE [MigrationId] = N'20261018132848_Customers'
)
BEGIN
    CREATE UNIQUE INDEX [IX_Customers_TenantId_Email] ON [ops].[Customers] ([TenantId], [Email]);
END;

IF NOT EXISTS (
    SELECT * FROM [ops].[__EFMigrationsHistory]
    WHERE [MigrationId] = N'20261018132848_Customers'
)
BEGIN
    CREATE INDEX [IX_Customers_TenantId_LastName_FirstName] ON [ops].[Customers] ([TenantId], [LastName], [FirstName]);
END;

IF NOT EXISTS (
    SELECT * FROM [ops].[__EFMigrationsHistory]
    WHERE [MigrationId] = N'20261018132848_Customers'
)
BEGIN
    CREATE INDEX [IX_Customers_TenantId_Phone] ON [ops].[Customers] ([TenantId], [Phone]);
END;

IF NOT EXISTS (
    SELECT * FROM [ops].[__EFMigrationsHistory]
    WHERE [MigrationId] = N'20261018132848_Customers'
)
BEGIN
    CREATE INDEX [IX_CustomerSessions_CustomerId] ON [ops].[CustomerSessions] ([CustomerId]);
END;

IF NOT EXISTS (
    SELECT * FROM [ops].[__EFMigrationsHistory]
    WHERE [MigrationId] = N'20261018132848_Customers'
)
BEGIN
    CREATE INDEX [IX_CustomerSessions_TenantId] ON [ops].[CustomerSessions] ([TenantId]);
END;

IF NOT EXISTS (
    SELECT * FROM [ops].[__EFMigrationsHistory]
    WHERE [MigrationId] = N'20261018132848_Customers'
)
BEGIN
    CREATE INDEX [IX_CustomerSessions_TenantId_CustomerId_EndedUtc] ON [ops].[CustomerSessions] ([TenantId], [CustomerId], [EndedUtc]);
END;

IF NOT EXISTS (
    SELECT * FROM [ops].[__EFMigrationsHistory]
    WHERE [MigrationId] = N'20261018132848_Customers'
)
BEGIN
    CREATE UNIQUE INDEX [IX_CustomerSessions_TokenHash] ON [ops].[CustomerSessions] ([TokenHash]);
END;

IF NOT EXISTS (
    SELECT * FROM [ops].[__EFMigrationsHistory]
    WHERE [MigrationId] = N'20261018132848_Customers'
)
BEGIN
    CREATE INDEX [IX_CustomerTokens_CustomerId] ON [ops].[CustomerTokens] ([CustomerId]);
END;

IF NOT EXISTS (
    SELECT * FROM [ops].[__EFMigrationsHistory]
    WHERE [MigrationId] = N'20261018132848_Customers'
)
BEGIN
    CREATE INDEX [IX_CustomerTokens_TenantId] ON [ops].[CustomerTokens] ([TenantId]);
END;

IF NOT EXISTS (
    SELECT * FROM [ops].[__EFMigrationsHistory]
    WHERE [MigrationId] = N'20261018132848_Customers'
)
BEGIN
    CREATE INDEX [IX_CustomerTokens_TenantId_CustomerId_Purpose] ON [ops].[CustomerTokens] ([TenantId], [CustomerId], [Purpose]);
END;

IF NOT EXISTS (
    SELECT * FROM [ops].[__EFMigrationsHistory]
    WHERE [MigrationId] = N'20261018132848_Customers'
)
BEGIN
    CREATE UNIQUE INDEX [IX_CustomerTokens_TokenHash] ON [ops].[CustomerTokens] ([TokenHash]);
END;

IF NOT EXISTS (
    SELECT * FROM [ops].[__EFMigrationsHistory]
    WHERE [MigrationId] = N'20261018132848_Customers'
)
BEGIN
    INSERT INTO [ops].[__EFMigrationsHistory] ([MigrationId], [ProductVersion])
    VALUES (N'20261018132848_Customers', N'10.0.15');
END;

COMMIT;
GO

BEGIN TRANSACTION;
IF NOT EXISTS (
    SELECT * FROM [ops].[__EFMigrationsHistory]
    WHERE [MigrationId] = N'20261018191409_CustomersSelfService'
)
BEGIN
    DECLARE @var1 nvarchar(max);
    SELECT @var1 = QUOTENAME([d].[name])
    FROM [sys].[default_constraints] [d]
    INNER JOIN [sys].[columns] [c] ON [d].[parent_column_id] = [c].[column_id] AND [d].[parent_object_id] = [c].[object_id]
    WHERE ([d].[parent_object_id] = OBJECT_ID(N'[ops].[Customers]') AND [c].[name] = N'CreatedByUserId');
    IF @var1 IS NOT NULL EXEC(N'ALTER TABLE [ops].[Customers] DROP CONSTRAINT ' + @var1 + ';');
    ALTER TABLE [ops].[Customers] DROP COLUMN [CreatedByUserId];
END;

IF NOT EXISTS (
    SELECT * FROM [ops].[__EFMigrationsHistory]
    WHERE [MigrationId] = N'20261018191409_CustomersSelfService'
)
BEGIN
    INSERT INTO [ops].[__EFMigrationsHistory] ([MigrationId], [ProductVersion])
    VALUES (N'20261018191409_CustomersSelfService', N'10.0.15');
END;

COMMIT;
GO

BEGIN TRANSACTION;
IF NOT EXISTS (
    SELECT * FROM [ops].[__EFMigrationsHistory]
    WHERE [MigrationId] = N'20261018205702_TrackingCore'
)
BEGIN
    ALTER TABLE [ops].[Customers] ADD CONSTRAINT [AK_Customers_TenantId_Id] UNIQUE ([TenantId], [Id]);
END;

IF NOT EXISTS (
    SELECT * FROM [ops].[__EFMigrationsHistory]
    WHERE [MigrationId] = N'20261018205702_TrackingCore'
)
BEGIN
    CREATE TABLE [ops].[Parcels] (
        [Id] uniqueidentifier NOT NULL,
        [CustomerId] uniqueidentifier NULL,
        [Milestone] int NULL,
        [Flags] int NOT NULL,
        [HoldReasons] int NOT NULL,
        [LastEventUtc] datetimeoffset NULL,
        [RowVersion] rowversion NULL,
        [CreatedUtc] datetimeoffset NOT NULL,
        [LastModifiedUtc] datetimeoffset NULL,
        [TenantId] uniqueidentifier NOT NULL,
        CONSTRAINT [PK_Parcels] PRIMARY KEY ([Id]),
        CONSTRAINT [FK_Parcels_Customers_TenantId_CustomerId] FOREIGN KEY ([TenantId], [CustomerId]) REFERENCES [ops].[Customers] ([TenantId], [Id]) ON DELETE NO ACTION
    );
END;

IF NOT EXISTS (
    SELECT * FROM [ops].[__EFMigrationsHistory]
    WHERE [MigrationId] = N'20261018205702_TrackingCore'
)
BEGIN
    CREATE TABLE [ops].[TrackingEvents] (
        [Id] uniqueidentifier NOT NULL,
        [SubjectKind] int NOT NULL,
        [SubjectId] uniqueidentifier NOT NULL,
        [Code] varchar(100) NOT NULL,
        [ArgumentsJson] nvarchar(2000) NULL,
        [OccurredUtc] datetimeoffset NOT NULL,
        [TimeZone] varchar(64) NULL,
        [LocationCode] varchar(32) NULL,
        [Actor] int NOT NULL,
        [ActorUserId] uniqueidentifier NULL,
        [DeviceId] uniqueidentifier NULL,
        [Source] int NOT NULL,
        [Visibility] int NOT NULL,
        [IdempotencyKey] varchar(100) NOT NULL,
        [VoidsEventId] uniqueidentifier NULL,
        [Note] nvarchar(500) NULL,
        [CreatedUtc] datetimeoffset NOT NULL,
        [LastModifiedUtc] datetimeoffset NULL,
        [TenantId] uniqueidentifier NOT NULL,
        CONSTRAINT [PK_TrackingEvents] PRIMARY KEY ([Id])
    );
END;

IF NOT EXISTS (
    SELECT * FROM [ops].[__EFMigrationsHistory]
    WHERE [MigrationId] = N'20261018205702_TrackingCore'
)
BEGIN
    CREATE INDEX [IX_Parcels_TenantId] ON [ops].[Parcels] ([TenantId]);
END;

IF NOT EXISTS (
    SELECT * FROM [ops].[__EFMigrationsHistory]
    WHERE [MigrationId] = N'20261018205702_TrackingCore'
)
BEGIN
    CREATE INDEX [IX_Parcels_TenantId_CustomerId] ON [ops].[Parcels] ([TenantId], [CustomerId]);
END;

IF NOT EXISTS (
    SELECT * FROM [ops].[__EFMigrationsHistory]
    WHERE [MigrationId] = N'20261018205702_TrackingCore'
)
BEGIN
    CREATE INDEX [IX_Parcels_TenantId_Milestone] ON [ops].[Parcels] ([TenantId], [Milestone]);
END;

IF NOT EXISTS (
    SELECT * FROM [ops].[__EFMigrationsHistory]
    WHERE [MigrationId] = N'20261018205702_TrackingCore'
)
BEGIN
    CREATE INDEX [IX_TrackingEvents_TenantId] ON [ops].[TrackingEvents] ([TenantId]);
END;

IF NOT EXISTS (
    SELECT * FROM [ops].[__EFMigrationsHistory]
    WHERE [MigrationId] = N'20261018205702_TrackingCore'
)
BEGIN
    CREATE UNIQUE INDEX [IX_TrackingEvents_TenantId_IdempotencyKey] ON [ops].[TrackingEvents] ([TenantId], [IdempotencyKey]);
END;

IF NOT EXISTS (
    SELECT * FROM [ops].[__EFMigrationsHistory]
    WHERE [MigrationId] = N'20261018205702_TrackingCore'
)
BEGIN
    CREATE INDEX [IX_TrackingEvents_TenantId_SubjectKind_SubjectId_OccurredUtc] ON [ops].[TrackingEvents] ([TenantId], [SubjectKind], [SubjectId], [OccurredUtc]);
END;

IF NOT EXISTS (
    SELECT * FROM [ops].[__EFMigrationsHistory]
    WHERE [MigrationId] = N'20261018205702_TrackingCore'
)
BEGIN
    EXEC(N'CREATE UNIQUE INDEX [IX_TrackingEvents_TenantId_VoidsEventId] ON [ops].[TrackingEvents] ([TenantId], [VoidsEventId]) WHERE [VoidsEventId] IS NOT NULL');
END;

IF NOT EXISTS (
    SELECT * FROM [ops].[__EFMigrationsHistory]
    WHERE [MigrationId] = N'20261018205702_TrackingCore'
)
BEGIN
    INSERT INTO [ops].[__EFMigrationsHistory] ([MigrationId], [ProductVersion])
    VALUES (N'20261018205702_TrackingCore', N'10.0.15');
END;

COMMIT;
GO

BEGIN TRANSACTION;
IF NOT EXISTS (
    SELECT * FROM [ops].[__EFMigrationsHistory]
    WHERE [MigrationId] = N'20261018220715_Receiving'
)
BEGIN
    ALTER TABLE [ops].[TenantSettings] ADD [ParcelPrefix] varchar(6) NOT NULL DEFAULT 'PK';
END;

IF NOT EXISTS (
    SELECT * FROM [ops].[__EFMigrationsHistory]
    WHERE [MigrationId] = N'20261018220715_Receiving'
)
BEGIN
    ALTER TABLE [ops].[Parcels] ADD [Carrier] nvarchar(40) NULL;
END;

IF NOT EXISTS (
    SELECT * FROM [ops].[__EFMigrationsHistory]
    WHERE [MigrationId] = N'20261018220715_Receiving'
)
BEGIN
    ALTER TABLE [ops].[Parcels] ADD [CarrierTrackingNumber] varchar(40) NULL;
END;

IF NOT EXISTS (
    SELECT * FROM [ops].[__EFMigrationsHistory]
    WHERE [MigrationId] = N'20261018220715_Receiving'
)
BEGIN
    ALTER TABLE [ops].[Parcels] ADD [CurrencyCode] varchar(3) NULL;
END;

IF NOT EXISTS (
    SELECT * FROM [ops].[__EFMigrationsHistory]
    WHERE [MigrationId] = N'20261018220715_Receiving'
)
BEGIN
    ALTER TABLE [ops].[Parcels] ADD [DeclaredContents] nvarchar(300) NULL;
END;

IF NOT EXISTS (
    SELECT * FROM [ops].[__EFMigrationsHistory]
    WHERE [MigrationId] = N'20261018220715_Receiving'
)
BEGIN
    ALTER TABLE [ops].[Parcels] ADD [DeclaredValue] decimal(12,2) NULL;
END;

IF NOT EXISTS (
    SELECT * FROM [ops].[__EFMigrationsHistory]
    WHERE [MigrationId] = N'20261018220715_Receiving'
)
BEGIN
    ALTER TABLE [ops].[Parcels] ADD [HeightCm] decimal(7,1) NULL;
END;

IF NOT EXISTS (
    SELECT * FROM [ops].[__EFMigrationsHistory]
    WHERE [MigrationId] = N'20261018220715_Receiving'
)
BEGIN
    ALTER TABLE [ops].[Parcels] ADD [LengthCm] decimal(7,1) NULL;
END;

IF NOT EXISTS (
    SELECT * FROM [ops].[__EFMigrationsHistory]
    WHERE [MigrationId] = N'20261018220715_Receiving'
)
BEGIN
    ALTER TABLE [ops].[Parcels] ADD [Number] varchar(20) NULL;
END;

IF NOT EXISTS (
    SELECT * FROM [ops].[__EFMigrationsHistory]
    WHERE [MigrationId] = N'20261018220715_Receiving'
)
BEGIN
    ALTER TABLE [ops].[Parcels] ADD [OriginKey] varchar(80) NULL;
END;

IF NOT EXISTS (
    SELECT * FROM [ops].[__EFMigrationsHistory]
    WHERE [MigrationId] = N'20261018220715_Receiving'
)
BEGIN
    ALTER TABLE [ops].[Parcels] ADD [PreAlertId] uniqueidentifier NULL;
END;

IF NOT EXISTS (
    SELECT * FROM [ops].[__EFMigrationsHistory]
    WHERE [MigrationId] = N'20261018220715_Receiving'
)
BEGIN
    ALTER TABLE [ops].[Parcels] ADD [ShipmentId] uniqueidentifier NULL;
END;

IF NOT EXISTS (
    SELECT * FROM [ops].[__EFMigrationsHistory]
    WHERE [MigrationId] = N'20261018220715_Receiving'
)
BEGIN
    ALTER TABLE [ops].[Parcels] ADD [StorageLocationId] uniqueidentifier NULL;
END;

IF NOT EXISTS (
    SELECT * FROM [ops].[__EFMigrationsHistory]
    WHERE [MigrationId] = N'20261018220715_Receiving'
)
BEGIN
    ALTER TABLE [ops].[Parcels] ADD [WarehouseId] uniqueidentifier NULL;
END;

IF NOT EXISTS (
    SELECT * FROM [ops].[__EFMigrationsHistory]
    WHERE [MigrationId] = N'20261018220715_Receiving'
)
BEGIN
    ALTER TABLE [ops].[Parcels] ADD [WeightKg] decimal(9,3) NULL;
END;

IF NOT EXISTS (
    SELECT * FROM [ops].[__EFMigrationsHistory]
    WHERE [MigrationId] = N'20261018220715_Receiving'
)
BEGIN
    ALTER TABLE [ops].[Parcels] ADD [WidthCm] decimal(7,1) NULL;
END;

IF NOT EXISTS (
    SELECT * FROM [ops].[__EFMigrationsHistory]
    WHERE [MigrationId] = N'20261018220715_Receiving'
)
BEGIN
    CREATE TABLE [ops].[ParcelPhotos] (
        [Id] uniqueidentifier NOT NULL,
        [ParcelId] uniqueidentifier NOT NULL,
        [Kind] varchar(20) NOT NULL,
        [StorageKey] varchar(200) NOT NULL,
        [ContentType] varchar(50) NOT NULL,
        [SizeBytes] int NOT NULL,
        [Sha256] varchar(64) NOT NULL,
        [TakenByUserId] uniqueidentifier NULL,
        [CreatedUtc] datetimeoffset NOT NULL,
        [LastModifiedUtc] datetimeoffset NULL,
        [TenantId] uniqueidentifier NOT NULL,
        CONSTRAINT [PK_ParcelPhotos] PRIMARY KEY ([Id]),
        CONSTRAINT [FK_ParcelPhotos_Parcels_ParcelId] FOREIGN KEY ([ParcelId]) REFERENCES [ops].[Parcels] ([Id]) ON DELETE NO ACTION
    );
END;

IF NOT EXISTS (
    SELECT * FROM [ops].[__EFMigrationsHistory]
    WHERE [MigrationId] = N'20261018220715_Receiving'
)
BEGIN
    CREATE TABLE [ops].[PreAlerts] (
        [Id] uniqueidentifier NOT NULL,
        [CustomerId] uniqueidentifier NOT NULL,
        [Carrier] nvarchar(40) NOT NULL,
        [TrackingNumber] varchar(40) NOT NULL,
        [Store] nvarchar(100) NULL,
        [Contents] nvarchar(300) NOT NULL,
        [DeclaredValue] decimal(12,2) NOT NULL,
        [CurrencyCode] varchar(3) NOT NULL,
        [ExpectedDate] date NULL,
        [Status] int NOT NULL,
        [ParcelId] uniqueidentifier NULL,
        [RowVersion] rowversion NULL,
        [CreatedUtc] datetimeoffset NOT NULL,
        [LastModifiedUtc] datetimeoffset NULL,
        [TenantId] uniqueidentifier NOT NULL,
        CONSTRAINT [PK_PreAlerts] PRIMARY KEY ([Id]),
        CONSTRAINT [FK_PreAlerts_Customers_TenantId_CustomerId] FOREIGN KEY ([TenantId], [CustomerId]) REFERENCES [ops].[Customers] ([TenantId], [Id]) ON DELETE NO ACTION
    );
END;

IF NOT EXISTS (
    SELECT * FROM [ops].[__EFMigrationsHistory]
    WHERE [MigrationId] = N'20261018220715_Receiving'
)
BEGIN
    CREATE TABLE [ops].[Shipments] (
        [Id] uniqueidentifier NOT NULL,
        [CustomerId] uniqueidentifier NOT NULL,
        [OriginWarehouseId] uniqueidentifier NOT NULL,
        [Status] int NOT NULL,
        [RowVersion] rowversion NULL,
        [CreatedUtc] datetimeoffset NOT NULL,
        [LastModifiedUtc] datetimeoffset NULL,
        [TenantId] uniqueidentifier NOT NULL,
        CONSTRAINT [PK_Shipments] PRIMARY KEY ([Id]),
        CONSTRAINT [FK_Shipments_Customers_TenantId_CustomerId] FOREIGN KEY ([TenantId], [CustomerId]) REFERENCES [ops].[Customers] ([TenantId], [Id]) ON DELETE NO ACTION
    );
END;

IF NOT EXISTS (
    SELECT * FROM [ops].[__EFMigrationsHistory]
    WHERE [MigrationId] = N'20261018220715_Receiving'
)
BEGIN
    CREATE TABLE [ops].[StorageLocations] (
        [Id] uniqueidentifier NOT NULL,
        [WarehouseId] uniqueidentifier NOT NULL,
        [Code] varchar(20) NOT NULL,
        [Zone] int NOT NULL,
        [IsActive] bit NOT NULL,
        [CreatedUtc] datetimeoffset NOT NULL,
        [LastModifiedUtc] datetimeoffset NULL,
        [TenantId] uniqueidentifier NOT NULL,
        CONSTRAINT [PK_StorageLocations] PRIMARY KEY ([Id]),
        CONSTRAINT [FK_StorageLocations_Warehouses_WarehouseId] FOREIGN KEY ([WarehouseId]) REFERENCES [ops].[Warehouses] ([Id]) ON DELETE NO ACTION
    );
END;

IF NOT EXISTS (
    SELECT * FROM [ops].[__EFMigrationsHistory]
    WHERE [MigrationId] = N'20261018220715_Receiving'
)
BEGIN
    CREATE TABLE [ops].[WarehouseReceipts] (
        [Id] uniqueidentifier NOT NULL,
        [Number] varchar(20) NOT NULL,
        [WarehouseId] uniqueidentifier NOT NULL,
        [ParcelId] uniqueidentifier NOT NULL,
        [ReceivedByUserId] uniqueidentifier NOT NULL,
        [Condition] varchar(30) NOT NULL,
        [CreatedUtc] datetimeoffset NOT NULL,
        [LastModifiedUtc] datetimeoffset NULL,
        [TenantId] uniqueidentifier NOT NULL,
        CONSTRAINT [PK_WarehouseReceipts] PRIMARY KEY ([Id]),
        CONSTRAINT [FK_WarehouseReceipts_Parcels_ParcelId] FOREIGN KEY ([ParcelId]) REFERENCES [ops].[Parcels] ([Id]) ON DELETE NO ACTION
    );
END;

IF NOT EXISTS (
    SELECT * FROM [ops].[__EFMigrationsHistory]
    WHERE [MigrationId] = N'20261018220715_Receiving'
)
BEGIN
    CREATE INDEX [IX_Parcels_PreAlertId] ON [ops].[Parcels] ([PreAlertId]);
END;

IF NOT EXISTS (
    SELECT * FROM [ops].[__EFMigrationsHistory]
    WHERE [MigrationId] = N'20261018220715_Receiving'
)
BEGIN
    CREATE INDEX [IX_Parcels_ShipmentId] ON [ops].[Parcels] ([ShipmentId]);
END;

IF NOT EXISTS (
    SELECT * FROM [ops].[__EFMigrationsHistory]
    WHERE [MigrationId] = N'20261018220715_Receiving'
)
BEGIN
    CREATE INDEX [IX_Parcels_StorageLocationId] ON [ops].[Parcels] ([StorageLocationId]);
END;

IF NOT EXISTS (
    SELECT * FROM [ops].[__EFMigrationsHistory]
    WHERE [MigrationId] = N'20261018220715_Receiving'
)
BEGIN
    EXEC(N'CREATE UNIQUE INDEX [IX_Parcels_TenantId_Number] ON [ops].[Parcels] ([TenantId], [Number]) WHERE [Number] IS NOT NULL');
END;

IF NOT EXISTS (
    SELECT * FROM [ops].[__EFMigrationsHistory]
    WHERE [MigrationId] = N'20261018220715_Receiving'
)
BEGIN
    EXEC(N'CREATE UNIQUE INDEX [IX_Parcels_TenantId_OriginKey] ON [ops].[Parcels] ([TenantId], [OriginKey]) WHERE [OriginKey] IS NOT NULL');
END;

IF NOT EXISTS (
    SELECT * FROM [ops].[__EFMigrationsHistory]
    WHERE [MigrationId] = N'20261018220715_Receiving'
)
BEGIN
    CREATE INDEX [IX_Parcels_TenantId_ShipmentId] ON [ops].[Parcels] ([TenantId], [ShipmentId]);
END;

IF NOT EXISTS (
    SELECT * FROM [ops].[__EFMigrationsHistory]
    WHERE [MigrationId] = N'20261018220715_Receiving'
)
BEGIN
    CREATE INDEX [IX_Parcels_TenantId_WarehouseId_CarrierTrackingNumber] ON [ops].[Parcels] ([TenantId], [WarehouseId], [CarrierTrackingNumber]);
END;

IF NOT EXISTS (
    SELECT * FROM [ops].[__EFMigrationsHistory]
    WHERE [MigrationId] = N'20261018220715_Receiving'
)
BEGIN
    CREATE INDEX [IX_Parcels_WarehouseId] ON [ops].[Parcels] ([WarehouseId]);
END;

IF NOT EXISTS (
    SELECT * FROM [ops].[__EFMigrationsHistory]
    WHERE [MigrationId] = N'20261018220715_Receiving'
)
BEGIN
    CREATE INDEX [IX_ParcelPhotos_ParcelId] ON [ops].[ParcelPhotos] ([ParcelId]);
END;

IF NOT EXISTS (
    SELECT * FROM [ops].[__EFMigrationsHistory]
    WHERE [MigrationId] = N'20261018220715_Receiving'
)
BEGIN
    CREATE INDEX [IX_ParcelPhotos_TenantId] ON [ops].[ParcelPhotos] ([TenantId]);
END;

IF NOT EXISTS (
    SELECT * FROM [ops].[__EFMigrationsHistory]
    WHERE [MigrationId] = N'20261018220715_Receiving'
)
BEGIN
    CREATE INDEX [IX_ParcelPhotos_TenantId_ParcelId] ON [ops].[ParcelPhotos] ([TenantId], [ParcelId]);
END;

IF NOT EXISTS (
    SELECT * FROM [ops].[__EFMigrationsHistory]
    WHERE [MigrationId] = N'20261018220715_Receiving'
)
BEGIN
    CREATE INDEX [IX_PreAlerts_TenantId] ON [ops].[PreAlerts] ([TenantId]);
END;

IF NOT EXISTS (
    SELECT * FROM [ops].[__EFMigrationsHistory]
    WHERE [MigrationId] = N'20261018220715_Receiving'
)
BEGIN
    CREATE INDEX [IX_PreAlerts_TenantId_CustomerId] ON [ops].[PreAlerts] ([TenantId], [CustomerId]);
END;

IF NOT EXISTS (
    SELECT * FROM [ops].[__EFMigrationsHistory]
    WHERE [MigrationId] = N'20261018220715_Receiving'
)
BEGIN
    EXEC(N'CREATE UNIQUE INDEX [IX_PreAlerts_TenantId_CustomerId_TrackingNumber] ON [ops].[PreAlerts] ([TenantId], [CustomerId], [TrackingNumber]) WHERE [Status] = 0');
END;

IF NOT EXISTS (
    SELECT * FROM [ops].[__EFMigrationsHistory]
    WHERE [MigrationId] = N'20261018220715_Receiving'
)
BEGIN
    CREATE INDEX [IX_PreAlerts_TenantId_TrackingNumber_Status] ON [ops].[PreAlerts] ([TenantId], [TrackingNumber], [Status]);
END;

IF NOT EXISTS (
    SELECT * FROM [ops].[__EFMigrationsHistory]
    WHERE [MigrationId] = N'20261018220715_Receiving'
)
BEGIN
    CREATE INDEX [IX_Shipments_TenantId] ON [ops].[Shipments] ([TenantId]);
END;

IF NOT EXISTS (
    SELECT * FROM [ops].[__EFMigrationsHistory]
    WHERE [MigrationId] = N'20261018220715_Receiving'
)
BEGIN
    EXEC(N'CREATE UNIQUE INDEX [IX_Shipments_TenantId_CustomerId_OriginWarehouseId] ON [ops].[Shipments] ([TenantId], [CustomerId], [OriginWarehouseId]) WHERE [Status] = 0');
END;

IF NOT EXISTS (
    SELECT * FROM [ops].[__EFMigrationsHistory]
    WHERE [MigrationId] = N'20261018220715_Receiving'
)
BEGIN
    CREATE INDEX [IX_StorageLocations_TenantId] ON [ops].[StorageLocations] ([TenantId]);
END;

IF NOT EXISTS (
    SELECT * FROM [ops].[__EFMigrationsHistory]
    WHERE [MigrationId] = N'20261018220715_Receiving'
)
BEGIN
    CREATE UNIQUE INDEX [IX_StorageLocations_TenantId_WarehouseId_Code] ON [ops].[StorageLocations] ([TenantId], [WarehouseId], [Code]);
END;

IF NOT EXISTS (
    SELECT * FROM [ops].[__EFMigrationsHistory]
    WHERE [MigrationId] = N'20261018220715_Receiving'
)
BEGIN
    CREATE INDEX [IX_StorageLocations_WarehouseId] ON [ops].[StorageLocations] ([WarehouseId]);
END;

IF NOT EXISTS (
    SELECT * FROM [ops].[__EFMigrationsHistory]
    WHERE [MigrationId] = N'20261018220715_Receiving'
)
BEGIN
    CREATE INDEX [IX_WarehouseReceipts_ParcelId] ON [ops].[WarehouseReceipts] ([ParcelId]);
END;

IF NOT EXISTS (
    SELECT * FROM [ops].[__EFMigrationsHistory]
    WHERE [MigrationId] = N'20261018220715_Receiving'
)
BEGIN
    CREATE INDEX [IX_WarehouseReceipts_TenantId] ON [ops].[WarehouseReceipts] ([TenantId]);
END;

IF NOT EXISTS (
    SELECT * FROM [ops].[__EFMigrationsHistory]
    WHERE [MigrationId] = N'20261018220715_Receiving'
)
BEGIN
    CREATE UNIQUE INDEX [IX_WarehouseReceipts_TenantId_Number] ON [ops].[WarehouseReceipts] ([TenantId], [Number]);
END;

IF NOT EXISTS (
    SELECT * FROM [ops].[__EFMigrationsHistory]
    WHERE [MigrationId] = N'20261018220715_Receiving'
)
BEGIN
    CREATE INDEX [IX_WarehouseReceipts_TenantId_ParcelId] ON [ops].[WarehouseReceipts] ([TenantId], [ParcelId]);
END;

IF NOT EXISTS (
    SELECT * FROM [ops].[__EFMigrationsHistory]
    WHERE [MigrationId] = N'20261018220715_Receiving'
)
BEGIN
    ALTER TABLE [ops].[Parcels] ADD CONSTRAINT [FK_Parcels_PreAlerts_PreAlertId] FOREIGN KEY ([PreAlertId]) REFERENCES [ops].[PreAlerts] ([Id]) ON DELETE NO ACTION;
END;

IF NOT EXISTS (
    SELECT * FROM [ops].[__EFMigrationsHistory]
    WHERE [MigrationId] = N'20261018220715_Receiving'
)
BEGIN
    ALTER TABLE [ops].[Parcels] ADD CONSTRAINT [FK_Parcels_Shipments_ShipmentId] FOREIGN KEY ([ShipmentId]) REFERENCES [ops].[Shipments] ([Id]) ON DELETE NO ACTION;
END;

IF NOT EXISTS (
    SELECT * FROM [ops].[__EFMigrationsHistory]
    WHERE [MigrationId] = N'20261018220715_Receiving'
)
BEGIN
    ALTER TABLE [ops].[Parcels] ADD CONSTRAINT [FK_Parcels_StorageLocations_StorageLocationId] FOREIGN KEY ([StorageLocationId]) REFERENCES [ops].[StorageLocations] ([Id]) ON DELETE NO ACTION;
END;

IF NOT EXISTS (
    SELECT * FROM [ops].[__EFMigrationsHistory]
    WHERE [MigrationId] = N'20261018220715_Receiving'
)
BEGIN
    ALTER TABLE [ops].[Parcels] ADD CONSTRAINT [FK_Parcels_Warehouses_WarehouseId] FOREIGN KEY ([WarehouseId]) REFERENCES [ops].[Warehouses] ([Id]) ON DELETE NO ACTION;
END;

IF NOT EXISTS (
    SELECT * FROM [ops].[__EFMigrationsHistory]
    WHERE [MigrationId] = N'20261018220715_Receiving'
)
BEGIN
    INSERT INTO [ops].[__EFMigrationsHistory] ([MigrationId], [ProductVersion])
    VALUES (N'20261018220715_Receiving', N'10.0.15');
END;

COMMIT;
GO

BEGIN TRANSACTION;
IF NOT EXISTS (
    SELECT * FROM [ops].[__EFMigrationsHistory]
    WHERE [MigrationId] = N'20261018231727_ReceivingStations'
)
BEGIN
    DELETE FROM [ops].[WarehouseReceipts];
END;

IF NOT EXISTS (
    SELECT * FROM [ops].[__EFMigrationsHistory]
    WHERE [MigrationId] = N'20261018231727_ReceivingStations'
)
BEGIN
    ALTER TABLE [ops].[WarehouseReceipts] DROP CONSTRAINT [FK_WarehouseReceipts_Parcels_ParcelId];
END;

IF NOT EXISTS (
    SELECT * FROM [ops].[__EFMigrationsHistory]
    WHERE [MigrationId] = N'20261018231727_ReceivingStations'
)
BEGIN
    DROP INDEX [IX_WarehouseReceipts_ParcelId] ON [ops].[WarehouseReceipts];
END;

IF NOT EXISTS (
    SELECT * FROM [ops].[__EFMigrationsHistory]
    WHERE [MigrationId] = N'20261018231727_ReceivingStations'
)
BEGIN
    DROP INDEX [IX_WarehouseReceipts_TenantId_ParcelId] ON [ops].[WarehouseReceipts];
END;

IF NOT EXISTS (
    SELECT * FROM [ops].[__EFMigrationsHistory]
    WHERE [MigrationId] = N'20261018231727_ReceivingStations'
)
BEGIN
    DECLARE @var2 nvarchar(max);
    SELECT @var2 = QUOTENAME([d].[name])
    FROM [sys].[default_constraints] [d]
    INNER JOIN [sys].[columns] [c] ON [d].[parent_column_id] = [c].[column_id] AND [d].[parent_object_id] = [c].[object_id]
    WHERE ([d].[parent_object_id] = OBJECT_ID(N'[ops].[WarehouseReceipts]') AND [c].[name] = N'Condition');
    IF @var2 IS NOT NULL EXEC(N'ALTER TABLE [ops].[WarehouseReceipts] DROP CONSTRAINT ' + @var2 + ';');
    ALTER TABLE [ops].[WarehouseReceipts] DROP COLUMN [Condition];
END;

IF NOT EXISTS (
    SELECT * FROM [ops].[__EFMigrationsHistory]
    WHERE [MigrationId] = N'20261018231727_ReceivingStations'
)
BEGIN
    EXEC sp_rename N'[ops].[WarehouseReceipts].[ParcelId]', N'DeliveryId', 'COLUMN';
END;

IF NOT EXISTS (
    SELECT * FROM [ops].[__EFMigrationsHistory]
    WHERE [MigrationId] = N'20261018231727_ReceivingStations'
)
BEGIN
    ALTER TABLE [ops].[WarehouseReceipts] ADD [Carrier] nvarchar(40) NULL;
END;

IF NOT EXISTS (
    SELECT * FROM [ops].[__EFMigrationsHistory]
    WHERE [MigrationId] = N'20261018231727_ReceivingStations'
)
BEGIN
    ALTER TABLE [ops].[WarehouseReceipts] ADD [DamagedCount] int NOT NULL DEFAULT 0;
END;

IF NOT EXISTS (
    SELECT * FROM [ops].[__EFMigrationsHistory]
    WHERE [MigrationId] = N'20261018231727_ReceivingStations'
)
BEGIN
    ALTER TABLE [ops].[WarehouseReceipts] ADD [OpenedUtc] datetimeoffset NOT NULL DEFAULT '0001-01-01T00:00:00.0000000+00:00';
END;

IF NOT EXISTS (
    SELECT * FROM [ops].[__EFMigrationsHistory]
    WHERE [MigrationId] = N'20261018231727_ReceivingStations'
)
BEGIN
    ALTER TABLE [ops].[WarehouseReceipts] ADD [PieceCount] int NOT NULL DEFAULT 0;
END;

IF NOT EXISTS (
    SELECT * FROM [ops].[__EFMigrationsHistory]
    WHERE [MigrationId] = N'20261018231727_ReceivingStations'
)
BEGIN
    ALTER TABLE [ops].[Parcels] ADD [ArrivedDamaged] bit NOT NULL DEFAULT CAST(0 AS bit);
END;

IF NOT EXISTS (
    SELECT * FROM [ops].[__EFMigrationsHistory]
    WHERE [MigrationId] = N'20261018231727_ReceivingStations'
)
BEGIN
    ALTER TABLE [ops].[Parcels] ADD [DeliveryId] uniqueidentifier NULL;
END;

IF NOT EXISTS (
    SELECT * FROM [ops].[__EFMigrationsHistory]
    WHERE [MigrationId] = N'20261018231727_ReceivingStations'
)
BEGIN
    CREATE TABLE [ops].[InboundDeliveries] (
        [Id] uniqueidentifier NOT NULL,
        [WarehouseId] uniqueidentifier NOT NULL,
        [Carrier] nvarchar(40) NULL,
        [OpenedByUserId] uniqueidentifier NOT NULL,
        [Status] int NOT NULL,
        [ClosedUtc] datetimeoffset NULL,
        [ReceiptId] uniqueidentifier NULL,
        [OpenKey] varchar(60) NULL,
        [RowVersion] rowversion NULL,
        [CreatedUtc] datetimeoffset NOT NULL,
        [LastModifiedUtc] datetimeoffset NULL,
        [TenantId] uniqueidentifier NOT NULL,
        CONSTRAINT [PK_InboundDeliveries] PRIMARY KEY ([Id]),
        CONSTRAINT [FK_InboundDeliveries_Warehouses_WarehouseId] FOREIGN KEY ([WarehouseId]) REFERENCES [ops].[Warehouses] ([Id]) ON DELETE NO ACTION
    );
END;

IF NOT EXISTS (
    SELECT * FROM [ops].[__EFMigrationsHistory]
    WHERE [MigrationId] = N'20261018231727_ReceivingStations'
)
BEGIN
    CREATE TABLE [ops].[LabelPrinters] (
        [Id] uniqueidentifier NOT NULL,
        [WarehouseId] uniqueidentifier NOT NULL,
        [Name] nvarchar(60) NOT NULL,
        [Connection] int NOT NULL,
        [Address] nvarchar(120) NOT NULL,
        [Dpi] int NOT NULL,
        [IsActive] bit NOT NULL,
        [CreatedUtc] datetimeoffset NOT NULL,
        [LastModifiedUtc] datetimeoffset NULL,
        [TenantId] uniqueidentifier NOT NULL,
        CONSTRAINT [PK_LabelPrinters] PRIMARY KEY ([Id]),
        CONSTRAINT [FK_LabelPrinters_Warehouses_WarehouseId] FOREIGN KEY ([WarehouseId]) REFERENCES [ops].[Warehouses] ([Id]) ON DELETE NO ACTION
    );
END;

IF NOT EXISTS (
    SELECT * FROM [ops].[__EFMigrationsHistory]
    WHERE [MigrationId] = N'20261018231727_ReceivingStations'
)
BEGIN
    CREATE TABLE [ops].[PrintAgents] (
        [Id] uniqueidentifier NOT NULL,
        [WarehouseId] uniqueidentifier NOT NULL,
        [Name] nvarchar(60) NOT NULL,
        [KeyHash] varchar(128) NOT NULL,
        [IsActive] bit NOT NULL,
        [LastSeenUtc] datetimeoffset NULL,
        [CreatedUtc] datetimeoffset NOT NULL,
        [LastModifiedUtc] datetimeoffset NULL,
        [TenantId] uniqueidentifier NOT NULL,
        CONSTRAINT [PK_PrintAgents] PRIMARY KEY ([Id]),
        CONSTRAINT [FK_PrintAgents_Warehouses_WarehouseId] FOREIGN KEY ([WarehouseId]) REFERENCES [ops].[Warehouses] ([Id]) ON DELETE NO ACTION
    );
END;

IF NOT EXISTS (
    SELECT * FROM [ops].[__EFMigrationsHistory]
    WHERE [MigrationId] = N'20261018231727_ReceivingStations'
)
BEGIN
    CREATE TABLE [ops].[PrintJobs] (
        [Id] uniqueidentifier NOT NULL,
        [PrinterId] uniqueidentifier NOT NULL,
        [WarehouseId] uniqueidentifier NOT NULL,
        [Payload] varchar(4000) NOT NULL,
        [Status] int NOT NULL,
        [Attempts] int NOT NULL,
        [TakenUtc] datetimeoffset NULL,
        [FinishedUtc] datetimeoffset NULL,
        [ErrorCode] varchar(60) NULL,
        [RowVersion] rowversion NULL,
        [CreatedUtc] datetimeoffset NOT NULL,
        [LastModifiedUtc] datetimeoffset NULL,
        [TenantId] uniqueidentifier NOT NULL,
        CONSTRAINT [PK_PrintJobs] PRIMARY KEY ([Id]),
        CONSTRAINT [FK_PrintJobs_LabelPrinters_PrinterId] FOREIGN KEY ([PrinterId]) REFERENCES [ops].[LabelPrinters] ([Id]) ON DELETE NO ACTION
    );
END;

IF NOT EXISTS (
    SELECT * FROM [ops].[__EFMigrationsHistory]
    WHERE [MigrationId] = N'20261018231727_ReceivingStations'
)
BEGIN
    CREATE UNIQUE INDEX [IX_WarehouseReceipts_DeliveryId] ON [ops].[WarehouseReceipts] ([DeliveryId]);
END;

IF NOT EXISTS (
    SELECT * FROM [ops].[__EFMigrationsHistory]
    WHERE [MigrationId] = N'20261018231727_ReceivingStations'
)
BEGIN
    CREATE INDEX [IX_WarehouseReceipts_TenantId_WarehouseId_CreatedUtc] ON [ops].[WarehouseReceipts] ([TenantId], [WarehouseId], [CreatedUtc]);
END;

IF NOT EXISTS (
    SELECT * FROM [ops].[__EFMigrationsHistory]
    WHERE [MigrationId] = N'20261018231727_ReceivingStations'
)
BEGIN
    CREATE INDEX [IX_Parcels_DeliveryId] ON [ops].[Parcels] ([DeliveryId]);
END;

IF NOT EXISTS (
    SELECT * FROM [ops].[__EFMigrationsHistory]
    WHERE [MigrationId] = N'20261018231727_ReceivingStations'
)
BEGIN
    CREATE INDEX [IX_Parcels_TenantId_DeliveryId] ON [ops].[Parcels] ([TenantId], [DeliveryId]);
END;

IF NOT EXISTS (
    SELECT * FROM [ops].[__EFMigrationsHistory]
    WHERE [MigrationId] = N'20261018231727_ReceivingStations'
)
BEGIN
    CREATE INDEX [IX_InboundDeliveries_TenantId] ON [ops].[InboundDeliveries] ([TenantId]);
END;

IF NOT EXISTS (
    SELECT * FROM [ops].[__EFMigrationsHistory]
    WHERE [MigrationId] = N'20261018231727_ReceivingStations'
)
BEGIN
    EXEC(N'CREATE UNIQUE INDEX [IX_InboundDeliveries_TenantId_OpenKey] ON [ops].[InboundDeliveries] ([TenantId], [OpenKey]) WHERE [OpenKey] IS NOT NULL');
END;

IF NOT EXISTS (
    SELECT * FROM [ops].[__EFMigrationsHistory]
    WHERE [MigrationId] = N'20261018231727_ReceivingStations'
)
BEGIN
    CREATE INDEX [IX_InboundDeliveries_TenantId_WarehouseId_Status] ON [ops].[InboundDeliveries] ([TenantId], [WarehouseId], [Status]);
END;

IF NOT EXISTS (
    SELECT * FROM [ops].[__EFMigrationsHistory]
    WHERE [MigrationId] = N'20261018231727_ReceivingStations'
)
BEGIN
    CREATE INDEX [IX_InboundDeliveries_WarehouseId] ON [ops].[InboundDeliveries] ([WarehouseId]);
END;

IF NOT EXISTS (
    SELECT * FROM [ops].[__EFMigrationsHistory]
    WHERE [MigrationId] = N'20261018231727_ReceivingStations'
)
BEGIN
    CREATE INDEX [IX_LabelPrinters_TenantId] ON [ops].[LabelPrinters] ([TenantId]);
END;

IF NOT EXISTS (
    SELECT * FROM [ops].[__EFMigrationsHistory]
    WHERE [MigrationId] = N'20261018231727_ReceivingStations'
)
BEGIN
    CREATE INDEX [IX_LabelPrinters_TenantId_WarehouseId] ON [ops].[LabelPrinters] ([TenantId], [WarehouseId]);
END;

IF NOT EXISTS (
    SELECT * FROM [ops].[__EFMigrationsHistory]
    WHERE [MigrationId] = N'20261018231727_ReceivingStations'
)
BEGIN
    CREATE INDEX [IX_LabelPrinters_WarehouseId] ON [ops].[LabelPrinters] ([WarehouseId]);
END;

IF NOT EXISTS (
    SELECT * FROM [ops].[__EFMigrationsHistory]
    WHERE [MigrationId] = N'20261018231727_ReceivingStations'
)
BEGIN
    CREATE INDEX [IX_PrintAgents_TenantId] ON [ops].[PrintAgents] ([TenantId]);
END;

IF NOT EXISTS (
    SELECT * FROM [ops].[__EFMigrationsHistory]
    WHERE [MigrationId] = N'20261018231727_ReceivingStations'
)
BEGIN
    CREATE INDEX [IX_PrintAgents_TenantId_WarehouseId] ON [ops].[PrintAgents] ([TenantId], [WarehouseId]);
END;

IF NOT EXISTS (
    SELECT * FROM [ops].[__EFMigrationsHistory]
    WHERE [MigrationId] = N'20261018231727_ReceivingStations'
)
BEGIN
    CREATE INDEX [IX_PrintAgents_WarehouseId] ON [ops].[PrintAgents] ([WarehouseId]);
END;

IF NOT EXISTS (
    SELECT * FROM [ops].[__EFMigrationsHistory]
    WHERE [MigrationId] = N'20261018231727_ReceivingStations'
)
BEGIN
    CREATE INDEX [IX_PrintJobs_PrinterId] ON [ops].[PrintJobs] ([PrinterId]);
END;

IF NOT EXISTS (
    SELECT * FROM [ops].[__EFMigrationsHistory]
    WHERE [MigrationId] = N'20261018231727_ReceivingStations'
)
BEGIN
    CREATE INDEX [IX_PrintJobs_TenantId] ON [ops].[PrintJobs] ([TenantId]);
END;

IF NOT EXISTS (
    SELECT * FROM [ops].[__EFMigrationsHistory]
    WHERE [MigrationId] = N'20261018231727_ReceivingStations'
)
BEGIN
    CREATE INDEX [IX_PrintJobs_TenantId_WarehouseId_Status_CreatedUtc] ON [ops].[PrintJobs] ([TenantId], [WarehouseId], [Status], [CreatedUtc]);
END;

IF NOT EXISTS (
    SELECT * FROM [ops].[__EFMigrationsHistory]
    WHERE [MigrationId] = N'20261018231727_ReceivingStations'
)
BEGIN
    ALTER TABLE [ops].[Parcels] ADD CONSTRAINT [FK_Parcels_InboundDeliveries_DeliveryId] FOREIGN KEY ([DeliveryId]) REFERENCES [ops].[InboundDeliveries] ([Id]) ON DELETE NO ACTION;
END;

IF NOT EXISTS (
    SELECT * FROM [ops].[__EFMigrationsHistory]
    WHERE [MigrationId] = N'20261018231727_ReceivingStations'
)
BEGIN
    ALTER TABLE [ops].[WarehouseReceipts] ADD CONSTRAINT [FK_WarehouseReceipts_InboundDeliveries_DeliveryId] FOREIGN KEY ([DeliveryId]) REFERENCES [ops].[InboundDeliveries] ([Id]) ON DELETE NO ACTION;
END;

IF NOT EXISTS (
    SELECT * FROM [ops].[__EFMigrationsHistory]
    WHERE [MigrationId] = N'20261018231727_ReceivingStations'
)
BEGIN
    INSERT INTO [ops].[__EFMigrationsHistory] ([MigrationId], [ProductVersion])
    VALUES (N'20261018231727_ReceivingStations', N'10.0.15');
END;

COMMIT;
GO

BEGIN TRANSACTION;
IF NOT EXISTS (
    SELECT * FROM [ops].[__EFMigrationsHistory]
    WHERE [MigrationId] = N'20261019015148_CustomerShipments'
)
BEGIN
    DROP INDEX [IX_Shipments_TenantId_CustomerId_OriginWarehouseId] ON [ops].[Shipments];
END;

IF NOT EXISTS (
    SELECT * FROM [ops].[__EFMigrationsHistory]
    WHERE [MigrationId] = N'20261019015148_CustomerShipments'
)
BEGIN
    ALTER TABLE [ops].[Shipments] ADD [DeliveryAddress_City] nvarchar(100) NULL;
END;

IF NOT EXISTS (
    SELECT * FROM [ops].[__EFMigrationsHistory]
    WHERE [MigrationId] = N'20261019015148_CustomerShipments'
)
BEGIN
    ALTER TABLE [ops].[Shipments] ADD [DeliveryAddress_CountryCode] char(2) NULL;
END;

IF NOT EXISTS (
    SELECT * FROM [ops].[__EFMigrationsHistory]
    WHERE [MigrationId] = N'20261019015148_CustomerShipments'
)
BEGIN
    ALTER TABLE [ops].[Shipments] ADD [DeliveryAddress_Line1] nvarchar(200) NULL;
END;

IF NOT EXISTS (
    SELECT * FROM [ops].[__EFMigrationsHistory]
    WHERE [MigrationId] = N'20261019015148_CustomerShipments'
)
BEGIN
    ALTER TABLE [ops].[Shipments] ADD [DeliveryAddress_Line2] nvarchar(200) NULL;
END;

IF NOT EXISTS (
    SELECT * FROM [ops].[__EFMigrationsHistory]
    WHERE [MigrationId] = N'20261019015148_CustomerShipments'
)
BEGIN
    ALTER TABLE [ops].[Shipments] ADD [DeliveryAddress_PostalCode] nvarchar(20) NULL;
END;

IF NOT EXISTS (
    SELECT * FROM [ops].[__EFMigrationsHistory]
    WHERE [MigrationId] = N'20261019015148_CustomerShipments'
)
BEGIN
    ALTER TABLE [ops].[Shipments] ADD [DeliveryAddress_Region] nvarchar(100) NULL;
END;

IF NOT EXISTS (
    SELECT * FROM [ops].[__EFMigrationsHistory]
    WHERE [MigrationId] = N'20261019015148_CustomerShipments'
)
BEGIN
    ALTER TABLE [ops].[Shipments] ADD [DestinationBranchId] uniqueidentifier NULL;
END;

IF NOT EXISTS (
    SELECT * FROM [ops].[__EFMigrationsHistory]
    WHERE [MigrationId] = N'20261019015148_CustomerShipments'
)
BEGIN
    ALTER TABLE [ops].[Shipments] ADD [DestinationCountryCode] char(2) NULL;
END;

IF NOT EXISTS (
    SELECT * FROM [ops].[__EFMigrationsHistory]
    WHERE [MigrationId] = N'20261019015148_CustomerShipments'
)
BEGIN
    ALTER TABLE [ops].[Shipments] ADD [Options] int NOT NULL DEFAULT 0;
END;

IF NOT EXISTS (
    SELECT * FROM [ops].[__EFMigrationsHistory]
    WHERE [MigrationId] = N'20261019015148_CustomerShipments'
)
BEGIN
    ALTER TABLE [ops].[Shipments] ADD [RecipientName] nvarchar(100) NULL;
END;

IF NOT EXISTS (
    SELECT * FROM [ops].[__EFMigrationsHistory]
    WHERE [MigrationId] = N'20261019015148_CustomerShipments'
)
BEGIN
    ALTER TABLE [ops].[Shipments] ADD [RecipientPhone] varchar(20) NULL;
END;

IF NOT EXISTS (
    SELECT * FROM [ops].[__EFMigrationsHistory]
    WHERE [MigrationId] = N'20261019015148_CustomerShipments'
)
BEGIN
    ALTER TABLE [ops].[PreAlerts] ADD [ShipmentId] uniqueidentifier NULL;
END;

IF NOT EXISTS (
    SELECT * FROM [ops].[__EFMigrationsHistory]
    WHERE [MigrationId] = N'20261019015148_CustomerShipments'
)
BEGIN
    ALTER TABLE [ops].[Shipments] ADD CONSTRAINT [AK_Shipments_TenantId_Id] UNIQUE ([TenantId], [Id]);
END;

IF NOT EXISTS (
    SELECT * FROM [ops].[__EFMigrationsHistory]
    WHERE [MigrationId] = N'20261019015148_CustomerShipments'
)
BEGIN
    ALTER TABLE [ops].[Branches] ADD CONSTRAINT [AK_Branches_TenantId_Id] UNIQUE ([TenantId], [Id]);
END;

IF NOT EXISTS (
    SELECT * FROM [ops].[__EFMigrationsHistory]
    WHERE [MigrationId] = N'20261019015148_CustomerShipments'
)
BEGIN
    EXEC(N'CREATE UNIQUE INDEX [IX_Shipments_TenantId_CustomerId_OriginWarehouseId] ON [ops].[Shipments] ([TenantId], [CustomerId], [OriginWarehouseId]) WHERE [Status] = 0 AND [DestinationCountryCode] IS NULL');
END;

IF NOT EXISTS (
    SELECT * FROM [ops].[__EFMigrationsHistory]
    WHERE [MigrationId] = N'20261019015148_CustomerShipments'
)
BEGIN
    CREATE INDEX [IX_Shipments_TenantId_CustomerId_Status] ON [ops].[Shipments] ([TenantId], [CustomerId], [Status]);
END;

IF NOT EXISTS (
    SELECT * FROM [ops].[__EFMigrationsHistory]
    WHERE [MigrationId] = N'20261019015148_CustomerShipments'
)
BEGIN
    CREATE INDEX [IX_Shipments_TenantId_DestinationBranchId] ON [ops].[Shipments] ([TenantId], [DestinationBranchId]);
END;

IF NOT EXISTS (
    SELECT * FROM [ops].[__EFMigrationsHistory]
    WHERE [MigrationId] = N'20261019015148_CustomerShipments'
)
BEGIN
    CREATE INDEX [IX_PreAlerts_TenantId_ShipmentId] ON [ops].[PreAlerts] ([TenantId], [ShipmentId]);
END;

IF NOT EXISTS (
    SELECT * FROM [ops].[__EFMigrationsHistory]
    WHERE [MigrationId] = N'20261019015148_CustomerShipments'
)
BEGIN
    ALTER TABLE [ops].[PreAlerts] ADD CONSTRAINT [FK_PreAlerts_Shipments_TenantId_ShipmentId] FOREIGN KEY ([TenantId], [ShipmentId]) REFERENCES [ops].[Shipments] ([TenantId], [Id]) ON DELETE NO ACTION;
END;

IF NOT EXISTS (
    SELECT * FROM [ops].[__EFMigrationsHistory]
    WHERE [MigrationId] = N'20261019015148_CustomerShipments'
)
BEGIN
    ALTER TABLE [ops].[Shipments] ADD CONSTRAINT [FK_Shipments_Branches_TenantId_DestinationBranchId] FOREIGN KEY ([TenantId], [DestinationBranchId]) REFERENCES [ops].[Branches] ([TenantId], [Id]) ON DELETE NO ACTION;
END;

IF NOT EXISTS (
    SELECT * FROM [ops].[__EFMigrationsHistory]
    WHERE [MigrationId] = N'20261019015148_CustomerShipments'
)
BEGIN
    INSERT INTO [ops].[__EFMigrationsHistory] ([MigrationId], [ProductVersion])
    VALUES (N'20261019015148_CustomerShipments', N'10.0.15');
END;

COMMIT;
GO

BEGIN TRANSACTION;
IF NOT EXISTS (
    SELECT * FROM [ops].[__EFMigrationsHistory]
    WHERE [MigrationId] = N'20261019043645_InspectionAndHolds'
)
BEGIN
    ALTER TABLE [ops].[TenantSettings] ADD [InspectionPercent] int NOT NULL DEFAULT 5;
END;

IF NOT EXISTS (
    SELECT * FROM [ops].[__EFMigrationsHistory]
    WHERE [MigrationId] = N'20261019043645_InspectionAndHolds'
)
BEGIN
    CREATE TABLE [ops].[InspectionRules] (
        [Id] uniqueidentifier NOT NULL,
        [Kind] int NOT NULL,
        [Value] nvarchar(60) NULL,
        [IsActive] bit NOT NULL,
        [CreatedUtc] datetimeoffset NOT NULL,
        [LastModifiedUtc] datetimeoffset NULL,
        [TenantId] uniqueidentifier NOT NULL,
        CONSTRAINT [PK_InspectionRules] PRIMARY KEY ([Id])
    );
END;

IF NOT EXISTS (
    SELECT * FROM [ops].[__EFMigrationsHistory]
    WHERE [MigrationId] = N'20261019043645_InspectionAndHolds'
)
BEGIN
    CREATE TABLE [ops].[Inspections] (
        [Id] uniqueidentifier NOT NULL,
        [ParcelId] uniqueidentifier NOT NULL,
        [WarehouseId] uniqueidentifier NOT NULL,
        [Why] varchar(20) NOT NULL,
        [Reason] nvarchar(200) NULL,
        [SelectedByUserId] uniqueidentifier NULL,
        [Status] int NOT NULL,
        [StartedByUserId] uniqueidentifier NULL,
        [StartedUtc] datetimeoffset NULL,
        [FinishedByUserId] uniqueidentifier NULL,
        [FinishedUtc] datetimeoffset NULL,
        [Result] varchar(40) NULL,
        [ItemsFound] nvarchar(1000) NULL,
        [Notes] nvarchar(1000) NULL,
        [CustomerAction] nvarchar(500) NULL,
        [HoldReason] int NOT NULL,
        [Fee] decimal(12,2) NULL,
        [FeeCurrency] varchar(3) NULL,
        [CalledCustomerUtc] datetimeoffset NULL,
        [CallNotes] nvarchar(500) NULL,
        [ApprovedByUserId] uniqueidentifier NULL,
        [ApprovedUtc] datetimeoffset NULL,
        [RowVersion] rowversion NULL,
        [CreatedUtc] datetimeoffset NOT NULL,
        [LastModifiedUtc] datetimeoffset NULL,
        [TenantId] uniqueidentifier NOT NULL,
        CONSTRAINT [PK_Inspections] PRIMARY KEY ([Id]),
        CONSTRAINT [FK_Inspections_Parcels_ParcelId] FOREIGN KEY ([ParcelId]) REFERENCES [ops].[Parcels] ([Id]) ON DELETE NO ACTION,
        CONSTRAINT [FK_Inspections_Warehouses_WarehouseId] FOREIGN KEY ([WarehouseId]) REFERENCES [ops].[Warehouses] ([Id]) ON DELETE NO ACTION
    );
END;

IF NOT EXISTS (
    SELECT * FROM [ops].[__EFMigrationsHistory]
    WHERE [MigrationId] = N'20261019043645_InspectionAndHolds'
)
BEGIN
    CREATE TABLE [ops].[RestrictedItems] (
        [Id] uniqueidentifier NOT NULL,
        [Name] nvarchar(100) NOT NULL,
        [Words] nvarchar(500) NOT NULL,
        [Kind] int NOT NULL,
        [Countries] varchar(300) NULL,
        [Carriers] nvarchar(300) NULL,
        [Requirement] nvarchar(500) NULL,
        [IsActive] bit NOT NULL,
        [CreatedUtc] datetimeoffset NOT NULL,
        [LastModifiedUtc] datetimeoffset NULL,
        [TenantId] uniqueidentifier NOT NULL,
        CONSTRAINT [PK_RestrictedItems] PRIMARY KEY ([Id])
    );
END;

IF NOT EXISTS (
    SELECT * FROM [ops].[__EFMigrationsHistory]
    WHERE [MigrationId] = N'20261019043645_InspectionAndHolds'
)
BEGIN
    CREATE INDEX [IX_InspectionRules_TenantId] ON [ops].[InspectionRules] ([TenantId]);
END;

IF NOT EXISTS (
    SELECT * FROM [ops].[__EFMigrationsHistory]
    WHERE [MigrationId] = N'20261019043645_InspectionAndHolds'
)
BEGIN
    CREATE UNIQUE INDEX [IX_InspectionRules_TenantId_Kind_Value] ON [ops].[InspectionRules] ([TenantId], [Kind], [Value]);
END;

IF NOT EXISTS (
    SELECT * FROM [ops].[__EFMigrationsHistory]
    WHERE [MigrationId] = N'20261019043645_InspectionAndHolds'
)
BEGIN
    CREATE INDEX [IX_Inspections_ParcelId] ON [ops].[Inspections] ([ParcelId]);
END;

IF NOT EXISTS (
    SELECT * FROM [ops].[__EFMigrationsHistory]
    WHERE [MigrationId] = N'20261019043645_InspectionAndHolds'
)
BEGIN
    CREATE INDEX [IX_Inspections_TenantId] ON [ops].[Inspections] ([TenantId]);
END;

IF NOT EXISTS (
    SELECT * FROM [ops].[__EFMigrationsHistory]
    WHERE [MigrationId] = N'20261019043645_InspectionAndHolds'
)
BEGIN
    CREATE INDEX [IX_Inspections_TenantId_ParcelId_CreatedUtc] ON [ops].[Inspections] ([TenantId], [ParcelId], [CreatedUtc]);
END;

IF NOT EXISTS (
    SELECT * FROM [ops].[__EFMigrationsHistory]
    WHERE [MigrationId] = N'20261019043645_InspectionAndHolds'
)
BEGIN
    EXEC(N'CREATE UNIQUE INDEX [IX_Inspections_TenantId_ParcelId_Open] ON [ops].[Inspections] ([TenantId], [ParcelId]) WHERE [Status] <> 3');
END;

IF NOT EXISTS (
    SELECT * FROM [ops].[__EFMigrationsHistory]
    WHERE [MigrationId] = N'20261019043645_InspectionAndHolds'
)
BEGIN
    CREATE INDEX [IX_Inspections_TenantId_WarehouseId_Status_CreatedUtc] ON [ops].[Inspections] ([TenantId], [WarehouseId], [Status], [CreatedUtc]);
END;

IF NOT EXISTS (
    SELECT * FROM [ops].[__EFMigrationsHistory]
    WHERE [MigrationId] = N'20261019043645_InspectionAndHolds'
)
BEGIN
    CREATE INDEX [IX_Inspections_WarehouseId] ON [ops].[Inspections] ([WarehouseId]);
END;

IF NOT EXISTS (
    SELECT * FROM [ops].[__EFMigrationsHistory]
    WHERE [MigrationId] = N'20261019043645_InspectionAndHolds'
)
BEGIN
    CREATE INDEX [IX_RestrictedItems_TenantId] ON [ops].[RestrictedItems] ([TenantId]);
END;

IF NOT EXISTS (
    SELECT * FROM [ops].[__EFMigrationsHistory]
    WHERE [MigrationId] = N'20261019043645_InspectionAndHolds'
)
BEGIN
    CREATE UNIQUE INDEX [IX_RestrictedItems_TenantId_Name] ON [ops].[RestrictedItems] ([TenantId], [Name]);
END;

IF NOT EXISTS (
    SELECT * FROM [ops].[__EFMigrationsHistory]
    WHERE [MigrationId] = N'20261019043645_InspectionAndHolds'
)
BEGIN
    INSERT INTO [ops].[__EFMigrationsHistory] ([MigrationId], [ProductVersion])
    VALUES (N'20261019043645_InspectionAndHolds', N'10.0.15');
END;

COMMIT;
GO

BEGIN TRANSACTION;
IF NOT EXISTS (
    SELECT * FROM [ops].[__EFMigrationsHistory]
    WHERE [MigrationId] = N'20261019054858_HoldAnswersAndUnclaimed'
)
BEGIN
    ALTER TABLE [ops].[TenantSettings] ADD [UnclaimedDays] int NOT NULL DEFAULT 30;
END;

IF NOT EXISTS (
    SELECT * FROM [ops].[__EFMigrationsHistory]
    WHERE [MigrationId] = N'20261019054858_HoldAnswersAndUnclaimed'
)
BEGIN
    ALTER TABLE [ops].[Parcels] ADD [RemindersSent] int NOT NULL DEFAULT 0;
END;

IF NOT EXISTS (
    SELECT * FROM [ops].[__EFMigrationsHistory]
    WHERE [MigrationId] = N'20261019054858_HoldAnswersAndUnclaimed'
)
BEGIN
    CREATE TABLE [ops].[HoldAnswers] (
        [Id] uniqueidentifier NOT NULL,
        [ParcelId] uniqueidentifier NOT NULL,
        [CustomerId] uniqueidentifier NOT NULL,
        [Reason] int NOT NULL,
        [Kind] int NOT NULL,
        [Status] int NOT NULL,
        [Contents] nvarchar(300) NULL,
        [DeclaredValue] decimal(12,2) NULL,
        [CurrencyCode] varchar(3) NULL,
        [Choice] varchar(20) NULL,
        [Note] nvarchar(500) NULL,
        [DocumentKey] varchar(200) NULL,
        [DocumentType] varchar(40) NULL,
        [DocumentName] nvarchar(120) NULL,
        [DocumentBytes] int NULL,
        [DocumentSha256] varchar(64) NULL,
        [ReviewedByUserId] uniqueidentifier NULL,
        [ReviewedUtc] datetimeoffset NULL,
        [ReviewNote] nvarchar(500) NULL,
        [RowVersion] rowversion NULL,
        [CreatedUtc] datetimeoffset NOT NULL,
        [LastModifiedUtc] datetimeoffset NULL,
        [TenantId] uniqueidentifier NOT NULL,
        CONSTRAINT [PK_HoldAnswers] PRIMARY KEY ([Id]),
        CONSTRAINT [FK_HoldAnswers_Customers_CustomerId] FOREIGN KEY ([CustomerId]) REFERENCES [ops].[Customers] ([Id]) ON DELETE NO ACTION,
        CONSTRAINT [FK_HoldAnswers_Parcels_ParcelId] FOREIGN KEY ([ParcelId]) REFERENCES [ops].[Parcels] ([Id]) ON DELETE NO ACTION
    );
END;

IF NOT EXISTS (
    SELECT * FROM [ops].[__EFMigrationsHistory]
    WHERE [MigrationId] = N'20261019054858_HoldAnswersAndUnclaimed'
)
BEGIN
    CREATE INDEX [IX_HoldAnswers_CustomerId] ON [ops].[HoldAnswers] ([CustomerId]);
END;

IF NOT EXISTS (
    SELECT * FROM [ops].[__EFMigrationsHistory]
    WHERE [MigrationId] = N'20261019054858_HoldAnswersAndUnclaimed'
)
BEGIN
    CREATE INDEX [IX_HoldAnswers_ParcelId] ON [ops].[HoldAnswers] ([ParcelId]);
END;

IF NOT EXISTS (
    SELECT * FROM [ops].[__EFMigrationsHistory]
    WHERE [MigrationId] = N'20261019054858_HoldAnswersAndUnclaimed'
)
BEGIN
    CREATE INDEX [IX_HoldAnswers_TenantId] ON [ops].[HoldAnswers] ([TenantId]);
END;

IF NOT EXISTS (
    SELECT * FROM [ops].[__EFMigrationsHistory]
    WHERE [MigrationId] = N'20261019054858_HoldAnswersAndUnclaimed'
)
BEGIN
    CREATE INDEX [IX_HoldAnswers_TenantId_ParcelId_CreatedUtc] ON [ops].[HoldAnswers] ([TenantId], [ParcelId], [CreatedUtc]);
END;

IF NOT EXISTS (
    SELECT * FROM [ops].[__EFMigrationsHistory]
    WHERE [MigrationId] = N'20261019054858_HoldAnswersAndUnclaimed'
)
BEGIN
    EXEC(N'CREATE UNIQUE INDEX [IX_HoldAnswers_TenantId_ParcelId_Reason_Open] ON [ops].[HoldAnswers] ([TenantId], [ParcelId], [Reason]) WHERE [Status] = 0');
END;

IF NOT EXISTS (
    SELECT * FROM [ops].[__EFMigrationsHistory]
    WHERE [MigrationId] = N'20261019054858_HoldAnswersAndUnclaimed'
)
BEGIN
    INSERT INTO [ops].[__EFMigrationsHistory] ([MigrationId], [ProductVersion])
    VALUES (N'20261019054858_HoldAnswersAndUnclaimed', N'10.0.15');
END;

COMMIT;
GO

BEGIN TRANSACTION;
IF NOT EXISTS (
    SELECT * FROM [ops].[__EFMigrationsHistory]
    WHERE [MigrationId] = N'20261019124552_ChargesEngine'
)
BEGIN
    CREATE TABLE [ops].[ChargeExtras] (
        [Id] uniqueidentifier NOT NULL,
        [Name] nvarchar(80) NOT NULL,
        [IsGovernmentFee] bit NOT NULL,
        [Amount] decimal(12,3) NOT NULL,
        [Calculation] int NOT NULL,
        [Per] int NOT NULL,
        [Trigger] int NOT NULL,
        [Words] nvarchar(500) NULL,
        [ServiceCode] varchar(40) NULL,
        [CountryCode] char(2) NULL,
        [IsActive] bit NOT NULL,
        [RowVersion] rowversion NULL,
        [CreatedUtc] datetimeoffset NOT NULL,
        [LastModifiedUtc] datetimeoffset NULL,
        [TenantId] uniqueidentifier NOT NULL,
        CONSTRAINT [PK_ChargeExtras] PRIMARY KEY ([Id])
    );
END;

IF NOT EXISTS (
    SELECT * FROM [ops].[__EFMigrationsHistory]
    WHERE [MigrationId] = N'20261019124552_ChargesEngine'
)
BEGIN
    CREATE TABLE [ops].[InsurancePlans] (
        [Id] uniqueidentifier NOT NULL,
        [Method] int NOT NULL,
        [Percent] decimal(6,3) NULL,
        [MinimumPremium] decimal(12,2) NULL,
        [MaxValue] decimal(12,2) NULL,
        [IsActive] bit NOT NULL,
        [RowVersion] rowversion NULL,
        [CreatedUtc] datetimeoffset NOT NULL,
        [LastModifiedUtc] datetimeoffset NULL,
        [TenantId] uniqueidentifier NOT NULL,
        [Bands] nvarchar(max) NULL,
        CONSTRAINT [PK_InsurancePlans] PRIMARY KEY ([Id])
    );
END;

IF NOT EXISTS (
    SELECT * FROM [ops].[__EFMigrationsHistory]
    WHERE [MigrationId] = N'20261019124552_ChargesEngine'
)
BEGIN
    CREATE TABLE [ops].[Quotes] (
        [Id] uniqueidentifier NOT NULL,
        [Number] varchar(20) NOT NULL,
        [CustomerId] uniqueidentifier NOT NULL,
        [ServiceCode] varchar(40) NOT NULL,
        [CountryCode] char(2) NULL,
        [Consolidated] bit NOT NULL,
        [Insured] bit NOT NULL,
        [StandardTotal] decimal(18,2) NOT NULL,
        [Total] decimal(18,2) NOT NULL,
        [CurrencyCode] varchar(3) NOT NULL,
        [PreferredReason] nvarchar(300) NULL,
        [ValidUntilUtc] datetimeoffset NOT NULL,
        [CreatedByUserId] uniqueidentifier NOT NULL,
        [RequestKey] varchar(64) NULL,
        [Status] int NOT NULL,
        [RowVersion] rowversion NULL,
        [CreatedUtc] datetimeoffset NOT NULL,
        [LastModifiedUtc] datetimeoffset NULL,
        [TenantId] uniqueidentifier NOT NULL,
        [Lines] nvarchar(max) NULL,
        [Pieces] nvarchar(max) NULL,
        CONSTRAINT [PK_Quotes] PRIMARY KEY ([Id]),
        CONSTRAINT [FK_Quotes_Customers_CustomerId] FOREIGN KEY ([CustomerId]) REFERENCES [ops].[Customers] ([Id]) ON DELETE NO ACTION
    );
END;

IF NOT EXISTS (
    SELECT * FROM [ops].[__EFMigrationsHistory]
    WHERE [MigrationId] = N'20261019124552_ChargesEngine'
)
BEGIN
    CREATE TABLE [ops].[RateCards] (
        [Id] uniqueidentifier NOT NULL,
        [ServiceCode] varchar(40) NOT NULL,
        [CountryCode] char(2) NULL,
        [CustomerId] uniqueidentifier NULL,
        [Basis] int NOT NULL,
        [UnitPrice] decimal(14,4) NOT NULL,
        [SmallPackageLimit] decimal(10,2) NULL,
        [SmallPackageFee] decimal(12,2) NULL,
        [MinimumCharge] decimal(12,2) NULL,
        [ServiceFee] decimal(12,2) NULL,
        [ConsolidationFee] decimal(12,2) NULL,
        [IsActive] bit NOT NULL,
        [RowVersion] rowversion NULL,
        [CreatedUtc] datetimeoffset NOT NULL,
        [LastModifiedUtc] datetimeoffset NULL,
        [TenantId] uniqueidentifier NOT NULL,
        [Bands] nvarchar(max) NULL,
        [Items] nvarchar(max) NULL,
        CONSTRAINT [PK_RateCards] PRIMARY KEY ([Id]),
        CONSTRAINT [FK_RateCards_Customers_CustomerId] FOREIGN KEY ([CustomerId]) REFERENCES [ops].[Customers] ([Id]) ON DELETE NO ACTION
    );
END;

IF NOT EXISTS (
    SELECT * FROM [ops].[__EFMigrationsHistory]
    WHERE [MigrationId] = N'20261019124552_ChargesEngine'
)
BEGIN
    CREATE INDEX [IX_ChargeExtras_TenantId] ON [ops].[ChargeExtras] ([TenantId]);
END;

IF NOT EXISTS (
    SELECT * FROM [ops].[__EFMigrationsHistory]
    WHERE [MigrationId] = N'20261019124552_ChargesEngine'
)
BEGIN
    CREATE UNIQUE INDEX [IX_ChargeExtras_TenantId_Name] ON [ops].[ChargeExtras] ([TenantId], [Name]);
END;

IF NOT EXISTS (
    SELECT * FROM [ops].[__EFMigrationsHistory]
    WHERE [MigrationId] = N'20261019124552_ChargesEngine'
)
BEGIN
    CREATE UNIQUE INDEX [IX_InsurancePlans_TenantId] ON [ops].[InsurancePlans] ([TenantId]);
END;

IF NOT EXISTS (
    SELECT * FROM [ops].[__EFMigrationsHistory]
    WHERE [MigrationId] = N'20261019124552_ChargesEngine'
)
BEGIN
    CREATE INDEX [IX_Quotes_CustomerId] ON [ops].[Quotes] ([CustomerId]);
END;

IF NOT EXISTS (
    SELECT * FROM [ops].[__EFMigrationsHistory]
    WHERE [MigrationId] = N'20261019124552_ChargesEngine'
)
BEGIN
    CREATE INDEX [IX_Quotes_TenantId] ON [ops].[Quotes] ([TenantId]);
END;

IF NOT EXISTS (
    SELECT * FROM [ops].[__EFMigrationsHistory]
    WHERE [MigrationId] = N'20261019124552_ChargesEngine'
)
BEGIN
    CREATE INDEX [IX_Quotes_TenantId_CustomerId_CreatedUtc] ON [ops].[Quotes] ([TenantId], [CustomerId], [CreatedUtc]);
END;

IF NOT EXISTS (
    SELECT * FROM [ops].[__EFMigrationsHistory]
    WHERE [MigrationId] = N'20261019124552_ChargesEngine'
)
BEGIN
    CREATE UNIQUE INDEX [IX_Quotes_TenantId_Number] ON [ops].[Quotes] ([TenantId], [Number]);
END;

IF NOT EXISTS (
    SELECT * FROM [ops].[__EFMigrationsHistory]
    WHERE [MigrationId] = N'20261019124552_ChargesEngine'
)
BEGIN
    EXEC(N'CREATE UNIQUE INDEX [IX_Quotes_TenantId_RequestKey] ON [ops].[Quotes] ([TenantId], [RequestKey]) WHERE [RequestKey] IS NOT NULL');
END;

IF NOT EXISTS (
    SELECT * FROM [ops].[__EFMigrationsHistory]
    WHERE [MigrationId] = N'20261019124552_ChargesEngine'
)
BEGIN
    CREATE INDEX [IX_RateCards_CustomerId] ON [ops].[RateCards] ([CustomerId]);
END;

IF NOT EXISTS (
    SELECT * FROM [ops].[__EFMigrationsHistory]
    WHERE [MigrationId] = N'20261019124552_ChargesEngine'
)
BEGIN
    CREATE INDEX [IX_RateCards_TenantId] ON [ops].[RateCards] ([TenantId]);
END;

IF NOT EXISTS (
    SELECT * FROM [ops].[__EFMigrationsHistory]
    WHERE [MigrationId] = N'20261019124552_ChargesEngine'
)
BEGIN
    CREATE INDEX [IX_RateCards_TenantId_CustomerId] ON [ops].[RateCards] ([TenantId], [CustomerId]);
END;

IF NOT EXISTS (
    SELECT * FROM [ops].[__EFMigrationsHistory]
    WHERE [MigrationId] = N'20261019124552_ChargesEngine'
)
BEGIN
    CREATE UNIQUE INDEX [IX_RateCards_TenantId_ServiceCode_CountryCode_CustomerId] ON [ops].[RateCards] ([TenantId], [ServiceCode], [CountryCode], [CustomerId]);
END;

IF NOT EXISTS (
    SELECT * FROM [ops].[__EFMigrationsHistory]
    WHERE [MigrationId] = N'20261019124552_ChargesEngine'
)
BEGIN
    INSERT INTO [ops].[__EFMigrationsHistory] ([MigrationId], [ProductVersion])
    VALUES (N'20261019124552_ChargesEngine', N'10.0.15');
END;

COMMIT;
GO

BEGIN TRANSACTION;
IF NOT EXISTS (
    SELECT * FROM [ops].[__EFMigrationsHistory]
    WHERE [MigrationId] = N'20261019144549_ZonesAndPriceVersions'
)
BEGIN
    ALTER TABLE [ops].[Warehouses] ADD [ManagerUserId] uniqueidentifier NULL;
END;

IF NOT EXISTS (
    SELECT * FROM [ops].[__EFMigrationsHistory]
    WHERE [MigrationId] = N'20261019144549_ZonesAndPriceVersions'
)
BEGIN
    ALTER TABLE [ops].[Warehouses] ADD [TimeZone] varchar(64) NULL;
END;

IF NOT EXISTS (
    SELECT * FROM [ops].[__EFMigrationsHistory]
    WHERE [MigrationId] = N'20261019144549_ZonesAndPriceVersions'
)
BEGIN
    ALTER TABLE [ops].[TenantSettings] ADD [TimeZone] varchar(64) NULL;
END;

IF NOT EXISTS (
    SELECT * FROM [ops].[__EFMigrationsHistory]
    WHERE [MigrationId] = N'20261019144549_ZonesAndPriceVersions'
)
BEGIN
    ALTER TABLE [ops].[Shipments] ADD [DestinationZoneId] uniqueidentifier NULL;
END;

IF NOT EXISTS (
    SELECT * FROM [ops].[__EFMigrationsHistory]
    WHERE [MigrationId] = N'20261019144549_ZonesAndPriceVersions'
)
BEGIN
    ALTER TABLE [ops].[RateCards] ADD [ZoneId] uniqueidentifier NULL;
END;

IF NOT EXISTS (
    SELECT * FROM [ops].[__EFMigrationsHistory]
    WHERE [MigrationId] = N'20261019144549_ZonesAndPriceVersions'
)
BEGIN
    ALTER TABLE [ops].[Quotes] ADD [ZoneId] uniqueidentifier NULL;
END;

IF NOT EXISTS (
    SELECT * FROM [ops].[__EFMigrationsHistory]
    WHERE [MigrationId] = N'20261019144549_ZonesAndPriceVersions'
)
BEGIN
    ALTER TABLE [ops].[ChargeExtras] ADD [Versions] nvarchar(max) NULL;
END;

IF NOT EXISTS (
    SELECT * FROM [ops].[__EFMigrationsHistory]
    WHERE [MigrationId] = N'20261019144549_ZonesAndPriceVersions'
)
BEGIN
    ALTER TABLE [ops].[ChargeExtras] ADD [ZoneId] uniqueidentifier NULL;
END;

IF NOT EXISTS (
    SELECT * FROM [ops].[__EFMigrationsHistory]
    WHERE [MigrationId] = N'20261019144549_ZonesAndPriceVersions'
)
BEGIN
    CREATE TABLE [ops].[ItemTypes] (
        [Id] uniqueidentifier NOT NULL,
        [Name] nvarchar(80) NOT NULL,
        [Words] nvarchar(500) NULL,
        [IsActive] bit NOT NULL,
        [RowVersion] rowversion NULL,
        [CreatedUtc] datetimeoffset NOT NULL,
        [LastModifiedUtc] datetimeoffset NULL,
        [TenantId] uniqueidentifier NOT NULL,
        CONSTRAINT [PK_ItemTypes] PRIMARY KEY ([Id])
    );
END;

IF NOT EXISTS (
    SELECT * FROM [ops].[__EFMigrationsHistory]
    WHERE [MigrationId] = N'20261019144549_ZonesAndPriceVersions'
)
BEGIN
    CREATE TABLE [ops].[Zones] (
        [Id] uniqueidentifier NOT NULL,
        [Code] varchar(12) NOT NULL,
        [Name] nvarchar(100) NOT NULL,
        [CountryCode] char(2) NOT NULL,
        [HubWarehouseId] uniqueidentifier NULL,
        [Delivery] int NOT NULL,
        [IsActive] bit NOT NULL,
        [RowVersion] rowversion NULL,
        [Cities] nvarchar(max) NOT NULL,
        [PickupBranchIds] nvarchar(max) NOT NULL,
        [CreatedUtc] datetimeoffset NOT NULL,
        [LastModifiedUtc] datetimeoffset NULL,
        [TenantId] uniqueidentifier NOT NULL,
        CONSTRAINT [PK_Zones] PRIMARY KEY ([Id]),
        CONSTRAINT [FK_Zones_Warehouses_HubWarehouseId] FOREIGN KEY ([HubWarehouseId]) REFERENCES [ops].[Warehouses] ([Id]) ON DELETE NO ACTION
    );
END;

IF NOT EXISTS (
    SELECT * FROM [ops].[__EFMigrationsHistory]
    WHERE [MigrationId] = N'20261019144549_ZonesAndPriceVersions'
)
BEGIN
    ALTER TABLE [ops].[RateCards] ADD [Versions] nvarchar(max) NULL;
END;

IF NOT EXISTS (
    SELECT * FROM [ops].[__EFMigrationsHistory]
    WHERE [MigrationId] = N'20261019144549_ZonesAndPriceVersions'
)
BEGIN
    ALTER TABLE [ops].[InsurancePlans] ADD [Versions] nvarchar(max) NULL;
END;

IF NOT EXISTS (
    SELECT * FROM [ops].[__EFMigrationsHistory]
    WHERE [MigrationId] = N'20261019144549_ZonesAndPriceVersions'
)
BEGIN
    ALTER TABLE [ops].[ChargeExtras] ADD [Delivery] int NOT NULL DEFAULT 0;
END;

IF NOT EXISTS (
    SELECT * FROM [ops].[__EFMigrationsHistory]
    WHERE [MigrationId] = N'20261019144549_ZonesAndPriceVersions'
)
BEGIN
    DROP INDEX [IX_RateCards_TenantId_ServiceCode_CountryCode_CustomerId] ON [ops].[RateCards];
END;

IF NOT EXISTS (
    SELECT * FROM [ops].[__EFMigrationsHistory]
    WHERE [MigrationId] = N'20261019144549_ZonesAndPriceVersions'
)
BEGIN
    EXEC(N'INSERT INTO [ops].[Zones] ([Id], [TenantId], [Code], [Name], [CountryCode], [HubWarehouseId], [Delivery], [IsActive], [Cities], [PickupBranchIds], [CreatedUtc])
    SELECT b.[Id], b.[TenantId], b.[Code], b.[Name], b.[Address_CountryCode],
        (SELECT TOP 1 w.[Id] FROM [ops].[Warehouses] w WHERE w.[BranchId] = b.[Id] AND (w.[Roles] & 2) = 2 AND w.[Status] = 0 ORDER BY w.[Code]),
        COALESCE((SELECT TOP 1 s.[DeliveryModes] FROM [ops].[TenantSettings] s WHERE s.[TenantId] = b.[TenantId]), 1) | 1,
        CASE WHEN b.[Status] = 0 THEN 1 ELSE 0 END,
        N''[]'',
        N''["'' + LOWER(CONVERT(nvarchar(36), b.[Id])) + N''"]'',
        SYSDATETIMEOFFSET()
    FROM [ops].[Branches] b
    WHERE b.[Side] <> 0 AND NOT EXISTS (SELECT 1 FROM [ops].[Zones] z WHERE z.[TenantId] = b.[TenantId] AND z.[Code] = b.[Code]);');
END;

IF NOT EXISTS (
    SELECT * FROM [ops].[__EFMigrationsHistory]
    WHERE [MigrationId] = N'20261019144549_ZonesAndPriceVersions'
)
BEGIN
    EXEC(N'UPDATE s SET [DestinationZoneId] = s.[DestinationBranchId]
    FROM [ops].[Shipments] s
    WHERE s.[DestinationBranchId] IS NOT NULL AND EXISTS (SELECT 1 FROM [ops].[Zones] z WHERE z.[Id] = s.[DestinationBranchId]);');
END;

IF NOT EXISTS (
    SELECT * FROM [ops].[__EFMigrationsHistory]
    WHERE [MigrationId] = N'20261019144549_ZonesAndPriceVersions'
)
BEGIN
    EXEC(N'UPDATE s SET [DestinationZoneId] = (SELECT MIN(CONVERT(nvarchar(36), z.[Id])) FROM [ops].[Zones] z
        WHERE z.[TenantId] = s.[TenantId] AND z.[CountryCode] = s.[DestinationCountryCode] AND z.[IsActive] = 1)
    FROM [ops].[Shipments] s
    WHERE s.[DestinationZoneId] IS NULL AND s.[DestinationCountryCode] IS NOT NULL
        AND (SELECT COUNT(*) FROM [ops].[Zones] z WHERE z.[TenantId] = s.[TenantId] AND z.[CountryCode] = s.[DestinationCountryCode] AND z.[IsActive] = 1) = 1;');
END;

IF NOT EXISTS (
    SELECT * FROM [ops].[__EFMigrationsHistory]
    WHERE [MigrationId] = N'20261019144549_ZonesAndPriceVersions'
)
BEGIN
    EXEC(N'INSERT INTO [ops].[ItemTypes] ([Id], [TenantId], [Name], [Words], [IsActive], [CreatedUtc])
    SELECT NEWID(), x.[TenantId], x.[Name], NULL, 1, SYSDATETIMEOFFSET()
    FROM (SELECT DISTINCT c.[TenantId], LEFT(LTRIM(RTRIM(j.[Name])), 80) AS [Name]
          FROM [ops].[RateCards] c CROSS APPLY OPENJSON(c.[Items]) WITH ([Name] nvarchar(200) ''$.Name'') j
          WHERE c.[Items] IS NOT NULL AND ISJSON(c.[Items]) = 1 AND LEN(LTRIM(RTRIM(ISNULL(j.[Name], N'''')))) > 0) x
    WHERE NOT EXISTS (SELECT 1 FROM [ops].[ItemTypes] t WHERE t.[TenantId] = x.[TenantId] AND t.[Name] = x.[Name]);');
END;

IF NOT EXISTS (
    SELECT * FROM [ops].[__EFMigrationsHistory]
    WHERE [MigrationId] = N'20261019144549_ZonesAndPriceVersions'
)
BEGIN
    EXEC(N'UPDATE c SET [Versions] = (
        SELECT LOWER(CONVERT(nvarchar(36), NEWID())) AS [Id], CONVERT(nvarchar(40), c.[CreatedUtc], 127) AS [EffectiveFromUtc],
            c.[MinimumCharge] AS [MinimumCharge], c.[ServiceFee] AS [ServiceFee], c.[ConsolidationFee] AS [ConsolidationFee],
            JSON_QUERY((SELECT b.[From], b.[Kind], b.[Amount], b.[Base] FROM (
                SELECT CAST(0 AS decimal(12, 2)) AS [From], 1 AS [Kind], CAST(c.[SmallPackageFee] AS decimal(14, 4)) AS [Amount], CAST(NULL AS decimal(12, 2)) AS [Base] WHERE c.[SmallPackageFee] IS NOT NULL
                UNION ALL
                SELECT CAST(s.[Start] AS decimal(12, 2)), 2, CAST(ISNULL((SELECT TOP 1 o.[UnitPrice]
                    FROM OPENJSON(CASE WHEN ISJSON(c.[Bands]) = 1 THEN c.[Bands] ELSE N''[]'' END) WITH ([FromWeight] decimal(12, 2) ''$.FromWeight'', [UnitPrice] decimal(14, 4) ''$.UnitPrice'') o
                    WHERE o.[FromWeight] <= s.[Start] ORDER BY o.[FromWeight] DESC), c.[UnitPrice]) AS decimal(14, 4)), NULL
                FROM (SELECT CASE WHEN c.[SmallPackageFee] IS NOT NULL THEN FLOOR(c.[SmallPackageLimit]) + 1 ELSE 0 END AS [Start]) s
                UNION ALL
                SELECT j.[FromWeight], 2, j.[UnitPrice], NULL
                FROM OPENJSON(CASE WHEN ISJSON(c.[Bands]) = 1 THEN c.[Bands] ELSE N''[]'' END) WITH ([FromWeight] decimal(12, 2) ''$.FromWeight'', [UnitPrice] decimal(14, 4) ''$.UnitPrice'') j
                WHERE j.[FromWeight] > CASE WHEN c.[SmallPackageFee] IS NOT NULL THEN FLOOR(c.[SmallPackageLimit]) + 1 ELSE 0 END) b
                ORDER BY b.[From] FOR JSON PATH, INCLUDE_NULL_VALUES)) AS [Bands],
            JSON_QUERY(ISNULL((SELECT LOWER(CONVERT(nvarchar(36), t.[Id])) AS [ItemTypeId], j.[Price]
                FROM OPENJSON(CASE WHEN ISJSON(c.[Items]) = 1 THEN c.[Items] ELSE N''[]'' END) WITH ([Name] nvarchar(200) ''$.Name'', [Price] decimal(12, 2) ''$.Price'') j
                JOIN [ops].[ItemTypes] t ON t.[TenantId] = c.[TenantId] AND t.[Name] = LEFT(LTRIM(RTRIM(j.[Name])), 80)
                FOR JSON PATH), N''[]'')) AS [Items]
        FOR JSON PATH, INCLUDE_NULL_VALUES)
    FROM [ops].[RateCards] c;');
END;

IF NOT EXISTS (
    SELECT * FROM [ops].[__EFMigrationsHistory]
    WHERE [MigrationId] = N'20261019144549_ZonesAndPriceVersions'
)
BEGIN
    EXEC(N'INSERT INTO [ops].[Zones] ([Id], [TenantId], [Code], [Name], [CountryCode], [HubWarehouseId], [Delivery], [IsActive], [Cities], [PickupBranchIds], [CreatedUtc])
    SELECT NEWID(), x.[TenantId], LEFT(N''ZONE-'' + x.[CountryCode], 20), x.[CountryCode], x.[CountryCode], NULL, 2, 0, N''[]'', N''[]'', SYSDATETIMEOFFSET()
    FROM (SELECT DISTINCT c.[TenantId], c.[CountryCode] FROM [ops].[RateCards] c WHERE c.[CountryCode] IS NOT NULL) x
    WHERE NOT EXISTS (SELECT 1 FROM [ops].[Zones] z WHERE z.[TenantId] = x.[TenantId] AND z.[CountryCode] = x.[CountryCode])
        AND NOT EXISTS (SELECT 1 FROM [ops].[Zones] z WHERE z.[TenantId] = x.[TenantId] AND z.[Code] = LEFT(N''ZONE-'' + x.[CountryCode], 20));');
END;

IF NOT EXISTS (
    SELECT * FROM [ops].[__EFMigrationsHistory]
    WHERE [MigrationId] = N'20261019144549_ZonesAndPriceVersions'
)
BEGIN
    EXEC(N'UPDATE c SET [ZoneId] = (SELECT TOP 1 z.[Id] FROM [ops].[Zones] z WHERE z.[TenantId] = c.[TenantId] AND z.[CountryCode] = c.[CountryCode] ORDER BY z.[Code])
    FROM [ops].[RateCards] c WHERE c.[CountryCode] IS NOT NULL;');
END;

IF NOT EXISTS (
    SELECT * FROM [ops].[__EFMigrationsHistory]
    WHERE [MigrationId] = N'20261019144549_ZonesAndPriceVersions'
)
BEGIN
    EXEC(N'INSERT INTO [ops].[RateCards] ([Id], [TenantId], [ServiceCode], [CustomerId], [Basis], [IsActive], [Versions], [ZoneId], [CreatedUtc], [CountryCode], [UnitPrice])
    SELECT NEWID(), c.[TenantId], c.[ServiceCode], c.[CustomerId], c.[Basis], c.[IsActive], JSON_MODIFY(c.[Versions], ''$[0].Id'', LOWER(CONVERT(nvarchar(36), NEWID()))), z.[Id], c.[CreatedUtc], NULL, c.[UnitPrice]
    FROM [ops].[RateCards] c JOIN [ops].[Zones] z ON z.[TenantId] = c.[TenantId] AND z.[CountryCode] = c.[CountryCode] AND z.[Id] <> c.[ZoneId]
    WHERE c.[CountryCode] IS NOT NULL
        AND NOT EXISTS (SELECT 1 FROM [ops].[RateCards] o WHERE o.[TenantId] = c.[TenantId] AND o.[ServiceCode] = c.[ServiceCode] AND o.[ZoneId] = z.[Id]
            AND ((o.[CustomerId] IS NULL AND c.[CustomerId] IS NULL) OR o.[CustomerId] = c.[CustomerId]));');
END;

IF NOT EXISTS (
    SELECT * FROM [ops].[__EFMigrationsHistory]
    WHERE [MigrationId] = N'20261019144549_ZonesAndPriceVersions'
)
BEGIN
    EXEC(N';WITH [ranked] AS (
        SELECT c.[Id], ROW_NUMBER() OVER (PARTITION BY c.[TenantId], c.[ServiceCode], c.[ZoneId], c.[CustomerId] ORDER BY CASE WHEN c.[CountryCode] IS NULL THEN 0 ELSE 1 END, c.[CreatedUtc]) AS [n]
        FROM [ops].[RateCards] c)
    DELETE FROM [ops].[RateCards] WHERE [Id] IN (SELECT [Id] FROM [ranked] WHERE [n] > 1);');
END;

IF NOT EXISTS (
    SELECT * FROM [ops].[__EFMigrationsHistory]
    WHERE [MigrationId] = N'20261019144549_ZonesAndPriceVersions'
)
BEGIN
    EXEC(N'UPDATE e SET [Versions] = (SELECT LOWER(CONVERT(nvarchar(36), NEWID())) AS [Id], CONVERT(nvarchar(40), e.[CreatedUtc], 127) AS [EffectiveFromUtc],
        e.[Amount] AS [Amount], e.[Calculation] AS [Calculation], e.[Per] AS [Per] FOR JSON PATH)
    FROM [ops].[ChargeExtras] e;');
END;

IF NOT EXISTS (
    SELECT * FROM [ops].[__EFMigrationsHistory]
    WHERE [MigrationId] = N'20261019144549_ZonesAndPriceVersions'
)
BEGIN
    EXEC(N'UPDATE p SET [Versions] = (SELECT LOWER(CONVERT(nvarchar(36), NEWID())) AS [Id], CONVERT(nvarchar(40), p.[CreatedUtc], 127) AS [EffectiveFromUtc],
        p.[Method] AS [Method], p.[Percent] AS [Percent], p.[MinimumPremium] AS [MinimumPremium], p.[MaxValue] AS [MaxValue],
        JSON_QUERY(CASE WHEN ISJSON(p.[Bands]) = 1 THEN p.[Bands] ELSE N''[]'' END) AS [Bands]
        FOR JSON PATH, INCLUDE_NULL_VALUES)
    FROM [ops].[InsurancePlans] p;');
END;

IF NOT EXISTS (
    SELECT * FROM [ops].[__EFMigrationsHistory]
    WHERE [MigrationId] = N'20261019144549_ZonesAndPriceVersions'
)
BEGIN
    DECLARE @var3 nvarchar(max);
    SELECT @var3 = QUOTENAME([d].[name])
    FROM [sys].[default_constraints] [d]
    INNER JOIN [sys].[columns] [c] ON [d].[parent_column_id] = [c].[column_id] AND [d].[parent_object_id] = [c].[object_id]
    WHERE ([d].[parent_object_id] = OBJECT_ID(N'[ops].[RateCards]') AND [c].[name] = N'Bands');
    IF @var3 IS NOT NULL EXEC(N'ALTER TABLE [ops].[RateCards] DROP CONSTRAINT ' + @var3 + ';');
    ALTER TABLE [ops].[RateCards] DROP COLUMN [Bands];
END;

IF NOT EXISTS (
    SELECT * FROM [ops].[__EFMigrationsHistory]
    WHERE [MigrationId] = N'20261019144549_ZonesAndPriceVersions'
)
BEGIN
    DECLARE @var4 nvarchar(max);
    SELECT @var4 = QUOTENAME([d].[name])
    FROM [sys].[default_constraints] [d]
    INNER JOIN [sys].[columns] [c] ON [d].[parent_column_id] = [c].[column_id] AND [d].[parent_object_id] = [c].[object_id]
    WHERE ([d].[parent_object_id] = OBJECT_ID(N'[ops].[RateCards]') AND [c].[name] = N'Items');
    IF @var4 IS NOT NULL EXEC(N'ALTER TABLE [ops].[RateCards] DROP CONSTRAINT ' + @var4 + ';');
    ALTER TABLE [ops].[RateCards] DROP COLUMN [Items];
END;

IF NOT EXISTS (
    SELECT * FROM [ops].[__EFMigrationsHistory]
    WHERE [MigrationId] = N'20261019144549_ZonesAndPriceVersions'
)
BEGIN
    DECLARE @var5 nvarchar(max);
    SELECT @var5 = QUOTENAME([d].[name])
    FROM [sys].[default_constraints] [d]
    INNER JOIN [sys].[columns] [c] ON [d].[parent_column_id] = [c].[column_id] AND [d].[parent_object_id] = [c].[object_id]
    WHERE ([d].[parent_object_id] = OBJECT_ID(N'[ops].[RateCards]') AND [c].[name] = N'ConsolidationFee');
    IF @var5 IS NOT NULL EXEC(N'ALTER TABLE [ops].[RateCards] DROP CONSTRAINT ' + @var5 + ';');
    ALTER TABLE [ops].[RateCards] DROP COLUMN [ConsolidationFee];
END;

IF NOT EXISTS (
    SELECT * FROM [ops].[__EFMigrationsHistory]
    WHERE [MigrationId] = N'20261019144549_ZonesAndPriceVersions'
)
BEGIN
    DECLARE @var6 nvarchar(max);
    SELECT @var6 = QUOTENAME([d].[name])
    FROM [sys].[default_constraints] [d]
    INNER JOIN [sys].[columns] [c] ON [d].[parent_column_id] = [c].[column_id] AND [d].[parent_object_id] = [c].[object_id]
    WHERE ([d].[parent_object_id] = OBJECT_ID(N'[ops].[RateCards]') AND [c].[name] = N'CountryCode');
    IF @var6 IS NOT NULL EXEC(N'ALTER TABLE [ops].[RateCards] DROP CONSTRAINT ' + @var6 + ';');
    ALTER TABLE [ops].[RateCards] DROP COLUMN [CountryCode];
END;

IF NOT EXISTS (
    SELECT * FROM [ops].[__EFMigrationsHistory]
    WHERE [MigrationId] = N'20261019144549_ZonesAndPriceVersions'
)
BEGIN
    DECLARE @var7 nvarchar(max);
    SELECT @var7 = QUOTENAME([d].[name])
    FROM [sys].[default_constraints] [d]
    INNER JOIN [sys].[columns] [c] ON [d].[parent_column_id] = [c].[column_id] AND [d].[parent_object_id] = [c].[object_id]
    WHERE ([d].[parent_object_id] = OBJECT_ID(N'[ops].[RateCards]') AND [c].[name] = N'MinimumCharge');
    IF @var7 IS NOT NULL EXEC(N'ALTER TABLE [ops].[RateCards] DROP CONSTRAINT ' + @var7 + ';');
    ALTER TABLE [ops].[RateCards] DROP COLUMN [MinimumCharge];
END;

IF NOT EXISTS (
    SELECT * FROM [ops].[__EFMigrationsHistory]
    WHERE [MigrationId] = N'20261019144549_ZonesAndPriceVersions'
)
BEGIN
    DECLARE @var8 nvarchar(max);
    SELECT @var8 = QUOTENAME([d].[name])
    FROM [sys].[default_constraints] [d]
    INNER JOIN [sys].[columns] [c] ON [d].[parent_column_id] = [c].[column_id] AND [d].[parent_object_id] = [c].[object_id]
    WHERE ([d].[parent_object_id] = OBJECT_ID(N'[ops].[RateCards]') AND [c].[name] = N'ServiceFee');
    IF @var8 IS NOT NULL EXEC(N'ALTER TABLE [ops].[RateCards] DROP CONSTRAINT ' + @var8 + ';');
    ALTER TABLE [ops].[RateCards] DROP COLUMN [ServiceFee];
END;

IF NOT EXISTS (
    SELECT * FROM [ops].[__EFMigrationsHistory]
    WHERE [MigrationId] = N'20261019144549_ZonesAndPriceVersions'
)
BEGIN
    DECLARE @var9 nvarchar(max);
    SELECT @var9 = QUOTENAME([d].[name])
    FROM [sys].[default_constraints] [d]
    INNER JOIN [sys].[columns] [c] ON [d].[parent_column_id] = [c].[column_id] AND [d].[parent_object_id] = [c].[object_id]
    WHERE ([d].[parent_object_id] = OBJECT_ID(N'[ops].[RateCards]') AND [c].[name] = N'SmallPackageFee');
    IF @var9 IS NOT NULL EXEC(N'ALTER TABLE [ops].[RateCards] DROP CONSTRAINT ' + @var9 + ';');
    ALTER TABLE [ops].[RateCards] DROP COLUMN [SmallPackageFee];
END;

IF NOT EXISTS (
    SELECT * FROM [ops].[__EFMigrationsHistory]
    WHERE [MigrationId] = N'20261019144549_ZonesAndPriceVersions'
)
BEGIN
    DECLARE @var10 nvarchar(max);
    SELECT @var10 = QUOTENAME([d].[name])
    FROM [sys].[default_constraints] [d]
    INNER JOIN [sys].[columns] [c] ON [d].[parent_column_id] = [c].[column_id] AND [d].[parent_object_id] = [c].[object_id]
    WHERE ([d].[parent_object_id] = OBJECT_ID(N'[ops].[RateCards]') AND [c].[name] = N'SmallPackageLimit');
    IF @var10 IS NOT NULL EXEC(N'ALTER TABLE [ops].[RateCards] DROP CONSTRAINT ' + @var10 + ';');
    ALTER TABLE [ops].[RateCards] DROP COLUMN [SmallPackageLimit];
END;

IF NOT EXISTS (
    SELECT * FROM [ops].[__EFMigrationsHistory]
    WHERE [MigrationId] = N'20261019144549_ZonesAndPriceVersions'
)
BEGIN
    DECLARE @var11 nvarchar(max);
    SELECT @var11 = QUOTENAME([d].[name])
    FROM [sys].[default_constraints] [d]
    INNER JOIN [sys].[columns] [c] ON [d].[parent_column_id] = [c].[column_id] AND [d].[parent_object_id] = [c].[object_id]
    WHERE ([d].[parent_object_id] = OBJECT_ID(N'[ops].[RateCards]') AND [c].[name] = N'UnitPrice');
    IF @var11 IS NOT NULL EXEC(N'ALTER TABLE [ops].[RateCards] DROP CONSTRAINT ' + @var11 + ';');
    ALTER TABLE [ops].[RateCards] DROP COLUMN [UnitPrice];
END;

IF NOT EXISTS (
    SELECT * FROM [ops].[__EFMigrationsHistory]
    WHERE [MigrationId] = N'20261019144549_ZonesAndPriceVersions'
)
BEGIN
    DECLARE @var12 nvarchar(max);
    SELECT @var12 = QUOTENAME([d].[name])
    FROM [sys].[default_constraints] [d]
    INNER JOIN [sys].[columns] [c] ON [d].[parent_column_id] = [c].[column_id] AND [d].[parent_object_id] = [c].[object_id]
    WHERE ([d].[parent_object_id] = OBJECT_ID(N'[ops].[InsurancePlans]') AND [c].[name] = N'Bands');
    IF @var12 IS NOT NULL EXEC(N'ALTER TABLE [ops].[InsurancePlans] DROP CONSTRAINT ' + @var12 + ';');
    ALTER TABLE [ops].[InsurancePlans] DROP COLUMN [Bands];
END;

IF NOT EXISTS (
    SELECT * FROM [ops].[__EFMigrationsHistory]
    WHERE [MigrationId] = N'20261019144549_ZonesAndPriceVersions'
)
BEGIN
    DECLARE @var13 nvarchar(max);
    SELECT @var13 = QUOTENAME([d].[name])
    FROM [sys].[default_constraints] [d]
    INNER JOIN [sys].[columns] [c] ON [d].[parent_column_id] = [c].[column_id] AND [d].[parent_object_id] = [c].[object_id]
    WHERE ([d].[parent_object_id] = OBJECT_ID(N'[ops].[InsurancePlans]') AND [c].[name] = N'MaxValue');
    IF @var13 IS NOT NULL EXEC(N'ALTER TABLE [ops].[InsurancePlans] DROP CONSTRAINT ' + @var13 + ';');
    ALTER TABLE [ops].[InsurancePlans] DROP COLUMN [MaxValue];
END;

IF NOT EXISTS (
    SELECT * FROM [ops].[__EFMigrationsHistory]
    WHERE [MigrationId] = N'20261019144549_ZonesAndPriceVersions'
)
BEGIN
    DECLARE @var14 nvarchar(max);
    SELECT @var14 = QUOTENAME([d].[name])
    FROM [sys].[default_constraints] [d]
    INNER JOIN [sys].[columns] [c] ON [d].[parent_column_id] = [c].[column_id] AND [d].[parent_object_id] = [c].[object_id]
    WHERE ([d].[parent_object_id] = OBJECT_ID(N'[ops].[InsurancePlans]') AND [c].[name] = N'Method');
    IF @var14 IS NOT NULL EXEC(N'ALTER TABLE [ops].[InsurancePlans] DROP CONSTRAINT ' + @var14 + ';');
    ALTER TABLE [ops].[InsurancePlans] DROP COLUMN [Method];
END;

IF NOT EXISTS (
    SELECT * FROM [ops].[__EFMigrationsHistory]
    WHERE [MigrationId] = N'20261019144549_ZonesAndPriceVersions'
)
BEGIN
    DECLARE @var15 nvarchar(max);
    SELECT @var15 = QUOTENAME([d].[name])
    FROM [sys].[default_constraints] [d]
    INNER JOIN [sys].[columns] [c] ON [d].[parent_column_id] = [c].[column_id] AND [d].[parent_object_id] = [c].[object_id]
    WHERE ([d].[parent_object_id] = OBJECT_ID(N'[ops].[InsurancePlans]') AND [c].[name] = N'MinimumPremium');
    IF @var15 IS NOT NULL EXEC(N'ALTER TABLE [ops].[InsurancePlans] DROP CONSTRAINT ' + @var15 + ';');
    ALTER TABLE [ops].[InsurancePlans] DROP COLUMN [MinimumPremium];
END;

IF NOT EXISTS (
    SELECT * FROM [ops].[__EFMigrationsHistory]
    WHERE [MigrationId] = N'20261019144549_ZonesAndPriceVersions'
)
BEGIN
    DECLARE @var16 nvarchar(max);
    SELECT @var16 = QUOTENAME([d].[name])
    FROM [sys].[default_constraints] [d]
    INNER JOIN [sys].[columns] [c] ON [d].[parent_column_id] = [c].[column_id] AND [d].[parent_object_id] = [c].[object_id]
    WHERE ([d].[parent_object_id] = OBJECT_ID(N'[ops].[InsurancePlans]') AND [c].[name] = N'Percent');
    IF @var16 IS NOT NULL EXEC(N'ALTER TABLE [ops].[InsurancePlans] DROP CONSTRAINT ' + @var16 + ';');
    ALTER TABLE [ops].[InsurancePlans] DROP COLUMN [Percent];
END;

IF NOT EXISTS (
    SELECT * FROM [ops].[__EFMigrationsHistory]
    WHERE [MigrationId] = N'20261019144549_ZonesAndPriceVersions'
)
BEGIN
    DECLARE @var17 nvarchar(max);
    SELECT @var17 = QUOTENAME([d].[name])
    FROM [sys].[default_constraints] [d]
    INNER JOIN [sys].[columns] [c] ON [d].[parent_column_id] = [c].[column_id] AND [d].[parent_object_id] = [c].[object_id]
    WHERE ([d].[parent_object_id] = OBJECT_ID(N'[ops].[ChargeExtras]') AND [c].[name] = N'Amount');
    IF @var17 IS NOT NULL EXEC(N'ALTER TABLE [ops].[ChargeExtras] DROP CONSTRAINT ' + @var17 + ';');
    ALTER TABLE [ops].[ChargeExtras] DROP COLUMN [Amount];
END;

IF NOT EXISTS (
    SELECT * FROM [ops].[__EFMigrationsHistory]
    WHERE [MigrationId] = N'20261019144549_ZonesAndPriceVersions'
)
BEGIN
    DECLARE @var18 nvarchar(max);
    SELECT @var18 = QUOTENAME([d].[name])
    FROM [sys].[default_constraints] [d]
    INNER JOIN [sys].[columns] [c] ON [d].[parent_column_id] = [c].[column_id] AND [d].[parent_object_id] = [c].[object_id]
    WHERE ([d].[parent_object_id] = OBJECT_ID(N'[ops].[ChargeExtras]') AND [c].[name] = N'Calculation');
    IF @var18 IS NOT NULL EXEC(N'ALTER TABLE [ops].[ChargeExtras] DROP CONSTRAINT ' + @var18 + ';');
    ALTER TABLE [ops].[ChargeExtras] DROP COLUMN [Calculation];
END;

IF NOT EXISTS (
    SELECT * FROM [ops].[__EFMigrationsHistory]
    WHERE [MigrationId] = N'20261019144549_ZonesAndPriceVersions'
)
BEGIN
    DECLARE @var19 nvarchar(max);
    SELECT @var19 = QUOTENAME([d].[name])
    FROM [sys].[default_constraints] [d]
    INNER JOIN [sys].[columns] [c] ON [d].[parent_column_id] = [c].[column_id] AND [d].[parent_object_id] = [c].[object_id]
    WHERE ([d].[parent_object_id] = OBJECT_ID(N'[ops].[ChargeExtras]') AND [c].[name] = N'Per');
    IF @var19 IS NOT NULL EXEC(N'ALTER TABLE [ops].[ChargeExtras] DROP CONSTRAINT ' + @var19 + ';');
    ALTER TABLE [ops].[ChargeExtras] DROP COLUMN [Per];
END;

IF NOT EXISTS (
    SELECT * FROM [ops].[__EFMigrationsHistory]
    WHERE [MigrationId] = N'20261019144549_ZonesAndPriceVersions'
)
BEGIN
    CREATE INDEX [IX_Warehouses_ManagerUserId] ON [ops].[Warehouses] ([ManagerUserId]);
END;

IF NOT EXISTS (
    SELECT * FROM [ops].[__EFMigrationsHistory]
    WHERE [MigrationId] = N'20261019144549_ZonesAndPriceVersions'
)
BEGIN
    CREATE INDEX [IX_Shipments_DestinationZoneId] ON [ops].[Shipments] ([DestinationZoneId]);
END;

IF NOT EXISTS (
    SELECT * FROM [ops].[__EFMigrationsHistory]
    WHERE [MigrationId] = N'20261019144549_ZonesAndPriceVersions'
)
BEGIN
    CREATE UNIQUE INDEX [IX_RateCards_TenantId_ServiceCode_ZoneId_CustomerId] ON [ops].[RateCards] ([TenantId], [ServiceCode], [ZoneId], [CustomerId]);
END;

IF NOT EXISTS (
    SELECT * FROM [ops].[__EFMigrationsHistory]
    WHERE [MigrationId] = N'20261019144549_ZonesAndPriceVersions'
)
BEGIN
    CREATE INDEX [IX_RateCards_ZoneId] ON [ops].[RateCards] ([ZoneId]);
END;

IF NOT EXISTS (
    SELECT * FROM [ops].[__EFMigrationsHistory]
    WHERE [MigrationId] = N'20261019144549_ZonesAndPriceVersions'
)
BEGIN
    CREATE INDEX [IX_Quotes_ZoneId] ON [ops].[Quotes] ([ZoneId]);
END;

IF NOT EXISTS (
    SELECT * FROM [ops].[__EFMigrationsHistory]
    WHERE [MigrationId] = N'20261019144549_ZonesAndPriceVersions'
)
BEGIN
    CREATE INDEX [IX_ChargeExtras_ZoneId] ON [ops].[ChargeExtras] ([ZoneId]);
END;

IF NOT EXISTS (
    SELECT * FROM [ops].[__EFMigrationsHistory]
    WHERE [MigrationId] = N'20261019144549_ZonesAndPriceVersions'
)
BEGIN
    CREATE INDEX [IX_ItemTypes_TenantId] ON [ops].[ItemTypes] ([TenantId]);
END;

IF NOT EXISTS (
    SELECT * FROM [ops].[__EFMigrationsHistory]
    WHERE [MigrationId] = N'20261019144549_ZonesAndPriceVersions'
)
BEGIN
    CREATE UNIQUE INDEX [IX_ItemTypes_TenantId_Name] ON [ops].[ItemTypes] ([TenantId], [Name]);
END;

IF NOT EXISTS (
    SELECT * FROM [ops].[__EFMigrationsHistory]
    WHERE [MigrationId] = N'20261019144549_ZonesAndPriceVersions'
)
BEGIN
    CREATE INDEX [IX_Zones_HubWarehouseId] ON [ops].[Zones] ([HubWarehouseId]);
END;

IF NOT EXISTS (
    SELECT * FROM [ops].[__EFMigrationsHistory]
    WHERE [MigrationId] = N'20261019144549_ZonesAndPriceVersions'
)
BEGIN
    CREATE INDEX [IX_Zones_TenantId] ON [ops].[Zones] ([TenantId]);
END;

IF NOT EXISTS (
    SELECT * FROM [ops].[__EFMigrationsHistory]
    WHERE [MigrationId] = N'20261019144549_ZonesAndPriceVersions'
)
BEGIN
    CREATE UNIQUE INDEX [IX_Zones_TenantId_Code] ON [ops].[Zones] ([TenantId], [Code]);
END;

IF NOT EXISTS (
    SELECT * FROM [ops].[__EFMigrationsHistory]
    WHERE [MigrationId] = N'20261019144549_ZonesAndPriceVersions'
)
BEGIN
    ALTER TABLE [ops].[ChargeExtras] ADD CONSTRAINT [FK_ChargeExtras_Zones_ZoneId] FOREIGN KEY ([ZoneId]) REFERENCES [ops].[Zones] ([Id]) ON DELETE NO ACTION;
END;

IF NOT EXISTS (
    SELECT * FROM [ops].[__EFMigrationsHistory]
    WHERE [MigrationId] = N'20261019144549_ZonesAndPriceVersions'
)
BEGIN
    ALTER TABLE [ops].[Quotes] ADD CONSTRAINT [FK_Quotes_Zones_ZoneId] FOREIGN KEY ([ZoneId]) REFERENCES [ops].[Zones] ([Id]) ON DELETE NO ACTION;
END;

IF NOT EXISTS (
    SELECT * FROM [ops].[__EFMigrationsHistory]
    WHERE [MigrationId] = N'20261019144549_ZonesAndPriceVersions'
)
BEGIN
    ALTER TABLE [ops].[RateCards] ADD CONSTRAINT [FK_RateCards_Zones_ZoneId] FOREIGN KEY ([ZoneId]) REFERENCES [ops].[Zones] ([Id]) ON DELETE NO ACTION;
END;

IF NOT EXISTS (
    SELECT * FROM [ops].[__EFMigrationsHistory]
    WHERE [MigrationId] = N'20261019144549_ZonesAndPriceVersions'
)
BEGIN
    ALTER TABLE [ops].[Shipments] ADD CONSTRAINT [FK_Shipments_Zones_DestinationZoneId] FOREIGN KEY ([DestinationZoneId]) REFERENCES [ops].[Zones] ([Id]) ON DELETE NO ACTION;
END;

IF NOT EXISTS (
    SELECT * FROM [ops].[__EFMigrationsHistory]
    WHERE [MigrationId] = N'20261019144549_ZonesAndPriceVersions'
)
BEGIN
    ALTER TABLE [ops].[Warehouses] ADD CONSTRAINT [FK_Warehouses_Users_ManagerUserId] FOREIGN KEY ([ManagerUserId]) REFERENCES [ops].[Users] ([Id]) ON DELETE NO ACTION;
END;

IF NOT EXISTS (
    SELECT * FROM [ops].[__EFMigrationsHistory]
    WHERE [MigrationId] = N'20261019144549_ZonesAndPriceVersions'
)
BEGIN
    INSERT INTO [ops].[__EFMigrationsHistory] ([MigrationId], [ProductVersion])
    VALUES (N'20261019144549_ZonesAndPriceVersions', N'10.0.15');
END;

COMMIT;
GO

BEGIN TRANSACTION;
IF NOT EXISTS (
    SELECT * FROM [ops].[__EFMigrationsHistory]
    WHERE [MigrationId] = N'20261019184840_RoutesAndModes'
)
BEGIN
    ALTER TABLE [ops].[ChargeExtras] DROP CONSTRAINT [FK_ChargeExtras_Zones_ZoneId];
END;

IF NOT EXISTS (
    SELECT * FROM [ops].[__EFMigrationsHistory]
    WHERE [MigrationId] = N'20261019184840_RoutesAndModes'
)
BEGIN
    ALTER TABLE [ops].[Quotes] DROP CONSTRAINT [FK_Quotes_Zones_ZoneId];
END;

IF NOT EXISTS (
    SELECT * FROM [ops].[__EFMigrationsHistory]
    WHERE [MigrationId] = N'20261019184840_RoutesAndModes'
)
BEGIN
    ALTER TABLE [ops].[RateCards] DROP CONSTRAINT [FK_RateCards_Zones_ZoneId];
END;

IF NOT EXISTS (
    SELECT * FROM [ops].[__EFMigrationsHistory]
    WHERE [MigrationId] = N'20261019184840_RoutesAndModes'
)
BEGIN
    ALTER TABLE [ops].[Shipments] DROP CONSTRAINT [FK_Shipments_Zones_DestinationZoneId];
END;

IF NOT EXISTS (
    SELECT * FROM [ops].[__EFMigrationsHistory]
    WHERE [MigrationId] = N'20261019184840_RoutesAndModes'
)
BEGIN
    DROP INDEX [IX_RateCards_TenantId_ServiceCode_ZoneId_CustomerId] ON [ops].[RateCards];
END;

IF NOT EXISTS (
    SELECT * FROM [ops].[__EFMigrationsHistory]
    WHERE [MigrationId] = N'20261019184840_RoutesAndModes'
)
BEGIN
    DROP INDEX [IX_InsurancePlans_TenantId] ON [ops].[InsurancePlans];
END;

IF NOT EXISTS (
    SELECT * FROM [ops].[__EFMigrationsHistory]
    WHERE [MigrationId] = N'20261019184840_RoutesAndModes'
)
BEGIN
    DROP INDEX [IX_RateCards_ZoneId] ON [ops].[RateCards];
END;

IF NOT EXISTS (
    SELECT * FROM [ops].[__EFMigrationsHistory]
    WHERE [MigrationId] = N'20261019184840_RoutesAndModes'
)
BEGIN
    DROP INDEX [IX_Quotes_ZoneId] ON [ops].[Quotes];
END;

IF NOT EXISTS (
    SELECT * FROM [ops].[__EFMigrationsHistory]
    WHERE [MigrationId] = N'20261019184840_RoutesAndModes'
)
BEGIN
    DROP INDEX [IX_ChargeExtras_ZoneId] ON [ops].[ChargeExtras];
END;

IF NOT EXISTS (
    SELECT * FROM [ops].[__EFMigrationsHistory]
    WHERE [MigrationId] = N'20261019184840_RoutesAndModes'
)
BEGIN
    DROP INDEX [IX_Shipments_DestinationZoneId] ON [ops].[Shipments];
END;

IF NOT EXISTS (
    SELECT * FROM [ops].[__EFMigrationsHistory]
    WHERE [MigrationId] = N'20261019184840_RoutesAndModes'
)
BEGIN
    ALTER TABLE [ops].[Warehouses] ADD [DeliversHome] bit NOT NULL DEFAULT CAST(0 AS bit);
END;

IF NOT EXISTS (
    SELECT * FROM [ops].[__EFMigrationsHistory]
    WHERE [MigrationId] = N'20261019184840_RoutesAndModes'
)
BEGIN
    ALTER TABLE [ops].[Warehouses] ADD [HomeArea] nvarchar(max) NOT NULL DEFAULT N'[]';
END;

IF NOT EXISTS (
    SELECT * FROM [ops].[__EFMigrationsHistory]
    WHERE [MigrationId] = N'20261019184840_RoutesAndModes'
)
BEGIN
    ALTER TABLE [ops].[Warehouses] ADD [HubWarehouseId] uniqueidentifier NULL;
END;

IF NOT EXISTS (
    SELECT * FROM [ops].[__EFMigrationsHistory]
    WHERE [MigrationId] = N'20261019184840_RoutesAndModes'
)
BEGIN
    ALTER TABLE [ops].[Warehouses] ADD [OperatedBy] int NOT NULL DEFAULT 1;
END;

IF NOT EXISTS (
    SELECT * FROM [ops].[__EFMigrationsHistory]
    WHERE [MigrationId] = N'20261019184840_RoutesAndModes'
)
BEGIN
    ALTER TABLE [ops].[Warehouses] ADD [PartnerEmail] nvarchar(254) NULL;
END;

IF NOT EXISTS (
    SELECT * FROM [ops].[__EFMigrationsHistory]
    WHERE [MigrationId] = N'20261019184840_RoutesAndModes'
)
BEGIN
    ALTER TABLE [ops].[Warehouses] ADD [PartnerName] nvarchar(100) NULL;
END;

IF NOT EXISTS (
    SELECT * FROM [ops].[__EFMigrationsHistory]
    WHERE [MigrationId] = N'20261019184840_RoutesAndModes'
)
BEGIN
    ALTER TABLE [ops].[Warehouses] ADD [PartnerPhone] varchar(20) NULL;
END;

IF NOT EXISTS (
    SELECT * FROM [ops].[__EFMigrationsHistory]
    WHERE [MigrationId] = N'20261019184840_RoutesAndModes'
)
BEGIN
    ALTER TABLE [ops].[Shipments] ADD [DestinationWarehouseId] uniqueidentifier NULL;
END;

IF NOT EXISTS (
    SELECT * FROM [ops].[__EFMigrationsHistory]
    WHERE [MigrationId] = N'20261019184840_RoutesAndModes'
)
BEGIN
    ALTER TABLE [ops].[Shipments] ADD [InsuranceAcceptedUtc] datetimeoffset NULL;
END;

IF NOT EXISTS (
    SELECT * FROM [ops].[__EFMigrationsHistory]
    WHERE [MigrationId] = N'20261019184840_RoutesAndModes'
)
BEGIN
    ALTER TABLE [ops].[RateCards] ADD [OriginWarehouseId] uniqueidentifier NULL;
END;

IF NOT EXISTS (
    SELECT * FROM [ops].[__EFMigrationsHistory]
    WHERE [MigrationId] = N'20261019184840_RoutesAndModes'
)
BEGIN
    ALTER TABLE [ops].[RateCards] ADD [DestinationWarehouseId] uniqueidentifier NULL;
END;

IF NOT EXISTS (
    SELECT * FROM [ops].[__EFMigrationsHistory]
    WHERE [MigrationId] = N'20261019184840_RoutesAndModes'
)
BEGIN
    ALTER TABLE [ops].[RateCards] ADD [Customs] int NOT NULL DEFAULT 2;
END;

IF NOT EXISTS (
    SELECT * FROM [ops].[__EFMigrationsHistory]
    WHERE [MigrationId] = N'20261019184840_RoutesAndModes'
)
BEGIN
    ALTER TABLE [ops].[Quotes] ADD [OriginWarehouseId] uniqueidentifier NULL;
END;

IF NOT EXISTS (
    SELECT * FROM [ops].[__EFMigrationsHistory]
    WHERE [MigrationId] = N'20261019184840_RoutesAndModes'
)
BEGIN
    ALTER TABLE [ops].[Quotes] ADD [DestinationWarehouseId] uniqueidentifier NULL;
END;

IF NOT EXISTS (
    SELECT * FROM [ops].[__EFMigrationsHistory]
    WHERE [MigrationId] = N'20261019184840_RoutesAndModes'
)
BEGIN
    ALTER TABLE [ops].[InsurancePlans] ADD [Mode] int NOT NULL DEFAULT 1;
END;

IF NOT EXISTS (
    SELECT * FROM [ops].[__EFMigrationsHistory]
    WHERE [MigrationId] = N'20261019184840_RoutesAndModes'
)
BEGIN
    ALTER TABLE [ops].[ChargeExtras] ADD [Mode] int NULL;
END;

IF NOT EXISTS (
    SELECT * FROM [ops].[__EFMigrationsHistory]
    WHERE [MigrationId] = N'20261019184840_RoutesAndModes'
)
BEGIN
    ALTER TABLE [ops].[ChargeExtras] ADD [OriginWarehouseId] uniqueidentifier NULL;
END;

IF NOT EXISTS (
    SELECT * FROM [ops].[__EFMigrationsHistory]
    WHERE [MigrationId] = N'20261019184840_RoutesAndModes'
)
BEGIN
    ALTER TABLE [ops].[ChargeExtras] ADD [DestinationWarehouseId] uniqueidentifier NULL;
END;

IF NOT EXISTS (
    SELECT * FROM [ops].[__EFMigrationsHistory]
    WHERE [MigrationId] = N'20261019184840_RoutesAndModes'
)
BEGIN
    EXEC(N'CREATE TABLE [ops].[ZoneWarehouseMap] ([ZoneId] uniqueidentifier NOT NULL PRIMARY KEY, [WarehouseId] uniqueidentifier NULL);
    INSERT INTO [ops].[ZoneWarehouseMap] ([ZoneId], [WarehouseId])
    SELECT z.[Id], COALESCE(
        (SELECT TOP 1 w.[Id] FROM [ops].[Warehouses] w WHERE w.[TenantId] = z.[TenantId] AND w.[Status] = 0
            AND w.[BranchId] IN (SELECT TRY_CONVERT(uniqueidentifier, p.[value]) FROM OPENJSON(CASE WHEN ISJSON(z.[PickupBranchIds]) = 1 THEN z.[PickupBranchIds] ELSE N''[]'' END) p) ORDER BY CASE WHEN (w.[Roles] & 4) = 4 THEN 0 WHEN (w.[Roles] & 2) = 2 THEN 1 ELSE 2 END, w.[Code]),
        (SELECT TOP 1 w.[Id] FROM [ops].[Warehouses] w WHERE w.[TenantId] = z.[TenantId] AND w.[Status] = 0 AND w.[BranchId] = z.[Id] ORDER BY CASE WHEN (w.[Roles] & 4) = 4 THEN 0 WHEN (w.[Roles] & 2) = 2 THEN 1 ELSE 2 END, w.[Code]),
        (SELECT w.[Id] FROM [ops].[Warehouses] w WHERE w.[Id] = z.[HubWarehouseId]))
    FROM [ops].[Zones] z;');
END;

IF NOT EXISTS (
    SELECT * FROM [ops].[__EFMigrationsHistory]
    WHERE [MigrationId] = N'20261019184840_RoutesAndModes'
)
BEGIN
    EXEC(N'UPDATE w SET
        [Roles] = w.[Roles] | CASE WHEN a.[Pickup] = 1 THEN 4 ELSE 0 END,
        [DeliversHome] = a.[Home],
        [HomeArea] = CASE WHEN a.[Home] = 1 AND a.[Anywhere] = 0 THEN ISNULL((SELECT N''['' + STRING_AGG(N''"'' + STRING_ESCAPE(c.[City], ''json'') + N''"'', N'','') + N'']''
            FROM (SELECT DISTINCT TRIM(cc.[value]) AS [City]
                FROM [ops].[Zones] zz JOIN [ops].[ZoneWarehouseMap] m ON m.[ZoneId] = zz.[Id]
                CROSS APPLY OPENJSON(CASE WHEN ISJSON(zz.[Cities]) = 1 THEN zz.[Cities] ELSE N''[]'' END) cc
                WHERE m.[WarehouseId] = w.[Id] AND zz.[IsActive] = 1 AND (zz.[Delivery] & 2) = 2 AND TRIM(cc.[value]) <> N'''') c), N''[]'') ELSE N''[]'' END,
        [HubWarehouseId] = (SELECT TOP 1 zz.[HubWarehouseId] FROM [ops].[Zones] zz JOIN [ops].[ZoneWarehouseMap] m ON m.[ZoneId] = zz.[Id]
            WHERE m.[WarehouseId] = w.[Id] AND zz.[IsActive] = 1 AND zz.[HubWarehouseId] IS NOT NULL AND zz.[HubWarehouseId] <> w.[Id] ORDER BY zz.[Code])
    FROM [ops].[Warehouses] w
    CROSS APPLY (SELECT
            MAX(CASE WHEN (zz.[Delivery] & 1) = 1 THEN 1 ELSE 0 END) AS [Pickup],
            MAX(CASE WHEN (zz.[Delivery] & 2) = 2 THEN 1 ELSE 0 END) AS [Home],
            MAX(CASE WHEN (zz.[Delivery] & 2) = 2 AND (CASE WHEN ISJSON(zz.[Cities]) = 1 THEN JSON_VALUE(zz.[Cities], ''$[0]'') END) IS NULL THEN 1 ELSE 0 END) AS [Anywhere],
            COUNT(*) AS [Zones]
        FROM [ops].[Zones] zz JOIN [ops].[ZoneWarehouseMap] m ON m.[ZoneId] = zz.[Id]
        WHERE m.[WarehouseId] = w.[Id] AND zz.[IsActive] = 1) a
    WHERE a.[Zones] > 0;');
END;

IF NOT EXISTS (
    SELECT * FROM [ops].[__EFMigrationsHistory]
    WHERE [MigrationId] = N'20261019184840_RoutesAndModes'
)
BEGIN
    EXEC(N'UPDATE c SET [DestinationWarehouseId] = m.[WarehouseId], [IsActive] = CASE WHEN m.[WarehouseId] IS NULL THEN 0 ELSE c.[IsActive] END
    FROM [ops].[RateCards] c JOIN [ops].[ZoneWarehouseMap] m ON m.[ZoneId] = c.[ZoneId];');
END;

IF NOT EXISTS (
    SELECT * FROM [ops].[__EFMigrationsHistory]
    WHERE [MigrationId] = N'20261019184840_RoutesAndModes'
)
BEGIN
    EXEC(N';WITH [ranked] AS (
        SELECT c.[Id], ROW_NUMBER() OVER (PARTITION BY c.[TenantId], c.[ServiceCode], c.[OriginWarehouseId], c.[DestinationWarehouseId], c.[CustomerId] ORDER BY c.[IsActive] DESC, c.[CreatedUtc]) AS [n]
        FROM [ops].[RateCards] c)
    DELETE FROM [ops].[RateCards] WHERE [Id] IN (SELECT [Id] FROM [ranked] WHERE [n] > 1);');
END;

IF NOT EXISTS (
    SELECT * FROM [ops].[__EFMigrationsHistory]
    WHERE [MigrationId] = N'20261019184840_RoutesAndModes'
)
BEGIN
    EXEC(N'UPDATE e SET [DestinationWarehouseId] = m.[WarehouseId], [IsActive] = CASE WHEN m.[WarehouseId] IS NULL THEN 0 ELSE e.[IsActive] END
    FROM [ops].[ChargeExtras] e JOIN [ops].[ZoneWarehouseMap] m ON m.[ZoneId] = e.[ZoneId];');
END;

IF NOT EXISTS (
    SELECT * FROM [ops].[__EFMigrationsHistory]
    WHERE [MigrationId] = N'20261019184840_RoutesAndModes'
)
BEGIN
    EXEC(N'UPDATE q SET [DestinationWarehouseId] = m.[WarehouseId], [OriginWarehouseId] = NULL
    FROM [ops].[Quotes] q JOIN [ops].[ZoneWarehouseMap] m ON m.[ZoneId] = q.[ZoneId];');
END;

IF NOT EXISTS (
    SELECT * FROM [ops].[__EFMigrationsHistory]
    WHERE [MigrationId] = N'20261019184840_RoutesAndModes'
)
BEGIN
    EXEC(N'UPDATE s SET [DestinationWarehouseId] = m.[WarehouseId]
    FROM [ops].[Shipments] s JOIN [ops].[ZoneWarehouseMap] m ON m.[ZoneId] = s.[DestinationZoneId];');
END;

IF NOT EXISTS (
    SELECT * FROM [ops].[__EFMigrationsHistory]
    WHERE [MigrationId] = N'20261019184840_RoutesAndModes'
)
BEGIN
    EXEC(N'UPDATE p SET [Versions] = ISNULL((SELECT N''['' + STRING_AGG(JSON_MODIFY(v.[value], ''$.Coverage'', JSON_QUERY(N''{"Cover":1,"InsurerName":null,"PolicyNumber":null,"InsurerContact":null,"Risks":3,"Exclusions":511,"OtherExclusions":null,"LiabilityPerUnit":null,"LiabilityPerShipment":null,"Payout":2,"DeductibleAmount":null,"DeductiblePercent":null,"MaxPerItem":null,"DamageClaimDays":7,"LossClaimDays":21,"Proof":3,"FiledBy":1,"TermsEn":null,"TermsFr":null,"TermsEs":null}'')), N'','') WITHIN GROUP (ORDER BY CONVERT(int, v.[key])) + N'']''
        FROM OPENJSON(CASE WHEN ISJSON(p.[Versions]) = 1 THEN p.[Versions] ELSE N''[]'' END) v), N''[]''), [Mode] = 1
    FROM [ops].[InsurancePlans] p
    WHERE JSON_QUERY(p.[Versions], ''$[0].Coverage'') IS NULL;');
END;

IF NOT EXISTS (
    SELECT * FROM [ops].[__EFMigrationsHistory]
    WHERE [MigrationId] = N'20261019184840_RoutesAndModes'
)
BEGIN
    EXEC(N'INSERT INTO [ops].[InsurancePlans] ([Id], [TenantId], [Mode], [IsActive], [Versions], [CreatedUtc])
    SELECT NEWID(), p.[TenantId], m.[Mode], p.[IsActive], p.[Versions], SYSDATETIMEOFFSET()
    FROM [ops].[InsurancePlans] p CROSS JOIN (VALUES (2), (3)) m([Mode])
    WHERE p.[Mode] = 1 AND NOT EXISTS (SELECT 1 FROM [ops].[InsurancePlans] o WHERE o.[TenantId] = p.[TenantId] AND o.[Mode] = m.[Mode]);');
END;

IF NOT EXISTS (
    SELECT * FROM [ops].[__EFMigrationsHistory]
    WHERE [MigrationId] = N'20261019184840_RoutesAndModes'
)
BEGIN
    EXEC(N'DROP TABLE [ops].[ZoneWarehouseMap];');
END;

IF NOT EXISTS (
    SELECT * FROM [ops].[__EFMigrationsHistory]
    WHERE [MigrationId] = N'20261019184840_RoutesAndModes'
)
BEGIN
    DECLARE @var20 nvarchar(max);
    SELECT @var20 = QUOTENAME([d].[name])
    FROM [sys].[default_constraints] [d]
    INNER JOIN [sys].[columns] [c] ON [d].[parent_column_id] = [c].[column_id] AND [d].[parent_object_id] = [c].[object_id]
    WHERE ([d].[parent_object_id] = OBJECT_ID(N'[ops].[RateCards]') AND [c].[name] = N'ZoneId');
    IF @var20 IS NOT NULL EXEC(N'ALTER TABLE [ops].[RateCards] DROP CONSTRAINT ' + @var20 + ';');
    ALTER TABLE [ops].[RateCards] DROP COLUMN [ZoneId];
END;

IF NOT EXISTS (
    SELECT * FROM [ops].[__EFMigrationsHistory]
    WHERE [MigrationId] = N'20261019184840_RoutesAndModes'
)
BEGIN
    DECLARE @var21 nvarchar(max);
    SELECT @var21 = QUOTENAME([d].[name])
    FROM [sys].[default_constraints] [d]
    INNER JOIN [sys].[columns] [c] ON [d].[parent_column_id] = [c].[column_id] AND [d].[parent_object_id] = [c].[object_id]
    WHERE ([d].[parent_object_id] = OBJECT_ID(N'[ops].[Quotes]') AND [c].[name] = N'ZoneId');
    IF @var21 IS NOT NULL EXEC(N'ALTER TABLE [ops].[Quotes] DROP CONSTRAINT ' + @var21 + ';');
    ALTER TABLE [ops].[Quotes] DROP COLUMN [ZoneId];
END;

IF NOT EXISTS (
    SELECT * FROM [ops].[__EFMigrationsHistory]
    WHERE [MigrationId] = N'20261019184840_RoutesAndModes'
)
BEGIN
    DECLARE @var22 nvarchar(max);
    SELECT @var22 = QUOTENAME([d].[name])
    FROM [sys].[default_constraints] [d]
    INNER JOIN [sys].[columns] [c] ON [d].[parent_column_id] = [c].[column_id] AND [d].[parent_object_id] = [c].[object_id]
    WHERE ([d].[parent_object_id] = OBJECT_ID(N'[ops].[ChargeExtras]') AND [c].[name] = N'ZoneId');
    IF @var22 IS NOT NULL EXEC(N'ALTER TABLE [ops].[ChargeExtras] DROP CONSTRAINT ' + @var22 + ';');
    ALTER TABLE [ops].[ChargeExtras] DROP COLUMN [ZoneId];
END;

IF NOT EXISTS (
    SELECT * FROM [ops].[__EFMigrationsHistory]
    WHERE [MigrationId] = N'20261019184840_RoutesAndModes'
)
BEGIN
    DECLARE @var23 nvarchar(max);
    SELECT @var23 = QUOTENAME([d].[name])
    FROM [sys].[default_constraints] [d]
    INNER JOIN [sys].[columns] [c] ON [d].[parent_column_id] = [c].[column_id] AND [d].[parent_object_id] = [c].[object_id]
    WHERE ([d].[parent_object_id] = OBJECT_ID(N'[ops].[Shipments]') AND [c].[name] = N'DestinationZoneId');
    IF @var23 IS NOT NULL EXEC(N'ALTER TABLE [ops].[Shipments] DROP CONSTRAINT ' + @var23 + ';');
    ALTER TABLE [ops].[Shipments] DROP COLUMN [DestinationZoneId];
END;

IF NOT EXISTS (
    SELECT * FROM [ops].[__EFMigrationsHistory]
    WHERE [MigrationId] = N'20261019184840_RoutesAndModes'
)
BEGIN
    DROP TABLE [ops].[Zones];
END;

IF NOT EXISTS (
    SELECT * FROM [ops].[__EFMigrationsHistory]
    WHERE [MigrationId] = N'20261019184840_RoutesAndModes'
)
BEGIN
    CREATE INDEX [IX_Warehouses_HubWarehouseId] ON [ops].[Warehouses] ([HubWarehouseId]);
END;

IF NOT EXISTS (
    SELECT * FROM [ops].[__EFMigrationsHistory]
    WHERE [MigrationId] = N'20261019184840_RoutesAndModes'
)
BEGIN
    CREATE INDEX [IX_Shipments_DestinationWarehouseId] ON [ops].[Shipments] ([DestinationWarehouseId]);
END;

IF NOT EXISTS (
    SELECT * FROM [ops].[__EFMigrationsHistory]
    WHERE [MigrationId] = N'20261019184840_RoutesAndModes'
)
BEGIN
    CREATE INDEX [IX_RateCards_OriginWarehouseId] ON [ops].[RateCards] ([OriginWarehouseId]);
END;

IF NOT EXISTS (
    SELECT * FROM [ops].[__EFMigrationsHistory]
    WHERE [MigrationId] = N'20261019184840_RoutesAndModes'
)
BEGIN
    CREATE INDEX [IX_RateCards_DestinationWarehouseId] ON [ops].[RateCards] ([DestinationWarehouseId]);
END;

IF NOT EXISTS (
    SELECT * FROM [ops].[__EFMigrationsHistory]
    WHERE [MigrationId] = N'20261019184840_RoutesAndModes'
)
BEGIN
    CREATE INDEX [IX_Quotes_OriginWarehouseId] ON [ops].[Quotes] ([OriginWarehouseId]);
END;

IF NOT EXISTS (
    SELECT * FROM [ops].[__EFMigrationsHistory]
    WHERE [MigrationId] = N'20261019184840_RoutesAndModes'
)
BEGIN
    CREATE INDEX [IX_Quotes_DestinationWarehouseId] ON [ops].[Quotes] ([DestinationWarehouseId]);
END;

IF NOT EXISTS (
    SELECT * FROM [ops].[__EFMigrationsHistory]
    WHERE [MigrationId] = N'20261019184840_RoutesAndModes'
)
BEGIN
    CREATE INDEX [IX_ChargeExtras_OriginWarehouseId] ON [ops].[ChargeExtras] ([OriginWarehouseId]);
END;

IF NOT EXISTS (
    SELECT * FROM [ops].[__EFMigrationsHistory]
    WHERE [MigrationId] = N'20261019184840_RoutesAndModes'
)
BEGIN
    CREATE INDEX [IX_ChargeExtras_DestinationWarehouseId] ON [ops].[ChargeExtras] ([DestinationWarehouseId]);
END;

IF NOT EXISTS (
    SELECT * FROM [ops].[__EFMigrationsHistory]
    WHERE [MigrationId] = N'20261019184840_RoutesAndModes'
)
BEGIN
    CREATE INDEX [IX_InsurancePlans_TenantId] ON [ops].[InsurancePlans] ([TenantId]);
END;

IF NOT EXISTS (
    SELECT * FROM [ops].[__EFMigrationsHistory]
    WHERE [MigrationId] = N'20261019184840_RoutesAndModes'
)
BEGIN
    CREATE UNIQUE INDEX [IX_RateCards_TenantId_ServiceCode_OriginWarehouseId_DestinationWarehouseId_CustomerId] ON [ops].[RateCards] ([TenantId], [ServiceCode], [OriginWarehouseId], [DestinationWarehouseId], [CustomerId]);
END;

IF NOT EXISTS (
    SELECT * FROM [ops].[__EFMigrationsHistory]
    WHERE [MigrationId] = N'20261019184840_RoutesAndModes'
)
BEGIN
    CREATE UNIQUE INDEX [IX_InsurancePlans_TenantId_Mode] ON [ops].[InsurancePlans] ([TenantId], [Mode]);
END;

IF NOT EXISTS (
    SELECT * FROM [ops].[__EFMigrationsHistory]
    WHERE [MigrationId] = N'20261019184840_RoutesAndModes'
)
BEGIN
    ALTER TABLE [ops].[ChargeExtras] ADD CONSTRAINT [FK_ChargeExtras_Warehouses_DestinationWarehouseId] FOREIGN KEY ([DestinationWarehouseId]) REFERENCES [ops].[Warehouses] ([Id]) ON DELETE NO ACTION;
END;

IF NOT EXISTS (
    SELECT * FROM [ops].[__EFMigrationsHistory]
    WHERE [MigrationId] = N'20261019184840_RoutesAndModes'
)
BEGIN
    ALTER TABLE [ops].[ChargeExtras] ADD CONSTRAINT [FK_ChargeExtras_Warehouses_OriginWarehouseId] FOREIGN KEY ([OriginWarehouseId]) REFERENCES [ops].[Warehouses] ([Id]) ON DELETE NO ACTION;
END;

IF NOT EXISTS (
    SELECT * FROM [ops].[__EFMigrationsHistory]
    WHERE [MigrationId] = N'20261019184840_RoutesAndModes'
)
BEGIN
    ALTER TABLE [ops].[Quotes] ADD CONSTRAINT [FK_Quotes_Warehouses_DestinationWarehouseId] FOREIGN KEY ([DestinationWarehouseId]) REFERENCES [ops].[Warehouses] ([Id]) ON DELETE NO ACTION;
END;

IF NOT EXISTS (
    SELECT * FROM [ops].[__EFMigrationsHistory]
    WHERE [MigrationId] = N'20261019184840_RoutesAndModes'
)
BEGIN
    ALTER TABLE [ops].[Quotes] ADD CONSTRAINT [FK_Quotes_Warehouses_OriginWarehouseId] FOREIGN KEY ([OriginWarehouseId]) REFERENCES [ops].[Warehouses] ([Id]) ON DELETE NO ACTION;
END;

IF NOT EXISTS (
    SELECT * FROM [ops].[__EFMigrationsHistory]
    WHERE [MigrationId] = N'20261019184840_RoutesAndModes'
)
BEGIN
    ALTER TABLE [ops].[RateCards] ADD CONSTRAINT [FK_RateCards_Warehouses_DestinationWarehouseId] FOREIGN KEY ([DestinationWarehouseId]) REFERENCES [ops].[Warehouses] ([Id]) ON DELETE NO ACTION;
END;

IF NOT EXISTS (
    SELECT * FROM [ops].[__EFMigrationsHistory]
    WHERE [MigrationId] = N'20261019184840_RoutesAndModes'
)
BEGIN
    ALTER TABLE [ops].[RateCards] ADD CONSTRAINT [FK_RateCards_Warehouses_OriginWarehouseId] FOREIGN KEY ([OriginWarehouseId]) REFERENCES [ops].[Warehouses] ([Id]) ON DELETE NO ACTION;
END;

IF NOT EXISTS (
    SELECT * FROM [ops].[__EFMigrationsHistory]
    WHERE [MigrationId] = N'20261019184840_RoutesAndModes'
)
BEGIN
    ALTER TABLE [ops].[Shipments] ADD CONSTRAINT [FK_Shipments_Warehouses_DestinationWarehouseId] FOREIGN KEY ([DestinationWarehouseId]) REFERENCES [ops].[Warehouses] ([Id]) ON DELETE NO ACTION;
END;

IF NOT EXISTS (
    SELECT * FROM [ops].[__EFMigrationsHistory]
    WHERE [MigrationId] = N'20261019184840_RoutesAndModes'
)
BEGIN
    ALTER TABLE [ops].[Warehouses] ADD CONSTRAINT [FK_Warehouses_Warehouses_HubWarehouseId] FOREIGN KEY ([HubWarehouseId]) REFERENCES [ops].[Warehouses] ([Id]) ON DELETE NO ACTION;
END;

IF NOT EXISTS (
    SELECT * FROM [ops].[__EFMigrationsHistory]
    WHERE [MigrationId] = N'20261019184840_RoutesAndModes'
)
BEGIN
    INSERT INTO [ops].[__EFMigrationsHistory] ([MigrationId], [ProductVersion])
    VALUES (N'20261019184840_RoutesAndModes', N'10.0.15');
END;

COMMIT;
GO

BEGIN TRANSACTION;
IF NOT EXISTS (
    SELECT * FROM [ops].[__EFMigrationsHistory]
    WHERE [MigrationId] = N'20261019222905_OriginIntake'
)
BEGIN
    ALTER TABLE [ops].[Shipments] ADD [RequestKey] varchar(60) NULL;
END;

IF NOT EXISTS (
    SELECT * FROM [ops].[__EFMigrationsHistory]
    WHERE [MigrationId] = N'20261019222905_OriginIntake'
)
BEGIN
    ALTER TABLE [ops].[Shipments] ADD [ServiceCode] varchar(40) NULL;
END;

IF NOT EXISTS (
    SELECT * FROM [ops].[__EFMigrationsHistory]
    WHERE [MigrationId] = N'20261019222905_OriginIntake'
)
BEGIN
    ALTER TABLE [ops].[PreAlerts] ADD [WarehouseId] uniqueidentifier NULL;
END;

IF NOT EXISTS (
    SELECT * FROM [ops].[__EFMigrationsHistory]
    WHERE [MigrationId] = N'20261019222905_OriginIntake'
)
BEGIN
    EXEC(N'UPDATE p SET [WarehouseId] = COALESCE(
        (SELECT s.[OriginWarehouseId] FROM [ops].[Shipments] s WHERE s.[Id] = p.[ShipmentId]),
        (SELECT r.[WarehouseId] FROM [ops].[Parcels] r WHERE r.[Id] = p.[ParcelId]),
        (SELECT TOP 1 w.[Id] FROM [ops].[Warehouses] w WHERE w.[TenantId] = p.[TenantId] AND w.[Status] = 0 AND (w.[Roles] & 1) = 1 ORDER BY w.[Code]))
    FROM [ops].[PreAlerts] p WHERE p.[WarehouseId] IS NULL;');
END;

IF NOT EXISTS (
    SELECT * FROM [ops].[__EFMigrationsHistory]
    WHERE [MigrationId] = N'20261019222905_OriginIntake'
)
BEGIN
    ALTER TABLE [ops].[Warehouses] ADD CONSTRAINT [AK_Warehouses_TenantId_Id] UNIQUE ([TenantId], [Id]);
END;

IF NOT EXISTS (
    SELECT * FROM [ops].[__EFMigrationsHistory]
    WHERE [MigrationId] = N'20261019222905_OriginIntake'
)
BEGIN
    EXEC(N'CREATE UNIQUE INDEX [IX_Shipments_TenantId_CustomerId_RequestKey] ON [ops].[Shipments] ([TenantId], [CustomerId], [RequestKey]) WHERE [RequestKey] IS NOT NULL');
END;

IF NOT EXISTS (
    SELECT * FROM [ops].[__EFMigrationsHistory]
    WHERE [MigrationId] = N'20261019222905_OriginIntake'
)
BEGIN
    CREATE INDEX [IX_PreAlerts_TenantId_WarehouseId_Status_ExpectedDate] ON [ops].[PreAlerts] ([TenantId], [WarehouseId], [Status], [ExpectedDate]);
END;

IF NOT EXISTS (
    SELECT * FROM [ops].[__EFMigrationsHistory]
    WHERE [MigrationId] = N'20261019222905_OriginIntake'
)
BEGIN
    ALTER TABLE [ops].[PreAlerts] ADD CONSTRAINT [FK_PreAlerts_Warehouses_TenantId_WarehouseId] FOREIGN KEY ([TenantId], [WarehouseId]) REFERENCES [ops].[Warehouses] ([TenantId], [Id]) ON DELETE NO ACTION;
END;

IF NOT EXISTS (
    SELECT * FROM [ops].[__EFMigrationsHistory]
    WHERE [MigrationId] = N'20261019222905_OriginIntake'
)
BEGIN
    INSERT INTO [ops].[__EFMigrationsHistory] ([MigrationId], [ProductVersion])
    VALUES (N'20261019222905_OriginIntake', N'10.0.15');
END;

COMMIT;
GO

BEGIN TRANSACTION;
IF NOT EXISTS (
    SELECT * FROM [ops].[__EFMigrationsHistory]
    WHERE [MigrationId] = N'20261019224620_ShippingLabels'
)
BEGIN
    ALTER TABLE [ops].[Shipments] ADD [Number] varchar(20) NULL;
END;

IF NOT EXISTS (
    SELECT * FROM [ops].[__EFMigrationsHistory]
    WHERE [MigrationId] = N'20261019224620_ShippingLabels'
)
BEGIN
    ALTER TABLE [ops].[Parcels] ADD [ShippingLabelUtc] datetimeoffset NULL;
END;

IF NOT EXISTS (
    SELECT * FROM [ops].[__EFMigrationsHistory]
    WHERE [MigrationId] = N'20261019224620_ShippingLabels'
)
BEGIN
    ALTER TABLE [ops].[LabelPrinters] ADD [Media] int NOT NULL DEFAULT 1;
END;

IF NOT EXISTS (
    SELECT * FROM [ops].[__EFMigrationsHistory]
    WHERE [MigrationId] = N'20261019224620_ShippingLabels'
)
BEGIN
    EXEC(N'CREATE UNIQUE INDEX [IX_Shipments_TenantId_Number] ON [ops].[Shipments] ([TenantId], [Number]) WHERE [Number] IS NOT NULL');
END;

IF NOT EXISTS (
    SELECT * FROM [ops].[__EFMigrationsHistory]
    WHERE [MigrationId] = N'20261019224620_ShippingLabels'
)
BEGIN
    CREATE INDEX [IX_Parcels_TenantId_WarehouseId_ShippingLabelUtc] ON [ops].[Parcels] ([TenantId], [WarehouseId], [ShippingLabelUtc]);
END;

IF NOT EXISTS (
    SELECT * FROM [ops].[__EFMigrationsHistory]
    WHERE [MigrationId] = N'20261019224620_ShippingLabels'
)
BEGIN
    INSERT INTO [ops].[__EFMigrationsHistory] ([MigrationId], [ProductVersion])
    VALUES (N'20261019224620_ShippingLabels', N'10.0.15');
END;

COMMIT;
GO

BEGIN TRANSACTION;
IF NOT EXISTS (
    SELECT * FROM [ops].[__EFMigrationsHistory]
    WHERE [MigrationId] = N'20261019233034_UndeclaredParcels'
)
BEGIN
    ALTER TABLE [ops].[TenantSettings] ADD [StorageFeePerDay] decimal(12,2) NULL;
END;

IF NOT EXISTS (
    SELECT * FROM [ops].[__EFMigrationsHistory]
    WHERE [MigrationId] = N'20261019233034_UndeclaredParcels'
)
BEGIN
    ALTER TABLE [ops].[TenantSettings] ADD [StorageFreeDays] int NOT NULL DEFAULT 30;
END;

IF NOT EXISTS (
    SELECT * FROM [ops].[__EFMigrationsHistory]
    WHERE [MigrationId] = N'20261019233034_UndeclaredParcels'
)
BEGIN
    ALTER TABLE [ops].[Parcels] ADD [LabelCode] varchar(20) NULL;
END;

IF NOT EXISTS (
    SELECT * FROM [ops].[__EFMigrationsHistory]
    WHERE [MigrationId] = N'20261019233034_UndeclaredParcels'
)
BEGIN
    ALTER TABLE [ops].[Parcels] ADD [LabelName] nvarchar(100) NULL;
END;

IF NOT EXISTS (
    SELECT * FROM [ops].[__EFMigrationsHistory]
    WHERE [MigrationId] = N'20261019233034_UndeclaredParcels'
)
BEGIN
    ALTER TABLE [ops].[Parcels] ADD [LabelSender] nvarchar(100) NULL;
END;

IF NOT EXISTS (
    SELECT * FROM [ops].[__EFMigrationsHistory]
    WHERE [MigrationId] = N'20261019233034_UndeclaredParcels'
)
BEGIN
    ALTER TABLE [ops].[Parcels] ADD [StorageFeePerDay] decimal(12,2) NULL;
END;

IF NOT EXISTS (
    SELECT * FROM [ops].[__EFMigrationsHistory]
    WHERE [MigrationId] = N'20261019233034_UndeclaredParcels'
)
BEGIN
    ALTER TABLE [ops].[Parcels] ADD [StorageFreeDays] int NULL;
END;

IF NOT EXISTS (
    SELECT * FROM [ops].[__EFMigrationsHistory]
    WHERE [MigrationId] = N'20261019233034_UndeclaredParcels'
)
BEGIN
    CREATE TABLE [ops].[StockCounts] (
        [Id] uniqueidentifier NOT NULL,
        [WarehouseId] uniqueidentifier NOT NULL,
        [StartedByUserId] uniqueidentifier NOT NULL,
        [ClosedUtc] datetimeoffset NULL,
        [ClosedByUserId] uniqueidentifier NULL,
        [OpenWarehouseId] uniqueidentifier NULL,
        [RowVersion] rowversion NULL,
        [CreatedUtc] datetimeoffset NOT NULL,
        [LastModifiedUtc] datetimeoffset NULL,
        [TenantId] uniqueidentifier NOT NULL,
        [Lines] nvarchar(max) NULL,
        CONSTRAINT [PK_StockCounts] PRIMARY KEY ([Id]),
        CONSTRAINT [FK_StockCounts_Warehouses_WarehouseId] FOREIGN KEY ([WarehouseId]) REFERENCES [ops].[Warehouses] ([Id]) ON DELETE NO ACTION
    );
END;

IF NOT EXISTS (
    SELECT * FROM [ops].[__EFMigrationsHistory]
    WHERE [MigrationId] = N'20261019233034_UndeclaredParcels'
)
BEGIN
    CREATE INDEX [IX_StockCounts_TenantId] ON [ops].[StockCounts] ([TenantId]);
END;

IF NOT EXISTS (
    SELECT * FROM [ops].[__EFMigrationsHistory]
    WHERE [MigrationId] = N'20261019233034_UndeclaredParcels'
)
BEGIN
    EXEC(N'CREATE UNIQUE INDEX [IX_StockCounts_TenantId_OpenWarehouseId] ON [ops].[StockCounts] ([TenantId], [OpenWarehouseId]) WHERE [OpenWarehouseId] IS NOT NULL');
END;

IF NOT EXISTS (
    SELECT * FROM [ops].[__EFMigrationsHistory]
    WHERE [MigrationId] = N'20261019233034_UndeclaredParcels'
)
BEGIN
    CREATE INDEX [IX_StockCounts_TenantId_WarehouseId_CreatedUtc] ON [ops].[StockCounts] ([TenantId], [WarehouseId], [CreatedUtc]);
END;

IF NOT EXISTS (
    SELECT * FROM [ops].[__EFMigrationsHistory]
    WHERE [MigrationId] = N'20261019233034_UndeclaredParcels'
)
BEGIN
    CREATE INDEX [IX_StockCounts_WarehouseId] ON [ops].[StockCounts] ([WarehouseId]);
END;

IF NOT EXISTS (
    SELECT * FROM [ops].[__EFMigrationsHistory]
    WHERE [MigrationId] = N'20261019233034_UndeclaredParcels'
)
BEGIN
    INSERT INTO [ops].[__EFMigrationsHistory] ([MigrationId], [ProductVersion])
    VALUES (N'20261019233034_UndeclaredParcels', N'10.0.15');
END;

COMMIT;
GO

BEGIN TRANSACTION;
IF NOT EXISTS (
    SELECT * FROM [ops].[__EFMigrationsHistory]
    WHERE [MigrationId] = N'20261020001102_Tickets'
)
BEGIN
    CREATE TABLE [ops].[Tickets] (
        [Id] uniqueidentifier NOT NULL,
        [CustomerId] uniqueidentifier NOT NULL,
        [WarehouseId] uniqueidentifier NOT NULL,
        [Status] int NOT NULL,
        [Carrier] nvarchar(40) NOT NULL,
        [TrackingNumber] varchar(40) NOT NULL,
        [Store] nvarchar(100) NULL,
        [OrderNumber] nvarchar(60) NULL,
        [DeliveredOn] date NULL,
        [Contents] nvarchar(300) NOT NULL,
        [ProofKey] nvarchar(400) NULL,
        [ProofContentType] varchar(100) NULL,
        [ProofSha256] varchar(64) NULL,
        [ParcelId] uniqueidentifier NULL,
        [ResolvedUtc] datetimeoffset NULL,
        [LastCommandKey] varchar(60) NULL,
        [RowVersion] rowversion NULL,
        [CreatedUtc] datetimeoffset NOT NULL,
        [LastModifiedUtc] datetimeoffset NULL,
        [TenantId] uniqueidentifier NOT NULL,
        [Messages] nvarchar(max) NULL,
        CONSTRAINT [PK_Tickets] PRIMARY KEY ([Id]),
        CONSTRAINT [FK_Tickets_Customers_CustomerId] FOREIGN KEY ([CustomerId]) REFERENCES [ops].[Customers] ([Id]) ON DELETE NO ACTION,
        CONSTRAINT [FK_Tickets_Warehouses_WarehouseId] FOREIGN KEY ([WarehouseId]) REFERENCES [ops].[Warehouses] ([Id]) ON DELETE NO ACTION
    );
END;

IF NOT EXISTS (
    SELECT * FROM [ops].[__EFMigrationsHistory]
    WHERE [MigrationId] = N'20261020001102_Tickets'
)
BEGIN
    CREATE INDEX [IX_Tickets_CustomerId] ON [ops].[Tickets] ([CustomerId]);
END;

IF NOT EXISTS (
    SELECT * FROM [ops].[__EFMigrationsHistory]
    WHERE [MigrationId] = N'20261020001102_Tickets'
)
BEGIN
    CREATE INDEX [IX_Tickets_TenantId] ON [ops].[Tickets] ([TenantId]);
END;

IF NOT EXISTS (
    SELECT * FROM [ops].[__EFMigrationsHistory]
    WHERE [MigrationId] = N'20261020001102_Tickets'
)
BEGIN
    CREATE INDEX [IX_Tickets_TenantId_CustomerId_CreatedUtc] ON [ops].[Tickets] ([TenantId], [CustomerId], [CreatedUtc]);
END;

IF NOT EXISTS (
    SELECT * FROM [ops].[__EFMigrationsHistory]
    WHERE [MigrationId] = N'20261020001102_Tickets'
)
BEGIN
    EXEC(N'CREATE UNIQUE INDEX [IX_Tickets_TenantId_CustomerId_TrackingNumber] ON [ops].[Tickets] ([TenantId], [CustomerId], [TrackingNumber]) WHERE [Status] <> 3');
END;

IF NOT EXISTS (
    SELECT * FROM [ops].[__EFMigrationsHistory]
    WHERE [MigrationId] = N'20261020001102_Tickets'
)
BEGIN
    CREATE INDEX [IX_Tickets_TenantId_WarehouseId_Status_CreatedUtc] ON [ops].[Tickets] ([TenantId], [WarehouseId], [Status], [CreatedUtc]);
END;

IF NOT EXISTS (
    SELECT * FROM [ops].[__EFMigrationsHistory]
    WHERE [MigrationId] = N'20261020001102_Tickets'
)
BEGIN
    CREATE INDEX [IX_Tickets_WarehouseId] ON [ops].[Tickets] ([WarehouseId]);
END;

IF NOT EXISTS (
    SELECT * FROM [ops].[__EFMigrationsHistory]
    WHERE [MigrationId] = N'20261020001102_Tickets'
)
BEGIN
    INSERT INTO [ops].[__EFMigrationsHistory] ([MigrationId], [ProductVersion])
    VALUES (N'20261020001102_Tickets', N'10.0.15');
END;

COMMIT;
GO

BEGIN TRANSACTION;
IF NOT EXISTS (
    SELECT * FROM [ops].[__EFMigrationsHistory]
    WHERE [MigrationId] = N'20261020010151_ShipmentsDesk'
)
BEGIN
    CREATE INDEX [IX_Shipments_TenantId_OriginWarehouseId_CreatedUtc] ON [ops].[Shipments] ([TenantId], [OriginWarehouseId], [CreatedUtc]);
END;

IF NOT EXISTS (
    SELECT * FROM [ops].[__EFMigrationsHistory]
    WHERE [MigrationId] = N'20261020010151_ShipmentsDesk'
)
BEGIN
    INSERT INTO [ops].[__EFMigrationsHistory] ([MigrationId], [ProductVersion])
    VALUES (N'20261020010151_ShipmentsDesk', N'10.0.15');
END;

COMMIT;
GO

BEGIN TRANSACTION;
IF NOT EXISTS (
    SELECT * FROM [ops].[__EFMigrationsHistory]
    WHERE [MigrationId] = N'20261020031306_InsuranceModule'
)
BEGIN
    ALTER TABLE [ops].[InsurancePlans] ADD [PolicyId] uniqueidentifier NULL;
END;

IF NOT EXISTS (
    SELECT * FROM [ops].[__EFMigrationsHistory]
    WHERE [MigrationId] = N'20261020031306_InsuranceModule'
)
BEGIN
    CREATE TABLE [ops].[InsurancePolicies] (
        [Id] uniqueidentifier NOT NULL,
        [Scope] int NOT NULL,
        [Kind] int NOT NULL,
        [InsurerName] nvarchar(120) NULL,
        [InsurerEmail] nvarchar(120) NULL,
        [InsurerPhone] nvarchar(120) NULL,
        [ClaimsEmail] nvarchar(120) NULL,
        [ClaimsPhone] nvarchar(120) NULL,
        [BrokerName] nvarchar(120) NULL,
        [BrokerEmail] nvarchar(120) NULL,
        [BrokerPhone] nvarchar(120) NULL,
        [PolicyNumber] nvarchar(60) NULL,
        [StartsOn] date NULL,
        [EndsOn] date NULL,
        [CurrencyCode] varchar(3) NOT NULL,
        [LimitPerShipment] decimal(14,2) NULL,
        [LimitPerConveyance] decimal(14,2) NULL,
        [LimitPerLocation] decimal(14,2) NULL,
        [LimitPerYear] decimal(14,2) NULL,
        [DeductibleAmount] decimal(14,2) NULL,
        [DeductiblePercent] decimal(6,3) NULL,
        [DeductibleMinimum] decimal(14,2) NULL,
        [Risks] int NOT NULL,
        [Modes] int NOT NULL,
        [Territory] nvarchar(300) NULL,
        [Exclusions] int NOT NULL,
        [OtherExclusions] nvarchar(2000) NULL,
        [NoticeDays] int NULL,
        [Declarations] int NOT NULL,
        [Notes] nvarchar(2000) NULL,
        [IsArchived] bit NOT NULL,
        [RowVersion] rowversion NULL,
        [CreatedUtc] datetimeoffset NOT NULL,
        [LastModifiedUtc] datetimeoffset NULL,
        [TenantId] uniqueidentifier NOT NULL,
        [Documents] nvarchar(max) NULL,
        CONSTRAINT [PK_InsurancePolicies] PRIMARY KEY ([Id])
    );
END;

IF NOT EXISTS (
    SELECT * FROM [ops].[__EFMigrationsHistory]
    WHERE [MigrationId] = N'20261020031306_InsuranceModule'
)
BEGIN
    CREATE TABLE [ops].[LiabilityTerms] (
        [Id] uniqueidentifier NOT NULL,
        [Mode] int NOT NULL,
        [Basis] int NOT NULL,
        [Amount] decimal(14,4) NULL,
        [WeightUnit] int NOT NULL,
        [Cap] decimal(14,2) NULL,
        [CustomerText] nvarchar(2000) NULL,
        [RowVersion] rowversion NULL,
        [CreatedUtc] datetimeoffset NOT NULL,
        [LastModifiedUtc] datetimeoffset NULL,
        [TenantId] uniqueidentifier NOT NULL,
        CONSTRAINT [PK_LiabilityTerms] PRIMARY KEY ([Id])
    );
END;

IF NOT EXISTS (
    SELECT * FROM [ops].[__EFMigrationsHistory]
    WHERE [MigrationId] = N'20261020031306_InsuranceModule'
)
BEGIN
    CREATE TABLE [ops].[InsuranceCertificates] (
        [Id] uniqueidentifier NOT NULL,
        [Number] varchar(40) NOT NULL,
        [ShipmentId] uniqueidentifier NOT NULL,
        [CustomerId] uniqueidentifier NOT NULL,
        [PlanId] uniqueidentifier NOT NULL,
        [PolicyId] uniqueidentifier NULL,
        [Mode] int NOT NULL,
        [AcceptedUtc] datetimeoffset NOT NULL,
        [Status] int NOT NULL,
        [DeclaredValue] decimal(14,2) NULL,
        [Premium] decimal(14,2) NULL,
        [CurrencyCode] varchar(3) NULL,
        [VoidedUtc] datetimeoffset NULL,
        [RowVersion] rowversion NULL,
        [CreatedUtc] datetimeoffset NOT NULL,
        [LastModifiedUtc] datetimeoffset NULL,
        [TenantId] uniqueidentifier NOT NULL,
        CONSTRAINT [PK_InsuranceCertificates] PRIMARY KEY ([Id]),
        CONSTRAINT [FK_InsuranceCertificates_InsurancePlans_PlanId] FOREIGN KEY ([PlanId]) REFERENCES [ops].[InsurancePlans] ([Id]) ON DELETE NO ACTION,
        CONSTRAINT [FK_InsuranceCertificates_InsurancePolicies_PolicyId] FOREIGN KEY ([PolicyId]) REFERENCES [ops].[InsurancePolicies] ([Id]) ON DELETE NO ACTION,
        CONSTRAINT [FK_InsuranceCertificates_Shipments_ShipmentId] FOREIGN KEY ([ShipmentId]) REFERENCES [ops].[Shipments] ([Id]) ON DELETE NO ACTION
    );
END;

IF NOT EXISTS (
    SELECT * FROM [ops].[__EFMigrationsHistory]
    WHERE [MigrationId] = N'20261020031306_InsuranceModule'
)
BEGIN
    CREATE INDEX [IX_InsurancePlans_PolicyId] ON [ops].[InsurancePlans] ([PolicyId]);
END;

IF NOT EXISTS (
    SELECT * FROM [ops].[__EFMigrationsHistory]
    WHERE [MigrationId] = N'20261020031306_InsuranceModule'
)
BEGIN
    CREATE INDEX [IX_InsuranceCertificates_PlanId] ON [ops].[InsuranceCertificates] ([PlanId]);
END;

IF NOT EXISTS (
    SELECT * FROM [ops].[__EFMigrationsHistory]
    WHERE [MigrationId] = N'20261020031306_InsuranceModule'
)
BEGIN
    CREATE INDEX [IX_InsuranceCertificates_PolicyId] ON [ops].[InsuranceCertificates] ([PolicyId]);
END;

IF NOT EXISTS (
    SELECT * FROM [ops].[__EFMigrationsHistory]
    WHERE [MigrationId] = N'20261020031306_InsuranceModule'
)
BEGIN
    CREATE INDEX [IX_InsuranceCertificates_ShipmentId] ON [ops].[InsuranceCertificates] ([ShipmentId]);
END;

IF NOT EXISTS (
    SELECT * FROM [ops].[__EFMigrationsHistory]
    WHERE [MigrationId] = N'20261020031306_InsuranceModule'
)
BEGIN
    CREATE INDEX [IX_InsuranceCertificates_TenantId] ON [ops].[InsuranceCertificates] ([TenantId]);
END;

IF NOT EXISTS (
    SELECT * FROM [ops].[__EFMigrationsHistory]
    WHERE [MigrationId] = N'20261020031306_InsuranceModule'
)
BEGIN
    CREATE UNIQUE INDEX [IX_InsuranceCertificates_TenantId_Number] ON [ops].[InsuranceCertificates] ([TenantId], [Number]);
END;

IF NOT EXISTS (
    SELECT * FROM [ops].[__EFMigrationsHistory]
    WHERE [MigrationId] = N'20261020031306_InsuranceModule'
)
BEGIN
    CREATE INDEX [IX_InsuranceCertificates_TenantId_PolicyId_CreatedUtc] ON [ops].[InsuranceCertificates] ([TenantId], [PolicyId], [CreatedUtc]);
END;

IF NOT EXISTS (
    SELECT * FROM [ops].[__EFMigrationsHistory]
    WHERE [MigrationId] = N'20261020031306_InsuranceModule'
)
BEGIN
    EXEC(N'CREATE UNIQUE INDEX [IX_InsuranceCertificates_TenantId_ShipmentId] ON [ops].[InsuranceCertificates] ([TenantId], [ShipmentId]) WHERE [Status] <> 3');
END;

IF NOT EXISTS (
    SELECT * FROM [ops].[__EFMigrationsHistory]
    WHERE [MigrationId] = N'20261020031306_InsuranceModule'
)
BEGIN
    CREATE INDEX [IX_InsurancePolicies_TenantId] ON [ops].[InsurancePolicies] ([TenantId]);
END;

IF NOT EXISTS (
    SELECT * FROM [ops].[__EFMigrationsHistory]
    WHERE [MigrationId] = N'20261020031306_InsuranceModule'
)
BEGIN
    CREATE INDEX [IX_InsurancePolicies_TenantId_IsArchived_EndsOn] ON [ops].[InsurancePolicies] ([TenantId], [IsArchived], [EndsOn]);
END;

IF NOT EXISTS (
    SELECT * FROM [ops].[__EFMigrationsHistory]
    WHERE [MigrationId] = N'20261020031306_InsuranceModule'
)
BEGIN
    CREATE INDEX [IX_LiabilityTerms_TenantId] ON [ops].[LiabilityTerms] ([TenantId]);
END;

IF NOT EXISTS (
    SELECT * FROM [ops].[__EFMigrationsHistory]
    WHERE [MigrationId] = N'20261020031306_InsuranceModule'
)
BEGIN
    CREATE UNIQUE INDEX [IX_LiabilityTerms_TenantId_Mode] ON [ops].[LiabilityTerms] ([TenantId], [Mode]);
END;

IF NOT EXISTS (
    SELECT * FROM [ops].[__EFMigrationsHistory]
    WHERE [MigrationId] = N'20261020031306_InsuranceModule'
)
BEGIN
    ALTER TABLE [ops].[InsurancePlans] ADD CONSTRAINT [FK_InsurancePlans_InsurancePolicies_PolicyId] FOREIGN KEY ([PolicyId]) REFERENCES [ops].[InsurancePolicies] ([Id]) ON DELETE NO ACTION;
END;

IF NOT EXISTS (
    SELECT * FROM [ops].[__EFMigrationsHistory]
    WHERE [MigrationId] = N'20261020031306_InsuranceModule'
)
BEGIN
    INSERT INTO [ops].[__EFMigrationsHistory] ([MigrationId], [ProductVersion])
    VALUES (N'20261020031306_InsuranceModule', N'10.0.15');
END;

COMMIT;
GO

BEGIN TRANSACTION;
IF NOT EXISTS (
    SELECT * FROM [ops].[__EFMigrationsHistory]
    WHERE [MigrationId] = N'20261020094001_FrontDeskCounter'
)
BEGIN
    ALTER TABLE [ops].[Shipments] ADD [BookedCurrencyCode] varchar(3) NULL;
END;

IF NOT EXISTS (
    SELECT * FROM [ops].[__EFMigrationsHistory]
    WHERE [MigrationId] = N'20261020094001_FrontDeskCounter'
)
BEGIN
    ALTER TABLE [ops].[Shipments] ADD [BookedTotal] decimal(12,2) NULL;
END;

IF NOT EXISTS (
    SELECT * FROM [ops].[__EFMigrationsHistory]
    WHERE [MigrationId] = N'20261020094001_FrontDeskCounter'
)
BEGIN
    ALTER TABLE [ops].[Shipments] ADD [BookedUtc] datetimeoffset NULL;
END;

IF NOT EXISTS (
    SELECT * FROM [ops].[__EFMigrationsHistory]
    WHERE [MigrationId] = N'20261020094001_FrontDeskCounter'
)
BEGIN
    ALTER TABLE [ops].[Shipments] ADD [CreatedAtCounter] bit NOT NULL DEFAULT CAST(0 AS bit);
END;

IF NOT EXISTS (
    SELECT * FROM [ops].[__EFMigrationsHistory]
    WHERE [MigrationId] = N'20261020094001_FrontDeskCounter'
)
BEGIN
    ALTER TABLE [ops].[Shipments] ADD [ParcelCount] int NULL;
END;

IF NOT EXISTS (
    SELECT * FROM [ops].[__EFMigrationsHistory]
    WHERE [MigrationId] = N'20261020094001_FrontDeskCounter'
)
BEGIN
    INSERT INTO [ops].[__EFMigrationsHistory] ([MigrationId], [ProductVersion])
    VALUES (N'20261020094001_FrontDeskCounter', N'10.0.15');
END;

COMMIT;
GO

BEGIN TRANSACTION;
IF NOT EXISTS (
    SELECT * FROM [ops].[__EFMigrationsHistory]
    WHERE [MigrationId] = N'20261020190419_InsuranceProducts'
)
BEGIN
    DROP INDEX [IX_InsurancePlans_TenantId_Mode] ON [ops].[InsurancePlans];
END;

IF NOT EXISTS (
    SELECT * FROM [ops].[__EFMigrationsHistory]
    WHERE [MigrationId] = N'20261020190419_InsuranceProducts'
)
BEGIN
    ALTER TABLE [ops].[TenantSettings] ADD [StaffMayChangeInsurance] bit NOT NULL DEFAULT CAST(1 AS bit);
END;

IF NOT EXISTS (
    SELECT * FROM [ops].[__EFMigrationsHistory]
    WHERE [MigrationId] = N'20261020190419_InsuranceProducts'
)
BEGIN
    ALTER TABLE [ops].[Shipments] ADD [InsurancePlanId] uniqueidentifier NULL;
END;

IF NOT EXISTS (
    SELECT * FROM [ops].[__EFMigrationsHistory]
    WHERE [MigrationId] = N'20261020190419_InsuranceProducts'
)
BEGIN
    ALTER TABLE [ops].[Shipments] ADD [InsuranceRecordedByUserId] uniqueidentifier NULL;
END;

IF NOT EXISTS (
    SELECT * FROM [ops].[__EFMigrationsHistory]
    WHERE [MigrationId] = N'20261020190419_InsuranceProducts'
)
BEGIN
    ALTER TABLE [ops].[InsurancePlans] ADD [Name] nvarchar(60) NOT NULL DEFAULT N'';
END;

IF NOT EXISTS (
    SELECT * FROM [ops].[__EFMigrationsHistory]
    WHERE [MigrationId] = N'20261020190419_InsuranceProducts'
)
BEGIN
    ALTER TABLE [ops].[InsurancePlans] ADD [PitchEn] nvarchar(400) NULL;
END;

IF NOT EXISTS (
    SELECT * FROM [ops].[__EFMigrationsHistory]
    WHERE [MigrationId] = N'20261020190419_InsuranceProducts'
)
BEGIN
    ALTER TABLE [ops].[InsurancePlans] ADD [PitchEs] nvarchar(400) NULL;
END;

IF NOT EXISTS (
    SELECT * FROM [ops].[__EFMigrationsHistory]
    WHERE [MigrationId] = N'20261020190419_InsuranceProducts'
)
BEGIN
    ALTER TABLE [ops].[InsurancePlans] ADD [PitchFr] nvarchar(400) NULL;
END;

IF NOT EXISTS (
    SELECT * FROM [ops].[__EFMigrationsHistory]
    WHERE [MigrationId] = N'20261020190419_InsuranceProducts'
)
BEGIN
    ALTER TABLE [ops].[InsurancePlans] ADD [Position] int NOT NULL DEFAULT 0;
END;

IF NOT EXISTS (
    SELECT * FROM [ops].[__EFMigrationsHistory]
    WHERE [MigrationId] = N'20261020190419_InsuranceProducts'
)
BEGIN
    EXEC(N'UPDATE [ops].[InsurancePlans] SET [Name] = CASE [Mode] WHEN 2 THEN N''Ocean insurance'' WHEN 3 THEN N''Ground insurance'' ELSE N''Air insurance'' END WHERE [Name] = N''''');
END;

IF NOT EXISTS (
    SELECT * FROM [ops].[__EFMigrationsHistory]
    WHERE [MigrationId] = N'20261020190419_InsuranceProducts'
)
BEGIN
    EXEC(N'UPDATE s SET s.[InsurancePlanId] = p.[Id]
    FROM [ops].[Shipments] s
    JOIN [ops].[InsurancePlans] p ON p.[TenantId] = s.[TenantId]
        AND p.[Mode] = CASE WHEN s.[ServiceCode] LIKE N''ocean%'' THEN 2 WHEN s.[ServiceCode] LIKE N''ground%'' THEN 3 ELSE 1 END
    WHERE (s.[Options] & 4) = 4 AND s.[InsurancePlanId] IS NULL');
END;

IF NOT EXISTS (
    SELECT * FROM [ops].[__EFMigrationsHistory]
    WHERE [MigrationId] = N'20261020190419_InsuranceProducts'
)
BEGIN
    CREATE INDEX [IX_Shipments_InsurancePlanId] ON [ops].[Shipments] ([InsurancePlanId]);
END;

IF NOT EXISTS (
    SELECT * FROM [ops].[__EFMigrationsHistory]
    WHERE [MigrationId] = N'20261020190419_InsuranceProducts'
)
BEGIN
    CREATE INDEX [IX_InsurancePlans_TenantId_Mode_Position] ON [ops].[InsurancePlans] ([TenantId], [Mode], [Position]);
END;

IF NOT EXISTS (
    SELECT * FROM [ops].[__EFMigrationsHistory]
    WHERE [MigrationId] = N'20261020190419_InsuranceProducts'
)
BEGIN
    ALTER TABLE [ops].[Shipments] ADD CONSTRAINT [FK_Shipments_InsurancePlans_InsurancePlanId] FOREIGN KEY ([InsurancePlanId]) REFERENCES [ops].[InsurancePlans] ([Id]) ON DELETE NO ACTION;
END;

IF NOT EXISTS (
    SELECT * FROM [ops].[__EFMigrationsHistory]
    WHERE [MigrationId] = N'20261020190419_InsuranceProducts'
)
BEGIN
    INSERT INTO [ops].[__EFMigrationsHistory] ([MigrationId], [ProductVersion])
    VALUES (N'20261020190419_InsuranceProducts', N'10.0.15');
END;

COMMIT;
GO

BEGIN TRANSACTION;
IF NOT EXISTS (
    SELECT * FROM [ops].[__EFMigrationsHistory]
    WHERE [MigrationId] = N'20261020194145_CounterSignature'
)
BEGIN
    ALTER TABLE [ops].[Shipments] ADD [CustomerSignatureKey] varchar(200) NULL;
END;

IF NOT EXISTS (
    SELECT * FROM [ops].[__EFMigrationsHistory]
    WHERE [MigrationId] = N'20261020194145_CounterSignature'
)
BEGIN
    ALTER TABLE [ops].[Shipments] ADD [CustomerSignatureRecordedByUserId] uniqueidentifier NULL;
END;

IF NOT EXISTS (
    SELECT * FROM [ops].[__EFMigrationsHistory]
    WHERE [MigrationId] = N'20261020194145_CounterSignature'
)
BEGIN
    ALTER TABLE [ops].[Shipments] ADD [CustomerSignedUtc] datetimeoffset NULL;
END;

IF NOT EXISTS (
    SELECT * FROM [ops].[__EFMigrationsHistory]
    WHERE [MigrationId] = N'20261020194145_CounterSignature'
)
BEGIN
    INSERT INTO [ops].[__EFMigrationsHistory] ([MigrationId], [ProductVersion])
    VALUES (N'20261020194145_CounterSignature', N'10.0.15');
END;

COMMIT;
GO

BEGIN TRANSACTION;
IF NOT EXISTS (
    SELECT * FROM [ops].[__EFMigrationsHistory]
    WHERE [MigrationId] = N'20261020211635_SuppliesCatalogue'
)
BEGIN
    CREATE TABLE [ops].[Supplies] (
        [Id] uniqueidentifier NOT NULL,
        [Code] varchar(30) NOT NULL,
        [NameEn] nvarchar(80) NOT NULL,
        [NameFr] nvarchar(80) NULL,
        [NameEs] nvarchar(80) NULL,
        [Unit] nvarchar(30) NULL,
        [Category] int NOT NULL,
        [IsTaxed] bit NOT NULL,
        [IsActive] bit NOT NULL,
        [RowVersion] rowversion NULL,
        [CreatedUtc] datetimeoffset NOT NULL,
        [LastModifiedUtc] datetimeoffset NULL,
        [TenantId] uniqueidentifier NOT NULL,
        [Prices] nvarchar(max) NULL,
        CONSTRAINT [PK_Supplies] PRIMARY KEY ([Id])
    );
END;

IF NOT EXISTS (
    SELECT * FROM [ops].[__EFMigrationsHistory]
    WHERE [MigrationId] = N'20261020211635_SuppliesCatalogue'
)
BEGIN
    CREATE TABLE [ops].[SupplyBarcodes] (
        [Id] uniqueidentifier NOT NULL,
        [SupplyId] uniqueidentifier NOT NULL,
        [Code] varchar(48) NOT NULL,
        [CreatedUtc] datetimeoffset NOT NULL,
        [LastModifiedUtc] datetimeoffset NULL,
        [TenantId] uniqueidentifier NOT NULL,
        CONSTRAINT [PK_SupplyBarcodes] PRIMARY KEY ([Id]),
        CONSTRAINT [FK_SupplyBarcodes_Supplies_SupplyId] FOREIGN KEY ([SupplyId]) REFERENCES [ops].[Supplies] ([Id]) ON DELETE CASCADE
    );
END;

IF NOT EXISTS (
    SELECT * FROM [ops].[__EFMigrationsHistory]
    WHERE [MigrationId] = N'20261020211635_SuppliesCatalogue'
)
BEGIN
    CREATE INDEX [IX_Supplies_TenantId] ON [ops].[Supplies] ([TenantId]);
END;

IF NOT EXISTS (
    SELECT * FROM [ops].[__EFMigrationsHistory]
    WHERE [MigrationId] = N'20261020211635_SuppliesCatalogue'
)
BEGIN
    CREATE UNIQUE INDEX [IX_Supplies_TenantId_Code] ON [ops].[Supplies] ([TenantId], [Code]);
END;

IF NOT EXISTS (
    SELECT * FROM [ops].[__EFMigrationsHistory]
    WHERE [MigrationId] = N'20261020211635_SuppliesCatalogue'
)
BEGIN
    CREATE INDEX [IX_SupplyBarcodes_SupplyId] ON [ops].[SupplyBarcodes] ([SupplyId]);
END;

IF NOT EXISTS (
    SELECT * FROM [ops].[__EFMigrationsHistory]
    WHERE [MigrationId] = N'20261020211635_SuppliesCatalogue'
)
BEGIN
    CREATE INDEX [IX_SupplyBarcodes_TenantId] ON [ops].[SupplyBarcodes] ([TenantId]);
END;

IF NOT EXISTS (
    SELECT * FROM [ops].[__EFMigrationsHistory]
    WHERE [MigrationId] = N'20261020211635_SuppliesCatalogue'
)
BEGIN
    CREATE UNIQUE INDEX [IX_SupplyBarcodes_TenantId_Code] ON [ops].[SupplyBarcodes] ([TenantId], [Code]);
END;

IF NOT EXISTS (
    SELECT * FROM [ops].[__EFMigrationsHistory]
    WHERE [MigrationId] = N'20261020211635_SuppliesCatalogue'
)
BEGIN
    INSERT INTO [ops].[__EFMigrationsHistory] ([MigrationId], [ProductVersion])
    VALUES (N'20261020211635_SuppliesCatalogue', N'10.0.15');
END;

COMMIT;
GO

BEGIN TRANSACTION;
IF NOT EXISTS (
    SELECT * FROM [ops].[__EFMigrationsHistory]
    WHERE [MigrationId] = N'20261020213345_SuppliesStock'
)
BEGIN
    ALTER TABLE [ops].[TenantSettings] ADD [CountSupplyStock] bit NOT NULL DEFAULT CAST(1 AS bit);
END;

IF NOT EXISTS (
    SELECT * FROM [ops].[__EFMigrationsHistory]
    WHERE [MigrationId] = N'20261020213345_SuppliesStock'
)
BEGIN
    ALTER TABLE [ops].[TenantSettings] ADD [SupplyStockOut] int NOT NULL DEFAULT 1;
END;

IF NOT EXISTS (
    SELECT * FROM [ops].[__EFMigrationsHistory]
    WHERE [MigrationId] = N'20261020213345_SuppliesStock'
)
BEGIN
    CREATE TABLE [ops].[SupplyCounts] (
        [Id] uniqueidentifier NOT NULL,
        [WarehouseId] uniqueidentifier NOT NULL,
        [OpenedByUserId] uniqueidentifier NOT NULL,
        [ClosedByUserId] uniqueidentifier NULL,
        [ClosedUtc] datetimeoffset NULL,
        [Cancelled] bit NOT NULL,
        [RowVersion] rowversion NULL,
        [CreatedUtc] datetimeoffset NOT NULL,
        [LastModifiedUtc] datetimeoffset NULL,
        [TenantId] uniqueidentifier NOT NULL,
        [Lines] nvarchar(max) NULL,
        CONSTRAINT [PK_SupplyCounts] PRIMARY KEY ([Id]),
        CONSTRAINT [FK_SupplyCounts_Warehouses_WarehouseId] FOREIGN KEY ([WarehouseId]) REFERENCES [ops].[Warehouses] ([Id]) ON DELETE NO ACTION
    );
END;

IF NOT EXISTS (
    SELECT * FROM [ops].[__EFMigrationsHistory]
    WHERE [MigrationId] = N'20261020213345_SuppliesStock'
)
BEGIN
    CREATE TABLE [ops].[SupplyMovements] (
        [Id] uniqueidentifier NOT NULL,
        [SupplyId] uniqueidentifier NOT NULL,
        [WarehouseId] uniqueidentifier NOT NULL,
        [Kind] int NOT NULL,
        [Quantity] int NOT NULL,
        [UnitCost] decimal(14,4) NULL,
        [Reason] int NULL,
        [Note] nvarchar(300) NULL,
        [Supplier] nvarchar(80) NULL,
        [Reference] nvarchar(60) NULL,
        [LinkId] uniqueidentifier NULL,
        [ByUserId] uniqueidentifier NULL,
        [CreatedUtc] datetimeoffset NOT NULL,
        [LastModifiedUtc] datetimeoffset NULL,
        [TenantId] uniqueidentifier NOT NULL,
        CONSTRAINT [PK_SupplyMovements] PRIMARY KEY ([Id]),
        CONSTRAINT [FK_SupplyMovements_Supplies_SupplyId] FOREIGN KEY ([SupplyId]) REFERENCES [ops].[Supplies] ([Id]) ON DELETE NO ACTION,
        CONSTRAINT [FK_SupplyMovements_Warehouses_WarehouseId] FOREIGN KEY ([WarehouseId]) REFERENCES [ops].[Warehouses] ([Id]) ON DELETE NO ACTION
    );
END;

IF NOT EXISTS (
    SELECT * FROM [ops].[__EFMigrationsHistory]
    WHERE [MigrationId] = N'20261020213345_SuppliesStock'
)
BEGIN
    CREATE TABLE [ops].[SupplyStocks] (
        [Id] uniqueidentifier NOT NULL,
        [SupplyId] uniqueidentifier NOT NULL,
        [WarehouseId] uniqueidentifier NOT NULL,
        [OnHand] int NOT NULL,
        [ReorderLevel] int NULL,
        [RowVersion] rowversion NULL,
        [CreatedUtc] datetimeoffset NOT NULL,
        [LastModifiedUtc] datetimeoffset NULL,
        [TenantId] uniqueidentifier NOT NULL,
        CONSTRAINT [PK_SupplyStocks] PRIMARY KEY ([Id]),
        CONSTRAINT [FK_SupplyStocks_Supplies_SupplyId] FOREIGN KEY ([SupplyId]) REFERENCES [ops].[Supplies] ([Id]) ON DELETE NO ACTION,
        CONSTRAINT [FK_SupplyStocks_Warehouses_WarehouseId] FOREIGN KEY ([WarehouseId]) REFERENCES [ops].[Warehouses] ([Id]) ON DELETE NO ACTION
    );
END;

IF NOT EXISTS (
    SELECT * FROM [ops].[__EFMigrationsHistory]
    WHERE [MigrationId] = N'20261020213345_SuppliesStock'
)
BEGIN
    CREATE TABLE [ops].[SupplyTransfers] (
        [Id] uniqueidentifier NOT NULL,
        [FromWarehouseId] uniqueidentifier NOT NULL,
        [ToWarehouseId] uniqueidentifier NOT NULL,
        [Note] nvarchar(300) NULL,
        [SentByUserId] uniqueidentifier NOT NULL,
        [ReceivedByUserId] uniqueidentifier NULL,
        [ReceivedUtc] datetimeoffset NULL,
        [RowVersion] rowversion NULL,
        [CreatedUtc] datetimeoffset NOT NULL,
        [LastModifiedUtc] datetimeoffset NULL,
        [TenantId] uniqueidentifier NOT NULL,
        [Lines] nvarchar(max) NULL,
        CONSTRAINT [PK_SupplyTransfers] PRIMARY KEY ([Id]),
        CONSTRAINT [FK_SupplyTransfers_Warehouses_FromWarehouseId] FOREIGN KEY ([FromWarehouseId]) REFERENCES [ops].[Warehouses] ([Id]) ON DELETE NO ACTION,
        CONSTRAINT [FK_SupplyTransfers_Warehouses_ToWarehouseId] FOREIGN KEY ([ToWarehouseId]) REFERENCES [ops].[Warehouses] ([Id]) ON DELETE NO ACTION
    );
END;

IF NOT EXISTS (
    SELECT * FROM [ops].[__EFMigrationsHistory]
    WHERE [MigrationId] = N'20261020213345_SuppliesStock'
)
BEGIN
    CREATE INDEX [IX_SupplyCounts_TenantId] ON [ops].[SupplyCounts] ([TenantId]);
END;

IF NOT EXISTS (
    SELECT * FROM [ops].[__EFMigrationsHistory]
    WHERE [MigrationId] = N'20261020213345_SuppliesStock'
)
BEGIN
    CREATE INDEX [IX_SupplyCounts_TenantId_WarehouseId_ClosedUtc] ON [ops].[SupplyCounts] ([TenantId], [WarehouseId], [ClosedUtc]);
END;

IF NOT EXISTS (
    SELECT * FROM [ops].[__EFMigrationsHistory]
    WHERE [MigrationId] = N'20261020213345_SuppliesStock'
)
BEGIN
    CREATE INDEX [IX_SupplyCounts_WarehouseId] ON [ops].[SupplyCounts] ([WarehouseId]);
END;

IF NOT EXISTS (
    SELECT * FROM [ops].[__EFMigrationsHistory]
    WHERE [MigrationId] = N'20261020213345_SuppliesStock'
)
BEGIN
    CREATE INDEX [IX_SupplyMovements_SupplyId] ON [ops].[SupplyMovements] ([SupplyId]);
END;

IF NOT EXISTS (
    SELECT * FROM [ops].[__EFMigrationsHistory]
    WHERE [MigrationId] = N'20261020213345_SuppliesStock'
)
BEGIN
    CREATE INDEX [IX_SupplyMovements_TenantId] ON [ops].[SupplyMovements] ([TenantId]);
END;

IF NOT EXISTS (
    SELECT * FROM [ops].[__EFMigrationsHistory]
    WHERE [MigrationId] = N'20261020213345_SuppliesStock'
)
BEGIN
    CREATE INDEX [IX_SupplyMovements_TenantId_LinkId] ON [ops].[SupplyMovements] ([TenantId], [LinkId]);
END;

IF NOT EXISTS (
    SELECT * FROM [ops].[__EFMigrationsHistory]
    WHERE [MigrationId] = N'20261020213345_SuppliesStock'
)
BEGIN
    CREATE INDEX [IX_SupplyMovements_TenantId_SupplyId_WarehouseId_CreatedUtc] ON [ops].[SupplyMovements] ([TenantId], [SupplyId], [WarehouseId], [CreatedUtc]);
END;

IF NOT EXISTS (
    SELECT * FROM [ops].[__EFMigrationsHistory]
    WHERE [MigrationId] = N'20261020213345_SuppliesStock'
)
BEGIN
    CREATE INDEX [IX_SupplyMovements_WarehouseId] ON [ops].[SupplyMovements] ([WarehouseId]);
END;

IF NOT EXISTS (
    SELECT * FROM [ops].[__EFMigrationsHistory]
    WHERE [MigrationId] = N'20261020213345_SuppliesStock'
)
BEGIN
    CREATE INDEX [IX_SupplyStocks_SupplyId] ON [ops].[SupplyStocks] ([SupplyId]);
END;

IF NOT EXISTS (
    SELECT * FROM [ops].[__EFMigrationsHistory]
    WHERE [MigrationId] = N'20261020213345_SuppliesStock'
)
BEGIN
    CREATE INDEX [IX_SupplyStocks_TenantId] ON [ops].[SupplyStocks] ([TenantId]);
END;

IF NOT EXISTS (
    SELECT * FROM [ops].[__EFMigrationsHistory]
    WHERE [MigrationId] = N'20261020213345_SuppliesStock'
)
BEGIN
    CREATE UNIQUE INDEX [IX_SupplyStocks_TenantId_SupplyId_WarehouseId] ON [ops].[SupplyStocks] ([TenantId], [SupplyId], [WarehouseId]);
END;

IF NOT EXISTS (
    SELECT * FROM [ops].[__EFMigrationsHistory]
    WHERE [MigrationId] = N'20261020213345_SuppliesStock'
)
BEGIN
    CREATE INDEX [IX_SupplyStocks_TenantId_WarehouseId] ON [ops].[SupplyStocks] ([TenantId], [WarehouseId]);
END;

IF NOT EXISTS (
    SELECT * FROM [ops].[__EFMigrationsHistory]
    WHERE [MigrationId] = N'20261020213345_SuppliesStock'
)
BEGIN
    CREATE INDEX [IX_SupplyStocks_WarehouseId] ON [ops].[SupplyStocks] ([WarehouseId]);
END;

IF NOT EXISTS (
    SELECT * FROM [ops].[__EFMigrationsHistory]
    WHERE [MigrationId] = N'20261020213345_SuppliesStock'
)
BEGIN
    CREATE INDEX [IX_SupplyTransfers_FromWarehouseId] ON [ops].[SupplyTransfers] ([FromWarehouseId]);
END;

IF NOT EXISTS (
    SELECT * FROM [ops].[__EFMigrationsHistory]
    WHERE [MigrationId] = N'20261020213345_SuppliesStock'
)
BEGIN
    CREATE INDEX [IX_SupplyTransfers_TenantId] ON [ops].[SupplyTransfers] ([TenantId]);
END;

IF NOT EXISTS (
    SELECT * FROM [ops].[__EFMigrationsHistory]
    WHERE [MigrationId] = N'20261020213345_SuppliesStock'
)
BEGIN
    CREATE INDEX [IX_SupplyTransfers_TenantId_ReceivedUtc] ON [ops].[SupplyTransfers] ([TenantId], [ReceivedUtc]);
END;

IF NOT EXISTS (
    SELECT * FROM [ops].[__EFMigrationsHistory]
    WHERE [MigrationId] = N'20261020213345_SuppliesStock'
)
BEGIN
    CREATE INDEX [IX_SupplyTransfers_ToWarehouseId] ON [ops].[SupplyTransfers] ([ToWarehouseId]);
END;

IF NOT EXISTS (
    SELECT * FROM [ops].[__EFMigrationsHistory]
    WHERE [MigrationId] = N'20261020213345_SuppliesStock'
)
BEGIN
    INSERT INTO [ops].[__EFMigrationsHistory] ([MigrationId], [ProductVersion])
    VALUES (N'20261020213345_SuppliesStock', N'10.0.15');
END;

COMMIT;
GO

BEGIN TRANSACTION;
IF NOT EXISTS (
    SELECT * FROM [ops].[__EFMigrationsHistory]
    WHERE [MigrationId] = N'20261020222530_SuppliesAtCounter'
)
BEGIN
    ALTER TABLE [ops].[TenantSettings] ADD [SupplyDiscountLinePercent] decimal(5,2) NOT NULL DEFAULT 10.0;
END;

IF NOT EXISTS (
    SELECT * FROM [ops].[__EFMigrationsHistory]
    WHERE [MigrationId] = N'20261020222530_SuppliesAtCounter'
)
BEGIN
    ALTER TABLE [ops].[TenantSettings] ADD [SupplyDiscountOrderPercent] decimal(5,2) NOT NULL DEFAULT 10.0;
END;

IF NOT EXISTS (
    SELECT * FROM [ops].[__EFMigrationsHistory]
    WHERE [MigrationId] = N'20261020222530_SuppliesAtCounter'
)
BEGIN
    ALTER TABLE [ops].[TenantSettings] ADD [SupplyDiscountReasonRequired] bit NOT NULL DEFAULT CAST(1 AS bit);
END;

IF NOT EXISTS (
    SELECT * FROM [ops].[__EFMigrationsHistory]
    WHERE [MigrationId] = N'20261020222530_SuppliesAtCounter'
)
BEGIN
    ALTER TABLE [ops].[TenantSettings] ADD [SupplyDiscountsAllowed] bit NOT NULL DEFAULT CAST(1 AS bit);
END;

IF NOT EXISTS (
    SELECT * FROM [ops].[__EFMigrationsHistory]
    WHERE [MigrationId] = N'20261020222530_SuppliesAtCounter'
)
BEGIN
    ALTER TABLE [ops].[TenantSettings] ADD [SupplyOrderPrefix] varchar(6) NOT NULL DEFAULT 'SO';
END;

IF NOT EXISTS (
    SELECT * FROM [ops].[__EFMigrationsHistory]
    WHERE [MigrationId] = N'20261020222530_SuppliesAtCounter'
)
BEGIN
    EXEC(N'UPDATE [ops].[TenantSettings] SET [SupplyOrderPrefix] = N''SPO'' WHERE N''SO'' IN ([ShipmentPrefix], [ReceivingPrefix], [InvoicePrefix], [PaymentPrefix], [CustomerPrefix], [ParcelPrefix])');
END;

IF NOT EXISTS (
    SELECT * FROM [ops].[__EFMigrationsHistory]
    WHERE [MigrationId] = N'20261020222530_SuppliesAtCounter'
)
BEGIN
    CREATE TABLE [ops].[SupplySales] (
        [Id] uniqueidentifier NOT NULL,
        [CustomerId] uniqueidentifier NOT NULL,
        [WarehouseId] uniqueidentifier NOT NULL,
        [ShipmentId] uniqueidentifier NULL,
        [Number] varchar(20) NULL,
        [Status] int NOT NULL,
        [CurrencyCode] char(3) NOT NULL,
        [CreatedByUserId] uniqueidentifier NOT NULL,
        [ConfirmedUtc] datetimeoffset NULL,
        [StockMoved] bit NOT NULL,
        [LastKey] uniqueidentifier NULL,
        [RowVersion] rowversion NULL,
        [CreatedUtc] datetimeoffset NOT NULL,
        [LastModifiedUtc] datetimeoffset NULL,
        [TenantId] uniqueidentifier NOT NULL,
        [Lines] nvarchar(max) NULL,
        CONSTRAINT [PK_SupplySales] PRIMARY KEY ([Id]),
        CONSTRAINT [FK_SupplySales_Customers_CustomerId] FOREIGN KEY ([CustomerId]) REFERENCES [ops].[Customers] ([Id]) ON DELETE NO ACTION,
        CONSTRAINT [FK_SupplySales_Shipments_ShipmentId] FOREIGN KEY ([ShipmentId]) REFERENCES [ops].[Shipments] ([Id]) ON DELETE NO ACTION,
        CONSTRAINT [FK_SupplySales_Warehouses_WarehouseId] FOREIGN KEY ([WarehouseId]) REFERENCES [ops].[Warehouses] ([Id]) ON DELETE NO ACTION
    );
END;

IF NOT EXISTS (
    SELECT * FROM [ops].[__EFMigrationsHistory]
    WHERE [MigrationId] = N'20261020222530_SuppliesAtCounter'
)
BEGIN
    CREATE INDEX [IX_SupplySales_CustomerId] ON [ops].[SupplySales] ([CustomerId]);
END;

IF NOT EXISTS (
    SELECT * FROM [ops].[__EFMigrationsHistory]
    WHERE [MigrationId] = N'20261020222530_SuppliesAtCounter'
)
BEGIN
    CREATE INDEX [IX_SupplySales_ShipmentId] ON [ops].[SupplySales] ([ShipmentId]);
END;

IF NOT EXISTS (
    SELECT * FROM [ops].[__EFMigrationsHistory]
    WHERE [MigrationId] = N'20261020222530_SuppliesAtCounter'
)
BEGIN
    CREATE INDEX [IX_SupplySales_TenantId] ON [ops].[SupplySales] ([TenantId]);
END;

IF NOT EXISTS (
    SELECT * FROM [ops].[__EFMigrationsHistory]
    WHERE [MigrationId] = N'20261020222530_SuppliesAtCounter'
)
BEGIN
    CREATE INDEX [IX_SupplySales_TenantId_CustomerId_Status] ON [ops].[SupplySales] ([TenantId], [CustomerId], [Status]);
END;

IF NOT EXISTS (
    SELECT * FROM [ops].[__EFMigrationsHistory]
    WHERE [MigrationId] = N'20261020222530_SuppliesAtCounter'
)
BEGIN
    EXEC(N'CREATE UNIQUE INDEX [IX_SupplySales_TenantId_Number] ON [ops].[SupplySales] ([TenantId], [Number]) WHERE [Number] IS NOT NULL');
END;

IF NOT EXISTS (
    SELECT * FROM [ops].[__EFMigrationsHistory]
    WHERE [MigrationId] = N'20261020222530_SuppliesAtCounter'
)
BEGIN
    EXEC(N'CREATE UNIQUE INDEX [IX_SupplySales_TenantId_ShipmentId] ON [ops].[SupplySales] ([TenantId], [ShipmentId]) WHERE [ShipmentId] IS NOT NULL AND [Status] <> 3');
END;

IF NOT EXISTS (
    SELECT * FROM [ops].[__EFMigrationsHistory]
    WHERE [MigrationId] = N'20261020222530_SuppliesAtCounter'
)
BEGIN
    CREATE INDEX [IX_SupplySales_WarehouseId] ON [ops].[SupplySales] ([WarehouseId]);
END;

IF NOT EXISTS (
    SELECT * FROM [ops].[__EFMigrationsHistory]
    WHERE [MigrationId] = N'20261020222530_SuppliesAtCounter'
)
BEGIN
    INSERT INTO [ops].[__EFMigrationsHistory] ([MigrationId], [ProductVersion])
    VALUES (N'20261020222530_SuppliesAtCounter', N'10.0.15');
END;

COMMIT;
GO

BEGIN TRANSACTION;
IF NOT EXISTS (
    SELECT * FROM [ops].[__EFMigrationsHistory]
    WHERE [MigrationId] = N'20261021020121_InvoicesAndCreditNotes'
)
BEGIN
    ALTER TABLE [ops].[TenantSettings] ADD [ChargesTaxPercent] decimal(6,3) NOT NULL DEFAULT 0.0;
END;

IF NOT EXISTS (
    SELECT * FROM [ops].[__EFMigrationsHistory]
    WHERE [MigrationId] = N'20261021020121_InvoicesAndCreditNotes'
)
BEGIN
    ALTER TABLE [ops].[TenantSettings] ADD [CreditNotePrefix] varchar(6) NOT NULL DEFAULT 'CN';
END;

IF NOT EXISTS (
    SELECT * FROM [ops].[__EFMigrationsHistory]
    WHERE [MigrationId] = N'20261021020121_InvoicesAndCreditNotes'
)
BEGIN
    EXEC(N'UPDATE [ops].[TenantSettings] SET [CreditNotePrefix] = CASE WHEN N''CRN'' IN ([ShipmentPrefix], [ReceivingPrefix], [InvoicePrefix], [PaymentPrefix], [CustomerPrefix], [ParcelPrefix], [SupplyOrderPrefix]) THEN N''CRNT'' ELSE N''CRN'' END WHERE N''CN'' IN ([ShipmentPrefix], [ReceivingPrefix], [InvoicePrefix], [PaymentPrefix], [CustomerPrefix], [ParcelPrefix], [SupplyOrderPrefix])');
END;

IF NOT EXISTS (
    SELECT * FROM [ops].[__EFMigrationsHistory]
    WHERE [MigrationId] = N'20261021020121_InvoicesAndCreditNotes'
)
BEGIN
    ALTER TABLE [ops].[TenantSettings] ADD [FreightTaxPercent] decimal(6,3) NOT NULL DEFAULT 0.0;
END;

IF NOT EXISTS (
    SELECT * FROM [ops].[__EFMigrationsHistory]
    WHERE [MigrationId] = N'20261021020121_InvoicesAndCreditNotes'
)
BEGIN
    ALTER TABLE [ops].[TenantSettings] ADD [InsuranceTaxPercent] decimal(6,3) NOT NULL DEFAULT 0.0;
END;

IF NOT EXISTS (
    SELECT * FROM [ops].[__EFMigrationsHistory]
    WHERE [MigrationId] = N'20261021020121_InvoicesAndCreditNotes'
)
BEGIN
    ALTER TABLE [ops].[TenantSettings] ADD [InvoiceNoteEn] nvarchar(1000) NULL;
END;

IF NOT EXISTS (
    SELECT * FROM [ops].[__EFMigrationsHistory]
    WHERE [MigrationId] = N'20261021020121_InvoicesAndCreditNotes'
)
BEGIN
    ALTER TABLE [ops].[TenantSettings] ADD [InvoiceNoteEs] nvarchar(1000) NULL;
END;

IF NOT EXISTS (
    SELECT * FROM [ops].[__EFMigrationsHistory]
    WHERE [MigrationId] = N'20261021020121_InvoicesAndCreditNotes'
)
BEGIN
    ALTER TABLE [ops].[TenantSettings] ADD [InvoiceNoteFr] nvarchar(1000) NULL;
END;

IF NOT EXISTS (
    SELECT * FROM [ops].[__EFMigrationsHistory]
    WHERE [MigrationId] = N'20261021020121_InvoicesAndCreditNotes'
)
BEGIN
    ALTER TABLE [ops].[TenantSettings] ADD [SuppliesTaxPercent] decimal(6,3) NOT NULL DEFAULT 0.0;
END;

IF NOT EXISTS (
    SELECT * FROM [ops].[__EFMigrationsHistory]
    WHERE [MigrationId] = N'20261021020121_InvoicesAndCreditNotes'
)
BEGIN
    ALTER TABLE [ops].[TenantSettings] ADD [TaxName] nvarchar(40) NULL;
END;

IF NOT EXISTS (
    SELECT * FROM [ops].[__EFMigrationsHistory]
    WHERE [MigrationId] = N'20261021020121_InvoicesAndCreditNotes'
)
BEGIN
    ALTER TABLE [ops].[TenantSettings] ADD [TaxNumber] nvarchar(40) NULL;
END;

IF NOT EXISTS (
    SELECT * FROM [ops].[__EFMigrationsHistory]
    WHERE [MigrationId] = N'20261021020121_InvoicesAndCreditNotes'
)
BEGIN
    ALTER TABLE [ops].[TenantSettings] ADD [TaxPerKind] bit NOT NULL DEFAULT CAST(0 AS bit);
END;

IF NOT EXISTS (
    SELECT * FROM [ops].[__EFMigrationsHistory]
    WHERE [MigrationId] = N'20261021020121_InvoicesAndCreditNotes'
)
BEGIN
    CREATE TABLE [ops].[Invoices] (
        [Id] uniqueidentifier NOT NULL,
        [Number] varchar(20) NOT NULL,
        [Kind] int NOT NULL,
        [CustomerId] uniqueidentifier NOT NULL,
        [WarehouseId] uniqueidentifier NOT NULL,
        [ShipmentId] uniqueidentifier NULL,
        [SupplySaleId] uniqueidentifier NULL,
        [Reference] varchar(30) NOT NULL,
        [Route] nvarchar(300) NULL,
        [ServiceCode] varchar(40) NULL,
        [CurrencyCode] char(3) NOT NULL,
        [Language] varchar(5) NOT NULL,
        [CompanyName] nvarchar(200) NOT NULL,
        [TaxNumber] nvarchar(40) NULL,
        [WarehouseName] nvarchar(200) NOT NULL,
        [CustomerCode] varchar(20) NULL,
        [CustomerName] nvarchar(200) NOT NULL,
        [CustomerCompany] nvarchar(200) NULL,
        [CustomerPhone] varchar(40) NOT NULL,
        [CustomerEmail] nvarchar(320) NOT NULL,
        [TaxName] nvarchar(40) NULL,
        [TaxPerKind] bit NOT NULL,
        [Note] nvarchar(1000) NULL,
        [IssuedOn] date NOT NULL,
        [IssuedUtc] datetimeoffset NOT NULL,
        [Status] int NOT NULL,
        [VoidedUtc] datetimeoffset NULL,
        [Gross] decimal(14,2) NOT NULL,
        [DiscountTotal] decimal(14,2) NOT NULL,
        [Subtotal] decimal(14,2) NOT NULL,
        [TaxTotal] decimal(14,2) NOT NULL,
        [Total] decimal(14,2) NOT NULL,
        [CreditedTotal] decimal(14,2) NOT NULL,
        [PaidTotal] decimal(14,2) NOT NULL,
        [RowVersion] rowversion NULL,
        [CreatedUtc] datetimeoffset NOT NULL,
        [LastModifiedUtc] datetimeoffset NULL,
        [TenantId] uniqueidentifier NOT NULL,
        [Lines] nvarchar(max) NULL,
        [Taxes] nvarchar(max) NULL,
        CONSTRAINT [PK_Invoices] PRIMARY KEY ([Id]),
        CONSTRAINT [FK_Invoices_Customers_CustomerId] FOREIGN KEY ([CustomerId]) REFERENCES [ops].[Customers] ([Id]) ON DELETE NO ACTION,
        CONSTRAINT [FK_Invoices_Shipments_ShipmentId] FOREIGN KEY ([ShipmentId]) REFERENCES [ops].[Shipments] ([Id]) ON DELETE NO ACTION,
        CONSTRAINT [FK_Invoices_SupplySales_SupplySaleId] FOREIGN KEY ([SupplySaleId]) REFERENCES [ops].[SupplySales] ([Id]) ON DELETE NO ACTION,
        CONSTRAINT [FK_Invoices_Warehouses_WarehouseId] FOREIGN KEY ([WarehouseId]) REFERENCES [ops].[Warehouses] ([Id]) ON DELETE NO ACTION
    );
END;

IF NOT EXISTS (
    SELECT * FROM [ops].[__EFMigrationsHistory]
    WHERE [MigrationId] = N'20261021020121_InvoicesAndCreditNotes'
)
BEGIN
    CREATE TABLE [ops].[CreditNotes] (
        [Id] uniqueidentifier NOT NULL,
        [InvoiceId] uniqueidentifier NOT NULL,
        [WarehouseId] uniqueidentifier NOT NULL,
        [Kind] int NOT NULL,
        [Status] int NOT NULL,
        [Number] varchar(20) NULL,
        [Reason] nvarchar(500) NOT NULL,
        [RequestedByUserId] uniqueidentifier NOT NULL,
        [RequestedUtc] datetimeoffset NOT NULL,
        [RequestKey] uniqueidentifier NOT NULL,
        [DecidedByUserId] uniqueidentifier NULL,
        [DecidedUtc] datetimeoffset NULL,
        [RefusalNote] nvarchar(500) NULL,
        [Total] decimal(14,2) NOT NULL,
        [DecidedOn] date NULL,
        [RowVersion] rowversion NULL,
        [CreatedUtc] datetimeoffset NOT NULL,
        [LastModifiedUtc] datetimeoffset NULL,
        [TenantId] uniqueidentifier NOT NULL,
        [Lines] nvarchar(max) NULL,
        [Taxes] nvarchar(max) NULL,
        CONSTRAINT [PK_CreditNotes] PRIMARY KEY ([Id]),
        CONSTRAINT [FK_CreditNotes_Invoices_InvoiceId] FOREIGN KEY ([InvoiceId]) REFERENCES [ops].[Invoices] ([Id]) ON DELETE NO ACTION
    );
END;

IF NOT EXISTS (
    SELECT * FROM [ops].[__EFMigrationsHistory]
    WHERE [MigrationId] = N'20261021020121_InvoicesAndCreditNotes'
)
BEGIN
    CREATE INDEX [IX_CreditNotes_InvoiceId] ON [ops].[CreditNotes] ([InvoiceId]);
END;

IF NOT EXISTS (
    SELECT * FROM [ops].[__EFMigrationsHistory]
    WHERE [MigrationId] = N'20261021020121_InvoicesAndCreditNotes'
)
BEGIN
    CREATE INDEX [IX_CreditNotes_TenantId] ON [ops].[CreditNotes] ([TenantId]);
END;

IF NOT EXISTS (
    SELECT * FROM [ops].[__EFMigrationsHistory]
    WHERE [MigrationId] = N'20261021020121_InvoicesAndCreditNotes'
)
BEGIN
    EXEC(N'CREATE UNIQUE INDEX [IX_CreditNotes_TenantId_InvoiceId] ON [ops].[CreditNotes] ([TenantId], [InvoiceId]) WHERE [Status] = 1');
END;

IF NOT EXISTS (
    SELECT * FROM [ops].[__EFMigrationsHistory]
    WHERE [MigrationId] = N'20261021020121_InvoicesAndCreditNotes'
)
BEGIN
    CREATE INDEX [IX_CreditNotes_TenantId_InvoiceId_Status] ON [ops].[CreditNotes] ([TenantId], [InvoiceId], [Status]);
END;

IF NOT EXISTS (
    SELECT * FROM [ops].[__EFMigrationsHistory]
    WHERE [MigrationId] = N'20261021020121_InvoicesAndCreditNotes'
)
BEGIN
    EXEC(N'CREATE UNIQUE INDEX [IX_CreditNotes_TenantId_Number] ON [ops].[CreditNotes] ([TenantId], [Number]) WHERE [Number] IS NOT NULL');
END;

IF NOT EXISTS (
    SELECT * FROM [ops].[__EFMigrationsHistory]
    WHERE [MigrationId] = N'20261021020121_InvoicesAndCreditNotes'
)
BEGIN
    CREATE UNIQUE INDEX [IX_CreditNotes_TenantId_RequestKey] ON [ops].[CreditNotes] ([TenantId], [RequestKey]);
END;

IF NOT EXISTS (
    SELECT * FROM [ops].[__EFMigrationsHistory]
    WHERE [MigrationId] = N'20261021020121_InvoicesAndCreditNotes'
)
BEGIN
    CREATE INDEX [IX_CreditNotes_TenantId_WarehouseId_Status] ON [ops].[CreditNotes] ([TenantId], [WarehouseId], [Status]);
END;

IF NOT EXISTS (
    SELECT * FROM [ops].[__EFMigrationsHistory]
    WHERE [MigrationId] = N'20261021020121_InvoicesAndCreditNotes'
)
BEGIN
    CREATE INDEX [IX_Invoices_CustomerId] ON [ops].[Invoices] ([CustomerId]);
END;

IF NOT EXISTS (
    SELECT * FROM [ops].[__EFMigrationsHistory]
    WHERE [MigrationId] = N'20261021020121_InvoicesAndCreditNotes'
)
BEGIN
    CREATE INDEX [IX_Invoices_ShipmentId] ON [ops].[Invoices] ([ShipmentId]);
END;

IF NOT EXISTS (
    SELECT * FROM [ops].[__EFMigrationsHistory]
    WHERE [MigrationId] = N'20261021020121_InvoicesAndCreditNotes'
)
BEGIN
    CREATE INDEX [IX_Invoices_SupplySaleId] ON [ops].[Invoices] ([SupplySaleId]);
END;

IF NOT EXISTS (
    SELECT * FROM [ops].[__EFMigrationsHistory]
    WHERE [MigrationId] = N'20261021020121_InvoicesAndCreditNotes'
)
BEGIN
    CREATE INDEX [IX_Invoices_TenantId] ON [ops].[Invoices] ([TenantId]);
END;

IF NOT EXISTS (
    SELECT * FROM [ops].[__EFMigrationsHistory]
    WHERE [MigrationId] = N'20261021020121_InvoicesAndCreditNotes'
)
BEGIN
    CREATE INDEX [IX_Invoices_TenantId_CustomerId_IssuedUtc] ON [ops].[Invoices] ([TenantId], [CustomerId], [IssuedUtc]);
END;

IF NOT EXISTS (
    SELECT * FROM [ops].[__EFMigrationsHistory]
    WHERE [MigrationId] = N'20261021020121_InvoicesAndCreditNotes'
)
BEGIN
    CREATE UNIQUE INDEX [IX_Invoices_TenantId_Number] ON [ops].[Invoices] ([TenantId], [Number]);
END;

IF NOT EXISTS (
    SELECT * FROM [ops].[__EFMigrationsHistory]
    WHERE [MigrationId] = N'20261021020121_InvoicesAndCreditNotes'
)
BEGIN
    EXEC(N'CREATE UNIQUE INDEX [IX_Invoices_TenantId_ShipmentId] ON [ops].[Invoices] ([TenantId], [ShipmentId]) WHERE [ShipmentId] IS NOT NULL AND [Kind] = 1');
END;

IF NOT EXISTS (
    SELECT * FROM [ops].[__EFMigrationsHistory]
    WHERE [MigrationId] = N'20261021020121_InvoicesAndCreditNotes'
)
BEGIN
    EXEC(N'CREATE UNIQUE INDEX [IX_Invoices_TenantId_SupplySaleId] ON [ops].[Invoices] ([TenantId], [SupplySaleId]) WHERE [SupplySaleId] IS NOT NULL AND [Kind] = 2');
END;

IF NOT EXISTS (
    SELECT * FROM [ops].[__EFMigrationsHistory]
    WHERE [MigrationId] = N'20261021020121_InvoicesAndCreditNotes'
)
BEGIN
    CREATE INDEX [IX_Invoices_TenantId_WarehouseId_IssuedUtc] ON [ops].[Invoices] ([TenantId], [WarehouseId], [IssuedUtc]);
END;

IF NOT EXISTS (
    SELECT * FROM [ops].[__EFMigrationsHistory]
    WHERE [MigrationId] = N'20261021020121_InvoicesAndCreditNotes'
)
BEGIN
    CREATE INDEX [IX_Invoices_WarehouseId] ON [ops].[Invoices] ([WarehouseId]);
END;

IF NOT EXISTS (
    SELECT * FROM [ops].[__EFMigrationsHistory]
    WHERE [MigrationId] = N'20261021020121_InvoicesAndCreditNotes'
)
BEGIN
    INSERT INTO [ops].[__EFMigrationsHistory] ([MigrationId], [ProductVersion])
    VALUES (N'20261021020121_InvoicesAndCreditNotes', N'10.0.15');
END;

COMMIT;
GO

BEGIN TRANSACTION;
IF NOT EXISTS (
    SELECT * FROM [ops].[__EFMigrationsHistory]
    WHERE [MigrationId] = N'20261021052018_CashierAndPayments'
)
BEGIN
    ALTER TABLE [ops].[TenantSettings] ADD [AcceptBankTransfer] bit NOT NULL DEFAULT CAST(0 AS bit);
END;

IF NOT EXISTS (
    SELECT * FROM [ops].[__EFMigrationsHistory]
    WHERE [MigrationId] = N'20261021052018_CashierAndPayments'
)
BEGIN
    ALTER TABLE [ops].[TenantSettings] ADD [AcceptCash] bit NOT NULL DEFAULT CAST(1 AS bit);
END;

IF NOT EXISTS (
    SELECT * FROM [ops].[__EFMigrationsHistory]
    WHERE [MigrationId] = N'20261021052018_CashierAndPayments'
)
BEGIN
    ALTER TABLE [ops].[TenantSettings] ADD [AcceptCheque] bit NOT NULL DEFAULT CAST(0 AS bit);
END;

IF NOT EXISTS (
    SELECT * FROM [ops].[__EFMigrationsHistory]
    WHERE [MigrationId] = N'20261021052018_CashierAndPayments'
)
BEGIN
    ALTER TABLE [ops].[TenantSettings] ADD [AcceptZelle] bit NOT NULL DEFAULT CAST(0 AS bit);
END;

IF NOT EXISTS (
    SELECT * FROM [ops].[__EFMigrationsHistory]
    WHERE [MigrationId] = N'20261021052018_CashierAndPayments'
)
BEGIN
    ALTER TABLE [ops].[TenantSettings] ADD [OtherMethod1] nvarchar(30) NULL;
END;

IF NOT EXISTS (
    SELECT * FROM [ops].[__EFMigrationsHistory]
    WHERE [MigrationId] = N'20261021052018_CashierAndPayments'
)
BEGIN
    ALTER TABLE [ops].[TenantSettings] ADD [OtherMethod2] nvarchar(30) NULL;
END;

IF NOT EXISTS (
    SELECT * FROM [ops].[__EFMigrationsHistory]
    WHERE [MigrationId] = N'20261021052018_CashierAndPayments'
)
BEGIN
    ALTER TABLE [ops].[TenantSettings] ADD [OtherMethod3] nvarchar(30) NULL;
END;

IF NOT EXISTS (
    SELECT * FROM [ops].[__EFMigrationsHistory]
    WHERE [MigrationId] = N'20261021052018_CashierAndPayments'
)
BEGIN
    ALTER TABLE [ops].[TenantSettings] ADD [ZelleContact] nvarchar(120) NULL;
END;

IF NOT EXISTS (
    SELECT * FROM [ops].[__EFMigrationsHistory]
    WHERE [MigrationId] = N'20261021052018_CashierAndPayments'
)
BEGIN
    ALTER TABLE [ops].[TenantSettings] ADD [ZelleName] nvarchar(120) NULL;
END;

IF NOT EXISTS (
    SELECT * FROM [ops].[__EFMigrationsHistory]
    WHERE [MigrationId] = N'20261021052018_CashierAndPayments'
)
BEGIN
    ALTER TABLE [ops].[TenantSettings] ADD [ZelleQrKey] nvarchar(300) NULL;
END;

IF NOT EXISTS (
    SELECT * FROM [ops].[__EFMigrationsHistory]
    WHERE [MigrationId] = N'20261021052018_CashierAndPayments'
)
BEGIN
    ALTER TABLE [ops].[TenantSettings] ADD [ZelleTag] nvarchar(120) NULL;
END;

IF NOT EXISTS (
    SELECT * FROM [ops].[__EFMigrationsHistory]
    WHERE [MigrationId] = N'20261021052018_CashierAndPayments'
)
BEGIN
    ALTER TABLE [ops].[TenantSettings] ADD [ZelleTermsEn] nvarchar(2000) NULL;
END;

IF NOT EXISTS (
    SELECT * FROM [ops].[__EFMigrationsHistory]
    WHERE [MigrationId] = N'20261021052018_CashierAndPayments'
)
BEGIN
    ALTER TABLE [ops].[TenantSettings] ADD [ZelleTermsEs] nvarchar(2000) NULL;
END;

IF NOT EXISTS (
    SELECT * FROM [ops].[__EFMigrationsHistory]
    WHERE [MigrationId] = N'20261021052018_CashierAndPayments'
)
BEGIN
    ALTER TABLE [ops].[TenantSettings] ADD [ZelleTermsFr] nvarchar(2000) NULL;
END;

IF NOT EXISTS (
    SELECT * FROM [ops].[__EFMigrationsHistory]
    WHERE [MigrationId] = N'20261021052018_CashierAndPayments'
)
BEGIN
    ALTER TABLE [ops].[Invoices] ADD [PendingTotal] decimal(14,2) NOT NULL DEFAULT 0.0;
END;

IF NOT EXISTS (
    SELECT * FROM [ops].[__EFMigrationsHistory]
    WHERE [MigrationId] = N'20261021052018_CashierAndPayments'
)
BEGIN
    ALTER TABLE [ops].[Invoices] ADD [RefundedTotal] decimal(14,2) NOT NULL DEFAULT 0.0;
END;

IF NOT EXISTS (
    SELECT * FROM [ops].[__EFMigrationsHistory]
    WHERE [MigrationId] = N'20261021052018_CashierAndPayments'
)
BEGIN
    CREATE TABLE [ops].[CashDrawers] (
        [Id] uniqueidentifier NOT NULL,
        [WarehouseId] uniqueidentifier NOT NULL,
        [UserId] uniqueidentifier NOT NULL,
        [Status] int NOT NULL,
        [Float] decimal(14,2) NOT NULL,
        [CashIn] decimal(14,2) NOT NULL,
        [CashOut] decimal(14,2) NOT NULL,
        [Counted] decimal(14,2) NULL,
        [Difference] decimal(14,2) NULL,
        [CloseNote] nvarchar(500) NULL,
        [OpenedUtc] datetimeoffset NOT NULL,
        [ClosedUtc] datetimeoffset NULL,
        [RowVersion] rowversion NULL,
        [CreatedUtc] datetimeoffset NOT NULL,
        [LastModifiedUtc] datetimeoffset NULL,
        [TenantId] uniqueidentifier NOT NULL,
        CONSTRAINT [PK_CashDrawers] PRIMARY KEY ([Id]),
        CONSTRAINT [FK_CashDrawers_Warehouses_WarehouseId] FOREIGN KEY ([WarehouseId]) REFERENCES [ops].[Warehouses] ([Id]) ON DELETE NO ACTION
    );
END;

IF NOT EXISTS (
    SELECT * FROM [ops].[__EFMigrationsHistory]
    WHERE [MigrationId] = N'20261021052018_CashierAndPayments'
)
BEGIN
    CREATE TABLE [ops].[Payments] (
        [Id] uniqueidentifier NOT NULL,
        [Number] varchar(20) NOT NULL,
        [InvoiceId] uniqueidentifier NOT NULL,
        [CustomerId] uniqueidentifier NOT NULL,
        [WarehouseId] uniqueidentifier NOT NULL,
        [DrawerId] uniqueidentifier NULL,
        [TakenByUserId] uniqueidentifier NOT NULL,
        [TakenUtc] datetimeoffset NOT NULL,
        [CurrencyCode] char(3) NOT NULL,
        [Total] decimal(14,2) NOT NULL,
        [Pending] bit NOT NULL,
        [ZelleTermsAccepted] bit NOT NULL,
        [RequestKey] uniqueidentifier NOT NULL,
        [RowVersion] rowversion NULL,
        [CreatedUtc] datetimeoffset NOT NULL,
        [LastModifiedUtc] datetimeoffset NULL,
        [TenantId] uniqueidentifier NOT NULL,
        [Tenders] nvarchar(max) NULL,
        CONSTRAINT [PK_Payments] PRIMARY KEY ([Id]),
        CONSTRAINT [FK_Payments_CashDrawers_DrawerId] FOREIGN KEY ([DrawerId]) REFERENCES [ops].[CashDrawers] ([Id]) ON DELETE NO ACTION,
        CONSTRAINT [FK_Payments_Customers_CustomerId] FOREIGN KEY ([CustomerId]) REFERENCES [ops].[Customers] ([Id]) ON DELETE NO ACTION,
        CONSTRAINT [FK_Payments_Invoices_InvoiceId] FOREIGN KEY ([InvoiceId]) REFERENCES [ops].[Invoices] ([Id]) ON DELETE NO ACTION,
        CONSTRAINT [FK_Payments_Warehouses_WarehouseId] FOREIGN KEY ([WarehouseId]) REFERENCES [ops].[Warehouses] ([Id]) ON DELETE NO ACTION
    );
END;

IF NOT EXISTS (
    SELECT * FROM [ops].[__EFMigrationsHistory]
    WHERE [MigrationId] = N'20261021052018_CashierAndPayments'
)
BEGIN
    CREATE TABLE [ops].[Refunds] (
        [Id] uniqueidentifier NOT NULL,
        [Number] varchar(20) NOT NULL,
        [InvoiceId] uniqueidentifier NOT NULL,
        [WarehouseId] uniqueidentifier NOT NULL,
        [Method] int NOT NULL,
        [Amount] decimal(14,2) NOT NULL,
        [Reason] nvarchar(500) NOT NULL,
        [Reference] nvarchar(60) NULL,
        [DrawerId] uniqueidentifier NULL,
        [ByUserId] uniqueidentifier NOT NULL,
        [RequestKey] uniqueidentifier NOT NULL,
        [CreatedUtc] datetimeoffset NOT NULL,
        [LastModifiedUtc] datetimeoffset NULL,
        [TenantId] uniqueidentifier NOT NULL,
        CONSTRAINT [PK_Refunds] PRIMARY KEY ([Id]),
        CONSTRAINT [FK_Refunds_CashDrawers_DrawerId] FOREIGN KEY ([DrawerId]) REFERENCES [ops].[CashDrawers] ([Id]) ON DELETE NO ACTION,
        CONSTRAINT [FK_Refunds_Invoices_InvoiceId] FOREIGN KEY ([InvoiceId]) REFERENCES [ops].[Invoices] ([Id]) ON DELETE NO ACTION
    );
END;

IF NOT EXISTS (
    SELECT * FROM [ops].[__EFMigrationsHistory]
    WHERE [MigrationId] = N'20261021052018_CashierAndPayments'
)
BEGIN
    CREATE INDEX [IX_CashDrawers_TenantId] ON [ops].[CashDrawers] ([TenantId]);
END;

IF NOT EXISTS (
    SELECT * FROM [ops].[__EFMigrationsHistory]
    WHERE [MigrationId] = N'20261021052018_CashierAndPayments'
)
BEGIN
    EXEC(N'CREATE UNIQUE INDEX [IX_CashDrawers_TenantId_UserId_WarehouseId] ON [ops].[CashDrawers] ([TenantId], [UserId], [WarehouseId]) WHERE [Status] = 1');
END;

IF NOT EXISTS (
    SELECT * FROM [ops].[__EFMigrationsHistory]
    WHERE [MigrationId] = N'20261021052018_CashierAndPayments'
)
BEGIN
    CREATE INDEX [IX_CashDrawers_TenantId_WarehouseId_OpenedUtc] ON [ops].[CashDrawers] ([TenantId], [WarehouseId], [OpenedUtc]);
END;

IF NOT EXISTS (
    SELECT * FROM [ops].[__EFMigrationsHistory]
    WHERE [MigrationId] = N'20261021052018_CashierAndPayments'
)
BEGIN
    CREATE INDEX [IX_CashDrawers_WarehouseId] ON [ops].[CashDrawers] ([WarehouseId]);
END;

IF NOT EXISTS (
    SELECT * FROM [ops].[__EFMigrationsHistory]
    WHERE [MigrationId] = N'20261021052018_CashierAndPayments'
)
BEGIN
    CREATE INDEX [IX_Payments_CustomerId] ON [ops].[Payments] ([CustomerId]);
END;

IF NOT EXISTS (
    SELECT * FROM [ops].[__EFMigrationsHistory]
    WHERE [MigrationId] = N'20261021052018_CashierAndPayments'
)
BEGIN
    CREATE INDEX [IX_Payments_DrawerId] ON [ops].[Payments] ([DrawerId]);
END;

IF NOT EXISTS (
    SELECT * FROM [ops].[__EFMigrationsHistory]
    WHERE [MigrationId] = N'20261021052018_CashierAndPayments'
)
BEGIN
    CREATE INDEX [IX_Payments_InvoiceId] ON [ops].[Payments] ([InvoiceId]);
END;

IF NOT EXISTS (
    SELECT * FROM [ops].[__EFMigrationsHistory]
    WHERE [MigrationId] = N'20261021052018_CashierAndPayments'
)
BEGIN
    CREATE INDEX [IX_Payments_TenantId] ON [ops].[Payments] ([TenantId]);
END;

IF NOT EXISTS (
    SELECT * FROM [ops].[__EFMigrationsHistory]
    WHERE [MigrationId] = N'20261021052018_CashierAndPayments'
)
BEGIN
    CREATE INDEX [IX_Payments_TenantId_InvoiceId] ON [ops].[Payments] ([TenantId], [InvoiceId]);
END;

IF NOT EXISTS (
    SELECT * FROM [ops].[__EFMigrationsHistory]
    WHERE [MigrationId] = N'20261021052018_CashierAndPayments'
)
BEGIN
    CREATE UNIQUE INDEX [IX_Payments_TenantId_Number] ON [ops].[Payments] ([TenantId], [Number]);
END;

IF NOT EXISTS (
    SELECT * FROM [ops].[__EFMigrationsHistory]
    WHERE [MigrationId] = N'20261021052018_CashierAndPayments'
)
BEGIN
    CREATE UNIQUE INDEX [IX_Payments_TenantId_RequestKey] ON [ops].[Payments] ([TenantId], [RequestKey]);
END;

IF NOT EXISTS (
    SELECT * FROM [ops].[__EFMigrationsHistory]
    WHERE [MigrationId] = N'20261021052018_CashierAndPayments'
)
BEGIN
    CREATE INDEX [IX_Payments_TenantId_WarehouseId_Pending] ON [ops].[Payments] ([TenantId], [WarehouseId], [Pending]);
END;

IF NOT EXISTS (
    SELECT * FROM [ops].[__EFMigrationsHistory]
    WHERE [MigrationId] = N'20261021052018_CashierAndPayments'
)
BEGIN
    CREATE INDEX [IX_Payments_WarehouseId] ON [ops].[Payments] ([WarehouseId]);
END;

IF NOT EXISTS (
    SELECT * FROM [ops].[__EFMigrationsHistory]
    WHERE [MigrationId] = N'20261021052018_CashierAndPayments'
)
BEGIN
    CREATE INDEX [IX_Refunds_DrawerId] ON [ops].[Refunds] ([DrawerId]);
END;

IF NOT EXISTS (
    SELECT * FROM [ops].[__EFMigrationsHistory]
    WHERE [MigrationId] = N'20261021052018_CashierAndPayments'
)
BEGIN
    CREATE INDEX [IX_Refunds_InvoiceId] ON [ops].[Refunds] ([InvoiceId]);
END;

IF NOT EXISTS (
    SELECT * FROM [ops].[__EFMigrationsHistory]
    WHERE [MigrationId] = N'20261021052018_CashierAndPayments'
)
BEGIN
    CREATE INDEX [IX_Refunds_TenantId] ON [ops].[Refunds] ([TenantId]);
END;

IF NOT EXISTS (
    SELECT * FROM [ops].[__EFMigrationsHistory]
    WHERE [MigrationId] = N'20261021052018_CashierAndPayments'
)
BEGIN
    CREATE INDEX [IX_Refunds_TenantId_InvoiceId] ON [ops].[Refunds] ([TenantId], [InvoiceId]);
END;

IF NOT EXISTS (
    SELECT * FROM [ops].[__EFMigrationsHistory]
    WHERE [MigrationId] = N'20261021052018_CashierAndPayments'
)
BEGIN
    CREATE UNIQUE INDEX [IX_Refunds_TenantId_Number] ON [ops].[Refunds] ([TenantId], [Number]);
END;

IF NOT EXISTS (
    SELECT * FROM [ops].[__EFMigrationsHistory]
    WHERE [MigrationId] = N'20261021052018_CashierAndPayments'
)
BEGIN
    CREATE UNIQUE INDEX [IX_Refunds_TenantId_RequestKey] ON [ops].[Refunds] ([TenantId], [RequestKey]);
END;

IF NOT EXISTS (
    SELECT * FROM [ops].[__EFMigrationsHistory]
    WHERE [MigrationId] = N'20261021052018_CashierAndPayments'
)
BEGIN
    INSERT INTO [ops].[__EFMigrationsHistory] ([MigrationId], [ProductVersion])
    VALUES (N'20261021052018_CashierAndPayments', N'10.0.15');
END;

COMMIT;
GO

BEGIN TRANSACTION;
IF NOT EXISTS (
    SELECT * FROM [ops].[__EFMigrationsHistory]
    WHERE [MigrationId] = N'20261021061949_BundlesAndRepackBoxes'
)
BEGIN
    ALTER TABLE [ops].[TenantSettings] ADD [BoxPrefix] varchar(6) NOT NULL DEFAULT 'CB';
END;

IF NOT EXISTS (
    SELECT * FROM [ops].[__EFMigrationsHistory]
    WHERE [MigrationId] = N'20261021061949_BundlesAndRepackBoxes'
)
BEGIN
    ALTER TABLE [ops].[TenantSettings] ADD [BundlePrefix] varchar(6) NOT NULL DEFAULT 'BD';
END;

IF NOT EXISTS (
    SELECT * FROM [ops].[__EFMigrationsHistory]
    WHERE [MigrationId] = N'20261021061949_BundlesAndRepackBoxes'
)
BEGIN
    ALTER TABLE [ops].[TenantSettings] ADD [BundleTargetRule] int NOT NULL DEFAULT 1;
END;

IF NOT EXISTS (
    SELECT * FROM [ops].[__EFMigrationsHistory]
    WHERE [MigrationId] = N'20261021061949_BundlesAndRepackBoxes'
)
BEGIN
    ALTER TABLE [ops].[TenantSettings] ADD [BundleTypes] nvarchar(372) NULL;
END;

IF NOT EXISTS (
    SELECT * FROM [ops].[__EFMigrationsHistory]
    WHERE [MigrationId] = N'20261021061949_BundlesAndRepackBoxes'
)
BEGIN
    ALTER TABLE [ops].[TenantSettings] ADD [ConsolidationWay] int NOT NULL DEFAULT 1;
END;

IF NOT EXISTS (
    SELECT * FROM [ops].[__EFMigrationsHistory]
    WHERE [MigrationId] = N'20261021061949_BundlesAndRepackBoxes'
)
BEGIN
    EXEC(N'UPDATE [ops].[TenantSettings] SET [BundlePrefix] = CASE WHEN N''BDL'' IN ([ShipmentPrefix], [ReceivingPrefix], [InvoicePrefix], [PaymentPrefix], [CustomerPrefix], [ParcelPrefix], [SupplyOrderPrefix], [CreditNotePrefix]) THEN N''BNDL'' ELSE N''BDL'' END WHERE N''BD'' IN ([ShipmentPrefix], [ReceivingPrefix], [InvoicePrefix], [PaymentPrefix], [CustomerPrefix], [ParcelPrefix], [SupplyOrderPrefix], [CreditNotePrefix])');
END;

IF NOT EXISTS (
    SELECT * FROM [ops].[__EFMigrationsHistory]
    WHERE [MigrationId] = N'20261021061949_BundlesAndRepackBoxes'
)
BEGIN
    EXEC(N'UPDATE [ops].[TenantSettings] SET [BoxPrefix] = CASE WHEN N''CBX'' IN ([ShipmentPrefix], [ReceivingPrefix], [InvoicePrefix], [PaymentPrefix], [CustomerPrefix], [ParcelPrefix], [SupplyOrderPrefix], [CreditNotePrefix]) THEN N''RPK'' ELSE N''CBX'' END WHERE N''CB'' IN ([ShipmentPrefix], [ReceivingPrefix], [InvoicePrefix], [PaymentPrefix], [CustomerPrefix], [ParcelPrefix], [SupplyOrderPrefix], [CreditNotePrefix])');
END;

IF NOT EXISTS (
    SELECT * FROM [ops].[__EFMigrationsHistory]
    WHERE [MigrationId] = N'20261021061949_BundlesAndRepackBoxes'
)
BEGIN
    ALTER TABLE [ops].[Shipments] ADD [ConsolidationWay] int NULL;
END;

IF NOT EXISTS (
    SELECT * FROM [ops].[__EFMigrationsHistory]
    WHERE [MigrationId] = N'20261021061949_BundlesAndRepackBoxes'
)
BEGIN
    ALTER TABLE [ops].[Parcels] ADD [BoxId] uniqueidentifier NULL;
END;

IF NOT EXISTS (
    SELECT * FROM [ops].[__EFMigrationsHistory]
    WHERE [MigrationId] = N'20261021061949_BundlesAndRepackBoxes'
)
BEGIN
    ALTER TABLE [ops].[Parcels] ADD [BundleId] uniqueidentifier NULL;
END;

IF NOT EXISTS (
    SELECT * FROM [ops].[__EFMigrationsHistory]
    WHERE [MigrationId] = N'20261021061949_BundlesAndRepackBoxes'
)
BEGIN
    CREATE TABLE [ops].[Bundles] (
        [Id] uniqueidentifier NOT NULL,
        [Number] varchar(40) NOT NULL,
        [WarehouseId] uniqueidentifier NOT NULL,
        [DestinationWarehouseId] uniqueidentifier NULL,
        [DestinationCountryCode] char(2) NOT NULL,
        [ServiceCode] varchar(40) NOT NULL,
        [TypeName] nvarchar(30) NULL,
        [Basis] int NOT NULL,
        [TargetKg] decimal(12,3) NULL,
        [Divisor] decimal(12,3) NULL,
        [Status] int NOT NULL,
        [ParcelCount] int NOT NULL,
        [ParcelsWeightKg] decimal(12,3) NOT NULL,
        [ParcelsVolumetricKg] decimal(12,3) NOT NULL,
        [WeightKg] decimal(12,3) NULL,
        [LengthCm] decimal(8,1) NULL,
        [WidthCm] decimal(8,1) NULL,
        [HeightCm] decimal(8,1) NULL,
        [VolumetricKg] decimal(12,3) NULL,
        [CreatedByUserId] uniqueidentifier NOT NULL,
        [RequestKey] uniqueidentifier NULL,
        [ClosedUtc] datetimeoffset NULL,
        [ClosedByUserId] uniqueidentifier NULL,
        [VoidedUtc] datetimeoffset NULL,
        [VoidedByUserId] uniqueidentifier NULL,
        [VoidReason] nvarchar(300) NULL,
        [RowVersion] rowversion NULL,
        [CreatedUtc] datetimeoffset NOT NULL,
        [LastModifiedUtc] datetimeoffset NULL,
        [TenantId] uniqueidentifier NOT NULL,
        CONSTRAINT [PK_Bundles] PRIMARY KEY ([Id]),
        CONSTRAINT [FK_Bundles_Warehouses_DestinationWarehouseId] FOREIGN KEY ([DestinationWarehouseId]) REFERENCES [ops].[Warehouses] ([Id]) ON DELETE NO ACTION,
        CONSTRAINT [FK_Bundles_Warehouses_WarehouseId] FOREIGN KEY ([WarehouseId]) REFERENCES [ops].[Warehouses] ([Id]) ON DELETE NO ACTION
    );
END;

IF NOT EXISTS (
    SELECT * FROM [ops].[__EFMigrationsHistory]
    WHERE [MigrationId] = N'20261021061949_BundlesAndRepackBoxes'
)
BEGIN
    CREATE TABLE [ops].[RepackBoxes] (
        [Id] uniqueidentifier NOT NULL,
        [Number] varchar(40) NOT NULL,
        [WarehouseId] uniqueidentifier NOT NULL,
        [ShipmentId] uniqueidentifier NOT NULL,
        [Status] int NOT NULL,
        [ParcelCount] int NOT NULL,
        [ParcelsWeightKg] decimal(12,3) NOT NULL,
        [WeightKg] decimal(12,3) NULL,
        [LengthCm] decimal(8,1) NULL,
        [WidthCm] decimal(8,1) NULL,
        [HeightCm] decimal(8,1) NULL,
        [BundleId] uniqueidentifier NULL,
        [CreatedByUserId] uniqueidentifier NOT NULL,
        [RequestKey] uniqueidentifier NULL,
        [ClosedUtc] datetimeoffset NULL,
        [ClosedByUserId] uniqueidentifier NULL,
        [VoidedUtc] datetimeoffset NULL,
        [VoidedByUserId] uniqueidentifier NULL,
        [VoidReason] nvarchar(300) NULL,
        [RowVersion] rowversion NULL,
        [CreatedUtc] datetimeoffset NOT NULL,
        [LastModifiedUtc] datetimeoffset NULL,
        [TenantId] uniqueidentifier NOT NULL,
        CONSTRAINT [PK_RepackBoxes] PRIMARY KEY ([Id]),
        CONSTRAINT [FK_RepackBoxes_Bundles_BundleId] FOREIGN KEY ([BundleId]) REFERENCES [ops].[Bundles] ([Id]) ON DELETE NO ACTION,
        CONSTRAINT [FK_RepackBoxes_Shipments_ShipmentId] FOREIGN KEY ([ShipmentId]) REFERENCES [ops].[Shipments] ([Id]) ON DELETE NO ACTION,
        CONSTRAINT [FK_RepackBoxes_Warehouses_WarehouseId] FOREIGN KEY ([WarehouseId]) REFERENCES [ops].[Warehouses] ([Id]) ON DELETE NO ACTION
    );
END;

IF NOT EXISTS (
    SELECT * FROM [ops].[__EFMigrationsHistory]
    WHERE [MigrationId] = N'20261021061949_BundlesAndRepackBoxes'
)
BEGIN
    CREATE INDEX [IX_Parcels_BoxId] ON [ops].[Parcels] ([BoxId]);
END;

IF NOT EXISTS (
    SELECT * FROM [ops].[__EFMigrationsHistory]
    WHERE [MigrationId] = N'20261021061949_BundlesAndRepackBoxes'
)
BEGIN
    CREATE INDEX [IX_Parcels_BundleId] ON [ops].[Parcels] ([BundleId]);
END;

IF NOT EXISTS (
    SELECT * FROM [ops].[__EFMigrationsHistory]
    WHERE [MigrationId] = N'20261021061949_BundlesAndRepackBoxes'
)
BEGIN
    CREATE INDEX [IX_Parcels_TenantId_BoxId] ON [ops].[Parcels] ([TenantId], [BoxId]);
END;

IF NOT EXISTS (
    SELECT * FROM [ops].[__EFMigrationsHistory]
    WHERE [MigrationId] = N'20261021061949_BundlesAndRepackBoxes'
)
BEGIN
    CREATE INDEX [IX_Parcels_TenantId_BundleId] ON [ops].[Parcels] ([TenantId], [BundleId]);
END;

IF NOT EXISTS (
    SELECT * FROM [ops].[__EFMigrationsHistory]
    WHERE [MigrationId] = N'20261021061949_BundlesAndRepackBoxes'
)
BEGIN
    CREATE INDEX [IX_Bundles_DestinationWarehouseId] ON [ops].[Bundles] ([DestinationWarehouseId]);
END;

IF NOT EXISTS (
    SELECT * FROM [ops].[__EFMigrationsHistory]
    WHERE [MigrationId] = N'20261021061949_BundlesAndRepackBoxes'
)
BEGIN
    CREATE INDEX [IX_Bundles_TenantId] ON [ops].[Bundles] ([TenantId]);
END;

IF NOT EXISTS (
    SELECT * FROM [ops].[__EFMigrationsHistory]
    WHERE [MigrationId] = N'20261021061949_BundlesAndRepackBoxes'
)
BEGIN
    CREATE UNIQUE INDEX [IX_Bundles_TenantId_Number] ON [ops].[Bundles] ([TenantId], [Number]);
END;

IF NOT EXISTS (
    SELECT * FROM [ops].[__EFMigrationsHistory]
    WHERE [MigrationId] = N'20261021061949_BundlesAndRepackBoxes'
)
BEGIN
    EXEC(N'CREATE UNIQUE INDEX [IX_Bundles_TenantId_RequestKey] ON [ops].[Bundles] ([TenantId], [RequestKey]) WHERE [RequestKey] IS NOT NULL');
END;

IF NOT EXISTS (
    SELECT * FROM [ops].[__EFMigrationsHistory]
    WHERE [MigrationId] = N'20261021061949_BundlesAndRepackBoxes'
)
BEGIN
    CREATE INDEX [IX_Bundles_TenantId_WarehouseId_Status] ON [ops].[Bundles] ([TenantId], [WarehouseId], [Status]);
END;

IF NOT EXISTS (
    SELECT * FROM [ops].[__EFMigrationsHistory]
    WHERE [MigrationId] = N'20261021061949_BundlesAndRepackBoxes'
)
BEGIN
    CREATE INDEX [IX_Bundles_WarehouseId] ON [ops].[Bundles] ([WarehouseId]);
END;

IF NOT EXISTS (
    SELECT * FROM [ops].[__EFMigrationsHistory]
    WHERE [MigrationId] = N'20261021061949_BundlesAndRepackBoxes'
)
BEGIN
    CREATE INDEX [IX_RepackBoxes_BundleId] ON [ops].[RepackBoxes] ([BundleId]);
END;

IF NOT EXISTS (
    SELECT * FROM [ops].[__EFMigrationsHistory]
    WHERE [MigrationId] = N'20261021061949_BundlesAndRepackBoxes'
)
BEGIN
    CREATE INDEX [IX_RepackBoxes_ShipmentId] ON [ops].[RepackBoxes] ([ShipmentId]);
END;

IF NOT EXISTS (
    SELECT * FROM [ops].[__EFMigrationsHistory]
    WHERE [MigrationId] = N'20261021061949_BundlesAndRepackBoxes'
)
BEGIN
    CREATE INDEX [IX_RepackBoxes_TenantId] ON [ops].[RepackBoxes] ([TenantId]);
END;

IF NOT EXISTS (
    SELECT * FROM [ops].[__EFMigrationsHistory]
    WHERE [MigrationId] = N'20261021061949_BundlesAndRepackBoxes'
)
BEGIN
    CREATE INDEX [IX_RepackBoxes_TenantId_BundleId] ON [ops].[RepackBoxes] ([TenantId], [BundleId]);
END;

IF NOT EXISTS (
    SELECT * FROM [ops].[__EFMigrationsHistory]
    WHERE [MigrationId] = N'20261021061949_BundlesAndRepackBoxes'
)
BEGIN
    CREATE UNIQUE INDEX [IX_RepackBoxes_TenantId_Number] ON [ops].[RepackBoxes] ([TenantId], [Number]);
END;

IF NOT EXISTS (
    SELECT * FROM [ops].[__EFMigrationsHistory]
    WHERE [MigrationId] = N'20261021061949_BundlesAndRepackBoxes'
)
BEGIN
    EXEC(N'CREATE UNIQUE INDEX [IX_RepackBoxes_TenantId_ShipmentId] ON [ops].[RepackBoxes] ([TenantId], [ShipmentId]) WHERE [Status] <> 3');
END;

IF NOT EXISTS (
    SELECT * FROM [ops].[__EFMigrationsHistory]
    WHERE [MigrationId] = N'20261021061949_BundlesAndRepackBoxes'
)
BEGIN
    CREATE INDEX [IX_RepackBoxes_TenantId_WarehouseId_Status] ON [ops].[RepackBoxes] ([TenantId], [WarehouseId], [Status]);
END;

IF NOT EXISTS (
    SELECT * FROM [ops].[__EFMigrationsHistory]
    WHERE [MigrationId] = N'20261021061949_BundlesAndRepackBoxes'
)
BEGIN
    CREATE INDEX [IX_RepackBoxes_WarehouseId] ON [ops].[RepackBoxes] ([WarehouseId]);
END;

IF NOT EXISTS (
    SELECT * FROM [ops].[__EFMigrationsHistory]
    WHERE [MigrationId] = N'20261021061949_BundlesAndRepackBoxes'
)
BEGIN
    ALTER TABLE [ops].[Parcels] ADD CONSTRAINT [FK_Parcels_Bundles_BundleId] FOREIGN KEY ([BundleId]) REFERENCES [ops].[Bundles] ([Id]) ON DELETE NO ACTION;
END;

IF NOT EXISTS (
    SELECT * FROM [ops].[__EFMigrationsHistory]
    WHERE [MigrationId] = N'20261021061949_BundlesAndRepackBoxes'
)
BEGIN
    ALTER TABLE [ops].[Parcels] ADD CONSTRAINT [FK_Parcels_RepackBoxes_BoxId] FOREIGN KEY ([BoxId]) REFERENCES [ops].[RepackBoxes] ([Id]) ON DELETE NO ACTION;
END;

IF NOT EXISTS (
    SELECT * FROM [ops].[__EFMigrationsHistory]
    WHERE [MigrationId] = N'20261021061949_BundlesAndRepackBoxes'
)
BEGIN
    INSERT INTO [ops].[__EFMigrationsHistory] ([MigrationId], [ProductVersion])
    VALUES (N'20261021061949_BundlesAndRepackBoxes', N'10.0.15');
END;

COMMIT;
GO

BEGIN TRANSACTION;
IF NOT EXISTS (
    SELECT * FROM [ops].[__EFMigrationsHistory]
    WHERE [MigrationId] = N'20261021073618_CreditAccounts'
)
BEGIN
    ALTER TABLE [ops].[TenantSettings] ADD [CreditOverLimit] int NOT NULL DEFAULT 1;
END;

IF NOT EXISTS (
    SELECT * FROM [ops].[__EFMigrationsHistory]
    WHERE [MigrationId] = N'20261021073618_CreditAccounts'
)
BEGIN
    ALTER TABLE [ops].[TenantSettings] ADD [CreditStatements] bit NOT NULL DEFAULT CAST(1 AS bit);
END;

IF NOT EXISTS (
    SELECT * FROM [ops].[__EFMigrationsHistory]
    WHERE [MigrationId] = N'20261021073618_CreditAccounts'
)
BEGIN
    ALTER TABLE [ops].[TenantSettings] ADD [CreditTermsDays] int NOT NULL DEFAULT 30;
END;

IF NOT EXISTS (
    SELECT * FROM [ops].[__EFMigrationsHistory]
    WHERE [MigrationId] = N'20261021073618_CreditAccounts'
)
BEGIN
    ALTER TABLE [ops].[Invoices] ADD [AccountDecidedByUserId] uniqueidentifier NULL;
END;

IF NOT EXISTS (
    SELECT * FROM [ops].[__EFMigrationsHistory]
    WHERE [MigrationId] = N'20261021073618_CreditAccounts'
)
BEGIN
    ALTER TABLE [ops].[Invoices] ADD [AccountRequestedByUserId] uniqueidentifier NULL;
END;

IF NOT EXISTS (
    SELECT * FROM [ops].[__EFMigrationsHistory]
    WHERE [MigrationId] = N'20261021073618_CreditAccounts'
)
BEGIN
    ALTER TABLE [ops].[Invoices] ADD [AccountRequestedUtc] datetimeoffset NULL;
END;

IF NOT EXISTS (
    SELECT * FROM [ops].[__EFMigrationsHistory]
    WHERE [MigrationId] = N'20261021073618_CreditAccounts'
)
BEGIN
    ALTER TABLE [ops].[Invoices] ADD [DueOn] date NULL;
END;

IF NOT EXISTS (
    SELECT * FROM [ops].[__EFMigrationsHistory]
    WHERE [MigrationId] = N'20261021073618_CreditAccounts'
)
BEGIN
    ALTER TABLE [ops].[Invoices] ADD [OnAccount] int NOT NULL DEFAULT 0;
END;

IF NOT EXISTS (
    SELECT * FROM [ops].[__EFMigrationsHistory]
    WHERE [MigrationId] = N'20261021073618_CreditAccounts'
)
BEGIN
    CREATE TABLE [ops].[CreditAccounts] (
        [Id] uniqueidentifier NOT NULL,
        [CustomerId] uniqueidentifier NOT NULL,
        [Status] int NOT NULL,
        [Limit] decimal(14,2) NOT NULL,
        [TermsDays] int NULL,
        [Reason] nvarchar(500) NULL,
        [OpenedByUserId] uniqueidentifier NOT NULL,
        [ChangedByUserId] uniqueidentifier NULL,
        [StatementMonth] varchar(7) NULL,
        [RowVersion] rowversion NULL,
        [CreatedUtc] datetimeoffset NOT NULL,
        [LastModifiedUtc] datetimeoffset NULL,
        [TenantId] uniqueidentifier NOT NULL,
        CONSTRAINT [PK_CreditAccounts] PRIMARY KEY ([Id]),
        CONSTRAINT [FK_CreditAccounts_Customers_CustomerId] FOREIGN KEY ([CustomerId]) REFERENCES [ops].[Customers] ([Id]) ON DELETE NO ACTION
    );
END;

IF NOT EXISTS (
    SELECT * FROM [ops].[__EFMigrationsHistory]
    WHERE [MigrationId] = N'20261021073618_CreditAccounts'
)
BEGIN
    EXEC(N'CREATE INDEX [IX_Invoices_TenantId_OnAccount_CustomerId] ON [ops].[Invoices] ([TenantId], [OnAccount], [CustomerId]) WHERE [OnAccount] <> 0');
END;

IF NOT EXISTS (
    SELECT * FROM [ops].[__EFMigrationsHistory]
    WHERE [MigrationId] = N'20261021073618_CreditAccounts'
)
BEGIN
    CREATE INDEX [IX_CreditAccounts_CustomerId] ON [ops].[CreditAccounts] ([CustomerId]);
END;

IF NOT EXISTS (
    SELECT * FROM [ops].[__EFMigrationsHistory]
    WHERE [MigrationId] = N'20261021073618_CreditAccounts'
)
BEGIN
    CREATE INDEX [IX_CreditAccounts_TenantId] ON [ops].[CreditAccounts] ([TenantId]);
END;

IF NOT EXISTS (
    SELECT * FROM [ops].[__EFMigrationsHistory]
    WHERE [MigrationId] = N'20261021073618_CreditAccounts'
)
BEGIN
    CREATE UNIQUE INDEX [IX_CreditAccounts_TenantId_CustomerId] ON [ops].[CreditAccounts] ([TenantId], [CustomerId]);
END;

IF NOT EXISTS (
    SELECT * FROM [ops].[__EFMigrationsHistory]
    WHERE [MigrationId] = N'20261021073618_CreditAccounts'
)
BEGIN
    INSERT INTO [ops].[__EFMigrationsHistory] ([MigrationId], [ProductVersion])
    VALUES (N'20261021073618_CreditAccounts', N'10.0.15');
END;

COMMIT;
GO

BEGIN TRANSACTION;
IF NOT EXISTS (
    SELECT * FROM [ops].[__EFMigrationsHistory]
    WHERE [MigrationId] = N'20261021092342_Dispatches'
)
BEGIN
    ALTER TABLE [ops].[TenantSettings] ADD [DispatchPrefix] varchar(6) NOT NULL DEFAULT 'DSP';
END;

IF NOT EXISTS (
    SELECT * FROM [ops].[__EFMigrationsHistory]
    WHERE [MigrationId] = N'20261021092342_Dispatches'
)
BEGIN
    ALTER TABLE [ops].[Bundles] ADD [DispatchId] uniqueidentifier NULL;
END;

IF NOT EXISTS (
    SELECT * FROM [ops].[__EFMigrationsHistory]
    WHERE [MigrationId] = N'20261021092342_Dispatches'
)
BEGIN
    CREATE TABLE [ops].[Carriers] (
        [Id] uniqueidentifier NOT NULL,
        [Name] nvarchar(80) NOT NULL,
        [Kind] int NOT NULL,
        [AccountNumber] nvarchar(40) NULL,
        [AirlinePrefix] char(3) NULL,
        [IsActive] bit NOT NULL,
        [RowVersion] rowversion NULL,
        [CreatedUtc] datetimeoffset NOT NULL,
        [LastModifiedUtc] datetimeoffset NULL,
        [TenantId] uniqueidentifier NOT NULL,
        CONSTRAINT [PK_Carriers] PRIMARY KEY ([Id])
    );
END;

IF NOT EXISTS (
    SELECT * FROM [ops].[__EFMigrationsHistory]
    WHERE [MigrationId] = N'20261021092342_Dispatches'
)
BEGIN
    CREATE TABLE [ops].[Dispatches] (
        [Id] uniqueidentifier NOT NULL,
        [Number] varchar(40) NOT NULL,
        [WarehouseId] uniqueidentifier NOT NULL,
        [DestinationWarehouseId] uniqueidentifier NULL,
        [DestinationCountryCode] char(2) NOT NULL,
        [ServiceCode] varchar(40) NOT NULL,
        [CutoffUtc] datetimeoffset NULL,
        [Notes] nvarchar(500) NULL,
        [Status] int NOT NULL,
        [BundleCount] int NOT NULL,
        [CreatedByUserId] uniqueidentifier NOT NULL,
        [RequestKey] uniqueidentifier NULL,
        [ClosedUtc] datetimeoffset NULL,
        [DepartedUtc] datetimeoffset NULL,
        [ArrivedUtc] datetimeoffset NULL,
        [CancelledUtc] datetimeoffset NULL,
        [CancelReason] nvarchar(300) NULL,
        [RowVersion] rowversion NULL,
        [CreatedUtc] datetimeoffset NOT NULL,
        [LastModifiedUtc] datetimeoffset NULL,
        [TenantId] uniqueidentifier NOT NULL,
        [Legs] nvarchar(max) NULL,
        CONSTRAINT [PK_Dispatches] PRIMARY KEY ([Id]),
        CONSTRAINT [FK_Dispatches_Warehouses_DestinationWarehouseId] FOREIGN KEY ([DestinationWarehouseId]) REFERENCES [ops].[Warehouses] ([Id]) ON DELETE NO ACTION,
        CONSTRAINT [FK_Dispatches_Warehouses_WarehouseId] FOREIGN KEY ([WarehouseId]) REFERENCES [ops].[Warehouses] ([Id]) ON DELETE NO ACTION
    );
END;

IF NOT EXISTS (
    SELECT * FROM [ops].[__EFMigrationsHistory]
    WHERE [MigrationId] = N'20261021092342_Dispatches'
)
BEGIN
    CREATE TABLE [ops].[CarrierRates] (
        [Id] uniqueidentifier NOT NULL,
        [CarrierId] uniqueidentifier NOT NULL,
        [DestinationWarehouseId] uniqueidentifier NULL,
        [CountryCode] char(2) NOT NULL,
        [BundleType] nvarchar(30) NULL,
        [PerKg] decimal(14,4) NULL,
        [Minimum] decimal(14,4) NULL,
        [PerBundle] decimal(14,4) NULL,
        [StartsOn] date NOT NULL,
        [CreatedUtc] datetimeoffset NOT NULL,
        [LastModifiedUtc] datetimeoffset NULL,
        [TenantId] uniqueidentifier NOT NULL,
        CONSTRAINT [PK_CarrierRates] PRIMARY KEY ([Id]),
        CONSTRAINT [FK_CarrierRates_Carriers_CarrierId] FOREIGN KEY ([CarrierId]) REFERENCES [ops].[Carriers] ([Id]) ON DELETE NO ACTION,
        CONSTRAINT [FK_CarrierRates_Warehouses_DestinationWarehouseId] FOREIGN KEY ([DestinationWarehouseId]) REFERENCES [ops].[Warehouses] ([Id]) ON DELETE NO ACTION
    );
END;

IF NOT EXISTS (
    SELECT * FROM [ops].[__EFMigrationsHistory]
    WHERE [MigrationId] = N'20261021092342_Dispatches'
)
BEGIN
    CREATE INDEX [IX_Bundles_DispatchId] ON [ops].[Bundles] ([DispatchId]);
END;

IF NOT EXISTS (
    SELECT * FROM [ops].[__EFMigrationsHistory]
    WHERE [MigrationId] = N'20261021092342_Dispatches'
)
BEGIN
    EXEC(N'CREATE INDEX [IX_Bundles_TenantId_DispatchId] ON [ops].[Bundles] ([TenantId], [DispatchId]) WHERE [DispatchId] IS NOT NULL');
END;

IF NOT EXISTS (
    SELECT * FROM [ops].[__EFMigrationsHistory]
    WHERE [MigrationId] = N'20261021092342_Dispatches'
)
BEGIN
    CREATE INDEX [IX_CarrierRates_CarrierId] ON [ops].[CarrierRates] ([CarrierId]);
END;

IF NOT EXISTS (
    SELECT * FROM [ops].[__EFMigrationsHistory]
    WHERE [MigrationId] = N'20261021092342_Dispatches'
)
BEGIN
    CREATE INDEX [IX_CarrierRates_DestinationWarehouseId] ON [ops].[CarrierRates] ([DestinationWarehouseId]);
END;

IF NOT EXISTS (
    SELECT * FROM [ops].[__EFMigrationsHistory]
    WHERE [MigrationId] = N'20261021092342_Dispatches'
)
BEGIN
    CREATE INDEX [IX_CarrierRates_TenantId] ON [ops].[CarrierRates] ([TenantId]);
END;

IF NOT EXISTS (
    SELECT * FROM [ops].[__EFMigrationsHistory]
    WHERE [MigrationId] = N'20261021092342_Dispatches'
)
BEGIN
    CREATE INDEX [IX_CarrierRates_TenantId_CarrierId_CountryCode_StartsOn] ON [ops].[CarrierRates] ([TenantId], [CarrierId], [CountryCode], [StartsOn]);
END;

IF NOT EXISTS (
    SELECT * FROM [ops].[__EFMigrationsHistory]
    WHERE [MigrationId] = N'20261021092342_Dispatches'
)
BEGIN
    CREATE INDEX [IX_Carriers_TenantId] ON [ops].[Carriers] ([TenantId]);
END;

IF NOT EXISTS (
    SELECT * FROM [ops].[__EFMigrationsHistory]
    WHERE [MigrationId] = N'20261021092342_Dispatches'
)
BEGIN
    CREATE UNIQUE INDEX [IX_Carriers_TenantId_Name] ON [ops].[Carriers] ([TenantId], [Name]);
END;

IF NOT EXISTS (
    SELECT * FROM [ops].[__EFMigrationsHistory]
    WHERE [MigrationId] = N'20261021092342_Dispatches'
)
BEGIN
    CREATE INDEX [IX_Dispatches_DestinationWarehouseId] ON [ops].[Dispatches] ([DestinationWarehouseId]);
END;

IF NOT EXISTS (
    SELECT * FROM [ops].[__EFMigrationsHistory]
    WHERE [MigrationId] = N'20261021092342_Dispatches'
)
BEGIN
    CREATE INDEX [IX_Dispatches_TenantId] ON [ops].[Dispatches] ([TenantId]);
END;

IF NOT EXISTS (
    SELECT * FROM [ops].[__EFMigrationsHistory]
    WHERE [MigrationId] = N'20261021092342_Dispatches'
)
BEGIN
    CREATE UNIQUE INDEX [IX_Dispatches_TenantId_Number] ON [ops].[Dispatches] ([TenantId], [Number]);
END;

IF NOT EXISTS (
    SELECT * FROM [ops].[__EFMigrationsHistory]
    WHERE [MigrationId] = N'20261021092342_Dispatches'
)
BEGIN
    EXEC(N'CREATE UNIQUE INDEX [IX_Dispatches_TenantId_RequestKey] ON [ops].[Dispatches] ([TenantId], [RequestKey]) WHERE [RequestKey] IS NOT NULL');
END;

IF NOT EXISTS (
    SELECT * FROM [ops].[__EFMigrationsHistory]
    WHERE [MigrationId] = N'20261021092342_Dispatches'
)
BEGIN
    CREATE INDEX [IX_Dispatches_TenantId_WarehouseId_Status] ON [ops].[Dispatches] ([TenantId], [WarehouseId], [Status]);
END;

IF NOT EXISTS (
    SELECT * FROM [ops].[__EFMigrationsHistory]
    WHERE [MigrationId] = N'20261021092342_Dispatches'
)
BEGIN
    CREATE INDEX [IX_Dispatches_WarehouseId] ON [ops].[Dispatches] ([WarehouseId]);
END;

IF NOT EXISTS (
    SELECT * FROM [ops].[__EFMigrationsHistory]
    WHERE [MigrationId] = N'20261021092342_Dispatches'
)
BEGIN
    ALTER TABLE [ops].[Bundles] ADD CONSTRAINT [FK_Bundles_Dispatches_DispatchId] FOREIGN KEY ([DispatchId]) REFERENCES [ops].[Dispatches] ([Id]) ON DELETE NO ACTION;
END;

IF NOT EXISTS (
    SELECT * FROM [ops].[__EFMigrationsHistory]
    WHERE [MigrationId] = N'20261021092342_Dispatches'
)
BEGIN
    EXEC(N'UPDATE [ops].[TenantSettings] SET [DispatchPrefix] = CASE WHEN N''DSPT'' IN ([ShipmentPrefix], [ReceivingPrefix], [InvoicePrefix], [PaymentPrefix], [CustomerPrefix], [ParcelPrefix], [SupplyOrderPrefix], [CreditNotePrefix], [BundlePrefix], [BoxPrefix]) THEN N''DPCH'' ELSE N''DSPT'' END WHERE N''DSP'' IN ([ShipmentPrefix], [ReceivingPrefix], [InvoicePrefix], [PaymentPrefix], [CustomerPrefix], [ParcelPrefix], [SupplyOrderPrefix], [CreditNotePrefix], [BundlePrefix], [BoxPrefix])');
END;

IF NOT EXISTS (
    SELECT * FROM [ops].[__EFMigrationsHistory]
    WHERE [MigrationId] = N'20261021092342_Dispatches'
)
BEGIN
    INSERT INTO [ops].[__EFMigrationsHistory] ([MigrationId], [ProductVersion])
    VALUES (N'20261021092342_Dispatches', N'10.0.15');
END;

COMMIT;
GO

BEGIN TRANSACTION;
IF NOT EXISTS (
    SELECT * FROM [ops].[__EFMigrationsHistory]
    WHERE [MigrationId] = N'20261021100205_DispatchPapers'
)
BEGIN
    ALTER TABLE [ops].[Dispatches] ADD [ChargesCollect] bit NOT NULL DEFAULT CAST(0 AS bit);
END;

IF NOT EXISTS (
    SELECT * FROM [ops].[__EFMigrationsHistory]
    WHERE [MigrationId] = N'20261021100205_DispatchPapers'
)
BEGIN
    ALTER TABLE [ops].[Dispatches] ADD [CostComputed] decimal(14,2) NULL;
END;

IF NOT EXISTS (
    SELECT * FROM [ops].[__EFMigrationsHistory]
    WHERE [MigrationId] = N'20261021100205_DispatchPapers'
)
BEGIN
    ALTER TABLE [ops].[Dispatches] ADD [CostCurrencyCode] varchar(3) NULL;
END;

IF NOT EXISTS (
    SELECT * FROM [ops].[__EFMigrationsHistory]
    WHERE [MigrationId] = N'20261021100205_DispatchPapers'
)
BEGIN
    ALTER TABLE [ops].[Dispatches] ADD [CostNote] nvarchar(300) NULL;
END;

IF NOT EXISTS (
    SELECT * FROM [ops].[__EFMigrationsHistory]
    WHERE [MigrationId] = N'20261021100205_DispatchPapers'
)
BEGIN
    ALTER TABLE [ops].[Dispatches] ADD [CostTotal] decimal(14,2) NULL;
END;

IF NOT EXISTS (
    SELECT * FROM [ops].[__EFMigrationsHistory]
    WHERE [MigrationId] = N'20261021100205_DispatchPapers'
)
BEGIN
    ALTER TABLE [ops].[Dispatches] ADD [Documents] int NOT NULL DEFAULT 0;
END;

IF NOT EXISTS (
    SELECT * FROM [ops].[__EFMigrationsHistory]
    WHERE [MigrationId] = N'20261021100205_DispatchPapers'
)
BEGIN
    ALTER TABLE [ops].[Dispatches] ADD [ExportReference] nvarchar(40) NULL;
END;

IF NOT EXISTS (
    SELECT * FROM [ops].[__EFMigrationsHistory]
    WHERE [MigrationId] = N'20261021100205_DispatchPapers'
)
BEGIN
    ALTER TABLE [ops].[Dispatches] ADD [HandlingInstructions] nvarchar(500) NULL;
END;

IF NOT EXISTS (
    SELECT * FROM [ops].[__EFMigrationsHistory]
    WHERE [MigrationId] = N'20261021100205_DispatchPapers'
)
BEGIN
    CREATE TABLE [ops].[DispatchShipments] (
        [Id] uniqueidentifier NOT NULL,
        [DispatchId] uniqueidentifier NOT NULL,
        [ShipmentId] uniqueidentifier NOT NULL,
        [HouseNumber] varchar(48) NOT NULL,
        [Pieces] int NOT NULL,
        [WeightKg] decimal(12,3) NOT NULL,
        [ChargeableKg] decimal(12,3) NOT NULL,
        [DeclaredValue] decimal(14,2) NOT NULL,
        [CurrencyCode] varchar(3) NOT NULL,
        [CostShare] decimal(14,2) NULL,
        [CreatedUtc] datetimeoffset NOT NULL,
        [LastModifiedUtc] datetimeoffset NULL,
        [TenantId] uniqueidentifier NOT NULL,
        CONSTRAINT [PK_DispatchShipments] PRIMARY KEY ([Id]),
        CONSTRAINT [FK_DispatchShipments_Dispatches_DispatchId] FOREIGN KEY ([DispatchId]) REFERENCES [ops].[Dispatches] ([Id]) ON DELETE NO ACTION,
        CONSTRAINT [FK_DispatchShipments_Shipments_ShipmentId] FOREIGN KEY ([ShipmentId]) REFERENCES [ops].[Shipments] ([Id]) ON DELETE NO ACTION
    );
END;

IF NOT EXISTS (
    SELECT * FROM [ops].[__EFMigrationsHistory]
    WHERE [MigrationId] = N'20261021100205_DispatchPapers'
)
BEGIN
    CREATE INDEX [IX_DispatchShipments_DispatchId] ON [ops].[DispatchShipments] ([DispatchId]);
END;

IF NOT EXISTS (
    SELECT * FROM [ops].[__EFMigrationsHistory]
    WHERE [MigrationId] = N'20261021100205_DispatchPapers'
)
BEGIN
    CREATE INDEX [IX_DispatchShipments_ShipmentId] ON [ops].[DispatchShipments] ([ShipmentId]);
END;

IF NOT EXISTS (
    SELECT * FROM [ops].[__EFMigrationsHistory]
    WHERE [MigrationId] = N'20261021100205_DispatchPapers'
)
BEGIN
    CREATE INDEX [IX_DispatchShipments_TenantId] ON [ops].[DispatchShipments] ([TenantId]);
END;

IF NOT EXISTS (
    SELECT * FROM [ops].[__EFMigrationsHistory]
    WHERE [MigrationId] = N'20261021100205_DispatchPapers'
)
BEGIN
    CREATE UNIQUE INDEX [IX_DispatchShipments_TenantId_DispatchId_ShipmentId] ON [ops].[DispatchShipments] ([TenantId], [DispatchId], [ShipmentId]);
END;

IF NOT EXISTS (
    SELECT * FROM [ops].[__EFMigrationsHistory]
    WHERE [MigrationId] = N'20261021100205_DispatchPapers'
)
BEGIN
    CREATE UNIQUE INDEX [IX_DispatchShipments_TenantId_HouseNumber] ON [ops].[DispatchShipments] ([TenantId], [HouseNumber]);
END;

IF NOT EXISTS (
    SELECT * FROM [ops].[__EFMigrationsHistory]
    WHERE [MigrationId] = N'20261021100205_DispatchPapers'
)
BEGIN
    CREATE INDEX [IX_DispatchShipments_TenantId_ShipmentId] ON [ops].[DispatchShipments] ([TenantId], [ShipmentId]);
END;

IF NOT EXISTS (
    SELECT * FROM [ops].[__EFMigrationsHistory]
    WHERE [MigrationId] = N'20261021100205_DispatchPapers'
)
BEGIN
    INSERT INTO [ops].[__EFMigrationsHistory] ([MigrationId], [ProductVersion])
    VALUES (N'20261021100205_DispatchPapers', N'10.0.15');
END;

COMMIT;
GO

BEGIN TRANSACTION;
IF NOT EXISTS (
    SELECT * FROM [ops].[__EFMigrationsHistory]
    WHERE [MigrationId] = N'20261021110141_OperationalEvents'
)
BEGIN
    ALTER TABLE [ops].[TrackingEvents] ADD [CausedByEventId] uniqueidentifier NULL;
END;

IF NOT EXISTS (
    SELECT * FROM [ops].[__EFMigrationsHistory]
    WHERE [MigrationId] = N'20261021110141_OperationalEvents'
)
BEGIN
    ALTER TABLE [ops].[TenantSettings] ADD [DisabledEventCauses] varchar(400) NULL;
END;

IF NOT EXISTS (
    SELECT * FROM [ops].[__EFMigrationsHistory]
    WHERE [MigrationId] = N'20261021110141_OperationalEvents'
)
BEGIN
    ALTER TABLE [ops].[TenantSettings] ADD [EventEmails] bit NOT NULL DEFAULT CAST(1 AS bit);
END;

IF NOT EXISTS (
    SELECT * FROM [ops].[__EFMigrationsHistory]
    WHERE [MigrationId] = N'20261021110141_OperationalEvents'
)
BEGIN
    CREATE TABLE [ops].[EventReasons] (
        [Id] uniqueidentifier NOT NULL,
        [Kind] int NOT NULL,
        [Code] varchar(16) NOT NULL,
        [TextEn] nvarchar(80) NOT NULL,
        [TextFr] nvarchar(80) NULL,
        [TextEs] nvarchar(80) NULL,
        [IsActive] bit NOT NULL,
        [CreatedUtc] datetimeoffset NOT NULL,
        [LastModifiedUtc] datetimeoffset NULL,
        [TenantId] uniqueidentifier NOT NULL,
        CONSTRAINT [PK_EventReasons] PRIMARY KEY ([Id])
    );
END;

IF NOT EXISTS (
    SELECT * FROM [ops].[__EFMigrationsHistory]
    WHERE [MigrationId] = N'20261021110141_OperationalEvents'
)
BEGIN
    EXEC(N'CREATE INDEX [IX_TrackingEvents_TenantId_CausedByEventId] ON [ops].[TrackingEvents] ([TenantId], [CausedByEventId]) WHERE [CausedByEventId] IS NOT NULL');
END;

IF NOT EXISTS (
    SELECT * FROM [ops].[__EFMigrationsHistory]
    WHERE [MigrationId] = N'20261021110141_OperationalEvents'
)
BEGIN
    CREATE INDEX [IX_EventReasons_TenantId] ON [ops].[EventReasons] ([TenantId]);
END;

IF NOT EXISTS (
    SELECT * FROM [ops].[__EFMigrationsHistory]
    WHERE [MigrationId] = N'20261021110141_OperationalEvents'
)
BEGIN
    CREATE UNIQUE INDEX [IX_EventReasons_TenantId_Code] ON [ops].[EventReasons] ([TenantId], [Code]);
END;

IF NOT EXISTS (
    SELECT * FROM [ops].[__EFMigrationsHistory]
    WHERE [MigrationId] = N'20261021110141_OperationalEvents'
)
BEGIN
    INSERT INTO [ops].[__EFMigrationsHistory] ([MigrationId], [ProductVersion])
    VALUES (N'20261021110141_OperationalEvents', N'10.0.15');
END;

COMMIT;
GO

BEGIN TRANSACTION;
IF NOT EXISTS (
    SELECT * FROM [ops].[__EFMigrationsHistory]
    WHERE [MigrationId] = N'20261021151459_DestinationReceiving'
)
BEGIN
    ALTER TABLE [ops].[Warehouses] ADD [ClearsCustoms] bit NOT NULL DEFAULT CAST(0 AS bit);
END;

IF NOT EXISTS (
    SELECT * FROM [ops].[__EFMigrationsHistory]
    WHERE [MigrationId] = N'20261021151459_DestinationReceiving'
)
BEGIN
    ALTER TABLE [ops].[TenantSettings] ADD [PickupEmails] bit NOT NULL DEFAULT CAST(1 AS bit);
END;

IF NOT EXISTS (
    SELECT * FROM [ops].[__EFMigrationsHistory]
    WHERE [MigrationId] = N'20261021151459_DestinationReceiving'
)
BEGIN
    ALTER TABLE [ops].[Shipments] ADD [PickupNotifiedUtc] datetimeoffset NULL;
END;

IF NOT EXISTS (
    SELECT * FROM [ops].[__EFMigrationsHistory]
    WHERE [MigrationId] = N'20261021151459_DestinationReceiving'
)
BEGIN
    ALTER TABLE [ops].[Dispatches] ADD [Onward] bit NOT NULL DEFAULT CAST(0 AS bit);
END;

IF NOT EXISTS (
    SELECT * FROM [ops].[__EFMigrationsHistory]
    WHERE [MigrationId] = N'20261021151459_DestinationReceiving'
)
BEGIN
    ALTER TABLE [ops].[Dispatches] ADD [ReceivedUtc] datetimeoffset NULL;
END;

IF NOT EXISTS (
    SELECT * FROM [ops].[__EFMigrationsHistory]
    WHERE [MigrationId] = N'20261021151459_DestinationReceiving'
)
BEGIN
    ALTER TABLE [ops].[Dispatches] ADD [ReceivingWarehouseId] uniqueidentifier NULL;
END;

IF NOT EXISTS (
    SELECT * FROM [ops].[__EFMigrationsHistory]
    WHERE [MigrationId] = N'20261021151459_DestinationReceiving'
)
BEGIN
    ALTER TABLE [ops].[Bundles] ADD [ArrivedUtc] datetimeoffset NULL;
END;

IF NOT EXISTS (
    SELECT * FROM [ops].[__EFMigrationsHistory]
    WHERE [MigrationId] = N'20261021151459_DestinationReceiving'
)
BEGIN
    ALTER TABLE [ops].[Bundles] ADD [CurrentWarehouseId] uniqueidentifier NULL;
END;

IF NOT EXISTS (
    SELECT * FROM [ops].[__EFMigrationsHistory]
    WHERE [MigrationId] = N'20261021151459_DestinationReceiving'
)
BEGIN
    ALTER TABLE [ops].[Bundles] ADD [OpenedUtc] datetimeoffset NULL;
END;

IF NOT EXISTS (
    SELECT * FROM [ops].[__EFMigrationsHistory]
    WHERE [MigrationId] = N'20261021151459_DestinationReceiving'
)
BEGIN
    CREATE TABLE [ops].[ArrivalDiscrepancies] (
        [Id] uniqueidentifier NOT NULL,
        [DispatchId] uniqueidentifier NULL,
        [WarehouseId] uniqueidentifier NOT NULL,
        [Kind] int NOT NULL,
        [BundleId] uniqueidentifier NULL,
        [ParcelId] uniqueidentifier NULL,
        [Code] varchar(64) NOT NULL,
        [Status] int NOT NULL,
        [Note] nvarchar(500) NULL,
        [ResolvedByUserId] uniqueidentifier NULL,
        [ResolvedUtc] datetimeoffset NULL,
        [RowVersion] rowversion NULL,
        [CreatedUtc] datetimeoffset NOT NULL,
        [LastModifiedUtc] datetimeoffset NULL,
        [TenantId] uniqueidentifier NOT NULL,
        CONSTRAINT [PK_ArrivalDiscrepancies] PRIMARY KEY ([Id]),
        CONSTRAINT [FK_ArrivalDiscrepancies_Dispatches_DispatchId] FOREIGN KEY ([DispatchId]) REFERENCES [ops].[Dispatches] ([Id]) ON DELETE NO ACTION,
        CONSTRAINT [FK_ArrivalDiscrepancies_Warehouses_WarehouseId] FOREIGN KEY ([WarehouseId]) REFERENCES [ops].[Warehouses] ([Id]) ON DELETE NO ACTION
    );
END;

IF NOT EXISTS (
    SELECT * FROM [ops].[__EFMigrationsHistory]
    WHERE [MigrationId] = N'20261021151459_DestinationReceiving'
)
BEGIN
    CREATE TABLE [ops].[DispatchBundles] (
        [Id] uniqueidentifier NOT NULL,
        [DispatchId] uniqueidentifier NOT NULL,
        [BundleId] uniqueidentifier NOT NULL,
        [ArrivedUtc] datetimeoffset NULL,
        [MissingUtc] datetimeoffset NULL,
        [RowVersion] rowversion NULL,
        [CreatedUtc] datetimeoffset NOT NULL,
        [LastModifiedUtc] datetimeoffset NULL,
        [TenantId] uniqueidentifier NOT NULL,
        CONSTRAINT [PK_DispatchBundles] PRIMARY KEY ([Id]),
        CONSTRAINT [FK_DispatchBundles_Bundles_BundleId] FOREIGN KEY ([BundleId]) REFERENCES [ops].[Bundles] ([Id]) ON DELETE NO ACTION,
        CONSTRAINT [FK_DispatchBundles_Dispatches_DispatchId] FOREIGN KEY ([DispatchId]) REFERENCES [ops].[Dispatches] ([Id]) ON DELETE NO ACTION
    );
END;

IF NOT EXISTS (
    SELECT * FROM [ops].[__EFMigrationsHistory]
    WHERE [MigrationId] = N'20261021151459_DestinationReceiving'
)
BEGIN
    CREATE INDEX [IX_Dispatches_ReceivingWarehouseId] ON [ops].[Dispatches] ([ReceivingWarehouseId]);
END;

IF NOT EXISTS (
    SELECT * FROM [ops].[__EFMigrationsHistory]
    WHERE [MigrationId] = N'20261021151459_DestinationReceiving'
)
BEGIN
    CREATE INDEX [IX_Dispatches_TenantId_ReceivingWarehouseId_Status] ON [ops].[Dispatches] ([TenantId], [ReceivingWarehouseId], [Status]);
END;

IF NOT EXISTS (
    SELECT * FROM [ops].[__EFMigrationsHistory]
    WHERE [MigrationId] = N'20261021151459_DestinationReceiving'
)
BEGIN
    CREATE INDEX [IX_Bundles_CurrentWarehouseId] ON [ops].[Bundles] ([CurrentWarehouseId]);
END;

IF NOT EXISTS (
    SELECT * FROM [ops].[__EFMigrationsHistory]
    WHERE [MigrationId] = N'20261021151459_DestinationReceiving'
)
BEGIN
    EXEC(N'CREATE INDEX [IX_Bundles_TenantId_CurrentWarehouseId] ON [ops].[Bundles] ([TenantId], [CurrentWarehouseId]) WHERE [CurrentWarehouseId] IS NOT NULL');
END;

IF NOT EXISTS (
    SELECT * FROM [ops].[__EFMigrationsHistory]
    WHERE [MigrationId] = N'20261021151459_DestinationReceiving'
)
BEGIN
    CREATE INDEX [IX_ArrivalDiscrepancies_DispatchId] ON [ops].[ArrivalDiscrepancies] ([DispatchId]);
END;

IF NOT EXISTS (
    SELECT * FROM [ops].[__EFMigrationsHistory]
    WHERE [MigrationId] = N'20261021151459_DestinationReceiving'
)
BEGIN
    CREATE INDEX [IX_ArrivalDiscrepancies_TenantId] ON [ops].[ArrivalDiscrepancies] ([TenantId]);
END;

IF NOT EXISTS (
    SELECT * FROM [ops].[__EFMigrationsHistory]
    WHERE [MigrationId] = N'20261021151459_DestinationReceiving'
)
BEGIN
    CREATE INDEX [IX_ArrivalDiscrepancies_TenantId_DispatchId] ON [ops].[ArrivalDiscrepancies] ([TenantId], [DispatchId]);
END;

IF NOT EXISTS (
    SELECT * FROM [ops].[__EFMigrationsHistory]
    WHERE [MigrationId] = N'20261021151459_DestinationReceiving'
)
BEGIN
    EXEC(N'CREATE UNIQUE INDEX [IX_ArrivalDiscrepancies_TenantId_DispatchId_BundleId] ON [ops].[ArrivalDiscrepancies] ([TenantId], [DispatchId], [BundleId]) WHERE [Status] = 1 AND [BundleId] IS NOT NULL AND [ParcelId] IS NULL AND [DispatchId] IS NOT NULL');
END;

IF NOT EXISTS (
    SELECT * FROM [ops].[__EFMigrationsHistory]
    WHERE [MigrationId] = N'20261021151459_DestinationReceiving'
)
BEGIN
    EXEC(N'CREATE UNIQUE INDEX [IX_ArrivalDiscrepancies_TenantId_DispatchId_ParcelId] ON [ops].[ArrivalDiscrepancies] ([TenantId], [DispatchId], [ParcelId]) WHERE [Status] = 1 AND [ParcelId] IS NOT NULL AND [DispatchId] IS NOT NULL');
END;

IF NOT EXISTS (
    SELECT * FROM [ops].[__EFMigrationsHistory]
    WHERE [MigrationId] = N'20261021151459_DestinationReceiving'
)
BEGIN
    CREATE INDEX [IX_ArrivalDiscrepancies_TenantId_Status_WarehouseId] ON [ops].[ArrivalDiscrepancies] ([TenantId], [Status], [WarehouseId]);
END;

IF NOT EXISTS (
    SELECT * FROM [ops].[__EFMigrationsHistory]
    WHERE [MigrationId] = N'20261021151459_DestinationReceiving'
)
BEGIN
    CREATE INDEX [IX_ArrivalDiscrepancies_WarehouseId] ON [ops].[ArrivalDiscrepancies] ([WarehouseId]);
END;

IF NOT EXISTS (
    SELECT * FROM [ops].[__EFMigrationsHistory]
    WHERE [MigrationId] = N'20261021151459_DestinationReceiving'
)
BEGIN
    CREATE INDEX [IX_DispatchBundles_BundleId] ON [ops].[DispatchBundles] ([BundleId]);
END;

IF NOT EXISTS (
    SELECT * FROM [ops].[__EFMigrationsHistory]
    WHERE [MigrationId] = N'20261021151459_DestinationReceiving'
)
BEGIN
    CREATE INDEX [IX_DispatchBundles_DispatchId] ON [ops].[DispatchBundles] ([DispatchId]);
END;

IF NOT EXISTS (
    SELECT * FROM [ops].[__EFMigrationsHistory]
    WHERE [MigrationId] = N'20261021151459_DestinationReceiving'
)
BEGIN
    CREATE INDEX [IX_DispatchBundles_TenantId] ON [ops].[DispatchBundles] ([TenantId]);
END;

IF NOT EXISTS (
    SELECT * FROM [ops].[__EFMigrationsHistory]
    WHERE [MigrationId] = N'20261021151459_DestinationReceiving'
)
BEGIN
    CREATE INDEX [IX_DispatchBundles_TenantId_BundleId] ON [ops].[DispatchBundles] ([TenantId], [BundleId]);
END;

IF NOT EXISTS (
    SELECT * FROM [ops].[__EFMigrationsHistory]
    WHERE [MigrationId] = N'20261021151459_DestinationReceiving'
)
BEGIN
    CREATE UNIQUE INDEX [IX_DispatchBundles_TenantId_DispatchId_BundleId] ON [ops].[DispatchBundles] ([TenantId], [DispatchId], [BundleId]);
END;

IF NOT EXISTS (
    SELECT * FROM [ops].[__EFMigrationsHistory]
    WHERE [MigrationId] = N'20261021151459_DestinationReceiving'
)
BEGIN
    ALTER TABLE [ops].[Bundles] ADD CONSTRAINT [FK_Bundles_Warehouses_CurrentWarehouseId] FOREIGN KEY ([CurrentWarehouseId]) REFERENCES [ops].[Warehouses] ([Id]) ON DELETE NO ACTION;
END;

IF NOT EXISTS (
    SELECT * FROM [ops].[__EFMigrationsHistory]
    WHERE [MigrationId] = N'20261021151459_DestinationReceiving'
)
BEGIN
    ALTER TABLE [ops].[Dispatches] ADD CONSTRAINT [FK_Dispatches_Warehouses_ReceivingWarehouseId] FOREIGN KEY ([ReceivingWarehouseId]) REFERENCES [ops].[Warehouses] ([Id]) ON DELETE NO ACTION;
END;

IF NOT EXISTS (
    SELECT * FROM [ops].[__EFMigrationsHistory]
    WHERE [MigrationId] = N'20261021151459_DestinationReceiving'
)
BEGIN
    EXEC(N'INSERT INTO [ops].[DispatchBundles] ([Id], [TenantId], [DispatchId], [BundleId], [CreatedUtc]) SELECT NEWID(), [b].[TenantId], [b].[DispatchId], [b].[Id], SYSDATETIMEOFFSET() FROM [ops].[Bundles] AS [b] WHERE [b].[DispatchId] IS NOT NULL AND NOT EXISTS (SELECT 1 FROM [ops].[DispatchBundles] AS [l] WHERE [l].[DispatchId] = [b].[DispatchId] AND [l].[BundleId] = [b].[Id]);');
END;

IF NOT EXISTS (
    SELECT * FROM [ops].[__EFMigrationsHistory]
    WHERE [MigrationId] = N'20261021151459_DestinationReceiving'
)
BEGIN
    EXEC(N'UPDATE [d] SET [ReceivingWarehouseId] = CASE WHEN [w].[HubWarehouseId] IS NOT NULL AND [w].[HubWarehouseId] <> [d].[DestinationWarehouseId] AND [w].[HubWarehouseId] <> [d].[WarehouseId] AND [o].[Address_CountryCode] <> [w].[Address_CountryCode] THEN [w].[HubWarehouseId] ELSE [d].[DestinationWarehouseId] END, [Onward] = CASE WHEN [w].[HubWarehouseId] = [d].[WarehouseId] OR [o].[Address_CountryCode] = [w].[Address_CountryCode] THEN CAST(1 AS bit) ELSE [d].[Onward] END FROM [ops].[Dispatches] AS [d] INNER JOIN [ops].[Warehouses] AS [w] ON [w].[Id] = [d].[DestinationWarehouseId] INNER JOIN [ops].[Warehouses] AS [o] ON [o].[Id] = [d].[WarehouseId] WHERE [d].[ReceivingWarehouseId] IS NULL;');
END;

IF NOT EXISTS (
    SELECT * FROM [ops].[__EFMigrationsHistory]
    WHERE [MigrationId] = N'20261021151459_DestinationReceiving'
)
BEGIN
    EXEC(N'UPDATE [ops].[Dispatches] SET [ReceivedUtc] = COALESCE([ArrivedUtc], SYSDATETIMEOFFSET()) WHERE [Status] = 4 AND [ReceivedUtc] IS NULL;');
END;

IF NOT EXISTS (
    SELECT * FROM [ops].[__EFMigrationsHistory]
    WHERE [MigrationId] = N'20261021151459_DestinationReceiving'
)
BEGIN
    INSERT INTO [ops].[__EFMigrationsHistory] ([MigrationId], [ProductVersion])
    VALUES (N'20261021151459_DestinationReceiving', N'10.0.15');
END;

COMMIT;
GO

BEGIN TRANSACTION;
IF NOT EXISTS (
    SELECT * FROM [ops].[__EFMigrationsHistory]
    WHERE [MigrationId] = N'20261021171827_PickupCounter'
)
BEGIN
    ALTER TABLE [ops].[TenantSettings] ADD [DestinationCharges] bit NOT NULL DEFAULT CAST(0 AS bit);
END;

IF NOT EXISTS (
    SELECT * FROM [ops].[__EFMigrationsHistory]
    WHERE [MigrationId] = N'20261021171827_PickupCounter'
)
BEGIN
    ALTER TABLE [ops].[TenantSettings] ADD [DestinationStorage] bit NOT NULL DEFAULT CAST(0 AS bit);
END;

IF NOT EXISTS (
    SELECT * FROM [ops].[__EFMigrationsHistory]
    WHERE [MigrationId] = N'20261021171827_PickupCounter'
)
BEGIN
    ALTER TABLE [ops].[TenantSettings] ADD [DestinationStorageFeePerDay] decimal(12,2) NULL;
END;

IF NOT EXISTS (
    SELECT * FROM [ops].[__EFMigrationsHistory]
    WHERE [MigrationId] = N'20261021171827_PickupCounter'
)
BEGIN
    ALTER TABLE [ops].[TenantSettings] ADD [DestinationStorageFreeDays] int NOT NULL DEFAULT 7;
END;

IF NOT EXISTS (
    SELECT * FROM [ops].[__EFMigrationsHistory]
    WHERE [MigrationId] = N'20261021171827_PickupCounter'
)
BEGIN
    ALTER TABLE [ops].[TenantSettings] ADD [PickupProofs] int NOT NULL DEFAULT 3;
END;

IF NOT EXISTS (
    SELECT * FROM [ops].[__EFMigrationsHistory]
    WHERE [MigrationId] = N'20261021171827_PickupCounter'
)
BEGIN
    ALTER TABLE [ops].[Shipments] ADD [CollectorName] nvarchar(100) NULL;
END;

IF NOT EXISTS (
    SELECT * FROM [ops].[__EFMigrationsHistory]
    WHERE [MigrationId] = N'20261021171827_PickupCounter'
)
BEGIN
    ALTER TABLE [ops].[Shipments] ADD [CollectorPhone] varchar(20) NULL;
END;

IF NOT EXISTS (
    SELECT * FROM [ops].[__EFMigrationsHistory]
    WHERE [MigrationId] = N'20261021171827_PickupCounter'
)
BEGIN
    ALTER TABLE [ops].[Shipments] ADD [DestinationBillKey] uniqueidentifier NULL;
END;

IF NOT EXISTS (
    SELECT * FROM [ops].[__EFMigrationsHistory]
    WHERE [MigrationId] = N'20261021171827_PickupCounter'
)
BEGIN
    ALTER TABLE [ops].[Shipments] ADD [PickedUpUtc] datetimeoffset NULL;
END;

IF NOT EXISTS (
    SELECT * FROM [ops].[__EFMigrationsHistory]
    WHERE [MigrationId] = N'20261021171827_PickupCounter'
)
BEGIN
    ALTER TABLE [ops].[Shipments] ADD [PickupCodeFailures] int NOT NULL DEFAULT 0;
END;

IF NOT EXISTS (
    SELECT * FROM [ops].[__EFMigrationsHistory]
    WHERE [MigrationId] = N'20261021171827_PickupCounter'
)
BEGIN
    ALTER TABLE [ops].[Shipments] ADD [PickupCodeProtected] varchar(1000) NULL;
END;

IF NOT EXISTS (
    SELECT * FROM [ops].[__EFMigrationsHistory]
    WHERE [MigrationId] = N'20261021171827_PickupCounter'
)
BEGIN
    ALTER TABLE [ops].[Shipments] ADD [PickupCodeUtc] datetimeoffset NULL;
END;

IF NOT EXISTS (
    SELECT * FROM [ops].[__EFMigrationsHistory]
    WHERE [MigrationId] = N'20261021171827_PickupCounter'
)
BEGIN
    ALTER TABLE [ops].[Shipments] ADD [PickupReadyUtc] datetimeoffset NULL;
END;

IF NOT EXISTS (
    SELECT * FROM [ops].[__EFMigrationsHistory]
    WHERE [MigrationId] = N'20261021171827_PickupCounter'
)
BEGIN
    ALTER TABLE [ops].[Shipments] ADD [PickupRemindersSent] int NOT NULL DEFAULT 0;
END;

IF NOT EXISTS (
    SELECT * FROM [ops].[__EFMigrationsHistory]
    WHERE [MigrationId] = N'20261021171827_PickupCounter'
)
BEGIN
    ALTER TABLE [ops].[Parcels] ADD [DestinationFeePerDay] decimal(12,2) NULL;
END;

IF NOT EXISTS (
    SELECT * FROM [ops].[__EFMigrationsHistory]
    WHERE [MigrationId] = N'20261021171827_PickupCounter'
)
BEGIN
    ALTER TABLE [ops].[Parcels] ADD [DestinationFreeDays] int NULL;
END;

IF NOT EXISTS (
    SELECT * FROM [ops].[__EFMigrationsHistory]
    WHERE [MigrationId] = N'20261021171827_PickupCounter'
)
BEGIN
    ALTER TABLE [ops].[Parcels] ADD [ReadyUtc] datetimeoffset NULL;
END;

IF NOT EXISTS (
    SELECT * FROM [ops].[__EFMigrationsHistory]
    WHERE [MigrationId] = N'20261021171827_PickupCounter'
)
BEGIN
    ALTER TABLE [ops].[Parcels] ADD [StorageBilledUtc] datetimeoffset NULL;
END;

IF NOT EXISTS (
    SELECT * FROM [ops].[__EFMigrationsHistory]
    WHERE [MigrationId] = N'20261021171827_PickupCounter'
)
BEGIN
    CREATE TABLE [ops].[PickupReleases] (
        [Id] uniqueidentifier NOT NULL,
        [ShipmentId] uniqueidentifier NOT NULL,
        [WarehouseId] uniqueidentifier NOT NULL,
        [Collector] int NOT NULL,
        [CollectorName] nvarchar(100) NOT NULL,
        [IdKind] int NULL,
        [IdLast] varchar(4) NULL,
        [SignatureKey] varchar(200) NULL,
        [PhotoKey] varchar(200) NULL,
        [CodeChecked] bit NOT NULL,
        [ParcelCount] int NOT NULL,
        [ReleasedByUserId] uniqueidentifier NOT NULL,
        [RequestKey] uniqueidentifier NULL,
        [CreatedUtc] datetimeoffset NOT NULL,
        [LastModifiedUtc] datetimeoffset NULL,
        [TenantId] uniqueidentifier NOT NULL,
        CONSTRAINT [PK_PickupReleases] PRIMARY KEY ([Id]),
        CONSTRAINT [FK_PickupReleases_Shipments_ShipmentId] FOREIGN KEY ([ShipmentId]) REFERENCES [ops].[Shipments] ([Id]) ON DELETE NO ACTION,
        CONSTRAINT [FK_PickupReleases_Warehouses_WarehouseId] FOREIGN KEY ([WarehouseId]) REFERENCES [ops].[Warehouses] ([Id]) ON DELETE NO ACTION
    );
END;

IF NOT EXISTS (
    SELECT * FROM [ops].[__EFMigrationsHistory]
    WHERE [MigrationId] = N'20261021171827_PickupCounter'
)
BEGIN
    EXEC(N'CREATE INDEX [IX_Shipments_TenantId_PickupRemindersSent_PickupReadyUtc] ON [ops].[Shipments] ([TenantId], [PickupRemindersSent], [PickupReadyUtc]) WHERE [PickupReadyUtc] IS NOT NULL AND [PickedUpUtc] IS NULL');
END;

IF NOT EXISTS (
    SELECT * FROM [ops].[__EFMigrationsHistory]
    WHERE [MigrationId] = N'20261021171827_PickupCounter'
)
BEGIN
    CREATE INDEX [IX_PickupReleases_ShipmentId] ON [ops].[PickupReleases] ([ShipmentId]);
END;

IF NOT EXISTS (
    SELECT * FROM [ops].[__EFMigrationsHistory]
    WHERE [MigrationId] = N'20261021171827_PickupCounter'
)
BEGIN
    CREATE INDEX [IX_PickupReleases_TenantId] ON [ops].[PickupReleases] ([TenantId]);
END;

IF NOT EXISTS (
    SELECT * FROM [ops].[__EFMigrationsHistory]
    WHERE [MigrationId] = N'20261021171827_PickupCounter'
)
BEGIN
    EXEC(N'CREATE UNIQUE INDEX [IX_PickupReleases_TenantId_RequestKey] ON [ops].[PickupReleases] ([TenantId], [RequestKey]) WHERE [RequestKey] IS NOT NULL');
END;

IF NOT EXISTS (
    SELECT * FROM [ops].[__EFMigrationsHistory]
    WHERE [MigrationId] = N'20261021171827_PickupCounter'
)
BEGIN
    CREATE INDEX [IX_PickupReleases_TenantId_ShipmentId] ON [ops].[PickupReleases] ([TenantId], [ShipmentId]);
END;

IF NOT EXISTS (
    SELECT * FROM [ops].[__EFMigrationsHistory]
    WHERE [MigrationId] = N'20261021171827_PickupCounter'
)
BEGIN
    CREATE INDEX [IX_PickupReleases_WarehouseId] ON [ops].[PickupReleases] ([WarehouseId]);
END;

IF NOT EXISTS (
    SELECT * FROM [ops].[__EFMigrationsHistory]
    WHERE [MigrationId] = N'20261021171827_PickupCounter'
)
BEGIN
    INSERT INTO [ops].[__EFMigrationsHistory] ([MigrationId], [ProductVersion])
    VALUES (N'20261021171827_PickupCounter', N'10.0.15');
END;

COMMIT;
GO

BEGIN TRANSACTION;
IF NOT EXISTS (
    SELECT * FROM [ops].[__EFMigrationsHistory]
    WHERE [MigrationId] = N'20261021185956_HomeDelivery'
)
BEGIN
    ALTER TABLE [ops].[TenantSettings] ADD [AfterFailedDelivery] int NOT NULL DEFAULT 1;
END;

IF NOT EXISTS (
    SELECT * FROM [ops].[__EFMigrationsHistory]
    WHERE [MigrationId] = N'20261021185956_HomeDelivery'
)
BEGIN
    ALTER TABLE [ops].[TenantSettings] ADD [CashOnDelivery] bit NOT NULL DEFAULT CAST(0 AS bit);
END;

IF NOT EXISTS (
    SELECT * FROM [ops].[__EFMigrationsHistory]
    WHERE [MigrationId] = N'20261021185956_HomeDelivery'
)
BEGIN
    ALTER TABLE [ops].[TenantSettings] ADD [DeliveryEmails] bit NOT NULL DEFAULT CAST(1 AS bit);
END;

IF NOT EXISTS (
    SELECT * FROM [ops].[__EFMigrationsHistory]
    WHERE [MigrationId] = N'20261021185956_HomeDelivery'
)
BEGIN
    ALTER TABLE [ops].[TenantSettings] ADD [DeliveryProofs] int NOT NULL DEFAULT 1;
END;

IF NOT EXISTS (
    SELECT * FROM [ops].[__EFMigrationsHistory]
    WHERE [MigrationId] = N'20261021185956_HomeDelivery'
)
BEGIN
    ALTER TABLE [ops].[TenantSettings] ADD [DeliveryRecording] int NOT NULL DEFAULT 1;
END;

IF NOT EXISTS (
    SELECT * FROM [ops].[__EFMigrationsHistory]
    WHERE [MigrationId] = N'20261021185956_HomeDelivery'
)
BEGIN
    ALTER TABLE [ops].[TenantSettings] ADD [DeliveryTries] int NOT NULL DEFAULT 3;
END;

IF NOT EXISTS (
    SELECT * FROM [ops].[__EFMigrationsHistory]
    WHERE [MigrationId] = N'20261021185956_HomeDelivery'
)
BEGIN
    ALTER TABLE [ops].[Shipments] ADD [DeliveredUtc] datetimeoffset NULL;
END;

IF NOT EXISTS (
    SELECT * FROM [ops].[__EFMigrationsHistory]
    WHERE [MigrationId] = N'20261021185956_HomeDelivery'
)
BEGIN
    ALTER TABLE [ops].[Parcels] ADD [DeliveryTries] int NOT NULL DEFAULT 0;
END;

IF NOT EXISTS (
    SELECT * FROM [ops].[__EFMigrationsHistory]
    WHERE [MigrationId] = N'20261021185956_HomeDelivery'
)
BEGIN
    ALTER TABLE [ops].[Parcels] ADD [RouteId] uniqueidentifier NULL;
END;

IF NOT EXISTS (
    SELECT * FROM [ops].[__EFMigrationsHistory]
    WHERE [MigrationId] = N'20261021185956_HomeDelivery'
)
BEGIN
    CREATE TABLE [ops].[DeliveryRoutes] (
        [Id] uniqueidentifier NOT NULL,
        [Number] varchar(40) NOT NULL,
        [WarehouseId] uniqueidentifier NOT NULL,
        [ServiceDate] date NOT NULL,
        [DriverUserId] uniqueidentifier NULL,
        [DriverName] nvarchar(100) NOT NULL,
        [Status] int NOT NULL,
        [StopCount] int NOT NULL,
        [CashCollected] decimal(14,2) NOT NULL,
        [CashHandedIn] decimal(14,2) NULL,
        [SettleNote] nvarchar(300) NULL,
        [CancelReason] nvarchar(300) NULL,
        [CreatedByUserId] uniqueidentifier NOT NULL,
        [RequestKey] uniqueidentifier NULL,
        [StartedUtc] datetimeoffset NULL,
        [ReturnedUtc] datetimeoffset NULL,
        [SettledUtc] datetimeoffset NULL,
        [SettledByUserId] uniqueidentifier NULL,
        [RowVersion] rowversion NULL,
        [CreatedUtc] datetimeoffset NOT NULL,
        [LastModifiedUtc] datetimeoffset NULL,
        [TenantId] uniqueidentifier NOT NULL,
        CONSTRAINT [PK_DeliveryRoutes] PRIMARY KEY ([Id]),
        CONSTRAINT [FK_DeliveryRoutes_Warehouses_WarehouseId] FOREIGN KEY ([WarehouseId]) REFERENCES [ops].[Warehouses] ([Id]) ON DELETE NO ACTION
    );
END;

IF NOT EXISTS (
    SELECT * FROM [ops].[__EFMigrationsHistory]
    WHERE [MigrationId] = N'20261021185956_HomeDelivery'
)
BEGIN
    CREATE TABLE [ops].[DeliveryStops] (
        [Id] uniqueidentifier NOT NULL,
        [RouteId] uniqueidentifier NOT NULL,
        [ShipmentId] uniqueidentifier NOT NULL,
        [Sequence] int NOT NULL,
        [ParcelCount] int NOT NULL,
        [Status] int NOT NULL,
        [ReceiverName] nvarchar(100) NULL,
        [IdKind] int NULL,
        [IdLast] varchar(4) NULL,
        [SignatureKey] varchar(200) NULL,
        [PhotoKey] varchar(200) NULL,
        [CodeChecked] bit NOT NULL,
        [FromSheet] bit NOT NULL,
        [CashCollected] decimal(14,2) NOT NULL,
        [CollectedInvoices] varchar(400) NULL,
        [FailureReason] varchar(40) NULL,
        [Note] nvarchar(300) NULL,
        [DoneUtc] datetimeoffset NULL,
        [DoneByUserId] uniqueidentifier NULL,
        [RowVersion] rowversion NULL,
        [CreatedUtc] datetimeoffset NOT NULL,
        [LastModifiedUtc] datetimeoffset NULL,
        [TenantId] uniqueidentifier NOT NULL,
        CONSTRAINT [PK_DeliveryStops] PRIMARY KEY ([Id]),
        CONSTRAINT [FK_DeliveryStops_DeliveryRoutes_RouteId] FOREIGN KEY ([RouteId]) REFERENCES [ops].[DeliveryRoutes] ([Id]) ON DELETE NO ACTION,
        CONSTRAINT [FK_DeliveryStops_Shipments_ShipmentId] FOREIGN KEY ([ShipmentId]) REFERENCES [ops].[Shipments] ([Id]) ON DELETE NO ACTION
    );
END;

IF NOT EXISTS (
    SELECT * FROM [ops].[__EFMigrationsHistory]
    WHERE [MigrationId] = N'20261021185956_HomeDelivery'
)
BEGIN
    CREATE INDEX [IX_Parcels_RouteId] ON [ops].[Parcels] ([RouteId]);
END;

IF NOT EXISTS (
    SELECT * FROM [ops].[__EFMigrationsHistory]
    WHERE [MigrationId] = N'20261021185956_HomeDelivery'
)
BEGIN
    EXEC(N'CREATE INDEX [IX_Parcels_TenantId_RouteId] ON [ops].[Parcels] ([TenantId], [RouteId]) WHERE [RouteId] IS NOT NULL');
END;

IF NOT EXISTS (
    SELECT * FROM [ops].[__EFMigrationsHistory]
    WHERE [MigrationId] = N'20261021185956_HomeDelivery'
)
BEGIN
    CREATE INDEX [IX_DeliveryRoutes_TenantId] ON [ops].[DeliveryRoutes] ([TenantId]);
END;

IF NOT EXISTS (
    SELECT * FROM [ops].[__EFMigrationsHistory]
    WHERE [MigrationId] = N'20261021185956_HomeDelivery'
)
BEGIN
    EXEC(N'CREATE INDEX [IX_DeliveryRoutes_TenantId_DriverUserId_ServiceDate] ON [ops].[DeliveryRoutes] ([TenantId], [DriverUserId], [ServiceDate]) WHERE [DriverUserId] IS NOT NULL');
END;

IF NOT EXISTS (
    SELECT * FROM [ops].[__EFMigrationsHistory]
    WHERE [MigrationId] = N'20261021185956_HomeDelivery'
)
BEGIN
    CREATE UNIQUE INDEX [IX_DeliveryRoutes_TenantId_Number] ON [ops].[DeliveryRoutes] ([TenantId], [Number]);
END;

IF NOT EXISTS (
    SELECT * FROM [ops].[__EFMigrationsHistory]
    WHERE [MigrationId] = N'20261021185956_HomeDelivery'
)
BEGIN
    EXEC(N'CREATE UNIQUE INDEX [IX_DeliveryRoutes_TenantId_RequestKey] ON [ops].[DeliveryRoutes] ([TenantId], [RequestKey]) WHERE [RequestKey] IS NOT NULL');
END;

IF NOT EXISTS (
    SELECT * FROM [ops].[__EFMigrationsHistory]
    WHERE [MigrationId] = N'20261021185956_HomeDelivery'
)
BEGIN
    CREATE INDEX [IX_DeliveryRoutes_TenantId_WarehouseId_ServiceDate] ON [ops].[DeliveryRoutes] ([TenantId], [WarehouseId], [ServiceDate]);
END;

IF NOT EXISTS (
    SELECT * FROM [ops].[__EFMigrationsHistory]
    WHERE [MigrationId] = N'20261021185956_HomeDelivery'
)
BEGIN
    CREATE INDEX [IX_DeliveryRoutes_WarehouseId] ON [ops].[DeliveryRoutes] ([WarehouseId]);
END;

IF NOT EXISTS (
    SELECT * FROM [ops].[__EFMigrationsHistory]
    WHERE [MigrationId] = N'20261021185956_HomeDelivery'
)
BEGIN
    CREATE INDEX [IX_DeliveryStops_RouteId] ON [ops].[DeliveryStops] ([RouteId]);
END;

IF NOT EXISTS (
    SELECT * FROM [ops].[__EFMigrationsHistory]
    WHERE [MigrationId] = N'20261021185956_HomeDelivery'
)
BEGIN
    CREATE INDEX [IX_DeliveryStops_ShipmentId] ON [ops].[DeliveryStops] ([ShipmentId]);
END;

IF NOT EXISTS (
    SELECT * FROM [ops].[__EFMigrationsHistory]
    WHERE [MigrationId] = N'20261021185956_HomeDelivery'
)
BEGIN
    CREATE INDEX [IX_DeliveryStops_TenantId] ON [ops].[DeliveryStops] ([TenantId]);
END;

IF NOT EXISTS (
    SELECT * FROM [ops].[__EFMigrationsHistory]
    WHERE [MigrationId] = N'20261021185956_HomeDelivery'
)
BEGIN
    CREATE UNIQUE INDEX [IX_DeliveryStops_TenantId_RouteId_ShipmentId] ON [ops].[DeliveryStops] ([TenantId], [RouteId], [ShipmentId]);
END;

IF NOT EXISTS (
    SELECT * FROM [ops].[__EFMigrationsHistory]
    WHERE [MigrationId] = N'20261021185956_HomeDelivery'
)
BEGIN
    CREATE INDEX [IX_DeliveryStops_TenantId_ShipmentId] ON [ops].[DeliveryStops] ([TenantId], [ShipmentId]);
END;

IF NOT EXISTS (
    SELECT * FROM [ops].[__EFMigrationsHistory]
    WHERE [MigrationId] = N'20261021185956_HomeDelivery'
)
BEGIN
    ALTER TABLE [ops].[Parcels] ADD CONSTRAINT [FK_Parcels_DeliveryRoutes_RouteId] FOREIGN KEY ([RouteId]) REFERENCES [ops].[DeliveryRoutes] ([Id]) ON DELETE NO ACTION;
END;

IF NOT EXISTS (
    SELECT * FROM [ops].[__EFMigrationsHistory]
    WHERE [MigrationId] = N'20261021185956_HomeDelivery'
)
BEGIN
    INSERT INTO [ops].[__EFMigrationsHistory] ([MigrationId], [ProductVersion])
    VALUES (N'20261021185956_HomeDelivery', N'10.0.15');
END;

COMMIT;
GO

BEGIN TRANSACTION;
IF NOT EXISTS (
    SELECT * FROM [ops].[__EFMigrationsHistory]
    WHERE [MigrationId] = N'20261021193610_FreightCollect'
)
BEGIN
    ALTER TABLE [ops].[Invoices] ADD [PayAtDestination] bit NOT NULL DEFAULT CAST(0 AS bit);
END;

IF NOT EXISTS (
    SELECT * FROM [ops].[__EFMigrationsHistory]
    WHERE [MigrationId] = N'20261021193610_FreightCollect'
)
BEGIN
    EXEC(N'UPDATE [ops].[TenantSettings] SET [AllowCollect] = 0;');
END;

IF NOT EXISTS (
    SELECT * FROM [ops].[__EFMigrationsHistory]
    WHERE [MigrationId] = N'20261021193610_FreightCollect'
)
BEGIN
    INSERT INTO [ops].[__EFMigrationsHistory] ([MigrationId], [ProductVersion])
    VALUES (N'20261021193610_FreightCollect', N'10.0.15');
END;

COMMIT;
GO

BEGIN TRANSACTION;
IF NOT EXISTS (
    SELECT * FROM [ops].[__EFMigrationsHistory]
    WHERE [MigrationId] = N'20261021214248_BundleListsAndPricing'
)
BEGIN
    ALTER TABLE [ops].[TenantSettings] ADD [PublicPricing] bit NOT NULL DEFAULT CAST(0 AS bit);
END;

IF NOT EXISTS (
    SELECT * FROM [ops].[__EFMigrationsHistory]
    WHERE [MigrationId] = N'20261021214248_BundleListsAndPricing'
)
BEGIN
    ALTER TABLE [ops].[RateCards] ADD [Published] bit NOT NULL DEFAULT CAST(0 AS bit);
END;

IF NOT EXISTS (
    SELECT * FROM [ops].[__EFMigrationsHistory]
    WHERE [MigrationId] = N'20261021214248_BundleListsAndPricing'
)
BEGIN
    CREATE TABLE [ops].[BundleItems] (
        [Id] uniqueidentifier NOT NULL,
        [BundleId] uniqueidentifier NOT NULL,
        [ParcelId] uniqueidentifier NULL,
        [BoxId] uniqueidentifier NULL,
        [ShipmentId] uniqueidentifier NOT NULL,
        [AddedByUserId] uniqueidentifier NOT NULL,
        [ScannedUtc] datetimeoffset NULL,
        [ScannedByUserId] uniqueidentifier NULL,
        [RowVersion] rowversion NULL,
        [CreatedUtc] datetimeoffset NOT NULL,
        [LastModifiedUtc] datetimeoffset NULL,
        [TenantId] uniqueidentifier NOT NULL,
        CONSTRAINT [PK_BundleItems] PRIMARY KEY ([Id]),
        CONSTRAINT [FK_BundleItems_Bundles_BundleId] FOREIGN KEY ([BundleId]) REFERENCES [ops].[Bundles] ([Id]) ON DELETE NO ACTION,
        CONSTRAINT [FK_BundleItems_Parcels_ParcelId] FOREIGN KEY ([ParcelId]) REFERENCES [ops].[Parcels] ([Id]) ON DELETE NO ACTION,
        CONSTRAINT [FK_BundleItems_RepackBoxes_BoxId] FOREIGN KEY ([BoxId]) REFERENCES [ops].[RepackBoxes] ([Id]) ON DELETE NO ACTION,
        CONSTRAINT [FK_BundleItems_Shipments_ShipmentId] FOREIGN KEY ([ShipmentId]) REFERENCES [ops].[Shipments] ([Id]) ON DELETE NO ACTION
    );
END;

IF NOT EXISTS (
    SELECT * FROM [ops].[__EFMigrationsHistory]
    WHERE [MigrationId] = N'20261021214248_BundleListsAndPricing'
)
BEGIN
    CREATE INDEX [IX_Users_Email_AnyTenant] ON [ops].[Users] ([Email]);
END;

IF NOT EXISTS (
    SELECT * FROM [ops].[__EFMigrationsHistory]
    WHERE [MigrationId] = N'20261021214248_BundleListsAndPricing'
)
BEGIN
    CREATE INDEX [IX_Customers_Email_AnyTenant] ON [ops].[Customers] ([Email]);
END;

IF NOT EXISTS (
    SELECT * FROM [ops].[__EFMigrationsHistory]
    WHERE [MigrationId] = N'20261021214248_BundleListsAndPricing'
)
BEGIN
    CREATE INDEX [IX_BundleItems_BoxId] ON [ops].[BundleItems] ([BoxId]);
END;

IF NOT EXISTS (
    SELECT * FROM [ops].[__EFMigrationsHistory]
    WHERE [MigrationId] = N'20261021214248_BundleListsAndPricing'
)
BEGIN
    CREATE INDEX [IX_BundleItems_BundleId] ON [ops].[BundleItems] ([BundleId]);
END;

IF NOT EXISTS (
    SELECT * FROM [ops].[__EFMigrationsHistory]
    WHERE [MigrationId] = N'20261021214248_BundleListsAndPricing'
)
BEGIN
    CREATE INDEX [IX_BundleItems_ParcelId] ON [ops].[BundleItems] ([ParcelId]);
END;

IF NOT EXISTS (
    SELECT * FROM [ops].[__EFMigrationsHistory]
    WHERE [MigrationId] = N'20261021214248_BundleListsAndPricing'
)
BEGIN
    CREATE INDEX [IX_BundleItems_ShipmentId] ON [ops].[BundleItems] ([ShipmentId]);
END;

IF NOT EXISTS (
    SELECT * FROM [ops].[__EFMigrationsHistory]
    WHERE [MigrationId] = N'20261021214248_BundleListsAndPricing'
)
BEGIN
    CREATE INDEX [IX_BundleItems_TenantId] ON [ops].[BundleItems] ([TenantId]);
END;

IF NOT EXISTS (
    SELECT * FROM [ops].[__EFMigrationsHistory]
    WHERE [MigrationId] = N'20261021214248_BundleListsAndPricing'
)
BEGIN
    EXEC(N'CREATE UNIQUE INDEX [IX_BundleItems_TenantId_BoxId] ON [ops].[BundleItems] ([TenantId], [BoxId]) WHERE [BoxId] IS NOT NULL');
END;

IF NOT EXISTS (
    SELECT * FROM [ops].[__EFMigrationsHistory]
    WHERE [MigrationId] = N'20261021214248_BundleListsAndPricing'
)
BEGIN
    EXEC(N'CREATE UNIQUE INDEX [IX_BundleItems_TenantId_BundleId_BoxId] ON [ops].[BundleItems] ([TenantId], [BundleId], [BoxId]) WHERE [BoxId] IS NOT NULL');
END;

IF NOT EXISTS (
    SELECT * FROM [ops].[__EFMigrationsHistory]
    WHERE [MigrationId] = N'20261021214248_BundleListsAndPricing'
)
BEGIN
    EXEC(N'CREATE UNIQUE INDEX [IX_BundleItems_TenantId_BundleId_ParcelId] ON [ops].[BundleItems] ([TenantId], [BundleId], [ParcelId]) WHERE [ParcelId] IS NOT NULL');
END;

IF NOT EXISTS (
    SELECT * FROM [ops].[__EFMigrationsHistory]
    WHERE [MigrationId] = N'20261021214248_BundleListsAndPricing'
)
BEGIN
    EXEC(N'CREATE UNIQUE INDEX [IX_BundleItems_TenantId_ParcelId] ON [ops].[BundleItems] ([TenantId], [ParcelId]) WHERE [ParcelId] IS NOT NULL');
END;

IF NOT EXISTS (
    SELECT * FROM [ops].[__EFMigrationsHistory]
    WHERE [MigrationId] = N'20261021214248_BundleListsAndPricing'
)
BEGIN
    INSERT INTO [ops].[__EFMigrationsHistory] ([MigrationId], [ProductVersion])
    VALUES (N'20261021214248_BundleListsAndPricing', N'10.0.15');
END;

COMMIT;
GO

BEGIN TRANSACTION;
IF NOT EXISTS (
    SELECT * FROM [ops].[__EFMigrationsHistory]
    WHERE [MigrationId] = N'20261021220116_SignInPlaces'
)
BEGIN
    ALTER TABLE [ops].[UserSessions] ADD [Country] char(2) NULL;
END;

IF NOT EXISTS (
    SELECT * FROM [ops].[__EFMigrationsHistory]
    WHERE [MigrationId] = N'20261021220116_SignInPlaces'
)
BEGIN
    ALTER TABLE [ops].[UserSessions] ADD [CountryChanged] bit NOT NULL DEFAULT CAST(0 AS bit);
END;

IF NOT EXISTS (
    SELECT * FROM [ops].[__EFMigrationsHistory]
    WHERE [MigrationId] = N'20261021220116_SignInPlaces'
)
BEGIN
    ALTER TABLE [ops].[UserSessions] ADD [DeviceId] uniqueidentifier NULL;
END;

IF NOT EXISTS (
    SELECT * FROM [ops].[__EFMigrationsHistory]
    WHERE [MigrationId] = N'20261021220116_SignInPlaces'
)
BEGIN
    ALTER TABLE [ops].[UserSessions] ADD [DeviceName] nvarchar(80) NULL;
END;

IF NOT EXISTS (
    SELECT * FROM [ops].[__EFMigrationsHistory]
    WHERE [MigrationId] = N'20261021220116_SignInPlaces'
)
BEGIN
    ALTER TABLE [ops].[UserSessions] ADD [DeviceNumber] varchar(12) NULL;
END;

IF NOT EXISTS (
    SELECT * FROM [ops].[__EFMigrationsHistory]
    WHERE [MigrationId] = N'20261021220116_SignInPlaces'
)
BEGIN
    ALTER TABLE [ops].[SignInChallenges] ADD [Country] char(2) NULL;
END;

IF NOT EXISTS (
    SELECT * FROM [ops].[__EFMigrationsHistory]
    WHERE [MigrationId] = N'20261021220116_SignInPlaces'
)
BEGIN
    ALTER TABLE [ops].[SignInChallenges] ADD [CountryChanged] bit NOT NULL DEFAULT CAST(0 AS bit);
END;

IF NOT EXISTS (
    SELECT * FROM [ops].[__EFMigrationsHistory]
    WHERE [MigrationId] = N'20261021220116_SignInPlaces'
)
BEGIN
    ALTER TABLE [ops].[SignInChallenges] ADD [DeviceId] uniqueidentifier NULL;
END;

IF NOT EXISTS (
    SELECT * FROM [ops].[__EFMigrationsHistory]
    WHERE [MigrationId] = N'20261021220116_SignInPlaces'
)
BEGIN
    ALTER TABLE [ops].[SignInChallenges] ADD [DeviceName] nvarchar(80) NULL;
END;

IF NOT EXISTS (
    SELECT * FROM [ops].[__EFMigrationsHistory]
    WHERE [MigrationId] = N'20261021220116_SignInPlaces'
)
BEGIN
    ALTER TABLE [ops].[SignInChallenges] ADD [DeviceNumber] varchar(12) NULL;
END;

IF NOT EXISTS (
    SELECT * FROM [ops].[__EFMigrationsHistory]
    WHERE [MigrationId] = N'20261021220116_SignInPlaces'
)
BEGIN
    CREATE INDEX [IX_UserSessions_TenantId_CreatedUtc] ON [ops].[UserSessions] ([TenantId], [CreatedUtc]);
END;

IF NOT EXISTS (
    SELECT * FROM [ops].[__EFMigrationsHistory]
    WHERE [MigrationId] = N'20261021220116_SignInPlaces'
)
BEGIN
    INSERT INTO [ops].[__EFMigrationsHistory] ([MigrationId], [ProductVersion])
    VALUES (N'20261021220116_SignInPlaces', N'10.0.15');
END;

COMMIT;
GO

BEGIN TRANSACTION;
IF NOT EXISTS (
    SELECT * FROM [ops].[__EFMigrationsHistory]
    WHERE [MigrationId] = N'20261021235832_PartnerAgents'
)
BEGIN
    ALTER TABLE [ops].[Warehouses] ADD [PartnerHandlesMoney] bit NOT NULL DEFAULT CAST(0 AS bit);
END;

IF NOT EXISTS (
    SELECT * FROM [ops].[__EFMigrationsHistory]
    WHERE [MigrationId] = N'20261021235832_PartnerAgents'
)
BEGIN
    ALTER TABLE [ops].[Users] ADD [PartnerWarehouseId] uniqueidentifier NULL;
END;

IF NOT EXISTS (
    SELECT * FROM [ops].[__EFMigrationsHistory]
    WHERE [MigrationId] = N'20261021235832_PartnerAgents'
)
BEGIN
    CREATE INDEX [IX_Users_PartnerWarehouseId] ON [ops].[Users] ([PartnerWarehouseId]);
END;

IF NOT EXISTS (
    SELECT * FROM [ops].[__EFMigrationsHistory]
    WHERE [MigrationId] = N'20261021235832_PartnerAgents'
)
BEGIN
    ALTER TABLE [ops].[Users] ADD CONSTRAINT [FK_Users_Warehouses_PartnerWarehouseId] FOREIGN KEY ([PartnerWarehouseId]) REFERENCES [ops].[Warehouses] ([Id]) ON DELETE NO ACTION;
END;

IF NOT EXISTS (
    SELECT * FROM [ops].[__EFMigrationsHistory]
    WHERE [MigrationId] = N'20261021235832_PartnerAgents'
)
BEGIN
    INSERT INTO [ops].[__EFMigrationsHistory] ([MigrationId], [ProductVersion])
    VALUES (N'20261021235832_PartnerAgents', N'10.0.15');
END;

COMMIT;
GO

BEGIN TRANSACTION;
IF NOT EXISTS (
    SELECT * FROM [ops].[__EFMigrationsHistory]
    WHERE [MigrationId] = N'20261022031104_CustomersMailbox'
)
BEGIN
    ALTER TABLE [ops].[Warehouses] ADD [IsMailbox] bit NOT NULL DEFAULT CAST(0 AS bit);
END;

IF NOT EXISTS (
    SELECT * FROM [ops].[__EFMigrationsHistory]
    WHERE [MigrationId] = N'20261022031104_CustomersMailbox'
)
BEGIN
    EXEC(N'CREATE UNIQUE INDEX [IX_Warehouses_TenantId_Mailbox] ON [ops].[Warehouses] ([TenantId], [IsMailbox]) WHERE [IsMailbox] = 1');
END;

IF NOT EXISTS (
    SELECT * FROM [ops].[__EFMigrationsHistory]
    WHERE [MigrationId] = N'20261022031104_CustomersMailbox'
)
BEGIN

    EXEC(N'UPDATE w SET [IsMailbox] = 1
    FROM [ops].[Warehouses] w
    WHERE w.[Id] = (SELECT TOP (1) c.[Id] FROM [ops].[Warehouses] c
                    WHERE c.[TenantId] = w.[TenantId] AND c.[Status] = 0 AND c.[AcceptingDeliveries] = 1 AND (c.[Roles] & 1) <> 0
                    ORDER BY c.[CreatedUtc], c.[Code])
      AND NOT EXISTS (SELECT 1 FROM [ops].[Warehouses] m WHERE m.[TenantId] = w.[TenantId] AND m.[IsMailbox] = 1);');
END;

IF NOT EXISTS (
    SELECT * FROM [ops].[__EFMigrationsHistory]
    WHERE [MigrationId] = N'20261022031104_CustomersMailbox'
)
BEGIN
    INSERT INTO [ops].[__EFMigrationsHistory] ([MigrationId], [ProductVersion])
    VALUES (N'20261022031104_CustomersMailbox', N'10.0.15');
END;

COMMIT;
GO

BEGIN TRANSACTION;
IF NOT EXISTS (
    SELECT * FROM [ops].[__EFMigrationsHistory]
    WHERE [MigrationId] = N'20261022040032_CardPayments'
)
BEGIN
    ALTER TABLE [ops].[TenantSettings] ADD [AcceptCard] bit NOT NULL DEFAULT CAST(0 AS bit);
END;

IF NOT EXISTS (
    SELECT * FROM [ops].[__EFMigrationsHistory]
    WHERE [MigrationId] = N'20261022040032_CardPayments'
)
BEGIN
    ALTER TABLE [ops].[Refunds] ADD [Pending] bit NOT NULL DEFAULT CAST(0 AS bit);
END;

IF NOT EXISTS (
    SELECT * FROM [ops].[__EFMigrationsHistory]
    WHERE [MigrationId] = N'20261022040032_CardPayments'
)
BEGIN
    DECLARE @var24 nvarchar(max);
    SELECT @var24 = QUOTENAME([d].[name])
    FROM [sys].[default_constraints] [d]
    INNER JOIN [sys].[columns] [c] ON [d].[parent_column_id] = [c].[column_id] AND [d].[parent_object_id] = [c].[object_id]
    WHERE ([d].[parent_object_id] = OBJECT_ID(N'[ops].[Payments]') AND [c].[name] = N'TakenByUserId');
    IF @var24 IS NOT NULL EXEC(N'ALTER TABLE [ops].[Payments] DROP CONSTRAINT ' + @var24 + ';');
    ALTER TABLE [ops].[Payments] ALTER COLUMN [TakenByUserId] uniqueidentifier NULL;
END;

IF NOT EXISTS (
    SELECT * FROM [ops].[__EFMigrationsHistory]
    WHERE [MigrationId] = N'20261022040032_CardPayments'
)
BEGIN
    CREATE TABLE [ops].[CardCharges] (
        [Id] uniqueidentifier NOT NULL,
        [InvoiceId] uniqueidentifier NOT NULL,
        [CustomerId] uniqueidentifier NOT NULL,
        [WarehouseId] uniqueidentifier NOT NULL,
        [Channel] int NOT NULL,
        [Status] int NOT NULL,
        [Amount] decimal(14,2) NOT NULL,
        [CurrencyCode] varchar(3) NOT NULL,
        [StartedByUserId] uniqueidentifier NULL,
        [ReaderId] uniqueidentifier NULL,
        [CheckoutSessionId] varchar(255) NULL,
        [PaymentIntentId] varchar(255) NULL,
        [PageUrl] varchar(2000) NULL,
        [PaymentId] uniqueidentifier NULL,
        [Live] bit NOT NULL,
        [EndedUtc] datetimeoffset NULL,
        [RowVersion] rowversion NULL,
        [CreatedUtc] datetimeoffset NOT NULL,
        [LastModifiedUtc] datetimeoffset NULL,
        [TenantId] uniqueidentifier NOT NULL,
        CONSTRAINT [PK_CardCharges] PRIMARY KEY ([Id]),
        CONSTRAINT [FK_CardCharges_Invoices_InvoiceId] FOREIGN KEY ([InvoiceId]) REFERENCES [ops].[Invoices] ([Id]) ON DELETE NO ACTION,
        CONSTRAINT [FK_CardCharges_Warehouses_WarehouseId] FOREIGN KEY ([WarehouseId]) REFERENCES [ops].[Warehouses] ([Id]) ON DELETE NO ACTION
    );
END;

IF NOT EXISTS (
    SELECT * FROM [ops].[__EFMigrationsHistory]
    WHERE [MigrationId] = N'20261022040032_CardPayments'
)
BEGIN
    CREATE TABLE [ops].[CardProviders] (
        [Id] uniqueidentifier NOT NULL,
        [SecretKeyProtected] varchar(2000) NOT NULL,
        [PublishableKey] varchar(255) NOT NULL,
        [WebhookSecretProtected] varchar(2000) NOT NULL,
        [KeyHint] varchar(8) NOT NULL,
        [Live] bit NOT NULL,
        [AccountName] nvarchar(200) NOT NULL,
        [ConnectedByUserId] uniqueidentifier NOT NULL,
        [ConnectedUtc] datetimeoffset NOT NULL,
        [RowVersion] rowversion NULL,
        [CreatedUtc] datetimeoffset NOT NULL,
        [LastModifiedUtc] datetimeoffset NULL,
        [TenantId] uniqueidentifier NOT NULL,
        CONSTRAINT [PK_CardProviders] PRIMARY KEY ([Id])
    );
END;

IF NOT EXISTS (
    SELECT * FROM [ops].[__EFMigrationsHistory]
    WHERE [MigrationId] = N'20261022040032_CardPayments'
)
BEGIN
    CREATE TABLE [ops].[CardReaders] (
        [Id] uniqueidentifier NOT NULL,
        [WarehouseId] uniqueidentifier NOT NULL,
        [Label] nvarchar(60) NOT NULL,
        [StripeReaderId] varchar(64) NOT NULL,
        [RowVersion] rowversion NULL,
        [CreatedUtc] datetimeoffset NOT NULL,
        [LastModifiedUtc] datetimeoffset NULL,
        [TenantId] uniqueidentifier NOT NULL,
        CONSTRAINT [PK_CardReaders] PRIMARY KEY ([Id]),
        CONSTRAINT [FK_CardReaders_Warehouses_WarehouseId] FOREIGN KEY ([WarehouseId]) REFERENCES [ops].[Warehouses] ([Id]) ON DELETE NO ACTION
    );
END;

IF NOT EXISTS (
    SELECT * FROM [ops].[__EFMigrationsHistory]
    WHERE [MigrationId] = N'20261022040032_CardPayments'
)
BEGIN
    EXEC(N'CREATE UNIQUE INDEX [IX_CardCharges_InvoiceId_Started] ON [ops].[CardCharges] ([InvoiceId]) WHERE [Status] = 1');
END;

IF NOT EXISTS (
    SELECT * FROM [ops].[__EFMigrationsHistory]
    WHERE [MigrationId] = N'20261022040032_CardPayments'
)
BEGIN
    CREATE INDEX [IX_CardCharges_TenantId] ON [ops].[CardCharges] ([TenantId]);
END;

IF NOT EXISTS (
    SELECT * FROM [ops].[__EFMigrationsHistory]
    WHERE [MigrationId] = N'20261022040032_CardPayments'
)
BEGIN
    CREATE INDEX [IX_CardCharges_TenantId_InvoiceId] ON [ops].[CardCharges] ([TenantId], [InvoiceId]);
END;

IF NOT EXISTS (
    SELECT * FROM [ops].[__EFMigrationsHistory]
    WHERE [MigrationId] = N'20261022040032_CardPayments'
)
BEGIN
    CREATE INDEX [IX_CardCharges_WarehouseId] ON [ops].[CardCharges] ([WarehouseId]);
END;

IF NOT EXISTS (
    SELECT * FROM [ops].[__EFMigrationsHistory]
    WHERE [MigrationId] = N'20261022040032_CardPayments'
)
BEGIN
    CREATE UNIQUE INDEX [IX_CardProviders_TenantId] ON [ops].[CardProviders] ([TenantId]);
END;

IF NOT EXISTS (
    SELECT * FROM [ops].[__EFMigrationsHistory]
    WHERE [MigrationId] = N'20261022040032_CardPayments'
)
BEGIN
    CREATE INDEX [IX_CardReaders_TenantId] ON [ops].[CardReaders] ([TenantId]);
END;

IF NOT EXISTS (
    SELECT * FROM [ops].[__EFMigrationsHistory]
    WHERE [MigrationId] = N'20261022040032_CardPayments'
)
BEGIN
    CREATE UNIQUE INDEX [IX_CardReaders_TenantId_StripeReaderId] ON [ops].[CardReaders] ([TenantId], [StripeReaderId]);
END;

IF NOT EXISTS (
    SELECT * FROM [ops].[__EFMigrationsHistory]
    WHERE [MigrationId] = N'20261022040032_CardPayments'
)
BEGIN
    CREATE INDEX [IX_CardReaders_WarehouseId] ON [ops].[CardReaders] ([WarehouseId]);
END;

IF NOT EXISTS (
    SELECT * FROM [ops].[__EFMigrationsHistory]
    WHERE [MigrationId] = N'20261022040032_CardPayments'
)
BEGIN
    INSERT INTO [ops].[__EFMigrationsHistory] ([MigrationId], [ProductVersion])
    VALUES (N'20261022040032_CardPayments', N'10.0.15');
END;

COMMIT;
GO

BEGIN TRANSACTION;
IF NOT EXISTS (
    SELECT * FROM [ops].[__EFMigrationsHistory]
    WHERE [MigrationId] = N'20261022052032_CustomerScreens'
)
BEGIN
    CREATE TABLE [ops].[CustomerScreens] (
        [Id] uniqueidentifier NOT NULL,
        [WarehouseId] uniqueidentifier NOT NULL,
        [Name] nvarchar(60) NOT NULL,
        [SecretHash] varchar(64) NOT NULL,
        [PairingCodeHash] varchar(64) NULL,
        [PairingExpiresUtc] datetimeoffset NULL,
        [PairedByUserId] uniqueidentifier NOT NULL,
        [LastSeenUtc] datetimeoffset NULL,
        [Step] int NOT NULL,
        [InvoiceId] uniqueidentifier NULL,
        [ShipmentId] uniqueidentifier NULL,
        [SentByUserId] uniqueidentifier NULL,
        [SentUtc] datetimeoffset NULL,
        [ZelleAcceptedUtc] datetimeoffset NULL,
        [CardChargeId] uniqueidentifier NULL,
        [RowVersion] rowversion NULL,
        [CreatedUtc] datetimeoffset NOT NULL,
        [LastModifiedUtc] datetimeoffset NULL,
        [TenantId] uniqueidentifier NOT NULL,
        CONSTRAINT [PK_CustomerScreens] PRIMARY KEY ([Id]),
        CONSTRAINT [FK_CustomerScreens_Warehouses_WarehouseId] FOREIGN KEY ([WarehouseId]) REFERENCES [ops].[Warehouses] ([Id]) ON DELETE NO ACTION
    );
END;

IF NOT EXISTS (
    SELECT * FROM [ops].[__EFMigrationsHistory]
    WHERE [MigrationId] = N'20261022052032_CustomerScreens'
)
BEGIN
    CREATE TABLE [ops].[ScreenRecords] (
        [Id] uniqueidentifier NOT NULL,
        [Kind] int NOT NULL,
        [ScreenId] uniqueidentifier NOT NULL,
        [ScreenName] nvarchar(60) NOT NULL,
        [WarehouseId] uniqueidentifier NOT NULL,
        [InvoiceId] uniqueidentifier NULL,
        [ClerkUserId] uniqueidentifier NULL,
        [Language] varchar(10) NOT NULL,
        [TermsHash] varchar(64) NOT NULL,
        [CreatedUtc] datetimeoffset NOT NULL,
        [LastModifiedUtc] datetimeoffset NULL,
        [TenantId] uniqueidentifier NOT NULL,
        CONSTRAINT [PK_ScreenRecords] PRIMARY KEY ([Id])
    );
END;

IF NOT EXISTS (
    SELECT * FROM [ops].[__EFMigrationsHistory]
    WHERE [MigrationId] = N'20261022052032_CustomerScreens'
)
BEGIN
    EXEC(N'CREATE UNIQUE INDEX [IX_CustomerScreens_PairingCodeHash] ON [ops].[CustomerScreens] ([PairingCodeHash]) WHERE [PairingCodeHash] IS NOT NULL');
END;

IF NOT EXISTS (
    SELECT * FROM [ops].[__EFMigrationsHistory]
    WHERE [MigrationId] = N'20261022052032_CustomerScreens'
)
BEGIN
    EXEC(N'CREATE UNIQUE INDEX [IX_CustomerScreens_SecretHash] ON [ops].[CustomerScreens] ([SecretHash]) WHERE [SecretHash] <> ''''');
END;

IF NOT EXISTS (
    SELECT * FROM [ops].[__EFMigrationsHistory]
    WHERE [MigrationId] = N'20261022052032_CustomerScreens'
)
BEGIN
    CREATE INDEX [IX_CustomerScreens_TenantId] ON [ops].[CustomerScreens] ([TenantId]);
END;

IF NOT EXISTS (
    SELECT * FROM [ops].[__EFMigrationsHistory]
    WHERE [MigrationId] = N'20261022052032_CustomerScreens'
)
BEGIN
    CREATE INDEX [IX_CustomerScreens_TenantId_WarehouseId] ON [ops].[CustomerScreens] ([TenantId], [WarehouseId]);
END;

IF NOT EXISTS (
    SELECT * FROM [ops].[__EFMigrationsHistory]
    WHERE [MigrationId] = N'20261022052032_CustomerScreens'
)
BEGIN
    CREATE INDEX [IX_CustomerScreens_WarehouseId] ON [ops].[CustomerScreens] ([WarehouseId]);
END;

IF NOT EXISTS (
    SELECT * FROM [ops].[__EFMigrationsHistory]
    WHERE [MigrationId] = N'20261022052032_CustomerScreens'
)
BEGIN
    CREATE INDEX [IX_ScreenRecords_TenantId] ON [ops].[ScreenRecords] ([TenantId]);
END;

IF NOT EXISTS (
    SELECT * FROM [ops].[__EFMigrationsHistory]
    WHERE [MigrationId] = N'20261022052032_CustomerScreens'
)
BEGIN
    EXEC(N'CREATE INDEX [IX_ScreenRecords_TenantId_InvoiceId] ON [ops].[ScreenRecords] ([TenantId], [InvoiceId]) WHERE [InvoiceId] IS NOT NULL');
END;

IF NOT EXISTS (
    SELECT * FROM [ops].[__EFMigrationsHistory]
    WHERE [MigrationId] = N'20261022052032_CustomerScreens'
)
BEGIN
    INSERT INTO [ops].[__EFMigrationsHistory] ([MigrationId], [ProductVersion])
    VALUES (N'20261022052032_CustomerScreens', N'10.0.15');
END;

COMMIT;
GO

BEGIN TRANSACTION;
IF NOT EXISTS (
    SELECT * FROM [ops].[__EFMigrationsHistory]
    WHERE [MigrationId] = N'20261022074430_Payables'
)
BEGIN
    ALTER TABLE [ops].[TenantSettings] ADD [BillsNeedApproval] bit NOT NULL DEFAULT CAST(1 AS bit);
END;

IF NOT EXISTS (
    SELECT * FROM [ops].[__EFMigrationsHistory]
    WHERE [MigrationId] = N'20261022074430_Payables'
)
BEGIN
    ALTER TABLE [ops].[Dispatches] ADD [BilledComplete] bit NOT NULL DEFAULT CAST(0 AS bit);
END;

IF NOT EXISTS (
    SELECT * FROM [ops].[__EFMigrationsHistory]
    WHERE [MigrationId] = N'20261022074430_Payables'
)
BEGIN
    ALTER TABLE [ops].[Dispatches] ADD [BilledTotal] decimal(18,2) NULL;
END;

IF NOT EXISTS (
    SELECT * FROM [ops].[__EFMigrationsHistory]
    WHERE [MigrationId] = N'20261022074430_Payables'
)
BEGIN
    CREATE TABLE [ops].[Bills] (
        [Id] uniqueidentifier NOT NULL,
        [Party] int NOT NULL,
        [CarrierId] uniqueidentifier NULL,
        [PartnerWarehouseId] uniqueidentifier NULL,
        [VendorId] uniqueidentifier NULL,
        [PartyName] nvarchar(120) NOT NULL,
        [Reference] nvarchar(60) NOT NULL,
        [Category] int NOT NULL,
        [BilledOn] date NOT NULL,
        [DueOn] date NOT NULL,
        [Amount] decimal(18,2) NOT NULL,
        [CurrencyCode] varchar(3) NOT NULL,
        [Note] nvarchar(500) NULL,
        [Status] int NOT NULL,
        [EnteredByUserId] uniqueidentifier NOT NULL,
        [DecidedByUserId] uniqueidentifier NULL,
        [DecidedUtc] datetimeoffset NULL,
        [RejectReason] nvarchar(500) NULL,
        [VoidReason] nvarchar(500) NULL,
        [PaidTotal] decimal(18,2) NOT NULL,
        [RowVersion] rowversion NULL,
        [Editors] nvarchar(max) NOT NULL,
        [CreatedUtc] datetimeoffset NOT NULL,
        [LastModifiedUtc] datetimeoffset NULL,
        [TenantId] uniqueidentifier NOT NULL,
        [Payments] nvarchar(max) NULL,
        CONSTRAINT [PK_Bills] PRIMARY KEY ([Id])
    );
END;

IF NOT EXISTS (
    SELECT * FROM [ops].[__EFMigrationsHistory]
    WHERE [MigrationId] = N'20261022074430_Payables'
)
BEGIN
    CREATE TABLE [ops].[Vendors] (
        [Id] uniqueidentifier NOT NULL,
        [Name] nvarchar(120) NOT NULL,
        [Category] int NOT NULL,
        [Contact] nvarchar(200) NULL,
        [Active] bit NOT NULL,
        [RowVersion] rowversion NULL,
        [CreatedUtc] datetimeoffset NOT NULL,
        [LastModifiedUtc] datetimeoffset NULL,
        [TenantId] uniqueidentifier NOT NULL,
        CONSTRAINT [PK_Vendors] PRIMARY KEY ([Id])
    );
END;

IF NOT EXISTS (
    SELECT * FROM [ops].[__EFMigrationsHistory]
    WHERE [MigrationId] = N'20261022074430_Payables'
)
BEGIN
    CREATE TABLE [ops].[BillAllocations] (
        [Id] uniqueidentifier NOT NULL,
        [DispatchId] uniqueidentifier NULL,
        [ShipmentId] uniqueidentifier NULL,
        [Reference] nvarchar(40) NOT NULL,
        [Amount] decimal(18,2) NOT NULL,
        [BillId] uniqueidentifier NOT NULL,
        CONSTRAINT [PK_BillAllocations] PRIMARY KEY ([Id]),
        CONSTRAINT [FK_BillAllocations_Bills_BillId] FOREIGN KEY ([BillId]) REFERENCES [ops].[Bills] ([Id]) ON DELETE CASCADE
    );
END;

IF NOT EXISTS (
    SELECT * FROM [ops].[__EFMigrationsHistory]
    WHERE [MigrationId] = N'20261022074430_Payables'
)
BEGIN
    CREATE INDEX [IX_BillAllocations_BillId] ON [ops].[BillAllocations] ([BillId]);
END;

IF NOT EXISTS (
    SELECT * FROM [ops].[__EFMigrationsHistory]
    WHERE [MigrationId] = N'20261022074430_Payables'
)
BEGIN
    CREATE INDEX [IX_BillAllocations_DispatchId] ON [ops].[BillAllocations] ([DispatchId]);
END;

IF NOT EXISTS (
    SELECT * FROM [ops].[__EFMigrationsHistory]
    WHERE [MigrationId] = N'20261022074430_Payables'
)
BEGIN
    CREATE INDEX [IX_BillAllocations_ShipmentId] ON [ops].[BillAllocations] ([ShipmentId]);
END;

IF NOT EXISTS (
    SELECT * FROM [ops].[__EFMigrationsHistory]
    WHERE [MigrationId] = N'20261022074430_Payables'
)
BEGIN
    CREATE INDEX [IX_Bills_TenantId] ON [ops].[Bills] ([TenantId]);
END;

IF NOT EXISTS (
    SELECT * FROM [ops].[__EFMigrationsHistory]
    WHERE [MigrationId] = N'20261022074430_Payables'
)
BEGIN
    CREATE INDEX [IX_Bills_TenantId_Party_Reference] ON [ops].[Bills] ([TenantId], [Party], [Reference]);
END;

IF NOT EXISTS (
    SELECT * FROM [ops].[__EFMigrationsHistory]
    WHERE [MigrationId] = N'20261022074430_Payables'
)
BEGIN
    CREATE INDEX [IX_Bills_TenantId_Status_DueOn] ON [ops].[Bills] ([TenantId], [Status], [DueOn]);
END;

IF NOT EXISTS (
    SELECT * FROM [ops].[__EFMigrationsHistory]
    WHERE [MigrationId] = N'20261022074430_Payables'
)
BEGIN
    CREATE INDEX [IX_Vendors_TenantId] ON [ops].[Vendors] ([TenantId]);
END;

IF NOT EXISTS (
    SELECT * FROM [ops].[__EFMigrationsHistory]
    WHERE [MigrationId] = N'20261022074430_Payables'
)
BEGIN
    CREATE UNIQUE INDEX [IX_Vendors_TenantId_Name] ON [ops].[Vendors] ([TenantId], [Name]);
END;

IF NOT EXISTS (
    SELECT * FROM [ops].[__EFMigrationsHistory]
    WHERE [MigrationId] = N'20261022074430_Payables'
)
BEGIN
    INSERT INTO [ops].[__EFMigrationsHistory] ([MigrationId], [ProductVersion])
    VALUES (N'20261022074430_Payables', N'10.0.15');
END;

COMMIT;
GO

BEGIN TRANSACTION;
IF NOT EXISTS (
    SELECT * FROM [ops].[__EFMigrationsHistory]
    WHERE [MigrationId] = N'20261022085934_TextMessages'
)
BEGIN
    ALTER TABLE [ops].[TenantSettings] ADD [TextNotices] int NOT NULL DEFAULT 0;
END;

IF NOT EXISTS (
    SELECT * FROM [ops].[__EFMigrationsHistory]
    WHERE [MigrationId] = N'20261022085934_TextMessages'
)
BEGIN
    ALTER TABLE [ops].[Customers] ADD [NoticeChannel] int NOT NULL DEFAULT 0;
END;

IF NOT EXISTS (
    SELECT * FROM [ops].[__EFMigrationsHistory]
    WHERE [MigrationId] = N'20261022085934_TextMessages'
)
BEGIN
    ALTER TABLE [ops].[Customers] ADD [NoticeChannelUtc] datetimeoffset NULL;
END;

IF NOT EXISTS (
    SELECT * FROM [ops].[__EFMigrationsHistory]
    WHERE [MigrationId] = N'20261022085934_TextMessages'
)
BEGIN
    CREATE TABLE [ops].[TextMessages] (
        [Id] uniqueidentifier NOT NULL,
        [CustomerId] uniqueidentifier NOT NULL,
        [Channel] int NOT NULL,
        [Notice] int NOT NULL,
        [ToHint] nvarchar(8) NOT NULL,
        [Status] int NOT NULL,
        [ProviderId] varchar(64) NULL,
        [ErrorCode] varchar(32) NULL,
        [CreatedUtc] datetimeoffset NOT NULL,
        [LastModifiedUtc] datetimeoffset NULL,
        [TenantId] uniqueidentifier NOT NULL,
        CONSTRAINT [PK_TextMessages] PRIMARY KEY ([Id])
    );
END;

IF NOT EXISTS (
    SELECT * FROM [ops].[__EFMigrationsHistory]
    WHERE [MigrationId] = N'20261022085934_TextMessages'
)
BEGIN
    CREATE TABLE [ops].[TextProviders] (
        [Id] uniqueidentifier NOT NULL,
        [AccountSid] varchar(34) NOT NULL,
        [AuthTokenProtected] varchar(2000) NOT NULL,
        [TokenHint] varchar(4) NOT NULL,
        [AccountName] nvarchar(120) NULL,
        [SmsFrom] varchar(34) NULL,
        [WhatsAppFrom] varchar(16) NULL,
        [ConnectedByUserId] uniqueidentifier NOT NULL,
        [CallbackUrl] varchar(300) NULL,
        [RowVersion] rowversion NULL,
        [CreatedUtc] datetimeoffset NOT NULL,
        [LastModifiedUtc] datetimeoffset NULL,
        [TenantId] uniqueidentifier NOT NULL,
        [Templates] nvarchar(max) NULL,
        CONSTRAINT [PK_TextProviders] PRIMARY KEY ([Id])
    );
END;

IF NOT EXISTS (
    SELECT * FROM [ops].[__EFMigrationsHistory]
    WHERE [MigrationId] = N'20261022085934_TextMessages'
)
BEGIN
    CREATE INDEX [IX_TextMessages_TenantId] ON [ops].[TextMessages] ([TenantId]);
END;

IF NOT EXISTS (
    SELECT * FROM [ops].[__EFMigrationsHistory]
    WHERE [MigrationId] = N'20261022085934_TextMessages'
)
BEGIN
    CREATE INDEX [IX_TextMessages_TenantId_CreatedUtc] ON [ops].[TextMessages] ([TenantId], [CreatedUtc]);
END;

IF NOT EXISTS (
    SELECT * FROM [ops].[__EFMigrationsHistory]
    WHERE [MigrationId] = N'20261022085934_TextMessages'
)
BEGIN
    CREATE INDEX [IX_TextMessages_TenantId_ProviderId] ON [ops].[TextMessages] ([TenantId], [ProviderId]);
END;

IF NOT EXISTS (
    SELECT * FROM [ops].[__EFMigrationsHistory]
    WHERE [MigrationId] = N'20261022085934_TextMessages'
)
BEGIN
    CREATE UNIQUE INDEX [IX_TextProviders_TenantId] ON [ops].[TextProviders] ([TenantId]);
END;

IF NOT EXISTS (
    SELECT * FROM [ops].[__EFMigrationsHistory]
    WHERE [MigrationId] = N'20261022085934_TextMessages'
)
BEGIN
    INSERT INTO [ops].[__EFMigrationsHistory] ([MigrationId], [ProductVersion])
    VALUES (N'20261022085934_TextMessages', N'10.0.15');
END;

COMMIT;
GO

BEGIN TRANSACTION;
IF NOT EXISTS (
    SELECT * FROM [ops].[__EFMigrationsHistory]
    WHERE [MigrationId] = N'20261022101218_CompanyApi'
)
BEGIN
    CREATE TABLE [ops].[ApiEvents] (
        [Id] uniqueidentifier NOT NULL,
        [Kind] int NOT NULL,
        [SourceId] uniqueidentifier NOT NULL,
        [Version] rowversion NULL,
        [CreatedUtc] datetimeoffset NOT NULL,
        [LastModifiedUtc] datetimeoffset NULL,
        [TenantId] uniqueidentifier NOT NULL,
        CONSTRAINT [PK_ApiEvents] PRIMARY KEY ([Id])
    );
END;

IF NOT EXISTS (
    SELECT * FROM [ops].[__EFMigrationsHistory]
    WHERE [MigrationId] = N'20261022101218_CompanyApi'
)
BEGIN
    CREATE TABLE [ops].[ApiKeys] (
        [Id] uniqueidentifier NOT NULL,
        [Name] nvarchar(80) NOT NULL,
        [KeyId] varchar(16) NOT NULL,
        [SecretHash] varchar(64) NOT NULL,
        [Hint] varchar(4) NOT NULL,
        [CreatedByUserId] uniqueidentifier NOT NULL,
        [LastUsedUtc] datetimeoffset NULL,
        [RevokedUtc] datetimeoffset NULL,
        [RevokedByUserId] uniqueidentifier NULL,
        [RowVersion] rowversion NULL,
        [CreatedUtc] datetimeoffset NOT NULL,
        [LastModifiedUtc] datetimeoffset NULL,
        [TenantId] uniqueidentifier NOT NULL,
        CONSTRAINT [PK_ApiKeys] PRIMARY KEY ([Id])
    );
END;

IF NOT EXISTS (
    SELECT * FROM [ops].[__EFMigrationsHistory]
    WHERE [MigrationId] = N'20261022101218_CompanyApi'
)
BEGIN
    CREATE TABLE [ops].[WebhookEndpoints] (
        [Id] uniqueidentifier NOT NULL,
        [Url] nvarchar(500) NOT NULL,
        [Events] int NOT NULL,
        [SecretProtected] varchar(2000) NOT NULL,
        [SecretHint] varchar(4) NOT NULL,
        [Active] bit NOT NULL,
        [DisabledForFailures] bit NOT NULL,
        [LastSuccessUtc] datetimeoffset NULL,
        [FailingSinceUtc] datetimeoffset NULL,
        [CreatedByUserId] uniqueidentifier NOT NULL,
        [TrackingAfter] bigint NOT NULL,
        [CustomersAfter] bigint NOT NULL,
        [InvoicesAfter] bigint NOT NULL,
        [PaymentsAfter] bigint NOT NULL,
        [RowVersion] rowversion NULL,
        [CreatedUtc] datetimeoffset NOT NULL,
        [LastModifiedUtc] datetimeoffset NULL,
        [TenantId] uniqueidentifier NOT NULL,
        CONSTRAINT [PK_WebhookEndpoints] PRIMARY KEY ([Id])
    );
END;

IF NOT EXISTS (
    SELECT * FROM [ops].[__EFMigrationsHistory]
    WHERE [MigrationId] = N'20261022101218_CompanyApi'
)
BEGIN
    CREATE TABLE [ops].[WebhookDeliveries] (
        [Id] uniqueidentifier NOT NULL,
        [EndpointId] uniqueidentifier NOT NULL,
        [EventId] varchar(64) NOT NULL,
        [EventType] varchar(40) NOT NULL,
        [Payload] nvarchar(max) NOT NULL,
        [Status] int NOT NULL,
        [Attempts] int NOT NULL,
        [NextAttemptUtc] datetimeoffset NOT NULL,
        [LastAttemptUtc] datetimeoffset NULL,
        [LastStatusCode] int NULL,
        [LastError] varchar(64) NULL,
        [LeaseUntilUtc] datetimeoffset NULL,
        [LeaseToken] uniqueidentifier NULL,
        [RowVersion] rowversion NULL,
        [CreatedUtc] datetimeoffset NOT NULL,
        [LastModifiedUtc] datetimeoffset NULL,
        [TenantId] uniqueidentifier NOT NULL,
        CONSTRAINT [PK_WebhookDeliveries] PRIMARY KEY ([Id]),
        CONSTRAINT [FK_WebhookDeliveries_WebhookEndpoints_EndpointId] FOREIGN KEY ([EndpointId]) REFERENCES [ops].[WebhookEndpoints] ([Id]) ON DELETE CASCADE
    );
END;

IF NOT EXISTS (
    SELECT * FROM [ops].[__EFMigrationsHistory]
    WHERE [MigrationId] = N'20261022101218_CompanyApi'
)
BEGIN
    CREATE INDEX [IX_TrackingEvents_TenantId_CreatedUtc] ON [ops].[TrackingEvents] ([TenantId], [CreatedUtc]);
END;

IF NOT EXISTS (
    SELECT * FROM [ops].[__EFMigrationsHistory]
    WHERE [MigrationId] = N'20261022101218_CompanyApi'
)
BEGIN
    CREATE INDEX [IX_Shipments_TenantId_CreatedUtc] ON [ops].[Shipments] ([TenantId], [CreatedUtc]);
END;

IF NOT EXISTS (
    SELECT * FROM [ops].[__EFMigrationsHistory]
    WHERE [MigrationId] = N'20261022101218_CompanyApi'
)
BEGIN
    CREATE INDEX [IX_Payments_TenantId_CreatedUtc] ON [ops].[Payments] ([TenantId], [CreatedUtc]);
END;

IF NOT EXISTS (
    SELECT * FROM [ops].[__EFMigrationsHistory]
    WHERE [MigrationId] = N'20261022101218_CompanyApi'
)
BEGIN
    CREATE INDEX [IX_Parcels_TenantId_CreatedUtc] ON [ops].[Parcels] ([TenantId], [CreatedUtc]);
END;

IF NOT EXISTS (
    SELECT * FROM [ops].[__EFMigrationsHistory]
    WHERE [MigrationId] = N'20261022101218_CompanyApi'
)
BEGIN
    CREATE INDEX [IX_Invoices_TenantId_CreatedUtc] ON [ops].[Invoices] ([TenantId], [CreatedUtc]);
END;

IF NOT EXISTS (
    SELECT * FROM [ops].[__EFMigrationsHistory]
    WHERE [MigrationId] = N'20261022101218_CompanyApi'
)
BEGIN
    CREATE INDEX [IX_Customers_TenantId_CreatedUtc] ON [ops].[Customers] ([TenantId], [CreatedUtc]);
END;

IF NOT EXISTS (
    SELECT * FROM [ops].[__EFMigrationsHistory]
    WHERE [MigrationId] = N'20261022101218_CompanyApi'
)
BEGIN
    CREATE INDEX [IX_ApiEvents_CreatedUtc] ON [ops].[ApiEvents] ([CreatedUtc]);
END;

IF NOT EXISTS (
    SELECT * FROM [ops].[__EFMigrationsHistory]
    WHERE [MigrationId] = N'20261022101218_CompanyApi'
)
BEGIN
    CREATE INDEX [IX_ApiEvents_TenantId] ON [ops].[ApiEvents] ([TenantId]);
END;

IF NOT EXISTS (
    SELECT * FROM [ops].[__EFMigrationsHistory]
    WHERE [MigrationId] = N'20261022101218_CompanyApi'
)
BEGIN
    CREATE INDEX [IX_ApiEvents_TenantId_Kind_Version] ON [ops].[ApiEvents] ([TenantId], [Kind], [Version]);
END;

IF NOT EXISTS (
    SELECT * FROM [ops].[__EFMigrationsHistory]
    WHERE [MigrationId] = N'20261022101218_CompanyApi'
)
BEGIN
    CREATE UNIQUE INDEX [IX_ApiKeys_KeyId] ON [ops].[ApiKeys] ([KeyId]);
END;

IF NOT EXISTS (
    SELECT * FROM [ops].[__EFMigrationsHistory]
    WHERE [MigrationId] = N'20261022101218_CompanyApi'
)
BEGIN
    CREATE INDEX [IX_ApiKeys_TenantId] ON [ops].[ApiKeys] ([TenantId]);
END;

IF NOT EXISTS (
    SELECT * FROM [ops].[__EFMigrationsHistory]
    WHERE [MigrationId] = N'20261022101218_CompanyApi'
)
BEGIN
    CREATE UNIQUE INDEX [IX_WebhookDeliveries_EndpointId_EventId] ON [ops].[WebhookDeliveries] ([EndpointId], [EventId]);
END;

IF NOT EXISTS (
    SELECT * FROM [ops].[__EFMigrationsHistory]
    WHERE [MigrationId] = N'20261022101218_CompanyApi'
)
BEGIN
    CREATE INDEX [IX_WebhookDeliveries_TenantId] ON [ops].[WebhookDeliveries] ([TenantId]);
END;

IF NOT EXISTS (
    SELECT * FROM [ops].[__EFMigrationsHistory]
    WHERE [MigrationId] = N'20261022101218_CompanyApi'
)
BEGIN
    CREATE INDEX [IX_WebhookDeliveries_TenantId_CreatedUtc] ON [ops].[WebhookDeliveries] ([TenantId], [CreatedUtc]);
END;

IF NOT EXISTS (
    SELECT * FROM [ops].[__EFMigrationsHistory]
    WHERE [MigrationId] = N'20261022101218_CompanyApi'
)
BEGIN
    CREATE INDEX [IX_WebhookDeliveries_TenantId_Status_NextAttemptUtc] ON [ops].[WebhookDeliveries] ([TenantId], [Status], [NextAttemptUtc]);
END;

IF NOT EXISTS (
    SELECT * FROM [ops].[__EFMigrationsHistory]
    WHERE [MigrationId] = N'20261022101218_CompanyApi'
)
BEGIN
    CREATE INDEX [IX_WebhookEndpoints_TenantId] ON [ops].[WebhookEndpoints] ([TenantId]);
END;

IF NOT EXISTS (
    SELECT * FROM [ops].[__EFMigrationsHistory]
    WHERE [MigrationId] = N'20261022101218_CompanyApi'
)
BEGIN
    CREATE INDEX [IX_WebhookEndpoints_TenantId_Active] ON [ops].[WebhookEndpoints] ([TenantId], [Active]);
END;

IF NOT EXISTS (
    SELECT * FROM [ops].[__EFMigrationsHistory]
    WHERE [MigrationId] = N'20261022101218_CompanyApi'
)
BEGIN
    INSERT INTO [ops].[__EFMigrationsHistory] ([MigrationId], [ProductVersion])
    VALUES (N'20261022101218_CompanyApi', N'10.0.15');
END;

COMMIT;
GO

BEGIN TRANSACTION;
IF NOT EXISTS (
    SELECT * FROM [ops].[__EFMigrationsHistory]
    WHERE [MigrationId] = N'20261022115412_Reporting'
)
BEGIN
    ALTER TABLE [ops].[TenantSettings] ADD [DispatchGraceHours] int NOT NULL DEFAULT 0;
END;

IF NOT EXISTS (
    SELECT * FROM [ops].[__EFMigrationsHistory]
    WHERE [MigrationId] = N'20261022115412_Reporting'
)
BEGIN
    ALTER TABLE [ops].[ShippingServiceSetups] ADD [ReadyTargetDays] int NULL;
END;

IF NOT EXISTS (
    SELECT * FROM [ops].[__EFMigrationsHistory]
    WHERE [MigrationId] = N'20261022115412_Reporting'
)
BEGIN
    CREATE TABLE [ops].[ReportSchedules] (
        [Id] uniqueidentifier NOT NULL,
        [ReportKey] varchar(40) NOT NULL,
        [Frequency] int NOT NULL,
        [Format] int NOT NULL,
        [WarehouseId] uniqueidentifier NULL,
        [Grain] int NOT NULL,
        [Dimension] int NULL,
        [Days] int NOT NULL,
        [Recipients] nvarchar(max) NOT NULL,
        [CreatedByUserId] uniqueidentifier NOT NULL,
        [NextRunUtc] datetimeoffset NOT NULL,
        [LastSentUtc] datetimeoffset NULL,
        [Failures] int NOT NULL,
        [RowVersion] rowversion NULL,
        [CreatedUtc] datetimeoffset NOT NULL,
        [LastModifiedUtc] datetimeoffset NULL,
        [TenantId] uniqueidentifier NOT NULL,
        CONSTRAINT [PK_ReportSchedules] PRIMARY KEY ([Id])
    );
END;

IF NOT EXISTS (
    SELECT * FROM [ops].[__EFMigrationsHistory]
    WHERE [MigrationId] = N'20261022115412_Reporting'
)
BEGIN
    CREATE INDEX [IX_TrackingEvents_TenantId_Code_OccurredUtc] ON [ops].[TrackingEvents] ([TenantId], [Code], [OccurredUtc]) INCLUDE ([SubjectKind], [SubjectId], [LocationCode]);
END;

IF NOT EXISTS (
    SELECT * FROM [ops].[__EFMigrationsHistory]
    WHERE [MigrationId] = N'20261022115412_Reporting'
)
BEGIN
    EXEC(N'CREATE INDEX [IX_Shipments_TenantId_BookedUtc] ON [ops].[Shipments] ([TenantId], [BookedUtc]) WHERE [BookedUtc] IS NOT NULL');
END;

IF NOT EXISTS (
    SELECT * FROM [ops].[__EFMigrationsHistory]
    WHERE [MigrationId] = N'20261022115412_Reporting'
)
BEGIN
    CREATE INDEX [IX_Payments_TenantId_TakenUtc] ON [ops].[Payments] ([TenantId], [TakenUtc]);
END;

IF NOT EXISTS (
    SELECT * FROM [ops].[__EFMigrationsHistory]
    WHERE [MigrationId] = N'20261022115412_Reporting'
)
BEGIN
    CREATE INDEX [IX_Invoices_TenantId_IssuedOn] ON [ops].[Invoices] ([TenantId], [IssuedOn]);
END;

IF NOT EXISTS (
    SELECT * FROM [ops].[__EFMigrationsHistory]
    WHERE [MigrationId] = N'20261022115412_Reporting'
)
BEGIN
    EXEC(N'CREATE INDEX [IX_Dispatches_TenantId_DepartedUtc] ON [ops].[Dispatches] ([TenantId], [DepartedUtc]) WHERE [DepartedUtc] IS NOT NULL');
END;

IF NOT EXISTS (
    SELECT * FROM [ops].[__EFMigrationsHistory]
    WHERE [MigrationId] = N'20261022115412_Reporting'
)
BEGIN
    CREATE INDEX [IX_ReportSchedules_NextRunUtc] ON [ops].[ReportSchedules] ([NextRunUtc]);
END;

IF NOT EXISTS (
    SELECT * FROM [ops].[__EFMigrationsHistory]
    WHERE [MigrationId] = N'20261022115412_Reporting'
)
BEGIN
    CREATE INDEX [IX_ReportSchedules_TenantId] ON [ops].[ReportSchedules] ([TenantId]);
END;

IF NOT EXISTS (
    SELECT * FROM [ops].[__EFMigrationsHistory]
    WHERE [MigrationId] = N'20261022115412_Reporting'
)
BEGIN
    INSERT INTO [ops].[__EFMigrationsHistory] ([MigrationId], [ProductVersion])
    VALUES (N'20261022115412_Reporting', N'10.0.15');
END;

COMMIT;
GO

BEGIN TRANSACTION;
IF NOT EXISTS (
    SELECT * FROM [ops].[__EFMigrationsHistory]
    WHERE [MigrationId] = N'20261022154037_DeviceBlocks'
)
BEGIN
    CREATE TABLE [ops].[DeviceBlocks] (
        [Id] uniqueidentifier NOT NULL,
        [DeviceId] uniqueidentifier NOT NULL,
        [DeviceName] nvarchar(80) NULL,
        [DeviceNumber] varchar(12) NULL,
        [RegisteredCountry] char(2) NOT NULL,
        [Country] char(2) NOT NULL,
        [UserId] uniqueidentifier NULL,
        [UnblockedUtc] datetimeoffset NULL,
        [UnblockedByUserId] uniqueidentifier NULL,
        [CreatedUtc] datetimeoffset NOT NULL,
        [LastModifiedUtc] datetimeoffset NULL,
        [TenantId] uniqueidentifier NOT NULL,
        CONSTRAINT [PK_DeviceBlocks] PRIMARY KEY ([Id])
    );
END;

IF NOT EXISTS (
    SELECT * FROM [ops].[__EFMigrationsHistory]
    WHERE [MigrationId] = N'20261022154037_DeviceBlocks'
)
BEGIN
    CREATE INDEX [IX_DeviceBlocks_TenantId] ON [ops].[DeviceBlocks] ([TenantId]);
END;

IF NOT EXISTS (
    SELECT * FROM [ops].[__EFMigrationsHistory]
    WHERE [MigrationId] = N'20261022154037_DeviceBlocks'
)
BEGIN
    CREATE INDEX [IX_DeviceBlocks_TenantId_CreatedUtc] ON [ops].[DeviceBlocks] ([TenantId], [CreatedUtc]);
END;

IF NOT EXISTS (
    SELECT * FROM [ops].[__EFMigrationsHistory]
    WHERE [MigrationId] = N'20261022154037_DeviceBlocks'
)
BEGIN
    EXEC(N'CREATE UNIQUE INDEX [IX_DeviceBlocks_TenantId_DeviceId] ON [ops].[DeviceBlocks] ([TenantId], [DeviceId]) WHERE [UnblockedUtc] IS NULL');
END;

IF NOT EXISTS (
    SELECT * FROM [ops].[__EFMigrationsHistory]
    WHERE [MigrationId] = N'20261022154037_DeviceBlocks'
)
BEGIN
    INSERT INTO [ops].[__EFMigrationsHistory] ([MigrationId], [ProductVersion])
    VALUES (N'20261022154037_DeviceBlocks', N'10.0.15');
END;

COMMIT;
GO

BEGIN TRANSACTION;
IF NOT EXISTS (
    SELECT * FROM [ops].[__EFMigrationsHistory]
    WHERE [MigrationId] = N'20261022205325_RequireMfa'
)
BEGIN
    ALTER TABLE [ops].[TenantSettings] ADD [RequireMfa] bit NOT NULL DEFAULT CAST(1 AS bit);
END;

IF NOT EXISTS (
    SELECT * FROM [ops].[__EFMigrationsHistory]
    WHERE [MigrationId] = N'20261022205325_RequireMfa'
)
BEGIN
    INSERT INTO [ops].[__EFMigrationsHistory] ([MigrationId], [ProductVersion])
    VALUES (N'20261022205325_RequireMfa', N'10.0.15');
END;

COMMIT;
GO

BEGIN TRANSACTION;
IF NOT EXISTS (
    SELECT * FROM [ops].[__EFMigrationsHistory]
    WHERE [MigrationId] = N'20261023063259_QuickSignIn'
)
BEGIN
    ALTER TABLE [ops].[UserSessions] ADD [IsQuick] bit NOT NULL DEFAULT CAST(0 AS bit);
END;

IF NOT EXISTS (
    SELECT * FROM [ops].[__EFMigrationsHistory]
    WHERE [MigrationId] = N'20261023063259_QuickSignIn'
)
BEGIN
    CREATE TABLE [ops].[DevicePeople] (
        [Id] uniqueidentifier NOT NULL,
        [DeviceId] uniqueidentifier NOT NULL,
        [UserId] uniqueidentifier NOT NULL,
        [LastSignInUtc] datetimeoffset NOT NULL,
        [LastFullSignInUtc] datetimeoffset NULL,
        [CreatedUtc] datetimeoffset NOT NULL,
        [LastModifiedUtc] datetimeoffset NULL,
        [TenantId] uniqueidentifier NOT NULL,
        CONSTRAINT [PK_DevicePeople] PRIMARY KEY ([Id]),
        CONSTRAINT [FK_DevicePeople_Users_UserId] FOREIGN KEY ([UserId]) REFERENCES [ops].[Users] ([Id])
    );
END;

IF NOT EXISTS (
    SELECT * FROM [ops].[__EFMigrationsHistory]
    WHERE [MigrationId] = N'20261023063259_QuickSignIn'
)
BEGIN
    CREATE TABLE [ops].[StaffBadges] (
        [Id] uniqueidentifier NOT NULL,
        [UserId] uniqueidentifier NOT NULL,
        [CodeHash] char(64) NOT NULL,
        [IssuedByUserId] uniqueidentifier NOT NULL,
        [RevokedUtc] datetimeoffset NULL,
        [RevokedByUserId] uniqueidentifier NULL,
        [CreatedUtc] datetimeoffset NOT NULL,
        [LastModifiedUtc] datetimeoffset NULL,
        [TenantId] uniqueidentifier NOT NULL,
        CONSTRAINT [PK_StaffBadges] PRIMARY KEY ([Id]),
        CONSTRAINT [FK_StaffBadges_Users_UserId] FOREIGN KEY ([UserId]) REFERENCES [ops].[Users] ([Id])
    );
END;

IF NOT EXISTS (
    SELECT * FROM [ops].[__EFMigrationsHistory]
    WHERE [MigrationId] = N'20261023063259_QuickSignIn'
)
BEGIN
    CREATE TABLE [ops].[StaffPins] (
        [Id] uniqueidentifier NOT NULL,
        [UserId] uniqueidentifier NOT NULL,
        [PinHash] varchar(200) NOT NULL,
        [Failures] int NOT NULL,
        [CreatedUtc] datetimeoffset NOT NULL,
        [LastModifiedUtc] datetimeoffset NULL,
        [TenantId] uniqueidentifier NOT NULL,
        CONSTRAINT [PK_StaffPins] PRIMARY KEY ([Id]),
        CONSTRAINT [FK_StaffPins_Users_UserId] FOREIGN KEY ([UserId]) REFERENCES [ops].[Users] ([Id])
    );
END;

IF NOT EXISTS (
    SELECT * FROM [ops].[__EFMigrationsHistory]
    WHERE [MigrationId] = N'20261023063259_QuickSignIn'
)
BEGIN
    CREATE INDEX [IX_DevicePeople_TenantId] ON [ops].[DevicePeople] ([TenantId]);
END;

IF NOT EXISTS (
    SELECT * FROM [ops].[__EFMigrationsHistory]
    WHERE [MigrationId] = N'20261023063259_QuickSignIn'
)
BEGIN
    CREATE INDEX [IX_DevicePeople_TenantId_DeviceId_LastSignInUtc] ON [ops].[DevicePeople] ([TenantId], [DeviceId], [LastSignInUtc]);
END;

IF NOT EXISTS (
    SELECT * FROM [ops].[__EFMigrationsHistory]
    WHERE [MigrationId] = N'20261023063259_QuickSignIn'
)
BEGIN
    CREATE UNIQUE INDEX [IX_DevicePeople_TenantId_DeviceId_UserId] ON [ops].[DevicePeople] ([TenantId], [DeviceId], [UserId]);
END;

IF NOT EXISTS (
    SELECT * FROM [ops].[__EFMigrationsHistory]
    WHERE [MigrationId] = N'20261023063259_QuickSignIn'
)
BEGIN
    CREATE INDEX [IX_DevicePeople_UserId] ON [ops].[DevicePeople] ([UserId]);
END;

IF NOT EXISTS (
    SELECT * FROM [ops].[__EFMigrationsHistory]
    WHERE [MigrationId] = N'20261023063259_QuickSignIn'
)
BEGIN
    CREATE UNIQUE INDEX [IX_StaffBadges_CodeHash] ON [ops].[StaffBadges] ([CodeHash]);
END;

IF NOT EXISTS (
    SELECT * FROM [ops].[__EFMigrationsHistory]
    WHERE [MigrationId] = N'20261023063259_QuickSignIn'
)
BEGIN
    CREATE INDEX [IX_StaffBadges_TenantId] ON [ops].[StaffBadges] ([TenantId]);
END;

IF NOT EXISTS (
    SELECT * FROM [ops].[__EFMigrationsHistory]
    WHERE [MigrationId] = N'20261023063259_QuickSignIn'
)
BEGIN
    EXEC(N'CREATE UNIQUE INDEX [IX_StaffBadges_TenantId_UserId] ON [ops].[StaffBadges] ([TenantId], [UserId]) WHERE [RevokedUtc] IS NULL');
END;

IF NOT EXISTS (
    SELECT * FROM [ops].[__EFMigrationsHistory]
    WHERE [MigrationId] = N'20261023063259_QuickSignIn'
)
BEGIN
    CREATE INDEX [IX_StaffBadges_UserId] ON [ops].[StaffBadges] ([UserId]);
END;

IF NOT EXISTS (
    SELECT * FROM [ops].[__EFMigrationsHistory]
    WHERE [MigrationId] = N'20261023063259_QuickSignIn'
)
BEGIN
    CREATE INDEX [IX_StaffPins_TenantId] ON [ops].[StaffPins] ([TenantId]);
END;

IF NOT EXISTS (
    SELECT * FROM [ops].[__EFMigrationsHistory]
    WHERE [MigrationId] = N'20261023063259_QuickSignIn'
)
BEGIN
    CREATE UNIQUE INDEX [IX_StaffPins_TenantId_UserId] ON [ops].[StaffPins] ([TenantId], [UserId]);
END;

IF NOT EXISTS (
    SELECT * FROM [ops].[__EFMigrationsHistory]
    WHERE [MigrationId] = N'20261023063259_QuickSignIn'
)
BEGIN
    CREATE INDEX [IX_StaffPins_UserId] ON [ops].[StaffPins] ([UserId]);
END;

IF NOT EXISTS (
    SELECT * FROM [ops].[__EFMigrationsHistory]
    WHERE [MigrationId] = N'20261023063259_QuickSignIn'
)
BEGIN
    INSERT INTO [ops].[__EFMigrationsHistory] ([MigrationId], [ProductVersion])
    VALUES (N'20261023063259_QuickSignIn', N'10.0.15');
END;

COMMIT;
GO

BEGIN TRANSACTION;
IF NOT EXISTS (
    SELECT * FROM [ops].[__EFMigrationsHistory]
    WHERE [MigrationId] = N'20261023065848_DriverApps'
)
BEGIN
    ALTER TABLE [ops].[DeliveryStops] ADD [CodeUnconfirmed] bit NOT NULL DEFAULT CAST(0 AS bit);
END;

IF NOT EXISTS (
    SELECT * FROM [ops].[__EFMigrationsHistory]
    WHERE [MigrationId] = N'20261023065848_DriverApps'
)
BEGIN
    ALTER TABLE [ops].[DeliveryStops] ADD [TrackTokenHash] char(64) NULL;
END;

IF NOT EXISTS (
    SELECT * FROM [ops].[__EFMigrationsHistory]
    WHERE [MigrationId] = N'20261023065848_DriverApps'
)
BEGIN
    CREATE TABLE [ops].[DriverPositions] (
        [Id] uniqueidentifier NOT NULL,
        [RouteId] uniqueidentifier NOT NULL,
        [UserId] uniqueidentifier NOT NULL,
        [Latitude] decimal(9,6) NOT NULL,
        [Longitude] decimal(9,6) NOT NULL,
        [AccuracyMeters] int NOT NULL,
        [TakenUtc] datetimeoffset NOT NULL,
        [CreatedUtc] datetimeoffset NOT NULL,
        [LastModifiedUtc] datetimeoffset NULL,
        [TenantId] uniqueidentifier NOT NULL,
        CONSTRAINT [PK_DriverPositions] PRIMARY KEY ([Id]),
        CONSTRAINT [FK_DriverPositions_DeliveryRoutes_RouteId] FOREIGN KEY ([RouteId]) REFERENCES [ops].[DeliveryRoutes] ([Id]) ON DELETE CASCADE
    );
END;

IF NOT EXISTS (
    SELECT * FROM [ops].[__EFMigrationsHistory]
    WHERE [MigrationId] = N'20261023065848_DriverApps'
)
BEGIN
    EXEC(N'CREATE UNIQUE INDEX [IX_DeliveryStops_TrackTokenHash] ON [ops].[DeliveryStops] ([TrackTokenHash]) WHERE [TrackTokenHash] IS NOT NULL');
END;

IF NOT EXISTS (
    SELECT * FROM [ops].[__EFMigrationsHistory]
    WHERE [MigrationId] = N'20261023065848_DriverApps'
)
BEGIN
    CREATE INDEX [IX_DriverPositions_RouteId] ON [ops].[DriverPositions] ([RouteId]);
END;

IF NOT EXISTS (
    SELECT * FROM [ops].[__EFMigrationsHistory]
    WHERE [MigrationId] = N'20261023065848_DriverApps'
)
BEGIN
    CREATE INDEX [IX_DriverPositions_TakenUtc] ON [ops].[DriverPositions] ([TakenUtc]);
END;

IF NOT EXISTS (
    SELECT * FROM [ops].[__EFMigrationsHistory]
    WHERE [MigrationId] = N'20261023065848_DriverApps'
)
BEGIN
    CREATE INDEX [IX_DriverPositions_TenantId] ON [ops].[DriverPositions] ([TenantId]);
END;

IF NOT EXISTS (
    SELECT * FROM [ops].[__EFMigrationsHistory]
    WHERE [MigrationId] = N'20261023065848_DriverApps'
)
BEGIN
    CREATE INDEX [IX_DriverPositions_TenantId_RouteId_TakenUtc] ON [ops].[DriverPositions] ([TenantId], [RouteId], [TakenUtc]);
END;

IF NOT EXISTS (
    SELECT * FROM [ops].[__EFMigrationsHistory]
    WHERE [MigrationId] = N'20261023065848_DriverApps'
)
BEGIN
    INSERT INTO [ops].[__EFMigrationsHistory] ([MigrationId], [ProductVersion])
    VALUES (N'20261023065848_DriverApps', N'10.0.15');
END;

COMMIT;
GO

BEGIN TRANSACTION;
IF NOT EXISTS (
    SELECT * FROM [ops].[__EFMigrationsHistory]
    WHERE [MigrationId] = N'20261023072347_HandheldsAndPrintHelper'
)
BEGIN
    ALTER TABLE [ops].[PrintAgents] ADD [IsPhone] bit NOT NULL DEFAULT CAST(0 AS bit);
END;

IF NOT EXISTS (
    SELECT * FROM [ops].[__EFMigrationsHistory]
    WHERE [MigrationId] = N'20261023072347_HandheldsAndPrintHelper'
)
BEGIN
    ALTER TABLE [ops].[LabelPrinters] ADD [AgentId] uniqueidentifier NULL;
END;

IF NOT EXISTS (
    SELECT * FROM [ops].[__EFMigrationsHistory]
    WHERE [MigrationId] = N'20261023072347_HandheldsAndPrintHelper'
)
BEGIN
    CREATE TABLE [ops].[PrintPairings] (
        [Id] uniqueidentifier NOT NULL,
        [WarehouseId] uniqueidentifier NOT NULL,
        [CodeHash] char(64) NOT NULL,
        [Name] nvarchar(60) NOT NULL,
        [CreatedByUserId] uniqueidentifier NOT NULL,
        [ExpiresUtc] datetimeoffset NOT NULL,
        [UsedUtc] datetimeoffset NULL,
        [AgentId] uniqueidentifier NULL,
        [RowVersion] rowversion NULL,
        [CreatedUtc] datetimeoffset NOT NULL,
        [LastModifiedUtc] datetimeoffset NULL,
        [TenantId] uniqueidentifier NOT NULL,
        CONSTRAINT [PK_PrintPairings] PRIMARY KEY ([Id]),
        CONSTRAINT [FK_PrintPairings_Warehouses_WarehouseId] FOREIGN KEY ([WarehouseId]) REFERENCES [ops].[Warehouses] ([Id]) ON DELETE NO ACTION
    );
END;

IF NOT EXISTS (
    SELECT * FROM [ops].[__EFMigrationsHistory]
    WHERE [MigrationId] = N'20261023072347_HandheldsAndPrintHelper'
)
BEGIN
    CREATE TABLE [ops].[ShelfCounts] (
        [Id] uniqueidentifier NOT NULL,
        [WarehouseId] uniqueidentifier NOT NULL,
        [LocationId] uniqueidentifier NOT NULL,
        [LocationCode] nvarchar(40) NOT NULL,
        [StartedByUserId] uniqueidentifier NOT NULL,
        [Scanned] varchar(max) NOT NULL,
        [FinishedUtc] datetimeoffset NULL,
        [FinishedByUserId] uniqueidentifier NULL,
        [Found] varchar(max) NULL,
        [Missing] varchar(max) NULL,
        [Extra] varchar(max) NULL,
        [Unknown] varchar(max) NULL,
        [RowVersion] rowversion NULL,
        [CreatedUtc] datetimeoffset NOT NULL,
        [LastModifiedUtc] datetimeoffset NULL,
        [TenantId] uniqueidentifier NOT NULL,
        CONSTRAINT [PK_ShelfCounts] PRIMARY KEY ([Id]),
        CONSTRAINT [FK_ShelfCounts_StorageLocations_LocationId] FOREIGN KEY ([LocationId]) REFERENCES [ops].[StorageLocations] ([Id])
    );
END;

IF NOT EXISTS (
    SELECT * FROM [ops].[__EFMigrationsHistory]
    WHERE [MigrationId] = N'20261023072347_HandheldsAndPrintHelper'
)
BEGIN
    CREATE UNIQUE INDEX [IX_PrintPairings_CodeHash] ON [ops].[PrintPairings] ([CodeHash]);
END;

IF NOT EXISTS (
    SELECT * FROM [ops].[__EFMigrationsHistory]
    WHERE [MigrationId] = N'20261023072347_HandheldsAndPrintHelper'
)
BEGIN
    CREATE INDEX [IX_PrintPairings_TenantId] ON [ops].[PrintPairings] ([TenantId]);
END;

IF NOT EXISTS (
    SELECT * FROM [ops].[__EFMigrationsHistory]
    WHERE [MigrationId] = N'20261023072347_HandheldsAndPrintHelper'
)
BEGIN
    CREATE INDEX [IX_PrintPairings_WarehouseId] ON [ops].[PrintPairings] ([WarehouseId]);
END;

IF NOT EXISTS (
    SELECT * FROM [ops].[__EFMigrationsHistory]
    WHERE [MigrationId] = N'20261023072347_HandheldsAndPrintHelper'
)
BEGIN
    CREATE INDEX [IX_ShelfCounts_LocationId] ON [ops].[ShelfCounts] ([LocationId]);
END;

IF NOT EXISTS (
    SELECT * FROM [ops].[__EFMigrationsHistory]
    WHERE [MigrationId] = N'20261023072347_HandheldsAndPrintHelper'
)
BEGIN
    CREATE INDEX [IX_ShelfCounts_TenantId] ON [ops].[ShelfCounts] ([TenantId]);
END;

IF NOT EXISTS (
    SELECT * FROM [ops].[__EFMigrationsHistory]
    WHERE [MigrationId] = N'20261023072347_HandheldsAndPrintHelper'
)
BEGIN
    EXEC(N'CREATE UNIQUE INDEX [IX_ShelfCounts_TenantId_LocationId] ON [ops].[ShelfCounts] ([TenantId], [LocationId]) WHERE [FinishedUtc] IS NULL');
END;

IF NOT EXISTS (
    SELECT * FROM [ops].[__EFMigrationsHistory]
    WHERE [MigrationId] = N'20261023072347_HandheldsAndPrintHelper'
)
BEGIN
    CREATE INDEX [IX_ShelfCounts_TenantId_WarehouseId_CreatedUtc] ON [ops].[ShelfCounts] ([TenantId], [WarehouseId], [CreatedUtc]);
END;

IF NOT EXISTS (
    SELECT * FROM [ops].[__EFMigrationsHistory]
    WHERE [MigrationId] = N'20261023072347_HandheldsAndPrintHelper'
)
BEGIN
    INSERT INTO [ops].[__EFMigrationsHistory] ([MigrationId], [ProductVersion])
    VALUES (N'20261023072347_HandheldsAndPrintHelper', N'10.0.15');
END;

COMMIT;
GO

BEGIN TRANSACTION;
IF NOT EXISTS (
    SELECT * FROM [ops].[__EFMigrationsHistory]
    WHERE [MigrationId] = N'20261026162448_CustomerHomeAddress'
)
BEGIN
    ALTER TABLE [ops].[Customers] ADD [HomeAddressUtc] datetimeoffset NULL;
END;

IF NOT EXISTS (
    SELECT * FROM [ops].[__EFMigrationsHistory]
    WHERE [MigrationId] = N'20261026162448_CustomerHomeAddress'
)
BEGIN
    ALTER TABLE [ops].[Customers] ADD [Home_City] nvarchar(100) NULL;
END;

IF NOT EXISTS (
    SELECT * FROM [ops].[__EFMigrationsHistory]
    WHERE [MigrationId] = N'20261026162448_CustomerHomeAddress'
)
BEGIN
    ALTER TABLE [ops].[Customers] ADD [Home_CountryCode] char(2) NULL;
END;

IF NOT EXISTS (
    SELECT * FROM [ops].[__EFMigrationsHistory]
    WHERE [MigrationId] = N'20261026162448_CustomerHomeAddress'
)
BEGIN
    ALTER TABLE [ops].[Customers] ADD [Home_Line1] nvarchar(200) NULL;
END;

IF NOT EXISTS (
    SELECT * FROM [ops].[__EFMigrationsHistory]
    WHERE [MigrationId] = N'20261026162448_CustomerHomeAddress'
)
BEGIN
    ALTER TABLE [ops].[Customers] ADD [Home_Line2] nvarchar(200) NULL;
END;

IF NOT EXISTS (
    SELECT * FROM [ops].[__EFMigrationsHistory]
    WHERE [MigrationId] = N'20261026162448_CustomerHomeAddress'
)
BEGIN
    ALTER TABLE [ops].[Customers] ADD [Home_PostalCode] nvarchar(20) NULL;
END;

IF NOT EXISTS (
    SELECT * FROM [ops].[__EFMigrationsHistory]
    WHERE [MigrationId] = N'20261026162448_CustomerHomeAddress'
)
BEGIN
    ALTER TABLE [ops].[Customers] ADD [Home_Region] nvarchar(100) NULL;
END;

IF NOT EXISTS (
    SELECT * FROM [ops].[__EFMigrationsHistory]
    WHERE [MigrationId] = N'20261026162448_CustomerHomeAddress'
)
BEGIN
    INSERT INTO [ops].[__EFMigrationsHistory] ([MigrationId], [ProductVersion])
    VALUES (N'20261026162448_CustomerHomeAddress', N'10.0.15');
END;

COMMIT;
GO

BEGIN TRANSACTION;
IF NOT EXISTS (
    SELECT * FROM [ops].[__EFMigrationsHistory]
    WHERE [MigrationId] = N'20261027000740_SplitCardPayments'
)
BEGIN
    ALTER TABLE [ops].[CardCharges] ADD [OtherTenders] nvarchar(max) NULL;
END;

IF NOT EXISTS (
    SELECT * FROM [ops].[__EFMigrationsHistory]
    WHERE [MigrationId] = N'20261027000740_SplitCardPayments'
)
BEGIN
    ALTER TABLE [ops].[CardCharges] ADD [ZelleTermsAccepted] bit NOT NULL DEFAULT CAST(0 AS bit);
END;

IF NOT EXISTS (
    SELECT * FROM [ops].[__EFMigrationsHistory]
    WHERE [MigrationId] = N'20261027000740_SplitCardPayments'
)
BEGIN
    INSERT INTO [ops].[__EFMigrationsHistory] ([MigrationId], [ProductVersion])
    VALUES (N'20261027000740_SplitCardPayments', N'10.0.15');
END;

COMMIT;
GO

BEGIN TRANSACTION;
IF NOT EXISTS (
    SELECT * FROM [ops].[__EFMigrationsHistory]
    WHERE [MigrationId] = N'20261027063419_IdleSettings'
)
BEGIN
    ALTER TABLE [ops].[TenantSettings] ADD [CustomerIdleMinutes] int NOT NULL DEFAULT 60;
END;

IF NOT EXISTS (
    SELECT * FROM [ops].[__EFMigrationsHistory]
    WHERE [MigrationId] = N'20261027063419_IdleSettings'
)
BEGIN
    ALTER TABLE [ops].[TenantSettings] ADD [IdleWarnMinutes] int NOT NULL DEFAULT 2;
END;

IF NOT EXISTS (
    SELECT * FROM [ops].[__EFMigrationsHistory]
    WHERE [MigrationId] = N'20261027063419_IdleSettings'
)
BEGIN
    ALTER TABLE [ops].[TenantSettings] ADD [StaffIdleMinutes] int NOT NULL DEFAULT 15;
END;

IF NOT EXISTS (
    SELECT * FROM [ops].[__EFMigrationsHistory]
    WHERE [MigrationId] = N'20261027063419_IdleSettings'
)
BEGIN
    INSERT INTO [ops].[__EFMigrationsHistory] ([MigrationId], [ProductVersion])
    VALUES (N'20261027063419_IdleSettings', N'10.0.15');
END;

COMMIT;
GO

BEGIN TRANSACTION;
IF NOT EXISTS (
    SELECT * FROM [ops].[__EFMigrationsHistory]
    WHERE [MigrationId] = N'20261027074148_PortalPayments'
)
BEGIN
    ALTER TABLE [ops].[TenantSettings] ADD [BankTransferInstructionsEn] nvarchar(max) NULL;
END;

IF NOT EXISTS (
    SELECT * FROM [ops].[__EFMigrationsHistory]
    WHERE [MigrationId] = N'20261027074148_PortalPayments'
)
BEGIN
    ALTER TABLE [ops].[TenantSettings] ADD [BankTransferInstructionsEs] nvarchar(max) NULL;
END;

IF NOT EXISTS (
    SELECT * FROM [ops].[__EFMigrationsHistory]
    WHERE [MigrationId] = N'20261027074148_PortalPayments'
)
BEGIN
    ALTER TABLE [ops].[TenantSettings] ADD [BankTransferInstructionsFr] nvarchar(max) NULL;
END;

IF NOT EXISTS (
    SELECT * FROM [ops].[__EFMigrationsHistory]
    WHERE [MigrationId] = N'20261027074148_PortalPayments'
)
BEGIN
    ALTER TABLE [ops].[TenantSettings] ADD [PortalBankTransfer] bit NOT NULL DEFAULT CAST(0 AS bit);
END;

IF NOT EXISTS (
    SELECT * FROM [ops].[__EFMigrationsHistory]
    WHERE [MigrationId] = N'20261027074148_PortalPayments'
)
BEGIN
    ALTER TABLE [ops].[TenantSettings] ADD [PortalCard] bit NOT NULL DEFAULT CAST(0 AS bit);
END;

IF NOT EXISTS (
    SELECT * FROM [ops].[__EFMigrationsHistory]
    WHERE [MigrationId] = N'20261027074148_PortalPayments'
)
BEGIN
    ALTER TABLE [ops].[TenantSettings] ADD [PortalZelle] bit NOT NULL DEFAULT CAST(0 AS bit);
END;

IF NOT EXISTS (
    SELECT * FROM [ops].[__EFMigrationsHistory]
    WHERE [MigrationId] = N'20261027074148_PortalPayments'
)
BEGIN
    EXEC(N'UPDATE [ops].[TenantSettings] SET [PortalCard] = [AcceptCard];');
END;

IF NOT EXISTS (
    SELECT * FROM [ops].[__EFMigrationsHistory]
    WHERE [MigrationId] = N'20261027074148_PortalPayments'
)
BEGIN
    INSERT INTO [ops].[__EFMigrationsHistory] ([MigrationId], [ProductVersion])
    VALUES (N'20261027074148_PortalPayments', N'10.0.15');
END;

COMMIT;
GO

BEGIN TRANSACTION;
IF NOT EXISTS (
    SELECT * FROM [ops].[__EFMigrationsHistory]
    WHERE [MigrationId] = N'20261027153627_CustomerWelcomeTour'
)
BEGIN
    ALTER TABLE [ops].[Customers] ADD [WelcomeTourDismissedUtc] datetimeoffset NULL;
END;

IF NOT EXISTS (
    SELECT * FROM [ops].[__EFMigrationsHistory]
    WHERE [MigrationId] = N'20261027153627_CustomerWelcomeTour'
)
BEGIN
    EXEC(N'UPDATE [ops].[Customers] SET [WelcomeTourDismissedUtc] = SYSUTCDATETIME();');
END;

IF NOT EXISTS (
    SELECT * FROM [ops].[__EFMigrationsHistory]
    WHERE [MigrationId] = N'20261027153627_CustomerWelcomeTour'
)
BEGIN
    INSERT INTO [ops].[__EFMigrationsHistory] ([MigrationId], [ProductVersion])
    VALUES (N'20261027153627_CustomerWelcomeTour', N'10.0.15');
END;

COMMIT;
GO

BEGIN TRANSACTION;
IF NOT EXISTS (
    SELECT * FROM [ops].[__EFMigrationsHistory]
    WHERE [MigrationId] = N'20261029010912_TrackingAndDocumentLogo'
)
BEGIN
    ALTER TABLE [ops].[TenantSettings] ADD [DocumentLogoByUserId] uniqueidentifier NULL;
END;

IF NOT EXISTS (
    SELECT * FROM [ops].[__EFMigrationsHistory]
    WHERE [MigrationId] = N'20261029010912_TrackingAndDocumentLogo'
)
BEGIN
    ALTER TABLE [ops].[TenantSettings] ADD [DocumentLogoImageId] uniqueidentifier NULL;
END;

IF NOT EXISTS (
    SELECT * FROM [ops].[__EFMigrationsHistory]
    WHERE [MigrationId] = N'20261029010912_TrackingAndDocumentLogo'
)
BEGIN
    ALTER TABLE [ops].[TenantSettings] ADD [DocumentLogoUtc] datetimeoffset NULL;
END;

IF NOT EXISTS (
    SELECT * FROM [ops].[__EFMigrationsHistory]
    WHERE [MigrationId] = N'20261029010912_TrackingAndDocumentLogo'
)
BEGIN
    ALTER TABLE [ops].[TenantSettings] ADD [LabelLogoImageId] uniqueidentifier NULL;
END;

IF NOT EXISTS (
    SELECT * FROM [ops].[__EFMigrationsHistory]
    WHERE [MigrationId] = N'20261029010912_TrackingAndDocumentLogo'
)
BEGIN
    ALTER TABLE [ops].[TenantSettings] ADD [TrackingPrefix] varchar(2) NOT NULL DEFAULT 'VX';
END;

IF NOT EXISTS (
    SELECT * FROM [ops].[__EFMigrationsHistory]
    WHERE [MigrationId] = N'20261029010912_TrackingAndDocumentLogo'
)
BEGIN
    ALTER TABLE [ops].[Shipments] ADD [TrackingNumber] varchar(13) NULL;
END;

IF NOT EXISTS (
    SELECT * FROM [ops].[__EFMigrationsHistory]
    WHERE [MigrationId] = N'20261029010912_TrackingAndDocumentLogo'
)
BEGIN
    ALTER TABLE [ops].[Shipments] ADD [TrackingNumberUtc] datetimeoffset NULL;
END;

IF NOT EXISTS (
    SELECT * FROM [ops].[__EFMigrationsHistory]
    WHERE [MigrationId] = N'20261029010912_TrackingAndDocumentLogo'
)
BEGIN
    EXEC(N'CREATE UNIQUE INDEX [IX_Shipments_TrackingNumber] ON [ops].[Shipments] ([TrackingNumber]) WHERE [TrackingNumber] IS NOT NULL');
END;

IF NOT EXISTS (
    SELECT * FROM [ops].[__EFMigrationsHistory]
    WHERE [MigrationId] = N'20261029010912_TrackingAndDocumentLogo'
)
BEGIN
    INSERT INTO [ops].[__EFMigrationsHistory] ([MigrationId], [ProductVersion])
    VALUES (N'20261029010912_TrackingAndDocumentLogo', N'10.0.15');
END;

COMMIT;
GO

BEGIN TRANSACTION;
IF NOT EXISTS (
    SELECT * FROM [ops].[__EFMigrationsHistory]
    WHERE [MigrationId] = N'20261029133425_BranchesAsCountries'
)
BEGIN
    DECLARE @var25 nvarchar(max);
    SELECT @var25 = QUOTENAME([d].[name])
    FROM [sys].[default_constraints] [d]
    INNER JOIN [sys].[columns] [c] ON [d].[parent_column_id] = [c].[column_id] AND [d].[parent_object_id] = [c].[object_id]
    WHERE ([d].[parent_object_id] = OBJECT_ID(N'[ops].[Branches]') AND [c].[name] = N'Side');
    IF @var25 IS NOT NULL EXEC(N'ALTER TABLE [ops].[Branches] DROP CONSTRAINT ' + @var25 + ';');
    ALTER TABLE [ops].[Branches] DROP COLUMN [Side];
END;

IF NOT EXISTS (
    SELECT * FROM [ops].[__EFMigrationsHistory]
    WHERE [MigrationId] = N'20261029133425_BranchesAsCountries'
)
BEGIN
    ALTER TABLE [ops].[Roles] ADD [TemplateKey] varchar(40) NULL;
END;

IF NOT EXISTS (
    SELECT * FROM [ops].[__EFMigrationsHistory]
    WHERE [MigrationId] = N'20261029133425_BranchesAsCountries'
)
BEGIN
    DECLARE @var26 nvarchar(max);
    SELECT @var26 = QUOTENAME([d].[name])
    FROM [sys].[default_constraints] [d]
    INNER JOIN [sys].[columns] [c] ON [d].[parent_column_id] = [c].[column_id] AND [d].[parent_object_id] = [c].[object_id]
    WHERE ([d].[parent_object_id] = OBJECT_ID(N'[ops].[Branches]') AND [c].[name] = N'Address_Line1');
    IF @var26 IS NOT NULL EXEC(N'ALTER TABLE [ops].[Branches] DROP CONSTRAINT ' + @var26 + ';');
    ALTER TABLE [ops].[Branches] ALTER COLUMN [Address_Line1] nvarchar(200) NULL;
END;

IF NOT EXISTS (
    SELECT * FROM [ops].[__EFMigrationsHistory]
    WHERE [MigrationId] = N'20261029133425_BranchesAsCountries'
)
BEGIN
    DECLARE @var27 nvarchar(max);
    SELECT @var27 = QUOTENAME([d].[name])
    FROM [sys].[default_constraints] [d]
    INNER JOIN [sys].[columns] [c] ON [d].[parent_column_id] = [c].[column_id] AND [d].[parent_object_id] = [c].[object_id]
    WHERE ([d].[parent_object_id] = OBJECT_ID(N'[ops].[Branches]') AND [c].[name] = N'Address_CountryCode');
    IF @var27 IS NOT NULL EXEC(N'ALTER TABLE [ops].[Branches] DROP CONSTRAINT ' + @var27 + ';');
    ALTER TABLE [ops].[Branches] ALTER COLUMN [Address_CountryCode] char(2) NULL;
END;

IF NOT EXISTS (
    SELECT * FROM [ops].[__EFMigrationsHistory]
    WHERE [MigrationId] = N'20261029133425_BranchesAsCountries'
)
BEGIN
    DECLARE @var28 nvarchar(max);
    SELECT @var28 = QUOTENAME([d].[name])
    FROM [sys].[default_constraints] [d]
    INNER JOIN [sys].[columns] [c] ON [d].[parent_column_id] = [c].[column_id] AND [d].[parent_object_id] = [c].[object_id]
    WHERE ([d].[parent_object_id] = OBJECT_ID(N'[ops].[Branches]') AND [c].[name] = N'Address_City');
    IF @var28 IS NOT NULL EXEC(N'ALTER TABLE [ops].[Branches] DROP CONSTRAINT ' + @var28 + ';');
    ALTER TABLE [ops].[Branches] ALTER COLUMN [Address_City] nvarchar(100) NULL;
END;

IF NOT EXISTS (
    SELECT * FROM [ops].[__EFMigrationsHistory]
    WHERE [MigrationId] = N'20261029133425_BranchesAsCountries'
)
BEGIN
    ALTER TABLE [ops].[Branches] ADD [CountryCode] char(2) NOT NULL DEFAULT '';
END;

IF NOT EXISTS (
    SELECT * FROM [ops].[__EFMigrationsHistory]
    WHERE [MigrationId] = N'20261029133425_BranchesAsCountries'
)
BEGIN
    EXEC(N'UPDATE [ops].[Branches] SET [CountryCode] = [Address_CountryCode] WHERE [CountryCode] = N'''' AND [Address_CountryCode] IS NOT NULL');
END;

IF NOT EXISTS (
    SELECT * FROM [ops].[__EFMigrationsHistory]
    WHERE [MigrationId] = N'20261029133425_BranchesAsCountries'
)
BEGIN
    ALTER TABLE [ops].[Branches] ADD [LegalName] nvarchar(200) NULL;
END;

IF NOT EXISTS (
    SELECT * FROM [ops].[__EFMigrationsHistory]
    WHERE [MigrationId] = N'20261029133425_BranchesAsCountries'
)
BEGIN
    ALTER TABLE [ops].[Branches] ADD [LegalNotes] nvarchar(500) NULL;
END;

IF NOT EXISTS (
    SELECT * FROM [ops].[__EFMigrationsHistory]
    WHERE [MigrationId] = N'20261029133425_BranchesAsCountries'
)
BEGIN
    ALTER TABLE [ops].[Branches] ADD [TaxNumber] nvarchar(50) NULL;
END;

IF NOT EXISTS (
    SELECT * FROM [ops].[__EFMigrationsHistory]
    WHERE [MigrationId] = N'20261029133425_BranchesAsCountries'
)
BEGIN
    INSERT INTO [ops].[__EFMigrationsHistory] ([MigrationId], [ProductVersion])
    VALUES (N'20261029133425_BranchesAsCountries', N'10.0.15');
END;

COMMIT;
GO

BEGIN TRANSACTION;
IF NOT EXISTS (
    SELECT * FROM [ops].[__EFMigrationsHistory]
    WHERE [MigrationId] = N'20261029143748_CustomerLookup'
)
BEGIN
    UPDATE [ops].[Roles]
    SET [Permissions] = REPLACE([Permissions], N'ops.customers.view', N'ops.customers.view;ops.customers.lookup')
    WHERE [IsAdministrator] = 0
      AND (N';' + [Permissions] + N';') LIKE N'%;ops.customers.view;%'
      AND (N';' + [Permissions] + N';') NOT LIKE N'%;ops.customers.lookup;%';
END;

IF NOT EXISTS (
    SELECT * FROM [ops].[__EFMigrationsHistory]
    WHERE [MigrationId] = N'20261029143748_CustomerLookup'
)
BEGIN
    INSERT INTO [ops].[__EFMigrationsHistory] ([MigrationId], [ProductVersion])
    VALUES (N'20261029143748_CustomerLookup', N'10.0.15');
END;

COMMIT;
GO

BEGIN TRANSACTION;
IF NOT EXISTS (
    SELECT * FROM [ops].[__EFMigrationsHistory]
    WHERE [MigrationId] = N'20261029185152_SupportAgents'
)
BEGIN
    ALTER TABLE [ops].[Users] ADD [IsOutside] bit NOT NULL DEFAULT CAST(0 AS bit);
END;

IF NOT EXISTS (
    SELECT * FROM [ops].[__EFMigrationsHistory]
    WHERE [MigrationId] = N'20261029185152_SupportAgents'
)
BEGIN
    ALTER TABLE [ops].[Users] ADD [OutsideDays] int NOT NULL DEFAULT 0;
END;

IF NOT EXISTS (
    SELECT * FROM [ops].[__EFMigrationsHistory]
    WHERE [MigrationId] = N'20261029185152_SupportAgents'
)
BEGIN
    ALTER TABLE [ops].[Users] ADD [OutsideEndsOn] date NULL;
END;

IF NOT EXISTS (
    SELECT * FROM [ops].[__EFMigrationsHistory]
    WHERE [MigrationId] = N'20261029185152_SupportAgents'
)
BEGIN
    ALTER TABLE [ops].[Users] ADD [OutsideFromMinute] int NULL;
END;

IF NOT EXISTS (
    SELECT * FROM [ops].[__EFMigrationsHistory]
    WHERE [MigrationId] = N'20261029185152_SupportAgents'
)
BEGIN
    ALTER TABLE [ops].[Users] ADD [OutsideToMinute] int NULL;
END;

IF NOT EXISTS (
    SELECT * FROM [ops].[__EFMigrationsHistory]
    WHERE [MigrationId] = N'20261029185152_SupportAgents'
)
BEGIN
    CREATE TABLE [ops].[SupportRequests] (
        [Id] uniqueidentifier NOT NULL,
        [CustomerId] uniqueidentifier NOT NULL,
        [ShipmentId] uniqueidentifier NULL,
        [ParcelId] uniqueidentifier NULL,
        [Reference] varchar(60) NOT NULL,
        [AgentUserId] uniqueidentifier NOT NULL,
        [Text] nvarchar(1000) NOT NULL,
        [Status] int NOT NULL,
        [DoneByUserId] uniqueidentifier NULL,
        [DoneUtc] datetimeoffset NULL,
        [DoneNote] nvarchar(1000) NULL,
        [RowVersion] rowversion NULL,
        [CreatedUtc] datetimeoffset NOT NULL,
        [LastModifiedUtc] datetimeoffset NULL,
        [TenantId] uniqueidentifier NOT NULL,
        CONSTRAINT [PK_SupportRequests] PRIMARY KEY ([Id]),
        CONSTRAINT [FK_SupportRequests_Customers_CustomerId] FOREIGN KEY ([CustomerId]) REFERENCES [ops].[Customers] ([Id]) ON DELETE NO ACTION,
        CONSTRAINT [FK_SupportRequests_Users_AgentUserId] FOREIGN KEY ([AgentUserId]) REFERENCES [ops].[Users] ([Id]) ON DELETE NO ACTION
    );
END;

IF NOT EXISTS (
    SELECT * FROM [ops].[__EFMigrationsHistory]
    WHERE [MigrationId] = N'20261029185152_SupportAgents'
)
BEGIN
    CREATE INDEX [IX_SupportRequests_AgentUserId] ON [ops].[SupportRequests] ([AgentUserId]);
END;

IF NOT EXISTS (
    SELECT * FROM [ops].[__EFMigrationsHistory]
    WHERE [MigrationId] = N'20261029185152_SupportAgents'
)
BEGIN
    CREATE INDEX [IX_SupportRequests_CustomerId] ON [ops].[SupportRequests] ([CustomerId]);
END;

IF NOT EXISTS (
    SELECT * FROM [ops].[__EFMigrationsHistory]
    WHERE [MigrationId] = N'20261029185152_SupportAgents'
)
BEGIN
    CREATE INDEX [IX_SupportRequests_TenantId] ON [ops].[SupportRequests] ([TenantId]);
END;

IF NOT EXISTS (
    SELECT * FROM [ops].[__EFMigrationsHistory]
    WHERE [MigrationId] = N'20261029185152_SupportAgents'
)
BEGIN
    CREATE INDEX [IX_SupportRequests_TenantId_Status_CreatedUtc] ON [ops].[SupportRequests] ([TenantId], [Status], [CreatedUtc]);
END;

IF NOT EXISTS (
    SELECT * FROM [ops].[__EFMigrationsHistory]
    WHERE [MigrationId] = N'20261029185152_SupportAgents'
)
BEGIN
    INSERT INTO [ops].[__EFMigrationsHistory] ([MigrationId], [ProductVersion])
    VALUES (N'20261029185152_SupportAgents', N'10.0.15');
END;

COMMIT;
GO

BEGIN TRANSACTION;
IF NOT EXISTS (
    SELECT * FROM [ops].[__EFMigrationsHistory]
    WHERE [MigrationId] = N'20261029221707_TicketDesk'
)
BEGIN
    DROP INDEX [IX_Tickets_TenantId_CustomerId_TrackingNumber] ON [ops].[Tickets];
END;

IF NOT EXISTS (
    SELECT * FROM [ops].[__EFMigrationsHistory]
    WHERE [MigrationId] = N'20261029221707_TicketDesk'
)
BEGIN
    ALTER TABLE [ops].[Tickets] ADD [AgentUserId] uniqueidentifier NULL;
END;

IF NOT EXISTS (
    SELECT * FROM [ops].[__EFMigrationsHistory]
    WHERE [MigrationId] = N'20261029221707_TicketDesk'
)
BEGIN
    ALTER TABLE [ops].[Tickets] ADD [EscalationsSent] int NOT NULL DEFAULT 0;
END;

IF NOT EXISTS (
    SELECT * FROM [ops].[__EFMigrationsHistory]
    WHERE [MigrationId] = N'20261029221707_TicketDesk'
)
BEGIN
    ALTER TABLE [ops].[Tickets] ADD [OpenedBy] int NOT NULL DEFAULT 0;
END;

IF NOT EXISTS (
    SELECT * FROM [ops].[__EFMigrationsHistory]
    WHERE [MigrationId] = N'20261029221707_TicketDesk'
)
BEGIN
    ALTER TABLE [ops].[Tickets] ADD [ShipmentId] uniqueidentifier NULL;
END;

IF NOT EXISTS (
    SELECT * FROM [ops].[__EFMigrationsHistory]
    WHERE [MigrationId] = N'20261029221707_TicketDesk'
)
BEGIN
    ALTER TABLE [ops].[Tickets] ADD [TakenByUserId] uniqueidentifier NULL;
END;

IF NOT EXISTS (
    SELECT * FROM [ops].[__EFMigrationsHistory]
    WHERE [MigrationId] = N'20261029221707_TicketDesk'
)
BEGIN
    ALTER TABLE [ops].[Tickets] ADD [TakenUtc] datetimeoffset NULL;
END;

IF NOT EXISTS (
    SELECT * FROM [ops].[__EFMigrationsHistory]
    WHERE [MigrationId] = N'20261029221707_TicketDesk'
)
BEGIN
    ALTER TABLE [ops].[Tickets] ADD [Topic] int NOT NULL DEFAULT 0;
END;

IF NOT EXISTS (
    SELECT * FROM [ops].[__EFMigrationsHistory]
    WHERE [MigrationId] = N'20261029221707_TicketDesk'
)
BEGIN
    ALTER TABLE [ops].[TenantSettings] ADD [TicketResolveDays] int NOT NULL DEFAULT 3;
END;

IF NOT EXISTS (
    SELECT * FROM [ops].[__EFMigrationsHistory]
    WHERE [MigrationId] = N'20261029221707_TicketDesk'
)
BEGIN
    ALTER TABLE [ops].[TenantSettings] ADD [TicketTakeHours] int NOT NULL DEFAULT 4;
END;

IF NOT EXISTS (
    SELECT * FROM [ops].[__EFMigrationsHistory]
    WHERE [MigrationId] = N'20261029221707_TicketDesk'
)
BEGIN
    EXEC(N'CREATE UNIQUE INDEX [IX_Tickets_TenantId_CustomerId_TrackingNumber] ON [ops].[Tickets] ([TenantId], [CustomerId], [TrackingNumber]) WHERE [Status] <> 3 AND [OpenedBy] = 0');
END;

IF NOT EXISTS (
    SELECT * FROM [ops].[__EFMigrationsHistory]
    WHERE [MigrationId] = N'20261029221707_TicketDesk'
)
BEGIN
    CREATE INDEX [IX_Tickets_TenantId_Topic_Status_CreatedUtc] ON [ops].[Tickets] ([TenantId], [Topic], [Status], [CreatedUtc]);
END;

IF NOT EXISTS (
    SELECT * FROM [ops].[__EFMigrationsHistory]
    WHERE [MigrationId] = N'20261029221707_TicketDesk'
)
BEGIN
    EXEC(N'
    INSERT INTO [ops].[Tickets] ([Id], [TenantId], [CustomerId], [WarehouseId], [Status], [Carrier], [TrackingNumber], [Contents], [ParcelId], [ResolvedUtc],
        [Messages], [CreatedUtc], [LastModifiedUtc], [Topic], [OpenedBy], [AgentUserId], [ShipmentId], [TakenByUserId], [TakenUtc], [EscalationsSent])
    SELECT r.[Id], r.[TenantId], r.[CustomerId], COALESCE(p.[WarehouseId], s.[DestinationWarehouseId], s.[OriginWarehouseId]),
        CASE WHEN r.[Status] = 2 THEN 3 ELSE 1 END, N'''', LEFT(r.[Reference], 40), N'''', r.[ParcelId], r.[DoneUtc],
        (SELECT m.[FromStaff], m.[UserId], m.[Text], m.[SentUtc]
         FROM (SELECT CAST(1 AS bit) AS [FromStaff], r.[AgentUserId] AS [UserId], r.[Text] AS [Text], r.[CreatedUtc] AS [SentUtc]
               UNION ALL
               SELECT CAST(1 AS bit), r.[DoneByUserId], r.[DoneNote], r.[DoneUtc] WHERE r.[DoneNote] IS NOT NULL AND r.[DoneUtc] IS NOT NULL) AS m
         ORDER BY m.[SentUtc] FOR JSON PATH),
        r.[CreatedUtc], r.[LastModifiedUtc], 4, 1, r.[AgentUserId], r.[ShipmentId], r.[DoneByUserId], r.[DoneUtc], 0
    FROM [ops].[SupportRequests] r
    LEFT JOIN [ops].[Parcels] p ON p.[Id] = r.[ParcelId]
    LEFT JOIN [ops].[Shipments] s ON s.[Id] = r.[ShipmentId]
    WHERE COALESCE(p.[WarehouseId], s.[DestinationWarehouseId], s.[OriginWarehouseId]) IS NOT NULL
        AND NOT EXISTS (SELECT 1 FROM [ops].[Tickets] t WHERE t.[Id] = r.[Id])')
END;

IF NOT EXISTS (
    SELECT * FROM [ops].[__EFMigrationsHistory]
    WHERE [MigrationId] = N'20261029221707_TicketDesk'
)
BEGIN
    DROP TABLE [ops].[SupportRequests];
END;

IF NOT EXISTS (
    SELECT * FROM [ops].[__EFMigrationsHistory]
    WHERE [MigrationId] = N'20261029221707_TicketDesk'
)
BEGIN
    INSERT INTO [ops].[__EFMigrationsHistory] ([MigrationId], [ProductVersion])
    VALUES (N'20261029221707_TicketDesk', N'10.0.15');
END;

COMMIT;
GO

BEGIN TRANSACTION;
IF NOT EXISTS (
    SELECT * FROM [ops].[__EFMigrationsHistory]
    WHERE [MigrationId] = N'20261030002317_WebsiteThemes'
)
BEGIN
    ALTER TABLE [ops].[TenantBrands] ADD [Draft_AirImageId] uniqueidentifier NULL;
END;

IF NOT EXISTS (
    SELECT * FROM [ops].[__EFMigrationsHistory]
    WHERE [MigrationId] = N'20261030002317_WebsiteThemes'
)
BEGIN
    ALTER TABLE [ops].[TenantBrands] ADD [Draft_Font] int NOT NULL DEFAULT 0;
END;

IF NOT EXISTS (
    SELECT * FROM [ops].[__EFMigrationsHistory]
    WHERE [MigrationId] = N'20261030002317_WebsiteThemes'
)
BEGIN
    ALTER TABLE [ops].[TenantBrands] ADD [Draft_SeaImageId] uniqueidentifier NULL;
END;

IF NOT EXISTS (
    SELECT * FROM [ops].[__EFMigrationsHistory]
    WHERE [MigrationId] = N'20261030002317_WebsiteThemes'
)
BEGIN
    ALTER TABLE [ops].[TenantBrands] ADD [Draft_Theme] int NOT NULL DEFAULT 0;
END;

IF NOT EXISTS (
    SELECT * FROM [ops].[__EFMigrationsHistory]
    WHERE [MigrationId] = N'20261030002317_WebsiteThemes'
)
BEGIN
    ALTER TABLE [ops].[TenantBrands] ADD [Published_AirImageId] uniqueidentifier NULL;
END;

IF NOT EXISTS (
    SELECT * FROM [ops].[__EFMigrationsHistory]
    WHERE [MigrationId] = N'20261030002317_WebsiteThemes'
)
BEGIN
    ALTER TABLE [ops].[TenantBrands] ADD [Published_Font] int NOT NULL DEFAULT 0;
END;

IF NOT EXISTS (
    SELECT * FROM [ops].[__EFMigrationsHistory]
    WHERE [MigrationId] = N'20261030002317_WebsiteThemes'
)
BEGIN
    ALTER TABLE [ops].[TenantBrands] ADD [Published_SeaImageId] uniqueidentifier NULL;
END;

IF NOT EXISTS (
    SELECT * FROM [ops].[__EFMigrationsHistory]
    WHERE [MigrationId] = N'20261030002317_WebsiteThemes'
)
BEGIN
    ALTER TABLE [ops].[TenantBrands] ADD [Published_Theme] int NOT NULL DEFAULT 0;
END;

IF NOT EXISTS (
    SELECT * FROM [ops].[__EFMigrationsHistory]
    WHERE [MigrationId] = N'20261030002317_WebsiteThemes'
)
BEGIN
    INSERT INTO [ops].[__EFMigrationsHistory] ([MigrationId], [ProductVersion])
    VALUES (N'20261030002317_WebsiteThemes', N'10.0.15');
END;

COMMIT;
GO

BEGIN TRANSACTION;
IF NOT EXISTS (
    SELECT * FROM [ops].[__EFMigrationsHistory]
    WHERE [MigrationId] = N'20261030041401_ShipmentCap'
)
BEGIN
    ALTER TABLE [ops].[TenantSettings] ADD [ShipmentCapNoticeLevel] int NOT NULL DEFAULT 0;
END;

IF NOT EXISTS (
    SELECT * FROM [ops].[__EFMigrationsHistory]
    WHERE [MigrationId] = N'20261030041401_ShipmentCap'
)
BEGIN
    ALTER TABLE [ops].[TenantSettings] ADD [ShipmentCapNoticeMonth] varchar(7) NULL;
END;

IF NOT EXISTS (
    SELECT * FROM [ops].[__EFMigrationsHistory]
    WHERE [MigrationId] = N'20261030041401_ShipmentCap'
)
BEGIN
    ALTER TABLE [ops].[TenantSettings] ADD [ShipmentGraceMonth] varchar(7) NULL;
END;

IF NOT EXISTS (
    SELECT * FROM [ops].[__EFMigrationsHistory]
    WHERE [MigrationId] = N'20261030041401_ShipmentCap'
)
BEGIN
    INSERT INTO [ops].[__EFMigrationsHistory] ([MigrationId], [ProductVersion])
    VALUES (N'20261030041401_ShipmentCap', N'10.0.15');
END;

COMMIT;
GO

BEGIN TRANSACTION;
IF NOT EXISTS (
    SELECT * FROM [ops].[__EFMigrationsHistory]
    WHERE [MigrationId] = N'20261030145548_LandingMarketing'
)
BEGIN
    ALTER TABLE [ops].[TenantBrands] ADD [Draft_ShowDelivered] bit NOT NULL DEFAULT CAST(1 AS bit);
END;

IF NOT EXISTS (
    SELECT * FROM [ops].[__EFMigrationsHistory]
    WHERE [MigrationId] = N'20261030145548_LandingMarketing'
)
BEGIN
    ALTER TABLE [ops].[TenantBrands] ADD [Draft_ShowRates] bit NOT NULL DEFAULT CAST(1 AS bit);
END;

IF NOT EXISTS (
    SELECT * FROM [ops].[__EFMigrationsHistory]
    WHERE [MigrationId] = N'20261030145548_LandingMarketing'
)
BEGIN
    ALTER TABLE [ops].[TenantBrands] ADD [Draft_ShowTestimonials] bit NOT NULL DEFAULT CAST(1 AS bit);
END;

IF NOT EXISTS (
    SELECT * FROM [ops].[__EFMigrationsHistory]
    WHERE [MigrationId] = N'20261030145548_LandingMarketing'
)
BEGIN
    ALTER TABLE [ops].[TenantBrands] ADD [Published_ShowDelivered] bit NOT NULL DEFAULT CAST(1 AS bit);
END;

IF NOT EXISTS (
    SELECT * FROM [ops].[__EFMigrationsHistory]
    WHERE [MigrationId] = N'20261030145548_LandingMarketing'
)
BEGIN
    ALTER TABLE [ops].[TenantBrands] ADD [Published_ShowRates] bit NOT NULL DEFAULT CAST(1 AS bit);
END;

IF NOT EXISTS (
    SELECT * FROM [ops].[__EFMigrationsHistory]
    WHERE [MigrationId] = N'20261030145548_LandingMarketing'
)
BEGIN
    ALTER TABLE [ops].[TenantBrands] ADD [Published_ShowTestimonials] bit NOT NULL DEFAULT CAST(1 AS bit);
END;

IF NOT EXISTS (
    SELECT * FROM [ops].[__EFMigrationsHistory]
    WHERE [MigrationId] = N'20261030145548_LandingMarketing'
)
BEGIN
    CREATE TABLE [ops].[SiteTestimonials] (
        [Id] uniqueidentifier NOT NULL,
        [Name] nvarchar(80) NOT NULL,
        [Place] nvarchar(80) NULL,
        [Quote] nvarchar(400) NOT NULL,
        [Rating] int NULL,
        [Source] nvarchar(40) NULL,
        [ConsentRecordedByUserId] uniqueidentifier NOT NULL,
        [ConsentRecordedUtc] datetimeoffset NOT NULL,
        [Shown] bit NOT NULL,
        [SortOrder] int NOT NULL,
        [CreatedUtc] datetimeoffset NOT NULL,
        [LastModifiedUtc] datetimeoffset NULL,
        [TenantId] uniqueidentifier NOT NULL,
        CONSTRAINT [PK_SiteTestimonials] PRIMARY KEY ([Id])
    );
END;

IF NOT EXISTS (
    SELECT * FROM [ops].[__EFMigrationsHistory]
    WHERE [MigrationId] = N'20261030145548_LandingMarketing'
)
BEGIN
    CREATE INDEX [IX_SiteTestimonials_TenantId] ON [ops].[SiteTestimonials] ([TenantId]);
END;

IF NOT EXISTS (
    SELECT * FROM [ops].[__EFMigrationsHistory]
    WHERE [MigrationId] = N'20261030145548_LandingMarketing'
)
BEGIN
    CREATE INDEX [IX_SiteTestimonials_TenantId_SortOrder] ON [ops].[SiteTestimonials] ([TenantId], [SortOrder]);
END;

IF NOT EXISTS (
    SELECT * FROM [ops].[__EFMigrationsHistory]
    WHERE [MigrationId] = N'20261030145548_LandingMarketing'
)
BEGIN
    INSERT INTO [ops].[__EFMigrationsHistory] ([MigrationId], [ProductVersion])
    VALUES (N'20261030145548_LandingMarketing', N'10.0.15');
END;

COMMIT;
GO

BEGIN TRANSACTION;
IF NOT EXISTS (
    SELECT * FROM [ops].[__EFMigrationsHistory]
    WHERE [MigrationId] = N'20261031235123_CustomerBans'
)
BEGIN
    ALTER TABLE [ops].[Customers] ADD [SuspendedUntil] datetimeoffset NULL;
END;

IF NOT EXISTS (
    SELECT * FROM [ops].[__EFMigrationsHistory]
    WHERE [MigrationId] = N'20261031235123_CustomerBans'
)
BEGIN
    INSERT INTO [ops].[__EFMigrationsHistory] ([MigrationId], [ProductVersion])
    VALUES (N'20261031235123_CustomerBans', N'10.0.15');
END;

COMMIT;
GO

BEGIN TRANSACTION;
IF NOT EXISTS (
    SELECT * FROM [ops].[__EFMigrationsHistory]
    WHERE [MigrationId] = N'20261101021051_ShippingLabelCodes'
)
BEGIN
    ALTER TABLE [ops].[ShippingServiceSetups] ADD [LabelCode] char(3) NULL;
END;

IF NOT EXISTS (
    SELECT * FROM [ops].[__EFMigrationsHistory]
    WHERE [MigrationId] = N'20261101021051_ShippingLabelCodes'
)
BEGIN
    EXEC(N'ALTER TABLE [ops].[ShippingServiceSetups] ADD CONSTRAINT [CK_ShippingServiceSetups_LabelCode] CHECK ([LabelCode] IS NULL OR (LEN([LabelCode]) = 3 AND [LabelCode] COLLATE Latin1_General_BIN NOT LIKE ''%[^A-Z]%''))');
END;

IF NOT EXISTS (
    SELECT * FROM [ops].[__EFMigrationsHistory]
    WHERE [MigrationId] = N'20261101021051_ShippingLabelCodes'
)
BEGIN
    INSERT INTO [ops].[__EFMigrationsHistory] ([MigrationId], [ProductVersion])
    VALUES (N'20261101021051_ShippingLabelCodes', N'10.0.15');
END;

COMMIT;
GO

BEGIN TRANSACTION;
IF NOT EXISTS (
    SELECT * FROM [ops].[__EFMigrationsHistory]
    WHERE [MigrationId] = N'20261101053129_ParcelItems'
)
BEGIN
    ALTER TABLE [ops].[TenantSettings] ADD [ItemCatalogueLoaded] bit NOT NULL DEFAULT CAST(0 AS bit);
END;

IF NOT EXISTS (
    SELECT * FROM [ops].[__EFMigrationsHistory]
    WHERE [MigrationId] = N'20261101053129_ParcelItems'
)
BEGIN
    ALTER TABLE [ops].[TenantSettings] ADD [ItemsRequiredSinceUtc] datetimeoffset NULL;
END;

IF NOT EXISTS (
    SELECT * FROM [ops].[__EFMigrationsHistory]
    WHERE [MigrationId] = N'20261101053129_ParcelItems'
)
BEGIN
    CREATE TABLE [ops].[ItemCatalogue] (
        [Id] uniqueidentifier NOT NULL,
        [Description] nvarchar(200) NOT NULL,
        [Matches] nvarchar(400) NULL,
        [HsCode] varchar(10) NOT NULL,
        [Unit] int NOT NULL,
        [UseCount] int NOT NULL,
        [RowVersion] rowversion NULL,
        [CreatedUtc] datetimeoffset NOT NULL,
        [LastModifiedUtc] datetimeoffset NULL,
        [TenantId] uniqueidentifier NOT NULL,
        CONSTRAINT [PK_ItemCatalogue] PRIMARY KEY ([Id])
    );
END;

IF NOT EXISTS (
    SELECT * FROM [ops].[__EFMigrationsHistory]
    WHERE [MigrationId] = N'20261101053129_ParcelItems'
)
BEGIN
    CREATE TABLE [ops].[ParcelItems] (
        [Id] uniqueidentifier NOT NULL,
        [ParcelId] uniqueidentifier NULL,
        [PreAlertId] uniqueidentifier NULL,
        [Line] int NOT NULL,
        [Words] nvarchar(200) NOT NULL,
        [Quantity] decimal(12,3) NOT NULL,
        [ValueEach] decimal(18,2) NOT NULL,
        [CurrencyCode] char(3) NOT NULL,
        [Used] bit NOT NULL,
        [Description] nvarchar(200) NULL,
        [HsCode] varchar(10) NULL,
        [OriginCountryCode] char(2) NULL,
        [Unit] int NOT NULL,
        [CatalogueEntryId] uniqueidentifier NULL,
        [ClassifiedByUserId] uniqueidentifier NULL,
        [ClassifiedUtc] datetimeoffset NULL,
        [RowVersion] rowversion NULL,
        [CreatedUtc] datetimeoffset NOT NULL,
        [LastModifiedUtc] datetimeoffset NULL,
        [TenantId] uniqueidentifier NOT NULL,
        CONSTRAINT [PK_ParcelItems] PRIMARY KEY ([Id])
    );
END;

IF NOT EXISTS (
    SELECT * FROM [ops].[__EFMigrationsHistory]
    WHERE [MigrationId] = N'20261101053129_ParcelItems'
)
BEGIN
    CREATE INDEX [IX_ItemCatalogue_TenantId] ON [ops].[ItemCatalogue] ([TenantId]);
END;

IF NOT EXISTS (
    SELECT * FROM [ops].[__EFMigrationsHistory]
    WHERE [MigrationId] = N'20261101053129_ParcelItems'
)
BEGIN
    CREATE INDEX [IX_ItemCatalogue_TenantId_Description] ON [ops].[ItemCatalogue] ([TenantId], [Description]);
END;

IF NOT EXISTS (
    SELECT * FROM [ops].[__EFMigrationsHistory]
    WHERE [MigrationId] = N'20261101053129_ParcelItems'
)
BEGIN
    CREATE INDEX [IX_ParcelItems_TenantId] ON [ops].[ParcelItems] ([TenantId]);
END;

IF NOT EXISTS (
    SELECT * FROM [ops].[__EFMigrationsHistory]
    WHERE [MigrationId] = N'20261101053129_ParcelItems'
)
BEGIN
    CREATE INDEX [IX_ParcelItems_TenantId_ParcelId] ON [ops].[ParcelItems] ([TenantId], [ParcelId]);
END;

IF NOT EXISTS (
    SELECT * FROM [ops].[__EFMigrationsHistory]
    WHERE [MigrationId] = N'20261101053129_ParcelItems'
)
BEGIN
    CREATE INDEX [IX_ParcelItems_TenantId_PreAlertId] ON [ops].[ParcelItems] ([TenantId], [PreAlertId]);
END;

IF NOT EXISTS (
    SELECT * FROM [ops].[__EFMigrationsHistory]
    WHERE [MigrationId] = N'20261101053129_ParcelItems'
)
BEGIN
    INSERT INTO [ops].[__EFMigrationsHistory] ([MigrationId], [ProductVersion])
    VALUES (N'20261101053129_ParcelItems', N'10.0.15');
END;

COMMIT;
GO

BEGIN TRANSACTION;
IF NOT EXISTS (
    SELECT * FROM [ops].[__EFMigrationsHistory]
    WHERE [MigrationId] = N'20261104005706_CustomerReviews'
)
BEGIN
    ALTER TABLE [ops].[TenantSettings] ADD [AskForReviews] bit NOT NULL DEFAULT CAST(0 AS bit);
END;

IF NOT EXISTS (
    SELECT * FROM [ops].[__EFMigrationsHistory]
    WHERE [MigrationId] = N'20261104005706_CustomerReviews'
)
BEGIN
    DECLARE @var29 nvarchar(max);
    SELECT @var29 = QUOTENAME([d].[name])
    FROM [sys].[default_constraints] [d]
    INNER JOIN [sys].[columns] [c] ON [d].[parent_column_id] = [c].[column_id] AND [d].[parent_object_id] = [c].[object_id]
    WHERE ([d].[parent_object_id] = OBJECT_ID(N'[ops].[SiteTestimonials]') AND [c].[name] = N'ConsentRecordedUtc');
    IF @var29 IS NOT NULL EXEC(N'ALTER TABLE [ops].[SiteTestimonials] DROP CONSTRAINT ' + @var29 + ';');
    ALTER TABLE [ops].[SiteTestimonials] ALTER COLUMN [ConsentRecordedUtc] datetimeoffset NULL;
END;

IF NOT EXISTS (
    SELECT * FROM [ops].[__EFMigrationsHistory]
    WHERE [MigrationId] = N'20261104005706_CustomerReviews'
)
BEGIN
    DECLARE @var30 nvarchar(max);
    SELECT @var30 = QUOTENAME([d].[name])
    FROM [sys].[default_constraints] [d]
    INNER JOIN [sys].[columns] [c] ON [d].[parent_column_id] = [c].[column_id] AND [d].[parent_object_id] = [c].[object_id]
    WHERE ([d].[parent_object_id] = OBJECT_ID(N'[ops].[SiteTestimonials]') AND [c].[name] = N'ConsentRecordedByUserId');
    IF @var30 IS NOT NULL EXEC(N'ALTER TABLE [ops].[SiteTestimonials] DROP CONSTRAINT ' + @var30 + ';');
    ALTER TABLE [ops].[SiteTestimonials] ALTER COLUMN [ConsentRecordedByUserId] uniqueidentifier NULL;
END;

IF NOT EXISTS (
    SELECT * FROM [ops].[__EFMigrationsHistory]
    WHERE [MigrationId] = N'20261104005706_CustomerReviews'
)
BEGIN
    ALTER TABLE [ops].[SiteTestimonials] ADD [CustomerAgreedUtc] datetimeoffset NULL;
END;

IF NOT EXISTS (
    SELECT * FROM [ops].[__EFMigrationsHistory]
    WHERE [MigrationId] = N'20261104005706_CustomerReviews'
)
BEGIN
    ALTER TABLE [ops].[SiteTestimonials] ADD [CustomerId] uniqueidentifier NULL;
END;

IF NOT EXISTS (
    SELECT * FROM [ops].[__EFMigrationsHistory]
    WHERE [MigrationId] = N'20261104005706_CustomerReviews'
)
BEGIN
    ALTER TABLE [ops].[SiteTestimonials] ADD [HiddenReason] tinyint NULL;
END;

IF NOT EXISTS (
    SELECT * FROM [ops].[__EFMigrationsHistory]
    WHERE [MigrationId] = N'20261104005706_CustomerReviews'
)
BEGIN
    ALTER TABLE [ops].[SiteTestimonials] ADD [NameStyle] tinyint NULL;
END;

IF NOT EXISTS (
    SELECT * FROM [ops].[__EFMigrationsHistory]
    WHERE [MigrationId] = N'20261104005706_CustomerReviews'
)
BEGIN
    ALTER TABLE [ops].[SiteTestimonials] ADD [ReviewedUtc] datetimeoffset NULL;
END;

IF NOT EXISTS (
    SELECT * FROM [ops].[__EFMigrationsHistory]
    WHERE [MigrationId] = N'20261104005706_CustomerReviews'
)
BEGIN
    ALTER TABLE [ops].[SiteTestimonials] ADD [SubmittedUtc] datetimeoffset NULL;
END;

IF NOT EXISTS (
    SELECT * FROM [ops].[__EFMigrationsHistory]
    WHERE [MigrationId] = N'20261104005706_CustomerReviews'
)
BEGIN
    ALTER TABLE [ops].[Customers] ADD [ReviewInviteDismissedUtc] datetimeoffset NULL;
END;

IF NOT EXISTS (
    SELECT * FROM [ops].[__EFMigrationsHistory]
    WHERE [MigrationId] = N'20261104005706_CustomerReviews'
)
BEGIN
    EXEC(N'CREATE UNIQUE INDEX [IX_SiteTestimonials_TenantId_CustomerId_One] ON [ops].[SiteTestimonials] ([TenantId], [CustomerId]) WHERE [CustomerId] IS NOT NULL');
END;

IF NOT EXISTS (
    SELECT * FROM [ops].[__EFMigrationsHistory]
    WHERE [MigrationId] = N'20261104005706_CustomerReviews'
)
BEGIN
    CREATE INDEX [IX_SiteTestimonials_TenantId_ReviewedUtc] ON [ops].[SiteTestimonials] ([TenantId], [ReviewedUtc]);
END;

IF NOT EXISTS (
    SELECT * FROM [ops].[__EFMigrationsHistory]
    WHERE [MigrationId] = N'20261104005706_CustomerReviews'
)
BEGIN
    INSERT INTO [ops].[__EFMigrationsHistory] ([MigrationId], [ProductVersion])
    VALUES (N'20261104005706_CustomerReviews', N'10.0.15');
END;

COMMIT;
GO

BEGIN TRANSACTION;
IF NOT EXISTS (
    SELECT * FROM [ops].[__EFMigrationsHistory]
    WHERE [MigrationId] = N'20261106000918_HubBundles'
)
BEGIN
    ALTER TABLE [ops].[Parcels] ADD [ForwardUtc] datetimeoffset NULL;
END;

IF NOT EXISTS (
    SELECT * FROM [ops].[__EFMigrationsHistory]
    WHERE [MigrationId] = N'20261106000918_HubBundles'
)
BEGIN
    ALTER TABLE [ops].[Parcels] ADD [HubBundleId] uniqueidentifier NULL;
END;

IF NOT EXISTS (
    SELECT * FROM [ops].[__EFMigrationsHistory]
    WHERE [MigrationId] = N'20261106000918_HubBundles'
)
BEGIN
    ALTER TABLE [ops].[Bundles] ADD [Kind] int NOT NULL DEFAULT 0;
END;

IF NOT EXISTS (
    SELECT * FROM [ops].[__EFMigrationsHistory]
    WHERE [MigrationId] = N'20261106000918_HubBundles'
)
BEGIN
    ALTER TABLE [ops].[Bundles] ADD [ParentBundleId] uniqueidentifier NULL;
END;

IF NOT EXISTS (
    SELECT * FROM [ops].[__EFMigrationsHistory]
    WHERE [MigrationId] = N'20261106000918_HubBundles'
)
BEGIN
    CREATE INDEX [IX_Parcels_HubBundleId] ON [ops].[Parcels] ([HubBundleId]);
END;

IF NOT EXISTS (
    SELECT * FROM [ops].[__EFMigrationsHistory]
    WHERE [MigrationId] = N'20261106000918_HubBundles'
)
BEGIN
    EXEC(N'CREATE INDEX [IX_Parcels_TenantId_HubBundleId] ON [ops].[Parcels] ([TenantId], [HubBundleId]) WHERE [HubBundleId] IS NOT NULL');
END;

IF NOT EXISTS (
    SELECT * FROM [ops].[__EFMigrationsHistory]
    WHERE [MigrationId] = N'20261106000918_HubBundles'
)
BEGIN
    EXEC(N'CREATE INDEX [IX_Parcels_TenantId_WarehouseId_ForwardUtc] ON [ops].[Parcels] ([TenantId], [WarehouseId], [ForwardUtc]) WHERE [ForwardUtc] IS NOT NULL');
END;

IF NOT EXISTS (
    SELECT * FROM [ops].[__EFMigrationsHistory]
    WHERE [MigrationId] = N'20261106000918_HubBundles'
)
BEGIN
    CREATE INDEX [IX_Bundles_ParentBundleId] ON [ops].[Bundles] ([ParentBundleId]);
END;

IF NOT EXISTS (
    SELECT * FROM [ops].[__EFMigrationsHistory]
    WHERE [MigrationId] = N'20261106000918_HubBundles'
)
BEGIN
    EXEC(N'CREATE INDEX [IX_Bundles_TenantId_ParentBundleId] ON [ops].[Bundles] ([TenantId], [ParentBundleId]) WHERE [ParentBundleId] IS NOT NULL');
END;

IF NOT EXISTS (
    SELECT * FROM [ops].[__EFMigrationsHistory]
    WHERE [MigrationId] = N'20261106000918_HubBundles'
)
BEGIN
    ALTER TABLE [ops].[Bundles] ADD CONSTRAINT [FK_Bundles_Bundles_ParentBundleId] FOREIGN KEY ([ParentBundleId]) REFERENCES [ops].[Bundles] ([Id]) ON DELETE NO ACTION;
END;

IF NOT EXISTS (
    SELECT * FROM [ops].[__EFMigrationsHistory]
    WHERE [MigrationId] = N'20261106000918_HubBundles'
)
BEGIN
    ALTER TABLE [ops].[Parcels] ADD CONSTRAINT [FK_Parcels_Bundles_HubBundleId] FOREIGN KEY ([HubBundleId]) REFERENCES [ops].[Bundles] ([Id]) ON DELETE NO ACTION;
END;

IF NOT EXISTS (
    SELECT * FROM [ops].[__EFMigrationsHistory]
    WHERE [MigrationId] = N'20261106000918_HubBundles'
)
BEGIN
    INSERT INTO [ops].[__EFMigrationsHistory] ([MigrationId], [ProductVersion])
    VALUES (N'20261106000918_HubBundles', N'10.0.15');
END;

COMMIT;
GO

BEGIN TRANSACTION;
IF NOT EXISTS (
    SELECT * FROM [ops].[__EFMigrationsHistory]
    WHERE [MigrationId] = N'20261106010758_CompanyShipments'
)
BEGIN
    ALTER TABLE [ops].[Shipments] ADD [CompanyUseByUserId] uniqueidentifier NULL;
END;

IF NOT EXISTS (
    SELECT * FROM [ops].[__EFMigrationsHistory]
    WHERE [MigrationId] = N'20261106010758_CompanyShipments'
)
BEGIN
    ALTER TABLE [ops].[Shipments] ADD [IsCompanyUse] bit NOT NULL DEFAULT CAST(0 AS bit);
END;

IF NOT EXISTS (
    SELECT * FROM [ops].[__EFMigrationsHistory]
    WHERE [MigrationId] = N'20261106010758_CompanyShipments'
)
BEGIN
    ALTER TABLE [ops].[Customers] ADD [IsCompanyAccount] bit NOT NULL DEFAULT CAST(0 AS bit);
END;

IF NOT EXISTS (
    SELECT * FROM [ops].[__EFMigrationsHistory]
    WHERE [MigrationId] = N'20261106010758_CompanyShipments'
)
BEGIN
    EXEC(N'CREATE UNIQUE INDEX [IX_Customers_CompanyAccount] ON [ops].[Customers] ([TenantId], [IsCompanyAccount]) WHERE [IsCompanyAccount] = 1');
END;

IF NOT EXISTS (
    SELECT * FROM [ops].[__EFMigrationsHistory]
    WHERE [MigrationId] = N'20261106010758_CompanyShipments'
)
BEGIN
    INSERT INTO [ops].[__EFMigrationsHistory] ([MigrationId], [ProductVersion])
    VALUES (N'20261106010758_CompanyShipments', N'10.0.15');
END;

COMMIT;
GO

BEGIN TRANSACTION;
IF NOT EXISTS (
    SELECT * FROM [ops].[__EFMigrationsHistory]
    WHERE [MigrationId] = N'20261106014202_EmployeeDiscounts'
)
BEGIN
    ALTER TABLE [ops].[TenantSettings] ADD [EmployeeDiscounts] bit NOT NULL DEFAULT CAST(0 AS bit);
END;

IF NOT EXISTS (
    SELECT * FROM [ops].[__EFMigrationsHistory]
    WHERE [MigrationId] = N'20261106014202_EmployeeDiscounts'
)
BEGIN
    ALTER TABLE [ops].[Invoices] ADD [EmployeeDiscountAmount] decimal(14,2) NULL;
END;

IF NOT EXISTS (
    SELECT * FROM [ops].[__EFMigrationsHistory]
    WHERE [MigrationId] = N'20261106014202_EmployeeDiscounts'
)
BEGIN
    ALTER TABLE [ops].[Invoices] ADD [EmployeeDiscountCapped] bit NOT NULL DEFAULT CAST(0 AS bit);
END;

IF NOT EXISTS (
    SELECT * FROM [ops].[__EFMigrationsHistory]
    WHERE [MigrationId] = N'20261106014202_EmployeeDiscounts'
)
BEGIN
    ALTER TABLE [ops].[Invoices] ADD [EmployeeDiscountLevel] nvarchar(40) NULL;
END;

IF NOT EXISTS (
    SELECT * FROM [ops].[__EFMigrationsHistory]
    WHERE [MigrationId] = N'20261106014202_EmployeeDiscounts'
)
BEGIN
    ALTER TABLE [ops].[Invoices] ADD [EmployeeDiscountPercent] decimal(5,2) NULL;
END;

IF NOT EXISTS (
    SELECT * FROM [ops].[__EFMigrationsHistory]
    WHERE [MigrationId] = N'20261106014202_EmployeeDiscounts'
)
BEGIN
    ALTER TABLE [ops].[Invoices] ADD [EmployeeDiscountUserId] uniqueidentifier NULL;
END;

IF NOT EXISTS (
    SELECT * FROM [ops].[__EFMigrationsHistory]
    WHERE [MigrationId] = N'20261106014202_EmployeeDiscounts'
)
BEGIN
    CREATE TABLE [ops].[EmployeeDiscountLevels] (
        [Id] uniqueidentifier NOT NULL,
        [Name] nvarchar(40) NOT NULL,
        [Percent] decimal(5,2) NOT NULL,
        [MonthlyCap] decimal(14,2) NOT NULL,
        [IsRetired] bit NOT NULL,
        [RowVersion] rowversion NULL,
        [CreatedUtc] datetimeoffset NOT NULL,
        [LastModifiedUtc] datetimeoffset NULL,
        [TenantId] uniqueidentifier NOT NULL,
        CONSTRAINT [PK_EmployeeDiscountLevels] PRIMARY KEY ([Id])
    );
END;

IF NOT EXISTS (
    SELECT * FROM [ops].[__EFMigrationsHistory]
    WHERE [MigrationId] = N'20261106014202_EmployeeDiscounts'
)
BEGIN
    CREATE TABLE [ops].[EmployeeDiscounts] (
        [Id] uniqueidentifier NOT NULL,
        [UserId] uniqueidentifier NOT NULL,
        [CustomerId] uniqueidentifier NOT NULL,
        [LevelId] uniqueidentifier NOT NULL,
        [GivenByUserId] uniqueidentifier NOT NULL,
        [Month] int NOT NULL,
        [MonthUsed] decimal(14,2) NOT NULL,
        [RowVersion] rowversion NULL,
        [CreatedUtc] datetimeoffset NOT NULL,
        [LastModifiedUtc] datetimeoffset NULL,
        [TenantId] uniqueidentifier NOT NULL,
        CONSTRAINT [PK_EmployeeDiscounts] PRIMARY KEY ([Id]),
        CONSTRAINT [FK_EmployeeDiscounts_Customers_CustomerId] FOREIGN KEY ([CustomerId]) REFERENCES [ops].[Customers] ([Id]) ON DELETE NO ACTION,
        CONSTRAINT [FK_EmployeeDiscounts_EmployeeDiscountLevels_LevelId] FOREIGN KEY ([LevelId]) REFERENCES [ops].[EmployeeDiscountLevels] ([Id]) ON DELETE NO ACTION
    );
END;

IF NOT EXISTS (
    SELECT * FROM [ops].[__EFMigrationsHistory]
    WHERE [MigrationId] = N'20261106014202_EmployeeDiscounts'
)
BEGIN
    EXEC(N'CREATE INDEX [IX_Invoices_TenantId_EmployeeDiscountUserId_IssuedOn] ON [ops].[Invoices] ([TenantId], [EmployeeDiscountUserId], [IssuedOn]) WHERE [EmployeeDiscountUserId] IS NOT NULL');
END;

IF NOT EXISTS (
    SELECT * FROM [ops].[__EFMigrationsHistory]
    WHERE [MigrationId] = N'20261106014202_EmployeeDiscounts'
)
BEGIN
    CREATE INDEX [IX_EmployeeDiscountLevels_TenantId] ON [ops].[EmployeeDiscountLevels] ([TenantId]);
END;

IF NOT EXISTS (
    SELECT * FROM [ops].[__EFMigrationsHistory]
    WHERE [MigrationId] = N'20261106014202_EmployeeDiscounts'
)
BEGIN
    CREATE INDEX [IX_EmployeeDiscountLevels_TenantId_IsRetired] ON [ops].[EmployeeDiscountLevels] ([TenantId], [IsRetired]);
END;

IF NOT EXISTS (
    SELECT * FROM [ops].[__EFMigrationsHistory]
    WHERE [MigrationId] = N'20261106014202_EmployeeDiscounts'
)
BEGIN
    CREATE INDEX [IX_EmployeeDiscounts_CustomerId] ON [ops].[EmployeeDiscounts] ([CustomerId]);
END;

IF NOT EXISTS (
    SELECT * FROM [ops].[__EFMigrationsHistory]
    WHERE [MigrationId] = N'20261106014202_EmployeeDiscounts'
)
BEGIN
    CREATE INDEX [IX_EmployeeDiscounts_LevelId] ON [ops].[EmployeeDiscounts] ([LevelId]);
END;

IF NOT EXISTS (
    SELECT * FROM [ops].[__EFMigrationsHistory]
    WHERE [MigrationId] = N'20261106014202_EmployeeDiscounts'
)
BEGIN
    CREATE INDEX [IX_EmployeeDiscounts_TenantId] ON [ops].[EmployeeDiscounts] ([TenantId]);
END;

IF NOT EXISTS (
    SELECT * FROM [ops].[__EFMigrationsHistory]
    WHERE [MigrationId] = N'20261106014202_EmployeeDiscounts'
)
BEGIN
    CREATE UNIQUE INDEX [IX_EmployeeDiscounts_TenantId_CustomerId] ON [ops].[EmployeeDiscounts] ([TenantId], [CustomerId]);
END;

IF NOT EXISTS (
    SELECT * FROM [ops].[__EFMigrationsHistory]
    WHERE [MigrationId] = N'20261106014202_EmployeeDiscounts'
)
BEGIN
    CREATE UNIQUE INDEX [IX_EmployeeDiscounts_TenantId_UserId] ON [ops].[EmployeeDiscounts] ([TenantId], [UserId]);
END;

IF NOT EXISTS (
    SELECT * FROM [ops].[__EFMigrationsHistory]
    WHERE [MigrationId] = N'20261106014202_EmployeeDiscounts'
)
BEGIN
    INSERT INTO [ops].[__EFMigrationsHistory] ([MigrationId], [ProductVersion])
    VALUES (N'20261106014202_EmployeeDiscounts', N'10.0.15');
END;

COMMIT;
GO

BEGIN TRANSACTION;
IF NOT EXISTS (
    SELECT * FROM [ops].[__EFMigrationsHistory]
    WHERE [MigrationId] = N'20261106110547_Claims'
)
BEGIN
    ALTER TABLE [ops].[TenantSettings] ADD [ClaimApprovalLimit] decimal(18,4) NULL;
END;

IF NOT EXISTS (
    SELECT * FROM [ops].[__EFMigrationsHistory]
    WHERE [MigrationId] = N'20261106110547_Claims'
)
BEGIN
    ALTER TABLE [ops].[TenantSettings] ADD [ClaimDamageDays] int NULL;
END;

IF NOT EXISTS (
    SELECT * FROM [ops].[__EFMigrationsHistory]
    WHERE [MigrationId] = N'20261106110547_Claims'
)
BEGIN
    ALTER TABLE [ops].[TenantSettings] ADD [ClaimDelayDays] int NULL;
END;

IF NOT EXISTS (
    SELECT * FROM [ops].[__EFMigrationsHistory]
    WHERE [MigrationId] = N'20261106110547_Claims'
)
BEGIN
    ALTER TABLE [ops].[TenantSettings] ADD [ClaimLossDays] int NULL;
END;

IF NOT EXISTS (
    SELECT * FROM [ops].[__EFMigrationsHistory]
    WHERE [MigrationId] = N'20261106110547_Claims'
)
BEGIN
    ALTER TABLE [ops].[TenantSettings] ADD [ClaimShortageDays] int NULL;
END;

IF NOT EXISTS (
    SELECT * FROM [ops].[__EFMigrationsHistory]
    WHERE [MigrationId] = N'20261106110547_Claims'
)
BEGIN
    CREATE TABLE [ops].[Claims] (
        [Id] uniqueidentifier NOT NULL,
        [Number] varchar(30) NOT NULL,
        [CustomerId] uniqueidentifier NULL,
        [ShipmentId] uniqueidentifier NOT NULL,
        [WarehouseId] uniqueidentifier NOT NULL,
        [Kind] int NOT NULL,
        [FoundOn] date NOT NULL,
        [Description] nvarchar(2000) NOT NULL,
        [CurrencyCode] varchar(3) NOT NULL,
        [AmountClaimed] decimal(18,4) NULL,
        [Status] int NOT NULL,
        [OpenedByCustomer] bit NOT NULL,
        [OpenedByUserId] uniqueidentifier NULL,
        [DeadlineOn] date NULL,
        [Late] bit NOT NULL,
        [Responsibility] int NOT NULL,
        [ResponsibilityNote] nvarchar(1000) NULL,
        [Reserve] decimal(18,4) NULL,
        [CoverNote] nvarchar(1000) NULL,
        [InsurerReference] nvarchar(60) NULL,
        [Adjuster] nvarchar(200) NULL,
        [Outcome] int NULL,
        [DecisionReason] nvarchar(1000) NULL,
        [Deductible] decimal(18,4) NULL,
        [Reduction] decimal(18,4) NULL,
        [Offered] decimal(18,4) NULL,
        [DecidedByUserId] uniqueidentifier NULL,
        [DecidedUtc] datetimeoffset NULL,
        [ApprovedByUserId] uniqueidentifier NULL,
        [ApprovedUtc] datetimeoffset NULL,
        [ApprovedAmount] decimal(18,4) NULL,
        [SettlementMethod] int NULL,
        [SettledAmount] decimal(18,4) NULL,
        [SettlementReference] nvarchar(60) NULL,
        [SettledByUserId] uniqueidentifier NULL,
        [SettledUtc] datetimeoffset NULL,
        [ClosedUtc] datetimeoffset NULL,
        [LastCommandKey] varchar(60) NULL,
        [RowVersion] rowversion NULL,
        [ParcelIds] nvarchar(max) NOT NULL,
        [CreatedUtc] datetimeoffset NOT NULL,
        [LastModifiedUtc] datetimeoffset NULL,
        [TenantId] uniqueidentifier NOT NULL,
        [Entries] nvarchar(max) NULL,
        [Files] nvarchar(max) NULL,
        [Recoveries] nvarchar(max) NULL,
        CONSTRAINT [PK_Claims] PRIMARY KEY ([Id]),
        CONSTRAINT [FK_Claims_Customers_CustomerId] FOREIGN KEY ([CustomerId]) REFERENCES [ops].[Customers] ([Id]) ON DELETE NO ACTION,
        CONSTRAINT [FK_Claims_Shipments_ShipmentId] FOREIGN KEY ([ShipmentId]) REFERENCES [ops].[Shipments] ([Id]) ON DELETE NO ACTION,
        CONSTRAINT [FK_Claims_Warehouses_WarehouseId] FOREIGN KEY ([WarehouseId]) REFERENCES [ops].[Warehouses] ([Id]) ON DELETE NO ACTION
    );
END;

IF NOT EXISTS (
    SELECT * FROM [ops].[__EFMigrationsHistory]
    WHERE [MigrationId] = N'20261106110547_Claims'
)
BEGIN
    CREATE INDEX [IX_Claims_CustomerId] ON [ops].[Claims] ([CustomerId]);
END;

IF NOT EXISTS (
    SELECT * FROM [ops].[__EFMigrationsHistory]
    WHERE [MigrationId] = N'20261106110547_Claims'
)
BEGIN
    CREATE INDEX [IX_Claims_ShipmentId] ON [ops].[Claims] ([ShipmentId]);
END;

IF NOT EXISTS (
    SELECT * FROM [ops].[__EFMigrationsHistory]
    WHERE [MigrationId] = N'20261106110547_Claims'
)
BEGIN
    CREATE INDEX [IX_Claims_TenantId] ON [ops].[Claims] ([TenantId]);
END;

IF NOT EXISTS (
    SELECT * FROM [ops].[__EFMigrationsHistory]
    WHERE [MigrationId] = N'20261106110547_Claims'
)
BEGIN
    CREATE INDEX [IX_Claims_TenantId_CustomerId_CreatedUtc] ON [ops].[Claims] ([TenantId], [CustomerId], [CreatedUtc]);
END;

IF NOT EXISTS (
    SELECT * FROM [ops].[__EFMigrationsHistory]
    WHERE [MigrationId] = N'20261106110547_Claims'
)
BEGIN
    CREATE UNIQUE INDEX [IX_Claims_TenantId_Number] ON [ops].[Claims] ([TenantId], [Number]);
END;

IF NOT EXISTS (
    SELECT * FROM [ops].[__EFMigrationsHistory]
    WHERE [MigrationId] = N'20261106110547_Claims'
)
BEGIN
    CREATE INDEX [IX_Claims_TenantId_ShipmentId_Kind_Status] ON [ops].[Claims] ([TenantId], [ShipmentId], [Kind], [Status]);
END;

IF NOT EXISTS (
    SELECT * FROM [ops].[__EFMigrationsHistory]
    WHERE [MigrationId] = N'20261106110547_Claims'
)
BEGIN
    CREATE INDEX [IX_Claims_TenantId_WarehouseId_Status_CreatedUtc] ON [ops].[Claims] ([TenantId], [WarehouseId], [Status], [CreatedUtc]);
END;

IF NOT EXISTS (
    SELECT * FROM [ops].[__EFMigrationsHistory]
    WHERE [MigrationId] = N'20261106110547_Claims'
)
BEGIN
    CREATE INDEX [IX_Claims_WarehouseId] ON [ops].[Claims] ([WarehouseId]);
END;

IF NOT EXISTS (
    SELECT * FROM [ops].[__EFMigrationsHistory]
    WHERE [MigrationId] = N'20261106110547_Claims'
)
BEGIN
    INSERT INTO [ops].[__EFMigrationsHistory] ([MigrationId], [ProductVersion])
    VALUES (N'20261106110547_Claims', N'10.0.15');
END;

COMMIT;
GO

BEGIN TRANSACTION;
IF NOT EXISTS (
    SELECT * FROM [ops].[__EFMigrationsHistory]
    WHERE [MigrationId] = N'20261108215953_ClaimsOnPortal'
)
BEGIN
    ALTER TABLE [ops].[TenantSettings] ADD [ClaimsOnPortal] bit NOT NULL DEFAULT CAST(0 AS bit);
END;

IF NOT EXISTS (
    SELECT * FROM [ops].[__EFMigrationsHistory]
    WHERE [MigrationId] = N'20261108215953_ClaimsOnPortal'
)
BEGIN
    INSERT INTO [ops].[__EFMigrationsHistory] ([MigrationId], [ProductVersion])
    VALUES (N'20261108215953_ClaimsOnPortal', N'10.0.15');
END;

COMMIT;
GO

BEGIN TRANSACTION;
IF NOT EXISTS (
    SELECT * FROM [ops].[__EFMigrationsHistory]
    WHERE [MigrationId] = N'20261108222141_InsuranceDeclarations'
)
BEGIN
    ALTER TABLE [ops].[InsuranceCertificates] ADD [DeclarationId] uniqueidentifier NULL;
END;

IF NOT EXISTS (
    SELECT * FROM [ops].[__EFMigrationsHistory]
    WHERE [MigrationId] = N'20261108222141_InsuranceDeclarations'
)
BEGIN
    CREATE TABLE [ops].[InsuranceDeclarations] (
        [Id] uniqueidentifier NOT NULL,
        [PolicyId] uniqueidentifier NOT NULL,
        [PeriodFrom] date NOT NULL,
        [PeriodTo] date NOT NULL,
        [Count] int NOT NULL,
        [PreparedByUserId] uniqueidentifier NOT NULL,
        [SentUtc] datetimeoffset NULL,
        [SentByUserId] uniqueidentifier NULL,
        [RowVersion] rowversion NULL,
        [CreatedUtc] datetimeoffset NOT NULL,
        [LastModifiedUtc] datetimeoffset NULL,
        [TenantId] uniqueidentifier NOT NULL,
        CONSTRAINT [PK_InsuranceDeclarations] PRIMARY KEY ([Id]),
        CONSTRAINT [FK_InsuranceDeclarations_InsurancePolicies_PolicyId] FOREIGN KEY ([PolicyId]) REFERENCES [ops].[InsurancePolicies] ([Id]) ON DELETE NO ACTION
    );
END;

IF NOT EXISTS (
    SELECT * FROM [ops].[__EFMigrationsHistory]
    WHERE [MigrationId] = N'20261108222141_InsuranceDeclarations'
)
BEGIN
    CREATE INDEX [IX_InsuranceCertificates_DeclarationId] ON [ops].[InsuranceCertificates] ([DeclarationId]);
END;

IF NOT EXISTS (
    SELECT * FROM [ops].[__EFMigrationsHistory]
    WHERE [MigrationId] = N'20261108222141_InsuranceDeclarations'
)
BEGIN
    CREATE INDEX [IX_InsuranceCertificates_TenantId_PolicyId_Status_DeclarationId] ON [ops].[InsuranceCertificates] ([TenantId], [PolicyId], [Status], [DeclarationId]);
END;

IF NOT EXISTS (
    SELECT * FROM [ops].[__EFMigrationsHistory]
    WHERE [MigrationId] = N'20261108222141_InsuranceDeclarations'
)
BEGIN
    CREATE INDEX [IX_InsuranceDeclarations_PolicyId] ON [ops].[InsuranceDeclarations] ([PolicyId]);
END;

IF NOT EXISTS (
    SELECT * FROM [ops].[__EFMigrationsHistory]
    WHERE [MigrationId] = N'20261108222141_InsuranceDeclarations'
)
BEGIN
    CREATE INDEX [IX_InsuranceDeclarations_TenantId] ON [ops].[InsuranceDeclarations] ([TenantId]);
END;

IF NOT EXISTS (
    SELECT * FROM [ops].[__EFMigrationsHistory]
    WHERE [MigrationId] = N'20261108222141_InsuranceDeclarations'
)
BEGIN
    CREATE UNIQUE INDEX [IX_InsuranceDeclarations_TenantId_PolicyId_PeriodFrom] ON [ops].[InsuranceDeclarations] ([TenantId], [PolicyId], [PeriodFrom]);
END;

IF NOT EXISTS (
    SELECT * FROM [ops].[__EFMigrationsHistory]
    WHERE [MigrationId] = N'20261108222141_InsuranceDeclarations'
)
BEGIN
    ALTER TABLE [ops].[InsuranceCertificates] ADD CONSTRAINT [FK_InsuranceCertificates_InsuranceDeclarations_DeclarationId] FOREIGN KEY ([DeclarationId]) REFERENCES [ops].[InsuranceDeclarations] ([Id]) ON DELETE NO ACTION;
END;

IF NOT EXISTS (
    SELECT * FROM [ops].[__EFMigrationsHistory]
    WHERE [MigrationId] = N'20261108222141_InsuranceDeclarations'
)
BEGIN
    INSERT INTO [ops].[__EFMigrationsHistory] ([MigrationId], [ProductVersion])
    VALUES (N'20261108222141_InsuranceDeclarations', N'10.0.15');
END;

COMMIT;
GO

BEGIN TRANSACTION;
IF NOT EXISTS (
    SELECT * FROM [ops].[__EFMigrationsHistory]
    WHERE [MigrationId] = N'20261111070324_CreditAccountPayments'
)
BEGIN
    ALTER TABLE [ops].[Payments] ADD [AccountPaymentId] uniqueidentifier NULL;
END;

IF NOT EXISTS (
    SELECT * FROM [ops].[__EFMigrationsHistory]
    WHERE [MigrationId] = N'20261111070324_CreditAccountPayments'
)
BEGIN
    ALTER TABLE [ops].[Invoices] ADD [ChargedAmount] decimal(14,2) NULL;
END;

IF NOT EXISTS (
    SELECT * FROM [ops].[__EFMigrationsHistory]
    WHERE [MigrationId] = N'20261111070324_CreditAccountPayments'
)
BEGIN
    ALTER TABLE [ops].[Invoices] ADD [ChargedOn] date NULL;
END;

IF NOT EXISTS (
    SELECT * FROM [ops].[__EFMigrationsHistory]
    WHERE [MigrationId] = N'20261111070324_CreditAccountPayments'
)
BEGIN
    EXEC(N'
    UPDATE i SET
        i.[ChargedOn] = CAST(i.[AccountRequestedUtc] AS date),
        i.[ChargedAmount] = i.[Total] - i.[CreditedTotal] + i.[RefundedTotal]
            - ISNULL((SELECT SUM(p.[Total]) FROM [ops].[Payments] p WHERE p.[InvoiceId] = i.[Id] AND p.[TakenUtc] < i.[AccountRequestedUtc]), 0)
    FROM [ops].[Invoices] i
    WHERE i.[OnAccount] = 2 AND i.[ChargedOn] IS NULL AND i.[AccountRequestedUtc] IS NOT NULL;')
END;

IF NOT EXISTS (
    SELECT * FROM [ops].[__EFMigrationsHistory]
    WHERE [MigrationId] = N'20261111070324_CreditAccountPayments'
)
BEGIN
    CREATE TABLE [ops].[AccountPayments] (
        [Id] uniqueidentifier NOT NULL,
        [Number] varchar(20) NOT NULL,
        [CustomerId] uniqueidentifier NOT NULL,
        [WarehouseId] uniqueidentifier NOT NULL,
        [Channel] int NOT NULL,
        [TakenByUserId] uniqueidentifier NULL,
        [TakenUtc] datetimeoffset NOT NULL,
        [CurrencyCode] char(3) NOT NULL,
        [Total] decimal(14,2) NOT NULL,
        [BalanceBefore] decimal(14,2) NOT NULL,
        [RequestKey] uniqueidentifier NOT NULL,
        [CreatedUtc] datetimeoffset NOT NULL,
        [LastModifiedUtc] datetimeoffset NULL,
        [TenantId] uniqueidentifier NOT NULL,
        [Tenders] nvarchar(max) NULL,
        CONSTRAINT [PK_AccountPayments] PRIMARY KEY ([Id]),
        CONSTRAINT [FK_AccountPayments_Customers_CustomerId] FOREIGN KEY ([CustomerId]) REFERENCES [ops].[Customers] ([Id]) ON DELETE NO ACTION,
        CONSTRAINT [FK_AccountPayments_Warehouses_WarehouseId] FOREIGN KEY ([WarehouseId]) REFERENCES [ops].[Warehouses] ([Id]) ON DELETE NO ACTION
    );
END;

IF NOT EXISTS (
    SELECT * FROM [ops].[__EFMigrationsHistory]
    WHERE [MigrationId] = N'20261111070324_CreditAccountPayments'
)
BEGIN
    CREATE INDEX [IX_Payments_AccountPaymentId] ON [ops].[Payments] ([AccountPaymentId]);
END;

IF NOT EXISTS (
    SELECT * FROM [ops].[__EFMigrationsHistory]
    WHERE [MigrationId] = N'20261111070324_CreditAccountPayments'
)
BEGIN
    CREATE INDEX [IX_Payments_TenantId_AccountPaymentId] ON [ops].[Payments] ([TenantId], [AccountPaymentId]);
END;

IF NOT EXISTS (
    SELECT * FROM [ops].[__EFMigrationsHistory]
    WHERE [MigrationId] = N'20261111070324_CreditAccountPayments'
)
BEGIN
    CREATE INDEX [IX_AccountPayments_CustomerId] ON [ops].[AccountPayments] ([CustomerId]);
END;

IF NOT EXISTS (
    SELECT * FROM [ops].[__EFMigrationsHistory]
    WHERE [MigrationId] = N'20261111070324_CreditAccountPayments'
)
BEGIN
    CREATE INDEX [IX_AccountPayments_TenantId] ON [ops].[AccountPayments] ([TenantId]);
END;

IF NOT EXISTS (
    SELECT * FROM [ops].[__EFMigrationsHistory]
    WHERE [MigrationId] = N'20261111070324_CreditAccountPayments'
)
BEGIN
    CREATE INDEX [IX_AccountPayments_TenantId_CustomerId_TakenUtc] ON [ops].[AccountPayments] ([TenantId], [CustomerId], [TakenUtc]);
END;

IF NOT EXISTS (
    SELECT * FROM [ops].[__EFMigrationsHistory]
    WHERE [MigrationId] = N'20261111070324_CreditAccountPayments'
)
BEGIN
    CREATE UNIQUE INDEX [IX_AccountPayments_TenantId_Number] ON [ops].[AccountPayments] ([TenantId], [Number]);
END;

IF NOT EXISTS (
    SELECT * FROM [ops].[__EFMigrationsHistory]
    WHERE [MigrationId] = N'20261111070324_CreditAccountPayments'
)
BEGIN
    CREATE UNIQUE INDEX [IX_AccountPayments_TenantId_RequestKey] ON [ops].[AccountPayments] ([TenantId], [RequestKey]);
END;

IF NOT EXISTS (
    SELECT * FROM [ops].[__EFMigrationsHistory]
    WHERE [MigrationId] = N'20261111070324_CreditAccountPayments'
)
BEGIN
    CREATE INDEX [IX_AccountPayments_WarehouseId] ON [ops].[AccountPayments] ([WarehouseId]);
END;

IF NOT EXISTS (
    SELECT * FROM [ops].[__EFMigrationsHistory]
    WHERE [MigrationId] = N'20261111070324_CreditAccountPayments'
)
BEGIN
    ALTER TABLE [ops].[Payments] ADD CONSTRAINT [FK_Payments_AccountPayments_AccountPaymentId] FOREIGN KEY ([AccountPaymentId]) REFERENCES [ops].[AccountPayments] ([Id]) ON DELETE NO ACTION;
END;

IF NOT EXISTS (
    SELECT * FROM [ops].[__EFMigrationsHistory]
    WHERE [MigrationId] = N'20261111070324_CreditAccountPayments'
)
BEGIN
    INSERT INTO [ops].[__EFMigrationsHistory] ([MigrationId], [ProductVersion])
    VALUES (N'20261111070324_CreditAccountPayments', N'10.0.15');
END;

COMMIT;
GO

BEGIN TRANSACTION;
IF NOT EXISTS (
    SELECT * FROM [ops].[__EFMigrationsHistory]
    WHERE [MigrationId] = N'20261111072921_AccountCardPayments'
)
BEGIN
    DROP INDEX [IX_CardCharges_InvoiceId_Started] ON [ops].[CardCharges];
END;

IF NOT EXISTS (
    SELECT * FROM [ops].[__EFMigrationsHistory]
    WHERE [MigrationId] = N'20261111072921_AccountCardPayments'
)
BEGIN
    DECLARE @var31 nvarchar(max);
    SELECT @var31 = QUOTENAME([d].[name])
    FROM [sys].[default_constraints] [d]
    INNER JOIN [sys].[columns] [c] ON [d].[parent_column_id] = [c].[column_id] AND [d].[parent_object_id] = [c].[object_id]
    WHERE ([d].[parent_object_id] = OBJECT_ID(N'[ops].[CardCharges]') AND [c].[name] = N'InvoiceId');
    IF @var31 IS NOT NULL EXEC(N'ALTER TABLE [ops].[CardCharges] DROP CONSTRAINT ' + @var31 + ';');
    ALTER TABLE [ops].[CardCharges] ALTER COLUMN [InvoiceId] uniqueidentifier NULL;
END;

IF NOT EXISTS (
    SELECT * FROM [ops].[__EFMigrationsHistory]
    WHERE [MigrationId] = N'20261111072921_AccountCardPayments'
)
BEGIN
    EXEC(N'CREATE UNIQUE INDEX [IX_CardCharges_Account_Started] ON [ops].[CardCharges] ([CustomerId]) WHERE [Status] = 1 AND [InvoiceId] IS NULL');
END;

IF NOT EXISTS (
    SELECT * FROM [ops].[__EFMigrationsHistory]
    WHERE [MigrationId] = N'20261111072921_AccountCardPayments'
)
BEGIN
    EXEC(N'CREATE UNIQUE INDEX [IX_CardCharges_InvoiceId_Started] ON [ops].[CardCharges] ([InvoiceId]) WHERE [Status] = 1 AND [InvoiceId] IS NOT NULL');
END;

IF NOT EXISTS (
    SELECT * FROM [ops].[__EFMigrationsHistory]
    WHERE [MigrationId] = N'20261111072921_AccountCardPayments'
)
BEGIN
    INSERT INTO [ops].[__EFMigrationsHistory] ([MigrationId], [ProductVersion])
    VALUES (N'20261111072921_AccountCardPayments', N'10.0.15');
END;

COMMIT;
GO

BEGIN TRANSACTION;
IF NOT EXISTS (
    SELECT * FROM [ops].[__EFMigrationsHistory]
    WHERE [MigrationId] = N'20261111080327_CreditContracts'
)
BEGIN
    ALTER TABLE [ops].[CreditAccounts] ADD [HasPendingTerms] bit NOT NULL DEFAULT CAST(0 AS bit);
END;

IF NOT EXISTS (
    SELECT * FROM [ops].[__EFMigrationsHistory]
    WHERE [MigrationId] = N'20261111080327_CreditContracts'
)
BEGIN
    ALTER TABLE [ops].[CreditAccounts] ADD [PendingLimit] decimal(14,2) NULL;
END;

IF NOT EXISTS (
    SELECT * FROM [ops].[__EFMigrationsHistory]
    WHERE [MigrationId] = N'20261111080327_CreditContracts'
)
BEGIN
    ALTER TABLE [ops].[CreditAccounts] ADD [PendingTermsDays] int NULL;
END;

IF NOT EXISTS (
    SELECT * FROM [ops].[__EFMigrationsHistory]
    WHERE [MigrationId] = N'20261111080327_CreditContracts'
)
BEGIN
    ALTER TABLE [ops].[CreditAccounts] ADD [SignatureId] uniqueidentifier NULL;
END;

IF NOT EXISTS (
    SELECT * FROM [ops].[__EFMigrationsHistory]
    WHERE [MigrationId] = N'20261111080327_CreditContracts'
)
BEGIN
    ALTER TABLE [ops].[CreditAccounts] ADD [SignatureReminders] int NOT NULL DEFAULT 0;
END;

IF NOT EXISTS (
    SELECT * FROM [ops].[__EFMigrationsHistory]
    WHERE [MigrationId] = N'20261111080327_CreditContracts'
)
BEGIN
    ALTER TABLE [ops].[CreditAccounts] ADD [SignatureRequestedUtc] datetimeoffset NULL;
END;

IF NOT EXISTS (
    SELECT * FROM [ops].[__EFMigrationsHistory]
    WHERE [MigrationId] = N'20261111080327_CreditContracts'
)
BEGIN
    ALTER TABLE [ops].[CreditAccounts] ADD [SignedUtc] datetimeoffset NULL;
END;

IF NOT EXISTS (
    SELECT * FROM [ops].[__EFMigrationsHistory]
    WHERE [MigrationId] = N'20261111080327_CreditContracts'
)
BEGIN
    CREATE TABLE [ops].[CreditContracts] (
        [Id] uniqueidentifier NOT NULL,
        [Version] int NOT NULL,
        [UploadedByUserId] uniqueidentifier NOT NULL,
        [FileKeyEn] varchar(300) NULL,
        [FileKeyFr] varchar(300) NULL,
        [FileKeyEs] varchar(300) NULL,
        [AskedEveryone] bit NOT NULL,
        [RowVersion] rowversion NULL,
        [CreatedUtc] datetimeoffset NOT NULL,
        [LastModifiedUtc] datetimeoffset NULL,
        [TenantId] uniqueidentifier NOT NULL,
        CONSTRAINT [PK_CreditContracts] PRIMARY KEY ([Id])
    );
END;

IF NOT EXISTS (
    SELECT * FROM [ops].[__EFMigrationsHistory]
    WHERE [MigrationId] = N'20261111080327_CreditContracts'
)
BEGIN
    CREATE TABLE [ops].[CreditSignatures] (
        [Id] uniqueidentifier NOT NULL,
        [AccountId] uniqueidentifier NOT NULL,
        [CustomerId] uniqueidentifier NOT NULL,
        [ContractId] uniqueidentifier NOT NULL,
        [ContractVersion] int NOT NULL,
        [Language] varchar(5) NOT NULL,
        [Limit] decimal(14,2) NOT NULL,
        [TermsDays] int NOT NULL,
        [InterestRate] decimal(6,3) NULL,
        [InterestMinimum] decimal(14,2) NULL,
        [TypedName] nvarchar(160) NOT NULL,
        [SignedUtc] datetimeoffset NOT NULL,
        [IpAddress] varchar(64) NULL,
        [UserAgent] nvarchar(400) NULL,
        [SignedFileKey] varchar(300) NULL,
        [RowVersion] rowversion NULL,
        [CreatedUtc] datetimeoffset NOT NULL,
        [LastModifiedUtc] datetimeoffset NULL,
        [TenantId] uniqueidentifier NOT NULL,
        CONSTRAINT [PK_CreditSignatures] PRIMARY KEY ([Id]),
        CONSTRAINT [FK_CreditSignatures_CreditAccounts_AccountId] FOREIGN KEY ([AccountId]) REFERENCES [ops].[CreditAccounts] ([Id]) ON DELETE NO ACTION,
        CONSTRAINT [FK_CreditSignatures_CreditContracts_ContractId] FOREIGN KEY ([ContractId]) REFERENCES [ops].[CreditContracts] ([Id]) ON DELETE NO ACTION,
        CONSTRAINT [FK_CreditSignatures_Customers_CustomerId] FOREIGN KEY ([CustomerId]) REFERENCES [ops].[Customers] ([Id]) ON DELETE NO ACTION
    );
END;

IF NOT EXISTS (
    SELECT * FROM [ops].[__EFMigrationsHistory]
    WHERE [MigrationId] = N'20261111080327_CreditContracts'
)
BEGIN
    EXEC(N'CREATE INDEX [IX_CreditAccounts_TenantId_SignatureRequestedUtc] ON [ops].[CreditAccounts] ([TenantId], [SignatureRequestedUtc]) WHERE [SignatureRequestedUtc] IS NOT NULL');
END;

IF NOT EXISTS (
    SELECT * FROM [ops].[__EFMigrationsHistory]
    WHERE [MigrationId] = N'20261111080327_CreditContracts'
)
BEGIN
    CREATE INDEX [IX_CreditContracts_TenantId] ON [ops].[CreditContracts] ([TenantId]);
END;

IF NOT EXISTS (
    SELECT * FROM [ops].[__EFMigrationsHistory]
    WHERE [MigrationId] = N'20261111080327_CreditContracts'
)
BEGIN
    CREATE UNIQUE INDEX [IX_CreditContracts_TenantId_Version] ON [ops].[CreditContracts] ([TenantId], [Version]);
END;

IF NOT EXISTS (
    SELECT * FROM [ops].[__EFMigrationsHistory]
    WHERE [MigrationId] = N'20261111080327_CreditContracts'
)
BEGIN
    CREATE INDEX [IX_CreditSignatures_AccountId] ON [ops].[CreditSignatures] ([AccountId]);
END;

IF NOT EXISTS (
    SELECT * FROM [ops].[__EFMigrationsHistory]
    WHERE [MigrationId] = N'20261111080327_CreditContracts'
)
BEGIN
    CREATE INDEX [IX_CreditSignatures_ContractId] ON [ops].[CreditSignatures] ([ContractId]);
END;

IF NOT EXISTS (
    SELECT * FROM [ops].[__EFMigrationsHistory]
    WHERE [MigrationId] = N'20261111080327_CreditContracts'
)
BEGIN
    CREATE INDEX [IX_CreditSignatures_CustomerId] ON [ops].[CreditSignatures] ([CustomerId]);
END;

IF NOT EXISTS (
    SELECT * FROM [ops].[__EFMigrationsHistory]
    WHERE [MigrationId] = N'20261111080327_CreditContracts'
)
BEGIN
    CREATE INDEX [IX_CreditSignatures_TenantId] ON [ops].[CreditSignatures] ([TenantId]);
END;

IF NOT EXISTS (
    SELECT * FROM [ops].[__EFMigrationsHistory]
    WHERE [MigrationId] = N'20261111080327_CreditContracts'
)
BEGIN
    CREATE INDEX [IX_CreditSignatures_TenantId_AccountId_SignedUtc] ON [ops].[CreditSignatures] ([TenantId], [AccountId], [SignedUtc]);
END;

IF NOT EXISTS (
    SELECT * FROM [ops].[__EFMigrationsHistory]
    WHERE [MigrationId] = N'20261111080327_CreditContracts'
)
BEGIN
    INSERT INTO [ops].[__EFMigrationsHistory] ([MigrationId], [ProductVersion])
    VALUES (N'20261111080327_CreditContracts', N'10.0.15');
END;

COMMIT;
GO

BEGIN TRANSACTION;
IF NOT EXISTS (
    SELECT * FROM [ops].[__EFMigrationsHistory]
    WHERE [MigrationId] = N'20261111083448_CreditInterest'
)
BEGIN
    ALTER TABLE [ops].[TenantSettings] ADD [ChargeInterest] bit NOT NULL DEFAULT CAST(0 AS bit);
END;

IF NOT EXISTS (
    SELECT * FROM [ops].[__EFMigrationsHistory]
    WHERE [MigrationId] = N'20261111083448_CreditInterest'
)
BEGIN
    ALTER TABLE [ops].[TenantSettings] ADD [InterestMinimum] decimal(14,2) NULL;
END;

IF NOT EXISTS (
    SELECT * FROM [ops].[__EFMigrationsHistory]
    WHERE [MigrationId] = N'20261111083448_CreditInterest'
)
BEGIN
    ALTER TABLE [ops].[TenantSettings] ADD [InterestMonthlyRate] decimal(6,3) NULL;
END;

IF NOT EXISTS (
    SELECT * FROM [ops].[__EFMigrationsHistory]
    WHERE [MigrationId] = N'20261111083448_CreditInterest'
)
BEGIN
    ALTER TABLE [ops].[CreditAccounts] ADD [InterestMonth] varchar(7) NULL;
END;

IF NOT EXISTS (
    SELECT * FROM [ops].[__EFMigrationsHistory]
    WHERE [MigrationId] = N'20261111083448_CreditInterest'
)
BEGIN
    INSERT INTO [ops].[__EFMigrationsHistory] ([MigrationId], [ProductVersion])
    VALUES (N'20261111083448_CreditInterest', N'10.0.15');
END;

COMMIT;
GO

BEGIN TRANSACTION;
IF NOT EXISTS (
    SELECT * FROM [ops].[__EFMigrationsHistory]
    WHERE [MigrationId] = N'20261119182734_SiteContact'
)
BEGIN
    ALTER TABLE [ops].[TenantBrands] ADD [Draft_ContactEmail] nvarchar(254) NULL;
END;

IF NOT EXISTS (
    SELECT * FROM [ops].[__EFMigrationsHistory]
    WHERE [MigrationId] = N'20261119182734_SiteContact'
)
BEGIN
    ALTER TABLE [ops].[TenantBrands] ADD [Draft_ContactHours] nvarchar(120) NULL;
END;

IF NOT EXISTS (
    SELECT * FROM [ops].[__EFMigrationsHistory]
    WHERE [MigrationId] = N'20261119182734_SiteContact'
)
BEGIN
    ALTER TABLE [ops].[TenantBrands] ADD [Published_ContactEmail] nvarchar(254) NULL;
END;

IF NOT EXISTS (
    SELECT * FROM [ops].[__EFMigrationsHistory]
    WHERE [MigrationId] = N'20261119182734_SiteContact'
)
BEGIN
    ALTER TABLE [ops].[TenantBrands] ADD [Published_ContactHours] nvarchar(120) NULL;
END;

IF NOT EXISTS (
    SELECT * FROM [ops].[__EFMigrationsHistory]
    WHERE [MigrationId] = N'20261119182734_SiteContact'
)
BEGIN
    INSERT INTO [ops].[__EFMigrationsHistory] ([MigrationId], [ProductVersion])
    VALUES (N'20261119182734_SiteContact', N'10.0.15');
END;

COMMIT;
GO

BEGIN TRANSACTION;
IF NOT EXISTS (
    SELECT * FROM [ops].[__EFMigrationsHistory]
    WHERE [MigrationId] = N'20261119190609_CountryContactPhonesOnly'
)
BEGIN
    DECLARE @var32 nvarchar(max);
    SELECT @var32 = QUOTENAME([d].[name])
    FROM [sys].[default_constraints] [d]
    INNER JOIN [sys].[columns] [c] ON [d].[parent_column_id] = [c].[column_id] AND [d].[parent_object_id] = [c].[object_id]
    WHERE ([d].[parent_object_id] = OBJECT_ID(N'[ops].[CountryContacts]') AND [c].[name] = N'Email');
    IF @var32 IS NOT NULL EXEC(N'ALTER TABLE [ops].[CountryContacts] DROP CONSTRAINT ' + @var32 + ';');
    ALTER TABLE [ops].[CountryContacts] DROP COLUMN [Email];
END;

IF NOT EXISTS (
    SELECT * FROM [ops].[__EFMigrationsHistory]
    WHERE [MigrationId] = N'20261119190609_CountryContactPhonesOnly'
)
BEGIN
    DECLARE @var33 nvarchar(max);
    SELECT @var33 = QUOTENAME([d].[name])
    FROM [sys].[default_constraints] [d]
    INNER JOIN [sys].[columns] [c] ON [d].[parent_column_id] = [c].[column_id] AND [d].[parent_object_id] = [c].[object_id]
    WHERE ([d].[parent_object_id] = OBJECT_ID(N'[ops].[CountryContacts]') AND [c].[name] = N'Hours');
    IF @var33 IS NOT NULL EXEC(N'ALTER TABLE [ops].[CountryContacts] DROP CONSTRAINT ' + @var33 + ';');
    ALTER TABLE [ops].[CountryContacts] DROP COLUMN [Hours];
END;

IF NOT EXISTS (
    SELECT * FROM [ops].[__EFMigrationsHistory]
    WHERE [MigrationId] = N'20261119190609_CountryContactPhonesOnly'
)
BEGIN
    DECLARE @var34 nvarchar(max);
    SELECT @var34 = QUOTENAME([d].[name])
    FROM [sys].[default_constraints] [d]
    INNER JOIN [sys].[columns] [c] ON [d].[parent_column_id] = [c].[column_id] AND [d].[parent_object_id] = [c].[object_id]
    WHERE ([d].[parent_object_id] = OBJECT_ID(N'[ops].[CountryContacts]') AND [c].[name] = N'SortOrder');
    IF @var34 IS NOT NULL EXEC(N'ALTER TABLE [ops].[CountryContacts] DROP CONSTRAINT ' + @var34 + ';');
    ALTER TABLE [ops].[CountryContacts] DROP COLUMN [SortOrder];
END;

IF NOT EXISTS (
    SELECT * FROM [ops].[__EFMigrationsHistory]
    WHERE [MigrationId] = N'20261119190609_CountryContactPhonesOnly'
)
BEGIN
    INSERT INTO [ops].[__EFMigrationsHistory] ([MigrationId], [ProductVersion])
    VALUES (N'20261119190609_CountryContactPhonesOnly', N'10.0.15');
END;

COMMIT;
GO

BEGIN TRANSACTION;
IF NOT EXISTS (
    SELECT * FROM [ops].[__EFMigrationsHistory]
    WHERE [MigrationId] = N'20261119232350_SiteContactHours'
)
BEGIN
    DECLARE @var35 nvarchar(max);
    SELECT @var35 = QUOTENAME([d].[name])
    FROM [sys].[default_constraints] [d]
    INNER JOIN [sys].[columns] [c] ON [d].[parent_column_id] = [c].[column_id] AND [d].[parent_object_id] = [c].[object_id]
    WHERE ([d].[parent_object_id] = OBJECT_ID(N'[ops].[TenantBrands]') AND [c].[name] = N'Published_ContactHours');
    IF @var35 IS NOT NULL EXEC(N'ALTER TABLE [ops].[TenantBrands] DROP CONSTRAINT ' + @var35 + ';');
    ALTER TABLE [ops].[TenantBrands] ALTER COLUMN [Published_ContactHours] nvarchar(200) NULL;
END;

IF NOT EXISTS (
    SELECT * FROM [ops].[__EFMigrationsHistory]
    WHERE [MigrationId] = N'20261119232350_SiteContactHours'
)
BEGIN
    DECLARE @var36 nvarchar(max);
    SELECT @var36 = QUOTENAME([d].[name])
    FROM [sys].[default_constraints] [d]
    INNER JOIN [sys].[columns] [c] ON [d].[parent_column_id] = [c].[column_id] AND [d].[parent_object_id] = [c].[object_id]
    WHERE ([d].[parent_object_id] = OBJECT_ID(N'[ops].[TenantBrands]') AND [c].[name] = N'Draft_ContactHours');
    IF @var36 IS NOT NULL EXEC(N'ALTER TABLE [ops].[TenantBrands] DROP CONSTRAINT ' + @var36 + ';');
    ALTER TABLE [ops].[TenantBrands] ALTER COLUMN [Draft_ContactHours] nvarchar(200) NULL;
END;

IF NOT EXISTS (
    SELECT * FROM [ops].[__EFMigrationsHistory]
    WHERE [MigrationId] = N'20261119232350_SiteContactHours'
)
BEGIN
    INSERT INTO [ops].[__EFMigrationsHistory] ([MigrationId], [ProductVersion])
    VALUES (N'20261119232350_SiteContactHours', N'10.0.15');
END;

COMMIT;
GO

BEGIN TRANSACTION;
IF NOT EXISTS (
    SELECT * FROM [ops].[__EFMigrationsHistory]
    WHERE [MigrationId] = N'20261126042713_CustomerTerms'
)
BEGIN
    CREATE TABLE [ops].[CustomerTermsDocuments] (
        [Id] uniqueidentifier NOT NULL,
        [Kind] tinyint NOT NULL,
        [Version] nvarchar(20) NOT NULL,
        [Status] tinyint NOT NULL,
        [AcceptanceRequired] bit NOT NULL,
        [EffectiveUtc] datetimeoffset NULL,
        [PublishedUtc] datetimeoffset NULL,
        [PublishedByUserId] uniqueidentifier NULL,
        [CreatedByUserId] uniqueidentifier NOT NULL,
        [BodyEn] nvarchar(max) NULL,
        [BodyFr] nvarchar(max) NULL,
        [BodyEs] nvarchar(max) NULL,
        [SummaryEn] nvarchar(500) NULL,
        [SummaryFr] nvarchar(500) NULL,
        [SummaryEs] nvarchar(500) NULL,
        [CreatedUtc] datetimeoffset NOT NULL,
        [LastModifiedUtc] datetimeoffset NULL,
        [TenantId] uniqueidentifier NOT NULL,
        CONSTRAINT [PK_CustomerTermsDocuments] PRIMARY KEY ([Id])
    );
END;

IF NOT EXISTS (
    SELECT * FROM [ops].[__EFMigrationsHistory]
    WHERE [MigrationId] = N'20261126042713_CustomerTerms'
)
BEGIN
    CREATE TABLE [ops].[CustomerTermsAcceptances] (
        [Id] uniqueidentifier NOT NULL,
        [CustomerId] uniqueidentifier NOT NULL,
        [DocumentId] uniqueidentifier NOT NULL,
        [Version] nvarchar(20) NOT NULL,
        [Language] nvarchar(8) NOT NULL,
        [Sha256] varchar(64) NOT NULL,
        [Source] tinyint NOT NULL,
        [AcceptedUtc] datetimeoffset NOT NULL,
        [ClientIp] nvarchar(45) NULL,
        [UserAgent] nvarchar(400) NULL,
        [RecordedByUserId] uniqueidentifier NULL,
        [EvidenceKey] nvarchar(200) NULL,
        [CreatedUtc] datetimeoffset NOT NULL,
        [LastModifiedUtc] datetimeoffset NULL,
        [TenantId] uniqueidentifier NOT NULL,
        CONSTRAINT [PK_CustomerTermsAcceptances] PRIMARY KEY ([Id]),
        CONSTRAINT [FK_CustomerTermsAcceptances_CustomerTermsDocuments_DocumentId] FOREIGN KEY ([DocumentId]) REFERENCES [ops].[CustomerTermsDocuments] ([Id]) ON DELETE NO ACTION,
        CONSTRAINT [FK_CustomerTermsAcceptances_Customers_CustomerId] FOREIGN KEY ([CustomerId]) REFERENCES [ops].[Customers] ([Id]) ON DELETE NO ACTION
    );
END;

IF NOT EXISTS (
    SELECT * FROM [ops].[__EFMigrationsHistory]
    WHERE [MigrationId] = N'20261126042713_CustomerTerms'
)
BEGIN
    CREATE INDEX [IX_CustomerTermsAcceptances_CustomerId] ON [ops].[CustomerTermsAcceptances] ([CustomerId]);
END;

IF NOT EXISTS (
    SELECT * FROM [ops].[__EFMigrationsHistory]
    WHERE [MigrationId] = N'20261126042713_CustomerTerms'
)
BEGIN
    CREATE INDEX [IX_CustomerTermsAcceptances_DocumentId] ON [ops].[CustomerTermsAcceptances] ([DocumentId]);
END;

IF NOT EXISTS (
    SELECT * FROM [ops].[__EFMigrationsHistory]
    WHERE [MigrationId] = N'20261126042713_CustomerTerms'
)
BEGIN
    CREATE INDEX [IX_CustomerTermsAcceptances_TenantId] ON [ops].[CustomerTermsAcceptances] ([TenantId]);
END;

IF NOT EXISTS (
    SELECT * FROM [ops].[__EFMigrationsHistory]
    WHERE [MigrationId] = N'20261126042713_CustomerTerms'
)
BEGIN
    CREATE UNIQUE INDEX [IX_CustomerTermsAcceptances_TenantId_CustomerId_DocumentId] ON [ops].[CustomerTermsAcceptances] ([TenantId], [CustomerId], [DocumentId]);
END;

IF NOT EXISTS (
    SELECT * FROM [ops].[__EFMigrationsHistory]
    WHERE [MigrationId] = N'20261126042713_CustomerTerms'
)
BEGIN
    CREATE INDEX [IX_CustomerTermsAcceptances_TenantId_DocumentId] ON [ops].[CustomerTermsAcceptances] ([TenantId], [DocumentId]);
END;

IF NOT EXISTS (
    SELECT * FROM [ops].[__EFMigrationsHistory]
    WHERE [MigrationId] = N'20261126042713_CustomerTerms'
)
BEGIN
    CREATE INDEX [IX_CustomerTermsDocuments_TenantId] ON [ops].[CustomerTermsDocuments] ([TenantId]);
END;

IF NOT EXISTS (
    SELECT * FROM [ops].[__EFMigrationsHistory]
    WHERE [MigrationId] = N'20261126042713_CustomerTerms'
)
BEGIN
    CREATE INDEX [IX_CustomerTermsDocuments_TenantId_Kind_Status_EffectiveUtc] ON [ops].[CustomerTermsDocuments] ([TenantId], [Kind], [Status], [EffectiveUtc]);
END;

IF NOT EXISTS (
    SELECT * FROM [ops].[__EFMigrationsHistory]
    WHERE [MigrationId] = N'20261126042713_CustomerTerms'
)
BEGIN
    CREATE UNIQUE INDEX [IX_CustomerTermsDocuments_TenantId_Kind_Version] ON [ops].[CustomerTermsDocuments] ([TenantId], [Kind], [Version]);
END;

IF NOT EXISTS (
    SELECT * FROM [ops].[__EFMigrationsHistory]
    WHERE [MigrationId] = N'20261126042713_CustomerTerms'
)
BEGIN
    INSERT INTO [ops].[__EFMigrationsHistory] ([MigrationId], [ProductVersion])
    VALUES (N'20261126042713_CustomerTerms', N'10.0.15');
END;

COMMIT;
GO

BEGIN TRANSACTION;
IF NOT EXISTS (
    SELECT * FROM [ops].[__EFMigrationsHistory]
    WHERE [MigrationId] = N'20261126162525_CustomerTermsEmails'
)
BEGIN
    ALTER TABLE [ops].[CustomerTermsDocuments] ADD [EmailCursor] uniqueidentifier NULL;
END;

IF NOT EXISTS (
    SELECT * FROM [ops].[__EFMigrationsHistory]
    WHERE [MigrationId] = N'20261126162525_CustomerTermsEmails'
)
BEGIN
    ALTER TABLE [ops].[CustomerTermsDocuments] ADD [EmailCustomers] bit NOT NULL DEFAULT CAST(0 AS bit);
END;

IF NOT EXISTS (
    SELECT * FROM [ops].[__EFMigrationsHistory]
    WHERE [MigrationId] = N'20261126162525_CustomerTermsEmails'
)
BEGIN
    ALTER TABLE [ops].[CustomerTermsDocuments] ADD [EmailedUtc] datetimeoffset NULL;
END;

IF NOT EXISTS (
    SELECT * FROM [ops].[__EFMigrationsHistory]
    WHERE [MigrationId] = N'20261126162525_CustomerTermsEmails'
)
BEGIN
    INSERT INTO [ops].[__EFMigrationsHistory] ([MigrationId], [ProductVersion])
    VALUES (N'20261126162525_CustomerTermsEmails', N'10.0.15');
END;

COMMIT;
GO

BEGIN TRANSACTION;
IF NOT EXISTS (
    SELECT * FROM [ops].[__EFMigrationsHistory]
    WHERE [MigrationId] = N'20261126162600_CompanyDataExport'
)
BEGIN
    CREATE TABLE [ops].[DataExports] (
        [Id] uniqueidentifier NOT NULL,
        [RequestedByUserId] uniqueidentifier NULL,
        [PlatformRequestId] uniqueidentifier NULL,
        [RecipientEmail] nvarchar(320) NULL,
        [LinkHash] varchar(64) NULL,
        [Status] tinyint NOT NULL,
        [StartedUtc] datetimeoffset NULL,
        [ReadyUtc] datetimeoffset NULL,
        [ExpiresUtc] datetimeoffset NULL,
        [FileKey] nvarchar(200) NULL,
        [SizeBytes] bigint NOT NULL,
        [Tables] int NOT NULL,
        [Rows] bigint NOT NULL,
        [Downloads] int NOT NULL,
        [LastDownloadUtc] datetimeoffset NULL,
        [FailureCode] nvarchar(100) NULL,
        [CreatedUtc] datetimeoffset NOT NULL,
        [LastModifiedUtc] datetimeoffset NULL,
        [TenantId] uniqueidentifier NOT NULL,
        CONSTRAINT [PK_DataExports] PRIMARY KEY ([Id])
    );
END;

IF NOT EXISTS (
    SELECT * FROM [ops].[__EFMigrationsHistory]
    WHERE [MigrationId] = N'20261126162600_CompanyDataExport'
)
BEGIN
    EXEC(N'CREATE UNIQUE INDEX [IX_DataExports_LinkHash] ON [ops].[DataExports] ([LinkHash]) WHERE [LinkHash] IS NOT NULL');
END;

IF NOT EXISTS (
    SELECT * FROM [ops].[__EFMigrationsHistory]
    WHERE [MigrationId] = N'20261126162600_CompanyDataExport'
)
BEGIN
    CREATE INDEX [IX_DataExports_TenantId] ON [ops].[DataExports] ([TenantId]);
END;

IF NOT EXISTS (
    SELECT * FROM [ops].[__EFMigrationsHistory]
    WHERE [MigrationId] = N'20261126162600_CompanyDataExport'
)
BEGIN
    CREATE INDEX [IX_DataExports_TenantId_Status] ON [ops].[DataExports] ([TenantId], [Status]);
END;

IF NOT EXISTS (
    SELECT * FROM [ops].[__EFMigrationsHistory]
    WHERE [MigrationId] = N'20261126162600_CompanyDataExport'
)
BEGIN
    INSERT INTO [ops].[__EFMigrationsHistory] ([MigrationId], [ProductVersion])
    VALUES (N'20261126162600_CompanyDataExport', N'10.0.15');
END;

COMMIT;
GO

BEGIN TRANSACTION;
IF NOT EXISTS (
    SELECT * FROM [ops].[__EFMigrationsHistory]
    WHERE [MigrationId] = N'20261127071433_DataDeletions'
)
BEGIN
    CREATE TABLE [ops].[DataDeletions] (
        [Id] uniqueidentifier NOT NULL,
        [PlatformRequestId] uniqueidentifier NOT NULL,
        [Status] tinyint NOT NULL,
        [StartedUtc] datetimeoffset NULL,
        [DoneUtc] datetimeoffset NULL,
        [Rows] bigint NOT NULL,
        [Files] int NOT NULL,
        [Rounds] int NOT NULL,
        [LastError] nvarchar(200) NULL,
        [CreatedUtc] datetimeoffset NOT NULL,
        [LastModifiedUtc] datetimeoffset NULL,
        [TenantId] uniqueidentifier NOT NULL,
        CONSTRAINT [PK_DataDeletions] PRIMARY KEY ([Id])
    );
END;

IF NOT EXISTS (
    SELECT * FROM [ops].[__EFMigrationsHistory]
    WHERE [MigrationId] = N'20261127071433_DataDeletions'
)
BEGIN
    CREATE UNIQUE INDEX [IX_DataDeletions_PlatformRequestId] ON [ops].[DataDeletions] ([PlatformRequestId]);
END;

IF NOT EXISTS (
    SELECT * FROM [ops].[__EFMigrationsHistory]
    WHERE [MigrationId] = N'20261127071433_DataDeletions'
)
BEGIN
    CREATE INDEX [IX_DataDeletions_TenantId] ON [ops].[DataDeletions] ([TenantId]);
END;

IF NOT EXISTS (
    SELECT * FROM [ops].[__EFMigrationsHistory]
    WHERE [MigrationId] = N'20261127071433_DataDeletions'
)
BEGIN
    CREATE INDEX [IX_DataDeletions_TenantId_Status] ON [ops].[DataDeletions] ([TenantId], [Status]);
END;

IF NOT EXISTS (
    SELECT * FROM [ops].[__EFMigrationsHistory]
    WHERE [MigrationId] = N'20261127071433_DataDeletions'
)
BEGIN
    INSERT INTO [ops].[__EFMigrationsHistory] ([MigrationId], [ProductVersion])
    VALUES (N'20261127071433_DataDeletions', N'10.0.15');
END;

COMMIT;
GO

BEGIN TRANSACTION;
IF NOT EXISTS (
    SELECT * FROM [ops].[__EFMigrationsHistory]
    WHERE [MigrationId] = N'20261202053741_DoorPickupAreas'
)
BEGIN
    ALTER TABLE [ops].[TenantSettings] ADD [DoorPickupOffered] bit NOT NULL DEFAULT CAST(0 AS bit);
END;

IF NOT EXISTS (
    SELECT * FROM [ops].[__EFMigrationsHistory]
    WHERE [MigrationId] = N'20261202053741_DoorPickupAreas'
)
BEGIN
    CREATE TABLE [ops].[CollectionAreas] (
        [Id] uniqueidentifier NOT NULL,
        [Name] nvarchar(80) NOT NULL,
        [WarehouseId] uniqueidentifier NOT NULL,
        [PostalCodes] varchar(4000) NOT NULL,
        [Cities] nvarchar(4000) NOT NULL,
        [Weekdays] int NOT NULL,
        [WindowFrom] time NOT NULL,
        [WindowTo] time NOT NULL,
        [CutoffDays] int NOT NULL,
        [CutoffTime] time NOT NULL,
        [Capacity] int NULL,
        [Fee] int NOT NULL,
        [FeeAmount] decimal(12,2) NOT NULL,
        [FreeFromPieces] int NULL,
        [MissedFee] decimal(12,2) NULL,
        [IsActive] bit NOT NULL,
        [RowVersion] rowversion NULL,
        [CreatedUtc] datetimeoffset NOT NULL,
        [LastModifiedUtc] datetimeoffset NULL,
        [TenantId] uniqueidentifier NOT NULL,
        [Dates] nvarchar(max) NULL,
        CONSTRAINT [PK_CollectionAreas] PRIMARY KEY ([Id]),
        CONSTRAINT [FK_CollectionAreas_Warehouses_WarehouseId] FOREIGN KEY ([WarehouseId]) REFERENCES [ops].[Warehouses] ([Id]) ON DELETE NO ACTION
    );
END;

IF NOT EXISTS (
    SELECT * FROM [ops].[__EFMigrationsHistory]
    WHERE [MigrationId] = N'20261202053741_DoorPickupAreas'
)
BEGIN
    CREATE INDEX [IX_CollectionAreas_TenantId] ON [ops].[CollectionAreas] ([TenantId]);
END;

IF NOT EXISTS (
    SELECT * FROM [ops].[__EFMigrationsHistory]
    WHERE [MigrationId] = N'20261202053741_DoorPickupAreas'
)
BEGIN
    CREATE UNIQUE INDEX [IX_CollectionAreas_TenantId_Name] ON [ops].[CollectionAreas] ([TenantId], [Name]);
END;

IF NOT EXISTS (
    SELECT * FROM [ops].[__EFMigrationsHistory]
    WHERE [MigrationId] = N'20261202053741_DoorPickupAreas'
)
BEGIN
    CREATE INDEX [IX_CollectionAreas_WarehouseId] ON [ops].[CollectionAreas] ([WarehouseId]);
END;

IF NOT EXISTS (
    SELECT * FROM [ops].[__EFMigrationsHistory]
    WHERE [MigrationId] = N'20261202053741_DoorPickupAreas'
)
BEGIN
    INSERT INTO [ops].[__EFMigrationsHistory] ([MigrationId], [ProductVersion])
    VALUES (N'20261202053741_DoorPickupAreas', N'10.0.15');
END;

COMMIT;
GO

BEGIN TRANSACTION;
IF NOT EXISTS (
    SELECT * FROM [ops].[__EFMigrationsHistory]
    WHERE [MigrationId] = N'20261202062257_DoorPickupRequests'
)
BEGIN
    CREATE TABLE [ops].[CollectionRequests] (
        [Id] uniqueidentifier NOT NULL,
        [Number] varchar(40) NOT NULL,
        [CustomerId] uniqueidentifier NOT NULL,
        [ShipmentId] uniqueidentifier NOT NULL,
        [AreaId] uniqueidentifier NOT NULL,
        [WarehouseId] uniqueidentifier NOT NULL,
        [PickupDate] date NOT NULL,
        [ReadyFrom] time NOT NULL,
        [Address_Line1] nvarchar(200) NOT NULL,
        [Address_Line2] nvarchar(200) NULL,
        [Address_City] nvarchar(100) NOT NULL,
        [Address_Region] nvarchar(100) NULL,
        [Address_PostalCode] nvarchar(20) NULL,
        [Address_CountryCode] char(2) NOT NULL,
        [Phone] nvarchar(30) NOT NULL,
        [Pieces] int NOT NULL,
        [Weight] decimal(12,3) NULL,
        [Contents] nvarchar(300) NOT NULL,
        [Note] nvarchar(300) NULL,
        [Fee] int NOT NULL,
        [FeeAmount] decimal(12,2) NOT NULL,
        [FreeFromPieces] int NULL,
        [MissedFee] decimal(12,2) NULL,
        [Status] int NOT NULL,
        [CancelReason] nvarchar(300) NULL,
        [CancelledByCustomer] bit NULL,
        [BookedByUserId] uniqueidentifier NULL,
        [RequestKey] uniqueidentifier NULL,
        [RowVersion] rowversion NULL,
        [CreatedUtc] datetimeoffset NOT NULL,
        [LastModifiedUtc] datetimeoffset NULL,
        [TenantId] uniqueidentifier NOT NULL,
        CONSTRAINT [PK_CollectionRequests] PRIMARY KEY ([Id]),
        CONSTRAINT [FK_CollectionRequests_CollectionAreas_AreaId] FOREIGN KEY ([AreaId]) REFERENCES [ops].[CollectionAreas] ([Id]) ON DELETE NO ACTION,
        CONSTRAINT [FK_CollectionRequests_Customers_CustomerId] FOREIGN KEY ([CustomerId]) REFERENCES [ops].[Customers] ([Id]) ON DELETE NO ACTION,
        CONSTRAINT [FK_CollectionRequests_Shipments_ShipmentId] FOREIGN KEY ([ShipmentId]) REFERENCES [ops].[Shipments] ([Id]) ON DELETE NO ACTION,
        CONSTRAINT [FK_CollectionRequests_Warehouses_WarehouseId] FOREIGN KEY ([WarehouseId]) REFERENCES [ops].[Warehouses] ([Id]) ON DELETE NO ACTION
    );
END;

IF NOT EXISTS (
    SELECT * FROM [ops].[__EFMigrationsHistory]
    WHERE [MigrationId] = N'20261202062257_DoorPickupRequests'
)
BEGIN
    CREATE INDEX [IX_CollectionRequests_AreaId] ON [ops].[CollectionRequests] ([AreaId]);
END;

IF NOT EXISTS (
    SELECT * FROM [ops].[__EFMigrationsHistory]
    WHERE [MigrationId] = N'20261202062257_DoorPickupRequests'
)
BEGIN
    CREATE INDEX [IX_CollectionRequests_CustomerId] ON [ops].[CollectionRequests] ([CustomerId]);
END;

IF NOT EXISTS (
    SELECT * FROM [ops].[__EFMigrationsHistory]
    WHERE [MigrationId] = N'20261202062257_DoorPickupRequests'
)
BEGIN
    CREATE INDEX [IX_CollectionRequests_ShipmentId] ON [ops].[CollectionRequests] ([ShipmentId]);
END;

IF NOT EXISTS (
    SELECT * FROM [ops].[__EFMigrationsHistory]
    WHERE [MigrationId] = N'20261202062257_DoorPickupRequests'
)
BEGIN
    CREATE INDEX [IX_CollectionRequests_TenantId] ON [ops].[CollectionRequests] ([TenantId]);
END;

IF NOT EXISTS (
    SELECT * FROM [ops].[__EFMigrationsHistory]
    WHERE [MigrationId] = N'20261202062257_DoorPickupRequests'
)
BEGIN
    CREATE INDEX [IX_CollectionRequests_TenantId_AreaId_PickupDate] ON [ops].[CollectionRequests] ([TenantId], [AreaId], [PickupDate]);
END;

IF NOT EXISTS (
    SELECT * FROM [ops].[__EFMigrationsHistory]
    WHERE [MigrationId] = N'20261202062257_DoorPickupRequests'
)
BEGIN
    CREATE INDEX [IX_CollectionRequests_TenantId_CustomerId] ON [ops].[CollectionRequests] ([TenantId], [CustomerId]);
END;

IF NOT EXISTS (
    SELECT * FROM [ops].[__EFMigrationsHistory]
    WHERE [MigrationId] = N'20261202062257_DoorPickupRequests'
)
BEGIN
    CREATE UNIQUE INDEX [IX_CollectionRequests_TenantId_Number] ON [ops].[CollectionRequests] ([TenantId], [Number]);
END;

IF NOT EXISTS (
    SELECT * FROM [ops].[__EFMigrationsHistory]
    WHERE [MigrationId] = N'20261202062257_DoorPickupRequests'
)
BEGIN
    EXEC(N'CREATE UNIQUE INDEX [IX_CollectionRequests_TenantId_RequestKey] ON [ops].[CollectionRequests] ([TenantId], [RequestKey]) WHERE [RequestKey] IS NOT NULL');
END;

IF NOT EXISTS (
    SELECT * FROM [ops].[__EFMigrationsHistory]
    WHERE [MigrationId] = N'20261202062257_DoorPickupRequests'
)
BEGIN
    CREATE INDEX [IX_CollectionRequests_WarehouseId] ON [ops].[CollectionRequests] ([WarehouseId]);
END;

IF NOT EXISTS (
    SELECT * FROM [ops].[__EFMigrationsHistory]
    WHERE [MigrationId] = N'20261202062257_DoorPickupRequests'
)
BEGIN
    INSERT INTO [ops].[__EFMigrationsHistory] ([MigrationId], [ProductVersion])
    VALUES (N'20261202062257_DoorPickupRequests', N'10.0.15');
END;

COMMIT;
GO

BEGIN TRANSACTION;
IF NOT EXISTS (
    SELECT * FROM [ops].[__EFMigrationsHistory]
    WHERE [MigrationId] = N'20261202074217_DoorPickupRoutes'
)
BEGIN
    DROP INDEX [IX_DeliveryStops_TenantId_RouteId_ShipmentId] ON [ops].[DeliveryStops];
END;

IF NOT EXISTS (
    SELECT * FROM [ops].[__EFMigrationsHistory]
    WHERE [MigrationId] = N'20261202074217_DoorPickupRoutes'
)
BEGIN
    ALTER TABLE [ops].[TenantSettings] ADD [DoorPickupEmails] bit NOT NULL DEFAULT CAST(1 AS bit);
END;

IF NOT EXISTS (
    SELECT * FROM [ops].[__EFMigrationsHistory]
    WHERE [MigrationId] = N'20261202074217_DoorPickupRoutes'
)
BEGIN
    ALTER TABLE [ops].[DeliveryStops] ADD [CollectionRequestId] uniqueidentifier NULL;
END;

IF NOT EXISTS (
    SELECT * FROM [ops].[__EFMigrationsHistory]
    WHERE [MigrationId] = N'20261202074217_DoorPickupRoutes'
)
BEGIN
    ALTER TABLE [ops].[DeliveryStops] ADD [Kind] int NOT NULL DEFAULT 1;
END;

IF NOT EXISTS (
    SELECT * FROM [ops].[__EFMigrationsHistory]
    WHERE [MigrationId] = N'20261202074217_DoorPickupRoutes'
)
BEGIN
    ALTER TABLE [ops].[DeliveryStops] ADD [PiecesTaken] int NULL;
END;

IF NOT EXISTS (
    SELECT * FROM [ops].[__EFMigrationsHistory]
    WHERE [MigrationId] = N'20261202074217_DoorPickupRoutes'
)
BEGIN
    ALTER TABLE [ops].[CollectionRequests] ADD [InvoiceId] uniqueidentifier NULL;
END;

IF NOT EXISTS (
    SELECT * FROM [ops].[__EFMigrationsHistory]
    WHERE [MigrationId] = N'20261202074217_DoorPickupRoutes'
)
BEGIN
    ALTER TABLE [ops].[CollectionRequests] ADD [MissNote] nvarchar(300) NULL;
END;

IF NOT EXISTS (
    SELECT * FROM [ops].[__EFMigrationsHistory]
    WHERE [MigrationId] = N'20261202074217_DoorPickupRoutes'
)
BEGIN
    ALTER TABLE [ops].[CollectionRequests] ADD [MissReason] varchar(40) NULL;
END;

IF NOT EXISTS (
    SELECT * FROM [ops].[__EFMigrationsHistory]
    WHERE [MigrationId] = N'20261202074217_DoorPickupRoutes'
)
BEGIN
    ALTER TABLE [ops].[CollectionRequests] ADD [PickedUpUtc] datetimeoffset NULL;
END;

IF NOT EXISTS (
    SELECT * FROM [ops].[__EFMigrationsHistory]
    WHERE [MigrationId] = N'20261202074217_DoorPickupRoutes'
)
BEGIN
    ALTER TABLE [ops].[CollectionRequests] ADD [PiecesTaken] int NULL;
END;

IF NOT EXISTS (
    SELECT * FROM [ops].[__EFMigrationsHistory]
    WHERE [MigrationId] = N'20261202074217_DoorPickupRoutes'
)
BEGIN
    ALTER TABLE [ops].[CollectionRequests] ADD [ReceivedByUserId] uniqueidentifier NULL;
END;

IF NOT EXISTS (
    SELECT * FROM [ops].[__EFMigrationsHistory]
    WHERE [MigrationId] = N'20261202074217_DoorPickupRoutes'
)
BEGIN
    ALTER TABLE [ops].[CollectionRequests] ADD [ReceivedUtc] datetimeoffset NULL;
END;

IF NOT EXISTS (
    SELECT * FROM [ops].[__EFMigrationsHistory]
    WHERE [MigrationId] = N'20261202074217_DoorPickupRoutes'
)
BEGIN
    ALTER TABLE [ops].[CollectionRequests] ADD [RouteId] uniqueidentifier NULL;
END;

IF NOT EXISTS (
    SELECT * FROM [ops].[__EFMigrationsHistory]
    WHERE [MigrationId] = N'20261202074217_DoorPickupRoutes'
)
BEGIN
    ALTER TABLE [ops].[CollectionRequests] ADD [Withdrawn] bit NOT NULL DEFAULT CAST(0 AS bit);
END;

IF NOT EXISTS (
    SELECT * FROM [ops].[__EFMigrationsHistory]
    WHERE [MigrationId] = N'20261202074217_DoorPickupRoutes'
)
BEGIN
    EXEC(N'CREATE UNIQUE INDEX [IX_DeliveryStops_TenantId_RouteId_CollectionRequestId] ON [ops].[DeliveryStops] ([TenantId], [RouteId], [CollectionRequestId]) WHERE [CollectionRequestId] IS NOT NULL');
END;

IF NOT EXISTS (
    SELECT * FROM [ops].[__EFMigrationsHistory]
    WHERE [MigrationId] = N'20261202074217_DoorPickupRoutes'
)
BEGIN
    EXEC(N'CREATE UNIQUE INDEX [IX_DeliveryStops_TenantId_RouteId_ShipmentId] ON [ops].[DeliveryStops] ([TenantId], [RouteId], [ShipmentId]) WHERE [Kind] = 1');
END;

IF NOT EXISTS (
    SELECT * FROM [ops].[__EFMigrationsHistory]
    WHERE [MigrationId] = N'20261202074217_DoorPickupRoutes'
)
BEGIN
    CREATE INDEX [IX_CollectionRequests_TenantId_ShipmentId] ON [ops].[CollectionRequests] ([TenantId], [ShipmentId]);
END;

IF NOT EXISTS (
    SELECT * FROM [ops].[__EFMigrationsHistory]
    WHERE [MigrationId] = N'20261202074217_DoorPickupRoutes'
)
BEGIN
    CREATE INDEX [IX_CollectionRequests_TenantId_WarehouseId_Status_PickupDate] ON [ops].[CollectionRequests] ([TenantId], [WarehouseId], [Status], [PickupDate]);
END;

IF NOT EXISTS (
    SELECT * FROM [ops].[__EFMigrationsHistory]
    WHERE [MigrationId] = N'20261202074217_DoorPickupRoutes'
)
BEGIN
    INSERT INTO [ops].[__EFMigrationsHistory] ([MigrationId], [ProductVersion])
    VALUES (N'20261202074217_DoorPickupRoutes', N'10.0.15');
END;

COMMIT;
GO

BEGIN TRANSACTION;
IF NOT EXISTS (
    SELECT * FROM [ops].[__EFMigrationsHistory]
    WHERE [MigrationId] = N'20261202170237_DoorPickupPolicy'
)
BEGIN
    ALTER TABLE [ops].[TenantSettings] ADD [DoorPickupNotices] int NOT NULL DEFAULT 15;
END;

IF NOT EXISTS (
    SELECT * FROM [ops].[__EFMigrationsHistory]
    WHERE [MigrationId] = N'20261202170237_DoorPickupPolicy'
)
BEGIN
    EXEC(N'UPDATE [ops].[TenantSettings] SET [DoorPickupNotices] = 0 WHERE [DoorPickupEmails] = 0');
END;

IF NOT EXISTS (
    SELECT * FROM [ops].[__EFMigrationsHistory]
    WHERE [MigrationId] = N'20261202170237_DoorPickupPolicy'
)
BEGIN
    DECLARE @var37 nvarchar(max);
    SELECT @var37 = QUOTENAME([d].[name])
    FROM [sys].[default_constraints] [d]
    INNER JOIN [sys].[columns] [c] ON [d].[parent_column_id] = [c].[column_id] AND [d].[parent_object_id] = [c].[object_id]
    WHERE ([d].[parent_object_id] = OBJECT_ID(N'[ops].[TenantSettings]') AND [c].[name] = N'DoorPickupEmails');
    IF @var37 IS NOT NULL EXEC(N'ALTER TABLE [ops].[TenantSettings] DROP CONSTRAINT ' + @var37 + ';');
    ALTER TABLE [ops].[TenantSettings] DROP COLUMN [DoorPickupEmails];
END;

IF NOT EXISTS (
    SELECT * FROM [ops].[__EFMigrationsHistory]
    WHERE [MigrationId] = N'20261202170237_DoorPickupPolicy'
)
BEGIN
    ALTER TABLE [ops].[TenantSettings] ADD [DoorPickupCashAtDoor] bit NOT NULL DEFAULT CAST(0 AS bit);
END;

IF NOT EXISTS (
    SELECT * FROM [ops].[__EFMigrationsHistory]
    WHERE [MigrationId] = N'20261202170237_DoorPickupPolicy'
)
BEGIN
    ALTER TABLE [ops].[CollectionRequests] ADD [Kinds] nvarchar(max) NULL;
END;

IF NOT EXISTS (
    SELECT * FROM [ops].[__EFMigrationsHistory]
    WHERE [MigrationId] = N'20261202170237_DoorPickupPolicy'
)
BEGIN
    ALTER TABLE [ops].[CollectionRequests] ADD [PaidAtDoor] bit NOT NULL DEFAULT CAST(0 AS bit);
END;

IF NOT EXISTS (
    SELECT * FROM [ops].[__EFMigrationsHistory]
    WHERE [MigrationId] = N'20261202170237_DoorPickupPolicy'
)
BEGIN
    INSERT INTO [ops].[__EFMigrationsHistory] ([MigrationId], [ProductVersion])
    VALUES (N'20261202170237_DoorPickupPolicy', N'10.0.15');
END;

COMMIT;
GO

BEGIN TRANSACTION;
IF NOT EXISTS (
    SELECT * FROM [ops].[__EFMigrationsHistory]
    WHERE [MigrationId] = N'20261203093646_ReminderDays'
)
BEGIN
    ALTER TABLE [ops].[TenantSettings] ADD [ReminderDaysText] nvarchar(40) NOT NULL DEFAULT N'7,14,21,25';
END;

IF NOT EXISTS (
    SELECT * FROM [ops].[__EFMigrationsHistory]
    WHERE [MigrationId] = N'20261203093646_ReminderDays'
)
BEGIN
    INSERT INTO [ops].[__EFMigrationsHistory] ([MigrationId], [ProductVersion])
    VALUES (N'20261203093646_ReminderDays', N'10.0.15');
END;

COMMIT;
GO

BEGIN TRANSACTION;
IF NOT EXISTS (
    SELECT * FROM [ops].[__EFMigrationsHistory]
    WHERE [MigrationId] = N'20261203095647_CompanyMail'
)
BEGIN
    CREATE TABLE [ops].[CompanyMails] (
        [Id] uniqueidentifier NOT NULL,
        [FromAddress] nvarchar(254) NOT NULL,
        [FromName] nvarchar(120) NOT NULL,
        [ReplyTo] nvarchar(254) NULL,
        [Host] varchar(253) NOT NULL,
        [Port] int NOT NULL,
        [UseTls] bit NOT NULL,
        [UserName] nvarchar(254) NOT NULL,
        [PasswordProtected] varchar(2000) NOT NULL,
        [State] int NOT NULL,
        [StateUtc] datetimeoffset NOT NULL,
        [TestedUtc] datetimeoffset NULL,
        [ProblemReason] nvarchar(300) NULL,
        [NextTryUtc] datetimeoffset NULL,
        [AlertedUtc] datetimeoffset NULL,
        [ChangedByUserId] uniqueidentifier NOT NULL,
        [RowVersion] rowversion NULL,
        [CreatedUtc] datetimeoffset NOT NULL,
        [LastModifiedUtc] datetimeoffset NULL,
        [TenantId] uniqueidentifier NOT NULL,
        CONSTRAINT [PK_CompanyMails] PRIMARY KEY ([Id])
    );
END;

IF NOT EXISTS (
    SELECT * FROM [ops].[__EFMigrationsHistory]
    WHERE [MigrationId] = N'20261203095647_CompanyMail'
)
BEGIN
    CREATE TABLE [ops].[HeldEmails] (
        [Id] uniqueidentifier NOT NULL,
        [Kind] varchar(60) NOT NULL,
        [ToAddress] nvarchar(254) NOT NULL,
        [ToName] nvarchar(200) NOT NULL,
        [FromName] nvarchar(200) NOT NULL,
        [Language] varchar(8) NOT NULL,
        [Subject] nvarchar(400) NOT NULL,
        [Body] nvarchar(max) NOT NULL,
        [Button] nvarchar(200) NULL,
        [Footer] nvarchar(2000) NOT NULL,
        [ReplyTo] nvarchar(254) NULL,
        [AttachmentName] nvarchar(260) NULL,
        [AttachmentType] varchar(100) NULL,
        [AttachmentContent] varbinary(max) NULL,
        [ExpiresUtc] datetimeoffset NOT NULL,
        [Status] int NOT NULL,
        [DoneUtc] datetimeoffset NULL,
        [CreatedUtc] datetimeoffset NOT NULL,
        [LastModifiedUtc] datetimeoffset NULL,
        [TenantId] uniqueidentifier NOT NULL,
        CONSTRAINT [PK_HeldEmails] PRIMARY KEY ([Id])
    );
END;

IF NOT EXISTS (
    SELECT * FROM [ops].[__EFMigrationsHistory]
    WHERE [MigrationId] = N'20261203095647_CompanyMail'
)
BEGIN
    CREATE INDEX [IX_CompanyMails_State_NextTryUtc] ON [ops].[CompanyMails] ([State], [NextTryUtc]);
END;

IF NOT EXISTS (
    SELECT * FROM [ops].[__EFMigrationsHistory]
    WHERE [MigrationId] = N'20261203095647_CompanyMail'
)
BEGIN
    CREATE UNIQUE INDEX [IX_CompanyMails_TenantId] ON [ops].[CompanyMails] ([TenantId]);
END;

IF NOT EXISTS (
    SELECT * FROM [ops].[__EFMigrationsHistory]
    WHERE [MigrationId] = N'20261203095647_CompanyMail'
)
BEGIN
    CREATE INDEX [IX_HeldEmails_TenantId] ON [ops].[HeldEmails] ([TenantId]);
END;

IF NOT EXISTS (
    SELECT * FROM [ops].[__EFMigrationsHistory]
    WHERE [MigrationId] = N'20261203095647_CompanyMail'
)
BEGIN
    CREATE INDEX [IX_HeldEmails_TenantId_Status_CreatedUtc] ON [ops].[HeldEmails] ([TenantId], [Status], [CreatedUtc]);
END;

IF NOT EXISTS (
    SELECT * FROM [ops].[__EFMigrationsHistory]
    WHERE [MigrationId] = N'20261203095647_CompanyMail'
)
BEGIN
    INSERT INTO [ops].[__EFMigrationsHistory] ([MigrationId], [ProductVersion])
    VALUES (N'20261203095647_CompanyMail', N'10.0.15');
END;

COMMIT;
GO

BEGIN TRANSACTION;
IF NOT EXISTS (
    SELECT * FROM [ops].[__EFMigrationsHistory]
    WHERE [MigrationId] = N'20261203114829_DataRequests'
)
BEGIN
    ALTER TABLE [ops].[TenantSettings] ADD [DataRequestDays] int NOT NULL DEFAULT 30;
END;

IF NOT EXISTS (
    SELECT * FROM [ops].[__EFMigrationsHistory]
    WHERE [MigrationId] = N'20261203114829_DataRequests'
)
BEGIN
    ALTER TABLE [ops].[TenantSettings] ADD [PrivacyBeforeSignUp] bit NOT NULL DEFAULT CAST(0 AS bit);
END;

IF NOT EXISTS (
    SELECT * FROM [ops].[__EFMigrationsHistory]
    WHERE [MigrationId] = N'20261203114829_DataRequests'
)
BEGIN
    ALTER TABLE [ops].[Customers] ADD [AnonymisedUtc] datetimeoffset NULL;
END;

IF NOT EXISTS (
    SELECT * FROM [ops].[__EFMigrationsHistory]
    WHERE [MigrationId] = N'20261203114829_DataRequests'
)
BEGIN
    CREATE TABLE [ops].[DataRequests] (
        [Id] uniqueidentifier NOT NULL,
        [CustomerId] uniqueidentifier NOT NULL,
        [Kind] int NOT NULL,
        [ReceivedOn] date NOT NULL,
        [DueOn] date NOT NULL,
        [Details] nvarchar(4000) NOT NULL,
        [Status] int NOT NULL,
        [CreatedByUserId] uniqueidentifier NOT NULL,
        [CreatedUtc] datetimeoffset NOT NULL,
        [LastModifiedUtc] datetimeoffset NULL,
        [TenantId] uniqueidentifier NOT NULL,
        CONSTRAINT [PK_DataRequests] PRIMARY KEY ([Id]),
        CONSTRAINT [FK_DataRequests_Customers_CustomerId] FOREIGN KEY ([CustomerId]) REFERENCES [ops].[Customers] ([Id]) ON DELETE NO ACTION
    );
END;

IF NOT EXISTS (
    SELECT * FROM [ops].[__EFMigrationsHistory]
    WHERE [MigrationId] = N'20261203114829_DataRequests'
)
BEGIN
    CREATE TABLE [ops].[DataRequestEntries] (
        [Id] uniqueidentifier NOT NULL,
        [DataRequestId] uniqueidentifier NOT NULL,
        [Step] int NOT NULL,
        [Note] nvarchar(4000) NOT NULL,
        [CreatedByUserId] uniqueidentifier NOT NULL,
        [CreatedUtc] datetimeoffset NOT NULL,
        [LastModifiedUtc] datetimeoffset NULL,
        [TenantId] uniqueidentifier NOT NULL,
        CONSTRAINT [PK_DataRequestEntries] PRIMARY KEY ([Id]),
        CONSTRAINT [FK_DataRequestEntries_DataRequests_DataRequestId] FOREIGN KEY ([DataRequestId]) REFERENCES [ops].[DataRequests] ([Id]) ON DELETE NO ACTION
    );
END;

IF NOT EXISTS (
    SELECT * FROM [ops].[__EFMigrationsHistory]
    WHERE [MigrationId] = N'20261203114829_DataRequests'
)
BEGIN
    CREATE INDEX [IX_DataRequestEntries_DataRequestId] ON [ops].[DataRequestEntries] ([DataRequestId]);
END;

IF NOT EXISTS (
    SELECT * FROM [ops].[__EFMigrationsHistory]
    WHERE [MigrationId] = N'20261203114829_DataRequests'
)
BEGIN
    CREATE INDEX [IX_DataRequestEntries_TenantId] ON [ops].[DataRequestEntries] ([TenantId]);
END;

IF NOT EXISTS (
    SELECT * FROM [ops].[__EFMigrationsHistory]
    WHERE [MigrationId] = N'20261203114829_DataRequests'
)
BEGIN
    CREATE INDEX [IX_DataRequestEntries_TenantId_DataRequestId_CreatedUtc] ON [ops].[DataRequestEntries] ([TenantId], [DataRequestId], [CreatedUtc]);
END;

IF NOT EXISTS (
    SELECT * FROM [ops].[__EFMigrationsHistory]
    WHERE [MigrationId] = N'20261203114829_DataRequests'
)
BEGIN
    CREATE INDEX [IX_DataRequests_CustomerId] ON [ops].[DataRequests] ([CustomerId]);
END;

IF NOT EXISTS (
    SELECT * FROM [ops].[__EFMigrationsHistory]
    WHERE [MigrationId] = N'20261203114829_DataRequests'
)
BEGIN
    CREATE INDEX [IX_DataRequests_TenantId] ON [ops].[DataRequests] ([TenantId]);
END;

IF NOT EXISTS (
    SELECT * FROM [ops].[__EFMigrationsHistory]
    WHERE [MigrationId] = N'20261203114829_DataRequests'
)
BEGIN
    CREATE INDEX [IX_DataRequests_TenantId_CustomerId] ON [ops].[DataRequests] ([TenantId], [CustomerId]);
END;

IF NOT EXISTS (
    SELECT * FROM [ops].[__EFMigrationsHistory]
    WHERE [MigrationId] = N'20261203114829_DataRequests'
)
BEGIN
    CREATE INDEX [IX_DataRequests_TenantId_Status_DueOn] ON [ops].[DataRequests] ([TenantId], [Status], [DueOn]);
END;

IF NOT EXISTS (
    SELECT * FROM [ops].[__EFMigrationsHistory]
    WHERE [MigrationId] = N'20261203114829_DataRequests'
)
BEGIN
    INSERT INTO [ops].[__EFMigrationsHistory] ([MigrationId], [ProductVersion])
    VALUES (N'20261203114829_DataRequests', N'10.0.15');
END;

COMMIT;
GO

BEGIN TRANSACTION;
IF NOT EXISTS (
    SELECT * FROM [ops].[__EFMigrationsHistory]
    WHERE [MigrationId] = N'20261203123419_Retention'
)
BEGIN
    ALTER TABLE [ops].[Tickets] ADD [TextsRemovedUtc] datetimeoffset NULL;
END;

IF NOT EXISTS (
    SELECT * FROM [ops].[__EFMigrationsHistory]
    WHERE [MigrationId] = N'20261203123419_Retention'
)
BEGIN
    ALTER TABLE [ops].[TenantSettings] ADD [KeepClosedAccountsMonths] int NULL;
END;

IF NOT EXISTS (
    SELECT * FROM [ops].[__EFMigrationsHistory]
    WHERE [MigrationId] = N'20261203123419_Retention'
)
BEGIN
    ALTER TABLE [ops].[TenantSettings] ADD [KeepConversationsMonths] int NULL;
END;

IF NOT EXISTS (
    SELECT * FROM [ops].[__EFMigrationsHistory]
    WHERE [MigrationId] = N'20261203123419_Retention'
)
BEGIN
    ALTER TABLE [ops].[TenantSettings] ADD [KeepPhotosMonths] int NULL;
END;

IF NOT EXISTS (
    SELECT * FROM [ops].[__EFMigrationsHistory]
    WHERE [MigrationId] = N'20261203123419_Retention'
)
BEGIN
    ALTER TABLE [ops].[TenantSettings] ADD [KeepTextLogMonths] int NULL;
END;

IF NOT EXISTS (
    SELECT * FROM [ops].[__EFMigrationsHistory]
    WHERE [MigrationId] = N'20261203123419_Retention'
)
BEGIN
    ALTER TABLE [ops].[Claims] ADD [TextsRemovedUtc] datetimeoffset NULL;
END;

IF NOT EXISTS (
    SELECT * FROM [ops].[__EFMigrationsHistory]
    WHERE [MigrationId] = N'20261203123419_Retention'
)
BEGIN
    CREATE TABLE [ops].[RetentionRuns] (
        [Id] uniqueidentifier NOT NULL,
        [Accounts] int NOT NULL,
        [Waiting] int NOT NULL,
        [Photos] int NOT NULL,
        [Conversations] int NOT NULL,
        [TextLog] int NOT NULL,
        [CreatedUtc] datetimeoffset NOT NULL,
        [LastModifiedUtc] datetimeoffset NULL,
        [TenantId] uniqueidentifier NOT NULL,
        CONSTRAINT [PK_RetentionRuns] PRIMARY KEY ([Id])
    );
END;

IF NOT EXISTS (
    SELECT * FROM [ops].[__EFMigrationsHistory]
    WHERE [MigrationId] = N'20261203123419_Retention'
)
BEGIN
    CREATE INDEX [IX_RetentionRuns_TenantId] ON [ops].[RetentionRuns] ([TenantId]);
END;

IF NOT EXISTS (
    SELECT * FROM [ops].[__EFMigrationsHistory]
    WHERE [MigrationId] = N'20261203123419_Retention'
)
BEGIN
    CREATE INDEX [IX_RetentionRuns_TenantId_CreatedUtc] ON [ops].[RetentionRuns] ([TenantId], [CreatedUtc]);
END;

IF NOT EXISTS (
    SELECT * FROM [ops].[__EFMigrationsHistory]
    WHERE [MigrationId] = N'20261203123419_Retention'
)
BEGIN
    INSERT INTO [ops].[__EFMigrationsHistory] ([MigrationId], [ProductVersion])
    VALUES (N'20261203123419_Retention', N'10.0.15');
END;

COMMIT;
GO

BEGIN TRANSACTION;
IF NOT EXISTS (
    SELECT * FROM [ops].[__EFMigrationsHistory]
    WHERE [MigrationId] = N'20261203192031_StaffDocuments'
)
BEGIN
    CREATE TABLE [ops].[StaffDocumentAcceptances] (
        [Id] uniqueidentifier NOT NULL,
        [UserId] uniqueidentifier NOT NULL,
        [DocumentId] uniqueidentifier NOT NULL,
        [Kind] tinyint NOT NULL,
        [Version] nvarchar(20) NOT NULL,
        [Language] nvarchar(8) NOT NULL,
        [Sha256] varchar(64) NOT NULL,
        [AcceptedUtc] datetimeoffset NOT NULL,
        [ClientIp] nvarchar(45) NULL,
        [UserAgent] nvarchar(400) NULL,
        [CreatedUtc] datetimeoffset NOT NULL,
        [LastModifiedUtc] datetimeoffset NULL,
        [TenantId] uniqueidentifier NOT NULL,
        CONSTRAINT [PK_StaffDocumentAcceptances] PRIMARY KEY ([Id]),
        CONSTRAINT [FK_StaffDocumentAcceptances_CustomerTermsDocuments_DocumentId] FOREIGN KEY ([DocumentId]) REFERENCES [ops].[CustomerTermsDocuments] ([Id]) ON DELETE NO ACTION,
        CONSTRAINT [FK_StaffDocumentAcceptances_Users_UserId] FOREIGN KEY ([UserId]) REFERENCES [ops].[Users] ([Id]) ON DELETE NO ACTION
    );
END;

IF NOT EXISTS (
    SELECT * FROM [ops].[__EFMigrationsHistory]
    WHERE [MigrationId] = N'20261203192031_StaffDocuments'
)
BEGIN
    CREATE INDEX [IX_StaffDocumentAcceptances_DocumentId] ON [ops].[StaffDocumentAcceptances] ([DocumentId]);
END;

IF NOT EXISTS (
    SELECT * FROM [ops].[__EFMigrationsHistory]
    WHERE [MigrationId] = N'20261203192031_StaffDocuments'
)
BEGIN
    CREATE INDEX [IX_StaffDocumentAcceptances_TenantId] ON [ops].[StaffDocumentAcceptances] ([TenantId]);
END;

IF NOT EXISTS (
    SELECT * FROM [ops].[__EFMigrationsHistory]
    WHERE [MigrationId] = N'20261203192031_StaffDocuments'
)
BEGIN
    CREATE INDEX [IX_StaffDocumentAcceptances_TenantId_DocumentId] ON [ops].[StaffDocumentAcceptances] ([TenantId], [DocumentId]);
END;

IF NOT EXISTS (
    SELECT * FROM [ops].[__EFMigrationsHistory]
    WHERE [MigrationId] = N'20261203192031_StaffDocuments'
)
BEGIN
    CREATE UNIQUE INDEX [IX_StaffDocumentAcceptances_TenantId_UserId_DocumentId] ON [ops].[StaffDocumentAcceptances] ([TenantId], [UserId], [DocumentId]);
END;

IF NOT EXISTS (
    SELECT * FROM [ops].[__EFMigrationsHistory]
    WHERE [MigrationId] = N'20261203192031_StaffDocuments'
)
BEGIN
    CREATE INDEX [IX_StaffDocumentAcceptances_UserId] ON [ops].[StaffDocumentAcceptances] ([UserId]);
END;

IF NOT EXISTS (
    SELECT * FROM [ops].[__EFMigrationsHistory]
    WHERE [MigrationId] = N'20261203192031_StaffDocuments'
)
BEGIN
    INSERT INTO [ops].[__EFMigrationsHistory] ([MigrationId], [ProductVersion])
    VALUES (N'20261203192031_StaffDocuments', N'10.0.15');
END;

COMMIT;
GO

BEGIN TRANSACTION;
IF NOT EXISTS (
    SELECT * FROM [ops].[__EFMigrationsHistory]
    WHERE [MigrationId] = N'20261203213658_VersionedTerms'
)
BEGIN
    ALTER TABLE [ops].[Payments] ADD [ZelleTermsSha256] varchar(64) NULL;
END;

IF NOT EXISTS (
    SELECT * FROM [ops].[__EFMigrationsHistory]
    WHERE [MigrationId] = N'20261203213658_VersionedTerms'
)
BEGIN
    ALTER TABLE [ops].[Payments] ADD [ZelleTermsVersion] nvarchar(20) NULL;
END;

IF NOT EXISTS (
    SELECT * FROM [ops].[__EFMigrationsHistory]
    WHERE [MigrationId] = N'20261203213658_VersionedTerms'
)
BEGIN
    ALTER TABLE [ops].[InsuranceCertificates] ADD [TermsInferred] bit NOT NULL DEFAULT CAST(0 AS bit);
END;

IF NOT EXISTS (
    SELECT * FROM [ops].[__EFMigrationsHistory]
    WHERE [MigrationId] = N'20261203213658_VersionedTerms'
)
BEGIN
    ALTER TABLE [ops].[InsuranceCertificates] ADD [TermsLanguage] varchar(8) NULL;
END;

IF NOT EXISTS (
    SELECT * FROM [ops].[__EFMigrationsHistory]
    WHERE [MigrationId] = N'20261203213658_VersionedTerms'
)
BEGIN
    ALTER TABLE [ops].[InsuranceCertificates] ADD [TermsSha256] varchar(64) NULL;
END;

IF NOT EXISTS (
    SELECT * FROM [ops].[__EFMigrationsHistory]
    WHERE [MigrationId] = N'20261203213658_VersionedTerms'
)
BEGIN
    ALTER TABLE [ops].[InsuranceCertificates] ADD [TermsVersionId] uniqueidentifier NULL;
END;

IF NOT EXISTS (
    SELECT * FROM [ops].[__EFMigrationsHistory]
    WHERE [MigrationId] = N'20261203213658_VersionedTerms'
)
BEGIN
    ALTER TABLE [ops].[CardCharges] ADD [ZelleTermsSha256] varchar(64) NULL;
END;

IF NOT EXISTS (
    SELECT * FROM [ops].[__EFMigrationsHistory]
    WHERE [MigrationId] = N'20261203213658_VersionedTerms'
)
BEGIN
    ALTER TABLE [ops].[CardCharges] ADD [ZelleTermsVersion] nvarchar(20) NULL;
END;

IF NOT EXISTS (
    SELECT * FROM [ops].[__EFMigrationsHistory]
    WHERE [MigrationId] = N'20261203213658_VersionedTerms'
)
BEGIN
    EXEC(N'
    INSERT INTO ops.CustomerTermsDocuments (Id, TenantId, Kind, Version, Status, AcceptanceRequired, EffectiveUtc, PublishedUtc, PublishedByUserId, CreatedByUserId,
        BodyEn, BodyFr, BodyEs, EmailCustomers, CreatedUtc)
    SELECT NEWID(), s.TenantId, 5, N''1'', 2, 0, SYSUTCDATETIME(), SYSUTCDATETIME(), o.Id, o.Id, s.ZelleTermsEn, s.ZelleTermsFr, s.ZelleTermsEs, 0, SYSUTCDATETIME()
    FROM ops.TenantSettings s
    CROSS APPLY (SELECT TOP 1 u.Id FROM ops.Users u WHERE u.TenantId = s.TenantId AND u.IsOwner = 1) o
    WHERE s.ZelleTermsEn IS NOT NULL
      AND NOT EXISTS (SELECT 1 FROM ops.CustomerTermsDocuments d WHERE d.TenantId = s.TenantId AND d.Kind = 5);');
END;

IF NOT EXISTS (
    SELECT * FROM [ops].[__EFMigrationsHistory]
    WHERE [MigrationId] = N'20261203213658_VersionedTerms'
)
BEGIN
    EXEC(N'
    UPDATE c SET c.TermsVersionId = v.Id, c.TermsInferred = 1
    FROM ops.InsuranceCertificates c
    CROSS APPLY (
        SELECT TOP 1 CAST(JSON_VALUE(j.value, ''$.Id'') AS uniqueidentifier) AS Id
        FROM ops.InsurancePlans p
        CROSS APPLY OPENJSON(p.Versions) j
        WHERE p.Id = c.PlanId AND CAST(JSON_VALUE(j.value, ''$.EffectiveFromUtc'') AS datetimeoffset) <= c.AcceptedUtc
        ORDER BY CAST(JSON_VALUE(j.value, ''$.EffectiveFromUtc'') AS datetimeoffset) DESC) v
    WHERE c.TermsVersionId IS NULL;');
END;

IF NOT EXISTS (
    SELECT * FROM [ops].[__EFMigrationsHistory]
    WHERE [MigrationId] = N'20261203213658_VersionedTerms'
)
BEGIN
    INSERT INTO [ops].[__EFMigrationsHistory] ([MigrationId], [ProductVersion])
    VALUES (N'20261203213658_VersionedTerms', N'10.0.15');
END;

IF NOT EXISTS (
    SELECT * FROM [ops].[__EFMigrationsHistory]
    WHERE [MigrationId] = N'20261210185650_AddressPoints'
)
BEGIN
    CREATE TABLE [ops].[AddressPoints] (
        [Id] uniqueidentifier NOT NULL,
        [AddressKey] varchar(64) NOT NULL,
        [Latitude] decimal(9,6) NOT NULL,
        [Longitude] decimal(9,6) NOT NULL,
        [Source] tinyint NOT NULL,
        [Accuracy] varchar(40) NULL,
        [NotFound] bit NOT NULL,
        [LocatedUtc] datetimeoffset NOT NULL,
        [PlacedByUserId] uniqueidentifier NULL,
        [CreatedUtc] datetimeoffset NOT NULL,
        [LastModifiedUtc] datetimeoffset NULL,
        [TenantId] uniqueidentifier NOT NULL,
        CONSTRAINT [PK_AddressPoints] PRIMARY KEY ([Id])
    );
END;

IF NOT EXISTS (
    SELECT * FROM [ops].[__EFMigrationsHistory]
    WHERE [MigrationId] = N'20261210185650_AddressPoints'
)
BEGIN
    CREATE INDEX [IX_AddressPoints_TenantId] ON [ops].[AddressPoints] ([TenantId]);
END;

IF NOT EXISTS (
    SELECT * FROM [ops].[__EFMigrationsHistory]
    WHERE [MigrationId] = N'20261210185650_AddressPoints'
)
BEGIN
    CREATE UNIQUE INDEX [IX_AddressPoints_TenantId_AddressKey] ON [ops].[AddressPoints] ([TenantId], [AddressKey]);
END;

IF NOT EXISTS (
    SELECT * FROM [ops].[__EFMigrationsHistory]
    WHERE [MigrationId] = N'20261210185650_AddressPoints'
)
BEGIN
    INSERT INTO [ops].[__EFMigrationsHistory] ([MigrationId], [ProductVersion])
    VALUES (N'20261210185650_AddressPoints', N'10.0.15');
END;

IF NOT EXISTS (
    SELECT * FROM [ops].[__EFMigrationsHistory]
    WHERE [MigrationId] = N'20261210193504_DriverNearby'
)
BEGIN
    ALTER TABLE [ops].[TenantSettings] ADD [DriverNearby] bit NOT NULL DEFAULT CAST(1 AS bit);
END;

IF NOT EXISTS (
    SELECT * FROM [ops].[__EFMigrationsHistory]
    WHERE [MigrationId] = N'20261210193504_DriverNearby'
)
BEGIN
    ALTER TABLE [ops].[TenantSettings] ADD [DriverNearbyAlsoEmail] bit NOT NULL DEFAULT CAST(0 AS bit);
END;

IF NOT EXISTS (
    SELECT * FROM [ops].[__EFMigrationsHistory]
    WHERE [MigrationId] = N'20261210193504_DriverNearby'
)
BEGIN
    ALTER TABLE [ops].[TenantSettings] ADD [DriverNearbyMinutes] int NOT NULL DEFAULT 5;
END;

IF NOT EXISTS (
    SELECT * FROM [ops].[__EFMigrationsHistory]
    WHERE [MigrationId] = N'20261210193504_DriverNearby'
)
BEGIN
    ALTER TABLE [ops].[DeliveryStops] ADD [NearTokenHash] char(64) NULL;
END;

IF NOT EXISTS (
    SELECT * FROM [ops].[__EFMigrationsHistory]
    WHERE [MigrationId] = N'20261210193504_DriverNearby'
)
BEGIN
    ALTER TABLE [ops].[DeliveryStops] ADD [NearbyMinutes] int NULL;
END;

IF NOT EXISTS (
    SELECT * FROM [ops].[__EFMigrationsHistory]
    WHERE [MigrationId] = N'20261210193504_DriverNearby'
)
BEGIN
    ALTER TABLE [ops].[DeliveryStops] ADD [NearbyUtc] datetimeoffset NULL;
END;

IF NOT EXISTS (
    SELECT * FROM [ops].[__EFMigrationsHistory]
    WHERE [MigrationId] = N'20261210193504_DriverNearby'
)
BEGIN
    ALTER TABLE [ops].[DeliveryStops] ADD [RoadCheckedUtc] datetimeoffset NULL;
END;

IF NOT EXISTS (
    SELECT * FROM [ops].[__EFMigrationsHistory]
    WHERE [MigrationId] = N'20261210193504_DriverNearby'
)
BEGIN
    ALTER TABLE [ops].[DeliveryStops] ADD [RoadChecks] int NOT NULL DEFAULT 0;
END;

IF NOT EXISTS (
    SELECT * FROM [ops].[__EFMigrationsHistory]
    WHERE [MigrationId] = N'20261210193504_DriverNearby'
)
BEGIN
    ALTER TABLE [ops].[DeliveryStops] ADD [RoadMinutes] int NULL;
END;

IF NOT EXISTS (
    SELECT * FROM [ops].[__EFMigrationsHistory]
    WHERE [MigrationId] = N'20261210193504_DriverNearby'
)
BEGIN
    EXEC(N'CREATE UNIQUE INDEX [IX_DeliveryStops_NearTokenHash] ON [ops].[DeliveryStops] ([NearTokenHash]) WHERE [NearTokenHash] IS NOT NULL');
END;

IF NOT EXISTS (
    SELECT * FROM [ops].[__EFMigrationsHistory]
    WHERE [MigrationId] = N'20261210193504_DriverNearby'
)
BEGIN
    INSERT INTO [ops].[__EFMigrationsHistory] ([MigrationId], [ProductVersion])
    VALUES (N'20261210193504_DriverNearby', N'10.0.15');
END;

IF NOT EXISTS (
    SELECT * FROM [ops].[__EFMigrationsHistory]
    WHERE [MigrationId] = N'20261210203607_PushTokens'
)
BEGIN
    CREATE TABLE [ops].[PushTokens] (
        [Id] uniqueidentifier NOT NULL,
        [UserId] uniqueidentifier NOT NULL,
        [Token] varchar(512) NOT NULL,
        [Platform] varchar(16) NOT NULL,
        [LastSeenUtc] datetimeoffset NOT NULL,
        [CreatedUtc] datetimeoffset NOT NULL,
        [LastModifiedUtc] datetimeoffset NULL,
        [TenantId] uniqueidentifier NOT NULL,
        CONSTRAINT [PK_PushTokens] PRIMARY KEY ([Id]),
        CONSTRAINT [FK_PushTokens_Users_UserId] FOREIGN KEY ([UserId]) REFERENCES [ops].[Users] ([Id]) ON DELETE CASCADE
    );
END;

IF NOT EXISTS (
    SELECT * FROM [ops].[__EFMigrationsHistory]
    WHERE [MigrationId] = N'20261210203607_PushTokens'
)
BEGIN
    CREATE INDEX [IX_PushTokens_TenantId] ON [ops].[PushTokens] ([TenantId]);
END;

IF NOT EXISTS (
    SELECT * FROM [ops].[__EFMigrationsHistory]
    WHERE [MigrationId] = N'20261210203607_PushTokens'
)
BEGIN
    CREATE UNIQUE INDEX [IX_PushTokens_TenantId_Token] ON [ops].[PushTokens] ([TenantId], [Token]);
END;

IF NOT EXISTS (
    SELECT * FROM [ops].[__EFMigrationsHistory]
    WHERE [MigrationId] = N'20261210203607_PushTokens'
)
BEGIN
    CREATE INDEX [IX_PushTokens_TenantId_UserId] ON [ops].[PushTokens] ([TenantId], [UserId]);
END;

IF NOT EXISTS (
    SELECT * FROM [ops].[__EFMigrationsHistory]
    WHERE [MigrationId] = N'20261210203607_PushTokens'
)
BEGIN
    CREATE INDEX [IX_PushTokens_UserId] ON [ops].[PushTokens] ([UserId]);
END;

IF NOT EXISTS (
    SELECT * FROM [ops].[__EFMigrationsHistory]
    WHERE [MigrationId] = N'20261210203607_PushTokens'
)
BEGIN
    INSERT INTO [ops].[__EFMigrationsHistory] ([MigrationId], [ProductVersion])
    VALUES (N'20261210203607_PushTokens', N'10.0.15');
END;

COMMIT;
GO

-- =========================================================
-- 4. CUSTOMER PLANE (schema [customer])
-- Generated from the EF migrations of
-- Vixly.Customer.Infrastructure: CustomerFoundation
-- The customer schema holds only the Customer.Web key ring.
-- =========================================================
IF OBJECT_ID(N'[customer].[__EFMigrationsHistory]') IS NULL
BEGIN
    IF SCHEMA_ID(N'customer') IS NULL EXEC(N'CREATE SCHEMA [customer];');
    CREATE TABLE [customer].[__EFMigrationsHistory] (
        [MigrationId] nvarchar(150) NOT NULL,
        [ProductVersion] nvarchar(32) NOT NULL,
        CONSTRAINT [PK___EFMigrationsHistory] PRIMARY KEY ([MigrationId])
    );
END;
GO

BEGIN TRANSACTION;
IF NOT EXISTS (
    SELECT * FROM [customer].[__EFMigrationsHistory]
    WHERE [MigrationId] = N'20261018024801_CustomerFoundation'
)
BEGIN
    IF SCHEMA_ID(N'customer') IS NULL EXEC(N'CREATE SCHEMA [customer];');
END;

IF NOT EXISTS (
    SELECT * FROM [customer].[__EFMigrationsHistory]
    WHERE [MigrationId] = N'20261018024801_CustomerFoundation'
)
BEGIN
    CREATE TABLE [customer].[DataProtectionKeys] (
        [Id] int NOT NULL IDENTITY,
        [FriendlyName] nvarchar(max) NULL,
        [Xml] nvarchar(max) NULL,
        CONSTRAINT [PK_DataProtectionKeys] PRIMARY KEY ([Id])
    );
END;

IF NOT EXISTS (
    SELECT * FROM [customer].[__EFMigrationsHistory]
    WHERE [MigrationId] = N'20261018024801_CustomerFoundation'
)
BEGIN
    INSERT INTO [customer].[__EFMigrationsHistory] ([MigrationId], [ProductVersion])
    VALUES (N'20261018024801_CustomerFoundation', N'10.0.13');
END;

COMMIT;
GO




-- =========================================================
-- 5. LOGINS AND GRANTS (D-1)
-- The same script sets up a new database and updates one,
-- on any server; choose the database and run it:
-- - a login is created only when its password is given in
--   section 0 (a server you control; never on shared hosting);
-- - the database user is created when its login exists;
-- - the grants and append-only rules are applied on every run
--   to each user that exists, so tables added by a release
--   get them too, without giving the passwords again.
-- Where none of these users exist (shared hosting: the sites
-- use the database's own user), this section changes nothing.
-- =========================================================
SET NOCOUNT ON;
DECLARE @logins TABLE (Name sysname, PasswordKey sysname, DefaultSchema sysname);
INSERT INTO @logins VALUES
    (N'vixly_platform_app',        N'vixly.platform_app_pwd',    N'platform'),
    (N'vixly_platform_migrator',   N'vixly.platform_migr_pwd',   N'platform'),
    (N'vixly_operations_app',      N'vixly.operations_app_pwd',  N'ops'),
    (N'vixly_operations_migrator', N'vixly.operations_migr_pwd', N'ops'),
    (N'vixly_customer_app',        N'vixly.customer_app_pwd',    N'customer');

DECLARE @name sysname, @key sysname, @schema sysname, @pwd nvarchar(256), @sql nvarchar(max);
DECLARE logins CURSOR LOCAL FAST_FORWARD FOR SELECT Name, PasswordKey, DefaultSchema FROM @logins;
OPEN logins;
FETCH NEXT FROM logins INTO @name, @key, @schema;

WHILE @@FETCH_STATUS = 0
BEGIN
    SET @pwd = CONVERT(nvarchar(256), SESSION_CONTEXT(@key));

    IF ISNULL(@pwd, N'') <> N'' AND NOT EXISTS (SELECT 1 FROM sys.server_principals WHERE name = @name)
    BEGIN
        SET @sql = N'CREATE LOGIN ' + QUOTENAME(@name) + N' WITH PASSWORD = ' + QUOTENAME(@pwd, '''') + N', CHECK_POLICY = ON;';
        EXEC (@sql);
        PRINT N'Section 5: login ' + @name + N' created.';
    END

    IF NOT EXISTS (SELECT 1 FROM sys.database_principals WHERE name = @name)
       AND EXISTS (SELECT 1 FROM sys.server_principals WHERE name = @name)
    BEGIN
        SET @sql = N'CREATE USER ' + QUOTENAME(@name) + N' FOR LOGIN ' + QUOTENAME(@name) + N' WITH DEFAULT_SCHEMA = ' + QUOTENAME(@schema) + N';';
        EXEC (@sql);
        PRINT N'Section 5: user ' + @name + N' created in this database.';
    END

    FETCH NEXT FROM logins INTO @name, @key, @schema;
END

CLOSE logins;
DEALLOCATE logins;
GO

-- 5a. Platform grants, for the users that exist.
IF EXISTS (SELECT 1 FROM sys.database_principals WHERE name = N'vixly_platform_app')
BEGIN
    -- The app reads and writes the platform schema only.
    GRANT SELECT, INSERT, UPDATE, DELETE ON SCHEMA::[platform] TO [vixly_platform_app];

    -- The audit log is append-only for the app.
    DENY UPDATE, DELETE ON OBJECT::[platform].[AuditEntries] TO [vixly_platform_app];
    -- Tenant and subscription history are append-only too (Slices 2 and 3, D-2).
    DENY UPDATE, DELETE ON OBJECT::[platform].[TenantLifecycleEvents] TO [vixly_platform_app];
    DENY UPDATE, DELETE ON OBJECT::[platform].[TenantNotes] TO [vixly_platform_app];
    DENY UPDATE, DELETE ON OBJECT::[platform].[SubscriptionEvents] TO [vixly_platform_app];
    -- Invoice history is append-only, and a stored PDF is never changed (Slice 4, D-B10).
    DENY UPDATE, DELETE ON OBJECT::[platform].[InvoiceEvents] TO [vixly_platform_app];
    DENY UPDATE, DELETE ON OBJECT::[platform].[BillingDocuments] TO [vixly_platform_app];
    -- Collections history is append-only (Slice 6, D-C15).
    DENY UPDATE, DELETE ON OBJECT::[platform].[CollectionCaseEvents] TO [vixly_platform_app];
    -- Device and licensing history is append-only (Slice 7, D-L14).
    DENY UPDATE, DELETE ON OBJECT::[platform].[DeviceEvents] TO [vixly_platform_app];
    -- Terms acceptances are evidence: never changed or deleted (Slice 8).
    DENY UPDATE, DELETE ON OBJECT::[platform].[TenantTermsAcceptances] TO [vixly_platform_app];
    -- Slice 9: published events never change; old ones are removed by the event feed clock.
    DENY UPDATE ON OBJECT::[platform].[PublishedEvents] TO [vixly_platform_app];
    PRINT N'Section 5a: Platform app grants are in place.';
END
ELSE
    PRINT N'Section 5a: no Platform app user here (the sites use the database''s own user).';

IF EXISTS (SELECT 1 FROM sys.database_principals WHERE name = N'vixly_platform_migrator')
BEGIN
    -- The migrator changes the platform schema only.
    GRANT ALTER, CONTROL ON SCHEMA::[platform] TO [vixly_platform_migrator];
    GRANT CREATE TABLE TO [vixly_platform_migrator];
    PRINT N'Section 5a: Platform migrator grants are in place.';
END
GO

-- =========================================================
-- 5b. OPERATIONS AND CUSTOMER GRANTS (Stage 3, Slice 0)
-- The Operations migrator also changes the customer schema
-- (the customer portal belongs to Operations).
-- =========================================================
IF EXISTS (SELECT 1 FROM sys.database_principals WHERE name = N'vixly_operations_app')
BEGIN
    -- The Operations app reads and writes the ops schema only; it never sees platform or customer.
    GRANT SELECT, INSERT, UPDATE, DELETE ON SCHEMA::[ops] TO [vixly_operations_app];
    -- The audit log is append-only for the app (Slice 1).
    DENY UPDATE, DELETE ON OBJECT::[ops].[AuditEntries] TO [vixly_operations_app];
    -- Tracking events are append-only too: a wrong event is voided by a new one (Slice 3A, ADR-0021).
    DENY UPDATE, DELETE ON OBJECT::[ops].[TrackingEvents] TO [vixly_operations_app];
    -- Slice 3B: a warehouse receipt is a record; a photo is evidence. Neither is changed once written.
    DENY UPDATE, DELETE ON OBJECT::[ops].[WarehouseReceipts] TO [vixly_operations_app];
    DENY UPDATE ON OBJECT::[ops].[ParcelPhotos] TO [vixly_operations_app];
    PRINT N'Section 5b: Operations app grants are in place.';
END
ELSE
    PRINT N'Section 5b: no Operations app user here.';

IF EXISTS (SELECT 1 FROM sys.database_principals WHERE name = N'vixly_operations_migrator')
BEGIN
    GRANT ALTER, CONTROL ON SCHEMA::[ops] TO [vixly_operations_migrator];
    GRANT ALTER, CONTROL ON SCHEMA::[customer] TO [vixly_operations_migrator];
    GRANT CREATE TABLE TO [vixly_operations_migrator];
    PRINT N'Section 5b: Operations migrator grants are in place.';
END

IF EXISTS (SELECT 1 FROM sys.database_principals WHERE name = N'vixly_customer_app')
BEGIN
    -- Customer.Web keeps only its key ring here; business data comes through Operations.Api.
    GRANT SELECT, INSERT, UPDATE, DELETE ON SCHEMA::[customer] TO [vixly_customer_app];
    PRINT N'Section 5b: Customer app grants are in place.';
END
ELSE
    PRINT N'Section 5b: no Customer app user here.';
GO

-- Clear the passwords from the session.
EXEC sys.sp_set_session_context @key = N'vixly.platform_app_pwd',    @value = NULL;
EXEC sys.sp_set_session_context @key = N'vixly.platform_migr_pwd',   @value = NULL;
EXEC sys.sp_set_session_context @key = N'vixly.operations_app_pwd',  @value = NULL;
EXEC sys.sp_set_session_context @key = N'vixly.operations_migr_pwd', @value = NULL;
EXEC sys.sp_set_session_context @key = N'vixly.customer_app_pwd',    @value = NULL;
GO

-- =========================================================
-- CHECK: which server and database were updated, and are they current?
-- The newest migrations this file holds are written in below
-- when it is generated. If the "file" column shows an older
-- name than the release notes, SSMS is running an old copy of
-- this file: close the tab and open the file again.
-- =========================================================
SELECT @@SERVERNAME AS [server], DB_NAME() AS [database], v.[schema], v.[file_newest],
       h.[db_newest],
       CASE WHEN h.[db_newest] = v.[file_newest] THEN N'UP TO DATE' ELSE N'NOT UPDATED: wrong database, or an error in the Messages tab' END AS [status]
FROM (VALUES (N'platform', N'20261211012932_SubscriptionModulesVersion'), (N'ops', N'20261210203607_PushTokens'), (N'customer', N'20261018024801_CustomerFoundation')) AS v([schema], [file_newest])
CROSS APPLY (SELECT MAX(MigrationId) AS [db_newest] FROM (
    SELECT N'platform' AS [schema], MigrationId FROM [platform].[__EFMigrationsHistory]
    UNION ALL SELECT N'ops', MigrationId FROM [ops].[__EFMigrationsHistory]
    UNION ALL SELECT N'customer', MigrationId FROM [customer].[__EFMigrationsHistory]) AS m WHERE m.[schema] = v.[schema]) AS h;
GO

-- =========================================================
-- CHECK: tables per schema and one row per migration
-- =========================================================
SELECT s.name AS [schema], COUNT(t.object_id) AS [tables]
FROM sys.schemas AS s
LEFT JOIN sys.tables AS t ON t.schema_id = s.schema_id
WHERE s.name IN (N'platform', N'ops', N'customer')
GROUP BY s.name;

SELECT N'platform' AS [schema], MigrationId FROM [platform].[__EFMigrationsHistory]
UNION ALL SELECT N'ops', MigrationId FROM [ops].[__EFMigrationsHistory]
UNION ALL SELECT N'customer', MigrationId FROM [customer].[__EFMigrationsHistory]
ORDER BY [schema], MigrationId;
GO

-- =========================================================
-- CHECK (owner, 2026-11-05, H-1): a town is served through a hub,
-- and a hub through nobody. Any warehouse listed here is served
-- through a warehouse that is not a hub, or through a hub that is
-- itself served through another. Nothing is changed: fix it in
-- Locations, warehouse, Served through. No rows: all is well.
-- =========================================================
SELECT w.[TenantId] AS [company], w.[Code] AS [warehouse], w.[Name] AS [name], h.[Code] AS [served_through], h.[Name] AS [served_through_name]
FROM [ops].[Warehouses] AS w
INNER JOIN [ops].[Warehouses] AS h ON h.[Id] = w.[HubWarehouseId]
WHERE (h.[Roles] & 2) = 0 OR h.[HubWarehouseId] IS NOT NULL OR (w.[Roles] & 2) = 2
ORDER BY w.[TenantId], w.[Code];
GO

-- Back to normal after a stop in section 1.
SET NOEXEC OFF;
GO
