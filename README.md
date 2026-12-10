<div align="center">

<img src="NutriTrack/Resources/logo.png" alt="NutriTrack logo" width="100" />

# NutriTrack

**Track nutrition. Understand progress. Share insights.**

A Windows desktop nutrition tracker with SQL Server persistence, asynchronous reporting and real-time, multi-client TCP communication.

[![Build and integration tests](https://github.com/marwan68/NutriTrack-CS312-Group21/actions/workflows/build.yml/badge.svg?branch=main)](https://github.com/marwan68/NutriTrack-CS312-Group21/actions/workflows/build.yml)
![C Sharp](https://img.shields.io/badge/C%23-.NET%208-512BD4)
![Windows Forms](https://img.shields.io/badge/UI-Windows%20Forms-0078D4)
![SQL Server](https://img.shields.io/badge/Database-SQL%20Server-CC2927)
![TCP](https://img.shields.io/badge/Networking-TCP%20%2F%20JSON-16803C)

**CS312 · Group 21 · Multithreading & Networking**

[Getting started](#getting-started) · [Architecture](#architecture) · [Live demonstration](#live-demonstration) · [Testing](#testing-and-validation) · [Documentation](#documentation)

</div>

---

## Overview

NutriTrack helps users record meals, water intake and weight, manage nutrition goals, and analyze progress. The final CS312 project extends the original database-backed application with two core capabilities:

- **Multithreading:** asynchronous database retrieval and background report exports with real progress, cancellation and safe UI updates.
- **Networking:** Nutrition Connect, a persistent TCP client/server system for sharing saved nutrition summaries and receiving reviewer feedback.

## Features

| Module | Capabilities |
| --- | --- |
| Accounts | Registration, password login, profile and personalized goals |
| Dashboard | Daily nutrition totals and tracking progress |
| Meal management | CRUD, search, filters and meal photos |
| Health tracking | Water and weight logging, historical trends |
| Analytics | Calorie and macronutrient charts |
| Reporting | PDF, Excel (XLSX), CSV, HTML and PNG exports |
| Nutrition Connect | Share 7-, 30- or 90-day summaries, receive acknowledgements and feedback |
| Review server | Concurrent clients, individual replies, broadcasts and session logs |

## Technology stack

| Layer | Technology |
| --- | --- |
| Language & runtime | C#, .NET 8 |
| Desktop UI | Windows Forms, GDI+ |
| Persistence | SQL Server, ADO.NET, Microsoft.Data.SqlClient 6.1.4 |
| Concurrency | Task, async/await, CancellationToken, IProgress, SemaphoreSlim |
| Communication | TcpClient, TcpListener, length-prefixed UTF-8 JSON |
| Testing & CI | Real TCP integration checks, report export checks, GitHub Actions on Windows |

## Architecture

```mermaid
flowchart LR
    DB[(SQL Server)] <-->|ADO.NET| C[Windows Forms Client]
    C --> R[Background report export]
    C <-->|TCP / JSON| S[Windows Forms Review Server]
    C2[Additional Client] <-->|TCP / JSON| S
    S --> H[Session review history]
```

The client stores and retrieves nutrition data directly from SQL Server. The review server receives a selected summary snapshot; it does not connect to the database or modify nutrition records. Both graphical applications share the same networking library. Review history is stored in memory for the current session.

### Project structure

```text
NutriTrack-CS312-Group21/
├── NutriTrack.sln                 # Complete five-project solution
├── NutriTrack/                    # Windows Forms client
│   ├── Database/                  # Repository, validation and SQL scripts
│   ├── Forms/                     # Application screens
│   ├── Properties/                # Resource declarations
│   ├── Resources/                 # UI assets
│   └── TeamMembers.local.tsv      # Debug development roster
├── NutriTrack.Server/             # Windows Forms review server
├── NutriTrack.Networking/         # Shared TCP implementation
├── NutriTrack.Networking.Tests/   # Loopback TCP integration tests
├── NutriTrack.Report.Tests/       # Export and graphics tests
├── docs/                          # Course documentation and validation
├── .github/workflows/build.yml    # Windows CI
├── Start-Demo.ps1
└── Create-SubmissionFile.ps1
```

## Getting started

### 1. Requirements

- Windows 10/11.
- Visual Studio 2022 with the **.NET desktop development** workload and .NET 8 SDK support, or the .NET 8 SDK.
- SQL Server Express LocalDB, SQL Server Express or a reachable SQL Server instance.
- SQL Server Management Studio (SSMS) or a compatible SQL client.

### 2. Clone

```powershell
git clone https://github.com/marwan68/NutriTrack-CS312-Group21.git
cd NutriTrack-CS312-Group21
```

### 3. Configure the database

Connect to the SQL Server instance in SSMS and execute these scripts in order:

1. [01_DatabaseDesign.sql](NutriTrack/Database/Setup/01_DatabaseDesign.sql) — create NutriTrackDB, tables, constraints, indexes and sample data.
2. [02_VerifyDesign.sql](NutriTrack/Database/Setup/02_VerifyDesign.sql) — verify the schema.

The database contains six tables: **Users**, **UserGoals**, **MealTypes**, **Meals**, **WeightRecords** and **WaterRecords**. Setup creates missing objects without dropping existing data; back up an existing database before running it.

Default connection:

```text
Server=(localdb)\MSSQLLocalDB;Database=NutriTrackDB;Integrated Security=True;TrustServerCertificate=True;Connect Timeout=10;
```

For another instance, set an environment variable before launching the client:

```powershell
$env:NUTRITRACK_CONNECTION_STRING = 'Server=.\SQLEXPRESS;Database=NutriTrackDB;Integrated Security=True;TrustServerCertificate=True;Connect Timeout=10;'
```

Replace the instance name as required. When using Visual Studio, launch it from the configured environment or set a Windows user environment variable and restart Visual Studio. Never commit connection passwords.

Register a new test account; the seeded sample user has no usable login password. The review server requires no database.

### 4. Build

Open the root **NutriTrack.sln** in Visual Studio and build in **Release**, or run:

```powershell
dotnet restore NutriTrack.sln
dotnet build NutriTrack.sln -c Release --no-restore
```

### 5. Launch the applications

In separate PowerShell terminals:

```powershell
dotnet run --project NutriTrack.Server/NutriTrack.Server.csproj -c Release
```

```powershell
dotnet run --project NutriTrack/NutriTrack.csproj -c Release
```

Alternatively, launch one server and two clients with:

```powershell
.\Start-Demo.ps1 -ClientCount 2
```

The script builds and launches the applications. It does not initialize the database or start the server listener automatically.

## Live demonstration

| Step | Action |
| --- | --- |
| 1 | Start the server listener at 127.0.0.1:5050. |
| 2 | Register/sign in, add meals, water and weight records. |
| 3 | Open Dashboard → Nutrition Connect and connect to the server. |
| 4 | Select a report period, load the saved summary and send it for review. |
| 5 | Check the acknowledgement and send feedback from the server. |
| 6 | Connect a second client; broadcast a notice to both clients. |
| 7 | Open Reports and demonstrate export progress and cancellation with a sufficiently large dataset. |

See the [complete demo checklist](docs/DEMO_AND_TESTS.md).

## Implementation highlights

### Database and authentication

The database layer uses typed SQL parameters, input validation, resource disposal and transactions for multi-step operations. Registration hashes passwords with PBKDF2-SHA256, a random salt and 600,000 iterations; login verifies hashes with constant-time comparison.

### Multithreading

Report generation captures the signed-in user identity, loads a private snapshot asynchronously and performs export work on background tasks. Progress is marshalled to the UI thread; cooperative cancellation and temporary output files protect existing reports against incomplete exports.

### Networking

The shared library provides asynchronous accept/receive loops, per-connection write serialization, validation, reconnect and graceful shutdown. Each message contains a four-byte big-endian length followed by UTF-8 JSON, limited to 65,536 bytes. Clients can send repeated summaries and receive responses on persistent connections.

See the [protocol specification](NutriTrack.Networking/PROTOCOL.md) for message types and lifecycle.

## Testing and validation

**Verified on Windows on December 10, 2026:** [GitHub Actions run #48490626709](https://github.com/marwan68/NutriTrack-CS312-Group21/actions/runs/48490626709) for source commit [704373d](https://github.com/marwan68/NutriTrack-CS312-Group21/commit/704373dab23aa8c1db3910812ad030ca79a10e74).

| Check | Actual result |
| --- | --- |
| Release build, all five projects | Passed — 0 warnings, 0 errors |
| TCP integration checks | 18/18 passed |
| Report export and Windows graphics checks | 23/23 passed, 0 skipped |
| Total automated checks | **41/41 passed** |
| Interactive Windows Forms and live SQL Server CRUD | Manual verification required |

Run the test suites locally:

```powershell
dotnet run --project NutriTrack.Networking.Tests/NutriTrack.Networking.Tests.csproj -c Release
dotnet run --project NutriTrack.Report.Tests/NutriTrack.Report.Tests.csproj -c Release
```

The suites exercise real loopback sockets, synthetic report fixtures, cancellation and failure cases. CI does not test interactive forms or live SQL Server operations. See [validation evidence](docs/VALIDATION_RESULTS.md) for details.

## Security and limitations

- The TCP review protocol is intended for a classroom demonstration. It does not implement TLS or authenticated peers; use loopback or an authorized trusted LAN with synthetic records.
- Review history is session-only and disappears when the server restarts.
- Team Access is Debug-only and uses the included six-member development roster. University IDs are not passwords. Use Release and ordinary registered accounts for public demonstrations.
- The Forgot Password UI is a placeholder; email-based reset is not implemented.
- Generated build outputs, IDE caches and local configuration are excluded. The existing team roster remains tracked by the owner's explicit decision; avoid duplicating the IDs in documentation.

## Documentation

| Guide | Description |
| --- | --- |
| [Quick start](START_HERE.md) | Setup and first demonstration |
| [Requirements matrix](docs/REQUIREMENTS_MATRIX.md) | Course requirements mapped to implementation |
| [Implementation explained](docs/IMPLEMENTATION_EXPLAINED.md) | Code-level explanation |
| [Demo and tests](docs/DEMO_AND_TESTS.md) | Manual verification |
| [Validation results](docs/VALIDATION_RESULTS.md) | Recorded build and test evidence |
| [Database connectivity](NutriTrack/DATABASE_CONNECTIVITY_README.md) | ADO.NET configuration |
| [Report export guide](NutriTrack/REPORT_EXPORT_GUIDE.md) | Export formats and behavior |
| [TCP protocol](NutriTrack.Networking/PROTOCOL.md) | Framing and messages |
| [Development team access](NutriTrack/TEAM_DEVELOPMENT_LOGIN.md) | Debug roster setup |
| [Original project guide](docs/Original_Project_Guide.md) | Historical documentation |

## Team and course submission

**NutriTrack — CS312, Group 21**

The repository contains the final group project and the development team roster. Each student can generate their individual repository-link file:

```powershell
.\Create-SubmissionFile.ps1 -StudentId 'YOUR_STUDENT_ID' -RepositoryUrl 'https://github.com/marwan68/NutriTrack-CS312-Group21'
```

Replace the placeholder with your own student ID, review the generated file and submit it individually on the course platform.

---

<div align="center">NutriTrack · CS312 Group 21 · Windows Forms, SQL Server and TCP Networking</div>
