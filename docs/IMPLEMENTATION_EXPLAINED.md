# Explain the implementation during evaluation

## What problem does networking solve?

NutriTrack already stores the user's nutrition records. Nutrition Connect lets a user share a report summary with a review desk and receive feedback without leaving the application. The reviewer can serve more than one user and can broadcast a notice. The summary comes from the signed-in user's SQL records, so the network module is integrated with the actual project.

The server does not invent a meal history or change the user's database. Its feedback is written by the operator. Summaries and messages remain in memory for the current server session.

## Which code runs on the UI thread?

Button clicks, control changes, report display, and drawing controls run on the Windows Forms UI thread. That thread must keep handling the Windows message loop so that the form can move, paint, and respond.

Report file formatting/compression/rendering is CPU-bound or blocking file work, so `Task.Run` runs it on a worker-pool thread. SQL and sockets provide asynchronous I/O APIs: `await` allows the application to continue while the operation waits. `Task.Run` is not used simply to wrap every async socket call.

## What is the difference between async and multithreading here?

`async`/`await` lets a method pause without blocking its caller. It does not itself guarantee a new thread. `Task.Run` queues computation to a worker thread. This project uses both: asynchronous waits for database/network I/O and worker execution for report generation.

The assignment allows a raw `Thread` where useful, but this finite report workload fits `Task.Run`. A dedicated thread that waits for network bytes would add complexity without supplying a needed behavior.

## How are controls updated safely?

Reports create `Progress<ReportProgress>` on the UI thread. A worker calls its `Report` method; the supplied callback is posted to the captured UI context, where it changes the progress bar and status label.

Network events can arrive on worker threads. The forms check `InvokeRequired` and use `BeginInvoke` to queue control updates. They also check that the window handle still exists and the form is not closing. Cross-thread checking is never disabled.

## Is progress simulated?

No. While SQL query size is unknown, the UI uses an activity indicator and reports real result sets/rows read. Once work can be counted, the export counts completed rows and formatting/output steps. A small report may finish quickly. No `Thread.Sleep` or invented timer is used to stretch the operation.

## How does cancellation work?

Each operation owns a `CancellationTokenSource`. Cancel requests cancellation; it does not kill a thread. The SQL APIs receive the token, and report row/serialization loops check it cooperatively. `OperationCanceledException` is handled separately from unexpected failures, and `finally` restores control state and releases resources.

Exports write a temporary file in the destination folder. The destination changes only after generation succeeds and the last pre-commit cancellation check passes. Cancellation after that commit cannot undo a successful file save and is treated as completed work.

## How does TCP identify a complete message?

TCP is a byte stream. One `WriteAsync` is not guaranteed to correspond to one `ReadAsync`. `MessageFraming` therefore writes a four-byte big-endian byte length followed by UTF-8 JSON. Its receive code reads exactly that many bytes, continuing across partial reads. The next header starts the next message. Limits reject unreasonable lengths before allocating a huge body.

For example, a report might arrive as half its header, then the remainder of the header and some JSON, then the remaining JSON. The reader waits for the complete frame before parsing it. Several complete frames arriving together are processed separately by the same receive loop.

## How are two clients served at once?

The listener's accept loop awaits incoming clients and starts an independent asynchronous handler for each accepted connection. It then continues accepting more connections. Each connection has its own receive loop and cancellation lifetime. Closing one socket ends that client's work without ending another client's session.

The server maintains a real connected-client registry. A `lock` protects additions, removals, and snapshots. It does not hold that lock while waiting for network I/O. A snapshot can be safely used for broadcasting without enumerating a collection another handler is changing.

## Why is there also a SemaphoreSlim?

Two tasks can try to send through the same socket at once: a summary acknowledgement and a broadcast, for example. Without a per-connection write gate, header/body bytes from different messages could mix. The connection's `SemaphoreSlim` allows one complete frame write at a time. Different clients still have independent gates and can communicate concurrently.

The cleanup path is also serialized so a concurrent Close/Dispose cannot cancel an already-disposed cancellation source. A client becomes eligible for broadcast only after its Welcome frame has been sent, preserving handshake order.

## How is shutdown handled?

Client Disconnect cancels pending setup/receive activity, closes its socket, and waits for the receive task to finish. Server Stop cancels listening, calls listener Stop, closes clients, and waits for handlers. The GUI close handlers await cleanup before allowing the windows to close. Resources are then available for restart/reconnect.

EOF, socket errors, and malformed frames lead to connection cleanup and visible status/log messages. The connected-client display is refreshed from the current registry so a queued old event does not restore an obsolete list.

## How is report data kept consistent?

The UI captures the user ID and report dates before awaiting. The asynchronous report query uses a read transaction to keep its summary and detail result sets consistent. Its DataSet belongs to that operation. The worker then copies the scalar values it needs into a private export snapshot. Background work does not read or mutate `TrackingData` lists while another form could be changing them.

The original database remains authoritative. The network receives the reviewed totals, not a reference to the client's in-memory controls or cache.

## What has actually been verified?

See `VALIDATION_RESULTS.md` and the saved test logs. The Linux environment can compile Windows targets and execute the portable networking/CSV/XLSX tests. It cannot demonstrate actual Windows Forms interaction, a local SQL Server configuration, or Windows GDI rendering. Windows-only graphics checks are explicitly skipped on Linux and are ready to run on Windows. Do not present an unchecked manual checklist as completed evidence.


## How does targeted client-to-client sharing work?

Both clients connect to the same `NutritionServer`; there is no direct socket between the two clients. After the handshake, a client sends `RequestUsers`. The server snapshots its ready-connection registry and replies with `UserList`, excluding the requester. The UI lets the sender select a recipient by connection GUID.

A text request uses `PrivateText`; a saved report uses `PrivateSummary`. The server checks that the recipient is still active, validates the text or summary, and constructs a new outgoing message. It does not trust the request's `ClientId` or `SenderName`: those fields are set from the accepted sender connection. The server writes the frame only to the selected recipient's `PeerConnection`, then sends `PrivateAccepted` to the sender. That acknowledgement means the server completed its socket write, not that the recipient read the message.

The receiver checks that the message's `RecipientId` matches its own active connection ID before displaying it. Connection IDs are temporary and change after reconnecting, so a stale recipient selection is rejected and the client should refresh the list.

This is targeted routing, not secure private chat. The handshake alias is not authenticated against the SQL Server user account, and the TCP stream is not encrypted. There is no offline queue, persistent chat history, or read receipt. Use synthetic data and loopback for the course demonstration.
