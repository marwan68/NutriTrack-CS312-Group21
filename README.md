# NutriTrack — CS312 Group 21

NutriTrack is a C# Windows Forms desktop application for tracking meals, calories, macronutrients, water intake, body weight, and personal nutrition goals. This repository contains the complete Visual Studio project and its SQL Server database setup scripts.

## Technology stack

- C# and .NET 8 (`net8.0-windows`)
- Windows Forms
- ADO.NET with `Microsoft.Data.SqlClient`
- Microsoft SQL Server and SQL Server Management Studio (SSMS)
- `DataTable`, `DataSet`, `SqlDataAdapter`, `BindingSource`, and `DataGridView`
- GDI+ for charts and custom controls

## Main application features

- User registration and password-based login
- Dashboard with calorie, macro, water, and weight summaries
- Meal logging, editing, deleting, searching, and filtering
- Weight and water tracking
- Profile and nutrition-goal management
- Analytics and reports based on saved database records
- Dynamic charts and report exports to PDF, Excel-compatible XLSX, HTML, CSV, and PNG

## Database module

The database setup script creates the `NutriTrackDB` database and the following relational tables:

| Table | Purpose |
|---|---|
| `Users` | User profile and password hash |
| `UserGoals` | Nutrition, water, and weight goals; one row per user |
| `MealTypes` | Lookup values such as Breakfast, Lunch, Snack, and Dinner |
| `Meals` | Meals and their nutrition values, linked to a user and meal type |
| `WeightRecords` | Dated weight measurements linked to a user |
| `WaterRecords` | Water-intake entries linked to a user |

The source demonstrates ADO.NET connection management, parameterized SQL commands, `SqlDataReader` retrieval, `ExecuteScalar`, `ExecuteNonQuery`, transactions, exception handling, disconnected `DataSet`/`DataTable` access through `SqlDataAdapter`, data binding, and refresh after database operations. Reports and statistics are queried from saved records and scoped to the signed-in user.

## Requirements

1. Windows 10 or Windows 11.
2. Visual Studio 2022 with the .NET 8 SDK and Windows Forms workload.
3. A local or accessible SQL Server instance.
4. SQL Server Management Studio (SSMS) is recommended for running and checking the setup scripts.

## Database setup

1. Open `NutriTrack/Database/Setup/01_DatabaseDesign.sql` in SSMS.
2. Connect to the SQL Server instance where you want to create the database and execute the script. It creates `NutriTrackDB` if it does not exist, creates missing tables/constraints/indexes, and inserts lookup/sample data without dropping existing tables or records.
3. Execute `NutriTrack/Database/Setup/02_VerifyDesign.sql` to inspect the database objects and initial data.
4. Open `NutriTrack/Database/DatabaseConnection.cs` and update the `Server` value in the connection string to your own SQL Server instance. The checked-in default is `marawan`; it will not necessarily exist on another computer. Keep the database name as `NutriTrackDB` unless you also change the SQL setup and application configuration.
5. Save the file. Do not commit a real SQL password or other private credentials.

The seeded `demo@example.invalid` account is sample data and has no login password. Create a normal account through the Register screen to test password-based login. Demo meals belong to the sample user and will not automatically appear in a newly registered user's account.

## Open and run the application

1. Open `NutriTrack/NutriTrack.sln` in Visual Studio 2022.
2. Allow NuGet Package Restore to complete.
3. Select **Build → Rebuild Solution** and resolve any local environment or SQL Server configuration issues.
4. Press **F5** to run the application.
5. Register a test account, then test meal, weight, water, profile, analytics, and report workflows.

## Suggested functional test checklist

- Database setup and connection succeed on the target SQL Server instance.
- Registration creates a user and default goals.
- Correct credentials log in; incorrect credentials are rejected.
- Meal insert, read, update, delete, search, and filtering use database records.
- Weight and water entries persist after navigating between screens and restarting the app.
- The DataGridView and bound controls refresh after database changes.
- Empty, invalid, and negative numeric input is rejected with a clear message.
- SQL errors are handled without crashing the application.
- A multi-step transaction commits on success and rolls back on failure.
- Reports, statistics, and charts reflect saved database records.
- PDF, XLSX, HTML, CSV, and PNG exports can be opened and checked.

## Development-only team access and privacy

The Debug-only **Team Access (DEV)** flow requires a separate local file named `TeamMembers.local.tsv`. That private roster is intentionally **not included** in this public repository. If the group uses this development convenience, obtain the roster privately from the project owner and place it beside `NutriTrack.csproj` on each development computer. Do not commit the roster, university IDs, passwords, database backups, or real personal data. Ordinary registration and password login do not require this private file. The Debug-only team access is not an administrator account and should not be used for public or production deployment.

## Repository layout

```text
NutriTrack-CS312-Group21/
├── README.md
└── NutriTrack/
    ├── NutriTrack.sln
    ├── NutriTrack.csproj
    ├── Database/
    │   ├── Setup/
    │   └── *.cs / *.sql
    ├── Forms/
    ├── Properties/
    ├── Resources/
    └── application C# source files
```

Before submission, each group member should pull the latest repository, build and test it on a Windows computer with SQL Server configured, and submit the same group repository URL individually as required by the course.
