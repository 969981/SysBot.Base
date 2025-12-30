using System;
 using static SysBot.Base.SwitchOffsetTypeUtil;

namespace SysBot.Base;

/// <summary>
/// Connection to a Nintendo Switch hosting the sys-module via USB.
/// 通过 USB 连接到托管 sys-module 的 Nintendo Switch。
/// </summary>
/// <remarks>
/// Interactions are performed synchronously.
/// 交互以同步方式执行。
/// </remarks>
public sealed class SwitchUSBSync(int Port) : SwitchUSB(Port), ISwitchConnectionSync
{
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

    /// <inheritdoc/>
    public ulong GetMainNsoBase()
    {
        Send(SwitchCommand.GetMainNsoBase(false));
        byte[] baseBytes = ReadBulkUSB();
        return BitConverter.ToUInt64(baseBytes, 0);
    }

    /// <inheritdoc/>
    public ulong GetHeapBase()
    {
        Send(SwitchCommand.GetHeapBase(false));
        byte[] baseBytes = ReadBulkUSB();
        return BitConverter.ToUInt64(baseBytes, 0);
    }
}
