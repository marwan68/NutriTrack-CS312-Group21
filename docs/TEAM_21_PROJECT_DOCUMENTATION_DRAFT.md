# [Official course name]

**CS312**

**TEAM 21**

---

> Documentation draft: the official course name and actual Windows application screenshots must be supplied before submission. No individual team names or student IDs are included.

# 1. Introduction

NutriTrack is a Windows desktop nutrition and wellness tracker that combines account management, meal records, water and weight tracking, goals, charts, reports, and communication between connected clients.

# 2. Problem definition

Managing food, water and weight records manually makes it harder to track progress, retrieve historical records, compare daily totals against goals and share a consistent nutrition summary. A single application can organize these workflows and preserve records in a relational database.

# 3. Proposed solution

NutriTrack combines a Windows Forms client, SQL Server persistence, graphical summaries, report exports, background processing and a separate TCP review server.

```mermaid
flowchart LR
    C[Windows Forms client] <-->|ADO.NET| D[(SQL Server)]
    C --> R[Reports and exports]
    C <-->|TCP / JSON| S[Review server]
    S <-->|TCP / JSON| B[Other connected clients]
```

## 3.1 GUI

The following table documents the application screens and their main actions. Actual screenshots should be captured with demonstration accounts and without team names or IDs before final publication.

| Screen | Description and actions |
|---|---|
| Login | Authenticate with an account identifier and password; password visibility and registration navigation. |
| Registration | Validate inputs and create the account with default nutrition goals. |
| Dashboard | Display daily calories, protein, water, weight, meals and goals; quick actions for logging and Nutrition Connect. |
| Log Meal | Enter food name, category, date/time, calories, macros, notes and optional photo. |
| Manage Meals | Search and filter stored meals; open edit and delete actions. |
| Edit Meal | Modify the selected user's meal record. |
| Log Water | Select a preset or custom water amount and save it. |
| Weight | Record dated measurements and review weight trend, BMI and goal progress. |
| Analytics | Review calorie, macro and weight visualizations. |
| Profile | Update personal information, goals and optional profile photo. |
| Reports | Load 7-, 30- or 90-day summaries and export PDF, XLSX, HTML, CSV or PNG; reload or cancel operations. |
| Nutrition Connect | Connect, load saved summaries, refresh recipients, send private messages and share reports. |
| Review Server | Start/stop the listener, inspect clients and summaries, send feedback and broadcast notices. |

## 3.2 Events

| Event | Examples |
|---|---|
| Click | Login, register, add or edit meals, save profile, export and connect. |
| Load | Retrieve the signed-in user's data on screen entry. |
| CellContentClick / CellDoubleClick | Handle actions on selected meal rows. |
| SelectedIndexChanged | React to relevant choices such as report periods and recipients. |
| FormClosing | Cancel and await active report or networking operations. |
| Networking callbacks | Update connected users, messages, logs and connection status on the UI thread. |

## 3.3 Visualization

| Visualization | Purpose |
|---|---|
| Calorie donut | Compare daily calories with the goal. |
| Macro bars | Compare protein, carbohydrate and fat intake with individual goals. |
| Weight line chart | Display dated weight measurements. |
| Calorie trend | Show daily calorie totals across the selected reporting period. |
| Progress bars | Show calorie and water goal achievement. |

Original chart resources (illustrative assets, not runtime screenshots):

![Calorie donut](../NutriTrack/Resources/chart_donut.png)

![Macro chart](../NutriTrack/Resources/chart_macros.png)

![Weight trend](../NutriTrack/Resources/chart_weight_large.png)

![Calorie trend](../NutriTrack/Resources/chart_calories_trend.png)

## 3.4 Database design

```mermaid
erDiagram
    USERS ||--o| USERGOALS : has
    USERS ||--o{ MEALS : records
    MEALTYPES ||--o{ MEALS : categorizes
    USERS ||--o{ WEIGHTRECORDS : records
    USERS ||--o{ WATERRECORDS : records
```

| Table | Purpose |
|---|---|
| Users | Account, password hash and profile. |
| UserGoals | Daily calorie, macro, water and weight targets. |
| MealTypes | Unique meal categories. |
| Meals | User-owned meal dates, times, nutrition values, notes and optional photos. |
| WeightRecords | Dated weight entries, unique by user and date. |
| WaterRecords | Water amount and timestamp. |

ADO.NET provides database connectivity and parameterized CRUD, search and filtering. Transactions group related writes. Primary keys, foreign keys, unique constraints and check constraints protect data integrity. SQL Server remains the permanent source of truth. The reviewed source uses LocalDB by default with a configurable connection-string override.

## 3.5 Networking

The separate TCP server accepts multiple clients and communicates through a shared networking library. Clients send saved nutrition summaries for review, receive acknowledgements and feedback, and exchange private messages or summaries through the server. The operator can broadcast notices. Messages use length-prefixed UTF-8 JSON. Connect/disconnect and shutdown are handled asynchronously.

Private sharing means targeted delivery, not encryption or authenticated network identity. Both participants must be connected. Review history and private communication are session-only.

## 3.6 Multithreading and asynchronous programming

Report loading uses asynchronous database I/O. Background report preparation and export use tasks, cancellation tokens and progress reporting to keep the Windows Forms interface responsive. The TCP server uses independent asynchronous client handlers, a synchronized client registry and a per-connection write gate. Network UI updates are marshalled safely to the UI thread.

# 4. Testing and validation

The final reviewed source's retained validation records report successful Debug and Release builds, 22 networking checks and 23 report/export checks (45 total). Interactive Windows Forms, live SQL Server CRUD and actual LAN demonstration still require manual verification.

# 5. Conclusion

NutriTrack integrates a graphical desktop application, persistent database, data visualization, report generation and multi-client communication. It provides a unified workflow for recording, reviewing and sharing nutrition information.

Source: the final reviewed NutriTrack solution, SQL schema, GUI design files, chart resources and repository validation records.
