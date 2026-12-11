/* =========================================================
   FILE: 2026-11-05-remove-test-cash-drawer.sql

   PURPOSE:
   Removes a cash drawer opened for a test (owner, 2026-11-05: the drawer opened at HT-CAY while
   trying to take a freight-collect payment).

   HOW TO USE (SSMS, against the Operations database):
   1. Run it as it is: it only SHOWS the open drawers at the warehouse below and changes nothing.
   2. Check that exactly one drawer is listed and that it is the test one (person, float, opened at).
   3. Set @Delete = 1 and run it again.

   SAFETY:
   - Removes only an OPEN drawer at that warehouse into which no cash went in or out
     (no payment, no refund, CashIn and CashOut at 0). Anything else is refused.
   - Refuses when more than one drawer matches: set @DrawerId to the one to remove.
   - One transaction: all or nothing.
   - The history entry "drawer opened" stays (the audit trail is append-only by design).
   ========================================================= */
SET NOCOUNT ON;
SET XACT_ABORT ON;
SET QUOTED_IDENTIFIER ON;
SET ANSI_NULLS ON;

DECLARE @WarehouseCode nvarchar(32) = N'HT-CAY';
-- Optional: the Id shown in step 1, when several drawers are listed.
DECLARE @DrawerId uniqueidentifier = NULL;
-- 0 = show only; 1 = remove.
DECLARE @Delete bit = 0;

DECLARE @Candidates TABLE (Id uniqueidentifier PRIMARY KEY);

-- Open drawers (Status 1) at the warehouse, with no cash in or out and no payment or refund.
INSERT INTO @Candidates (Id)
SELECT d.[Id]
FROM [ops].[CashDrawers] AS d
INNER JOIN [ops].[Warehouses] AS w ON w.[Id] = d.[WarehouseId]
LEFT JOIN [ops].[Payments] AS p ON p.[DrawerId] = d.[Id]
LEFT JOIN [ops].[Refunds] AS r ON r.[DrawerId] = d.[Id]
WHERE w.[Code] = @WarehouseCode
  AND d.[Status] = 1
  AND d.[CashIn] = 0
  AND d.[CashOut] = 0
  AND p.[Id] IS NULL
  AND r.[Id] IS NULL
  AND (@DrawerId IS NULL OR d.[Id] = @DrawerId)
GROUP BY d.[Id];

-- Step 1: what would be removed.
SELECT d.[Id], w.[Code] AS [Warehouse], u.[FullName] AS [Person], d.[Float], d.[CashIn], d.[CashOut], d.[OpenedUtc]
FROM [ops].[CashDrawers] AS d
INNER JOIN @Candidates AS c ON c.[Id] = d.[Id]
INNER JOIN [ops].[Warehouses] AS w ON w.[Id] = d.[WarehouseId]
LEFT JOIN [ops].[Users] AS u ON u.[Id] = d.[UserId];

DECLARE @Count int;
SELECT @Count = COUNT(*) FROM @Candidates;

IF @Delete = 0
BEGIN
    PRINT CONCAT(@Count, N' drawer(s) listed. Nothing changed. Set @Delete = 1 to remove.');
    RETURN;
END;

IF @Count <> 1
BEGIN
    RAISERROR(N'Expected exactly one drawer, found %d. Nothing changed. Set @DrawerId to the one to remove.', 16, 1, @Count);
    RETURN;
END;

BEGIN TRANSACTION;

DELETE d
FROM [ops].[CashDrawers] AS d
INNER JOIN @Candidates AS c ON c.[Id] = d.[Id];

IF @@ROWCOUNT <> 1
BEGIN
    ROLLBACK TRANSACTION;
    RAISERROR(N'The drawer changed meanwhile. Nothing changed.', 16, 1);
    RETURN;
END;

COMMIT TRANSACTION;
PRINT N'1 drawer removed.';
