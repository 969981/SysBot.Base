namespace SysBot.Base;

/// <summary>
/// Forward log messages to another location.
/// 将日志消息转发到其他位置。
/// </summary>
public interface ILogForwarder
{
    /// <summary>
    /// Forward a log message.
    /// 转发日志消息。
    /// </summary>
    /// <param name="message">Message to forward. 要转发的消息。</param>
    /// <param name="identity">Identity of the source. 源的标识。</param>
    void Forward(string message, string identity);
}
