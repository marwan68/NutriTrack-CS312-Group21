# NutriTrack nutrition review protocol

The Windows Forms NutriTrack client sends a snapshot of a saved report to the review server. The server acknowledges each report, displays it for review, and can return individual feedback or a notice to every connected client. Report sharing does not change the client's database records.

## Projects and ownership

- `NutriTrack.Networking` is the shared, platform-independent .NET 8 library.
- `NutriTrack` supplies the client interface and builds summaries from its report data.
- `NutriTrack.Server` supplies the server interface.
- `NutriTrack.Networking.Tests` exercises this exact shared networking implementation using real loopback TCP sockets.

There are no additional NuGet packages in the shared library or the network test executable. Both graphical applications reference this library, so the tests do not exercise a separate imitation of the network code.

## Endpoint and framing

Use `127.0.0.1:5050` for a demonstration on one computer. The graphical server can choose another listening address and port. Core server port `0` asks the operating system for an unused port and is intended for automated tests.

Each message contains:

1. Four bytes containing the body length as a signed, big-endian integer.
2. Exactly that number of bytes containing one UTF-8 JSON object.

Bodies must be between 1 and 65,536 bytes. `MessageFraming.ReadAsync` reads until the whole header and body arrive; it does not assume one TCP read equals one message. It also handles several messages arriving together. Invalid lengths are rejected before a body allocation. Invalid UTF-8, invalid JSON, unsupported protocol versions, and unknown message kinds are rejected. EOF before a header starts is a normal disconnect; EOF halfway through a header or body is a truncated-frame error.

The envelope contains `version` (currently `1`), `kind`, `requestId`, `clientId`, `text`, optional `summary`, `recipientId`, `senderName`, optional `users`, and `sentAt`. Request identifiers are GUIDs. Reply messages reuse the corresponding request identifier. The server assigns a distinct connection identifier; it is not an authenticated user identity.

| Kind | Direction | Purpose |
|---|---|---|
| `Hello` | Client → server | Declare a display name or alias. |
| `Welcome` | Server → client | Acknowledge the handshake and provide the connection identifier. |
| `Summary` | Client → server | Send a saved nutrition-report summary. |
| `SummaryAccepted` | Server → client | Confirm receipt and return the accepted summary. |
| `Feedback` | Server → one client | Send reviewer feedback to the selected active connection. |
| `Notice` | Server → connected clients | Send a nutrition-review notice to all ready connections. |
| `Error` | Server → client | Explain a rejected application request or invalid report. |
| `RequestUsers` | Client → server | Ask for currently ready peers, excluding self. |
| `UserList` | Server → requesting client | Return connection IDs and aliases only. |
| `PrivateText` | Client → server → selected client | Relay private text to the specified recipient connection. |
| `PrivateSummary` | Client → server → selected client | Relay validated nutrition totals without adding them to the review desk. |
| `PrivateAccepted` | Server → sending client | Confirm the server wrote the private frame to the recipient socket; not a read receipt. |

Use the updated server and both updated clients together. Private requests carry `recipientId`; the server ignores claimed sender identity and derives it from the registered connection. The roster is loaded on connection and manually refreshed. Recipient IDs change on reconnection, and a stale ID results in an error rather than delivery to a different user. No offline delivery or message persistence is provided. Private means targeted delivery, not encryption or authenticated identity.

`Welcome` is always the first server message. The server makes a connection eligible for feedback and broadcasts only after that message has been written. A connection remains open for repeated reports, replies, feedback, and notices. A malformed frame closes only the offending connection; an invalid report receives an error and the connection can continue.

## Report fields

`NutritionSummary` contains the display name, period start and end dates, meal count, number of logged meal days, total calories, average calories per logged day, calorie goal, and total logged water in millilitres. The client uses the connection's selected alias when sending, and the server uses the same connection alias when displaying the report. Passwords, email addresses, photos, database credentials, and detailed meal records are not part of this message.

Names must have 1–80 characters without control characters. Feedback and notices must have 1–4,096 characters. Report validation rejects reversed/oversized date ranges, negative values, a nonpositive calorie goal, and inconsistent meal/day counts. Reports with no meal days may still contain water records.

## Concurrency and lifecycle

The server uses `AcceptTcpClientAsync` and one independent asynchronous receive task per TCP connection. A `lock` protects the actual connected-client dictionary. Public snapshots copy the dictionary while holding that lock. Network I/O and UI callbacks run outside the dictionary lock.

Each connection has a `SemaphoreSlim` write gate. Report acknowledgements, feedback, and broadcasts cannot interleave their frames. If a write fails or is cancelled after starting, that connection is closed because a partial frame may already have been sent. Cancellation while waiting to start a write leaves the connection intact.

Connect, handshake, and send operations have a ten-second timeout. Continuous receive loops wait asynchronously until data arrives, cancellation is requested, or the peer disconnects. An idle connected client is allowed to remain connected; there is no heartbeat protocol.

`StopAsync` cancels the listener and connection lifetimes, closes sockets, awaits the accept task and all client handlers, clears the client list, and releases the port. `DisconnectAsync` cancels a pending connection attempt or active receive loop and waits for cleanup. Start and stop operations are serialized, as are connect and disconnect operations. Both classes implement `IAsyncDisposable`; the forms await disposal when closing.

All networking events may run on a worker thread. Forms marshal updates through their UI helper using `InvokeRequired` and `BeginInvoke`. The networking library never accesses a Windows Forms control.

## Intended demonstration scope

This is the course project's TCP teaching module, configured for loopback by default. It does not implement TLS, authenticated reviewer accounts, authorization, or durable storage of review messages. Use aliases and demonstration records when showing the module. The normal NutriTrack database login continues to protect access to local application data; it does not authenticate a network peer.
