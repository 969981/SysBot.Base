using System;
using System.Net;
using static SysBot.Base.SwitchProtocol;

namespace SysBot.Base;

/// <summary>
/// Represents the connection details (but not the communication implementation) for the connection.
/// 表示连接的连接详细信息(但不是通信实现)。
/// </summary>
public record SwitchConnectionConfig : ISwitchConnectionConfig, IWirelessConnectionConfig
{
    /// <inheritdoc/>
    public SwitchProtocol Protocol { get; set; }

    /// <inheritdoc/>
    public string IP { get; init; } = string.Empty;

    /// <inheritdoc/>
    public int Port { get; init; } = 6000;

    /// <inheritdoc/>
    public bool UseCRLF => Protocol is WiFi;

    /// <summary>
    /// Validates whether the connection configuration is valid based on the protocol.
    /// 根据协议验证连接配置是否有效。
    /// </summary>
    /// <returns>True if the configuration is valid; otherwise, false. 如果配置有效则为 true,否则为 false。</returns>
    public bool IsValid() => Protocol switch
    {
        WiFi => IPAddress.TryParse(IP, out _),
        USB => Port < ushort.MaxValue,
        _ => false,
    };

    /// <summary>
    /// Checks if the configuration matches a magic string (IP address for WiFi, port for USB).
    /// 检查配置是否匹配魔术字符串(WiFi 的 IP 地址,USB 的端口)。
    /// </summary>
    /// <param name="magic">The magic string to match. 要匹配的魔术字符串。</param>
    /// <returns>True if matches; otherwise, false. 如果匹配则为 true,否则为 false。</returns>
    public bool Matches(string magic) => Protocol switch
    {
        WiFi => IPAddress.TryParse(magic, out var val) && val.ToString() == IP,
        USB => magic == Port.ToString(),
        _ => false,
    };

    /// <inheritdoc/>
    public IConsoleBotConfig GetInnerConfig() => this;

    /// <summary>
    /// Returns a string representation of the connection details.
    /// 返回连接详细信息的字符串表示形式。
    /// </summary>
    /// <returns>IP address for WiFi, port for USB. WiFi 的 IP 地址,USB 的端口。</returns>
    public override string ToString() => Protocol switch
    {
        WiFi => IP,
        USB => Port.ToString(),
        _ => throw new ArgumentOutOfRangeException(nameof(SwitchProtocol)),
    };

    /// <summary>
    /// Creates an asynchronous Switch connection based on the protocol.
    /// 根据协议创建异步 Switch 连接。
    /// </summary>
    /// <returns>An asynchronous Switch connection instance. 异步 Switch 连接实例。</returns>
    public ISwitchConnectionAsync CreateAsynchronous() => Protocol switch
    {
        WiFi => SwitchSocketAsync.CreateInstance(this),
        USB => new SwitchUSBAsync(Port),
        _ => throw new ArgumentOutOfRangeException(nameof(SwitchProtocol), Protocol, null),
    };

    /// <summary>
    /// Creates a synchronous Switch connection based on the protocol.
    /// 根据协议创建同步 Switch 连接。
    /// </summary>
    /// <returns>A synchronous Switch connection instance. 同步 Switch 连接实例。</returns>
    public ISwitchConnectionSync CreateSync() => Protocol switch
    {
        WiFi => new SwitchSocketSync(this),
        USB => new SwitchUSBSync(Port),
        _ => throw new ArgumentOutOfRangeException(nameof(SwitchProtocol), Protocol, null),
    };
}
