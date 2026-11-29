-- Points 5 and 6: read-only demonstration of the application's query.
-- Set the UserID to your account's database ID (not university ID).
USE NutriTrackDB;
GO
DECLARE @UserID INT = 4;
DECLARE @Search NVARCHAR(150) = N'chicken'; -- N'' = all names
DECLARE @MealType NVARCHAR(30) = N'Lunch'; -- NULL = All Meals

SELECT m.MealID, m.FoodName, mt.TypeName, m.MealDate, m.MealTime,
       m.Calories, m.ProteinG, m.CarbsG, m.FatG, m.Notes, m.Photo
FROM dbo.Meals AS m
INNER JOIN dbo.MealTypes AS mt ON mt.MealTypeID = m.MealTypeID
WHERE m.UserID = @UserID
  AND (@Search = N'' OR CHARINDEX(@Search, m.FoodName COLLATE Latin1_General_100_CI_AS) > 0)
  AND (@MealType IS NULL OR mt.TypeName = @MealType)
ORDER BY m.MealDate DESC, m.MealTime DESC, m.MealID DESC;
-- Try empty search + NULL type, uppercase text, apostrophes, % and _, and a nonexistent name.
-- SQL variables here demonstrate the query; C# supplies typed SqlParameters at runtime.
