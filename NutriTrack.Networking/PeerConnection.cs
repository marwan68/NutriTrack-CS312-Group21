using System.Net.Sockets;

namespace NutriTrack.Networking;

/// <summary>Owns one socket and prevents concurrent writes from interleaving TCP frames.</summary>
internal sealed class PeerConnection : IDisposable
{
    private readonly CancellationTokenSource lifetime;
    private readonly SemaphoreSlim writeGate = new(1, 1);
    private readonly object cleanupSync = new();
    private int closed;
    private bool resourcesDisposed;

    internal PeerConnection(TcpClient client, CancellationToken lifetimeToken = default)
    {
        Client = client;
        client.NoDelay = true;
        Stream = client.GetStream();
        lifetime = CancellationTokenSource.CreateLinkedTokenSource(lifetimeToken);
        Token = lifetime.Token;
    }

    internal TcpClient Client { get; }
    internal NetworkStream Stream { get; }
    internal CancellationToken Token { get; }
    internal bool IsClosed => Volatile.Read(ref closed) != 0;

    internal async Task SendAsync(NetworkMessage message, CancellationToken cancellationToken = default)
    {
        if (IsClosed) throw new IOException("The connection is closed.");
        // Encode before entering the critical section: invalid local data must not close a healthy connection.
        byte[] frame = MessageFraming.Encode(message);
        using var linked = CancellationTokenSource.CreateLinkedTokenSource(Token, cancellationToken);
        linked.CancelAfter(TimeSpan.FromSeconds(10));
        await writeGate.WaitAsync(linked.Token).ConfigureAwait(false);
        try
        {
            await Stream.WriteAsync(frame.AsMemory(), linked.Token).ConfigureAwait(false);
        }
        catch (OperationCanceledException ex) when (!cancellationToken.IsCancellationRequested && !Token.IsCancellationRequested)
        {
            Close();
            throw new IOException("Sending the network message timed out.", ex);
        }
        catch
        {
            // A failed/cancelled write may have sent only part of a frame. Closing is
            // essential: continuing to reuse that stream would corrupt message framing.
            Close();
            throw;
        }
        finally
        {
            writeGate.Release();
        }
    }

    internal void Close()
    {
        // Closing a socket can complete its receive task immediately. Its finally
        // block may then call Dispose on another thread while cancellation is still
        // running here. One cleanup lock covers BOTH cancellation and CTS disposal.
        lock (cleanupSync)
        {
            if (closed != 0) return;
            Volatile.Write(ref closed, 1);
            try { lifetime.Cancel(); }
            finally { Client.Dispose(); }
        }
    }

    public void Dispose()
    {
        lock (cleanupSync)
        {
            if (resourcesDisposed) return;
            try { Close(); }
            finally
            {
                lifetime.Dispose();
                resourcesDisposed = true;
            }
        }
        // No AvailableWaitHandle is used on writeGate. It owns no native handle;
        // let it be collected so late, already-cancelled send continuations cannot
        // race against SemaphoreSlim.Dispose().
    }
}
