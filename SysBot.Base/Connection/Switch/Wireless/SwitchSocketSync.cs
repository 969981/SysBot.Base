using System;
using System.Buffers;
using System.Threading;
using static SysBot.Base.SwitchOffsetTypeUtil;

namespace SysBot.Base;

/// <summary>
/// Connection to a Nintendo Switch hosting the sys-module via a socket (Wi-Fi).
/// 通过套接字 (Wi-Fi) 连接到托管 sys-module 的 Nintendo Switch。
/// </summary>
/// <remarks>
/// Interactions are performed synchronously.
/// 交互以同步方式执行。
/// </remarks>
public sealed class SwitchSocketSync(IWirelessConnectionConfig cfg) : SwitchSocket(cfg), ISwitchConnectionSync
{
    /// <inheritdoc/>
    public override void Connect()
    {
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
        Log("Disconnected!");
        InitializeSocket();
    }

    /// <summary>
    /// Reads data from the socket synchronously.
    /// 从套接字同步读取数据。
    /// </summary>
    private int Read(byte[] buffer, int size) => Connection.Receive(buffer, size, 0);

    /// <inheritdoc/>
    public int Send(byte[] buffer) => Connection.Send(buffer);

    /// <summary>
    /// Reads and decodes a response from the socket.
    /// 从套接字读取并解码响应。
    /// </summary>
    /// <param name="length">The expected length of the decoded response. 解码响应的预期长度。</param>
    /// <returns>The decoded response bytes. 解码后的响应字节。</returns>
    private byte[] ReadResponse(int length)
    {
        // give it time to push data back 给它时间推送数据
        Thread.Sleep((MaximumTransferSize / DelayFactor) + BaseDelay);
        var size = (length * 2) + 1;
        var buffer = ArrayPool<byte>.Shared.Rent(size);
        _ = Read(buffer, size);
        var mem = buffer.AsMemory(0, size);
        var result = DecodeResult(mem, length);
        ArrayPool<byte>.Shared.Return(buffer, true);
        return result;
    }

    /// <summary>
    /// Decodes the hex-encoded result buffer.
    /// 解码十六进制编码的结果缓冲区。
    /// </summary>
    private static byte[] DecodeResult(ReadOnlyMemory<byte> buffer, int length)
    {
        var result = new byte[length];
        var span = buffer.Span[..^1]; // Last byte is always a terminator 最后一个字节始终是终止符
        Decoder.LoadHexBytesTo(span, result, 2);
        return result;
    }

    /// <inheritdoc/>
    public ulong GetMainNsoBase()
    {
        Send(SwitchCommand.GetMainNsoBase());
        byte[] baseBytes = ReadResponse(8);
        Array.Reverse(baseBytes, 0, 8);
        return BitConverter.ToUInt64(baseBytes, 0);
    }

    /// <inheritdoc/>
    public ulong GetHeapBase()
    {
        Send(SwitchCommand.GetHeapBase());
        byte[] baseBytes = ReadResponse(8);
        Array.Reverse(baseBytes, 0, 8);
        return BitConverter.ToUInt64(baseBytes, 0);
    }

    /// <inheritdoc/>
    public byte[] ReadBytes(uint offset, int length) => Read(Heap, offset, length);

    /// <inheritdoc/>
    public byte[] ReadBytesMain(ulong offset, int length) => Read(Main, offset, length);

    /// <inheritdoc/>
    public byte[] ReadBytesAbsolute(ulong offset, int length) => Read(Absolute, offset, length);

    /// <inheritdoc/>
    public void WriteBytes(ReadOnlySpan<byte> data, uint offset) => Write(Heap, data, offset);

    /// <inheritdoc/>
    public void WriteBytesMain(ReadOnlySpan<byte> data, ulong offset) => Write(Main, data, offset);

    /// <inheritdoc/>
    public void WriteBytesAbsolute(ReadOnlySpan<byte> data, ulong offset) => Write(Absolute, data, offset);

    /// <summary>
    /// Reads bytes from memory using the specified command builder.
    /// 使用指定的命令构建器从内存读取字节。
    /// </summary>
    private byte[] Read(ICommandBuilder b, ulong offset, int length)
    {
        if (length <= MaximumTransferSize)
        {
            var cmd = b.Peek(offset, length);
            Send(cmd);
            return ReadResponse(length);
        }

        byte[] result = new byte[length];
        for (int i = 0; i < length; i += MaximumTransferSize)
        {
            int len = MaximumTransferSize;
            int delta = length - i;
            if (delta < MaximumTransferSize)
                len = delta;

            var cmd = b.Peek(offset + (uint)i, len);
            Send(cmd);
            var bytes = ReadResponse(len);
            bytes.CopyTo(result, i);
        }
        return result;
    }

    /// <summary>
    /// Writes bytes to memory using the specified command builder.
    /// 使用指定的命令构建器向内存写入字节。
    /// </summary>
    private void Write(ICommandBuilder b, ReadOnlySpan<byte> data, ulong offset)
    {
        if (data.Length <= MaximumTransferSize)
        {
            var cmd = b.Poke(offset, data);
            Send(cmd);
            return;
        }
        while (data.Length != 0)
        {
            var length = Math.Min(data.Length, MaximumTransferSize);
            var slice = data[..length];
            var cmd = b.Poke(offset, slice);
            Send(cmd);

            data = data[length..];
            offset += (uint)length;
            Thread.Sleep((MaximumTransferSize / DelayFactor) + BaseDelay);
        }
    }
}
