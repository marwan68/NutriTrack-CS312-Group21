# NutriTrack — Points 14 and 15

This update completes the source implementation for the course requirements on Database Transactions and Reports / Statistics / Charts.

## Point 14 — Database Transactions

NutriTrack demonstrates ADO.NET transactions in meaningful multi-command operations:

1. `Forms/RegisterForm.cs`
   - Opens one `SqlConnection`.
   - Calls `BeginTransaction()`.
   - Inserts a row into `dbo.Users` and retrieves the new `UserID` with `ExecuteScalar()`.
   - Inserts the related default row into `dbo.UserGoals`.
   - Both `SqlCommand` objects use the same connection and the same `SqlTransaction`.
   - Calls `Commit()` only after both commands succeed.
   - On failure, calls `DatabaseErrors.TryRollback(transaction)` and rethrows the original error.

2. `Database/NutriTrackRepository.cs` — `SaveProfile()`
   - Updates `dbo.Users` and `dbo.UserGoals` as one logical operation.
   - Both commands are assigned to the same connection and transaction.
   - Requires exactly one affected row from each UPDATE.
   - Commits only after both updates succeed; otherwise rolls back.

3. `Database/NutriTrackRepository.cs` — `SaveWeight()`
   - Starts a transaction for the weight upsert.
   - First attempts an UPDATE for the current user's selected date.
   - If no row exists, performs an INSERT using the same connection and transaction.
   - Commits after the correct operation succeeds; rolls back on failure.

All transaction commands are parameterized. `using` disposes the connection, commands and transaction. `DatabaseErrors.TryRollback()` records rollback failures without hiding the original exception.

### How to test Point 14

- Register a new test account. Check that exactly one corresponding row exists in both `dbo.Users` and `dbo.UserGoals`.
- Save a changed name and calorie goal in Profile. Check that both tables contain the new values.
- Save weight for a date with no existing record (INSERT path), then save again for the same date (UPDATE path).
- Run `Database/Point14_Transaction_Demo.sql` in SSMS to see a successful COMMIT and a ROLLBACK using a temporary table. This demonstration does not modify NutriTrack's permanent tables.
- Review the catch blocks to verify that failures call rollback before the exception is returned to the form's error handler.

## Point 15 — Reports / Statistics / Charts

`NutriTrackRepository.GetReportData(days)` retrieves report data directly from SQL Server for the authenticated `UserID` and a validated 7-, 30- or 90-day period. It uses parameterized SQL and `SqlDataAdapter.Fill()` to create a DataSet containing:

| DataTable | Actual database data |
|---|---|
| `Summary` | Meal count, total calories, average calories per logged day, days meeting calorie goal, logged days, maximum daily calories and macro totals |
| `DailyCalories` | Daily calorie totals for the trend chart |
| `MealTypeDistribution` | Meal count and calorie total per meal category |
| `WeightSummary` | First and latest weight in the selected period, and number of weight entries |
| `WaterSummary` | Total water, number of water entries and number of water-logging days |
| `MealDetails` | Actual meal rows used for CSV export |

`ReportsForm.RefreshReport()` uses these database result tables to populate the summary labels and highlights. The calorie trend chart receives the `DailyCalories` DataTable through `DynamicChart.ConfigureData()`. The chart copies those date/value pairs and draws them using GDI+.

CSV export queries `MealDetails` from SQL Server again for the selected period; it does not export manually entered sample rows.

`AnalyticsForm` and `DashboardForm` also call `LoadCurrentUserData()`, which loads the signed-in user's saved meals, weights, water records and goals from SQL Server before calculating the displayed totals and GDI+ charts. `GetCurrentUserMealSummary()` also demonstrates `ExecuteScalar()` for COUNT, SUM, MAX and MIN.

### How to test Point 15

1. Log in with a real test account.
2. Add meals on different dates and under different meal categories.
3. Add at least two weight records on different dates and log water.
4. Open Reports and select Last 7 Days, Last 30 Days and Last 90 Days.
5. Compare the labels and category highlight with the SQL queries below, replacing `@UserID` with the signed-in account's UserID and using the same date range.
6. Check the trend chart against the daily totals query.
7. Export the CSV and compare its rows with the `MealDetails` result.
8. Change or delete a database record, reopen Reports, and confirm the new values appear.
9. Test an account with no records in the selected period; the report should show zero/empty results instead of fabricated sample statistics.

Example SQL checks:

```sql
DECLARE @UserID INT = 1; -- replace with the signed-in user's UserID
DECLARE @FromDate DATE = DATEADD(DAY, -29, CONVERT(date, GETDATE()));
DECLARE @ToDateExclusive DATE = DATEADD(DAY, 1, CONVERT(date, GETDATE()));

-- Meal count and total calories
SELECT COUNT(*) AS MealsLogged,
       COALESCE(SUM(Calories), 0) AS TotalCalories
FROM dbo.Meals
WHERE UserID = @UserID
  AND MealDate >= @FromDate
  AND MealDate < @ToDateExclusive;

-- Category distribution
SELECT mt.TypeName, COUNT(*) AS MealCount,
       COALESCE(SUM(m.Calories), 0) AS TotalCalories
FROM dbo.Meals AS m
JOIN dbo.MealTypes AS mt ON mt.MealTypeID = m.MealTypeID
WHERE m.UserID = @UserID
  AND m.MealDate >= @FromDate
  AND m.MealDate < @ToDateExclusive
GROUP BY mt.TypeName
ORDER BY COUNT(*) DESC, mt.TypeName;

-- Daily calorie totals for the chart
SELECT MealDate, SUM(Calories) AS TotalCalories
FROM dbo.Meals
WHERE UserID = @UserID
  AND MealDate >= @FromDate
  AND MealDate < @ToDateExclusive
GROUP BY MealDate
ORDER BY MealDate;
```

## Important distinction

The setup script may insert demo rows for a demo account. Those rows are only initial database seed data. Once a user logs in, the Dashboard, Analytics and Reports are populated from records belonging to that authenticated user. SQL Server is the permanent source of truth; the in-memory `TrackingData` collection is a cache, not manually entered report output.

## Build and runtime verification

This source update was inspected and packaged. It must still be built and run in Visual Studio on a Windows machine with the project's SQL Server database available. SQL report results, transaction commits and UI charts must be confirmed against that local database before submission.
