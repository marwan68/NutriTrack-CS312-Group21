# CS312 Points 5 and 6 — Parameterized SQL Commands; Search and Filtering

Base: Point 4 Complete CRUD. No database schema changes or new dependencies.

## Point 5: parameter audit
Reviewed all SqlCommand construction sites in the C# source (20 after this update):
- DatabaseConnection: constant SELECT 1 (no input).
- RegisterForm: typed full name, email, password hash and generated UserID.
- DevelopmentTeamAccess: typed marker, name, email, UserID. Development-only logic unchanged.
- NutriTrackRepository: login identifier, profile/goals, full meal retrieval, summaries, weight and water, meal type lookup, insert/update/delete meals, profile updates, and new search.
All reviewed command texts are fixed SQL strings (or selected from fixed alternatives / fixed internal summary queries). No user values are concatenated into SQL. No AddWithValue calls. The INSERT plus SCOPE_IDENTITY calls for account creation remain unchanged.
Typed values match the included setup schema: IDs INT; FoodName NVARCHAR(150); TypeName NVARCHAR(30); Email NVARCHAR(254); PasswordHash NVARCHAR(512); MealDate DATE; MealTime TIME; LoggedAt DATETIME2; Calories DECIMAL(10,2); macros DECIMAL(8,2); WeightKg DECIMAL(6,2); HeightCm DECIMAL(5,2); Photo VARBINARY(MAX); Notes NVARCHAR(1000). Nullable parameters use DBNull.Value. Decimal helper sets precision and scale. Search text uses NVARCHAR(150), matching FoodName length. A typed null filter represents All Meals.

## Point 6: database-backed search
New NutriTrackRepository.SearchMeals uses SELECT, INNER JOIN, WHERE, typed parameters, ExecuteReader and the shared ReadMeal mapper. CHARINDEX implements literal case-insensitive substring search, so %, _, [ and apostrophes are data rather than pattern operators. Category equality filters Breakfast/Lunch/Dinner/Snack; NULL means All Meals. Search and category can be combined, and every query includes the signed-in UserID. Results sorted newest first. Search returns a separate list, not a replacement for TrackingData.Meals; summary and other screens still represent all saved meals.
ManageMealsForm retains the existing UI, manual search using Enter or the Search button, category dropdown, row IDs/metadata and CRUD. Enter invokes Search. After update/delete, the current filters are reapplied and the summary is refreshed. Errors are displayed; stale rows are cleared and editing disabled on failure. Queries are synchronous on the UI thread, consistent with this local development app.

## Test in Visual Studio + SSMS
1. Rebuild and run Debug, login to test account. No new SQL setup required if the Point 4 database exists.
2. Add Chicken Salad (Lunch), Chicken Sandwich (Dinner), Oatmeal (Breakfast), and Chef's Salad (Lunch).
3. Search chicken with All Meals -> both chicken records, even uppercase CHICKEN. Lunch -> only Chicken Salad. Clear search with Lunch -> both Lunch meals. All Meals + empty search -> all own records. Search unmatched text -> zero rows.
4. Search Chef's, %, _, and a SQL-looking string such as ' OR 1=1 --. They are literal values; no unrelated records should be returned. Use only test accounts/data.
5. Verify typing alone does not search; Search button, Enter and filter dropdown apply the query. Edit or delete a test meal in a filtered view; confirm filter persists and the database record changes. Dashboard totals must still include all meals, not only matches.
6. Use another test account and verify isolation. Compare with the read-only Database/SearchFiltering_Demo.sql, substituting the correct database UserID.
7. Test normal login, development login, registration, water, weight, analytics and reports for regressions.

Static source and archive checks only; Windows Forms build and live SQL Server tests must be performed on the target Windows machine. Keep TeamMembers.local.tsv private and do not commit it. Data binding / SqlDataAdapter are separate later requirements, not changed here.
