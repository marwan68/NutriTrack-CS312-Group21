using System.Buffers.Binary;
using System.Collections.Concurrent;
using System.Net;
using System.Net.Sockets;
using System.Text;
using System.Threading.Channels;
using NutriTrack.Networking;

// Package-free integration checks. All communication uses real loopback TCP sockets.
// Run: dotnet run --project NutriTrack.Networking.Tests
var tests = new (string Name, Func<Task> Run)[]
{
    ("Partial TCP reads, UTF-8 and consecutive framed messages", FramingRoundTripAsync),
    ("Oversized, negative and zero frame lengths rejected before allocation", InvalidLengthsAsync),
    ("Truncated frames and clean remote EOF distinguished", TruncatedFramesAsync),
    ("Malformed JSON, unsupported version and invalid UTF-8 rejected", InvalidPayloadsAsync),
    ("Two clients, 60 reports, concurrent feedback/broadcasts and write serialization", MultiClientTrafficAsync),
    ("Disconnect one client; other client remains usable", IndependentDisconnectAsync),
    ("Server shutdown, same-port restart and client reconnection", RestartAndReconnectAsync),
    ("Input validation and occupied port failure leave recoverable state", InputAndPortErrorsAsync),
    ("Unavailable server fails without leaving client connected", UnavailableServerAsync),
    ("Cancel pending handshake, then reconnect successfully", CancelConnectAsync),
    ("Disconnect cancels a connection still awaiting its handshake", DisconnectPendingConnectAsync),
    ("Invalid report gets a reply; next valid report still succeeds", InvalidReportRecoveryAsync),
    ("Malformed client frame isolated from another healthy client", MalformedClientIsolationAsync),
    ("Abrupt client and server disconnects detected", AbruptDisconnectsAsync),
    ("Stopping server cancels idle accept and incomplete client reads", PendingReadShutdownAsync),
    ("Cancellation before sending preserves an established connection", CancelBeforeSendAsync),
    ("Concurrent shutdown, remote EOF and sends release every connection", SimultaneousShutdownAsync),
    ("Welcome precedes broadcasts while new clients connect", BroadcastDuringHandshakeAsync),
    ("Private bidirectional messages and summaries reach only the selected recipient", PrivateSharingAsync),
    ("Disconnected recipients and invalid private requests are rejected; sender stays connected", PrivateSharingErrorsAsync),
    ("Forwarded sender identity comes from the connection, not forged request fields", PrivateSenderIdentityAsync),
    ("Concurrent private-message load is delivered only to the intended recipient", PrivateSharingLoadAsync)
};
int passed = 0;
foreach ((string name, Func<Task> run) in tests)
{
    try
    {
        await run().WaitAsync(TimeSpan.FromSeconds(20));
        Console.WriteLine($"PASS  {name}");
        passed++;
    }
    catch (Exception ex)
    {
        Console.Error.WriteLine($"FAIL  {name}\n{ex}");
        Environment.ExitCode = 1;
    }
}
Console.WriteLine($"\n{passed}/{tests.Length} network integration checks passed.");

static void Check(bool condition, string message)
{
    if (!condition) throw new InvalidOperationException(message);
}

static async Task ExpectAsync<T>(Func<Task> action) where T : Exception
{
    try { await action(); }
    catch (T) { return; }
    throw new InvalidOperationException($"Expected {typeof(T).Name}.");
}

static async Task EventuallyAsync(Func<bool> condition, string message)
{
    using var deadline = new CancellationTokenSource(TimeSpan.FromSeconds(5));
    while (!condition())
    {
        if (deadline.IsCancellationRequested) throw new InvalidOperationException(message);
        // A test polling interval, never used in the production GUI or networking code.
        await Task.Delay(10);
    }
}

static NutritionSummary Summary(string name = "Client", int meals = 7) => new(
    name, new DateTime(2026, 12, 1), new DateTime(2026, 12, 7),
    meals, Math.Min(meals, 7), meals * 300m, meals == 0 ? 0 : meals * 300m / Math.Min(meals, 7), 2000m, 14000m);

static async Task<(TcpClient Sender, TcpClient Receiver)> SocketPairAsync()
{
    var listener = new TcpListener(IPAddress.Loopback, 0);
    listener.Start();
    try
    {
        int port = ((IPEndPoint)listener.LocalEndpoint).Port;
        Task<TcpClient> accept = listener.AcceptTcpClientAsync();
        var sender = new TcpClient();
        try
        {
            await sender.ConnectAsync(IPAddress.Loopback, port);
            return (sender, await accept);
        }
        catch { sender.Dispose(); throw; }
    }
    finally { listener.Stop(); }
}

static async Task FramingRoundTripAsync()
{
    var (sender, receiver) = await SocketPairAsync();
    using (sender)
    using (receiver)
    {
        var first = new NetworkMessage { Kind = MessageKind.Notice, Text = "ماء • café • 水 🥗" };
        var second = new NetworkMessage { Kind = MessageKind.Feedback, Text = "Second message" };
        byte[] frame1 = MessageFraming.Encode(first);
        byte[] frame2 = MessageFraming.Encode(second);
        Task<NetworkMessage?> read = MessageFraming.ReadAsync(receiver.GetStream());
        // Fragment both the length header and body into differently sized chunks.
        await sender.GetStream().WriteAsync(frame1.AsMemory(0, 1));
        Check(!read.IsCompleted, "A one-byte header cannot constitute a complete message.");
        await sender.GetStream().WriteAsync(frame1.AsMemory(1, 2));
        await sender.GetStream().WriteAsync(frame1.AsMemory(3, 11));
        byte[] remainderAndNext = frame1[14..].Concat(frame2).ToArray();
        await sender.GetStream().WriteAsync(remainderAndNext);
        NetworkMessage? actual1 = await read;
        NetworkMessage? actual2 = await MessageFraming.ReadAsync(receiver.GetStream());
        Check(actual1?.Text == first.Text && actual1.RequestId == first.RequestId, "Fragmented UTF-8 payload changed.");
        Check(actual2?.Text == second.Text, "Consecutive messages were not separated.");
    }
}

static async Task InvalidLengthsAsync()
{
    foreach (int invalid in new[] { 0, -1, MessageFraming.MaxFrameBytes + 1, int.MaxValue })
    {
        var (sender, receiver) = await SocketPairAsync();
        using (sender)
        using (receiver)
        {
            byte[] header = new byte[4];
            BinaryPrimitives.WriteInt32BigEndian(header, invalid);
            await sender.GetStream().WriteAsync(header);
            await ExpectAsync<InvalidDataException>(async () => await MessageFraming.ReadAsync(receiver.GetStream()));
        }
    }
}

static async Task TruncatedFramesAsync()
{
    foreach (byte[] partial in new[] { new byte[] { 0, 0 }, new byte[] { 0, 0, 0, 8, 123, 125 } })
    {
        var (sender, receiver) = await SocketPairAsync();
        using (sender)
        using (receiver)
        {
            await sender.GetStream().WriteAsync(partial);
            sender.Client.Shutdown(SocketShutdown.Send);
            await ExpectAsync<EndOfStreamException>(async () => await MessageFraming.ReadAsync(receiver.GetStream()));
        }
    }
    var (cleanSender, cleanReceiver) = await SocketPairAsync();
    using (cleanSender)
    using (cleanReceiver)
    {
        cleanSender.Client.Shutdown(SocketShutdown.Send);
        Check(await MessageFraming.ReadAsync(cleanReceiver.GetStream()) is null, "Clean EOF should return null.");
    }
}

static async Task InvalidPayloadsAsync()
{
    byte[][] payloads =
    {
        Encoding.UTF8.GetBytes("{broken-json"),
        Encoding.UTF8.GetBytes("{\"version\":999,\"kind\":\"Notice\",\"text\":\"hello\"}"),
        Encoding.UTF8.GetBytes("{\"kind\":\"UnknownType\",\"text\":\"hello\"}"),
        Encoding.UTF8.GetBytes("null"),
        new byte[] { 0xff, 0xfe, 0xff }
    };
    foreach (byte[] body in payloads)
    {
        var (sender, receiver) = await SocketPairAsync();
        using (sender)
        using (receiver)
        {
            byte[] frame = new byte[4 + body.Length];
            BinaryPrimitives.WriteInt32BigEndian(frame, body.Length);
            body.CopyTo(frame, 4);
            await sender.GetStream().WriteAsync(frame);
            await ExpectAsync<InvalidDataException>(async () => await MessageFraming.ReadAsync(receiver.GetStream()));
        }
    }
}

static async Task MultiClientTrafficAsync()
{
    await using var server = new NutritionServer();
    await using var one = new NutritionClient();
    await using var two = new NutritionClient();
    var inbox1 = new Inbox(one);
    var inbox2 = new Inbox(two);
    var received = new ConcurrentQueue<ReceivedNutritionSummary>();
    server.SummaryReceived += received.Enqueue;
    await server.StartAsync(IPAddress.Loopback, 0);
    await Task.WhenAll(one.ConnectAsync("127.0.0.1", server.Port, "مراجع واحد"), two.ConnectAsync("localhost", server.Port, "Client Two"));
    await inbox1.NextAsync(MessageKind.Welcome);
    await inbox2.NextAsync(MessageKind.Welcome);
    Check(server.GetClients().Count == 2 && one.ClientId != two.ClientId, "Two distinct active client sessions were not recorded.");
    var operations = new List<Task>();
    for (int i = 0; i < 30; i++)
    {
        operations.Add(one.SendSummaryAsync(Summary("ignored", i + 1)));
        operations.Add(two.SendSummaryAsync(Summary("ignored", i + 2)));
    }
    for (int i = 0; i < 20; i++)
    {
        operations.Add(server.SendFeedbackAsync(one.ClientId, $"Review {i}: café 🥗"));
        operations.Add(server.BroadcastAsync($"Nutrition notice {i}"));
    }
    await Task.WhenAll(operations);
    NetworkMessage[] replies1 = await inbox1.TakeAsync(70);
    NetworkMessage[] replies2 = await inbox2.TakeAsync(50);
    Check(replies1.Count(x => x.Kind == MessageKind.SummaryAccepted) == 30, "Client one lost report confirmations.");
    Check(replies2.Count(x => x.Kind == MessageKind.SummaryAccepted) == 30, "Client two lost report confirmations.");
    Check(replies1.Count(x => x.Kind == MessageKind.Feedback) == 20, "Directed feedback was lost.");
    Check(replies2.All(x => x.Kind != MessageKind.Feedback), "Directed feedback leaked to the other client.");
    Check(replies1.Count(x => x.Kind == MessageKind.Notice) == 20 && replies2.Count(x => x.Kind == MessageKind.Notice) == 20,
        "Not all clients received every broadcast.");
    Check(replies1.Where(x => x.Kind == MessageKind.SummaryAccepted).Select(x => x.RequestId).Distinct().Count() == 30,
        "A report confirmation was duplicated.");
    Check(received.Count == 60, "The server did not process every report.");
    Check(received.Where(x => x.ClientId == one.ClientId).All(x => x.Summary.DisplayName == "مراجع واحد"), "The connection alias was not preserved.");
    Check(one.IsConnected && two.IsConnected, "Concurrent message traffic damaged a TCP connection.");
}

static async Task IndependentDisconnectAsync()
{
    await using var server = new NutritionServer();
    await using var one = new NutritionClient();
    await using var two = new NutritionClient();
    var inbox = new Inbox(two);
    await server.StartAsync(IPAddress.Loopback, 0);
    await one.ConnectAsync("127.0.0.1", server.Port, "First");
    await two.ConnectAsync("127.0.0.1", server.Port, "Second");
    await inbox.NextAsync(MessageKind.Welcome);
    await one.DisconnectAsync();
    await EventuallyAsync(() => server.GetClients().Count == 1, "Disconnected client remained in the registry.");
    await two.SendSummaryAsync(Summary());
    await inbox.NextAsync(MessageKind.SummaryAccepted);
    Check(two.IsConnected, "The remaining client was unnecessarily disconnected.");
}

static async Task RestartAndReconnectAsync()
{
    await using var server = new NutritionServer();
    await using var client = new NutritionClient();
    var inbox = new Inbox(client);
    await server.StartAsync(IPAddress.Loopback, 0);
    int port = server.Port;
    await client.ConnectAsync("127.0.0.1", port, "Restart test");
    await inbox.NextAsync(MessageKind.Welcome);
    await server.StopAsync();
    await EventuallyAsync(() => !client.IsConnected, "Client did not detect server shutdown.");
    Check(!server.IsRunning && server.GetClients().Count == 0, "Server retained clients after shutdown.");
    await server.StartAsync(IPAddress.Loopback, port);
    await client.ConnectAsync("127.0.0.1", port, "Restart test");
    await inbox.NextAsync(MessageKind.Welcome);
    await client.SendSummaryAsync(Summary());
    await inbox.NextAsync(MessageKind.SummaryAccepted);
    await server.StopAsync();
    await server.StopAsync();
}

static async Task InputAndPortErrorsAsync()
{
    await using var server = new NutritionServer();
    await using var otherServer = new NutritionServer();
    await using var client = new NutritionClient();
    await ExpectAsync<ArgumentException>(() => client.ConnectAsync("", 5050, "Client"));
    await ExpectAsync<ArgumentException>(() => client.ConnectAsync("bad host", 5050, "Client"));
    await ExpectAsync<ArgumentOutOfRangeException>(() => client.ConnectAsync("localhost", 0, "Client"));
    await ExpectAsync<ArgumentException>(() => client.ConnectAsync("localhost", 5050, "\n"));
    await ExpectAsync<InvalidOperationException>(() => client.SendSummaryAsync(Summary()));
    await ExpectAsync<ArgumentOutOfRangeException>(() => server.StartAsync(IPAddress.Loopback, 65536));
    await server.StartAsync(IPAddress.Loopback, 0);
    await ExpectAsync<InvalidOperationException>(() => server.StartAsync(IPAddress.Loopback, 0));
    await ExpectAsync<SocketException>(() => otherServer.StartAsync(IPAddress.Loopback, server.Port));
    Check(!otherServer.IsRunning, "Failed server startup left a running state.");
    await client.ConnectAsync("127.0.0.1", server.Port, "Client");
    await ExpectAsync<InvalidOperationException>(() => client.ConnectAsync("127.0.0.1", server.Port, "Client"));
    Check(client.IsConnected, "Rejecting duplicate connect disconnected the existing connection.");
    await ExpectAsync<ArgumentException>(() => server.BroadcastAsync(" "));
    await ExpectAsync<InvalidOperationException>(() => server.SendFeedbackAsync(Guid.NewGuid(), "Review"));
    await otherServer.StartAsync(IPAddress.Loopback, 0);
    Check(otherServer.IsRunning, "A server could not retry after occupied-port failure.");
}

static async Task UnavailableServerAsync()
{
    var listener = new TcpListener(IPAddress.Loopback, 0);
    listener.Start();
    int port = ((IPEndPoint)listener.LocalEndpoint).Port;
    listener.Stop();
    await using var client = new NutritionClient();
    await ExpectAsync<SocketException>(() => client.ConnectAsync("127.0.0.1", port, "Unavailable server"));
    Check(!client.IsConnected, "A failed connection remained marked connected.");
}

static async Task CancelConnectAsync()
{
    var silent = new TcpListener(IPAddress.Loopback, 0);
    silent.Start();
    try
    {
        await using var client = new NutritionClient();
        using var cancel = new CancellationTokenSource();
        Task connect = client.ConnectAsync("127.0.0.1", ((IPEndPoint)silent.LocalEndpoint).Port, "Cancel", cancel.Token);
        using TcpClient accepted = await silent.AcceptTcpClientAsync();
        await MessageFraming.ReadAsync(accepted.GetStream());
        cancel.Cancel();
        await ExpectAsync<OperationCanceledException>(() => connect);
        Check(!client.IsConnected, "Cancelled handshake left client connected.");
        await using var working = new NutritionServer();
        await working.StartAsync(IPAddress.Loopback, 0);
        await client.ConnectAsync("127.0.0.1", working.Port, "Retry");
        Check(client.IsConnected, "Client could not retry after cancellation.");
    }
    finally { silent.Stop(); }
}

static async Task DisconnectPendingConnectAsync()
{
    var silent = new TcpListener(IPAddress.Loopback, 0);
    silent.Start();
    try
    {
        await using var client = new NutritionClient();
        Task connect = client.ConnectAsync("127.0.0.1", ((IPEndPoint)silent.LocalEndpoint).Port, "Disconnect pending");
        using TcpClient accepted = await silent.AcceptTcpClientAsync();
        await MessageFraming.ReadAsync(accepted.GetStream());
        await client.DisconnectAsync();
        try { await connect; throw new InvalidOperationException("Pending connect unexpectedly succeeded."); }
        catch (OperationCanceledException) { }
        catch (IOException) { }
        catch (ObjectDisposedException) { }
        Check(!client.IsConnected, "Disconnect did not cancel the pending connection.");
    }
    finally { silent.Stop(); }
}

static async Task<(TcpClient Socket, Guid Id)> RawClientAsync(int port, string name)
{
    var socket = new TcpClient();
    try
    {
        await socket.ConnectAsync(IPAddress.Loopback, port);
        await MessageFraming.WriteAsync(socket.GetStream(), new NetworkMessage { Kind = MessageKind.Hello, Text = name });
        NetworkMessage? welcome = await MessageFraming.ReadAsync(socket.GetStream());
        Check(welcome?.Kind == MessageKind.Welcome, "Raw client did not receive a welcome.");
        return (socket, welcome!.ClientId);
    }
    catch { socket.Dispose(); throw; }
}

static async Task InvalidReportRecoveryAsync()
{
    await using var server = new NutritionServer();
    await server.StartAsync(IPAddress.Loopback, 0);
    var (socket, id) = await RawClientAsync(server.Port, "Validation test");
    using (socket)
    {
        await MessageFraming.WriteAsync(socket.GetStream(), new NetworkMessage
        {
            Kind = MessageKind.Summary, ClientId = id, Summary = Summary() with { TotalCalories = -1 }
        });
        Check((await MessageFraming.ReadAsync(socket.GetStream()))?.Kind == MessageKind.Error, "Invalid report was not rejected.");
        await MessageFraming.WriteAsync(socket.GetStream(), new NetworkMessage { Kind = MessageKind.Summary, ClientId = id, Summary = Summary() });
        Check((await MessageFraming.ReadAsync(socket.GetStream()))?.Kind == MessageKind.SummaryAccepted, "Valid request failed after rejected data.");
    }
}

static async Task MalformedClientIsolationAsync()
{
    await using var server = new NutritionServer();
    await using var good = new NutritionClient();
    var inbox = new Inbox(good);
    await server.StartAsync(IPAddress.Loopback, 0);
    await good.ConnectAsync("127.0.0.1", server.Port, "Healthy");
    await inbox.NextAsync(MessageKind.Welcome);
    var (bad, _) = await RawClientAsync(server.Port, "Malformed");
    using (bad)
    {
        byte[] header = new byte[4];
        BinaryPrimitives.WriteInt32BigEndian(header, int.MaxValue);
        await bad.GetStream().WriteAsync(header);
        await EventuallyAsync(() => server.GetClients().Count == 1, "Malformed client was not removed.");
    }
    await good.SendSummaryAsync(Summary());
    await inbox.NextAsync(MessageKind.SummaryAccepted);
    Check(good.IsConnected && server.IsRunning, "Malformed traffic interrupted a healthy client/server.");
}

static async Task AbruptDisconnectsAsync()
{
    await using (var server = new NutritionServer())
    {
        await server.StartAsync(IPAddress.Loopback, 0);
        var (socket, _) = await RawClientAsync(server.Port, "Abrupt client");
        socket.Client.LingerState = new LingerOption(true, 0);
        socket.Dispose();
        await EventuallyAsync(() => server.GetClients().Count == 0, "Server did not detect an abrupt client reset.");
    }
    var fake = new TcpListener(IPAddress.Loopback, 0);
    fake.Start();
    try
    {
        await using var client = new NutritionClient();
        Task connect = client.ConnectAsync("127.0.0.1", ((IPEndPoint)fake.LocalEndpoint).Port, "Abrupt server");
        using TcpClient socket = await fake.AcceptTcpClientAsync();
        NetworkMessage? hello = await MessageFraming.ReadAsync(socket.GetStream());
        await MessageFraming.WriteAsync(socket.GetStream(), new NetworkMessage
        {
            Kind = MessageKind.Welcome, ClientId = Guid.NewGuid(), RequestId = hello!.RequestId, Text = "Welcome"
        });
        await connect;
        socket.Client.LingerState = new LingerOption(true, 0);
        socket.Dispose();
        await EventuallyAsync(() => !client.IsConnected, "Client did not detect an abrupt server reset.");
    }
    finally { fake.Stop(); }
}

static async Task PendingReadShutdownAsync()
{
    await using var server = new NutritionServer();
    await server.StartAsync(IPAddress.Loopback, 0);
    using var silent = new TcpClient();
    await silent.ConnectAsync(IPAddress.Loopback, server.Port);
    await silent.GetStream().WriteAsync(new byte[] { 0, 0 });
    await EventuallyAsync(() => server.GetClients().Count == 1, "Accepted TCP connection not registered.");
    await server.StopAsync().WaitAsync(TimeSpan.FromSeconds(3));
    Check(!server.IsRunning && server.GetClients().Count == 0, "Pending accept/read survived server stop.");
}

static async Task CancelBeforeSendAsync()
{
    await using var server = new NutritionServer();
    await using var client = new NutritionClient();
    var inbox = new Inbox(client);
    await server.StartAsync(IPAddress.Loopback, 0);
    await client.ConnectAsync("127.0.0.1", server.Port, "Cancel before send");
    await inbox.NextAsync(MessageKind.Welcome);
    using var cancelled = new CancellationTokenSource();
    cancelled.Cancel();
    await ExpectAsync<OperationCanceledException>(() => client.SendSummaryAsync(Summary(), cancelled.Token));
    Check(client.IsConnected, "Cancellation before a write started damaged the connection.");
    await client.SendSummaryAsync(Summary());
    await inbox.NextAsync(MessageKind.SummaryAccepted);
}

static async Task SimultaneousShutdownAsync()
{
    for (int attempt = 0; attempt < 100; attempt++)
    {
        await using var server = new NutritionServer();
        await using var client = new NutritionClient();
        var logs = new ConcurrentQueue<string>();
        server.Log += logs.Enqueue;
        client.Log += logs.Enqueue;
        await server.StartAsync(IPAddress.Loopback, 0);
        await client.ConnectAsync("127.0.0.1", server.Port, "Shutdown race");
        Task send = IgnoreDisconnectErrorAsync(() => client.SendSummaryAsync(Summary()));
        Task feedback = IgnoreDisconnectErrorAsync(() => server.SendFeedbackAsync(client.ClientId, "Pending review"));
        await Task.WhenAll(server.StopAsync(), client.DisconnectAsync(), send, feedback);
        Check(!server.IsRunning && !client.IsConnected && server.GetClients().Count == 0,
            "Concurrent shutdown retained an active connection.");
        Check(!logs.Any(line => line.Contains("Cannot access a disposed object", StringComparison.OrdinalIgnoreCase)
            && line.Contains("CancellationTokenSource", StringComparison.OrdinalIgnoreCase)),
            "Cancellation raced with disposal of the connection lifetime.");
    }
}

static async Task IgnoreDisconnectErrorAsync(Func<Task> operation)
{
    try { await operation(); }
    catch (Exception ex) when (ex is IOException or SocketException or OperationCanceledException or InvalidOperationException or ObjectDisposedException)
    {
        // These sends deliberately race shutdown; an explicit failed/cancelled send
        // is valid. Lifecycle operations themselves must still finish successfully.
        Check(ex.Message.Length > 0, "A failed send must provide an error description.");
    }
}

static async Task BroadcastDuringHandshakeAsync()
{
    await using var server = new NutritionServer();
    await using var anchor = new NutritionClient();
    await server.StartAsync(IPAddress.Loopback, 0);
    await anchor.ConnectAsync("127.0.0.1", server.Port, "Existing recipient");
    using var finish = new CancellationTokenSource();
    Task broadcasts = Task.Run(async () =>
    {
        int message = 0;
        while (!finish.IsCancellationRequested)
        {
            await server.BroadcastAsync($"Concurrent notice {message++}");
            await Task.Yield();
        }
    });
    try
    {
        for (int i = 0; i < 50; i++)
        {
            await using var arriving = new NutritionClient();
            var inbox = new Inbox(arriving);
            await arriving.ConnectAsync("127.0.0.1", server.Port, $"Arriving {i}");
            await inbox.NextAsync(MessageKind.Welcome);
            Check(arriving.IsConnected, "A broadcast overtook the welcome handshake.");
        }
    }
    finally
    {
        finish.Cancel();
        await broadcasts;
    }
}

static async Task PrivateSharingAsync()
{
    await using var server = new NutritionServer();
    await using var a = new NutritionClient();
    await using var b = new NutritionClient();
    await using var c = new NutritionClient();
    var ai = new Inbox(a); var bi = new Inbox(b); var ci = new Inbox(c);
    await server.StartAsync(IPAddress.Loopback, 0);
    await a.ConnectAsync("127.0.0.1", server.Port, "Marawan");
    await b.ConnectAsync("127.0.0.1", server.Port, "Abdelrahman");
    await c.ConnectAsync("127.0.0.1", server.Port, "Other user");
    await ai.NextAsync(MessageKind.Welcome); await bi.NextAsync(MessageKind.Welcome); await ci.NextAsync(MessageKind.Welcome);
    await EventuallyAsync(() => server.GetClients().Count(x => x.DisplayName != "Connecting…") == 3, "Clients not ready.");
    await a.RequestUsersAsync();
    var list = await ai.NextAsync(MessageKind.UserList);
    Check(list.Users is { Length: 2 } && list.Users.Any(x => x.Id == b.ClientId) && list.Users.All(x => x.Id != a.ClientId), "Recipient list incorrect.");
    await a.SendPrivateTextAsync(b.ClientId, "Hello Abdelrahman!");
    var text = await bi.NextAsync(MessageKind.PrivateText);
    var textAck = await ai.NextAsync(MessageKind.PrivateAccepted);
    Check(text.Text == "Hello Abdelrahman!" && text.ClientId == a.ClientId && text.RecipientId == b.ClientId && text.SenderName == "Marawan" && textAck.RequestId == text.RequestId, "Private message routing/ack incorrect.");
    var summary = Summary("Abdelrahman", 5);
    await b.SendPrivateSummaryAsync(a.ClientId, summary);
    var received = await ai.NextAsync(MessageKind.PrivateSummary);
    var ack = await bi.NextAsync(MessageKind.PrivateAccepted);
    Check(received.Summary == summary && received.SenderName == "Abdelrahman" && received.ClientId == b.ClientId && received.RecipientId == a.ClientId && ack.RequestId == received.RequestId, "Private summary routing/ack incorrect.");
    await a.SendPrivateSummaryAsync(b.ClientId, Summary("Marawan"));
    await bi.NextAsync(MessageKind.PrivateSummary); await ai.NextAsync(MessageKind.PrivateAccepted);
    await b.SendPrivateTextAsync(a.ClientId, "Thank you!");
    Check((await ai.NextAsync(MessageKind.PrivateText)).Text == "Thank you!", "Reply failed.");
    await bi.NextAsync(MessageKind.PrivateAccepted);
    // The notice is sent after the private acknowledgements, so any wrongly routed
    // private frame would appear before this notice in the third client's TCP stream.
    await server.BroadcastAsync("Public notice");
    await ai.NextAsync(MessageKind.Notice); await bi.NextAsync(MessageKind.Notice); await ci.NextAsync(MessageKind.Notice);
    await a.SendSummaryAsync(Summary()); await ai.NextAsync(MessageKind.SummaryAccepted);
}

static async Task PrivateSharingErrorsAsync()
{
    await using var server = new NutritionServer();
    await using var a = new NutritionClient();
    await using var b = new NutritionClient();
    var ai = new Inbox(a);
    await server.StartAsync(IPAddress.Loopback, 0);
    await a.ConnectAsync("127.0.0.1", server.Port, "Sender");
    await b.ConnectAsync("127.0.0.1", server.Port, "Recipient");
    await ai.NextAsync(MessageKind.Welcome);
    Guid oldId = b.ClientId;
    await b.DisconnectAsync();
    await EventuallyAsync(() => server.GetClients().All(x => x.Id != oldId), "Disconnected recipient still registered.");
    await a.SendPrivateTextAsync(oldId, "No longer online");
    await ai.NextAsync(MessageKind.Error);
    await a.SendPrivateSummaryAsync(oldId, Summary());
    await ai.NextAsync(MessageKind.Error);
    await ExpectAsync<ArgumentException>(() => a.SendPrivateTextAsync(a.ClientId, "Self"));
    await ExpectAsync<ArgumentException>(() => a.SendPrivateTextAsync(b.ClientId, new string('x', 4097)));
    await a.RequestUsersAsync();
    Check((await ai.NextAsync(MessageKind.UserList)).Users is { Length: 0 }, "Stale recipient in refreshed list.");
    var bi = new Inbox(b);
    await b.ConnectAsync("127.0.0.1", server.Port, "Recipient");
    await bi.NextAsync(MessageKind.Welcome);
    await EventuallyAsync(() => server.GetClients().Any(x => x.Id == b.ClientId && x.DisplayName == "Recipient"), "Recipient did not reconnect.");
    Check(b.ClientId != oldId, "Reconnected recipient reused old connection ID.");
    await a.SendPrivateTextAsync(b.ClientId, "Back online");
    await ai.NextAsync(MessageKind.PrivateAccepted); await bi.NextAsync(MessageKind.PrivateText);
    Check(a.IsConnected, "Sender disconnected after invalid request.");
}

static async Task PrivateSharingLoadAsync()
{
    await using var server = new NutritionServer();
    await using var senderA = new NutritionClient();
    await using var senderB = new NutritionClient();
    await using var recipient = new NutritionClient();
    await using var observer = new NutritionClient();
    var inboxA = new Inbox(senderA);
    var inboxB = new Inbox(senderB);
    var inboxRecipient = new Inbox(recipient);
    var inboxObserver = new Inbox(observer);

    await server.StartAsync(IPAddress.Loopback, 0);
    await Task.WhenAll(
        senderA.ConnectAsync("127.0.0.1", server.Port, "Sender A"),
        senderB.ConnectAsync("127.0.0.1", server.Port, "Sender B"),
        recipient.ConnectAsync("127.0.0.1", server.Port, "Recipient"),
        observer.ConnectAsync("127.0.0.1", server.Port, "Observer"));
    await inboxA.NextAsync(MessageKind.Welcome);
    await inboxB.NextAsync(MessageKind.Welcome);
    await inboxRecipient.NextAsync(MessageKind.Welcome);
    await inboxObserver.NextAsync(MessageKind.Welcome);
    await EventuallyAsync(() => server.GetClients().Count == 4, "All four clients did not become ready.");

    const int messagesPerSender = 100;
    Task[] sends = Enumerable.Range(0, messagesPerSender)
        .Select(i => senderA.SendPrivateTextAsync(recipient.ClientId, $"A-{i:D3}"))
        .Concat(Enumerable.Range(0, messagesPerSender)
            .Select(i => senderB.SendPrivateTextAsync(recipient.ClientId, $"B-{i:D3}")))
        .ToArray();
    await Task.WhenAll(sends);

    NetworkMessage[] received = await inboxRecipient.TakeAsync(messagesPerSender * 2);
    NetworkMessage[][] senderAcks = await Task.WhenAll(
        inboxA.TakeAsync(messagesPerSender), inboxB.TakeAsync(messagesPerSender));
    NetworkMessage[] acknowledgements = senderAcks.SelectMany(items => items).ToArray();

    Check(received.Length == 200 && received.Select(message => message.Text).Distinct().Count() == 200,
        "All 200 concurrently submitted messages arrived exactly once.");
    Check(received.All(message => message.Kind == MessageKind.PrivateText
        && message.RecipientId == recipient.ClientId
        && (message.ClientId == senderA.ClientId || message.ClientId == senderB.ClientId)),
        "Every delivered message identifies one of the two senders and the selected recipient.");
    Check(acknowledgements.Length == 200
        && acknowledgements.All(message => message.Kind == MessageKind.PrivateAccepted)
        && acknowledgements.Select(message => message.RequestId).Distinct().Count() == 200,
        "Each sender received one matching forwarding acknowledgement per message.");
    Check(!inboxObserver.HasPending,
        "An unrelated connected client received none of the targeted private messages.");
}

static async Task PrivateSenderIdentityAsync()
{
    await using var server = new NutritionServer();
    await using var recipient = new NutritionClient();
    var inbox = new Inbox(recipient);
    await server.StartAsync(IPAddress.Loopback, 0);
    await recipient.ConnectAsync("127.0.0.1", server.Port, "Recipient");
    await inbox.NextAsync(MessageKind.Welcome);
    await EventuallyAsync(() => server.GetClients().Any(x => x.Id == recipient.ClientId && x.DisplayName == "Recipient"), "Recipient not ready.");
    var (socket, id) = await RawClientAsync(server.Port, "Actual sender");
    using (socket)
    {
        await MessageFraming.WriteAsync(socket.GetStream(), new NetworkMessage
        {
            Kind = MessageKind.PrivateSummary, ClientId = Guid.NewGuid(), SenderName = "Forged name",
            RecipientId = recipient.ClientId, Summary = Summary("Forged name")
        });
        var incoming = await inbox.NextAsync(MessageKind.PrivateSummary);
        Check(incoming.ClientId == id && incoming.SenderName == "Actual sender" && incoming.Summary?.DisplayName == "Actual sender", "Server trusted forged sender fields.");
        Check((await MessageFraming.ReadAsync(socket.GetStream()))?.Kind == MessageKind.PrivateAccepted, "Private summary not acknowledged.");
        await MessageFraming.WriteAsync(socket.GetStream(), new NetworkMessage
        {
            Kind = MessageKind.PrivateSummary, RecipientId = recipient.ClientId, Summary = Summary() with { TotalCalories = -1 }
        });
        Check((await MessageFraming.ReadAsync(socket.GetStream()))?.Kind == MessageKind.Error, "Invalid summary forwarded.");
        await server.BroadcastAsync("Still connected");
        await inbox.NextAsync(MessageKind.Notice);
    }
}

sealed class Inbox
{
    private readonly Channel<NetworkMessage> messages = Channel.CreateUnbounded<NetworkMessage>();
    public Inbox(NutritionClient client) => client.MessageReceived += message => messages.Writer.TryWrite(message);
    public bool HasPending => messages.Reader.TryPeek(out _);

    public async Task<NetworkMessage> NextAsync(MessageKind expected)
    {
        NetworkMessage message = await messages.Reader.ReadAsync().AsTask().WaitAsync(TimeSpan.FromSeconds(5));
        if (message.Kind != expected) throw new InvalidOperationException($"Expected {expected}, received {message.Kind}.");
        return message;
    }

    public async Task<NetworkMessage[]> TakeAsync(int count)
    {
        var result = new NetworkMessage[count];
        using var deadline = new CancellationTokenSource(TimeSpan.FromSeconds(5));
        for (int i = 0; i < count; i++) result[i] = await messages.Reader.ReadAsync(deadline.Token);
        return result;
    }
}
