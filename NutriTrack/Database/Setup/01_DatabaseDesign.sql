-- NutriTrack / CS312: SQL Server database design (phase 3, point 1)
-- Run with SSMS against a SQL Server instance. Does not drop existing data.
IF DB_ID(N'NutriTrackDB') IS NULL
    EXEC(N'CREATE DATABASE NutriTrackDB');
GO
USE NutriTrackDB;
GO
SET XACT_ABORT ON;
BEGIN TRANSACTION;
IF OBJECT_ID(N'dbo.Users', N'U') IS NULL
CREATE TABLE dbo.Users (
    UserID INT IDENTITY(1,1) PRIMARY KEY,
    FullName NVARCHAR(100) NOT NULL CHECK (LEN(LTRIM(RTRIM(FullName))) > 0),
    Email NVARCHAR(254) NOT NULL UNIQUE,
    PasswordHash NVARCHAR(512) NULL, -- NULL only for non-login demo accounts
    Age INT NULL CHECK (Age BETWEEN 1 AND 120),
    Gender NVARCHAR(30) NULL,
    HeightCm DECIMAL(5,2) NULL CHECK (HeightCm > 0),
    Photo VARBINARY(MAX) NULL,
    CreatedAt DATETIME2(0) NOT NULL DEFAULT SYSDATETIME()
);
IF OBJECT_ID(N'dbo.UserGoals', N'U') IS NULL
CREATE TABLE dbo.UserGoals (
    UserID INT PRIMARY KEY REFERENCES dbo.Users(UserID),
    CalorieGoal INT NOT NULL DEFAULT 2000 CHECK (CalorieGoal > 0),
    ProteinGoalG DECIMAL(8,2) NOT NULL DEFAULT 120 CHECK (ProteinGoalG > 0),
    CarbsGoalG DECIMAL(8,2) NOT NULL DEFAULT 250 CHECK (CarbsGoalG > 0),
    FatGoalG DECIMAL(8,2) NOT NULL DEFAULT 70 CHECK (FatGoalG > 0),
    WaterGoalMl INT NOT NULL DEFAULT 2500 CHECK (WaterGoalMl > 0),
    TargetWeightKg DECIMAL(6,2) NOT NULL DEFAULT 65 CHECK (TargetWeightKg > 0),
    GoalType NVARCHAR(50) NULL
);
IF OBJECT_ID(N'dbo.MealTypes', N'U') IS NULL
CREATE TABLE dbo.MealTypes (
    MealTypeID INT IDENTITY(1,1) PRIMARY KEY,
    TypeName NVARCHAR(30) NOT NULL UNIQUE
);
IF OBJECT_ID(N'dbo.Meals', N'U') IS NULL
CREATE TABLE dbo.Meals (
    MealID INT IDENTITY(1,1) PRIMARY KEY,
    UserID INT NOT NULL REFERENCES dbo.Users(UserID),
    MealTypeID INT NOT NULL REFERENCES dbo.MealTypes(MealTypeID),
    FoodName NVARCHAR(150) NOT NULL CHECK (LEN(LTRIM(RTRIM(FoodName))) > 0),
    MealDate DATE NOT NULL,
    MealTime TIME(0) NULL,
    Calories DECIMAL(10,2) NOT NULL CHECK (Calories >= 0),
    ProteinG DECIMAL(8,2) NOT NULL CHECK (ProteinG >= 0),
    CarbsG DECIMAL(8,2) NOT NULL CHECK (CarbsG >= 0),
    FatG DECIMAL(8,2) NOT NULL CHECK (FatG >= 0),
    Notes NVARCHAR(1000) NULL,
    Photo VARBINARY(MAX) NULL
);
IF OBJECT_ID(N'dbo.WeightRecords', N'U') IS NULL
CREATE TABLE dbo.WeightRecords (
    WeightID INT IDENTITY(1,1) PRIMARY KEY,
    UserID INT NOT NULL REFERENCES dbo.Users(UserID),
    RecordDate DATE NOT NULL,
    WeightKg DECIMAL(6,2) NOT NULL CHECK (WeightKg > 0),
    CONSTRAINT UQ_Weight_User_Date UNIQUE(UserID, RecordDate)
);
IF OBJECT_ID(N'dbo.WaterRecords', N'U') IS NULL
CREATE TABLE dbo.WaterRecords (
    WaterID INT IDENTITY(1,1) PRIMARY KEY,
    UserID INT NOT NULL REFERENCES dbo.Users(UserID),
    AmountMl INT NOT NULL CHECK (AmountMl > 0),
    LoggedAt DATETIME2(0) NOT NULL DEFAULT SYSDATETIME()
);
IF NOT EXISTS (SELECT 1 FROM sys.indexes WHERE object_id=OBJECT_ID(N'dbo.Meals') AND name=N'IX_Meals_User_Date')
    CREATE INDEX IX_Meals_User_Date ON dbo.Meals(UserID, MealDate);
IF NOT EXISTS (SELECT 1 FROM sys.indexes WHERE object_id=OBJECT_ID(N'dbo.WaterRecords') AND name=N'IX_Water_User_Date')
    CREATE INDEX IX_Water_User_Date ON dbo.WaterRecords(UserID, LoggedAt);
COMMIT;
GO
-- Reference categories and optional demo data; rerunning does not duplicate them.
SET XACT_ABORT ON;
BEGIN TRANSACTION;
INSERT dbo.MealTypes(TypeName)
SELECT v.TypeName FROM (VALUES(N'Breakfast'),(N'Lunch'),(N'Snack'),(N'Dinner')) v(TypeName)
WHERE NOT EXISTS (SELECT 1 FROM dbo.MealTypes t WHERE t.TypeName=v.TypeName);
IF NOT EXISTS (SELECT 1 FROM dbo.Users WHERE Email=N'demo@example.invalid')
BEGIN
    INSERT dbo.Users(FullName,Email,HeightCm) VALUES(N'Demo User',N'demo@example.invalid',165);
    DECLARE @UserID INT=CONVERT(INT,SCOPE_IDENTITY());
    DECLARE @Today DATE=CONVERT(DATE,GETDATE());
    INSERT dbo.UserGoals(UserID) VALUES(@UserID);
    INSERT dbo.Meals(UserID,MealTypeID,FoodName,MealDate,MealTime,Calories,ProteinG,CarbsG,FatG)
    SELECT @UserID,t.MealTypeID,v.FoodName,@Today,v.MealTime,v.Calories,v.ProteinG,v.CarbsG,v.FatG
    FROM (VALUES (N'Breakfast',N'Oatmeal Bowl','08:00',450,15,60,12),
                 (N'Lunch',N'Grilled Chicken Salad','13:00',600,45,65,18),
                 (N'Snack',N'Yogurt & Granola','16:00',400,22,55,15))
         v(TypeName,FoodName,MealTime,Calories,ProteinG,CarbsG,FatG)
    JOIN dbo.MealTypes t ON t.TypeName=v.TypeName;
    INSERT dbo.WeightRecords(UserID,RecordDate,WeightKg)
    SELECT @UserID,DATEADD(DAY,v.OffsetDays,@Today),v.WeightKg
    FROM (VALUES(-28,69.0),(-21,68.9),(-14,68.8),(-7,68.4),(0,68.5)) v(OffsetDays,WeightKg);
    INSERT dbo.WaterRecords(UserID,AmountMl) VALUES(@UserID,500),(@UserID,500),(@UserID,500);
END;
COMMIT;
GO
