using System;

namespace SysBot.Base;

/// <summary>
/// 日志转发器接口 / Log forwarder interface
/// </summary>
/// <remarks>
/// 实现此接口以将日志消息转发到其他位置（如Discord、文件等）
/// Implement this interface to forward log messages to other locations (such as Discord, files, etc.)
/// </remarks>
public interface ILogForwarder
{
    /// <summary>
    /// 转发日志消息 / Forwards a log message
    /// </summary>
    /// <param name="message">要转发的消息 / Message to forward</param>
    /// <param name="identity">消息来源的标识 / Identity of the source</param>
    void Forward(string message, string identity);
}
