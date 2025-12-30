using System;
using System.Collections.Generic;

namespace SysBot.Base;

/// <summary>
/// Utility class for echoing messages to registered forwarders and logging.
/// 用于将消息回显到已注册的转发器和日志记录的实用程序类。
/// </summary>
public static class EchoUtil
{
    /// <summary>
    /// List of action delegates that forward echo messages.
    /// 转发回显消息的操作委托列表。
    /// </summary>
    public static readonly List<Action<string>> Forwarders = [];

    /// <summary>
    /// Echoes a message to all registered forwarders and logs it.
    /// 将消息回显到所有已注册的转发器并记录它。
    /// </summary>
    /// <param name="message">The message to echo. 要回显的消息。</param>
    public static void Echo(string message)
    {
        foreach (var fwd in Forwarders)
        {
            try
            {
                fwd(message);
            }
            catch (Exception ex)
            {
                LogUtil.LogInfo($"Exception: {ex} occurred while trying to echo: {message} to the forwarder: {fwd}", "Echo");
                LogUtil.LogSafe(ex, "Echo");
            }
        }
        LogUtil.LogInfo(message, "Echo");
    }
}
