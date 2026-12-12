<div align="center">

<img src="NutriTrack/Resources/logo.png" alt="NutriTrack logo" width="96" />

# NutriTrack

### Track nutrition. Understand progress. Share insights.

A C# Windows desktop nutrition tracker with SQL Server persistence, background report processing, and a multi-client TCP communication system.

[![Build and integration tests](https://github.com/marwan68/NutriTrack-CS312-Group21/actions/workflows/build.yml/badge.svg?branch=main)](https://github.com/marwan68/NutriTrack-CS312-Group21/actions/workflows/build.yml)
![C#](https://img.shields.io/badge/C%23-.NET%208-512BD4)
![Windows Forms](https://img.shields.io/badge/UI-Windows%20Forms-0078D4)
![SQL Server](https://img.shields.io/badge/Database-SQL%20Server-CC2927)
![TCP](https://img.shields.io/badge/Networking-TCP%20%2F%20JSON-16803C)

**Modern Development Tools · CS312 · Team 21**

[Problem & requirements](#a-problem-definition--requirements) · [Technical documentation](#b-technical-documentation) · [Getting started](#getting-started) · [Testing](#testing-and-validation) · [Final submission](#final-submission)

</div>

---

## A. Problem Definition & Requirements

### Project Name

**NutriTrack** — integrated desktop nutrition tracking and communication system.

### Project Description

NutriTrack helps users record meals, water intake and weight, set nutrition goals, and review progress through dashboards, charts and reports. The CS312 project extends the original Windows Forms application with background processing and a real TCP client/server system.

The networking module supports two distinct workflows:

1. **Report review:** a client sends a saved nutrition summary to the review server, receives an acknowledgement, and can receive feedback from the reviewer or a server-wide notice.
2. **Targeted client-to-client sharing:** one connected client can send a text message or saved nutrition summary to another connected client through the server. The server forwards the message to the selected connection only.

The application uses saved database records for report summaries. It does not fabricate nutrition records or update the database when data is shared over TCP.

### Problem Definition

Keeping separate notes about meals, calories, water and weight makes it difficult to maintain consistent records, compare daily intake with nutrition goals, or review progress over time. Manually preparing summaries also takes effort, and sharing the results with a reviewer or another user requires a separate communication channel. Large report-generation operations can make a desktop interface unresponsive if performed directly on the UI thread.

NutriTrack addresses these problems in a single database-driven Windows Forms solution, combining persistent records, interactive visualizations, report exports, responsive background operations and real TCP communication.

### Project Objectives

- Provide an easy-to-use interface for daily meal, water and weight tracking.
- Store account-specific records and nutrition goals reliably in SQL Server.
- Support validated CRUD, search, filtering and data binding.
- Turn saved records into understandable dashboards, charts and date-range reports.
- Export reports in five formats while supporting progress and cancellation.
- Enable real-time communication between multiple clients and a review server.
- Maintain responsive interfaces, safe concurrent operations and appropriate error handling.
- Integrate GUI, database, reporting and networking in one buildable Visual Studio solution.

### Target Users & Main Actors

| Actor | Role |
|---|---|
| Nutrition user | Registers, signs in, manages personal nutrition records and goals, views analytics and exports reports. |
| Review server operator | Starts/stops the TCP server, reviews received nutrition summaries, sends targeted feedback and broadcasts notices. |
| Connected client / recipient | A signed-in application user participating in a TCP session, sending or receiving targeted messages and nutrition summaries. |
| SQL Server | Supporting system that stores user records, lookup data and goals; not a human actor. |

The application is a nutrition record-keeping and reporting tool, not a medical diagnosis or treatment system. A TCP alias identifies a session and is not authenticated against the database account.

### Main Functional Requirements

| ID | Requirement |
|---|---|
| FR01 | Register a new account and authenticate with a password; manage profile and goals. |
| FR02 | Show daily nutrition, water and weight progress on the dashboard. |
| FR03 | Create, read, update and delete meals, with optional meal photos and notes. |
| FR04 | Search and filter saved meals and display results in a bound, sortable grid. |
| FR05 | Log water intake and dated weight measurements; update an existing weight entry for the same date. |
| FR06 | Visualize calories, macronutrients and weight trends against saved goals. |
| FR07 | Generate reports for 7, 30 or 90 days from saved records. |
| FR08 | Export reports as PDF, XLSX, HTML, CSV or PNG chart images. |
| FR09 | Show report progress, allow cancellation and keep the UI responsive during background work. |
| FR10 | Connect to a configurable TCP server and support multiple concurrent clients. |
| FR11 | Send nutrition summaries for review and receive acknowledgements, feedback and broadcasts. |
| FR12 | Discover connected users and relay targeted text or nutrition summaries to a selected peer. |
| FR13 | Validate input, handle errors and support safe disconnect, shutdown and reconnection. |

## B. Technical Documentation

### Main Project Modules & Features

| Area | Features |
|---|---|
| Accounts | Registration, password login, profile management and personal goals |
| Dashboard | Daily calorie and macronutrient totals, goal progress and summaries |
| Meal management | Add, view, edit, delete, search and filter meals; optional meal photos |
| Water tracking | Log water intake and review saved totals |
| Weight tracking | Record dated weight measurements and review trends |
| Analytics | Charts for calories, macros, weight and progress |
| Reports | PDF, XLSX, CSV, HTML and PNG export |
| Background work | Asynchronous database reads, worker-based report generation, progress and cancellation |
| Review networking | Persistent TCP connection, report submission, acknowledgements, reviewer feedback and broadcasts |
| Client-to-client sharing | Connected-user list, targeted text messages and targeted nutrition summaries |
| Server operations | Multiple clients, independent sessions, connection status, logs and graceful shutdown |

### GUI, controls and event handling

| Screen / component | Controls, events and behavior |
|---|---|
| Login and registration | Text boxes, password visibility, checkboxes and button-click validation; navigation between account screens. |
| Dashboard | Navigation buttons, summary cards, custom progress bars and charts; refreshes the signed-in user's totals. |
| Log Meal | ComboBox, DateTimePicker, numeric inputs, optional image selection and Add/Clear actions. |
| Manage Meals and Edit Meal | Search and category controls, bound DataGridView, cell click/double-click events, edit dialog and delete confirmation. |
| Water and Weight | Preset water buttons, numeric inputs, date selection, save actions and refreshed progress. |
| Profile | Editable account fields, goal selections, photo selection and Save Changes. |
| Analytics | Tab selection switches calorie, weight and macro visualizations. |
| Reports | Period selection, reload, export and cancel events; background progress and safe form closing. |
| Nutrition Connect | Connect/disconnect, load summary, refresh users, send report/message and cancellation events. |
| Review server | Start/stop, connected-client grid selection, targeted feedback, broadcasts and activity log. |

### OOP and code organization

The Windows Forms classes encapsulate screen behavior, with designer files separating generated layouts from application logic. Custom controls such as `DynamicChart`, `RoundedProgressBar` and `StrictNumericUpDown` extend Windows Forms controls. `NutriTrackRepository` centralizes database access, `TrackingData` maintains the current session, and `InputValidation` and `DatabaseErrors` centralize reusable validation and error descriptions. `ReportExport` handles file generation. The shared networking library separates message models, framing, client/server behavior and peer lifecycle from either GUI.

### GDI+ and data visualization

The dashboard and Analytics screens show goal progress bars, a calorie doughnut chart, macronutrient comparisons and dated weight trends. Reports show a daily calorie trend and goal reference for the selected period. Values are derived from saved records; daily calorie averages use logged meal days, and the report trend does not treat missing days as zero intake. PNG export produces the calorie trend chart; PDF, XLSX and HTML provide fuller report views, while CSV exports meal details.

### Database design and ADO.NET

```mermaid
erDiagram
    USERS ||--o| USER_GOALS : has
    USERS ||--o{ MEALS : logs
    MEAL_TYPES ||--o{ MEALS : classifies
    USERS ||--o{ WEIGHT_RECORDS : records
    USERS ||--o{ WATER_RECORDS : logs
```

| SQL table | Main keys and purpose |
|---|---|
| Users | UserID (PK), unique Email, PasswordHash and profile fields. |
| UserGoals | UserID (PK/FK), calorie, macro, water and target-weight goals. |
| MealTypes | MealTypeID (PK), unique TypeName. |
| Meals | MealID (PK), UserID and MealTypeID (FKs), date/time, food, nutrients, notes and photo. |
| WeightRecords | WeightID (PK), UserID (FK), date and weight; unique user/date pair. |
| WaterRecords | WaterID (PK), UserID (FK), amount and timestamp. |

`DatabaseConnection` creates a `SqlConnection`; the repository uses parameterized `SqlCommand` operations, readers and disconnected `DataSet`/`DataTable` results. Manage Meals binds a DataTable through a `BindingSource` to a `DataGridView`, with sorting and SQL-backed search/filtering. Meal insert, read, update and delete are scoped to the signed-in account. Registration and profile/goal changes use transactions; asynchronous report reads use a serializable transaction for a consistent report snapshot. SQL primary/foreign keys, uniqueness and check constraints complement form-level validation.

## Technologies Used

| Layer | Technology |
|---|---|
| Language/runtime | C#, .NET 8 |
| Desktop interface | Windows Forms, GDI+ |
| Database | SQL Server, ADO.NET, `Microsoft.Data.SqlClient` 6.1.4 |
| Async/concurrency | `Task`, `async`/`await`, `Task.Run`, `CancellationToken`, `IProgress`, `SemaphoreSlim` |
| Networking | `TcpClient`, `TcpListener`, `NetworkStream`, UTF-8 JSON, length-prefixed framing |
| Automated checks | Package-free TCP integration executable and report-export test executable |
| CI | GitHub Actions on `windows-latest` |

## Architecture

```mermaid
flowchart LR
    DB[(SQL Server)] <-->|ADO.NET| C[WinForms Client]
    C --> R[Background Report Work]
    C <-->|TCP / JSON| S[WinForms Review Server]
    C2[Second Client] <-->|TCP / JSON| S
    C3[Other Client] <-->|TCP / JSON| S
    S --> H[Review Session History]
```

- The **client** owns user interaction and reads the signed-in user's saved records from SQL Server.
- The **shared networking library** owns message models, framing, client sessions, server sessions and TCP lifecycle.
- The **server** accepts multiple clients and relays review messages, feedback, notices and targeted client-to-client messages.
- The **test projects** exercise the same production networking and report-export source code used by the applications.

### Solution structure

```text
NutriTrack-CS312-Group21/
├── NutriTrack.sln
├── NutriTrack/                       # Main Windows Forms application
│   ├── Database/                     # ADO.NET repository, validation and SQL scripts
│   ├── Forms/                        # Login, dashboard, meals, reports, Nutrition Connect...
│   ├── Properties/                   # Strongly typed resources
│   ├── Resources/                    # Images and application icon
├── NutriTrack.Server/                # Windows Forms TCP review server
├── NutriTrack.Networking/             # Shared TCP protocol and implementation
├── NutriTrack.Networking.Tests/       # Real loopback TCP integration checks
├── NutriTrack.Report.Tests/           # Report export and graphics checks
├── docs/                              # Setup, architecture, demos and audit evidence
├── .github/workflows/build.yml        # Windows Debug/Release CI
├── Start-Demo.ps1
├── Create-SubmissionFile.ps1
└── docs/TEAM_21_NutriTrack_Documentation.pdf
```

## Getting started

### Prerequisites

- Windows 10 or Windows 11.
- Visual Studio 2022 with the **.NET desktop development** workload and .NET 8 support, or the .NET 8 SDK.
- SQL Server Express LocalDB, SQL Server Express, or another accessible SQL Server instance.
- SQL Server Management Studio (SSMS) or another SQL Server client.

### 1. Clone the repository

```powershell
git clone https://github.com/marwan68/NutriTrack-CS312-Group21.git
cd NutriTrack-CS312-Group21
```

### 2. Database Setup Instructions

In SSMS, select Database Engine and connect using Windows Authentication to the instance the application will use (for the default configuration, enter `(localdb)\MSSQLLocalDB`). Execute these scripts in order:

1. [01_DatabaseDesign.sql](NutriTrack/Database/Setup/01_DatabaseDesign.sql) — creates the database, schema and seed records.
2. [02_VerifyDesign.sql](NutriTrack/Database/Setup/02_VerifyDesign.sql) — checks the resulting schema.

The Windows account needs permission to create the database and read/write its tables. LocalDB must be installed; use another accessible SQL Server instance and configure the connection string below if LocalDB is unavailable.

The database is named **NutriTrackDB** and contains six tables:

- `Users`
- `UserGoals`
- `MealTypes`
- `Meals`
- `WeightRecords`
- `WaterRecords`

The setup script creates missing objects and lookup/sample rows; it does not drop existing tables or delete existing user records. Back up an existing database before running setup against important data.

### 3. Configure SQL Server

The default connection in `NutriTrack/Database/DatabaseConnection.cs` is:

```text
Server=(localdb)\MSSQLLocalDB;Database=NutriTrackDB;Integrated Security=True;TrustServerCertificate=True;Connect Timeout=10;
```

For SQL Server Express, for example, set the environment variable before launching the application:

```powershell
$env:NUTRITRACK_CONNECTION_STRING = 'Server=.\SQLEXPRESS;Database=NutriTrackDB;Integrated Security=True;TrustServerCertificate=True;Connect Timeout=10;'
```

Replace the server/instance name with the one installed on your computer. For Visual Studio, use a persistent Windows environment variable or start Visual Studio from the configured PowerShell session. Restart Visual Studio after changing persistent environment variables. Do not commit passwords or machine-specific connection strings.

Register a new test account for normal login. The seeded `demo@example.invalid` sample account has no usable password. The TCP review server does not need a SQL Server connection.

### 4. Build & Run Instructions

**Visual Studio:**

1. Open the root `NutriTrack.sln` (all five projects).
2. Restore NuGet packages if Visual Studio has not already done so.
3. Select the Release configuration and choose **Build → Build Solution** (`Ctrl+Shift+B`).
4. Set `NutriTrack.Server` as the startup project and start it without debugging (`Ctrl+F5`). Start the listener as described below.
5. Set `NutriTrack` as the startup project and start it without debugging. Register an ordinary test account and sign in. The client can track nutrition without a TCP connection.
6. To demonstrate multiple clients, run a second client instance using the terminal command below or the demo launcher.

Alternatively, build from PowerShell in the repository root:

```powershell
dotnet restore NutriTrack.sln
dotnet build NutriTrack.sln --configuration Release --no-restore
```

### 5. Server Startup Instructions

From a PowerShell terminal in the repository root:

```powershell
dotnet run --project NutriTrack.Server/NutriTrack.Server.csproj --configuration Release
```

In the review-server window, enter listen address `127.0.0.1` and port `5050`, then click **Start server**. Confirm the status says it is listening. The server does not require SQL Server.

### 6. Client Connection Instructions

In a separate terminal:

```powershell
dotnet run --project NutriTrack/NutriTrack.csproj --configuration Release
```

1. Register/sign in using the configured SQL database.
2. Open **Dashboard → Nutrition Connect**.
3. Enter host `127.0.0.1`, port `5050` and a neutral demonstration display name.
4. Click **Connect** and confirm the connected status and server welcome message.
5. Launch a second client, sign in with another test account and connect with another alias. Use **Refresh users** to discover the other connection.
6. When finished, disconnect the clients and click **Stop server**.

### 7. Required IP Address & Port Configuration

| Scenario | Server listen address | Client host | Port |
|---|---|---|---|
| Same computer (recommended) | `127.0.0.1` | `127.0.0.1` | `5050` |
| Trusted private LAN | Server's actual LAN IPv4 address | Same actual server LAN IPv4 address | `5050` |

For a LAN test, find the server IPv4 address using `ipconfig`, confirm both computers can reach it, and allow the selected TCP port through Windows Firewall for the private network only. Do not use `127.0.0.1` on another computer to reach the server. If the port is occupied, choose a free port and use the same number on both ends. SQL Server configuration is separate from the TCP review connection.

To launch one server and two client windows automatically:

```powershell
.\Start-Demo.ps1 -ClientCount 2
```

The script builds and launches the applications. It does not initialize the SQL database or automatically click Start server.

## Network Application Features

### Report review

1. Connect the client to the review server.
2. Select **Last 7 days**, **Last 30 days**, or **Last 90 days**.
3. Click **Load saved summary** and review the totals from the signed-in user's SQL records.
4. Click **Send summary for review**.
5. The server receives the report and returns **Summary accepted**.
6. The reviewer can select the sender and return individual feedback, or broadcast a notice to all connected clients.

### Targeted client-to-client sharing

1. Connect at least two client instances to the same server.
2. In Nutrition Connect, click **Refresh users**.
3. Select a connected recipient under **Send to user**.
4. Type a message and click **Send message**, or load a saved summary and click **Send summary to user**.
5. The recipient sees the incoming data in its message history. The sender receives a forwarding confirmation.
6. Repeat in the opposite direction.

This is **server-relayed targeted delivery**, not a direct peer-to-peer connection. A private summary is not submitted to the review desk. Both participants must be online; there is no offline queue, durable chat history or read receipt.

See [Client-to-client sharing](docs/CLIENT_TO_CLIENT.md) for the complete demonstration and negative-case checklist.

## Multithreading & Asynchronous Programming Features

- Database report reads use asynchronous ADO.NET methods and cancellation tokens.
- The report form captures the signed-in user ID before starting background work.
- CPU-heavy formatting and file generation run on worker-pool tasks rather than blocking the Windows Forms UI thread.
- `Progress<ReportProgress>` reports real work progress to the UI.
- Cancellation is cooperative. Temporary files are cleaned up, and an existing destination is preserved if an export is cancelled before commit.
- Network accept, connect, read and write operations are asynchronous. Each client has an independent receive loop and a per-connection `SemaphoreSlim` write gate to prevent TCP frames from interleaving.
- Locks protect shared session/client state. Network forms marshal callbacks to the UI thread with `InvokeRequired`/`BeginInvoke`; disposed-form guards prevent late callbacks from updating closed windows.
- `try/catch/finally`, cancellation tokens, timeouts, socket disposal and temporary-file cleanup support reliability and restore controls after operations fail or are cancelled. Database errors and invalid inputs are reported through the UI.

See [Implementation explained](docs/IMPLEMENTATION_EXPLAINED.md) for the code-level walkthrough.

## Protocol summary

Each TCP message is framed as:

1. Four-byte signed big-endian body length.
2. One UTF-8 JSON message body, limited to 65,536 bytes.

The protocol includes handshake, report, acknowledgement, feedback, broadcast, user-list, targeted text, targeted summary and error message kinds. A connection GUID identifies a temporary TCP session; it is not a verified database user identity.

Full details: [TCP protocol specification](NutriTrack.Networking/PROTOCOL.md).

## Testing and validation

Run the automated suites from the repository root:

```powershell
dotnet run --project NutriTrack.Networking.Tests/NutriTrack.Networking.Tests.csproj --configuration Release
dotnet run --project NutriTrack.Report.Tests/NutriTrack.Report.Tests.csproj --configuration Release
```

The networking suite uses real loopback sockets and covers framing, invalid input, concurrent clients, lifecycle races, report review, targeted message routing, recipient isolation and sender-identity validation. The report suite uses invented in-memory fixtures and checks CSV/XLSX output, progress, cancellation, temporary-file cleanup, formula-injection safety and Windows graphics exports.

**Automated tests do not replace manual validation.** The Windows Forms screens, SQL Server installation, login, CRUD persistence and cross-computer firewall setup must be checked on a Windows machine. Use [Demo and tests](docs/DEMO_AND_TESTS.md) for the full checklist and [Validation results](docs/VALIDATION_RESULTS.md) for the latest observed CI evidence.

**Verified Windows CI evidence:** [December 10, 2026 run](https://github.com/marwan68/NutriTrack-CS312-Group21/actions/runs/48626351834), commit [`7209d70`](https://github.com/marwan68/NutriTrack-CS312-Group21/commit/7209d7092fc3a3f790677460cae586e5753e3842). Both builds and both automated suites passed; the counts below were observed in that run's logs.

| CI check | Result |
|---|---|
| Debug build — all five projects | Passed, 0 warnings, 0 errors |
| Release build — all five projects | Passed, 0 warnings, 0 errors |
| TCP integration checks | 22/22 passed |
| Report export and Windows graphics checks | 23/23 passed, 0 skipped |
| **Total automated checks** | **45 passed, 0 failed, 0 skipped** |

The workflow builds Debug and Release and runs both automated suites on Windows for every push and pull request. Interactive Windows Forms and live SQL Server CRUD still require the manual checklist.

### Integrated manual verification checklist

- [ ] Save All, restore, build and run the complete solution on Windows.
- [ ] Initialize SQL Server, register two test accounts and verify login and data persistence.
- [ ] Create, search, filter, edit and delete meals; log water and weight; save profile/goals.
- [ ] Compare dashboard, chart and report totals with saved records; export all five formats.
- [ ] Observe report progress, UI responsiveness, cancellation and retry.
- [ ] Start the TCP server; connect two clients; submit summaries for review, send feedback and broadcast.
- [ ] Exchange targeted text and summaries; check recipient isolation, disconnect and reconnect.
- [ ] Test invalid inputs, unavailable server and export/database error handling.

These are manual evaluator/team checks, not additional claims of automated success.

## Security and known limitations

- The review server does not implement TLS or authenticated network peers. A display name is supplied during the TCP handshake and is not verified against the NutriTrack database.
- Targeted messages are routed to a selected active connection; “private” describes recipient selection, **not cryptographic privacy**.
- Do not expose the demo listener to untrusted networks. Use loopback and synthetic nutrition data for the course demonstration.
- Review history and private messages are session-only. There is no offline delivery, persistence or read receipt.
- **Team Access (DEV)** is an optional Debug-only convenience feature. Its local roster file is intentionally excluded from this public repository. Without a locally created roster, use normal registration and password login; the standard account workflow does not depend on Team Access.
- The Forgot Password screen is a placeholder; an email-based password reset service is not implemented.

## Documentation

This README is the primary final integrated project documentation and includes the required academic and technical sections. The separate [illustrated project guide (PDF)](docs/TEAM_21_NutriTrack_Documentation.pdf) is optional supporting material, not an additional submission requirement.

| Document | Purpose |
|---|---|
| [Start here](START_HERE.md) | Quick setup and first run |
| [Project audit](docs/PROJECT_AUDIT.md) | Scope of review, test coverage and known limitations |
| [Implementation explained](docs/IMPLEMENTATION_EXPLAINED.md) | Multithreading, async, TCP and synchronization |
| [Client-to-client sharing](docs/CLIENT_TO_CLIENT.md) | Targeted message demo and verification |
| [Demo and tests](docs/DEMO_AND_TESTS.md) | Full manual and automated checklist |
| [Requirements matrix](docs/REQUIREMENTS_MATRIX.md) | Course requirements mapped to source |
| [Validation results](docs/VALIDATION_RESULTS.md) | Latest CI and manual verification status |
| [Database connectivity](NutriTrack/DATABASE_CONNECTIVITY_README.md) | ADO.NET and SQL Server setup |
| [Database setup](NutriTrack/Database/Setup/README.txt) | SQL script instructions |
| [Report export guide](NutriTrack/REPORT_EXPORT_GUIDE.md) | Report formats and export behavior |
| [TCP protocol](NutriTrack.Networking/PROTOCOL.md) | Message framing and message kinds |
| [Team Access (DEV)](NutriTrack/TEAM_DEVELOPMENT_LOGIN.md) | Optional Debug-only feature; requires a private local roster that is not included |

## Final Submission

The final integrated project submission deadline is **Sunday, December 13, 2026, at 10:00 PM (Egypt time)**. Each student submits only an individual text file on Smart Learning; all team members submit the same repository URL. No separate report, presentation or video is required.

Required filename format:

`CS312_GroupNumber_StudentID_FinalProject.txt`

For Team 21: `CS312_Group21_StudentID_FinalProject.txt`.

Save All in Visual Studio, confirm the latest complete solution is pushed and accessible to evaluators, and perform the integrated manual checklist before submission.

Create it locally with the included PowerShell script:

```powershell
.\Create-SubmissionFile.ps1 -StudentId YOUR_STUDENT_ID -RepositoryUrl https://github.com/marwan68/NutriTrack-CS312-Group21
```

The generated file is intentionally ignored by Git because its filename contains a student identifier. Upload it separately to the course platform; do not add it to this public repository.

---

<div align="center">

**NutriTrack · CS312 Group 21**

C# · .NET 8 · Windows Forms · SQL Server · Multithreading · TCP Networking

</div>
