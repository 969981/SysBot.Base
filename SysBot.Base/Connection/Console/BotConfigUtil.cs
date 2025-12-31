using System.Net;

namespace SysBot.Base;

/// <summary>
/// Bot配置工具类 / Bot configuration utility class
/// </summary>
/// <remarks>
/// 用于解析和创建Bot连接配置对象的静态工具类
/// Static utility class for parsing and creating bot connection configuration objects
/// </remarks>
public static class BotConfigUtil
{
    /// <summary>
    /// 将输入的详细信息解析为配置对象 / Parses the input details into a config object
    /// </summary>
    /// <typeparam name="T">实现了 <see cref="IWirelessConnectionConfig"/> 的配置对象类型 / Type of config object that implements <see cref="IWirelessConnectionConfig"/></typeparam>
    /// <param name="ip">连接的IP地址字符串 / IP address string for the connection</param>
    /// <param name="port">连接的端口号 / Port of the connection</param>
    /// <returns>包含指定IP和端口的配置对象 / Configuration object with the specified IP and port</returns>
    /// <remarks>
    /// 此方法会清理IP地址中的前导零以确保格式标准化
    /// This method sanitizes leading zeroes from the IP address to ensure format standardization
    /// </remarks>
    public static T GetConfig<T>(string ip, int port) where T : IWirelessConnectionConfig, new() => new()
    {
        IP = IPAddress.Parse(ip).ToString(), // 清理前导零以确保格式正确 / sanitize leading zeroes out for paranoia's sake
        Port = port,
    };
}
