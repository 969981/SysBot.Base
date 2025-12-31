using System;
using static SysBot.Base.SwitchOffsetTypeUtil;

namespace SysBot.Base;

/// <summary>
/// 通过USB连接到托管sys-module的Nintendo Switch / Connection to a Nintendo Switch hosting the sys-module via USB
/// </summary>
/// <remarks>
/// 以同步方式执行交互，使用usb-botbase协议
/// Interactions are performed synchronously, using usb-botbase protocol
/// </remarks>
public sealed class SwitchUSBSync(int Port) : SwitchUSB(Port), ISwitchConnectionSync
{
    public ulong GetHeapBase()
    {
        Send(SwitchCommand.GetHeapBase(false));
        byte[] baseBytes = ReadBulkUSB();
        return BitConverter.ToUInt64(baseBytes, 0);
    }

    public ulong GetMainNsoBase()
    {
        Send(SwitchCommand.GetMainNsoBase(false));
        byte[] baseBytes = ReadBulkUSB();
        return BitConverter.ToUInt64(baseBytes, 0);
    }

    public byte[] ReadBytes(uint offset, int length) => Read(Heap, offset, length);

    public byte[] ReadBytesAbsolute(ulong offset, int length) => Read(Absolute, offset, length);

    public byte[] ReadBytesMain(ulong offset, int length) => Read(Main, offset, length);

    public void WriteBytes(ReadOnlySpan<byte> data, uint offset) => Write(Heap, data, offset);

    public void WriteBytesAbsolute(ReadOnlySpan<byte> data, ulong offset) => Write(Absolute, data, offset);

    public void WriteBytesMain(ReadOnlySpan<byte> data, ulong offset) => Write(Main, data, offset);
}
