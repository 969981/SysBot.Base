using System;
using System.Buffers;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading;
using System.Threading.Tasks;
using static SysBot.Base.SwitchOffsetTypeUtil;

namespace SysBot.Base;

/// <summary>
/// Connection to a Nintendo Switch hosting the sys-module via a socket (Wi-Fi).
/// 通过套接字 (Wi-Fi) 连接到托管 sys-module 的 Nintendo Switch。
/// </summary>
/// <remarks>
/// Interactions are performed asynchronously.
/// 交互以异步方式执行。
/// </remarks>
public sealed class SwitchSocketAsync : SwitchSocket, ISwitchConnectionAsync
{
    private SwitchSocketAsync(IWirelessConnectionConfig cfg) : base(cfg) { }

    /// <summary>
    /// Creates a new instance of the <see cref="SwitchSocketAsync"/> class.
    /// 创建 <see cref="SwitchSocketAsync"/> 类的新实例。
    /// </summary>
    /// <param name="cfg">The wireless connection configuration. 无线连接配置。</param>
    /// <returns>A new asynchronous socket instance. 新的异步套接字实例。</returns>
    public static SwitchSocketAsync CreateInstance(IWirelessConnectionConfig cfg)
    {
        return new SwitchSocketAsync(cfg);
    }

    /// <inheritdoc/>
    public override void Connect()
    {
        if (Connected)
        {
            Log("Already connected prior, skipping initial connection.");
            return;
        }

        Log("Connecting to device...");
        IAsyncResult result = Connection.BeginConnect(Info.IP, Info.Port, null, null);
        bool success = result.AsyncWaitHandle.WaitOne(5000, true);
        if (!success || !Connection.Connected)
        {
            InitializeSocket();
            throw new Exception("Failed to connect to device.");
        }
        Connection.EndConnect(result);
        Log("Connected!");
        Label = Name;
    }

    /// <inheritdoc/>
    public override void Reset()
    {
        if (Connected)
            Disconnect();
        else
            InitializeSocket();
        Connect();
    }

    /// <inheritdoc/>
    public override void Disconnect()
    {
        Log("Disconnecting from device...");
        IAsyncResult result = Connection.BeginDisconnect(false, null, null);
        bool success = result.AsyncWaitHandle.WaitOne(5000, true);
        if (!success || Connection.Connected)
        {
            InitializeSocket();
            throw new Exception("Failed to disconnect from device.");
        }
        Connection.EndDisconnect(result);
        Log("Disconnected! Resetting Socket.");
        InitializeSocket();
    }

    /// <summary>
    /// Sends a buffer asynchronously. Only call this if you are sending small commands.
    /// 异步发送缓冲区。仅在发送小命令时调用此方法。
    /// </summary>
    /// <param name="buffer">The buffer to send. 要发送的缓冲区。</param>
    /// <param name="token">Cancellation token. 取消令牌。</param>
    /// <returns>The number of bytes sent. 已发送的字节数。</returns>
    public ValueTask<int> SendAsync(byte[] buffer, CancellationToken token) => Connection.SendAsync(buffer, token);

    /// <summary>
    /// Sends a command and reads the response bytes.
    /// 发送命令并读取响应字节。
    /// </summary>
    /// <param name="cmd">The command to send. 要发送的命令。</param>
    /// <param name="length">The expected length of the response. 响应的预期长度。</param>
    /// <param name="token">Cancellation token. 取消令牌。</param>
    /// <returns>The decoded response bytes. 解码后的响应字节。</returns>
    private async Task<byte[]> ReadBytesFromCmdAsync(byte[] cmd, int length, CancellationToken token)
    {
        await SendAsync(cmd, token).ConfigureAwait(false);
        var size = (length * 2) + 1;
        var buffer = ArrayPool<byte>.Shared.Rent(size);
        var mem = buffer.AsMemory()[..size];
        await Connection.ReceiveAsync(mem, token);
        var result = DecodeResult(mem, length);
        ArrayPool<byte>.Shared.Return(buffer, true);
        return result;
    }

    /// <summary>
    /// Decodes the hex-encoded result buffer.
    /// 解码十六进制编码的结果缓冲区。
    /// </summary>
    /// <param name="buffer">The buffer to decode. 要解码的缓冲区。</param>
    /// <param name="length">The expected decoded length. 预期的解码长度。</param>
    /// <returns>The decoded byte array. 解码后的字节数组。</returns>
    private static byte[] DecodeResult(ReadOnlyMemory<byte> buffer, int length)
    {
        var result = new byte[length];
        var span = buffer.Span[..^1]; // Last byte is always a terminator 最后一个字节始终是终止符
        Decoder.LoadHexBytesTo(span, result, 2);
        return result;
    }

    /// <inheritdoc/>
    public Task<byte[]> ReadBytesAsync(uint offset, int length, CancellationToken token) => Read(Heap, offset, length, token);

    /// <inheritdoc/>
    public Task<byte[]> ReadBytesMainAsync(ulong offset, int length, CancellationToken token) => Read(Main, offset, length, token);

    /// <inheritdoc/>
    public Task<byte[]> ReadBytesAbsoluteAsync(ulong offset, int length, CancellationToken token) => Read(Absolute, offset, length, token);

    /// <inheritdoc/>
    public Task<byte[]> ReadBytesMultiAsync(IReadOnlyDictionary<ulong, int> offsetSizes, CancellationToken token) => ReadMulti(Heap, offsetSizes, token);

    /// <inheritdoc/>
    public Task<byte[]> ReadBytesMainMultiAsync(IReadOnlyDictionary<ulong, int> offsetSizes, CancellationToken token) => ReadMulti(Main, offsetSizes, token);

    /// <inheritdoc/>
    public Task<byte[]> ReadBytesAbsoluteMultiAsync(IReadOnlyDictionary<ulong, int> offsetSizes, CancellationToken token) => ReadMulti(Absolute, offsetSizes, token);

    /// <inheritdoc/>
    public Task WriteBytesAsync(byte[] data, uint offset, CancellationToken token) => Write(Heap, data, offset, token);

    /// <inheritdoc/>
    public Task WriteBytesMainAsync(byte[] data, ulong offset, CancellationToken token) => Write(Main, data, offset, token);

    /// <inheritdoc/>
    public Task WriteBytesAbsoluteAsync(byte[] data, ulong offset, CancellationToken token) => Write(Absolute, data, offset, token);

    /// <inheritdoc/>
    public async Task<ulong> GetMainNsoBaseAsync(CancellationToken token)
    {
        byte[] baseBytes = await ReadBytesFromCmdAsync(SwitchCommand.GetMainNsoBase(), sizeof(ulong), token).ConfigureAwait(false);
        Array.Reverse(baseBytes, 0, 8);
        return BitConverter.ToUInt64(baseBytes, 0);
    }

    /// <inheritdoc/>
    public async Task<ulong> GetHeapBaseAsync(CancellationToken token)
    {
        var baseBytes = await ReadBytesFromCmdAsync(SwitchCommand.GetHeapBase(), sizeof(ulong), token).ConfigureAwait(false);
        Array.Reverse(baseBytes, 0, 8);
        return BitConverter.ToUInt64(baseBytes, 0);
    }

    /// <inheritdoc/>
    public async Task<string> GetTitleID(CancellationToken token)
    {
        var bytes = await ReadRaw(SwitchCommand.GetTitleID(), 17, token).ConfigureAwait(false);
        return Encoding.ASCII.GetString(bytes).Trim();
    }

    /// <inheritdoc/>
    public async Task<string> GetBotbaseVersion(CancellationToken token)
    {
        // Allows up to 9 characters for version, and trims extra '\0' if unused.
        // 允许版本最多 9 个字符,并修剪未使用的额外 '\0'。
        var bytes = await ReadRaw(SwitchCommand.GetBotbaseVersion(), 10, token).ConfigureAwait(false);
        return Encoding.ASCII.GetString(bytes).Trim('\0');
    }

    /// <inheritdoc/>
    public async Task<string> GetGameInfo(string info, CancellationToken token)
    {
        var bytes = await ReadRaw(SwitchCommand.GetGameInfo(info), 17, token).ConfigureAwait(false);
        return Encoding.ASCII.GetString(bytes).Trim('\0', '\n');
    }

    /// <inheritdoc/>
    public async Task<bool> IsProgramRunning(ulong pid, CancellationToken token)
    {
        var bytes = await ReadRaw(SwitchCommand.IsProgramRunning(pid), 17, token).ConfigureAwait(false);
        return ulong.TryParse(Encoding.ASCII.GetString(bytes).Trim(), out var value) && value == 1;
    }

    /// <summary>
    /// Reads bytes from memory using the specified command builder.
    /// 使用指定的命令构建器从内存读取字节。
    /// </summary>
    /// <param name="b">The command builder. 命令构建器。</param>
    /// <param name="offset">The memory offset. 内存偏移量。</param>
    /// <param name="length">The number of bytes to read. 要读取的字节数。</param>
    /// <param name="token">Cancellation token. 取消令牌。</param>
    /// <returns>The read bytes. 读取的字节。</returns>
    private async Task<byte[]> Read(ICommandBuilder b, ulong offset, int length, CancellationToken token)
    {
        if (length <= MaximumTransferSize)
        {
            var cmd = b.Peek(offset, length);
            return await ReadBytesFromCmdAsync(cmd, length, token).ConfigureAwait(false);
        }

        byte[] result = new byte[length];
        for (int i = 0; i < length; i += MaximumTransferSize)
        {
            int len = MaximumTransferSize;
            int delta = length - i;
            if (delta < MaximumTransferSize)
                len = delta;

            var cmd = b.Peek(offset + (uint)i, len);
            var bytes = await ReadBytesFromCmdAsync(cmd, len, token).ConfigureAwait(false);
            bytes.CopyTo(result, i);
            await Task.Delay((MaximumTransferSize / DelayFactor) + BaseDelay, token).ConfigureAwait(false);
        }
        return result;
    }

    /// <summary>
    /// Reads multiple memory regions in a single operation.
    /// 在单个操作中读取多个内存区域。
    /// </summary>
    /// <param name="b">The command builder. 命令构建器。</param>
    /// <param name="offsetSizes">Dictionary of offsets and sizes. 偏移量和大小的字典。</param>
    /// <param name="token">Cancellation token. 取消令牌。</param>
    /// <returns>The concatenated read bytes. 连接的读取字节。</returns>
    private Task<byte[]> ReadMulti(ICommandBuilder b, IReadOnlyDictionary<ulong, int> offsetSizes, CancellationToken token)
    {
        var totalSize = offsetSizes.Values.Sum();
        var cmd = b.PeekMulti(offsetSizes);
        return ReadBytesFromCmdAsync(cmd, totalSize, token);
    }

    /// <summary>
    /// Writes bytes to memory using the specified command builder.
    /// 使用指定的命令构建器向内存写入字节。
    /// </summary>
    /// <param name="b">The command builder. 命令构建器。</param>
    /// <param name="data">The data to write. 要写入的数据。</param>
    /// <param name="offset">The memory offset. 内存偏移量。</param>
    /// <param name="token">Cancellation token. 取消令牌。</param>
    private async Task Write(ICommandBuilder b, byte[] data, ulong offset, CancellationToken token)
    {
        if (data.Length <= MaximumTransferSize)
        {
            var cmd = b.Poke(offset, data);
            await SendAsync(cmd, token).ConfigureAwait(false);
            return;
        }
        int byteCount = data.Length;
        for (int i = 0; i < byteCount; i += MaximumTransferSize)
        {
            var length = byteCount - i;
            if (length > MaximumTransferSize)
                length = MaximumTransferSize;
            var cmd = GetPoke(b, data, offset, i, length);
            await SendAsync(cmd, token).ConfigureAwait(false);
            await Task.Delay((MaximumTransferSize / DelayFactor) + BaseDelay, token).ConfigureAwait(false);
        }
    }

    /// <summary>
    /// Creates a poke command for a data slice.
    /// 为数据切片创建写入命令。
    /// </summary>
    private static byte[] GetPoke(ICommandBuilder b, byte[] data, ulong offset, int i, int length)
    {
        var slice = data.AsSpan(i, length);
        return b.Poke(offset + (uint)i, slice);
    }

    /// <inheritdoc/>
    public async Task<byte[]> ReadRaw(byte[] command, int length, CancellationToken token)
    {
        await SendAsync(command, token).ConfigureAwait(false);
        var buffer = new byte[length];
        await Connection.ReceiveAsync(buffer, token);
        return buffer;
    }

    /// <inheritdoc/>
    public async Task SendRaw(byte[] command, CancellationToken token)
    {
        await SendAsync(command, token).ConfigureAwait(false);
    }

    /// <inheritdoc/>
    public Task<byte[]> PointerPeek(int size, IEnumerable<long> jumps, CancellationToken token)
    {
        return ReadBytesFromCmdAsync(SwitchCommand.PointerPeek(jumps, size), size, token);
    }

    /// <inheritdoc/>
    public async Task PointerPoke(byte[] data, IEnumerable<long> jumps, CancellationToken token)
    {
        await SendAsync(SwitchCommand.PointerPoke(jumps, data), token).ConfigureAwait(false);
    }

    /// <inheritdoc/>
    public async Task<ulong> PointerAll(IEnumerable<long> jumps, CancellationToken token)
    {
        var offsetBytes = await ReadBytesFromCmdAsync(SwitchCommand.PointerAll(jumps), sizeof(ulong), token).ConfigureAwait(false);
        Array.Reverse(offsetBytes, 0, 8);
        return BitConverter.ToUInt64(offsetBytes, 0);
    }

    /// <inheritdoc/>
    public async Task<ulong> PointerRelative(IEnumerable<long> jumps, CancellationToken token)
    {
        var offsetBytes = await ReadBytesFromCmdAsync(SwitchCommand.PointerRelative(jumps), sizeof(ulong), token).ConfigureAwait(false);
        Array.Reverse(offsetBytes, 0, 8);
        return BitConverter.ToUInt64(offsetBytes, 0);
    }
}
