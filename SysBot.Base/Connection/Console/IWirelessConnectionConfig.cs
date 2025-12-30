namespace SysBot.Base;

/// <summary>
/// Contains details for communicating with another wireless device.
/// 包含与其他无线设备通信的详细信息。
/// </summary>
public interface IWirelessConnectionConfig
{
    /// <summary>
    /// IP Address (X.X.X.X)
    /// IP 地址 (X.X.X.X)
    /// </summary>
    string IP { get; init; }

    /// <summary>
    /// Port
    /// 端口
    /// </summary>
    int Port { get; init; }
}
