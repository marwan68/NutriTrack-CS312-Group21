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

[About the project](#a-problem-definition--requirements) · [Technical overview](#b-technical-documentation) · [Run the project](#getting-started) · [Networking](#network-application-features) · [Testing](#testing-and-validation)

</div>

---

## A. Problem Definition & Requirements

### Project Name

**NutriTrack** — a desktop nutrition tracking and communication application.

### Project Description

NutriTrack helps users record meals, water intake and body weight, manage personal nutrition goals and understand their progress through dashboards, charts and reports.

The application stores records in SQL Server and includes a separate TCP review server. Users can submit saved nutrition summaries for review, receive feedback and exchange messages or summaries with other connected users. Report processing runs in the background to keep the interface responsive.

### Problem Definition

Tracking nutrition in separate notes or spreadsheets makes it difficult to maintain accurate records, compare daily intake with goals and monitor changes over time. Preparing reports manually takes additional effort, and sharing progress with another person often requires a separate communication tool.

NutriTrack brings these activities together in one database-driven Windows Forms solution.

### Project Objectives

- Simplify daily nutrition, water and weight tracking.
- Store and retrieve account-specific records reliably.
- Provide clear visualizations and meaningful reports based on saved data.
- Support meal management, searching, filtering and input validation.
- Keep the interface responsive during report generation and network operations.
- Enable real-time communication between multiple clients and a review server.

### Target Users & Main Actors

| Actor | Responsibility |
|---|---|
| Nutrition user | Manages personal records and goals, views progress and exports reports. |
| Review server operator | Receives submitted summaries, sends feedback and broadcasts notices. |
| Connected client | Sends or receives targeted text messages and nutrition summaries. |
| SQL Server (supporting system) | Stores user accounts, goals and tracking records. |

### Main Functional Requirements

| ID | The application allows users to... |
|---|---|
| FR01 | Register, sign in and manage their profile and nutrition goals. |
| FR02 | View daily nutrition, water and weight progress on the dashboard. |
| FR03 | Add, view, edit and delete meals, including optional notes and photos. |
| FR04 | Search, filter and sort saved meal records. |
| FR05 | Log water and dated weight measurements. |
| FR06 | View calorie, macronutrient and weight visualizations. |
| FR07 | Generate reports covering 7, 30 or 90 days. |
| FR08 | Export reports as PDF, XLSX, HTML, CSV or PNG. |
| FR09 | Monitor progress and cancel long-running report operations. |
| FR10 | Connect to a TCP server with multiple simultaneous clients. |
| FR11 | Submit nutrition summaries for review and receive feedback or notices. |
| FR12 | Discover connected users and share targeted messages or summaries. |
| FR13 | Receive clear validation and error feedback and reconnect safely. |

## B. Technical Documentation

### Main Project Modules & Features

| Module / screen | Purpose and main interactions |
|---|---|
| Login & Register | Account authentication, password visibility and input validation. |
| Dashboard | Daily totals, recent meals, goal progress and navigation. |
| Log Meal | Enter food, category, date, time, calories and macros; attach a photo and save. |
| Manage Meals & Edit Meal | Search, filter, sort, edit and delete saved records in a DataGridView. |
| Water Tracking | Select a preset or custom amount and save it. |
| Weight Tracking | Save dated measurements and view progress. A repeated date updates the existing record. |
| Profile | Update personal information, photo and nutrition goals. |
| Analytics | Switch between calorie, weight and macronutrient charts. |
| Reports | Select a date range, reload data, export files or cancel processing. |
| Nutrition Connect | Connect, load a saved summary, send reports or targeted messages and receive replies. |
| Review Server | Start/stop the listener, display clients and summaries, send feedback and broadcast notices. |

### GUI, Controls & Event Handling

The interface uses Windows Forms controls such as TextBox, Button, ComboBox, DateTimePicker, NumericUpDown, TabControl and DataGridView. Button Click events handle actions such as login, saving meals and exporting reports. Grid cell click/double-click events open meal actions, while navigation and form events manage screen changes and cleanup.

### Graphics & Data Visualization

| Visualization | What it shows |
|---|---|
| Progress bars | Daily calorie, water and macronutrient progress against goals. |
| Doughnut chart | Consumed and remaining calories. |
| Weight line chart | Recorded weight measurements over time. |
| Macro bars | Protein, carbohydrate and fat totals compared with their own goals. |
| Report trend | Daily calories on logged days with a calorie-goal reference. |

Custom GDI+ controls render the charts. Reports use saved records, average calories over logged meal days and do not treat missing meal days as zero intake.

**Export formats:** PDF, Excel (XLSX) and HTML provide fuller reports; CSV contains meal details; PNG exports the calorie trend chart.

### System Architecture

```mermaid
flowchart LR
    DB[(SQL Server)] <-->|ADO.NET| C[Windows Forms Client]
    C --> R[Background Reports]
    C <-->|TCP / JSON| S[Review Server]
    C2[Other Client] <-->|TCP / JSON| S
```

SQL Server stores permanent nutrition records. The client reads and updates those records and sends only selected summaries or messages to the server. The server does not access the client's database.

### Solution Structure & OOP

Open the root **NutriTrack.sln** to access all five projects.

| Project | Responsibility |
|---|---|
| [NutriTrack](NutriTrack/) | Main Windows Forms application, database access, tracking and reports. |
| [NutriTrack.Server](NutriTrack.Server/) | Multi-client review server and operator interface. |
| [NutriTrack.Networking](NutriTrack.Networking/) | Shared TCP client, server, message models and framing. |
| [NutriTrack.Networking.Tests](NutriTrack.Networking.Tests/) | Real TCP integration tests. |
| [NutriTrack.Report.Tests](NutriTrack.Report.Tests/) | Report export, cancellation and graphics tests. |

Forms encapsulate UI behavior, with designer files separating layout from logic. Reusable custom controls extend Windows Forms controls. NutriTrackRepository centralizes data access, TrackingData maintains the active session, InputValidation checks values, and ReportExport handles file generation. This separation keeps the application organized and allows shared code to be tested independently.

### Technologies Used

| Area | Technology |
|---|---|
| Language & runtime | C#, .NET 8 |
| Development & UI | Visual Studio 2022, Windows Forms, GDI+ |
| Database | SQL Server, ADO.NET, Microsoft.Data.SqlClient 6.1.4 |
| Data binding | DataSet, DataTable, BindingSource, DataGridView |
| Concurrency | Task, async/await, Task.Run, CancellationToken, IProgress, SemaphoreSlim |
| Networking | TcpClient, TcpListener, NetworkStream, UTF-8 JSON |
| Testing | Console integration test projects and Windows GitHub Actions |

### Database Design & ADO.NET

The database is named **NutriTrackDB** and contains six related tables.

```mermaid
erDiagram
    USERS ||--o| USER_GOALS : has
    USERS ||--o{ MEALS : logs
    MEAL_TYPES ||--o{ MEALS : classifies
    USERS ||--o{ WEIGHT_RECORDS : records
    USERS ||--o{ WATER_RECORDS : logs
```

| Table | Keys and purpose |
|---|---|
| Users | UserID (PK), unique email, password hash and profile. |
| UserGoals | UserID (PK/FK), nutrition and weight targets. |
| MealTypes | MealTypeID (PK), unique category name. |
| Meals | MealID (PK), UserID and MealTypeID (FKs), food, date/time and nutrients. |
| WeightRecords | WeightID (PK), UserID (FK), date and weight; unique user/date pair. |
| WaterRecords | WaterID (PK), UserID (FK), amount and timestamp. |

- **ADO.NET:** SqlConnection, parameterized SqlCommand, readers and disconnected query results.
- **CRUD:** Meal operations are scoped to the signed-in user. Profile, goals, water and weight are saved in SQL Server.
- **Search and data binding:** Manage Meals binds a DataTable through BindingSource to a DataGridView with SQL-backed filtering and sorting.
- **Transactions:** Registration and profile/goal updates group related writes; report reads use a serializable transaction for consistent totals.
- **Validation:** Required inputs, numeric ranges, unique values, foreign keys and SQL check constraints help preserve data integrity. Passwords are stored as salted PBKDF2 hashes.

## Getting Started

Follow these steps in order to run the complete project.

### Prerequisites

- Windows 10 or 11.
- Visual Studio 2022 with the .NET desktop development workload and .NET 8 SDK.
- SQL Server Express LocalDB, SQL Server Express or another accessible SQL Server instance.
- SQL Server Management Studio (SSMS) or an equivalent SQL client.

### 1. Get the project

Download the repository ZIP using GitHub's Code menu and extract it, or clone it:

```powershell
git clone https://github.com/marwan68/NutriTrack-CS312-Group21.git
cd NutriTrack-CS312-Group21
```

Keep all five project folders together.

### 2. Database Setup Instructions

1. Open SSMS and connect to the SQL Server instance using Windows Authentication. For LocalDB, use (localdb)\MSSQLLocalDB.
2. Open and execute [01_DatabaseDesign.sql](NutriTrack/Database/Setup/01_DatabaseDesign.sql).
3. Execute [02_VerifyDesign.sql](NutriTrack/Database/Setup/02_VerifyDesign.sql) and confirm that all six tables exist.

The scripts create missing database objects and sample/lookup records without deleting existing records. The Windows account needs database creation and read/write permissions. Back up important existing data first.

**Default connection string:**

```text
Server=(localdb)\MSSQLLocalDB;Database=NutriTrackDB;Integrated Security=True;TrustServerCertificate=True;Connect Timeout=10;
```

If using another SQL Server instance, set the environment variable before launching the client. For SQL Server Express:

```powershell
$env:NUTRITRACK_CONNECTION_STRING = 'Server=.\SQLEXPRESS;Database=NutriTrackDB;Integrated Security=True;TrustServerCertificate=True;Connect Timeout=10;'
```

Replace the instance name if necessary. Launch the client or Visual Studio from the configured session, or set a persistent Windows environment variable and restart Visual Studio. Do not commit passwords.

### 3. Build & Run Instructions

**Visual Studio (recommended):**

1. Open the root NutriTrack.sln.
2. Restore NuGet packages and select Release.
3. Choose Build → Build Solution (Ctrl+Shift+B).
4. Set NutriTrack.Server as the startup project and press Ctrl+F5.
5. Start its TCP listener as shown below. Set NutriTrack as the startup project and press Ctrl+F5 to launch the client.
6. Register a normal account and sign in. Repeat with a second account/client to demonstrate networking.

The sample database account has no usable password. Register a new test account instead. The nutrition client also works without a TCP connection.

**PowerShell alternative:** from the repository root:

```powershell
dotnet restore NutriTrack.sln
dotnet build NutriTrack.sln -c Release --no-restore
```

### 4. Server Startup Instructions

Run the server from Visual Studio as described above, or use:

```powershell
dotnet run --project NutriTrack.Server/NutriTrack.Server.csproj -c Release
```

In the server window, set the listen address to 127.0.0.1, enter port 5050 and click **Start server**. Confirm the listening status. The server does not require SQL Server.

### 5. Client Connection Instructions

Run the client from Visual Studio or a separate terminal:

```powershell
dotnet run --project NutriTrack/NutriTrack.csproj -c Release
```

1. Sign in and open **Dashboard → Nutrition Connect**.
2. Enter host 127.0.0.1, port 5050 and a demonstration display name.
3. Click Connect and check the welcome message.
4. Launch a second client using another test account and alias. Connect it to the same server.
5. Click Refresh users to view available recipients.

Disconnect clients and stop the server when finished.

### 6. Required IP Address & Port Configuration

| Scenario | Server listen address | Client host | TCP port |
|---|---|---|---|
| Same PC (recommended) | 127.0.0.1 | 127.0.0.1 | 5050 |
| Trusted private LAN | Server's actual LAN IPv4 | Same server LAN IPv4 | 5050 |

For LAN testing, use ipconfig on the server to find its IPv4 address. Allow the selected TCP port in Windows Firewall for the private network and ensure the clients can reach that address. If the port is occupied, choose a free port on both sides. SQL Server configuration is separate from TCP configuration.

**Quick demo:** after database setup, launch one server and two clients using:

```powershell
.\Start-Demo.ps1 -ClientCount 2
```

Click Start server manually; the launcher does not initialize SQL Server or start the listener.

## Network Application Features

### Report review

1. In Nutrition Connect, select a 7-, 30- or 90-day period.
2. Click **Load saved summary** to preview the signed-in user's saved totals.
3. Click **Send summary for review**.
4. The server displays the summary and acknowledges it.
5. The operator can send feedback to the selected client or broadcast a notice to all ready clients.

### Client-to-client communication

1. Connect two or more clients and click Refresh users.
2. Select a recipient.
3. Type text and click **Send message**, or load a report and click **Send summary to user**.
4. The server forwards the data only to the selected connected client.

Targeted messages are relayed through the server rather than a direct peer-to-peer connection. Private summaries do not enter the review panel. Forwarding confirmation is not a read receipt, and both participants must be online.

### TCP protocol

A persistent TCP connection carries UTF-8 JSON messages using a four-byte big-endian length header and a body of at most 65,536 bytes. The protocol handles welcome, reports, acknowledgements, feedback, notices, user lists, targeted messages and errors. Multiple clients have independent receive loops.

## Multithreading & Asynchronous Programming Features

| Mechanism | Purpose in NutriTrack |
|---|---|
| async/await | Waits for SQL and socket I/O without blocking the GUI. |
| Task.Run | Performs CPU-intensive report preparation and export on worker threads. |
| IProgress / Progress | Reports completed work and operation status to the UI. |
| CancellationToken | Cancels long-running report and network operations cooperatively. |
| lock | Protects shared client/session state. |
| SemaphoreSlim | Serializes writes on a TCP connection to prevent interleaved frames. |
| InvokeRequired / BeginInvoke | Safely updates Windows Forms controls from network callbacks. |

Error handling uses validation, try/catch/finally, timeouts and resource disposal. Export work uses temporary files so cancellation before the final commit preserves an existing destination. Closed forms are guarded against late network callbacks.

## Testing and Validation

[Verified Windows CI — December 12, 2026](https://github.com/marwan68/NutriTrack-CS312-Group21/actions/runs/49012905213), commit 2a707e3.

| Automated check | Result |
|---|---|
| Debug and Release builds (five projects) | Passed — 0 warnings, 0 errors |
| TCP integration checks | 22/22 passed |
| Report export and graphics checks | 23/23 passed |
| **Total** | **45 passed, 0 failed, 0 skipped** |

Run the test suites locally:

```powershell
dotnet run --project NutriTrack.Networking.Tests/NutriTrack.Networking.Tests.csproj -c Release
dotnet run --project NutriTrack.Report.Tests/NutriTrack.Report.Tests.csproj -c Release
```

Networking tests cover real TCP connections, concurrent clients, framing, targeted routing, recipient isolation and reconnection. Report tests cover file formats, graphics, progress, cancellation and output safety.

### Manual Test Checklist

- [ ] Set up SQL Server, register two accounts and check login and persistence.
- [ ] Test meal CRUD, searching and filtering, water, weight and profile updates.
- [ ] Compare dashboard and report values against saved records.
- [ ] Export all five formats and test progress, cancellation and UI responsiveness.
- [ ] Connect two clients; test report review, feedback, broadcast and targeted messages.
- [ ] Check disconnect/reconnect and invalid input or connection errors.

Automated tests do not replace interactive Windows Forms, live SQL Server and LAN verification.

## Known Limitations

- The TCP demo protocol has no TLS or authenticated network identities. Use loopback or a trusted private LAN with synthetic data.
- Network aliases identify active sessions, not verified database accounts.
- Messages and review history are session-only; no offline queue or read receipts are provided.
- Forgot Password is a placeholder. Normal password registration and login are implemented.
- Optional Debug Team Access requires a private local roster, which is not included. Normal accounts do not require it.

## Documentation

This README contains the main project documentation. Additional technical guides are available for reference.

| Guide | Purpose |
|---|---|
| [Quick start](START_HERE.md) | Setup and first run |
| [Illustrated project guide](docs/TEAM_21_NutriTrack_Documentation.pdf) | Supplementary application documentation |
| [Requirements matrix](docs/REQUIREMENTS_MATRIX.md) | Requirements mapped to implementation |
| [Database connectivity](NutriTrack/DATABASE_CONNECTIVITY_README.md) | ADO.NET and SQL Server |
| [Report export guide](NutriTrack/REPORT_EXPORT_GUIDE.md) | Report formats |
| [TCP protocol](NutriTrack.Networking/PROTOCOL.md) | Network messages and framing |
| [Client-to-client sharing](docs/CLIENT_TO_CLIENT.md) | Targeted communication |
| [Implementation explained](docs/IMPLEMENTATION_EXPLAINED.md) | Async, networking and synchronization |
| [Demo and tests](docs/DEMO_AND_TESTS.md) | Detailed test procedures |
| [Validation results](docs/VALIDATION_RESULTS.md) | Observed test evidence |
| [Project audit](docs/PROJECT_AUDIT.md) | Review scope and limitations |

---

<div align="center">

**NutriTrack · Modern Development Tools · CS312 · Team 21**

</div>
