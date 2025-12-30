namespace SysBot.Base;

/// <summary>
/// Defines how the Nintendo Switch is to be communicated with.
/// 定义如何与 Nintendo Switch 进行通信。
/// </summary>
public interface ISwitchConnectionConfig : IConsoleBotManaged<ISwitchConnectionSync, ISwitchConnectionAsync>
{
    /// <summary>
    /// Communication Protocol in use
    /// 使用的通信协议
    /// </summary>
    SwitchProtocol Protocol { get; }

    /// <summary>
    /// Determines if the communication uses 0D 0A (CRLF) to end a command.
    /// 确定通信是否使用 0D 0A (CRLF) 来结束命令。
    /// </summary>
    bool UseCRLF { get; }
}
