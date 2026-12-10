# TCP networking integration checks

Run from the repository root:

```powershell
dotnet run --project NutriTrack.Networking.Tests/NutriTrack.Networking.Tests.csproj --configuration Release
```

This is a package-free .NET 8 console test executable. It exercises the production `NutriTrack.Networking` library over real loopback TCP sockets and temporary OS-assigned ports. It does not require SQL Server or a Windows Forms session. A failed check returns a non-zero process exit code.

The suite currently contains **22 integration checks**:

| Area | Coverage |
|---|---|
| Framing | Partial headers/bodies, consecutive frames, Unicode, invalid UTF-8, clean EOF, truncated frames and invalid lengths |
| Protocol validation | Malformed JSON, unsupported versions and unknown message kinds |
| Concurrent report traffic | Two clients send 60 reports while feedback and broadcasts are delivered; acknowledgements and recipients are checked |
| Multi-client isolation | Disconnect or malformed traffic from one client without disrupting another |
| Lifecycle | Stop, same-port restart, reconnect, pending handshake cancellation and disconnect during connect |
| Error recovery | Invalid report then valid report, occupied port, unavailable server, abrupt reset and retry |
| Concurrency regressions | 100 shutdown/send/EOF races and 50 new connections during broadcasts; Welcome must be first |
| Targeted sharing | Bidirectional private text and summaries, selected-recipient routing, observer isolation and forwarding acknowledgements |
| Validation and identity | Stale/offline recipient, reconnect with a new ID, self-send, overlong text, invalid summary and forged sender-field rejection |
| Targeted-message load | Two senders submit 200 messages concurrently to one recipient while a fourth client observes; delivery count, sender/recipient IDs, acknowledgements and isolation are checked |

The checks verify the shared production networking code. They do not verify Windows Forms rendering, SQL Server installation, login, database CRUD or firewall configuration; use `docs/DEMO_AND_TESTS.md` for those manual checks.
