# NutriTrack | CS312 — Group 21

**A Windows Forms nutrition tracker with SQL Server, asynchronous reporting, and multi-client TCP networking.**

NutriTrack helps users log their meals, water intake and weight, manage nutrition goals, and view progress. The final CS312 version adds cancellable background report generation and **Nutrition Connect**, a client/server feature for sharing saved nutrition summaries and receiving feedback.

## Features

| Module | Capabilities |
| --- | --- |
| Account management | Registration, login, profile and nutrition goals |
| Meal tracking | Create, view, edit and delete meals; search, filter and attach photos |
| Health tracking | Water intake, weight records and progress charts |
| Analytics | Calorie and macronutrient summaries and GDI+ charts |
| Reports | PDF, Excel (XLSX), HTML, CSV and PNG export; progress and cancellation |
| Nutrition Connect | Persistent TCP connections, real saved summaries, acknowledgements and feedback |
| Review server | Multiple simultaneous clients, individual replies, broadcasts and session logs |

## Technology stack

- C# and .NET 8; Windows Forms for the client and server interfaces.
- SQL Server and ADO.NET (`Microsoft.Data.SqlClient` 6.1.4).
- `async` / `await`, `Task`, `CancellationTokenSource`, `IProgress<T>` and thread-safe UI updates.
- TCP sockets (`TcpClient`, `TcpListener`), UTF-8 JSON and length-prefixed message framing.
- GitHub Actions Windows build and integration-test workflow.

## Architecture

```mermaid
flowchart LR
    DB[(SQL Server)] <-->|ADO.NET| C[NutriTrack Client]
    C --> R[Async reports and exports]
    C <-->|TCP / JSON| S[NutriTrack Review Server]
    C2[Additional Client] <-->|TCP / JSON| S
```

The client stores nutrition records in SQL Server. Nutrition Connect sends a reviewed 7-, 30- or 90-day summary to the server, which acknowledges receipt and allows an operator to respond. Messages do not modify database records. The server keeps its review history in memory for the current session.

## Getting started

### Prerequisites

- Windows 10/11 for the graphical applications.
- Visual Studio 2022 with the **.NET desktop development** workload and .NET 8 SDK support, or the .NET 8 SDK with suitable Windows targeting support.
- SQL Server Express LocalDB, SQL Server Express or a reachable SQL Server instance.
- SQL Server Management Studio (SSMS) or a compatible SQL client.

### 1. Clone the repository

```powershell
git clone https://github.com/marwan68/NutriTrack-CS312-Group21.git
cd NutriTrack-CS312-Group21
```

### 2. Configure SQL Server

Connect to your SQL instance in SSMS and execute these scripts in order:

1. [`01_DatabaseDesign.sql`](NutriTrack/Database/Setup/01_DatabaseDesign.sql) — creates `NutriTrackDB`, its tables and sample data.
2. [`02_VerifyDesign.sql`](NutriTrack/Database/Setup/02_VerifyDesign.sql) — verifies tables, constraints, indexes and relationships.

The schema includes `Users`, `UserGoals`, `MealTypes`, `Meals`, `WeightRecords` and `WaterRecords`. The setup script creates missing objects without dropping existing data. Back up important databases before running setup scripts.

The default connection is:

```text
Server=(localdb)\MSSQLLocalDB;Database=NutriTrackDB;Integrated Security=True;TrustServerCertificate=True;Connect Timeout=10;
```

For another SQL Server instance, set an environment variable before running the application. Example for SQL Server Express:

```powershell
$env:NUTRITRACK_CONNECTION_STRING = 'Server=.\SQLEXPRESS;Database=NutriTrackDB;Integrated Security=True;TrustServerCertificate=True;Connect Timeout=10;'
```

Replace the server name with your actual instance. For Visual Studio, launch it from an environment that contains the variable, or set a persistent Windows user environment variable and restart Visual Studio. Never commit connection passwords or private data.

Register a new test account in the application; the seeded sample user has no usable login password. The review server does not need SQL Server.

### 3. Build the solution

Open the **root `NutriTrack.sln`** in Visual Studio. Restore NuGet packages and build the solution in Release configuration, or run:

```powershell
dotnet restore NutriTrack.sln
dotnet build NutriTrack.sln -c Release --no-restore
```

### 4. Run the client and server

Start the server in a terminal:

```powershell
dotnet run --project NutriTrack.Server/NutriTrack.Server.csproj -c Release
```

Click **Start server** using `127.0.0.1` and port `5050`.

In another terminal, start the client:

```powershell
dotnet run --project NutriTrack/NutriTrack.csproj -c Release
```

Register/sign in and log sample nutrition records. Open **Dashboard → Nutrition Connect**, connect to `127.0.0.1:5050`, select a report period, load the saved summary and send it for review. The server can reply to the selected client or broadcast a notice. Launch another client process to demonstrate concurrent connections.

Alternatively, on Windows run `./Start-Demo.ps1 -ClientCount 2` in PowerShell to build and launch the server and two clients. Start the listener in the server window before connecting.

## Project structure

```text
NutriTrack-CS312-Group21/
├── NutriTrack.sln                  # Complete solution
├── NutriTrack/                     # Windows Forms client
│   ├── Database/                   # ADO.NET repository and SQL scripts
│   ├── Forms/                      # User interface
│   ├── Properties/                 # Resource definitions
│   └── Resources/                  # Images and icons
├── NutriTrack.Server/              # Windows Forms TCP server
├── NutriTrack.Networking/          # Shared networking implementation
├── NutriTrack.Networking.Tests/    # Real TCP integration tests
├── NutriTrack.Report.Tests/        # Report export tests
├── docs/                          # Course documentation and validation logs
├── .github/workflows/build.yml     # Windows CI
├── Start-Demo.ps1
└── Create-SubmissionFile.ps1
```

## Multithreading and networking

**Reporting:** The signed-in user's ID is captured before asynchronous database retrieval. Export work operates on a private snapshot, sends progress to the UI using `Progress<T>` and supports cooperative cancellation. Reports are written to temporary files before the final destination is replaced; cancellation before commit preserves an existing report.

**Networking:** The shared library handles persistent connections, asynchronous receive loops, per-connection write synchronization, concurrent server clients, disconnect/reconnect and orderly shutdown. Each message uses a four-byte big-endian length followed by UTF-8 JSON. Frame validation and partial-read handling prevent invalid messages from being treated as complete messages. Windows Forms callbacks marshal updates to the UI thread.

The protocol is for classroom demonstrations: it does not provide TLS or network authentication. Keep the default loopback address or use an authorized trusted LAN with synthetic data. Server feedback is operator-written, not an automated medical recommendation.

## Testing and validation

```powershell
dotnet run --project NutriTrack.Networking.Tests/NutriTrack.Networking.Tests.csproj -c Release
dotnet run --project NutriTrack.Report.Tests/NutriTrack.Report.Tests.csproj -c Release
```

The original packaged validation logs (December 7, 2026) report successful Debug and Release builds, 18/18 TCP checks, and 16 passed report checks with seven Windows graphics checks skipped on Linux. These are historical results, not a new verification of this cleaned package. Windows UI interaction, SQL Server runtime behavior and the skipped graphics tests still require Windows validation. GitHub Actions results must be checked after publication.

## Documentation

- [Quick start](START_HERE.md)
- [Requirements matrix](docs/REQUIREMENTS_MATRIX.md)
- [Implementation explained](docs/IMPLEMENTATION_EXPLAINED.md)
- [Demo and test checklist](docs/DEMO_AND_TESTS.md)
- [Recorded validation results](docs/VALIDATION_RESULTS.md)
- [TCP protocol](NutriTrack.Networking/PROTOCOL.md)
- [Original project guide (historical)](docs/Original_Project_Guide.md)

## Course submission

**Course:** CS312 | **Group:** 21 | **Project:** NutriTrack — Multithreading and Networking

Generate the individual repository-link file using the supplied script (replace the placeholder with your own student ID):

```powershell
./Create-SubmissionFile.ps1 -StudentId 'YOUR_STUDENT_ID' -RepositoryUrl 'https://github.com/marwan68/NutriTrack-CS312-Group21'
```

The existing team roster (`NutriTrack/TeamMembers.local.tsv`) is retained for Group 21 development access. It contains university IDs; avoid duplicating or redistributing it beyond the authorized course team. Normal registration and login work without it. The roster is copied only for local Debug builds.
