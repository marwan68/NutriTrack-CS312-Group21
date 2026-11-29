/*
    NutriTrack Point 14 — safe transaction demonstration.
    This script uses a local temporary table only. It does not insert, update
    or delete any rows in the permanent NutriTrack database tables.
*/
SET NOCOUNT ON;

CREATE TABLE #TransactionDemo
(
    DemoID INT NOT NULL PRIMARY KEY,
    DemoValue NVARCHAR(50) NOT NULL
);

-- Example 1: both commands succeed, so COMMIT keeps both changes.
BEGIN TRANSACTION;
INSERT INTO #TransactionDemo (DemoID, DemoValue)
VALUES (1, N'Created');

UPDATE #TransactionDemo
SET DemoValue = N'Committed'
WHERE DemoID = 1;
COMMIT TRANSACTION;

SELECT N'After COMMIT' AS TestStage, DemoID, DemoValue
FROM #TransactionDemo;

-- Example 2: a first command succeeds, then ROLLBACK undoes it.
BEGIN TRANSACTION;
INSERT INTO #TransactionDemo (DemoID, DemoValue)
VALUES (2, N'This row will be rolled back');

UPDATE #TransactionDemo
SET DemoValue = N'Changed but not committed'
WHERE DemoID = 2;
ROLLBACK TRANSACTION;

SELECT N'After ROLLBACK' AS TestStage, DemoID, DemoValue
FROM #TransactionDemo;
-- Only DemoID = 1 should remain.

DROP TABLE #TransactionDemo;
