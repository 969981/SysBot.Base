using System.Net;

namespace SysBot.Base;

/// <summary>
/// Stored config of a bot
/// Bot 的存储配置
/// </summary>
public static class BotConfigUtil
{
    /// <summary>
    /// Parses the input details into a config object.
    /// 将输入详细信息解析为配置对象。
    /// </summary>
    /// <typeparam name="T">Type of config object that implements <see cref="IWirelessConnectionConfig"/>. 实现 <see cref="IWirelessConnectionConfig"/> 的配置对象类型。</typeparam>
    /// <param name="ip">IP address string for the connection. 连接的 IP 地址字符串。</param>
    /// <param name="port">Port of the connection. 连接的端口。</param>
    /// <returns>A new configuration instance with the specified IP and port. 具有指定 IP 和端口的新配置实例。</returns>
    public static T GetConfig<T>(string ip, int port) where T : IWirelessConnectionConfig, new() => new()
    {
        IP = IPAddress.Parse(ip).ToString(), // sanitize leading zeroes out for paranoia's sake 出于安全考虑,清除前导零
        Port = port,
    };
}
