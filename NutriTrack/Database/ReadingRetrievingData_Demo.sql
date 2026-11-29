USE NutriTrackDB;
GO

/*
    NutriTrack - Reading and Retrieving Data demonstration
    Change @UserID to an existing UserID from dbo.Users.
    These are read-only SELECT statements; they do not modify records.
*/
DECLARE @UserID INT = 4;

-- 1. SELECT + JOIN: retrieve the user's saved meals and meal category.
SELECT
    m.MealID,
    m.FoodName,
    mt.TypeName AS MealType,
    m.MealDate,
    m.MealTime,
    m.Calories,
    m.ProteinG,
    m.CarbsG,
    m.FatG,
    m.Notes
FROM dbo.Meals AS m
INNER JOIN dbo.MealTypes AS mt
    ON mt.MealTypeID = m.MealTypeID
WHERE m.UserID = @UserID
ORDER BY m.MealDate DESC, m.MealTime DESC, m.MealID DESC;

-- 2. ExecuteScalar example: number of meals.
SELECT COUNT(*)
FROM dbo.Meals
WHERE UserID = @UserID;

-- 3. ExecuteScalar example: total calories across saved meals.
SELECT COALESCE(SUM(Calories), CONVERT(DECIMAL(10,2), 0))
FROM dbo.Meals
WHERE UserID = @UserID;

-- 4. ExecuteScalar examples: maximum and minimum calories in one meal.
-- COALESCE returns 0 when the user has no meals, instead of NULL.
SELECT COALESCE(MAX(Calories), CONVERT(DECIMAL(10,2), 0))
FROM dbo.Meals
WHERE UserID = @UserID;

SELECT COALESCE(MIN(Calories), CONVERT(DECIMAL(10,2), 0))
FROM dbo.Meals
WHERE UserID = @UserID;

-- 5. Retrieve weight history.
SELECT WeightID, RecordDate, WeightKg
FROM dbo.WeightRecords
WHERE UserID = @UserID
ORDER BY RecordDate DESC;

-- 6. Retrieve water records.
SELECT WaterID, AmountMl, LoggedAt
FROM dbo.WaterRecords
WHERE UserID = @UserID
ORDER BY LoggedAt DESC;

-- 7. ExecuteScalar example: total water recorded today.
SELECT COALESCE(SUM(AmountMl), 0)
FROM dbo.WaterRecords
WHERE UserID = @UserID
  AND CAST(LoggedAt AS DATE) = CAST(GETDATE() AS DATE);
GO
