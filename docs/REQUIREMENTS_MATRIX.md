# Assignment requirements mapped to the implementation

This maps the 25 numbered requirements in the supplied assignment message to source and demonstrations. It is a code coverage map, **not a claim that every Windows/SQL runtime check has already been observed**. Actual verification is recorded separately in `VALIDATION_RESULTS.md`.

| No. | Requirement | Implementation | Demonstration / evidence |
|---|---|---|---|
| 1 | Multithreading and background operations | `ReportsForm.cs`, `ReportExport.cs` use `Task.Run` for actual snapshot formatting and export work. | Generate/export a report while moving the window; the worker processes real saved records. |
| 2 | Asynchronous programming | `GetReportDataAsync`, report event handlers, `SaveAsync`, and shared network methods use `async`, `await`, and `Task`. | SQL and socket waits yield; CPU-heavy export is on the worker pool. |
| 3 | Responsive Windows Forms GUI | `ReportsForm`, `NutritionConnectForm`, `ServerForm` await work and restore controls in cleanup. | Move windows during reports, waiting for clients, receiving messages, and cancellation. |
| 4 | Thread-safe GUI updates | `Progress<ReportProgress>` on the UI context; guarded `InvokeRequired`/`BeginInvoke` in both network forms. | Progress, status, clients, and messages update without direct worker-control access. |
| 5 | Real progress reporting | `ReportProgress`, repository read activity, snapshot row counts, `ReportExport.ExportWork`, progress bar and labels. | Unknown SQL totals use activity indication; known processing uses completed work counts. |
| 6 | Background cancellation | Report CTS/token, query cancellation, per-row export checks, temporary-file cleanup. | Cancel, observe Cancelled state, restart, confirm prior destination preserved. |
| 7 | Synchronization / race prevention | `NutritionServer` locks the real client registry; `NutritionClient` protects session state; per-peer async send gates. | Concurrent clients and simultaneous replies/broadcasts preserve collection and stream integrity. |
| 8 | Background exception handling | Report `try/catch/finally`, separate cancellation handling, explicit cleanup errors, restored controls. | Fail an export or cancel processing, then retry successfully. |
| 9 | Integrated client/server architecture | `NutriTrack` client + `NutriTrack.Server`, sharing `NutriTrack.Networking`. | Send saved SQL report data to the running review server. |
| 10 | TCP/IP communication | `TcpClient`, `TcpListener`, configurable address/port, default `127.0.0.1:5050`. | Establish a real local socket session; optionally demonstrate trusted LAN. |
| 11 | TCP server implementation | `NutritionServer.StartAsync`, accept loop, per-client receive loops, `StopAsync`. | Start/listen, accept, receive summaries, reply, stop. |
| 12 | TCP client implementation | `NutritionClient.ConnectAsync`, `GetStream`, summary send, disconnect/reconnect. | Connect from the client GUI, send, disconnect, and reconnect. |
| 13 | NetworkStream / byte transmission | `MessageFraming` uses byte arrays, UTF-8 encoding/decoding and stream reads/writes. | Real summary and feedback bytes traverse the socket. |
| 14 | Bidirectional communication | Hello/welcome, summary/acknowledgement, feedback and notices. | Client sends; server acknowledges and sends further feedback. |
| 15 | Continuous framed communication | Persistent receive loops and four-byte length-prefixed JSON framing. | Send several summaries on one session; fragmentation/coalescing tests cover framing. |
| 16 | Asynchronous networking | Async accept/connect/read/write and independently awaited client handlers. | Listener and clients wait without blocking the Windows Forms thread. |
| 17 | At least two simultaneous clients | Independent sessions in the shared multi-client server. | Two clients send and receive; disconnect one while the other remains usable. |
| 18 | Safe connected-client collection | Lock-protected add/remove/snapshots; per-peer `SemaphoreSlim` for writes. | Live client count and concurrent message tests. |
| 19 | Meaningful server response / broadcast | Summary acknowledgement, selected-client feedback, broadcast notices. | Review submitted nutrition totals, send feedback, then broadcast. |
| 20 | Windows Forms server and client GUIs | `ServerForm.cs` and `NutritionConnectForm.cs`, with actual operation handlers. | Use address/port, connect/start/stop, data controls, history, and status. |
| 21 | Thread-safe network GUI updates | UI dispatch methods marshal network events using `BeginInvoke`; disposed-form guards. | Receiving/background events update all displays safely. |
| 22 | Network status and logs | Bounded visible activity histories, connection/listener states, send/receive/error messages. | Observe real connect, traffic, disconnect, and error events. |
| 23 | Graceful network lifecycle | Cancellation sources, stream/socket close/disposal, listener stop, awaited receive/accept tasks. | Stop with clients attached; close during activity; restart and reconnect. |
| 24 | Network validation | Host/port/name/message/summary validation; active-state checks and state-dependent buttons. | Empty/invalid input and disconnected sends give feedback without crashing. |
| 25 | Network exception handling | Explicit socket/I/O/cancellation handling, protocol validation, cleanup, and UI recovery. | Closed server, occupied port, malformed frame, abrupt peer disconnect, retry. |

## Existing project components retained

| Existing requirement | Location / workflow |
|---|---|
| Windows Forms controls and events | Original `Forms` and their Designer files remain. |
| GDI+ graphics | `DynamicChart.cs`, `ReportTrend.cs`, `RoundedProgressBar.cs`, existing resources. |
| Database design | `Database/Setup` creates Users, UserGoals, MealTypes, Meals, WeightRecords, WaterRecords. |
| ADO.NET | `DatabaseConnection`, `NutriTrackRepository`, SQL client package. |
| CRUD | Account/profile, meals, weight, water and goal operations remain. |
| Search/filter/data binding | Manage Meals and its bound DataGridView. |
| Transactions | Existing registration/profile transactions; consistent async report reads. |
| Reports/statistics/charts | Existing data-derived summaries and all five export formats. |
| Validation and error handling | Existing validation and database error helpers, plus new operation-specific handling. |

## Why there is no unnecessary raw Thread

The assignment says to create a `Thread` **where appropriate**. Here, `Task.Run` supplies worker-pool threads for finite CPU-bound report work, while asynchronous database/network APIs handle I/O without occupying a thread solely to wait. A dedicated raw thread would not add a needed feature. The code still demonstrates real background execution, UI-thread separation, synchronization, progress, and cancellation.


## Additional client-to-client communication feature

The uploaded revision adds targeted client-to-client sharing on top of the original 25 networking requirements. These are implementation-specific additions, not a change to the original assignment numbering.

| Capability | Implementation | Verification |
|---|---|---|
| Connected-user discovery | `RequestUsers` / `UserList` message kinds; server returns ready peers except the requester. | Refresh the list from two or more connected clients. |
| Targeted text messages | `PrivateText` carries a recipient connection GUID and validated text. | Send A→B and B→A; a third observer receives no private frame. |
| Targeted nutrition summaries | `PrivateSummary` carries a validated `NutritionSummary`; server replaces the claimed sender display name with the active connection alias. | Share a saved summary; confirm it does not enter the review panel. |
| Forwarding acknowledgement | `PrivateAccepted` confirms the server successfully wrote to the recipient socket. | Confirm the sender sees a forwarding confirmation; it is not a read receipt. |
| Stale-recipient handling | Server verifies the recipient is still ready and rejects missing/disconnected/self recipients. | Disconnect a recipient, try the stale ID, refresh and reconnect. |
| Identity field handling | Server derives sender ID and alias from the accepted connection rather than request fields. | Raw integration test attempts forged sender fields. |
| Load and isolation | Per-peer write serialization prevents frame interleaving across concurrent senders. | Stress test sends 200 messages from two senders to one recipient while an observer is connected. |

The feature is server-relayed, not a direct peer-to-peer socket. The connection alias is not authenticated against a database account, and TCP is not encrypted. See `NutriTrack.Networking/PROTOCOL.md` and `docs/CLIENT_TO_CLIENT.md`.
