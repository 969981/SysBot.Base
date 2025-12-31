using System;
using System.Net;
using static SysBot.Base.SwitchProtocol;

namespace SysBot.Base;

/// <summary>
/// 表示连接的详细信息（但不包含通信实现） / Represents the connection details (but not the communication implementation) for the connection
/// </summary>
/// <remarks>
/// 这是一个记录类型，包含Switch连接配置但不包含实际的通信逻辑
/// This is a record type that contains Switch connection configuration but not the actual communication logic
/// </remarks>
public record SwitchConnectionConfig : ISwitchConnectionConfig, IWirelessConnectionConfig
{
    /// <summary>
    /// 通信协议 / Communication protocol
    /// </summary>
    /// <inheritdoc/>
    public SwitchProtocol Protocol { get; set; }

    /// <summary>
    /// IP地址（WiFi连接时使用） / IP address (used for WiFi connection)
    /// </summary>
    /// <inheritdoc/>
    public string IP { get; init; } = string.Empty;

    /// <summary>
    /// 端口号（默认6000） / Port number (default 6000)
    /// </summary>
    /// <inheritdoc/>
    public int Port { get; init; } = 6000;

    /// <summary>
    /// 是否使用CRLF行结束符（WiFi协议使用，USB协议不使用） / Whether to use CRLF line terminator (used by WiFi protocol, not by USB)
    /// </summary>
    /// <inheritdoc/>
    public bool UseCRLF => Protocol is WiFi;

    /// <summary>
    /// 验证配置是否有效 / Validates if the configuration is valid
    /// </summary>
    /// <returns>配置有效返回true / Returns true if configuration is valid</returns>
    /// <remarks>
    /// WiFi协议需要有效的IP地址，USB协议需要有效的端口号
    /// WiFi protocol requires a valid IP address, USB protocol requires a valid port number
    /// </remarks>
    /// <inheritdoc/>
    public bool IsValid() => Protocol switch
    {
        WiFi => IPAddress.TryParse(IP, out _),
        USB => Port < ushort.MaxValue,
        _ => false,
    };

    /// <summary>
    /// 检查配置是否匹配指定的魔法值 / Checks if the configuration matches the specified magic value
    /// </summary>
    /// <param name="magic">要匹配的魔法值 / Magic value to match</param>
    /// <returns>匹配返回true / Returns true if matches</returns>
    /// <remarks>
    /// WiFi协议匹配IP地址，USB协议匹配端口号
    /// WiFi protocol matches IP address, USB protocol matches port number
    /// </remarks>
    /// <inheritdoc/>
    public bool Matches(string magic) => Protocol switch
    {
        WiFi => IPAddress.TryParse(magic, out var val) && val.ToString() == IP,
        USB => magic == Port.ToString(),
        _ => false,
    };

    /// <summary>
    /// 获取内部配置对象 / Gets the inner configuration object
    /// </summary>
    /// <returns>内部配置对象 / Inner configuration object</returns>
    public IConsoleBotConfig GetInnerConfig() => this;

    /// <summary>
    /// 返回配置的字符串表示 / Returns string representation of the configuration
    /// </summary>
    /// <returns>WiFi协议返回IP，USB协议返回端口号 / Returns IP for WiFi protocol, port number for USB protocol</returns>
    public override string ToString() => Protocol switch
    {
        WiFi => IP,
        USB => Port.ToString(),
        _ => throw new ArgumentOutOfRangeException(nameof(SwitchProtocol)),
    };

    /// <summary>
    /// 创建异步连接实例 / Creates an asynchronous connection instance
    /// </summary>
    /// <returns>异步连接对象 / Asynchronous connection object</returns>
    /// <exception cref="ArgumentOutOfRangeException">不支持的协议类型 / Unsupported protocol type</exception>
    /// <inheritdoc/>
    public ISwitchConnectionAsync CreateAsynchronous() => Protocol switch
    {
        WiFi => SwitchSocketAsync.CreateInstance(this),
        USB => new SwitchUSBAsync(Port),
        _ => throw new ArgumentOutOfRangeException(nameof(SwitchProtocol), Protocol, null),
    };

    /// <summary>
    /// 创建同步连接实例 / Creates a synchronous connection instance
    /// </summary>
    /// <returns>同步连接对象 / Synchronous connection object</returns>
    /// <exception cref="ArgumentOutOfRangeException">不支持的协议类型 / Unsupported protocol type</exception>
    public ISwitchConnectionSync CreateSync() => Protocol switch
    {
        WiFi => new SwitchSocketSync(this),
        USB => new SwitchUSBSync(Port),
        _ => throw new ArgumentOutOfRangeException(nameof(SwitchProtocol), Protocol, null),
    };
}
