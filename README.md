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

[Getting started](#getting-started) · [Features](#features) · [Architecture](#architecture) · [Testing](#testing-and-validation) · [Documentation](#documentation)

</div>

---

## Project overview

NutriTrack helps users record meals, water intake and weight, set nutrition goals, and review progress through dashboards, charts and reports. The CS312 project extends the original Windows Forms application with background processing and a real TCP client/server system.

The networking module supports two distinct workflows:

1. **Report review:** a client sends a saved nutrition summary to the review server, receives an acknowledgement, and can receive feedback from the reviewer or a server-wide notice.
2. **Targeted client-to-client sharing:** one connected client can send a text message or saved nutrition summary to another connected client through the server. The server forwards the message to the selected connection only.

The application uses saved database records for report summaries. It does not fabricate nutrition records or update the database when data is shared over TCP.

## Features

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

## Technology stack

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

### 2. Create the database

In SSMS, connect to the SQL Server instance the application will use and execute these scripts in order:

1. `NutriTrack/Database/Setup/01_DatabaseDesign.sql`
2. `NutriTrack/Database/Setup/02_VerifyDesign.sql`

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

### 4. Build the complete solution

Open the root **`NutriTrack.sln`** in Visual Studio and build Debug or Release. The solution contains five projects.

Or use PowerShell:

```powershell
dotnet restore NutriTrack.sln
dotnet build NutriTrack.sln --configuration Release --no-restore
```

### 5. Run the server and client

In two PowerShell terminals:

```powershell
dotnet run --project NutriTrack.Server/NutriTrack.Server.csproj --configuration Release
```

```powershell
dotnet run --project NutriTrack/NutriTrack.csproj --configuration Release
```

In the server window, click **Start server** using `127.0.0.1` and port `5050`. In the client, register/sign in and open **Dashboard → Nutrition Connect**.

To launch one server and two client windows automatically:

```powershell
.\Start-Demo.ps1 -ClientCount 2
```

The script builds and launches the applications. It does not initialize the SQL database or automatically click Start server.

## Networking workflows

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

## Multithreading and report processing

- Database report reads use asynchronous ADO.NET methods and cancellation tokens.
- The report form captures the signed-in user ID before starting background work.
- CPU-heavy formatting and file generation run on worker-pool tasks rather than blocking the Windows Forms UI thread.
- `Progress<ReportProgress>` reports real work progress to the UI.
- Cancellation is cooperative. Temporary files are cleaned up, and an existing destination is preserved if an export is cancelled before commit.
- Network accept, connect, read and write operations are asynchronous. Each client has an independent receive loop and a per-connection write gate to prevent TCP frames from interleaving.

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

**Source-code validation:** [GitHub Actions run #4](https://github.com/marwan68/NutriTrack-CS312-Group21/actions/runs/48573183658), source commit `5ff8f44`. The final documentation commit was also rebuilt and retested successfully in [run #5](https://github.com/marwan68/NutriTrack-CS312-Group21/actions/runs/48574036843) on repository commit `962e81b`; no application source changed between those runs.

| CI check | Result |
|---|---|
| Debug build — all five projects | Passed, 0 warnings, 0 errors |
| Release build — all five projects | Passed, 0 warnings, 0 errors |
| TCP integration checks | 22/22 passed |
| Report export and Windows graphics checks | 23/23 passed, 0 skipped |
| **Total automated checks** | **45 passed, 0 failed, 0 skipped** |

The workflow builds Debug and Release and runs both automated suites on Windows for every push and pull request. Interactive Windows Forms and live SQL Server CRUD still require the manual checklist.

## Security and known limitations

- The review server does not implement TLS or authenticated network peers. A display name is supplied during the TCP handshake and is not verified against the NutriTrack database.
- Targeted messages are routed to a selected active connection; “private” describes recipient selection, **not cryptographic privacy**.
- Do not expose the demo listener to untrusted networks. Use loopback and synthetic nutrition data for the course demonstration.
- Review history and private messages are session-only. There is no offline delivery, persistence or read receipt.
- **Team Access (DEV)** is an optional Debug-only convenience feature. Its local roster file is intentionally excluded from this public repository. Without a locally created roster, use normal registration and password login; the standard account workflow does not depend on Team Access.
- The Forgot Password screen is a placeholder; an email-based password reset service is not implemented.

## Documentation

**[Download the final Team 21 project documentation (PDF)](docs/TEAM_21_NutriTrack_Documentation.pdf)** — complete application overview, original application screenshots with demonstration data retained, events, visualization, database design, networking, multithreading and validation.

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

## Course submission

The course requires a separate repository-link text file named using this format:

`CS312_GroupNumber_StudentID_Multithreading_Network.txt`

Create it locally with the included PowerShell script:

```powershell
.\\Create-SubmissionFile.ps1 -StudentId YOUR_STUDENT_ID -RepositoryUrl https://github.com/marwan68/NutriTrack-CS312-Group21
```

The generated file is intentionally ignored by Git because its filename contains a student identifier. Upload it separately to the course platform; do not add it to this public repository.

---

<div align="center">

**NutriTrack · CS312 Group 21**

C# · .NET 8 · Windows Forms · SQL Server · Multithreading · TCP Networking

</div>
