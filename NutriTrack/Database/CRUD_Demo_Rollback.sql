-- Point 4: exercise the actual SQL Server schema using temporary test records.
-- No existing records are modified. Test records are rolled back on success/failure.
-- SQL Server identity counters can advance even when a transaction rolls back.
-- Run manually in SSMS after creating NutriTrackDB. This is not an application test.
USE NutriTrackDB;
GO
SET XACT_ABORT ON;
SET NOCOUNT ON;

BEGIN TRY
    BEGIN TRANSACTION;
    DECLARE @UserID INT, @OtherUserID INT, @MealID INT, @MealTypeID INT, @Rows INT;
    SELECT @MealTypeID = MealTypeID FROM dbo.MealTypes WHERE TypeName = N'Lunch';
    IF @MealTypeID IS NULL THROW 51000, 'Lunch meal type is missing.', 1;

    INSERT dbo.Users(FullName, Email, PasswordHash)
    VALUES (N'CRUD Test Owner', CONCAT(N'crud-owner-', NEWID(), N'@example.invalid'), N'CRUD_TEST_NO_LOGIN');
    SET @UserID = CONVERT(INT, SCOPE_IDENTITY());
    INSERT dbo.Users(FullName, Email, PasswordHash)
    VALUES (N'CRUD Test Other', CONCAT(N'crud-other-', NEWID(), N'@example.invalid'), N'CRUD_TEST_NO_LOGIN');
    SET @OtherUserID = CONVERT(INT, SCOPE_IDENTITY());

    -- C: INSERT a meal for the owner.
    INSERT dbo.Meals(UserID, MealTypeID, FoodName, MealDate, MealTime, Calories, ProteinG, CarbsG, FatG, Notes, Photo)
    VALUES (@UserID, @MealTypeID, N'CRUD Test Chicken', CONVERT(date, GETDATE()), NULL, 450, 30, 45, 12, NULL, NULL);
    SET @Rows = @@ROWCOUNT;
    SET @MealID = CONVERT(INT, SCOPE_IDENTITY());
    IF @Rows <> 1 THROW 51001, 'CREATE did not insert exactly one row.', 1;
    SELECT N'CREATE' AS Operation, @Rows AS AffectedRows, @MealID AS MealID;

    -- R: SELECT the saved record and inspect optional NULL values.
    IF NOT EXISTS (SELECT 1 FROM dbo.Meals WHERE MealID = @MealID AND UserID = @UserID AND Calories = 450 AND MealTime IS NULL)
        THROW 51002, 'READ did not find the expected record.', 1;
    SELECT N'READ' AS Operation, m.MealID, m.UserID, m.FoodName, t.TypeName, m.Calories, m.MealTime, m.Notes
    FROM dbo.Meals m INNER JOIN dbo.MealTypes t ON t.MealTypeID = m.MealTypeID
    WHERE m.MealID = @MealID AND m.UserID = @UserID;

    -- Verify that another user's ID cannot update the owner's meal.
    UPDATE dbo.Meals SET Calories = 999 WHERE MealID = @MealID AND UserID = @OtherUserID;
    SET @Rows = @@ROWCOUNT;
    IF @Rows <> 0 THROW 51003, 'Other-user UPDATE unexpectedly changed a row.', 1;
    SELECT N'UPDATE wrong owner' AS Operation, @Rows AS AffectedRows;

    -- U: UPDATE only the selected meal belonging to the signed-in user.
    UPDATE dbo.Meals SET FoodName = N'CRUD Test Chicken Updated', Calories = 500
    WHERE MealID = @MealID AND UserID = @UserID;
    SET @Rows = @@ROWCOUNT;
    IF @Rows <> 1 THROW 51004, 'UPDATE did not affect exactly one row.', 1;
    IF NOT EXISTS (SELECT 1 FROM dbo.Meals WHERE MealID = @MealID AND UserID = @UserID AND Calories = 500)
        THROW 51005, 'Updated value was not saved.', 1;
    SELECT N'UPDATE' AS Operation, @Rows AS AffectedRows, @MealID AS MealID;

    -- Verify that another user's ID cannot delete the owner's meal.
    DELETE dbo.Meals WHERE MealID = @MealID AND UserID = @OtherUserID;
    SET @Rows = @@ROWCOUNT;
    IF @Rows <> 0 THROW 51006, 'Other-user DELETE unexpectedly changed a row.', 1;
    SELECT N'DELETE wrong owner' AS Operation, @Rows AS AffectedRows;

    -- D: DELETE only the selected meal belonging to the signed-in user.
    DELETE dbo.Meals WHERE MealID = @MealID AND UserID = @UserID;
    SET @Rows = @@ROWCOUNT;
    IF @Rows <> 1 THROW 51007, 'DELETE did not affect exactly one row.', 1;
    IF EXISTS (SELECT 1 FROM dbo.Meals WHERE MealID = @MealID)
        THROW 51008, 'Deleted record still exists.', 1;
    SELECT N'DELETE' AS Operation, @Rows AS AffectedRows, @MealID AS MealID;

    ROLLBACK TRANSACTION;
    SELECT N'All SQL CRUD assertions passed; test records rolled back.' AS Result;
END TRY
BEGIN CATCH
    IF XACT_STATE() <> 0 ROLLBACK TRANSACTION;
    THROW;
END CATCH;
GO
