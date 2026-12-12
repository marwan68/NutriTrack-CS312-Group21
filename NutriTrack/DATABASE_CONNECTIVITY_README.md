# NutriTrack ADO.NET Database Connectivity

This update keeps the existing Windows Forms screens, Designer files, resources, charts, and navigation. SQL Server is the permanent source of truth; `TrackingData` is only the in-memory cache for the signed-in user's current session.

## Connection

`Database/DatabaseConnection.cs` uses this portable default configuration (override with `NUTRITRACK_CONNECTION_STRING`):

- Server: `(localdb)\MSSQLLocalDB`
- Database: `NutriTrackDB`
- Authentication: Windows Integrated Security

PowerShell override for SQL Server Express:

```powershell
$env:NUTRITRACK_CONNECTION_STRING = 'Server=.\\SQLEXPRESS;Database=NutriTrackDB;Integrated Security=True;TrustServerCertificate=True;Connect Timeout=10;'
```

Set the variable before launching the client. Do not commit passwords or local server names.

Do not add a test button to the Dashboard. `DatabaseConnection.TestConnection(out string message)` is available for code-level diagnostics.

## Database operations connected

- Register: inserts the user and default `UserGoals` in one SQL transaction.
- Login: retrieves the user and verifies the PBKDF2 password hash.
- Dashboard and data screens: reload profile, goals, meals, weights, and water records for `TrackingData.CurrentUserID`.
- Log Meal: inserts into `dbo.Meals`, including meal type, date/time, nutrition, notes, and optional photo.
- Manage Meals: reads the user's meals, updates existing rows, and deletes rows scoped by both `MealID` and `UserID`.
- Weight: inserts or updates the user's unique `RecordDate` row in `dbo.WeightRecords`.
- Log Water: inserts a permanent row in `dbo.WaterRecords`; the date total is recalculated from SQL Server.
- Profile: updates `dbo.Users` and `dbo.UserGoals` transactionally.
- Analytics and Reports: reload the user's saved records before calculating summaries and charts.

## Important tables and columns

The code follows the supplied database design:

- `Users`: `UserID`, `FullName`, `Email`, `Age`, `Gender`, `HeightCm`, `Photo`
- `UserGoals`: `UserID`, `CalorieGoal`, `ProteinGoalG`, `CarbsGoalG`, `FatGoalG`, `WaterGoalMl`, `TargetWeightKg`, `GoalType`
- `MealTypes`: `MealTypeID`, `TypeName`
- `Meals`: `MealID`, `UserID`, `MealTypeID`, `FoodName`, `MealDate`, `MealTime`, `Calories`, `ProteinG`, `CarbsG`, `FatG`, `Notes`, `Photo`
- `WeightRecords`: `WeightID`, `UserID`, `RecordDate`, `WeightKg`
- `WaterRecords`: `WaterID`, `UserID`, `AmountMl`, `LoggedAt`

## Test sequence

1. Open `NutriTrack.sln` in Visual Studio and allow NuGet Restore to finish.
2. Select **Build > Rebuild Solution**.
3. Register or log in to a test account.
4. Add a meal, then navigate to Dashboard and Manage Meals. The meal should remain visible.
5. Edit the meal and verify its values remain after navigating away and back.
6. Delete the meal and verify it no longer appears.
7. Add a weight record and water amount; navigate away and return. Both should remain.
8. Close and reopen the application, log in again, and verify all saved data remains.
9. Run `Database/VerifyPersistence.sql` in SSMS after changing the email variable to the test account.

The project must be built and exercised on the Windows PC with the user's Visual Studio and SQL Server instance; this environment cannot launch Windows Forms or connect to that local SQL Server.


## Assignment Point 3 - Reading and Retrieving Data

NutriTrack demonstrates database retrieval in `Database/NutriTrackRepository.cs`:

- `SELECT` statements retrieve the current user's profile, goals, meals, weight records and water records.
- `SqlCommand` executes each parameterized query.
- `ExecuteReader()` + `SqlDataReader` retrieve multiple rows (for example, the user's meal list and weight history).
- `reader.Read()` moves through the returned records.
- `reader.IsDBNull(columnIndex)` checks nullable fields before reading them. Optional meal time, notes, photo, profile fields and optional values are handled safely.
- `ExecuteScalar()` retrieves one value at a time. `GetCurrentUserMealSummary()` demonstrates `COUNT(*)`, `SUM(Calories)`, `MAX(Calories)` and `MIN(Calories)` for the signed-in user.
- `COALESCE` in aggregate SQL returns zero for an empty result instead of SQL NULL.
- The Manage Meals screen displays the retrieved count, total calories, maximum meal calories and minimum meal calories in its subtitle, while the DataGridView displays the retrieved meal rows.
- All user-data retrieval queries are filtered by the authenticated `TrackingData.CurrentUserID`.

Run `Database/ReadingRetrievingData_Demo.sql` in SSMS to inspect the same types of read-only queries. Change `@UserID` to an existing account ID before running it.

## Team Access (DEV)

Debug builds support the six configured team university IDs through a dedicated development login dialog. Each member receives a separate test account and default goals automatically. Regular login still requires its password. No admin permissions are granted. Release builds exclude the passwordless implementation. The optional Debug roster is a private local file excluded from the public repository; use synthetic development data and ordinary registered accounts for demonstrations. See `TEAM_DEVELOPMENT_LOGIN.md`.
