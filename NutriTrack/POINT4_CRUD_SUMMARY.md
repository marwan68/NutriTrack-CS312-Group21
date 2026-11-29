# CS312 — Point 4: Complete CRUD Operations

## Scope
NutriTrack demonstrates the full CRUD cycle using its existing Meals module. The existing weight, water, profile, registration, login, development Team Access, navigation and GDI+ features remain in place. No new database table or migration is required for this point. Weight and water history do not gain new edit/delete controls in this update; complete CRUD is demonstrated on meals.

## Implementation

| Operation | Existing UI | Repository | SQL / ADO.NET |
|---|---|---|---|
| Create | Log Meal → Add Meal | CreateMeal → WriteMeal | INSERT / ExecuteNonQuery |
| Read | Manage Meals, Dashboard, etc. | LoadCurrentUserData | SELECT JOIN / ExecuteReader |
| Update | Manage Meals → Edit → Save Changes | UpdateMeal → WriteMeal | UPDATE / ExecuteNonQuery |
| Delete | Manage Meals → Delete → Yes | DeleteMeal | DELETE / ExecuteNonQuery |

Every meal INSERT, UPDATE and DELETE expects exactly one affected row. UPDATE and DELETE include both MealID (primary key) and the signed-in UserID, and an invalid/missing ID is rejected. The INSERT does not need to return an identity value because the subsequent SELECT reloads MealID from the database. Existing ExecuteScalar calls for summary statistics and meal type lookup are retained.

The edit dialog retains the stored photo, allows optional time to remain NULL, and validates text lengths. The repository validates input before writing and passes typed SQL parameters. The existing Manage Meals grid stores the retrieved Meal object in each row's Tag. This preserves the actual database MealID even if rows are sorted or filtered. After writes, the page reloads records and summary statistics. A failed refresh is distinguished from a successful write; don't retry an INSERT just because a refresh failed. The grid is cleared if reloading fails, and Search can retry the load.

The previously supplied database creation and verification scripts are copied, unchanged, into Database/Setup. Use the creation script on a fresh SQL Server database; it is not a migration for an existing database with a different schema. No SQL script executes automatically. DatabaseConnection.cs retains the original server setting; teammates must configure their own SQL Server instance as appropriate. The local development roster remains private and must not be committed to a public repository.

## Test on Windows (not executed in the authoring environment)

1. Extract into a new directory, open NutriTrack.sln, restore NuGet, Rebuild Solution, run Debug.
2. Sign in with a test account, or use the existing Debug-only Team Access on a development database.
3. Add a meal named `CRUD Test Meal` with 450 kcal, select Lunch and today's date. Expect `Rows inserted: 1`.
4. In Manage Meals, locate the meal and confirm 450 kcal. Dashboard today should include its calories. Verify the row using Database/VerifyPersistence.sql with the actual account email.
5. Click its Edit icon, change the name and calories to 500, save. Expect `Rows updated: 1`; the same MealID must remain in SQL Server. Check the summary and Dashboard.
6. Click Delete and choose No; confirm no change. Click Delete and choose Yes; expect `Rows deleted: 1`; verify no row with that MealID remains in SQL Server.
7. Add a second test meal and restart the application. Confirm persistence. Log in as a different test user and verify they cannot see the first user's meals. Test a blank name, an apostrophe in the name, optional notes, and the meal type filter.
8. Run Database/CRUD_Demo_Rollback.sql separately in SSMS: expect CREATE=1, UPDATE wrong owner=0, UPDATE=1, DELETE wrong owner=0, DELETE=1 and a final pass result. This script checks the SQL schema and scoped commands, not WinForms or the C# application. It rolls back its temporary test rows (identity sequences may advance).

## Verification limits
The source paths and changes were compared with the previous Point 3 ZIP and the archive was tested for integrity. No Windows Forms build or live SQL Server execution was available during this update. Point 4 is implemented in source; run the above checks before considering it fully verified. Other assignment requirements (e.g., disconnected DataTable binding) are outside this update.
