namespace SysBot.Base;

/// <summary>
/// Concepts and properties to describe a connection with a console, without explicitly interacting with it.
/// 描述与主机连接的概念和属性,而不显式与其交互。
/// </summary>
public interface IConsoleConnection
{
    /// <summary>
    /// Internal differentiation for the Bot
    /// Bot 的内部标识符
    /// </summary>
    string Name { get; }

    /// <summary>
    /// Customized Label for the bot (potentially based on in-game values).
    /// Bot 的自定义标签(可能基于游戏内的值)。
    /// </summary>
    string Label { get; set; }

    /// <summary>
    /// Connects to the device.
    /// 连接到设备。
    /// </summary>
    void Connect();

    /// <summary>
    /// Resets the connection to the device, usually by calling <see cref="Disconnect"/> then <see cref="Connect"/> in a clean manner.
    /// 重置与设备的连接,通常通过按顺序调用 <see cref="Disconnect"/> 然后 <see cref="Connect"/> 来完成。
    /// </summary>
    void Reset();

    /// <summary>
    /// Disconnects from the device.
    /// 断开与设备的连接。
    /// </summary>
    void Disconnect();

    /// <summary>
    /// Indicates if the device is currently connected.
    /// 指示设备当前是否已连接。
    /// </summary>
    /// <remarks>
    /// Sometimes might not check the connection status, rather if it has been called to <see cref="Connect"/> without <see cref="Disconnect"/> being called yet.
    /// 有时可能不检查连接状态,而是检查是否已调用 <see cref="Connect"/> 但尚未调用 <see cref="Disconnect"/>。
    /// </remarks>
    bool Connected { get; }

    /// <summary>
    /// Logs a message for the connection.
    /// 为连接记录消息。
    /// </summary>
    /// <param name="message">Anything you want the bot to log. 您希望 Bot 记录的任何内容。</param>
    void Log(string message);

    /// <summary>
    /// Logs an information message for the connection.
    /// 为连接记录信息消息。
    /// </summary>
    /// <param name="message">The information message to log. 要记录的信息消息。</param>
    void LogInfo(string message);

    /// <summary>
    /// Logs an error message for the connection.
    /// 为连接记录错误消息。
    /// </summary>
    /// <param name="message">The error message to log. 要记录的错误消息。</param>
    void LogError(string message);

    /// <summary>
    /// Maximum amount of data to be sent in a single packet to the device.
    /// 单个数据包向设备发送的最大数据量。
    /// </summary>
    /// <remarks>
    /// Whenever the amount of data to be sent exceeds this amount, the data payload is split into smaller chunks.
    /// 当要发送的数据量超过此数量时,数据负载将被拆分为较小的块。
    /// </remarks>
    int MaximumTransferSize { get; set; }

    /// <summary>
    /// Base amount of time (in milliseconds) to wait when sending successive commands.
    /// 发送连续命令时等待的基本时间(以毫秒为单位)。
    /// </summary>
    int BaseDelay { get; set; }

    /// <summary>
    /// Slows down the communication for successive commands by dividing the packet length to get a delay (in milliseconds).
    /// 通过除以数据包长度来获取延迟(以毫秒为单位),从而减慢连续命令的通信速度。
    /// </summary>
    /// <remarks>
    /// Set this value >= the <see cref="MaximumTransferSize"/> to result in 0 bonus delay.
    /// 将此值设置为 >= <see cref="MaximumTransferSize"/> 以获得 0 额外延迟。
    /// </remarks>
    int DelayFactor { get; set; }
}
