using System.Net.Sockets;

namespace SysBot.Base;

/// <summary>
/// Abstract class representing the communication over a Wi-Fi socket.
/// 表示通过 Wi-Fi 套接字进行通信的抽象类。
/// </summary>
public abstract class SwitchSocket : IConsoleConnection
{
    /// <summary>
    /// The underlying socket connection.
    /// 底层套接字连接。
    /// </summary>
    protected Socket Connection { get; private set; }

    /// <summary>
    /// The wireless connection configuration information.
    /// 无线连接配置信息。
    /// </summary>
    protected readonly IWirelessConnectionConfig Info;

    private readonly ProtocolType Protocol;
    private readonly SocketType Type;

    /// <inheritdoc/>
    public string Name { get; }

    /// <inheritdoc/>
    public string Label { get; set; }

    /// <inheritdoc/>
    public bool Connected => Connection.Connected;

    /// <inheritdoc/>
    public int MaximumTransferSize { get; set; } = 0x1C0;

    /// <inheritdoc/>
    public int BaseDelay { get; set; } = 64;

    /// <inheritdoc/>
    public int DelayFactor { get; set; } = 256;

    /// <summary>
    /// Initializes a new instance of the <see cref="SwitchSocket"/> class.
    /// 初始化 <see cref="SwitchSocket"/> 类的新实例。
    /// </summary>
    /// <param name="wi">The wireless connection configuration. 无线连接配置。</param>
    /// <param name="type">The socket type. 套接字类型。</param>
    /// <param name="protocol">The protocol type. 协议类型。</param>
    protected SwitchSocket(IWirelessConnectionConfig wi, SocketType type = SocketType.Stream, ProtocolType protocol = ProtocolType.Tcp)
    {
        Type = type;
        Protocol = protocol;
        Connection = new Socket(type, protocol);
        Info = wi;
        Name = Label = wi.IP;
    }

    /// <inheritdoc/>
    public void Log(string message) => LogInfo(message);

    /// <inheritdoc/>
    public void LogInfo(string message) => LogUtil.LogInfo(message, Label);

    /// <inheritdoc/>
    public void LogError(string message) => LogUtil.LogError(message, Label);

    /// <inheritdoc/>
    public abstract void Connect();

    /// <inheritdoc/>
    public abstract void Reset();

    /// <inheritdoc/>
    public abstract void Disconnect();

    /// <summary>
    /// Initializes or reinitializes the socket connection.
    /// 初始化或重新初始化套接字连接。
    /// </summary>
    public void InitializeSocket() => Connection = new Socket(Type, Protocol);
}
