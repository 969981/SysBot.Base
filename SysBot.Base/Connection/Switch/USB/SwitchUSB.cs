using LibUsbDotNet;
using LibUsbDotNet.Main;
using System;
using System.Collections.Generic;
using System.Runtime.InteropServices;
using System.Threading;

namespace SysBot.Base;

/// <summary>
/// Abstract class representing the communication over USB.
/// 表示通过 USB 进行通信的抽象类。
/// </summary>
public abstract class SwitchUSB : IConsoleConnection
{
    /// <inheritdoc/>
    public string Name { get; }

    /// <inheritdoc/>
    public string Label { get; set; }

    /// <inheritdoc/>
    public bool Connected { get; protected set; }

    private readonly int Port;

    /// <summary>
    /// Initializes a new instance of the <see cref="SwitchUSB"/> class.
    /// 初始化 <see cref="SwitchUSB"/> 类的新实例。
    /// </summary>
    /// <param name="port">The USB port number. USB 端口号。</param>
    protected SwitchUSB(int port)
    {
        Port = port;
        Name = Label = $"USB-{port}";
    }

    /// <inheritdoc/>
    public void Log(string message) => LogInfo(message);

    /// <inheritdoc/>
    public void LogInfo(string message) => LogUtil.LogInfo(message, Label);

    /// <inheritdoc/>
    public void LogError(string message) => LogUtil.LogError(message, Label);

    private UsbDevice? SwDevice;
    private UsbEndpointReader? reader;
    private UsbEndpointWriter? writer;

    /// <inheritdoc/>
    public int MaximumTransferSize { get; set; } = 0x1C0;

    /// <inheritdoc/>
    public int BaseDelay { get; set; } = 1;

    /// <inheritdoc/>
    public int DelayFactor { get; set; } = 1000;

    private readonly object _sync = new();
    private static readonly object _registry = new();

    /// <inheritdoc/>
    public void Reset()
    {
        Disconnect();
        Connect();
    }

    /// <inheritdoc/>
    public void Connect()
    {
        SwDevice = TryFindUSB();
        if (SwDevice == null)
            throw new Exception("USB device not found.");
        if (SwDevice is not IUsbDevice usb)
            throw new Exception("Device is using a WinUSB driver. Use libusbK and create a filter.");

        lock (_sync)
        {
            // UsbRegistryInfo is only supported on Windows.
            // UsbRegistryInfo 仅在 Windows 上受支持。
            if (RuntimeInformation.IsOSPlatform(OSPlatform.Windows) && !usb.UsbRegistryInfo!.IsAlive)
                usb.ResetDevice();

            if (usb.IsOpen)
                usb.Close();
            usb.Open();

            usb.SetConfiguration(1);
            bool resagain = usb.ClaimInterface(0);
            if (!resagain)
            {
                usb.ReleaseInterface(0);
                usb.ClaimInterface(0);
            }

            reader = SwDevice.OpenEndpointReader(ReadEndpointID.Ep01);
            writer = SwDevice.OpenEndpointWriter(WriteEndpointID.Ep01);
        }
    }

    /// <summary>
    /// Attempts to find the USB device.
    /// 尝试查找 USB 设备。
    /// </summary>
    /// <returns>The USB device if found; otherwise, null. 如果找到则返回 USB 设备,否则返回 null。</returns>
    private UsbDevice? TryFindUSB()
    {
        lock (_registry)
        {
            foreach (var device in UsbDevice.AllLibUsbDevices)
            {
                if (device is not UsbRegistry ur)
                    continue;
                if (ur.Vid != 0x057E)
                    continue;
                if (ur.Pid != 0x3000)
                    continue;

                // Only Windows supports reading the port number from the registry.
                // 只有 Windows 支持从注册表读取端口号。
                if (RuntimeInformation.IsOSPlatform(OSPlatform.Windows))
                {
                    ur.DeviceProperties.TryGetValue("Address", out var addr);
                    if (Port.ToString() != addr?.ToString())
                        continue;
                }

                return ur.Device;
            }
        }
        return null;
    }

    /// <inheritdoc/>
    public void Disconnect()
    {
        lock (_sync)
        {
            if (SwDevice is { IsOpen: true } x)
            {
                if (x is IUsbDevice wholeUsbDevice)
                {
                    if (!wholeUsbDevice.UsbRegistryInfo.IsAlive)
                        wholeUsbDevice.ResetDevice();
                    wholeUsbDevice.ReleaseInterface(0);
                }
                x.Close();
            }

            reader?.Dispose();
            writer?.Dispose();
        }
    }

    /// <summary>
    /// Sends a buffer to the USB device.
    /// 向 USB 设备发送缓冲区。
    /// </summary>
    /// <param name="buffer">The buffer to send. 要发送的缓冲区。</param>
    /// <returns>The number of bytes sent. 已发送的字节数。</returns>
    public int Send(byte[] buffer)
    {
        lock (_sync)
            return SendInternal(buffer);
    }

    /// <summary>
    /// Reads data from the USB device.
    /// 从 USB 设备读取数据。
    /// </summary>
    /// <param name="buffer">The buffer to read into. 要读入的缓冲区。</param>
    /// <returns>The number of bytes read. 已读取的字节数。</returns>
    public int Read(byte[] buffer)
    {
        lock (_sync)
            return ReadInternal(buffer);
    }

    /// <summary>
    /// Reads bytes from memory using the specified command builder.
    /// 使用指定的命令构建器从内存读取字节。
    /// </summary>
    protected byte[] Read(ICommandBuilder b, ulong offset, int length)
    {
        var cmd = b.Peek(offset, length, false);
        SendInternal(cmd);
        return ReadBulkUSB();
    }

    /// <summary>
    /// Reads multiple memory regions in a single operation.
    /// 在单个操作中读取多个内存区域。
    /// </summary>
    protected byte[] ReadMulti(ICommandBuilder b, IReadOnlyDictionary<ulong, int> offsetSizes)
    {
        var cmd = b.PeekMulti(offsetSizes, false);
        SendInternal(cmd);
        return ReadBulkUSB();
    }

    /// <summary>
    /// Reads bulk data from the USB device.
    /// 从 USB 设备读取批量数据。
    /// </summary>
    /// <returns>The read data. 读取的数据。</returns>
    protected byte[] ReadBulkUSB()
    {
        // Give it time to push back.
        // 给它时间推送数据。
        Thread.Sleep(1);

        lock (_sync)
        {
            if (reader == null)
                throw new Exception("USB device not found or not connected.");

            // Let usb-botbase tell us the response size.
            // 让 usb-botbase 告诉我们响应大小。
            byte[] sizeOfReturn = new byte[4];
            reader.Read(sizeOfReturn, 5000, out _);

            int size = BitConverter.ToInt32(sizeOfReturn, 0);
            byte[] buffer = new byte[size];

            // Loop until we have read everything.
            // 循环直到读取所有内容。
            int transfSize = 0;
            while (transfSize < size)
            {
                Thread.Sleep(1);
                var ec = reader.Read(buffer, transfSize, Math.Min(reader.ReadBufferSize, size - transfSize), 5000, out int lenVal);
                if (ec != ErrorCode.None)
                {
                    Disconnect();
                    throw new Exception(UsbDevice.LastErrorString);
                }
                transfSize += lenVal;
            }
            return buffer;
        }
    }

    /// <summary>
    /// Writes bytes to memory using the specified command builder.
    /// 使用指定的命令构建器向内存写入字节。
    /// </summary>
    protected void Write(ICommandBuilder b, ReadOnlySpan<byte> data, ulong offset)
    {
        if (data.Length > MaximumTransferSize)
            WriteLarge(b, data, offset);
        else
            WriteSmall(b, data, offset);
    }

    /// <summary>
    /// Writes a small amount of data to memory.
    /// 向内存写入少量数据。
    /// </summary>
    public void WriteSmall(ICommandBuilder b, ReadOnlySpan<byte> data, ulong offset)
    {
        lock (_sync)
        {
            var cmd = b.Poke(offset, data, false);
            SendInternal(cmd);
            Thread.Sleep(1);
        }
    }

    /// <summary>
    /// Internal method to read data from the USB device.
    /// 从 USB 设备读取数据的内部方法。
    /// </summary>
    private int ReadInternal(byte[] buffer)
    {
        byte[] sizeOfReturn = new byte[4];
        if (reader == null)
            throw new Exception("USB device not found or not connected.");

        reader.Read(sizeOfReturn, 5000, out _);
        reader.Read(buffer, 5000, out var lenVal);
        return lenVal;
    }

    /// <summary>
    /// Internal method to send data to the USB device.
    /// 向 USB 设备发送数据的内部方法。
    /// </summary>
    private int SendInternal(byte[] buffer)
    {
        if (writer == null)
            throw new Exception("USB device not found or not connected.");

        uint pack = (uint)buffer.Length + 2;
        var ec = writer.Write(BitConverter.GetBytes(pack), 2000, out _);
        if (ec != ErrorCode.None)
        {
            Disconnect();
            throw new Exception(UsbDevice.LastErrorString);
        }
        ec = writer.Write(buffer, 2000, out var l);
        if (ec != ErrorCode.None)
        {
            Disconnect();
            throw new Exception(UsbDevice.LastErrorString);
        }
        return l;
    }

    /// <summary>
    /// Writes a large amount of data to memory in chunks.
    /// 以块的形式向内存写入大量数据。
    /// </summary>
    private void WriteLarge(ICommandBuilder b, ReadOnlySpan<byte> data, ulong offset)
    {
        while (data.Length != 0)
        {
            var length = Math.Min(data.Length, MaximumTransferSize);
            var slice = data[..length];
            WriteSmall(b, slice, offset);

            data = data[length..];
            offset += (uint)length;
            Thread.Sleep((MaximumTransferSize / DelayFactor) + BaseDelay);
        }
    }
}
