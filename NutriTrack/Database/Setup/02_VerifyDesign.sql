USE NutriTrackDB;
GO
SELECT name AS TableName FROM sys.tables ORDER BY name;
SELECT name AS ForeignKey, OBJECT_NAME(parent_object_id) AS ChildTable,
       OBJECT_NAME(referenced_object_id) AS ParentTable FROM sys.foreign_keys;
SELECT u.FullName,g.* FROM dbo.Users u JOIN dbo.UserGoals g ON g.UserID=u.UserID;
SELECT m.MealID,t.TypeName,m.FoodName,m.MealDate,m.Calories,m.ProteinG,m.CarbsG,m.FatG
FROM dbo.Meals m JOIN dbo.MealTypes t ON t.MealTypeID=m.MealTypeID
JOIN dbo.Users u ON u.UserID=m.UserID WHERE u.Email=N'demo@example.invalid';
SELECT SUM(m.Calories) AS TotalCalories,SUM(m.ProteinG) AS ProteinG,SUM(m.CarbsG) AS CarbsG,SUM(m.FatG) AS FatG
FROM dbo.Meals m JOIN dbo.Users u ON u.UserID=m.UserID WHERE u.Email=N'demo@example.invalid';
SELECT w.RecordDate,w.WeightKg FROM dbo.WeightRecords w JOIN dbo.Users u ON u.UserID=w.UserID WHERE u.Email=N'demo@example.invalid' ORDER BY w.RecordDate;
SELECT SUM(w.AmountMl) AS TotalWaterMl FROM dbo.WaterRecords w JOIN dbo.Users u ON u.UserID=w.UserID WHERE u.Email=N'demo@example.invalid';
