/* =========================================================
   FILE: 2026-11-07-staff-roles-and-places.sql

   PURPOSE:
   Lists who can see what, place by place (owner, 2026-11-07: "a clerk in Les Cayes has nothing to do with
   deliveries in Cap Haitian"). The rule: where you work is what you see. A role given for the whole company
   or a branch shows that person every warehouse it covers.

   HOW TO USE (SSMS, against the Vixly V4 database: db_ac936e_vixlyv4 on production):
   - Run it as it is. It changes NOTHING (SELECT only).
   - Set @Company to a company code (for example 'galeo') to see one company; leave it NULL for all.
   - Result 1: every person with their roles and where each is given, people to look at first.
   - Result 2: only the lines to look at: a role with warehouse work (counter, pickup, receiving, arrivals,
     deliveries, payments...) given for the whole company or a branch, to someone who is neither the Owner
     nor an administrator. If that person works in one warehouse, give them the role at that warehouse in
     Staff and remove the wider one.

   NOTES:
   - Revoked roles and deactivated people are left out.
   - Partner agents work at their partner's warehouse only, whatever their role says.
   ========================================================= */
SET NOCOUNT ON;

DECLARE @Company varchar(50) = NULL;   -- a company code, or NULL for every company

DECLARE @Work TABLE ([Permission] varchar(60) PRIMARY KEY);
INSERT INTO @Work VALUES
    ('ops.counter.serve'), ('ops.pickup.release'), ('ops.receiving.receive'), ('ops.arrivals.receive'),
    ('ops.customs.record'), ('ops.delivery.drive'), ('ops.payments.take'), ('ops.bundles.fill'),
    ('ops.inspection.check'), ('ops.inspection.perform'), ('ops.parcels.assign'), ('ops.supplies.stock');

WITH [Lines] AS
(
    SELECT
        t.[TenantCode]                                              AS [Company],
        u.[FullName]                                                AS [Person],
        u.[Email],
        CASE a.[Status] WHEN 0 THEN 'Invited' WHEN 1 THEN 'Active' WHEN 2 THEN 'Suspended' WHEN 3 THEN 'Locked' ELSE 'Other' END AS [Account],
        CASE WHEN u.[IsOwner] = 1 THEN 'Owner' WHEN u.[IsAdministrator] = 1 THEN 'Administrator'
             WHEN u.[PartnerWarehouseId] IS NOT NULL THEN 'Partner agent' ELSE '' END AS [Kind],
        r.[Name]                                                    AS [Role],
        CASE g.[Scope] WHEN 0 THEN 'Whole company' WHEN 1 THEN 'Branch ' + b.[Code] + ' · ' + b.[Name]
                       WHEN 2 THEN 'Warehouse ' + w.[Code] + ' · ' + w.[Name] END AS [GivenFor],
        CASE WHEN g.[Scope] IN (0, 1) AND u.[IsOwner] = 0 AND u.[IsAdministrator] = 0 AND u.[PartnerWarehouseId] IS NULL
                  AND EXISTS (SELECT 1 FROM @Work k WHERE N';' + r.[Permissions] + N';' LIKE N'%;' + k.[Permission] + N';%')
             THEN 'Look: warehouse work given for ' + CASE g.[Scope] WHEN 0 THEN 'the whole company' ELSE 'a branch' END
             ELSE '' END                                            AS [Check],
        g.[Scope]
    FROM [ops].[RoleGrants] g
    JOIN [ops].[Users] u            ON u.[Id] = g.[UserId] AND u.[TenantId] = g.[TenantId]
    JOIN [ops].[Roles] r            ON r.[Id] = g.[RoleId] AND r.[TenantId] = g.[TenantId]
    LEFT JOIN [ops].[UserAccounts] a ON a.[UserId] = u.[Id]
    LEFT JOIN [ops].[Branches] b    ON g.[Scope] = 1 AND b.[Id] = g.[ScopeId]
    LEFT JOIN [ops].[Warehouses] w  ON g.[Scope] = 2 AND w.[Id] = g.[ScopeId]
    LEFT JOIN [platform].[Tenants] t ON t.[Id] = g.[TenantId]
    WHERE g.[RevokedUtc] IS NULL
      AND r.[IsActive] = 1
      AND ISNULL(a.[Status], 1) <> 4
      AND (@Company IS NULL OR t.[TenantCode] = @Company)
)
SELECT [Company], [Person], [Email], [Account], [Kind], [Role], [GivenFor], [Check]
FROM [Lines]
ORDER BY [Company], CASE WHEN [Check] <> '' THEN 0 ELSE 1 END, [Person], [Scope], [Role];

-- Result 2: only the lines to look at.
WITH [Lines] AS
(
    SELECT t.[TenantCode] AS [Company], u.[FullName] AS [Person], u.[Email], r.[Name] AS [Role],
           CASE g.[Scope] WHEN 0 THEN 'Whole company' ELSE 'Branch ' + b.[Code] + ' · ' + b.[Name] END AS [GivenFor]
    FROM [ops].[RoleGrants] g
    JOIN [ops].[Users] u            ON u.[Id] = g.[UserId] AND u.[TenantId] = g.[TenantId]
    JOIN [ops].[Roles] r            ON r.[Id] = g.[RoleId] AND r.[TenantId] = g.[TenantId]
    LEFT JOIN [ops].[UserAccounts] a ON a.[UserId] = u.[Id]
    LEFT JOIN [ops].[Branches] b    ON g.[Scope] = 1 AND b.[Id] = g.[ScopeId]
    LEFT JOIN [platform].[Tenants] t ON t.[Id] = g.[TenantId]
    WHERE g.[RevokedUtc] IS NULL AND r.[IsActive] = 1 AND ISNULL(a.[Status], 1) <> 4
      AND g.[Scope] IN (0, 1) AND u.[IsOwner] = 0 AND u.[IsAdministrator] = 0 AND u.[PartnerWarehouseId] IS NULL
      AND EXISTS (SELECT 1 FROM @Work k WHERE N';' + r.[Permissions] + N';' LIKE N'%;' + k.[Permission] + N';%')
      AND (@Company IS NULL OR t.[TenantCode] = @Company)
)
SELECT [Company], [Person], [Email], [Role], [GivenFor] FROM [Lines] ORDER BY [Company], [Person];
