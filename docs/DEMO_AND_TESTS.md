# Demonstration and tests

Use **test accounts and invented records**. Record your own observed results. This checklist is not pre-filled as passed: the actual Windows forms and your SQL database have to be exercised on your computer.

## 1. Prepare

1. Build the top-level solution in Release.
2. Run the database setup and verification scripts on the instance configured for NutriTrack.
3. Register two ordinary test accounts. Do not use the seeded account with a null password.
4. Add a few meals with known calorie totals, plus water and weight records. For example, add two meals of 400 and 600 kcal on one day. That day's saved total should be 1,000 kcal.
5. Launch one server and two client processes. `Start-Demo.ps1` can build and launch these windows.

## 2. Show the integrated networking feature

1. In the server, use `127.0.0.1:5050` and click **Start server**. Confirm the log reports listening.
2. In each client, log in and open **Dashboard → Nutrition Connect**. Choose distinguishable display names and connect to the same endpoint.
3. Confirm the server shows **two actual connections** with different client IDs.
4. In client A, select 7/30/90 days, choose **Load saved summary**, and inspect the preview.
5. Compare the preview with that user's saved Reports totals; then choose **Send summary for review**.
6. Confirm the server shows that summary and client A receives **Summary accepted**.
7. Repeat with client B. Send several summaries without disconnecting either client.
8. Select A on the server, enter a specific comment about A's submitted report, and choose **Send to selected client**. Check A receives it and B does not.
9. Send a **Broadcast notice** and check both clients receive it. Check activity logs for any failed recipient.
10. Disconnect A. Confirm A disappears from the server's client list while B can still send and receive.
11. Reconnect A. Its new connection should appear and work.
12. Stop the server with both clients connected. Both clients should detect disconnection, the list should clear, and the server should release the port.
13. Restart the server on the same port and reconnect both clients.

During the demonstration, move and resize both network windows. Waiting for connections, incoming data, and replies should not freeze the interface. Reports are loaded through the database; networking is not a standalone echo demonstration or fabricated local data exchange.

## 3. Demonstrate background work, progress, and cancellation

1. Open **Reports**. It starts an asynchronous read of the signed-in user's records.
2. Observe status/activity while reading SQL data and completed-work progress during snapshot preparation.
3. After completion, export CSV and XLSX. Open the files and compare totals and details to the displayed report.
4. Export PDF, HTML, and PNG on Windows; verify text, tables, charts, page content, and file opening.
5. Move the window during export. Controls that remain available should respond.
6. During a sufficiently large export, click **Cancel**. Confirm a Cancelled status and restored controls.
7. If exporting over an existing file, confirm cancellation preserves that original file. Confirm no temporary `.tmp` output remains in the destination folder.
8. Export again successfully. Also cancel a report reload, then press **Reload** to start again.
9. Navigate away, log out, or close during work. Active work should be cancelled and awaited before leaving; the next session must not receive results from the previous user.

Small real datasets can finish before you can click Cancel. No deliberate sleep or fake progress was added. For an interactive cancellation demonstration, use a dedicated test account with a large set of invented records. The report console suite creates a separate 20,000-row in-memory fixture and reliably checks cancellation without changing anyone's SQL data. That fixture is a test, not the application's source of report data.

## 4. Negative cases and recovery

| Check | Expected result |
|---|---|
| Connect before the server is started | A connection error, no crash, Connect becomes available again. |
| Wrong hostname or closed port | Clear error or bounded connection timeout; cancellation works. |
| Empty address, name, or feedback | Validation message before attempting the relevant operation. |
| Out-of-range port | Numeric control limits valid values; core methods also validate. |
| Start a second listener on the same endpoint | Port-in-use error; the first server keeps running. |
| Try to send before connecting/loading | Send controls remain unavailable and the core rejects an invalid state. |
| Terminate one client process | Server removes that peer; other clients stay functional. |
| Terminate the server process | Clients detect EOF/socket error and become reconnectable. |
| Stop/close while sending | Cancellation/cleanup complete without unhandled exceptions. |
| Connect another client during a broadcast | Welcome/handshake completes before notices are sent to that peer. |
| Database unavailable | Error displayed, loading state cleared, retry possible after configuration is fixed. |
| Export to an unwritable or unavailable destination | File error displayed, controls restored, old destination preserved if commit never occurred. |

## 5. Preserve the earlier database features

- Register, log in, and reject an incorrect password.
- Add, display, edit, delete, search, and filter meals.
- Verify all user-owned reads/updates are scoped to the signed-in user.
- Add water and dated weight records; change profile and goals.
- Navigate away and back, then restart the application to verify persistence.
- Verify Manage Meals DataGridView binding and sorting/filtering behavior.
- Compare dashboard totals, analytics, charts, and Reports with known saved values.
- Review the existing transaction demonstrations if required by the earlier assignment.

The private development roster is excluded from this package. Normal registration and password login do not need that file.

## 6. Automated tests

From the solution folder:

```powershell
dotnet build .\NutriTrack.sln -c Release
dotnet run --project .\NutriTrack.Networking.Tests\NutriTrack.Networking.Tests.csproj -c Release --no-build
dotnet run --project .\NutriTrack.Report.Tests\NutriTrack.Report.Tests.csproj -c Release --no-build
```

The networking suite opens real loopback sockets. It includes multi-client messages, UTF-8, framing, malformed input, concurrent replies/broadcasts, shutdown, reconnect, and the identified lifecycle races.

The report suite exercises production export code. CSV/XLSX tests run on Linux or Windows. PDF/HTML/PNG rendering tests run **only on Windows** and explicitly show as skipped elsewhere. Passing these does not substitute for the interactive forms and SQL checks above.

A Windows GitHub Actions workflow is included. It runs only after this source is pushed to a repository where Actions is enabled; including the workflow is not evidence that a remote run has already happened.

## 7. Finish the individual submission

Check the complete repository is visible to the instructor. Run `Create-SubmissionFile.ps1` with your real student ID and the exact group repository URL. Inspect the created file: it should contain the URL and be named `CS312_Group21_YourStudentID_Multithreading_Network.txt`.

Each member uploads their own text file. The supplied message says the deadline is **Thursday, December 10, 2026, at 3:00 PM**. It does not specify a time zone; follow E-learning's displayed deadline.
