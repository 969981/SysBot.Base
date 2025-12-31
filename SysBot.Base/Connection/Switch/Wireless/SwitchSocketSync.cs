using System;
using System.Buffers;
using System.Threading;
using static SysBot.Base.SwitchOffsetTypeUtil;

namespace SysBot.Base;

/// <summary>
/// 通过套接字（Wi-Fi）连接到托管sys-module的Nintendo Switch / Connection to a Nintendo Switch hosting the sys-module via a socket (Wi-Fi)
/// </summary>
/// <remarks>
/// 以同步方式执行交互，适用于简单的顺序操作场景
/// Interactions are performed synchronously, suitable for simple sequential operation scenarios
/// </remarks>
public sealed class SwitchSocketSync(IWirelessConnectionConfig cfg) : SwitchSocket(cfg), ISwitchConnectionSync
{
    /// <summary>
    /// 连接到Switch设备 / Connects to Switch device
    /// </summary>
    /// <exception cref="Exception">连接失败时抛出 / Thrown when connection fails</exception>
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

    /// <summary>
    /// 断开与Switch设备的连接 / Disconnects from Switch device
    /// </summary>
    /// <exception cref="Exception">断开连接失败时抛出 / Thrown when disconnection fails</exception>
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

    public ulong GetHeapBase()
    {
        Send(SwitchCommand.GetHeapBase());
        byte[] baseBytes = ReadResponse(8);
        Array.Reverse(baseBytes, 0, 8);
        return BitConverter.ToUInt64(baseBytes, 0);
    }

    public ulong GetMainNsoBase()
    {
        Send(SwitchCommand.GetMainNsoBase());
        byte[] baseBytes = ReadResponse(8);
        Array.Reverse(baseBytes, 0, 8);
        return BitConverter.ToUInt64(baseBytes, 0);
    }

    public byte[] ReadBytes(uint offset, int length) => Read(Heap, offset, length);

    public byte[] ReadBytesAbsolute(ulong offset, int length) => Read(Absolute, offset, length);

    public byte[] ReadBytesMain(ulong offset, int length) => Read(Main, offset, length);

    public override void Reset()
    {
        if (Connected)
            Disconnect();
        else
            InitializeSocket();
        Connect();
    }

    public int Send(byte[] buffer) => Connection.Send(buffer);

    public void WriteBytes(ReadOnlySpan<byte> data, uint offset) => Write(Heap, data, offset);

    public void WriteBytesAbsolute(ReadOnlySpan<byte> data, ulong offset) => Write(Absolute, data, offset);

    public void WriteBytesMain(ReadOnlySpan<byte> data, ulong offset) => Write(Main, data, offset);

    private static byte[] DecodeResult(ReadOnlyMemory<byte> buffer, int length)
    {
        var result = new byte[length];
        var span = buffer.Span[..^1]; // Last byte is always a terminator
        Decoder.LoadHexBytesTo(span, result, 2);
        return result;
    }

    private int Read(byte[] buffer, int size) => Connection.Receive(buffer, size, 0);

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

    private byte[] ReadResponse(int length)
    {
        // give it time to push data back
        Thread.Sleep((MaximumTransferSize / DelayFactor) + BaseDelay);
        var size = (length * 2) + 1;
        var buffer = ArrayPool<byte>.Shared.Rent(size);
        var _ = Read(buffer, size);
        var mem = buffer.AsMemory(0, size);
        var result = DecodeResult(mem, length);
        ArrayPool<byte>.Shared.Return(buffer, true);
        return result;
    }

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
