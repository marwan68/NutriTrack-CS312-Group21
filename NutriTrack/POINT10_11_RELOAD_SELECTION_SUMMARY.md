# CS312 Points 10 and 11 — Refresh and record editing

## Point 10: reload after a database operation
- Log Meal: existing CreateMeal -> ExecuteNonQuery -> LoadCurrentUserData -> refresh calorie goal card is retained. Returning to Manage Meals creates a new form that retrieves fresh data.
- Manage Meals: ReloadMealsFromDatabase is the shared path for initial load, Search/Enter, category filter, F5, update and delete. It reloads TrackingData, retrieves a fresh DataSet with SqlDataAdapter.Fill(), replaces the bound DataTable, reloads the SQL summary and restores sorting/selected MealID if still visible. The previous DataSet is disposed after detaching it. No automatic search while typing; filter/refresh reuse the last submitted keyword.
- Weight: existing save and reload/RefreshWeight behavior retained, with separate error messages for write versus refresh.
- Dashboard water: AddWater then reload full cache and RefreshDashboard (labels, goal bars, meal list and chart). Replaces only the generated meal list panel to avoid duplicates.
- Profile: SaveProfile commits its transaction, then the form reloads; distinguish write and reload errors and show saved name/email on load.
- Dashboard, Analytics and Reports: navigation opens a new form and existing Load handlers retrieve actual data. No new schema required.
- A DataGridView.Refresh() repaint is not a database read. SQL Server remains the persistent source of truth.

## Point 11: select, load, edit, save
- Click existing Edit icon or double-click a data cell. DataBoundItem is a DataRowView; use its MealID, never the visual row index as the SQL key.
- GetMealByID reads the latest selected meal using SqlDataReader and parameters @MealID and @UserID. If deleted externally, inform the user and reload.
- Existing MealEditDialog pre-fills food name, type, date/time, calories, macros and notes. Optional time and existing photo are preserved. Cancel does not write.
- UpdateMeal uses parameterized UPDATE WHERE MealID=@MealID AND UserID=@UserID. DeleteMeal uses the same key and owner restriction with confirmation. Affected row count is checked. Reload after success; if a saved change cannot be displayed, show a refresh-specific error rather than imply the write failed.
- This is not optimistic concurrency control: a change by another session after the editor opens can still be overwritten. No schema changes or new admin privileges.

## Practical tests
1. Extract into a new folder, open solution, rebuild and run Debug on Windows with your existing SQL Server.
2. Add today's test meal, check Log Meal goal and Manage Meals. Sort calories, search by name, select the test meal. Edit icon/double-click must load its stored values. Cancel once; verify no database changes.
3. Edit calories, save and check same MealID in SSMS, grid value and SQL summary update immediately. Sort and selection should persist if record still matches filter. If edited name/type no longer matches, disappearance is expected, not deletion.
4. Type a new keyword without Enter. Refresh or edit must not apply that unsent text. Press Enter to apply it. Clear keyword and press Enter to show all matching category records.
5. Delete test meal after confirmation. Verify row removed from SQL and grid; unrelated rows remain. Cancel delete first to verify no write.
6. Press F5 on Manage Meals to reload existing search/filter. Optionally use SSMS to alter a disposable test meal and verify F5 displays current value. If a second session deleted a selected record, Edit should show not found and reload.
7. Navigate Dashboard, Analytics, Reports; verify totals for today's meals. Log water, save weight, update profile goals and check relevant controls and charts. Restart and confirm persistence.
8. Use breakpoints at GetMealByID, UpdateMeal, ReloadMealsFromDatabase, adapter.Fill(dataSet), and mealsBindingSource.DataSource = meals to trace the cycle.

## Verification scope
Archive integrity and source diff checked. Windows Forms compilation and live SQL Server behavior must be tested on the user's Windows computer; no .NET SDK available in this environment. Existing source files, resources, designer files and private development roster retained. Keep roster out of public GitHub and use normal authenticated accounts in Release.
