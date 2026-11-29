# CS312 Point 7 — Disconnected Data Access

## Implementation
- `Database/NutriTrackRepository.cs`: `SearchMeals()` returns a `DataSet` containing two named `DataTable` objects: `Meals` (actual SQL-filtered records for the current user) and `MealTypes` (database categories). A single parameterized command returns two SELECT result sets. `SqlDataAdapter.TableMappings` names them and `Fill(dataSet)` loads both tables. The connection starts closed; Fill opens and closes it automatically. The command, adapter and connection are disposed before the result reaches the form.
- `Forms/ManageMealsForm.cs`: `RefreshMeals()` uses the returned tables after the connection is disposed. It reads `DataRow` objects, maps them to the existing meal model, populates the existing grid and updates the category dropdown from MealTypes. The selection event is guarded during option refresh. The temporary DataSet is disposed after use. `MealID`, nullable time, notes and photo remain available for Edit/Delete. No data is written by Fill.
- `LoadCurrentUserData()` and authentication still use `SqlDataReader` and `ExecuteReader()` (connected architecture). `GetCurrentUserMealSummary()` still uses `ExecuteScalar()` for all-user-meal totals. CRUD retains `ExecuteNonQuery()` with user ownership conditions. Search remains parameterized and manual (Enter or Search); category changes apply filters automatically. No filtered results overwrite the full TrackingData cache.

## Why both architectures?
A SqlDataReader reads rows while a connection remains open. A DataTable stores a table in memory; a DataSet can hold multiple tables. The SqlDataAdapter Fill method retrieves data while connected, then the caller can access that snapshot offline. A snapshot does not automatically synchronize edits; the existing repository INSERT/UPDATE/DELETE operations persist changes, then the form reloads. Direct DataSource/BindingSource binding is reserved for Point 8; the existing grid rendering is retained in this milestone.

## Debug verification
1. Extract to a new directory. Open NutriTrack.sln, restore NuGet, Rebuild Solution, run Debug. Existing database/schema and connection string remain unchanged.
2. Log in. Open Manage Meals. Check all saved meals and database categories. Add and edit a test meal, then delete only the test meal.
3. Place a breakpoint on the Debug.Assert immediately after `adapter.Fill(dataSet)`. In Locals or Watch inspect `connection.State` (Closed), `dataSet.Tables.Count` (2), `dataSet.Tables["Meals"].Rows.Count` and `dataSet.Tables["MealTypes"].Rows.Count`. The latter is normally 4 for the supplied schema. The former depends on the current account and filters.
4. Step into RefreshMeals and inspect `meals.Rows` and `types.Rows` after SearchMeals has returned. No SQL connection is needed to read these rows. A later query still requires SQL Server connectivity.
5. Type a search term: no refresh until Enter or Search. Select Lunch, try combined search, clear search and choose All Meals. Check no-match and empty-account cases (the Meals table should have zero rows while MealTypes remains populated).
6. Verify the Manage Meals summary still describes all saved meals, Dashboard and Analytics retain full totals, and another user's meals do not appear.
7. Confirm normal login, Team Access in Debug, navigation, charts, weight and water still behave as before.

## Verification limits
The archive was compared with the Point 5/6 manual-search archive; no original files were removed. Static source inspection only: a Windows Forms build and SQL Server runtime test are required on the team's Windows machine. The private development roster remains excluded from Git; do not publish it.
