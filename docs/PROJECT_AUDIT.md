# NutriTrack project audit

## Scope

Reviewed the latest uploaded project archive and the published GitHub repository. The audit covers the five-project solution, project references, database configuration, resource inclusion, TCP protocol/client/server, report export code, integration tests, documentation and packaging.

The application source was built and tested by [Windows GitHub Actions run #4](https://github.com/marwan68/NutriTrack-CS312-Group21/actions/runs/48573183658). The final documentation commit was also rebuilt and retested successfully by [run #5](https://github.com/marwan68/NutriTrack-CS312-Group21/actions/runs/48574036843); the application source was unchanged.

## Solution inventory

| Project | Responsibility |
|---|---|
| `NutriTrack` | Windows Forms application, ADO.NET database layer, meal/water/weight tracking, analytics and reports |
| `NutriTrack.Server` | Windows Forms TCP review server |
| `NutriTrack.Networking` | Shared .NET 8 TCP client/server, framing, validation and message models |
| `NutriTrack.Networking.Tests` | Package-free real-socket integration executable |
| `NutriTrack.Report.Tests` | Report export and Windows graphics test executable |

The root `NutriTrack.sln` is the complete solution. The redundant nested solution and machine-specific `.csproj.user` file are excluded.

## Findings and fixes

1. **SQL Server portability:** the uploaded ZIP contained a machine-specific `Server=MARAWAN` default, inconsistent with its own setup guide. The repository's existing `(localdb)\\MSSQLLocalDB` default was retained, and the environment-variable override is documented.
2. **Nullable recipient lookup:** the first Windows CI run identified two nullable warnings in the recipient ComboBox lookup. The lookup now uses an `is ShareRecipient item` pattern before reading `Id`. The final Debug and Release builds both report zero warnings and zero errors.
3. **Targeted-sharing test depth:** added a 200-message concurrent routing stress test with two senders, one intended recipient and an unrelated observer.
4. **Documentation consistency:** the README, quick start, protocol guide, implementation explanation, requirements matrix, demo checklist, team-access guide and validation record describe the client-to-client feature, LocalDB setup and the course submission workflow.
5. **Public repository privacy:** removed the tracked team roster and the student-ID-bearing submission filename from the public tree. Both are local-only; `.gitignore` excludes them. The course link file is generated locally and submitted separately.

## Verified automated results

| Test | Result |
|---|---|
| Debug build — five projects | Passed, 0 warnings, 0 errors |
| Release build — five projects | Passed, 0 warnings, 0 errors |
| TCP integration checks | 22/22 passed |
| Report export and Windows graphics checks | 23/23 passed, 0 skipped |
| **Total** | **45 passed, 0 failed, 0 skipped** |

The stress test forwards 200 messages concurrently from two senders to one recipient. The unrelated observer receives no targeted messages.

## Static checks

- All five solution project references resolve.
- All eight `.csproj`, `.resx` and `.props` XML files parse.
- All 48 referenced resources exist.
- Main README and documentation relative links resolve.
- No `bin`, `obj`, `.vs` or `.csproj.user` artifacts are included.
- The private Debug roster and student-ID-bearing submission filename are excluded by `.gitignore` and are not tracked.

## Known limitations

- The TCP protocol has no TLS encryption or authenticated network identity.
- Targeted messages are routed to one active connection; "private" does not mean encrypted or authenticated.
- Both clients must be online. There is no offline queue, durable chat history or read receipt.
- Review history is kept in server memory for the current session.
- Debug Team Access requires a private local roster that is intentionally not included in the public repository. Normal registration and password login work without it; the feature is not secure production authentication.
- The Forgot Password screen is a placeholder; no email reset service is implemented.
- CI does not exercise interactive Windows Forms behavior or a live SQL Server database.

## Required manual acceptance

Run `docs/DEMO_AND_TESTS.md` on Windows. Verify database creation, registration/login, user-scoped CRUD persistence, dashboard/analytics, report exports and cancellation, two-way client sharing, observer isolation, disconnect/reconnect, reviewer feedback and broadcasts.
