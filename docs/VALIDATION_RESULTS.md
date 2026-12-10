# Validation results

## Published Windows CI — December 10, 2026

[GitHub Actions run #48490626709](https://github.com/marwan68/NutriTrack-CS312-Group21/actions/runs/48490626709) verified source commit `704373dab23aa8c1db3910812ad030ca79a10e74`.

| Check | Actual CI result |
| --- | --- |
| Release build — all five projects | Passed, 0 warnings, 0 errors |
| TCP integration checks | 18/18 passed |
| Report and Windows graphics checks | 23/23 passed, 0 skipped |
| Total automated checks | 41/41 passed |
| Interactive Windows Forms / live SQL Server | Manual validation required |

The published source has 137 tracked files including the retained team roster, with no generated build directories. The matching source package contains all five solution projects and all 48 referenced resource files.

## Historical packaged validation — December 7, 2026

The observations below describe the earlier pre-publication package and are retained for historical evidence.

## Observed results

| Check | Result | Scope |
|---|---|---|
| Complete solution, Release | **Passed: 0 warnings, 0 errors** | All five projects compiled. |
| Complete solution, Debug | **Passed: 0 warnings, 0 errors** | All five projects compiled, including Debug-only development code. |
| Real TCP integration suite | **18 / 18 checks passed** | Actual loopback sockets, server/client production implementation. |
| Report suite on Linux | **16 passed, 7 skipped** | Production CSV/XLSX export and cancellation code. |
| Windows graphics checks | **Not executed here** | Seven conditional PDF/HTML/PNG checks are included for Windows. |
| Windows Forms interaction | **Not executed here** | Requires Windows, window interaction, and the demonstration checklist. |
| SQL Server runtime / CRUD / query cancellation | **Not executed here** | Requires the configured SQL Server and real application login. |
| GitHub Actions | **Not run remotely** | A Windows workflow is included; no repository push was performed here. |
| GitHub publication / E-learning submission | **Not performed** | The real group repository URL and submitting student's ID were not supplied. |

Build environment: Linux, official .NET SDK **8.0.428**, Windows cross-targeting enabled. The complete-solution verification used a single MSBuild worker (`-m:1`). Compilation is evidence of source/build correctness, not a claim that the Windows desktop application was launched here.

Raw outputs are retained in:

- `validation/Release-Build.txt`
- `validation/Debug-Build.txt`
- `validation/Networking-Tests.txt`
- `validation/Report-Tests.txt`

Workspace paths in those logs are replaced with `<project>` / `<dotnet-sdk>` for readability. Test names, pass/skip results, commands, and exit codes are preserved.

## Network checks

The suite verifies:

- Partial TCP reads, consecutive frames, and UTF-8 text.
- Oversized, negative, and zero-length frame rejection before body allocation.
- Distinguishing truncated messages from clean EOF.
- Malformed JSON, unsupported versions, and invalid UTF-8 rejection.
- Two connected clients sending 60 report summaries while replies, individual feedback, and broadcasts are exchanged.
- Disconnecting one client without disrupting another.
- Server shutdown, release/reuse of the same port, and client reconnect.
- Input validation, occupied port, and unavailable server recovery.
- Cancellation/disconnection while a handshake is pending.
- Invalid report rejection followed by a successful valid report.
- Isolation of a malformed client from a healthy client.
- Abrupt client/server disconnections and cancellation of idle or incomplete reads.
- Cancellation before a send without unnecessarily losing an established session.
- 100 concurrent shutdown/send/EOF iterations.
- 50 arriving client connections while broadcasts run, verifying Welcome remains the first server frame.

Independent review identified two real concurrency bugs before packaging. Both were corrected and are covered by the final regression suite: disposing a cancellation source while another cleanup path calls Cancel, and allowing a broadcast to overtake the initial Welcome frame.

## Report checks

Tests use 20,000 **invented in-memory test records**, not private user data or fabricated runtime database results. They verify complete CSV/XLSX records, Unicode/quotation handling, formula-like text safety, actual monotonic progress, cancellation before/during work, temporary-file cleanup, preservation of existing destinations, restart, concurrent independent exports, XML/ZIP cancellation, snapshot cancellation, file-error propagation, and correct treatment of cancellation after a successful final commit.

The seven Windows-only checks use a smaller visual fixture and test PDF signatures/pages/images, HTML content/encoding/embedded chart, PNG signature/dimensions, and cancellation during PDF rendering. They are explicitly skipped on Linux. They must run successfully on Windows before claiming graphics-runtime validation.

## Configuration and packaging checks

- Both database setup scripts now use the same `NutriTrackDB` they create/document.
- The machine-specific database connection was replaced with a LocalDB default and `NUTRITRACK_CONNECTION_STRING` override.
- Original Designer files, resources, SQL operations, and report formats remain in the source package.
- The earlier package excluded the roster; the published repository retains the existing roster at the owner's request.
- Build products, `obj`, IDE caches, local settings, and the downloaded SDK are excluded from the deliverable.
- Source review found no `Thread.Sleep`, UI-blocking `.Wait()` / `.Result`, or disabled cross-thread checks in the submitted C# implementation.

## Before the course submission

Run `DEMO_AND_TESTS.md` on Windows against your database, including the earlier CRUD/search/chart functions. The source is already published. Confirm instructor access and generate the individually named repository-link text file. Do not claim the unexecuted checks above have passed.
