using System;

namespace SysBot.Base;

/// <summary>
/// Forward log messages to the console.
/// 将日志消息转发到控制台。
/// </summary>
public sealed class ConsoleForwarder : ILogForwarder
{
    /// <summary>
    /// Singleton instance of the console forwarder.
    /// 控制台转发器的单例实例。
    /// </summary>
    public static readonly ConsoleForwarder Instance = new();

    /// <summary>
    /// Forwards a log message to the console with timestamp and identity.
    /// 将带有时间戳和标识的日志消息转发到控制台。
    /// </summary>
    /// <param name="message">The message to forward. 要转发的消息。</param>
    /// <param name="identity">The identity of the source. 源的标识。</param>
    public void Forward(string message, string identity)
    {
        var line = $"[{DateTime.Now:HH:mm:ss}] - {identity}: {message}{Environment.NewLine}";
        Console.WriteLine(line);
    }
}
