namespace SysBot.Base;

/// <summary>
/// 描述与控制台连接的概念和属性，但不显式与其交互 / Concepts and properties to describe a connection with a console, without explicitly interacting with it
/// </summary>
/// <remarks>
/// 定义了控制台连接的基本属性和方法，但不包含实际的通信逻辑
/// Defines basic properties and methods for console connections without including actual communication logic
/// </remarks>
public interface IConsoleConnection
{
    /// <summary>
    /// 发送连续命令时等待的基本时间（毫秒） / Base amount of time (in milliseconds) to wait when sending successive commands
    /// </summary>
    int BaseDelay { get; set; }

    /// <summary>
    /// 指示设备当前是否已连接 / Indicates if the device is currently connected
    /// </summary>
    /// <remarks>
    /// 有时可能不检查实际连接状态，而是检查是否调用了 <see cref="Connect"/> 且尚未调用 <see cref="Disconnect"/>
    /// Sometimes might not check the connection status, rather if it has been called to <see cref="Connect"/> without <see cref="Disconnect"/> being called yet
    /// </remarks>
    bool Connected { get; }

    /// <summary>
    /// 通过将数据包长度除以此值来减缓连续命令的通信速度，得到延迟时间（毫秒） / Slows down the communication for successive commands by dividing the packet length to get a delay (in milliseconds)
    /// </summary>
    /// <remarks>
    /// 将此值设置为 >= <see cref="MaximumTransferSize"/> 将导致0额外延迟
    /// Set this value >= the <see cref="MaximumTransferSize"/> to result in 0 bonus delay
    /// </remarks>
    int DelayFactor { get; set; }

    /// <summary>
    /// Bot的自定义标签（可能基于游戏内的值） / Customized Label for the bot (potentially based on in-game values)
    /// </summary>
    string Label { get; set; }

    /// <summary>
    /// 单个数据包中可发送到设备的最大数据量 / Maximum amount of data to be sent in a single packet to the device
    /// </summary>
    /// <remarks>
    /// 当要发送的数据量超过此值时，数据有效载荷将被拆分为较小的块
    /// Whenever the amount of data to be sent exceeds this amount, the data payload is split into smaller chunks
    /// </remarks>
    int MaximumTransferSize { get; set; }

    /// <summary>
    /// Bot的内部区分标识 / Internal differentiation for the Bot
    /// </summary>
    string Name { get; }

    /// <summary>
    /// 连接到设备 / Connects to the device
    /// </summary>
    void Connect();

    /// <summary>
    /// 断开与设备的连接 / Disconnects from the device
    /// </summary>
    void Disconnect();

    /// <summary>
    /// 为连接记录消息 / Logs a message for the connection
    /// </summary>
    /// <param name="message">您希望Bot记录的任何内容 / Anything you want the bot to log</param>
    void Log(string message);

    /// <summary>
    /// 为连接记录错误消息 / Logs an error message for the connection
    /// </summary>
    /// <param name="message">错误消息 / Error message</param>
    void LogError(string message);

    /// <summary>
    /// 为连接记录信息消息 / Logs an information message for the connection
    /// </summary>
    /// <param name="message">信息消息 / Information message</param>
    void LogInfo(string message);

    /// <summary>
    /// 重置与设备的连接，通常通过以干净的方式调用 <see cref="Disconnect"/> 然后 <see cref="Connect"/> / Resets the connection to the device, usually by calling <see cref="Disconnect"/> then <see cref="Connect"/> in a clean manner
    /// </summary>
    void Reset();
}
