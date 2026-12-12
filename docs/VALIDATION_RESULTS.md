# Validation results

## Current verified revision

**Windows GitHub Actions: PASSED**

[Windows GitHub Actions run on December 10, 2026](https://github.com/marwan68/NutriTrack-CS312-Group21/actions/runs/48626351834) verified repository commit [`7209d70`](https://github.com/marwan68/NutriTrack-CS312-Group21/commit/7209d7092fc3a3f790677460cae586e5753e3842). The actual job logs show two successful builds with zero warnings/errors, 22/22 networking checks and 23 report checks passed with zero skipped.

| Check | Result | Scope |
|---|---|---|
| Restore | Passed | Complete five-project solution |
| Debug build | **Passed — 0 warnings, 0 errors** | All five projects, including Debug-only team access |
| Release build | **Passed — 0 warnings, 0 errors** | All five projects |
| TCP integration suite | **22/22 passed** | Real loopback sockets, framing, lifecycle, multi-client and targeted sharing |
| Report export suite | **23 passed, 0 skipped** | Export, progress, cancellation and Windows graphics |
| Total automated checks | **45 passed, 0 failed, 0 skipped** | Two test executables |
| Interactive Windows Forms | Manual verification required | Layout, navigation, UI responsiveness and user workflows |
| Live SQL Server CRUD | Manual verification required | Local database setup, login, persistence and transaction behavior |
| Cross-computer networking | Manual verification required | Firewall and LAN configuration |

The first run of the new source revision exposed two nullable-reference warnings in the recipient-list selection loop. The loop was changed to use a type pattern before dereferencing the item. Run #4 rebuilt both configurations with zero compiler warnings and zero errors. After the documentation/evidence update, the final repository-head commit was rebuilt and retested in [Windows CI run #5](https://github.com/marwan68/NutriTrack-CS312-Group21/actions/runs/48574036843); it also completed successfully. No application source changed between runs #4 and #5.

## Networking test coverage

The 22 real-socket checks cover:

- Partial TCP reads, consecutive frames, Unicode, invalid UTF-8, invalid lengths, truncated frames, malformed JSON and unsupported protocol versions.
- Two clients sending 60 report summaries while individual feedback and broadcasts are exchanged.
- Disconnect isolation, malformed-client isolation, occupied ports and unavailable servers.
- Handshake/connect cancellation, abrupt disconnects, graceful shutdown and same-port restart.
- 100 shutdown/send/EOF race iterations and 50 new handshakes during broadcasts.
- Bidirectional targeted text and nutrition-summary sharing, selected-recipient isolation, stale/offline recipient handling, self-send rejection and forged-sender-field rejection.
- A targeted-message load check in which two senders submit 200 messages concurrently to one recipient while an unrelated fourth client observes. All 200 deliveries and acknowledgements passed, and the observer received none.

## Report test coverage

The 23 report checks use deterministic invented in-memory records, including a 20,000-row fixture. They cover CSV/XLSX output, Unicode and quoting, spreadsheet formula-injection protection, progress reporting, cancellation before/during work, temporary-file cleanup, preservation of an existing destination, independent concurrent exports, file errors, and PDF/HTML/PNG graphics behavior.

All 23 report checks ran on the Windows CI runner; none were skipped.

## Static source and packaging review

- The root solution contains all five project references; all referenced project files are present.
- Project, resource and props XML files parse successfully.
- All 48 referenced resource files are present.
- Relative Markdown links in the main guides resolve to repository files.
- No `bin`, `obj`, `.vs` or `.csproj.user` build/IDE artifacts are included.
- The redundant nested client-only solution is excluded; use the root `NutriTrack.sln`.
- The repository's portable SQL Server LocalDB default is retained. The uploaded archive's machine-specific `Server=MARAWAN` setting was not copied over. `NUTRITRACK_CONNECTION_STRING` remains the override.
- The private Debug roster and student-ID-bearing submission filename are intentionally excluded from the public repository by `.gitignore`; the course link file is created locally and submitted separately.

## What CI does not prove

The workflow compiles all projects and runs both automated test executables, but it does not launch the interactive application against a student's SQL Server instance. Run `docs/DEMO_AND_TESTS.md` on Windows to validate database setup, registration/login, user-scoped CRUD, charts, report screens, and the complete networking demonstration.

## Raw CI evidence

- `validation/Debug-Build.txt`
- `validation/Release-Build.txt`
- `validation/Networking-Tests.txt`
- `validation/Report-Tests.txt`

