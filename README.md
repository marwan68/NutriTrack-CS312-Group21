# NutriTrack — Nutrition & Wellness Tracker

**CS312 · Group 21 · C# Windows Forms · .NET 8 · Microsoft SQL Server**

NutriTrack is a Windows desktop application that helps users record meals, monitor calories and macronutrients, track daily water intake and body weight, set personal nutrition goals, and review their progress through interactive charts and reports.

This repository contains the Visual Studio solution, application source code, Windows Forms Designer files, resources, SQL Server database scripts, and setup documentation.

---

## Table of contents

- [Project overview](#project-overview)
- [Features](#features)
- [Application screens](#application-screens)
- [Technology stack](#technology-stack)
- [Application architecture](#application-architecture)
- [Database design](#database-design)
- [Getting started](#getting-started)
- [Running the application](#running-the-application)
- [Reports and export formats](#reports-and-export-formats)
- [CS312 concepts demonstrated](#cs312-concepts-demonstrated)
- [Project structure](#project-structure)
- [Testing checklist](#testing-checklist)
- [Troubleshooting](#troubleshooting)
- [Security, privacy, and project notes](#security-privacy-and-project-notes)
- [Additional documentation](#additional-documentation)

---

## Project overview

NutriTrack brings everyday nutrition and wellness records together in one desktop application. Users can create an account, record meals and water intake, maintain a weight history, and set individual daily targets. The Dashboard, Analytics, and Reports screens present information calculated from the signed-in user's saved records.

The application uses **SQL Server as its persistent data store**. The `TrackingData` class keeps an in-memory cache for the active session so that forms and visualizations can share the current user's data without treating the cache as the permanent database.

### Main goals

- Make meal and nutrition tracking straightforward.
- Keep meal, water, weight, profile, and goal records associated with the correct user.
- Present progress through clear summaries and custom charts.
- Demonstrate Windows Forms event handling, GDI+ drawing, and database programming concepts required for CS312.

## Features

### Account and profile management

- User registration and password-based login.
- Login using the account email or supported user identifier.
- Passwords are stored as PBKDF2 hashes rather than plain text.
- Profile information and personal nutrition targets can be updated.
- Each user's application data is scoped to the authenticated account.

### Meal and nutrition tracking

- Record a meal with its name, category, date, optional time, calories, protein, carbohydrates, fat, notes, and optional photo.
- View saved meals in the Manage Meals screen.
- Create, read, update, and delete meal records (CRUD).
- Search meals by name and filter them by meal category.
- Review calorie and macronutrient totals against individual daily goals.
- Refresh displayed records after database operations.

### Water and weight tracking

- Record water intake in millilitres using the Log Water screen.
- Review daily water intake against the user's water goal.
- Add weight records for a selected date.
- Keep a dated weight history and display weight progress.
- Calculate BMI using the current recorded weight and profile height.

### Dashboard, analytics, and visualization

- Dashboard summaries for calories, macronutrients, water, and weight.
- Calorie-goal progress indicator.
- Dynamic weight line chart.
- Calorie-consumption donut chart.
- Individual protein, carbohydrate, and fat goal bars.
- Charts and summaries are recalculated from the current user's loaded records.

### Reports and exports

- Review calorie trends and statistics for selectable **7-, 30-, and 90-day** periods.
- View meal totals, logged days, average calories on logged days, goal-day counts, meal-category distribution, weight information, and water summaries where records are available.
- Export reports as PDF, XLSX, HTML, CSV, or PNG.

---

## Application screens

| Screen | Purpose |
|---|---|
| Login | Authenticate an existing user. |
| Register | Create an account and its default nutrition-goal record. |
| Dashboard | Show daily nutrition, water, and weight summaries. |
| Log Meal | Enter a meal and its nutrition information. |
| Manage Meals | Search, filter, view, edit, and delete saved meals. |
| Log Water | Record water intake in millilitres. |
| Weight | Add and review dated weight measurements and BMI. |
| Analytics | Explore calorie, macro, and weight visualizations. |
| Reports | Review period-based statistics and export reports. |
| Profile | Update personal information and nutrition goals. |

---

## Technology stack

| Area | Technology |
|---|---|
| Language | C# |
| Framework | .NET 8 (`net8.0-windows`) |
| Desktop UI | Windows Forms |
| Graphics | GDI+ (`System.Drawing`) |
| Database | Microsoft SQL Server |
| Data access | ADO.NET |
| SQL client | `Microsoft.Data.SqlClient` 6.1.4 |
| Connected data | `SqlConnection`, `SqlCommand`, `SqlDataReader` |
| Disconnected data | `SqlDataAdapter`, `DataSet`, `DataTable` |
| UI data binding | `BindingSource`, `DataGridView` |
| Development environment | Visual Studio 2022 |
| Database management | SQL Server Management Studio (SSMS) |

---

## Application architecture

The application separates the Windows Forms interface, database operations, shared session data, and report/visualization logic.

```mermaid
flowchart TD
    U[User] --> UI[Windows Forms screens]
    UI --> R[NutriTrackRepository]
    R --> A[ADO.NET / Microsoft.Data.SqlClient]
    A --> DB[(SQL Server - NutriTrackDB)]
    R --> TD[TrackingData - session cache]
    TD --> UI
    R --> RD[Report data]
    RD --> RE[ReportExport]
    RE --> OUT[PDF · XLSX · HTML · CSV · PNG]
    TD --> CH[DynamicChart and custom controls]
    CH --> UI
```

### Important classes

| Class / file | Responsibility |
|---|---|
| `Program.cs` | Initializes and starts the Windows Forms application. |
| `Navigator.cs` | Handles navigation between application forms. |
| `Database/DatabaseConnection.cs` | Creates SQL Server connections. |
| `Database/NutriTrackRepository.cs` | Centralizes authentication and database read/write operations. |
| `Database/PasswordHashing.cs` | Verifies stored PBKDF2 password hashes. |
| `Database/InputValidation.cs` | Provides reusable input validation. |
| `Database/DatabaseErrors.cs` | Converts SQL and unexpected exceptions into user-facing messages and supports safe rollback handling. |
| `TrackingData.cs` | Holds the active user's in-memory session data and calculated totals. |
| `DynamicChart.cs` | Draws configurable charts using GDI+. |
| `RoundedProgressBar.cs` | Draws a custom rounded progress indicator. |
| `StrictNumericUpDown.cs` | Preserves invalid typed numeric text so validation can reject it instead of silently accepting a clamped value. |
| `ReportTrend.cs` | Reads and prepares daily calorie trend points for reporting. |
| `ReportExport.cs` | Builds and saves reports in the supported export formats. |
| `UiHelper.cs` | Provides shared user-interface helpers. |

### Database workflow

1. A form collects user input or requests records.
2. The form calls the relevant method in `NutriTrackRepository`.
3. The repository uses parameterized ADO.NET commands to communicate with SQL Server.
4. Retrieved records are loaded into the required models, `DataTable`/`DataSet` results, or `TrackingData`.
5. The form refreshes its controls and visualizations using the returned or refreshed data.

**Important:** `TrackingData` is a session cache, not a replacement for SQL Server. Saved database records are the persistent source of truth.

---

## Database design

The setup script creates a database named **`NutriTrackDB`** with six relational tables.

| Table | Primary key | Purpose |
|---|---|---|
| `Users` | `UserID` | Account, profile, and password-hash information. |
| `UserGoals` | `UserID` | One user's calorie, macro, water, and target-weight goals. |
| `MealTypes` | `MealTypeID` | Meal categories such as Breakfast, Lunch, Snack, and Dinner. |
| `Meals` | `MealID` | Meal details and nutrition values, linked to a user and meal category. |
| `WeightRecords` | `WeightID` | Dated weight measurements for a user. |
| `WaterRecords` | `WaterID` | Water-intake entries for a user. |

### Relationships

- **Users → UserGoals:** one-to-one. `UserGoals.UserID` is both its primary key and a foreign key to `Users.UserID`.
- **Users → Meals:** one-to-many. A user can have multiple meal records.
- **MealTypes → Meals:** one-to-many. A meal category can be assigned to multiple meals.
- **Users → WeightRecords:** one-to-many. A user can have multiple dated weight records. A unique constraint prevents more than one weight record for the same user and date.
- **Users → WaterRecords:** one-to-many. A user can have multiple water-intake entries.

### Entity relationship diagram

```mermaid
erDiagram
    USERS ||--|| USER_GOALS : has
    USERS ||--o{ MEALS : records
    MEAL_TYPES ||--o{ MEALS : categorizes
    USERS ||--o{ WEIGHT_RECORDS : tracks
    USERS ||--o{ WATER_RECORDS : logs

    USERS {
        int UserID PK
        nvarchar FullName
        nvarchar Email UK
        nvarchar PasswordHash
        decimal HeightCm
    }
    USER_GOALS {
        int UserID PK, FK
        int CalorieGoal
        decimal ProteinGoalG
        decimal CarbsGoalG
        decimal FatGoalG
        int WaterGoalMl
        decimal TargetWeightKg
    }
    MEAL_TYPES {
        int MealTypeID PK
        nvarchar TypeName UK
    }
    MEALS {
        int MealID PK
        int UserID FK
        int MealTypeID FK
        nvarchar FoodName
        date MealDate
        decimal Calories
        decimal ProteinG
        decimal CarbsG
        decimal FatG
    }
    WEIGHT_RECORDS {
        int WeightID PK
        int UserID FK
        date RecordDate
        decimal WeightKg
    }
    WATER_RECORDS {
        int WaterID PK
        int UserID FK
        int AmountMl
        datetime LoggedAt
    }
```

The database script also defines foreign keys, unique constraints, check constraints, defaults, and indexes for selected user/date queries.

---

## Getting started

### 1. Prerequisites

Install or prepare the following on a Windows computer:

- Windows 10 or Windows 11.
- Visual Studio 2022.
- The **.NET desktop development** workload in Visual Studio Installer.
- The .NET 8 SDK.
- A running Microsoft SQL Server instance that you can access.
- SQL Server Management Studio (SSMS), recommended for creating and inspecting the database.

### 2. Create the database

1. Open SQL Server Management Studio.
2. Connect to the SQL Server instance you intend to use with NutriTrack.
3. Open this script from the repository:

   `NutriTrack/Database/Setup/01_DatabaseDesign.sql`

4. Execute the script.
5. Open and execute:

   `NutriTrack/Database/Setup/02_VerifyDesign.sql`

6. Confirm that the six tables and their relationships have been created.

The setup script creates `NutriTrackDB` if it does not exist, creates the tables and indexes defined by the script, and inserts missing meal categories and optional sample data. It is designed not to drop existing tables or delete existing user records. Review the target SQL Server instance before running it, especially if the database already contains important data.

### 3. Configure the SQL Server connection

Open:

`NutriTrack/Database/DatabaseConnection.cs`

The checked-in connection string currently uses a machine-specific server name:

```csharp
@"Server=marawan;
  Database=NutriTrackDB;
  Integrated Security=True;
  TrustServerCertificate=True;"
```

Replace `marawan` with the SQL Server instance name available on your computer. For example, a local SQL Server Express installation may use an instance name such as `localhost\SQLEXPRESS`, depending on how it was installed.

Keep the database name as `NutriTrackDB` unless you also update the database setup and application configuration. This project configuration uses **Windows Integrated Security**. Make sure the Windows account running the application has permission to access the database.

Do not commit passwords, private connection details, or other credentials to the repository.

### 4. Open the Visual Studio solution

Open:

`NutriTrack/NutriTrack.sln`

In Visual Studio:

1. Allow NuGet Package Restore to complete.
2. Select **Build → Rebuild Solution**.
3. Confirm that the project builds successfully on your machine.
4. Press **F5** to start the application.

### 5. Create a test account

Use the Register screen to create a normal account, then sign in using the registered credentials.

The database setup script may insert a sample account with the email `demo@example.invalid` and sample meal, weight, and water records. This sample account has **no login password**; it is for inspecting seeded database data, not for normal password-based sign-in. Records belonging to the sample user do not automatically appear in a newly registered account.

---

## Running the application

After the database is created and the connection string is configured:

1. Start NutriTrack from Visual Studio.
2. Register a test user.
3. Log in.
4. Add a meal from **Log Meal**.
5. Open **Manage Meals** to search, filter, edit, or delete saved meals.
6. Add water from **Log Water**.
7. Add a dated weight record from **Weight**.
8. Update profile information and nutrition goals from **Profile**.
9. Review the results in **Dashboard** and **Analytics**.
10. Open **Reports**, select a reporting period, and test the export options.

---

## Reports and export formats

Reports are generated from the signed-in user's saved records. The report screen supports 7-, 30-, and 90-day periods.

| Format | Contents |
|---|---|
| PDF | A paginated report containing a chart and summary/detail sections. Pages are rendered as images, so PDF text is not searchable or selectable. |
| XLSX | An Excel-compatible workbook with six named worksheets, formatted headers, numeric cells, and filters on detail sheets. |
| HTML | A standalone, styled report that can be opened in a browser and printed. |
| CSV | A UTF-8 meal-detail table suitable for spreadsheet or data-analysis workflows. |
| PNG | The calorie-trend chart image. |

Report calculations use recorded data. For example, averages are based on logged meal days; missing days are not automatically treated as zero-calorie days. Weight change is shown only when enough weight records are available.

**Privacy note:** Exported reports can contain a user's name and personal nutrition or wellness information. Store and share exported files carefully.

For more details, see [REPORT_EXPORT_GUIDE.md](NutriTrack/REPORT_EXPORT_GUIDE.md).

---

## CS312 concepts demonstrated

The project brings together the following course concepts:

| Topic | Where it appears |
|---|---|
| Windows Forms controls | Text boxes, buttons, combo boxes, date/time pickers, numeric controls, labels, and `DataGridView`. |
| Event handling | Login, registration, saving, searching, filtering, editing, deleting, navigation, and period selection. |
| GDI+ | Custom charts and controls drawn through graphics operations. |
| Custom controls | `DynamicChart`, `RoundedProgressBar`, and `StrictNumericUpDown`. |
| ADO.NET connection management | `SqlConnection`, `SqlCommand`, and controlled resource disposal. |
| Reading data | `SqlDataReader`, `ExecuteReader()`, and `ExecuteScalar()`. |
| Writing data | Parameterized `INSERT`, `UPDATE`, and `DELETE` commands using `ExecuteNonQuery()`. |
| Parameterized SQL | Typed SQL parameters instead of concatenating user input into SQL statements. |
| Disconnected data | `SqlDataAdapter`, `DataSet`, and `DataTable`. |
| Data binding | `BindingSource` and `DataGridView` in Manage Meals. |
| Transactions | Multi-step operations that commit on success and roll back on failure. |
| Validation and exception handling | Reusable input validation and SQL exception handling. |
| Refresh after database operations | Reloading saved records so the interface reflects database changes. |
| Reporting | Period-based statistics, charts, and multiple export formats. |

---

## Project structure

```text
NutriTrack-CS312-Group21/
├── README.md
└── NutriTrack/
    ├── NutriTrack.sln
    ├── NutriTrack.csproj
    ├── Program.cs
    ├── Navigator.cs
    ├── TrackingData.cs
    ├── DynamicChart.cs
    ├── RoundedProgressBar.cs
    ├── StrictNumericUpDown.cs
    ├── RoundedInputHost.cs
    ├── UiHelper.cs
    ├── ReportTrend.cs
    ├── ReportExport.cs
    ├── Database/
    │   ├── DatabaseConnection.cs
    │   ├── NutriTrackRepository.cs
    │   ├── PasswordHashing.cs
    │   ├── InputValidation.cs
    │   ├── DatabaseErrors.cs
    │   ├── DevelopmentTeamAccess.cs
    │   └── Setup/
    │       ├── 01_DatabaseDesign.sql
    │       ├── 02_VerifyDesign.sql
    │       └── README.txt
    ├── Forms/
    │   ├── LoginForm
    │   ├── RegisterForm
    │   ├── DashboardForm
    │   ├── LogMealForm
    │   ├── ManageMealsForm
    │   ├── MealEditDialog
    │   ├── WaterLogForm
    │   ├── WeightForm
    │   ├── AnalyticsForm
    │   ├── ReportsForm
    │   └── ProfileForm
    ├── Properties/
    │   ├── Resources.resx
    │   └── Resources.Designer.cs
    └── Resources/
        └── Application images and icons
```

Each Windows Form has its associated Designer file where applicable. The repository also includes SQL demonstration and verification scripts, validation notes, and additional implementation guides.

---

## Testing checklist

Use a test account and test data. Confirm each item on the Windows machine and SQL Server instance used for the project.

### Database and authentication

- [ ] `NutriTrackDB` is created successfully.
- [ ] All six tables and their relationships are present.
- [ ] The application can connect to SQL Server.
- [ ] Registration creates a user and default goals.
- [ ] Correct credentials allow login.
- [ ] Incorrect credentials are rejected.

### Meals

- [ ] A meal can be created and appears in Manage Meals.
- [ ] Search works using the Search button and Enter key.
- [ ] Category filtering returns the expected meals.
- [ ] A meal can be edited and the saved values remain correct.
- [ ] A meal can be deleted.
- [ ] A user's meal operations do not modify another user's records.

### Water, weight, and profile

- [ ] Water entries can be saved and remain after navigating away.
- [ ] Weight entries can be saved for a selected date.
- [ ] Weight history and BMI display correctly when sufficient data exists.
- [ ] Profile information and nutrition goals can be updated.
- [ ] Invalid numeric values are rejected before database writes.

### Dashboard, analytics, and reports

- [ ] Dashboard totals reflect saved records.
- [ ] Charts update after data is reloaded.
- [ ] Analytics displays calorie, macro, and weight information.
- [ ] Report periods (7, 30, and 90 days) return the expected date range.
- [ ] PDF, XLSX, HTML, CSV, and PNG exports open and contain the expected data.

### Persistence

- [ ] Saved meals, water, weight, and profile data remain after closing and reopening the application.
- [ ] Signing in again to the same account loads that account's saved records.

---

## Troubleshooting

| Problem | What to check |
|---|---|
| SQL Server cannot be reached | Confirm the SQL Server service is running and the `Server` value in `DatabaseConnection.cs` matches your installed instance. |
| Database not found | Run `01_DatabaseDesign.sql` on the intended SQL Server instance and confirm the database is named `NutriTrackDB`. |
| Login or registration fails with a SQL error | Confirm the connection works, the database schema exists, and the Windows account has the required permissions. |
| NuGet restore or build fails | Confirm that the .NET 8 SDK and Visual Studio .NET desktop development workload are installed. |
| No sample meals appear for a new account | Sample records belong to `demo@example.invalid`; create and log into your own account to add your own records. |
| Team Access (DEV) is unavailable | It is a Debug-only development feature and requires the private local roster described in the team-access guide. Normal registration and login do not require it. |
| A change saves but the screen does not refresh | Reopen the screen or use its refresh/search action, then check the database if the issue continues. |

---

## Security, privacy, and project notes

- Passwords are hashed using **PBKDF2 with SHA-256**; plain-text passwords are not stored.
- Database commands use parameters for user-supplied values.
- Database operations are scoped to the signed-in user where applicable.
- Transactions are used for multi-step operations that must succeed or fail together.
- Input validation is performed in the application and supported by database constraints.
- Do not commit real passwords, private credentials, university IDs, database backups, or personal user data.
- The private `TeamMembers.local.tsv` roster is intentionally excluded from Git. Never add it to a public commit.
- The Team Access (DEV) flow is intended only for local Debug development, not public or production deployment.
- The Forgot Password screen currently displays an informational placeholder; an email-based password-reset workflow is not implemented.
- This is a Windows Forms application and must be built and run on a supported Windows environment.

---

## Additional documentation

- [Database connectivity and ADO.NET guide](NutriTrack/DATABASE_CONNECTIVITY_README.md)
- [Database setup instructions](NutriTrack/Database/Setup/README.txt)
- [Report and export guide](NutriTrack/REPORT_EXPORT_GUIDE.md)
- [Team development login guide](NutriTrack/TEAM_DEVELOPMENT_LOGIN.md)
- [Strict numeric validation and manual test cases](NutriTrack/STRICT_NUMERIC_VALIDATION_TESTS.md)

---

**Course:** CS312  
**Group:** 21  
**Project:** NutriTrack — Windows Forms & GDI+ with SQL Server database integration

Before submission, pull the latest version of the group repository, rebuild the solution, and complete the relevant database and application tests on the target Windows computer.
