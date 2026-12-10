using System.Net.Sockets;

namespace NutriTrack.Networking;

/// <summary>
/// A persistent, bidirectional nutrition-review connection. Events can run on worker
/// threads. One receive task reads every response and notice until disconnection.
/// </summary>
public sealed class NutritionClient : IAsyncDisposable
{
    private readonly object sync = new();
    private readonly SemaphoreSlim lifecycle = new(1, 1);
    private ClientSession? session;
    private CancellationTokenSource? connectingCancellation;
    private TcpClient? connectingSocket;
    private bool disposed;

    public event Action<string>? Log;
    public event Action<NetworkMessage>? MessageReceived;
    public event Action<bool>? ConnectionChanged;

    public bool IsConnected
    {
        get { lock (sync) return session is { Connected: true } && !session.Connection.IsClosed; }
    }

    public Guid ClientId
    {
        get { lock (sync) return session?.Id ?? Guid.Empty; }
    }

    public async Task ConnectAsync(string host, int port, string displayName, CancellationToken cancellationToken = default)
    {
        if (string.IsNullOrWhiteSpace(host) || host.Trim().Length > 253 || host.Any(char.IsWhiteSpace))
            throw new ArgumentException("Enter a server IP address or hostname without spaces.", nameof(host));
        NetworkValidation.Port(port);
        displayName = NetworkValidation.DisplayName(displayName);
        await lifecycle.WaitAsync(cancellationToken).ConfigureAwait(false);
        ClientSession? next = null;
        TcpClient? socket = null;
        CancellationTokenSource? connecting = null;
        try
        {
            ObjectDisposedException.ThrowIf(disposed, this);
            if (IsConnected) throw new InvalidOperationException("The client is already connected.");
            await DisconnectCoreAsync().ConfigureAwait(false);
            connecting = CancellationTokenSource.CreateLinkedTokenSource(cancellationToken);
            connecting.CancelAfter(TimeSpan.FromSeconds(10));
            socket = new TcpClient();
            lock (sync)
            {
                connectingCancellation = connecting;
                connectingSocket = socket;
            }
            Log?.Invoke($"Connecting to {host.Trim()}:{port}...");
            await socket.ConnectAsync(host.Trim(), port, connecting.Token).ConfigureAwait(false);
            next = new ClientSession(new PeerConnection(socket), displayName);
            lock (sync) session = next;
            next.ReceiveTask = ReceiveLoopAsync(next);
            await next.Connection.SendAsync(new NetworkMessage
            {
                Kind = MessageKind.Hello,
                Text = displayName
            }, connecting.Token).ConfigureAwait(false);
            await next.Welcome.Task.WaitAsync(connecting.Token).ConfigureAwait(false);
            connecting.Token.ThrowIfCancellationRequested();
            Log?.Invoke($"Client connected to {host.Trim()}:{port}. Ready to send reports.");
        }
        catch (Exception ex)
        {
            if (next is not null)
            {
                next.Connection.Close();
                await next.ReceiveTask.ConfigureAwait(false);
                // Observe a handshake failure even when SendAsync failed before the await.
                if (next.Welcome.Task.IsFaulted) _ = next.Welcome.Task.Exception;
                lock (sync) if (ReferenceEquals(session, next)) session = null;
            }
            else socket?.Dispose();
            Log?.Invoke(ex is OperationCanceledException
                ? "Connection cancelled or timed out."
                : $"Connection failed: {ex.Message}");
            throw;
        }
        finally
        {
            lock (sync)
            {
                if (ReferenceEquals(connectingCancellation, connecting)) connectingCancellation = null;
                if (ReferenceEquals(connectingSocket, socket)) connectingSocket = null;
            }
            connecting?.Dispose();
            lifecycle.Release();
        }
    }

    public async Task SendSummaryAsync(NutritionSummary summary, CancellationToken cancellationToken = default)
    {
        ArgumentNullException.ThrowIfNull(summary);
        summary.Validate();
        ClientSession current;
        lock (sync)
        {
            if (session is not { Connected: true } || session.Connection.IsClosed)
                throw new InvalidOperationException("Connect to the nutrition review server before sending a report.");
            current = session;
        }
        try
        {
            await current.Connection.SendAsync(new NetworkMessage
            {
                Kind = MessageKind.Summary,
                ClientId = current.Id,
                Summary = summary with { DisplayName = current.DisplayName },
                Text = $"Saved report for {summary.PeriodStart:yyyy-MM-dd} to {summary.PeriodEnd:yyyy-MM-dd}."
            }, cancellationToken).ConfigureAwait(false);
            Log?.Invoke($"Report sent: {summary.MealsLogged} meals. Waiting for server confirmation.");
        }
        catch (Exception ex)
        {
            Log?.Invoke($"Report could not be sent: {ex.Message}");
            throw;
        }
    }

    public Task RequestUsersAsync(CancellationToken cancellationToken = default) =>
        SendPeerRequestAsync(new NetworkMessage { Kind = MessageKind.RequestUsers }, cancellationToken);

    public Task SendPrivateTextAsync(Guid recipientId, string text, CancellationToken cancellationToken = default) =>
        SendPeerRequestAsync(new NetworkMessage
        {
            Kind = MessageKind.PrivateText, RecipientId = recipientId, Text = NetworkValidation.MessageText(text)
        }, cancellationToken);

    public Task SendPrivateSummaryAsync(Guid recipientId, NutritionSummary summary, CancellationToken cancellationToken = default)
    {
        ArgumentNullException.ThrowIfNull(summary);
        summary.Validate();
        return SendPeerRequestAsync(new NetworkMessage
        {
            Kind = MessageKind.PrivateSummary, RecipientId = recipientId, Summary = summary
        }, cancellationToken);
    }

    private async Task SendPeerRequestAsync(NetworkMessage message, CancellationToken token)
    {
        ClientSession current;
        lock (sync)
        {
            if (session is not { Connected: true } || session.Connection.IsClosed)
                throw new InvalidOperationException("Connect to the server first.");
            current = session;
        }
        if (message.Kind != MessageKind.RequestUsers &&
            (message.RecipientId == Guid.Empty || message.RecipientId == current.Id))
            throw new ArgumentException("Choose another connected user.");
        await current.Connection.SendAsync(message with
        {
            ClientId = current.Id,
            Summary = message.Summary is null ? null : message.Summary with { DisplayName = current.DisplayName }
        }, token).ConfigureAwait(false);
    }

    public async Task DisconnectAsync()
    {
        // Cancel a ConnectAsync already in progress before waiting for its lifecycle gate.
        // A Connect/Disconnect race therefore does not leave the user waiting for timeout.
        lock (sync)
        {
            connectingCancellation?.Cancel();
            connectingSocket?.Dispose();
            session?.Connection.Close();
        }
        await lifecycle.WaitAsync().ConfigureAwait(false);
        try { await DisconnectCoreAsync().ConfigureAwait(false); }
        finally { lifecycle.Release(); }
    }

    private async Task DisconnectCoreAsync()
    {
        ClientSession? current;
        lock (sync) current = session;
        if (current is null) return;
        current.Connection.Close();
        await current.ReceiveTask.ConfigureAwait(false);
        if (current.Welcome.Task.IsFaulted) _ = current.Welcome.Task.Exception;
        lock (sync) if (ReferenceEquals(session, current)) session = null;
        Log?.Invoke("Client disconnected. Connection resources released.");
    }

    private async Task ReceiveLoopAsync(ClientSession current)
    {
        string? failure = null;
        try
        {
            while (!current.Connection.Token.IsCancellationRequested)
            {
                NetworkMessage? message = await MessageFraming.ReadAsync(current.Connection.Stream, current.Connection.Token).ConfigureAwait(false);
                if (message is null)
                {
                    failure = "The server closed the connection.";
                    Log?.Invoke(failure);
                    break;
                }
                if (!current.Connected)
                {
                    if (message.Kind != MessageKind.Welcome || message.ClientId == Guid.Empty)
                        throw new InvalidDataException("The server did not return a valid welcome response.");
                    lock (sync)
                    {
                        current.Id = message.ClientId;
                        current.Connected = true;
                    }
                    current.Welcome.TrySetResult(true);
                    ConnectionChanged?.Invoke(true);
                }
                else if (message.Kind is not (MessageKind.SummaryAccepted or MessageKind.Feedback or MessageKind.Notice or MessageKind.Error
                    or MessageKind.UserList or MessageKind.PrivateText or MessageKind.PrivateSummary or MessageKind.PrivateAccepted))
                {
                    throw new InvalidDataException("The server sent an unexpected message kind.");
                }
                Log?.Invoke($"Message received: {message.Kind}.");
                MessageReceived?.Invoke(message);
            }
        }
        catch (OperationCanceledException) when (current.Connection.Token.IsCancellationRequested)
        {
            Log?.Invoke("Receive loop cancelled.");
        }
        catch (SocketException ex)
        {
            failure = $"Socket error: {ex.Message}";
            Log?.Invoke(failure);
        }
        catch (IOException ex)
        {
            failure = $"Network error: {ex.Message}";
            Log?.Invoke(failure);
        }
        catch (ObjectDisposedException) when (current.Connection.Token.IsCancellationRequested)
        {
            Log?.Invoke("Receive loop stopped after the connection closed.");
        }
        catch (Exception ex)
        {
            failure = $"Receiving failed: {ex.Message}";
            Log?.Invoke(failure);
        }
        finally
        {
            current.Connection.Dispose();
            bool notify;
            lock (sync)
            {
                notify = ReferenceEquals(session, current) && current.Connected;
                current.Connected = false;
            }
            current.Welcome.TrySetException(new IOException(failure ?? "The connection was closed before the server acknowledged it."));
            if (notify) ConnectionChanged?.Invoke(false);
        }
    }

    public async ValueTask DisposeAsync()
    {
        // Set the disposed flag inside the same serialized lifecycle as ConnectAsync.
        await DisconnectAsync().ConfigureAwait(false);
        await lifecycle.WaitAsync().ConfigureAwait(false);
        try
        {
            disposed = true;
            await DisconnectCoreAsync().ConfigureAwait(false);
        }
        finally { lifecycle.Release(); }
    }

    private sealed class ClientSession
    {
        internal ClientSession(PeerConnection connection, string displayName)
        {
            Connection = connection;
            DisplayName = displayName;
        }
        internal PeerConnection Connection { get; }
        internal string DisplayName { get; }
        internal Guid Id { get; set; }
        internal bool Connected { get; set; }
        internal Task ReceiveTask { get; set; } = Task.CompletedTask;
        internal TaskCompletionSource<bool> Welcome { get; } = new(TaskCreationOptions.RunContinuationsAsynchronously);
    }
}
