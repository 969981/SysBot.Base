namespace SysBot.Base;

/// <summary>
/// 包含与其他无线设备通信的详细信息 / Contains details for communicating with another wireless device
/// </summary>
/// <remarks>
/// 定义了Wi-Fi连接所需的基本网络参数
/// Defines basic network parameters required for Wi-Fi connections
/// </remarks>
public interface IWirelessConnectionConfig
{
    /// <summary>
    /// IP地址（格式：X.X.X.X） / IP Address (format: X.X.X.X)
    /// </summary>
    string IP { get; init; }

    /// <summary>
    /// 端口号 / Port number
    /// </summary>
    int Port { get; init; }
}
