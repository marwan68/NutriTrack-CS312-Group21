using System.Buffers.Binary;
using System.Net.Sockets;
using System.Text;
using System.Text.Json;
using System.Text.Json.Serialization;

namespace NutriTrack.Networking;

/// <summary>
/// Wire format: four-byte, big-endian payload length, then one UTF-8 JSON message.
/// A TCP read can contain only part of a message, or several messages. ReadExactAsync
/// therefore loops until each header/body is complete. The length limit is checked
/// before allocating a body. Callers must serialize writes on the same stream.
/// </summary>
public static class MessageFraming
{
    public const int MaxFrameBytes = 64 * 1024;
    private static readonly UTF8Encoding StrictUtf8 = new(false, true);
    private static readonly JsonSerializerOptions JsonOptions = new()
    {
        PropertyNamingPolicy = JsonNamingPolicy.CamelCase,
        MaxDepth = 16,
        Converters = { new JsonStringEnumConverter(allowIntegerValues: false) }
    };

    public static byte[] Encode(NetworkMessage message)
    {
        ArgumentNullException.ThrowIfNull(message);
        byte[] body = Encoding.UTF8.GetBytes(JsonSerializer.Serialize(message, JsonOptions));
        if (body.Length == 0 || body.Length > MaxFrameBytes)
            throw new ArgumentException($"A network message cannot exceed {MaxFrameBytes} UTF-8 bytes.");
        byte[] frame = new byte[sizeof(int) + body.Length];
        BinaryPrimitives.WriteInt32BigEndian(frame.AsSpan(0, sizeof(int)), body.Length);
        body.CopyTo(frame, sizeof(int));
        return frame;
    }

    public static async Task WriteAsync(NetworkStream stream, NetworkMessage message, CancellationToken cancellationToken = default)
    {
        byte[] frame = Encode(message);
        await stream.WriteAsync(frame.AsMemory(), cancellationToken).ConfigureAwait(false);
    }

    /// <returns>Null only for a clean EOF before a new frame starts.</returns>
    public static async Task<NetworkMessage?> ReadAsync(NetworkStream stream, CancellationToken cancellationToken = default)
    {
        byte[] header = new byte[sizeof(int)];
        if (!await ReadExactAsync(stream, header, allowCleanEnd: true, cancellationToken).ConfigureAwait(false))
            return null;
        int length = BinaryPrimitives.ReadInt32BigEndian(header);
        if (length <= 0 || length > MaxFrameBytes)
            throw new InvalidDataException($"Invalid message size ({length}); the allowed range is 1–{MaxFrameBytes} bytes.");
        byte[] body = new byte[length];
        await ReadExactAsync(stream, body, allowCleanEnd: false, cancellationToken).ConfigureAwait(false);
        try
        {
            // Strict decoding rejects invalid UTF-8 instead of replacing damaged bytes.
            string json = StrictUtf8.GetString(body);
            NetworkMessage message = JsonSerializer.Deserialize<NetworkMessage>(json, JsonOptions)
                ?? throw new InvalidDataException("The message is empty.");
            if (message.Version != 1 || !Enum.IsDefined(message.Kind) || message.RequestId == Guid.Empty)
                throw new InvalidDataException("Unsupported protocol version, message kind, or request identifier.");
            if (message.Text is null || message.Text.Length > 4096)
                throw new InvalidDataException("The message text is invalid or too long.");
            return message;
        }
        catch (JsonException ex)
        {
            throw new InvalidDataException("The message does not contain valid protocol JSON.", ex);
        }
        catch (DecoderFallbackException ex)
        {
            throw new InvalidDataException("The message does not contain valid UTF-8.", ex);
        }
    }

    private static async Task<bool> ReadExactAsync(NetworkStream stream, Memory<byte> buffer, bool allowCleanEnd, CancellationToken cancellationToken)
    {
        int offset = 0;
        while (offset < buffer.Length)
        {
            int count = await stream.ReadAsync(buffer[offset..], cancellationToken).ConfigureAwait(false);
            if (count == 0)
            {
                if (allowCleanEnd && offset == 0) return false;
                throw new EndOfStreamException("The remote endpoint disconnected in the middle of a message.");
            }
            offset += count;
        }
        return true;
    }
}
