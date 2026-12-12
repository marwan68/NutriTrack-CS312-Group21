# Start here — NutriTrack CS312 Group 21

This is the complete five-project solution. Use the **root `NutriTrack.sln`**; do not open the old nested client-only solution.

## What is included

- NutriTrack Windows Forms client with SQL Server persistence.
- Nutrition Connect screen for report review, feedback and broadcasts.
- Targeted client-to-client text and nutrition-summary sharing through the TCP server.
- Separate Windows Forms review server.
- Shared TCP/JSON networking library.
- Background report generation/export with progress and cancellation.
- Package-free TCP integration checks and report export tests.
- SQL setup scripts and course documentation.

## Prerequisites

- Windows 10/11.
- Visual Studio 2022 with **.NET desktop development**, or .NET 8 SDK.
- SQL Server Express LocalDB, SQL Server Express or another SQL Server instance.
- SSMS or an equivalent SQL client.

## First run

1. Clone or extract the repository and keep all project folders together.
2. Run `NutriTrack/Database/Setup/01_DatabaseDesign.sql` in SSMS, then run `02_VerifyDesign.sql`.
3. The default connection is `(localdb)\MSSQLLocalDB`, database `NutriTrackDB`. To use another instance, set `NUTRITRACK_CONNECTION_STRING` before launching NutriTrack. See the root README.
4. Open the root `NutriTrack.sln` and build **Release**.
5. Start `NutriTrack.Server`, click **Start server**, and use `127.0.0.1`, port `5050`.
6. Start two NutriTrack client instances, register/sign in with different accounts, and open **Dashboard → Nutrition Connect** in both.
7. Click **Connect** in both clients. Use **Refresh users** to select another connected client.
8. Test **Send message** and **Send summary to user**. Then test **Send summary for review**, reviewer feedback and broadcast separately.
9. Open **Reports** to demonstrate background data retrieval, progress, cancellation and all five export formats.

For a faster launch, run this from PowerShell in the repository root:

```powershell
.\Start-Demo.ps1 -ClientCount 2
```

The script builds and opens one server and two clients. You must still initialize SQL Server and click **Start server** in the server window.

## Automated tests

```powershell
dotnet restore NutriTrack.sln
dotnet build NutriTrack.sln -c Debug
dotnet build NutriTrack.sln -c Release
dotnet run --project NutriTrack.Networking.Tests/NutriTrack.Networking.Tests.csproj -c Release
dotnet run --project NutriTrack.Report.Tests/NutriTrack.Report.Tests.csproj -c Release
```

The networking suite uses real loopback sockets and does not need SQL Server. The report suite uses synthetic in-memory data. See `docs/DEMO_AND_TESTS.md` for manual tests and `docs/VALIDATION_RESULTS.md` for the latest CI results.

## Before submission

- Confirm the complete repository is visible to the instructor.
- Run the Windows/SQL manual checklist.
- Save All in Visual Studio and confirm the latest complete solution is pushed to GitHub.
- Create `CS312_Group21_StudentID_FinalProject.txt` locally with `Create-SubmissionFile.ps1`. Upload only that text file individually to Smart Learning by Sunday, December 13, 2026, 10:00 PM (Egypt time). All team members use the same repository URL. The generated filename is ignored by Git.
- Do not upload `bin`, `obj`, IDE caches, database passwords or real health records.

The optional Debug-only Team Access feature requires a private local `NutriTrack/TeamMembers.local.tsv` file. The roster is not included in this public repository. Normal registration and password login work without it.
