# NutriTrack - Assignment Point 3 and Team Login

## 1. Reading and Retrieving Data

The data-access layer is `Database/NutriTrackRepository.cs`.

### SELECT + SqlCommand + SqlDataReader + ExecuteReader
`LoadCurrentUserData()` runs parameterized SELECT statements to retrieve:
- the signed-in user's profile and goals;
- the user's meal records joined to `MealTypes`;
- the user's weight history;
- the user's water totals grouped by date.

Each command uses `SqlCommand`. Multi-row queries use `ExecuteReader()` and loop with `while (reader.Read())`. The retrieved values are placed into `TrackingData`, which is an in-memory cache for the current signed-in user. SQL Server remains the permanent source of truth.

### NULL handling
The code checks `reader.IsDBNull(...)` before reading optional database values, including profile age, gender, height/photo, meal time, notes and photo. Safe defaults are used for optional goal and nutrition values. Water/weight rows are also checked before values are read.

### ExecuteScalar
`GetCurrentUserMealSummary()` demonstrates `ExecuteScalar()` for single-value database results:
- `COUNT(*)`: number of saved meals;
- `SUM(Calories)`: total calories across saved meals;
- `MAX(Calories)`: highest calories in one meal;
- `MIN(Calories)`: lowest calories in one meal.

The Manage Meals screen displays these database results in its subtitle. `COALESCE` returns zero when a user has no meals, instead of returning SQL NULL.

`SaveMeal()` also uses `ExecuteScalar()` to retrieve the generated MealID after an INSERT, and to look up the selected MealTypeID.

## 2. Team Access (DEV) — University ID only

The former password-protected team shortcut is replaced by a Debug-only University ID dialog. The ordinary password-protected Login is unchanged. Six members are configured in the private `TeamMembers.local.tsv` file, using stable slots 01–06. A valid ID displays a personalized welcome and opens that member's dedicated development account. An unknown ID is rejected.

`Database/DevelopmentTeamAccess.cs` creates the account and its default goals in one SQL transaction on first access, and reuses the same account on subsequent logins. It never signs in to an existing regular account or grants admin privileges. Dedicated account markers are deliberately incompatible with normal PBKDF2 verification. Use development accounts and test data only: university IDs are not secret authentication credentials. No SQL migration is required on the existing NutriTrackDB schema.

The private roster is copied to the output directory for Debug builds only. The link is hidden and the passwordless implementation is excluded in Release builds. Do not publish the private roster or build output to GitHub; `.gitignore` excludes these paths. Do not change the slot assignments once team accounts have been created. See `TEAM_DEVELOPMENT_LOGIN.md` for details.

## 3. Files added or updated

Added:
- `Database/PasswordHashing.cs`
- `Database/DevelopmentTeamAccess.cs`
- `TeamMembers.local.tsv` (private, ignored by Git)
- `Forms/TeamAccessDialog.cs`
- `Database/ReadingRetrievingData_Demo.sql`

Updated:
- `Database/NutriTrackRepository.cs`
- `Forms/LoginForm.cs`
- `Forms/LoginForm.Designer.cs`
- `Forms/RegisterForm.cs`
- `Forms/ManageMealsForm.cs`
- `DATABASE_CONNECTIVITY_README.md`

Existing Forms, Designer files, Resources, charts and navigation have been retained.

## 4. How to demonstrate Point 3

1. Sign in to NutriTrack.
2. Open Manage Meals.
3. Observe the DataGridView: it displays the retrieved meal records.
4. Observe the subtitle: it displays the database meal count, total calories, maximum calories and minimum calories.
5. Run `Database/ReadingRetrievingData_Demo.sql` in SSMS after changing `@UserID` to the signed-in user's ID.
6. Explain that `ExecuteReader()` returns multiple rows, while `ExecuteScalar()` returns one aggregate value at a time.
