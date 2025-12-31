namespace SysBot.Base;

/// <summary>
/// 定义与Nintendo Switch通信的方式 / Defines how the Nintendo Switch is to be communicated with
/// </summary>
/// <remarks>
/// 配置Switch连接的协议类型和命令格式
/// Configures the protocol type and command format for Switch connections
/// </remarks>
public interface ISwitchConnectionConfig : IConsoleBotManaged<ISwitchConnectionSync, ISwitchConnectionAsync>
{
    /// <summary>
    /// 正在使用的通信协议 / Communication protocol in use
    /// </summary>
    /// <remarks>
    /// 可以是WiFi（sys-botbase）或USB（usb-botbase）
    /// Can be WiFi (sys-botbase) or USB (usb-botbase)
    /// </remarks>
    SwitchProtocol Protocol { get; }

    /// <summary>
    /// 确定通信是否使用 0D 0A (CRLF) 来结束命令 / Determines if the communication uses 0D 0A (CRLF) to end a command
    /// </summary>
    /// <remarks>
    /// WiFi协议使用CRLF，USB协议不使用
    /// WiFi protocol uses CRLF, USB protocol does not
    /// </remarks>
    bool UseCRLF { get; }
}
