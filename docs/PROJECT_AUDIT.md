# NutriTrack project audit

## Scope

This audit is based on the latest uploaded `NutriTrack-CS312-Group21` source archive and the repository tree. It reviews the five-project solution, project references, SQL configuration, resource inclusion, TCP protocol/client/server code, report-export implementation, tests, documentation and packaging.

It is not a substitute for running the application against a real SQL Server database or manually exercising Windows Forms screens.

## Solution inventory

| Project | Responsibility |
|---|---|
| `NutriTrack` | Main Windows Forms application, ADO.NET database layer, meal/water/weight tracking, analytics and reports |
| `NutriTrack.Server` | Windows Forms interface for the TCP review server |
| `NutriTrack.Networking` | Shared .NET 8 TCP client/server, framing, validation and message models |
| `NutriTrack.Networking.Tests` | Package-free real-socket integration executable |
| `NutriTrack.Report.Tests` | Report export and Windows graphics test executable |

The root `NutriTrack.sln` is the solution to open. The redundant nested `NutriTrack/NutriTrack.sln` and machine-specific `NutriTrack.csproj.user` file are not part of the final repository.

## Code and configuration findings

### Fixed during this revision

1. **Machine-specific SQL Server default:** the uploaded archive contained `Server=MARAWAN`, while the setup guide documented LocalDB. The application default has been aligned to `(localdb)\MSSQLLocalDB`; `NUTRITRACK_CONNECTION_STRING` remains the override for SQL Server Express or another instance.
2. **Outdated documentation:** the guides now describe targeted client-to-client messages and nutrition-summary sharing, the included Debug roster, the root solution, the correct repository URL and the current submission filename.
3. **Submission file ignore rule:** the repository ignores generated submission files generally but explicitly permits `CS312_Group21_200039159_Multithreading_Network.txt`.
4. **Targeted-message test depth:** an additional stress test sends 200 messages concurrently from two senders to one selected recipient while an unrelated client observes. It checks delivery count, sender/recipient identity, acknowledgements and recipient isolation.

### Reviewed behavior

- Message framing uses a four-byte big-endian length and bounded UTF-8 JSON payloads.
- The server keeps independent client sessions and serializes writes per connection.
- The server rejects stale recipients and derives sender identity from the accepted connection rather than the message's claimed sender fields.
- Report work uses asynchronous I/O, worker-pool processing, progress and cooperative cancellation.
- Report exports use temporary files so cancellation does not leave partial output replacing the target.
- The TCP display name is a client-supplied alias, not a verified database identity.

## Automated verification

The updated GitHub Actions workflow builds all five projects in Debug and Release, then runs the networking and report test executables on Windows. The current revision's results are recorded in `docs/VALIDATION_RESULTS.md` only after that workflow completes.

This environment does not include the .NET SDK or Windows Forms runtime, so no local build or GUI execution is claimed.

## Known limitations

- The TCP protocol has no TLS encryption or authenticated network identity.
- Targeted delivery is not secure private messaging; both clients must be online.
- There is no offline queue, durable chat history or read receipt.
- The review server keeps its session state in memory.
- The Debug Team Access roster is included at the owner's request and contains university IDs. It is public in this repository and is not secure authentication.
- The Forgot Password screen is a placeholder; no email reset flow is implemented.
- CI does not connect to a student's local SQL Server or test interactive UI behavior.

## Required manual acceptance

Run the steps in `docs/DEMO_AND_TESTS.md` on Windows. In particular, verify database setup, normal account login, per-user CRUD persistence, all report formats, targeted sharing between two accounts, observer isolation, disconnect/reconnect, and the reviewer feedback/broadcast workflow.
