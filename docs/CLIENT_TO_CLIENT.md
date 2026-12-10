# Client-to-client sharing — demonstration and verification

## What this feature does

The updated Nutrition Connect screen supports targeted messages and saved nutrition-summary sharing between two connected NutriTrack clients through the existing TCP server.

This is **server-relayed client-to-client messaging**, not a direct peer-to-peer socket connection:
- Each client connects to the same `NutriTrack.Server`.
- A client requests the current list of ready connections.
- It chooses one recipient and sends a text message or a previously loaded nutrition summary.
- The server validates the request and forwards it only to that active connection.
- The sender receives a forwarding acknowledgement. This confirms that the server wrote the frame to the recipient socket; it is not a read receipt.

The existing **Send summary for review**, reviewer feedback, and broadcast-notice features remain separate. A privately shared summary is not added to the review desk.

## Start the demonstration

1. Initialize SQL Server using `NutriTrack/Database/Setup/01_DatabaseDesign.sql` and `02_VerifyDesign.sql`. The application default is `(localdb)\MSSQLLocalDB`; see the root README for another instance.
2. Build the root `NutriTrack.sln` in Release.
3. Start `NutriTrack.Server` and click **Start server** at `127.0.0.1:5050`.
4. Start two NutriTrack client processes and sign in with two different test accounts.
5. Open **Dashboard → Nutrition Connect** in both clients and connect both to `127.0.0.1:5050`. Choose distinguishable display names.
6. In client A, click **Refresh users**, select client B in **Send to user**, type a message, and click **Send message**.
7. Confirm client B receives the message in its history and client A receives a forwarding confirmation.
8. In client A, select a period, click **Load saved summary**, review the preview, and click **Send summary to user**. Confirm client B receives the summary and sender alias.
9. Repeat in the opposite direction.
10. Confirm a third connected client does not receive either targeted message.
11. Separately test **Send summary for review**, reviewer feedback, and a server broadcast to verify the original review workflow still works.

## Negative and recovery checks

- Refresh the recipient list after another client disconnects. The stale connection ID must not be reused.
- Attempt to send to a disconnected recipient; the sender should receive an error and remain connected.
- Reconnect the recipient; it should receive a new connection ID and become selectable after refresh.
- Try to send to yourself and try a message longer than the 4,096-character protocol limit; the client API should reject invalid requests.
- Send an invalid summary using the raw integration test; the server should reject it without disconnecting a healthy sender.
- Send forged sender fields using the raw test client; the server should derive the sender alias and ID from the active connection rather than trusting those request fields.
- Close one client during traffic; the remaining clients should continue working.

## Automated coverage

`NutriTrack.Networking.Tests` uses real loopback TCP sockets and includes dedicated checks for bidirectional text/summary routing, recipient isolation, disconnected/reconnected recipients, invalid requests, sender identity, and concurrent targeted-message traffic. The stress check sends 200 messages from two senders to one recipient while a fourth client observes the connection; it verifies all messages and acknowledgements and checks that the observer receives none.

Run:

```powershell
dotnet run --project NutriTrack.Networking.Tests/NutriTrack.Networking.Tests.csproj -c Release
```

The test suite does not require SQL Server or a Windows Forms session.

## Scope and security

- Both sender and recipient must be connected at the same time. There is no offline queue, durable message history, or read receipt.
- The server routes by a temporary connection GUID. The display name is supplied during the TCP handshake and is **not authenticated** against the NutriTrack database.
- TCP traffic is not encrypted with TLS. Do not use real personal health data or expose the demo listener to untrusted networks.
- Use loopback for the course demonstration. A trusted private LAN may be used only when all participants understand the limitations and use synthetic data.


## Verified automated result

The targeted-sharing scenarios and 200-message load check passed in [Windows CI run #4](https://github.com/marwan68/NutriTrack-CS312-Group21/actions/runs/48573183658) for commit `5ff8f44`. The complete networking suite passed 22/22 checks. Manual UI interaction and real account/database behavior still require the Windows checklist above.
