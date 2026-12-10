# Validation results

## Current revision

The current revision adds server-relayed client-to-client text and nutrition-summary sharing, updates the SQL Server default to LocalDB, and adds a concurrent targeted-message stress check. The new Windows CI run is triggered by the commit that publishes these changes.

**Do not treat the earlier CI result as validation of the new client-to-client code.** The earlier run tested the preceding source revision only.

| Check | Current revision status | What it covers |
|---|---|---|
| Debug build — all five projects | Pending Windows CI | Debug-only roster code and all project references |
| Release build — all five projects | Pending Windows CI | Release compilation of client, server, library and test executables |
| TCP integration suite — 22 checks | Pending Windows CI | Framing, concurrent clients, lifecycle, review workflow and targeted sharing |
| Report export suite — 23 checks | Pending Windows CI | CSV/XLSX, progress, cancellation, temporary files and Windows graphics |
| Interactive Windows Forms | Manual check required | Visual layout, UI responsiveness, login and navigation |
| Live SQL Server / CRUD | Manual check required | Database setup, account login, persistence, transactions and query behavior |
| Cross-computer networking | Manual check required | Firewall, LAN binding and address configuration |

This editing environment does not have the .NET SDK, SQL Server or Windows Forms runtime installed. The current source must therefore be compiled and executed by the Windows GitHub Actions runner before a pass result is recorded.

## Earlier baseline result (not the current feature revision)

[Earlier Windows CI run #48490626709](https://github.com/marwan68/NutriTrack-CS312-Group21/actions/runs/48490626709) verified source commit `704373dab23aa8c1db3910812ad030ca79a10e74`, before the client-to-client sharing update. It reported:

- Release build: 0 warnings and 0 errors.
- Networking integration checks: 18/18 passed.
- Report and Windows graphics checks: 23 passed, 0 skipped.

Those results are retained as historical baseline evidence only. The updated suite contains additional private-sharing and load tests; its outcome will be recorded after the new workflow completes.

## Current automated test design

### Networking

The current suite contains 22 package-free integration checks using real loopback TCP sockets. It covers:

- Partial reads, combined frames, UTF-8, invalid lengths, malformed JSON and unsupported protocol versions.
- Two simultaneous clients exchanging 60 report summaries while feedback and broadcasts are sent.
- Disconnect isolation, malformed-client isolation, occupied ports and unavailable servers.
- Handshake/connect cancellation, abrupt disconnects, graceful shutdown and same-port restart.
- 100 shutdown/send/EOF race iterations and 50 handshakes during broadcasts.
- Bidirectional targeted text and summary sharing, recipient isolation, stale/offline recipients, sender identity validation and invalid summaries.
- A targeted-message stress check: two senders concurrently submit 200 messages to one recipient while an unrelated observer remains connected.

### Reports

The report test executable uses 20,000 deterministic invented in-memory records. It checks complete CSV/XLSX output, Unicode and quoting, spreadsheet formula-injection protection, monotonic progress, cancellation before/during export, temporary-file cleanup, preservation of an existing destination, independent concurrent exports, and Windows graphics formats.

The Windows CI runner is required for the PDF/HTML/PNG graphics checks. Passing report tests does not prove that the full Windows Forms application or a live SQL Server database works on a particular student's machine.

## Manual acceptance checklist

Use `docs/DEMO_AND_TESTS.md` to verify:
- Database creation and schema verification.
- Register/login and user-specific meal, water, weight and goal CRUD.
- Dashboard, Analytics and Reports against known saved values.
- Report export formats and interactive cancellation.
- Review server feedback/broadcast and two-way client-to-client sharing.
- Disconnect, reconnect, stale recipient and three-client isolation behavior.

## Configuration and repository audit

- The application default is SQL Server LocalDB (`(localdb)\MSSQLLocalDB`).
- Other SQL Server instances are configured through `NUTRITRACK_CONNECTION_STRING`.
- The root `NutriTrack.sln` contains all five projects.
- Visual Studio `.csproj.user` files and the redundant nested solution are excluded.
- The existing Debug team roster remains included by the owner's request; it contains university IDs and is visible to repository readers.
- The course submission link file is included at the repository root.

See `docs/PROJECT_AUDIT.md` for the review scope and known limitations.
