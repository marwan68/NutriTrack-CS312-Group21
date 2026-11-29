USE NutriTrackDB;
GO

-- Replace this email with the account used to test the application.
DECLARE @Email NVARCHAR(254) = N'ahmedtest2026@example.com';
DECLARE @UserID INT;

SELECT @UserID = UserID
FROM dbo.Users
WHERE Email = @Email;

IF @UserID IS NULL
BEGIN
    SELECT N'No user found for this email.' AS VerificationResult;
    RETURN;
END;

SELECT UserID, FullName, Email, Age, Gender, HeightCm
FROM dbo.Users
WHERE UserID = @UserID;

SELECT *
FROM dbo.UserGoals
WHERE UserID = @UserID;

SELECT m.MealID, m.UserID, mt.TypeName, m.FoodName, m.MealDate,
       m.MealTime, m.Calories, m.ProteinG, m.CarbsG, m.FatG, m.Notes,
       DATALENGTH(m.Photo) AS PhotoBytes
FROM dbo.Meals AS m
INNER JOIN dbo.MealTypes AS mt ON mt.MealTypeID = m.MealTypeID
WHERE m.UserID = @UserID
ORDER BY m.MealDate DESC, m.MealTime DESC;

SELECT WeightID, UserID, RecordDate, WeightKg
FROM dbo.WeightRecords
WHERE UserID = @UserID
ORDER BY RecordDate DESC;

SELECT WaterID, UserID, AmountMl, LoggedAt
FROM dbo.WaterRecords
WHERE UserID = @UserID
ORDER BY LoggedAt DESC;
GO
