# Network integration checks

Run from the solution directory:

```powershell
dotnet run --project NutriTrack.Networking.Tests
```

The executable requires the .NET 8 SDK, uses no third-party test packages, and returns a nonzero exit code if any check fails. Tests use real TCP sockets on loopback and temporary operating-system-assigned ports. They do not require SQL Server or a Windows Forms session.

The current suite contains 18 checks:

| Area | What is exercised |
|---|---|
| Message framing | Partial headers and bodies, combined messages, Unicode, strict UTF-8, clean EOF, truncated frames, and invalid lengths/JSON/version/kind. |
| Multiple clients | Two clients exchange 60 report summaries while the server sends 20 individual feedback messages and 20 broadcasts. All acknowledgements and intended recipients are checked. |
| Isolation | One client disconnects or sends a malformed frame while another client continues submitting reports. |
| Lifecycle | Server stop, same-port restart, client reconnect, cancellation while awaiting a handshake, and disconnect during connect. |
| Error handling | Empty/invalid input, duplicate start/connect, occupied port, unavailable server, invalid report followed by valid report, and abrupt remote resets. |
| Pending operations | Server stop cancels an incomplete frame read and pending accept; pre-cancelled send leaves a healthy connection reusable. |
| Cleanup regression | 100 rounds race report sending, feedback, server stop, and client disconnect. |
| Handshake regression | 50 new connections arrive while an existing client receives a continuous sequence of broadcasts; each new client must receive `Welcome` first. |

These checks were run successfully in the preparation environment. They verify the shared networking implementation. They do not claim to verify Windows Forms rendering, manual window responsiveness, SQL Server installation, account login, or existing database CRUD. Use the main testing checklist for those Windows-specific checks.
