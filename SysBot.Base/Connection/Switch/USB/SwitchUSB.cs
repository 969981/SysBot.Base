using LibUsbDotNet;
using LibUsbDotNet.Main;
using System;
using System.Collections.Generic;
using System.Threading;

namespace SysBot.Base;

/// <summary>
/// 通过USB通信的抽象基类 / Abstract class representing the communication over USB
/// </summary>
/// <remarks>
/// 为USB连接提供基础的LibUsb管理功能，支持usb-botbase协议
/// Provides basic LibUsb management functionality for USB connections, supports usb-botbase protocol
/// </remarks>
public abstract class SwitchUSB : IConsoleConnection
{
    /// <summary>
    /// USB设备注册表的全局锁 / Global lock for USB device registry
    /// </summary>
    private static readonly object _registry = new();

    /// <summary>
    /// 实例级别的同步锁 / Instance-level synchronization lock
    /// </summary>
    private readonly object _sync = new();

    /// <summary>
    /// USB端口号 / USB port number
    /// </summary>
    private readonly int Port;

    /// <summary>
    /// USB端点读取器 / USB endpoint reader
    /// </summary>
    private UsbEndpointReader? reader;

    /// <summary>
    /// USB设备对象 / USB device object
    /// </summary>
    private UsbDevice? SwDevice;

    /// <summary>
    /// USB端点写入器 / USB endpoint writer
    /// </summary>
    private UsbEndpointWriter? writer;

    /// <summary>
    /// 初始化USB连接 / Initializes USB connection
    /// </summary>
    /// <param name="port">USB端口号 / USB port number</param>
    protected SwitchUSB(int port)
    {
        Port = port;
        Name = Label = $"USB-{port}";
    }

    /// <summary>
    /// 发送连续命令时的基本延迟（毫秒） / Base delay when sending successive commands (milliseconds)
    /// </summary>
    public int BaseDelay { get; set; } = 1;

    /// <summary>
    /// 当前是否已连接 / Whether currently connected
    /// </summary>
    public bool Connected { get; protected set; }

    /// <summary>
    /// 延迟因子，用于计算额外延迟 / Delay factor for calculating additional delay
    /// </summary>
    public int DelayFactor { get; set; } = 1000;

    /// <summary>
    /// Bot的自定义标签 / Bot's custom label
    /// </summary>
    public string Label { get; set; }

    /// <summary>
    /// 单个数据包的最大传输大小 / Maximum transfer size for a single packet
    /// </summary>
    public int MaximumTransferSize { get; set; } = 0x1C0;

    /// <summary>
    /// Bot的内部名称 / Bot's internal name
    /// </summary>
    public string Name { get; }

    /// <summary>
    /// 连接到USB设备 / Connects to USB device
    /// </summary>
    /// <exception cref="Exception">设备未找到或配置错误时抛出 / Thrown when device is not found or misconfigured</exception>
    public void Connect()
    {
        SwDevice = TryFindUSB();
        if (SwDevice == null)
            throw new Exception("USB device not found.");
        if (SwDevice is not IUsbDevice usb)
            throw new Exception("Device is using a WinUSB driver. Use libusbK and create a filter.");

        lock (_sync)
        {
            if (!usb.UsbRegistryInfo.IsAlive)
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
    /// 断开USB设备连接 / Disconnects from USB device
    /// </summary>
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

    public void Log(string message) => LogInfo(message);

    public void LogError(string message) => LogUtil.LogError(Label, message);

    public void LogInfo(string message) => LogUtil.LogInfo(Label, message);

    public int Read(byte[] buffer)
    {
        lock (_sync)
            return ReadInternal(buffer);
    }

    public void Reset()
    {
        Disconnect();
        Connect();
    }

    public int Send(byte[] buffer)
    {
        lock (_sync)
            return SendInternal(buffer);
    }

    public void WriteSmall(ICommandBuilder b, ReadOnlySpan<byte> data, ulong offset)
    {
        lock (_sync)
        {
            var cmd = b.Poke(offset, data, false);
            SendInternal(cmd);
            Thread.Sleep(1);
        }
    }

    protected byte[] PixelPeekUSB()
    {
        Thread.Sleep(1);
        lock (_sync)
        {
            byte[] sizeOfReturn = new byte[4];
            if (reader == null)
                throw new Exception("USB device not found or not connected.");

            reader.Read(sizeOfReturn, 5000, out _);
            int size = BitConverter.ToInt32(sizeOfReturn, 0);
            byte[] buffer = new byte[size];
            int transfSize = 0;
            while (transfSize < size)
            {
                Thread.Sleep(1);
                var ec = reader.Read(buffer, transfSize, Math.Min(reader.ReadBufferSize, size - transfSize), 5000, out int lenVal);
                if (ec != ErrorCode.None)
                {
                    LogError($"Error while getting screenshot: {UsbDevice.LastErrorString}");
                    Disconnect();
                    break;
                }
                transfSize += lenVal;
            }
            return buffer;
        }
    }

    protected byte[] Read(ICommandBuilder b, ulong offset, int length)
    {
        var cmd = b.Peek(offset, length, false);
        SendInternal(cmd);
        return ReadBulkUSB();
    }

    protected byte[] ReadBulkUSB()
    {
        // Give it time to push back.
        Thread.Sleep(1);

        lock (_sync)
        {
            if (reader == null)
                throw new Exception("USB device not found or not connected.");

            // Let usb-botbase tell us the response size.
            byte[] sizeOfReturn = new byte[4];
            reader.Read(sizeOfReturn, 5000, out _);

            int size = BitConverter.ToInt32(sizeOfReturn, 0);
            byte[] buffer = new byte[size];

            // Loop until we have read everything.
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

    protected byte[] ReadMulti(ICommandBuilder b, IReadOnlyDictionary<ulong, int> offsetSizes)
    {
        var cmd = b.PeekMulti(offsetSizes, false);
        SendInternal(cmd);
        return ReadBulkUSB();
    }

    protected void Write(ICommandBuilder b, ReadOnlySpan<byte> data, ulong offset)
    {
        if (data.Length > MaximumTransferSize)
            WriteLarge(b, data, offset);
        else
            WriteSmall(b, data, offset);
    }

    private int ReadInternal(byte[] buffer)
    {
        byte[] sizeOfReturn = new byte[4];
        if (reader == null)
            throw new Exception("USB device not found or not connected.");

        reader.Read(sizeOfReturn, 5000, out _);
        reader.Read(buffer, 5000, out var lenVal);
        return lenVal;
    }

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

                ur.DeviceProperties.TryGetValue("Address", out var addr);
                if (Port.ToString() != addr?.ToString())
                    continue;

                return ur.Device;
            }
        }
        return null;
    }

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
