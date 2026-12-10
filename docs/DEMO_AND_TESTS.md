# NutriTrack — demonstration and test checklist

Run this checklist on Windows with the database configured. Use synthetic records and test accounts.

## 1. Database and original application

1. Run `NutriTrack/Database/Setup/01_DatabaseDesign.sql` and `02_VerifyDesign.sql`.
2. Register two ordinary test accounts.
3. Add meals with known values (for example, 400 kcal and 600 kcal on one day), plus water and weight records.
4. Verify the dashboard totals match the saved records.
5. Add, view, edit, delete, search and filter meals.
6. Change profile/goals and confirm the changes persist.
7. Navigate away, return, restart the app and sign in again. Confirm records persist.
8. Compare Analytics and Reports to the known database values.
9. Run `NutriTrack/Database/VerifyPersistence.sql` after setting its test-account email parameter.

## 2. Review server and report submission

1. Start `NutriTrack.Server`; click **Start server** at `127.0.0.1:5050`.
2. Start two client processes, sign in to separate accounts, and open **Dashboard → Nutrition Connect**.
3. Connect both clients. Confirm the server lists two active connections with different connection IDs.
4. Load a 7-, 30- or 90-day saved summary in client A. Check the preview against the user's saved records.
5. Send the summary for review. Confirm the server receives it and the sender receives **Summary accepted**.
6. Repeat with client B.
7. Select client A on the server, send individual feedback, and confirm only A receives it.
8. Broadcast a notice and confirm all connected clients receive it.
9. Disconnect A. Confirm A is removed and B remains usable. Reconnect A and send another summary.

## 3. Targeted client-to-client sharing

1. Keep at least two clients connected to the same server.
2. In client A click **Refresh users** and select client B.
3. Send a text message. Confirm it appears in B's history and A receives a forwarding confirmation.
4. Load a saved summary in A and choose **Send summary to user**. Confirm B receives the summary and A remains connected.
5. Repeat in the opposite direction.
6. Connect a third observer client and verify it receives neither targeted message.
7. Disconnect B, refresh A's user list and try to send to B's old connection. Confirm the server rejects the stale recipient and A remains connected.
8. Reconnect B and refresh. Confirm B receives a new connection ID and becomes selectable.
9. Confirm private summaries do not appear in the server's review panel; submit a separate review summary to verify the two workflows remain distinct.

Detailed steps and protocol limitations: `docs/CLIENT_TO_CLIENT.md`.

## 4. Multithreading, progress and report export

1. Open **Reports** and observe the asynchronous database read.
2. Export CSV and XLSX; open both files and compare values with the on-screen report.
3. Export PDF, HTML and PNG on Windows. Check text, charts, pages and image dimensions.
4. Move and resize the window during an export; confirm the UI remains responsive.
5. Use a dedicated test account with a large set of invented records to demonstrate cancellation. Confirm controls recover and the previous destination file is preserved.
6. Confirm no temporary `.tmp` files remain after cancellation.
7. Export again successfully.
8. Cancel a report reload, navigate away or close the form during work, then verify the next session does not display the previous user's data.

Small datasets may finish too quickly for a manual cancellation demonstration. The report test executable uses a separate 20,000-row in-memory fixture and does not change SQL Server data.

## 5. Negative cases and recovery

| Scenario | Expected behavior |
|---|---|
| Server is not running | Client reports connection failure and can retry. |
| Invalid hostname or closed port | Clear error or bounded timeout; no frozen UI. |
| Empty/invalid display name or invalid port | Validation rejects the input. |
| Second server uses an occupied port | Startup fails; original server remains usable. |
| Send before connecting/loading | UI disables the action and the core API rejects invalid state. |
| Recipient disconnects before a targeted send | Server returns an error; sender remains connected. |
| Self-send or overlong private message | Client API rejects the request. |
| Malformed or invalid summary | Server rejects the request without taking down healthy peers. |
| One client terminates unexpectedly | Server removes that connection; other clients remain usable. |
| Server stops during traffic | Clients detect disconnect; server releases the port. |
| Database unavailable | Error is displayed, loading state clears and retry is possible after configuration is fixed. |
| Export destination is unavailable | Error is displayed and an existing destination is preserved if commit did not occur. |

## 6. Automated suites

Run from the repository root:

```powershell
dotnet restore NutriTrack.sln
dotnet build NutriTrack.sln -c Debug
dotnet build NutriTrack.sln -c Release
dotnet run --project NutriTrack.Networking.Tests/NutriTrack.Networking.Tests.csproj -c Release
dotnet run --project NutriTrack.Report.Tests/NutriTrack.Report.Tests.csproj -c Release
```

- Networking tests use real loopback TCP sockets, not a mock server.
- Report tests use deterministic, invented in-memory records, not a live user database.
- The Windows report suite includes graphics/export checks; Linux may skip Windows-only GDI+ checks.
- CI does not perform interactive form testing or connect to your local SQL Server.

## 7. Security and course demonstration

The TCP module is a teaching implementation without TLS or authenticated peers. The server display name is an alias supplied by the client; it is not verified against the SQL login. Targeted messages are routed to one active connection but are not encrypted. Do not use real health data or expose the listener to untrusted networks.

The Debug Team Access roster is included in the public repository at the owner's request and contains university IDs. Use normal registered accounts for Release/public demonstrations.
