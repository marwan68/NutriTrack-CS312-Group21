using System.Net;
using System.Net.Sockets;

namespace NutriTrack.Networking;

/// <summary>
/// Multi-client nutrition-review server. Events can run on worker threads; Windows
/// Forms subscribers must marshal control updates with InvokeRequired/BeginInvoke.
/// The core never holds its client-list lock while awaiting I/O or invoking UI code.
/// </summary>
public sealed class NutritionServer : IAsyncDisposable
{
    private readonly object sync = new();
    private readonly object clientNotificationSync = new();
    private readonly SemaphoreSlim lifecycle = new(1, 1);
    private readonly Dictionary<Guid, ConnectedPeer> clients = new();
    private readonly List<Task> clientTasks = new();
    private ServerRun? run;
    private bool disposed;

    public event Action<string>? Log;
    public event Action<IReadOnlyList<ClientInfo>>? ClientsChanged;
    public event Action<ReceivedNutritionSummary>? SummaryReceived;
    public event Action<bool>? RunningChanged;

    public bool IsRunning
    {
        get { lock (sync) return run is not null && !run.Token.IsCancellationRequested; }
    }

    public int Port
    {
        get { lock (sync) return run?.Port ?? 0; }
    }

    public IReadOnlyList<ClientInfo> GetClients()
    {
        lock (sync)
            return clients.Values.Select(p => p.Info).OrderBy(p => p.ConnectedAt).ToArray();
    }

    /// <summary>Port 0 selects an unused local port for automated integration tests.</summary>
    public async Task StartAsync(IPAddress address, int port, CancellationToken cancellationToken = default)
    {
        ArgumentNullException.ThrowIfNull(address);
        NetworkValidation.Port(port, allowAutomaticPort: true);
        await lifecycle.WaitAsync(cancellationToken).ConfigureAwait(false);
        try
        {
            ObjectDisposedException.ThrowIf(disposed, this);
            if (IsRunning) throw new InvalidOperationException("The server is already running.");
            if (run is not null) await StopCoreAsync().ConfigureAwait(false);
            cancellationToken.ThrowIfCancellationRequested();
            var next = new ServerRun(new TcpListener(address, port));
            try
            {
                next.Listener.Start();
                next.Port = ((IPEndPoint)next.Listener.LocalEndpoint).Port;
                lock (sync) run = next;
                next.AcceptTask = AcceptLoopAsync(next);
                Log?.Invoke($"Server started. Listening on {address}:{next.Port}.");
                RunningChanged?.Invoke(true);
            }
            catch
            {
                next.Cancellation.Cancel();
                next.Listener.Stop();
                next.Cancellation.Dispose();
                lock (sync) if (ReferenceEquals(run, next)) run = null;
                throw;
            }
        }
        finally { lifecycle.Release(); }
    }

    public async Task StopAsync()
    {
        await lifecycle.WaitAsync().ConfigureAwait(false);
        try { await StopCoreAsync().ConfigureAwait(false); }
        finally { lifecycle.Release(); }
    }

    private async Task StopCoreAsync()
    {
        ServerRun? current;
        ConnectedPeer[] snapshot;
        lock (sync)
        {
            current = run;
            snapshot = clients.Values.ToArray();
        }
        if (current is null) return;
        Log?.Invoke("Stopping the server and closing active connections...");
        current.Cancellation.Cancel();
        current.Listener.Stop();
        foreach (ConnectedPeer peer in snapshot) peer.Connection.Close();
        await current.AcceptTask.ConfigureAwait(false);
        // AcceptLoop has now exited, so no new handler can be added after this snapshot.
        Task[] handlers;
        lock (sync) handlers = clientTasks.ToArray();
        await Task.WhenAll(handlers).ConfigureAwait(false);
        lock (sync)
        {
            clients.Clear();
            clientTasks.Clear();
            if (ReferenceEquals(run, current)) run = null;
        }
        current.Cancellation.Dispose();
        NotifyClientsChanged();
        RunningChanged?.Invoke(false);
        Log?.Invoke("Server stopped. Listening port and client connections released.");
    }

    private async Task AcceptLoopAsync(ServerRun current)
    {
        try
        {
            while (!current.Token.IsCancellationRequested)
            {
                TcpClient socket = await current.Listener.AcceptTcpClientAsync(current.Token).ConfigureAwait(false);
                if (current.Token.IsCancellationRequested)
                {
                    socket.Dispose();
                    break;
                }
                var peer = new ConnectedPeer(new PeerConnection(socket, current.Token));
                lock (sync) clients.Add(peer.Id, peer);
                Log?.Invoke($"Client connected: {peer.Info.RemoteEndpoint} ({peer.Id:N}).");
                NotifyClientsChanged();
                Task handler = HandleClientAsync(peer);
                lock (sync)
                {
                    clientTasks.RemoveAll(task => task.IsCompleted);
                    clientTasks.Add(handler);
                }
            }
        }
        catch (OperationCanceledException) when (current.Token.IsCancellationRequested)
        {
            Log?.Invoke("Pending client acceptance cancelled.");
        }
        catch (ObjectDisposedException) when (current.Token.IsCancellationRequested)
        {
            Log?.Invoke("TCP listener closed during shutdown.");
        }
        catch (SocketException) when (current.Token.IsCancellationRequested)
        {
            Log?.Invoke("TCP listener stopped during shutdown.");
        }
        catch (Exception ex)
        {
            Log?.Invoke($"Server listener error: {ex.Message}");
            current.Cancellation.Cancel();
            current.Listener.Stop();
            ConnectedPeer[] snapshot;
            lock (sync) snapshot = clients.Values.ToArray();
            foreach (ConnectedPeer peer in snapshot) peer.Connection.Close();
            RunningChanged?.Invoke(false);
        }
    }

    private async Task HandleClientAsync(ConnectedPeer peer)
    {
        try
        {
            using (var handshake = CancellationTokenSource.CreateLinkedTokenSource(peer.Connection.Token))
            {
                handshake.CancelAfter(TimeSpan.FromSeconds(10));
                NetworkMessage? hello = await MessageFraming.ReadAsync(peer.Connection.Stream, handshake.Token).ConfigureAwait(false);
                if (hello is null) return;
                if (hello.Kind != MessageKind.Hello)
                    throw new InvalidDataException("The first message must identify the client with Hello.");
                string displayName = NetworkValidation.DisplayName(hello.Text);
                await peer.Connection.SendAsync(new NetworkMessage
                {
                    Kind = MessageKind.Welcome,
                    RequestId = hello.RequestId,
                    ClientId = peer.Id,
                    Text = $"Connected as {displayName}. Send a saved nutrition report for review."
                }, handshake.Token).ConfigureAwait(false);
                // Welcome must be the first server frame. Only make this peer
                // eligible for broadcasts/feedback after that write completes.
                lock (sync)
                {
                    peer.Info = peer.Info with { DisplayName = displayName };
                    peer.Ready = true;
                }
                Log?.Invoke($"Client ready: {displayName}. Welcome message sent.");
                NotifyClientsChanged();
            }

            while (!peer.Connection.Token.IsCancellationRequested)
            {
                NetworkMessage? message = await MessageFraming.ReadAsync(peer.Connection.Stream, peer.Connection.Token).ConfigureAwait(false);
                if (message is null) break;
                if (message.Kind == MessageKind.RequestUsers)
                {
                    ShareRecipient[] users;
                    lock (sync)
                        users = clients.Values.Where(p => p.Ready && !p.Connection.IsClosed && p.Id != peer.Id)
                            .OrderBy(p => p.Info.DisplayName).Select(p => new ShareRecipient(p.Id, p.Info.DisplayName)).ToArray();
                    // Keep the roster within the existing framed-message size limit.
                    var roster = new NetworkMessage { Kind = MessageKind.UserList, ClientId = peer.Id,
                        RequestId = message.RequestId, Users = users };
                    try { MessageFraming.Encode(roster); }
                    catch (ArgumentException)
                    {
                        await SendPeerErrorAsync(peer, message, "Too many connected users to display.").ConfigureAwait(false);
                        continue;
                    }
                    await peer.Connection.SendAsync(roster).ConfigureAwait(false);
                    continue;
                }
                if (message.Kind is MessageKind.PrivateText or MessageKind.PrivateSummary)
                {
                    await ForwardPrivateAsync(peer, message).ConfigureAwait(false);
                    continue;
                }
                if (message.Kind != MessageKind.Summary || message.Summary is null)
                {
                    await peer.Connection.SendAsync(new NetworkMessage
                    {
                        Kind = MessageKind.Error,
                        RequestId = message.RequestId,
                        ClientId = peer.Id,
                        Text = "This server accepts saved nutrition-report summaries."
                    }).ConfigureAwait(false);
                    Log?.Invoke($"Unsupported request rejected from {peer.Info.DisplayName}.");
                    continue;
                }
                try
                {
                    message.Summary.Validate();
                }
                catch (ArgumentException ex)
                {
                    await peer.Connection.SendAsync(new NetworkMessage
                    {
                        Kind = MessageKind.Error,
                        RequestId = message.RequestId,
                        ClientId = peer.Id,
                        Text = ex.Message
                    }).ConfigureAwait(false);
                    Log?.Invoke($"Invalid report rejected from {peer.Info.DisplayName}: {ex.Message}");
                    continue;
                }
                // The connection's declared alias takes precedence over a report's label.
                NutritionSummary summary = message.Summary with { DisplayName = peer.Info.DisplayName };
                SummaryReceived?.Invoke(new ReceivedNutritionSummary(peer.Id, summary, DateTimeOffset.UtcNow));
                Log?.Invoke($"Report received from {peer.Info.DisplayName}: {summary.MealsLogged} meals, {summary.PeriodStart:yyyy-MM-dd} to {summary.PeriodEnd:yyyy-MM-dd}.");
                await peer.Connection.SendAsync(new NetworkMessage
                {
                    Kind = MessageKind.SummaryAccepted,
                    RequestId = message.RequestId,
                    ClientId = peer.Id,
                    Summary = summary,
                    Text = $"Report accepted: {summary.MealsLogged} meals across {summary.LoggedDays} logged days. Your report is available for review."
                }).ConfigureAwait(false);
                Log?.Invoke($"Report confirmation sent to {peer.Info.DisplayName}.");
            }
        }
        catch (OperationCanceledException) when (peer.Connection.Token.IsCancellationRequested)
        {
            Log?.Invoke($"Connection processing cancelled for {peer.Info.DisplayName}.");
        }
        catch (OperationCanceledException)
        {
            Log?.Invoke($"Client {peer.Info.RemoteEndpoint} did not complete its handshake before the timeout.");
        }
        catch (SocketException ex)
        {
            Log?.Invoke($"Socket error for {peer.Info.DisplayName}: {ex.Message}");
        }
        catch (IOException ex)
        {
            Log?.Invoke($"Network error for {peer.Info.DisplayName}: {ex.Message}");
        }
        catch (ObjectDisposedException) when (peer.Connection.Token.IsCancellationRequested)
        {
            Log?.Invoke($"Connection closed for {peer.Info.DisplayName}.");
        }
        catch (Exception ex)
        {
            Log?.Invoke($"Client processing failed for {peer.Info.DisplayName}: {ex.Message}");
        }
        finally
        {
            peer.Connection.Dispose();
            lock (sync) clients.Remove(peer.Id);
            NotifyClientsChanged();
            Log?.Invoke($"Client disconnected: {peer.Info.DisplayName} ({peer.Info.RemoteEndpoint}).");
        }
    }

    private static Task SendPeerErrorAsync(ConnectedPeer sender, NetworkMessage request, string error) =>
        sender.Connection.SendAsync(new NetworkMessage
        {
            Kind = MessageKind.Error, RequestId = request.RequestId, ClientId = sender.Id, Text = error
        });

    private async Task ForwardPrivateAsync(ConnectedPeer sender, NetworkMessage request)
    {
        ConnectedPeer? recipient;
        lock (sync)
        {
            clients.TryGetValue(request.RecipientId, out recipient);
            if (recipient is not { Ready: true } || recipient.Connection.IsClosed || recipient.Id == sender.Id)
                recipient = null;
        }
        if (recipient is null)
        {
            await SendPeerErrorAsync(sender, request, "Recipient is no longer available. Refresh the user list.").ConfigureAwait(false);
            return;
        }

        string text = string.Empty;
        NutritionSummary? summary = null;
        try
        {
            if (request.Kind == MessageKind.PrivateText)
                text = NetworkValidation.MessageText(request.Text);
            else
            {
                if (request.Summary is null) throw new ArgumentException("Load a saved summary first.");
                // Always derive the sender identity from the registered connection, not the request.
                summary = request.Summary with { DisplayName = sender.Info.DisplayName };
                summary.Validate();
            }
        }
        catch (ArgumentException ex)
        {
            await SendPeerErrorAsync(sender, request, ex.Message).ConfigureAwait(false);
            return;
        }

        try
        {
            await recipient.Connection.SendAsync(new NetworkMessage
            {
                Kind = request.Kind, RequestId = request.RequestId, ClientId = sender.Id,
                RecipientId = recipient.Id, SenderName = sender.Info.DisplayName, Text = text, Summary = summary
            }).ConfigureAwait(false);
        }
        catch (Exception ex) when (ex is IOException or SocketException or OperationCanceledException or ObjectDisposedException)
        {
            await SendPeerErrorAsync(sender, request, "Recipient disconnected or could not receive the data. Refresh users and retry.").ConfigureAwait(false);
            return;
        }
        // This confirms a successful server write, not that the recipient has read the message.
        await sender.Connection.SendAsync(new NetworkMessage
        {
            Kind = MessageKind.PrivateAccepted, RequestId = request.RequestId, ClientId = sender.Id,
            RecipientId = recipient.Id,
            Text = $"Forwarded {(summary is null ? "message" : "nutrition summary")} to {recipient.Info.DisplayName}."
        }).ConfigureAwait(false);
        Log?.Invoke($"Private data forwarded from {sender.Info.DisplayName} to {recipient.Info.DisplayName}.");
    }

    public async Task SendFeedbackAsync(Guid clientId, string text, CancellationToken cancellationToken = default)
    {
        text = NetworkValidation.MessageText(text);
        ConnectedPeer peer;
        lock (sync)
        {
            if (!clients.TryGetValue(clientId, out peer!) || !peer.Ready)
                throw new InvalidOperationException("Select a currently connected client before sending feedback.");
        }
        try
        {
            await peer.Connection.SendAsync(new NetworkMessage
            {
                Kind = MessageKind.Feedback, ClientId = peer.Id, Text = text
            }, cancellationToken).ConfigureAwait(false);
            Log?.Invoke($"Feedback sent to {peer.Info.DisplayName}.");
        }
        catch (Exception ex)
        {
            Log?.Invoke($"Feedback could not be sent to {peer.Info.DisplayName}: {ex.Message}");
            throw;
        }
    }

    public async Task BroadcastAsync(string text, CancellationToken cancellationToken = default)
    {
        text = NetworkValidation.MessageText(text);
        ConnectedPeer[] snapshot;
        lock (sync) snapshot = clients.Values.Where(peer => peer.Ready).ToArray();
        if (snapshot.Length == 0) throw new InvalidOperationException("There are no connected clients to receive a notice.");
        await Task.WhenAll(snapshot.Select(async peer =>
        {
            try
            {
                await peer.Connection.SendAsync(new NetworkMessage
                {
                    Kind = MessageKind.Notice, ClientId = peer.Id, Text = text
                }, cancellationToken).ConfigureAwait(false);
                Log?.Invoke($"Notice sent to {peer.Info.DisplayName}.");
            }
            catch (OperationCanceledException) when (cancellationToken.IsCancellationRequested)
            {
                Log?.Invoke("Notice broadcast cancelled.");
                throw;
            }
            catch (Exception ex)
            {
                peer.Connection.Close();
                Log?.Invoke($"Notice could not be sent to {peer.Info.DisplayName}: {ex.Message}");
            }
        })).ConfigureAwait(false);
    }

    private void NotifyClientsChanged()
    {
        // Serialize notifications as well as snapshots, preventing stale client lists
        // from being queued after newer ones by two simultaneous handler threads.
        lock (clientNotificationSync) ClientsChanged?.Invoke(GetClients());
    }

    public async ValueTask DisposeAsync()
    {
        await lifecycle.WaitAsync().ConfigureAwait(false);
        try
        {
            if (disposed) return;
            disposed = true;
            await StopCoreAsync().ConfigureAwait(false);
        }
        finally { lifecycle.Release(); }
    }

    private sealed class ConnectedPeer
    {
        internal ConnectedPeer(PeerConnection connection)
        {
            Connection = connection;
            Info = new ClientInfo(Id, "Connecting…", connection.Client.Client.RemoteEndPoint?.ToString() ?? "unknown", DateTimeOffset.UtcNow);
        }
        internal Guid Id { get; } = Guid.NewGuid();
        internal PeerConnection Connection { get; }
        internal ClientInfo Info { get; set; }
        internal bool Ready { get; set; }
    }

    private sealed class ServerRun
    {
        internal ServerRun(TcpListener listener)
        {
            Listener = listener;
            Token = Cancellation.Token;
        }
        internal TcpListener Listener { get; }
        internal CancellationTokenSource Cancellation { get; } = new();
        internal CancellationToken Token { get; }
        internal int Port { get; set; }
        internal Task AcceptTask { get; set; } = Task.CompletedTask;
    }
}
