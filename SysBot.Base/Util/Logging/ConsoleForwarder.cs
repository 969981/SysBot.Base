using System;

namespace SysBot.Base;

/// <summary>
/// 控制台日志转发器 / Console log forwarder
/// </summary>
/// <remarks>
/// 将日志消息转发到控制台输出
/// Forwards log messages to console output
/// </remarks>
public sealed class ConsoleForwarder : ILogForwarder
{
    /// <summary>
    /// 控制台转发器的单例实例 / Singleton instance of the console forwarder
    /// </summary>
    public static readonly ConsoleForwarder Instance = new();

    /// <summary>
    /// 将日志消息转发到控制台 / Forwards log message to console
    /// </summary>
    /// <param name="message">要转发的消息 / Message to forward</param>
    /// <param name="identity">消息来源的标识 / Identity of the source</param>
    /// <remarks>
    /// 格式：[HH:mm:ss] - 标识: 消息
    /// Format: [HH:mm:ss] - Identity: Message
    /// </remarks>
    public void Forward(string message, string identity)
    {
        var line = $"[{DateTime.Now:HH:mm:ss}] - {identity}: {message}{Environment.NewLine}";
        Console.WriteLine(line);
    }
}
