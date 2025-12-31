using System.Net.Sockets;

namespace SysBot.Base;

/// <summary>
/// 通过Wi-Fi套接字通信的抽象基类 / Abstract class representing the communication over a Wi-Fi socket
/// </summary>
/// <remarks>
/// 为Wi-Fi连接提供基础的Socket管理功能
/// Provides basic socket management functionality for Wi-Fi connections
/// </remarks>
public abstract class SwitchSocket : IConsoleConnection
{
    protected readonly IWirelessConnectionConfig Info;

    private readonly ProtocolType Protocol;

    private readonly SocketType Type;

    /// <summary>
    /// 初始化Switch Wi-Fi套接字连接 / Initializes Switch Wi-Fi socket connection
    /// </summary>
    /// <param name="wi">无线连接配置 / Wireless connection configuration</param>
    /// <param name="type">套接字类型（默认为Stream） / Socket type (default is Stream)</param>
    /// <param name="protocol">协议类型（默认为Tcp） / Protocol type (default is Tcp)</param>
    protected SwitchSocket(IWirelessConnectionConfig wi, SocketType type = SocketType.Stream, ProtocolType protocol = ProtocolType.Tcp)
    {
        Type = type;
        Protocol = protocol;
        Connection = new Socket(type, protocol);
        Info = wi;
        Name = Label = wi.IP;
    }

    /// <summary>
    /// 发送连续命令时的基本延迟（毫秒） / Base delay when sending successive commands (milliseconds)
    /// </summary>
    public int BaseDelay { get; set; } = 64;

    /// <summary>
    /// 当前是否已连接 / Whether currently connected
    /// </summary>
    public bool Connected => Connection.Connected;

    /// <summary>
    /// 延迟因子，用于计算额外延迟 / Delay factor for calculating additional delay
    /// </summary>
    public int DelayFactor { get; set; } = 256;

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
    /// 底层Socket连接对象 / Underlying socket connection object
    /// </summary>
    protected Socket Connection { get; private set; }

    /// <summary>
    /// 连接到设备 / Connects to the device
    /// </summary>
    public abstract void Connect();

    /// <summary>
    /// 断开与设备的连接 / Disconnects from the device
    /// </summary>
    public abstract void Disconnect();

    /// <summary>
    /// 初始化新的Socket对象 / Initializes a new socket object
    /// </summary>
    /// <remarks>
    /// 在连接重置或断开后重新创建Socket
    /// Recreates the socket after connection reset or disconnection
    /// </remarks>
    public void InitializeSocket() => Connection = new Socket(Type, Protocol);

    /// <summary>
    /// 记录日志消息 / Logs a message
    /// </summary>
    public void Log(string message) => LogInfo(message);

    /// <summary>
    /// 记录错误消息 / Logs an error message
    /// </summary>
    public void LogError(string message) => LogUtil.LogError(Label, message);

    /// <summary>
    /// 记录信息消息 / Logs an information message
    /// </summary>
    public void LogInfo(string message) => LogUtil.LogInfo(Label, message);

    /// <summary>
    /// 重置连接 / Resets the connection
    /// </summary>
    public abstract void Reset();
}
