using System;
using System.Collections.Generic;

namespace SysBot.Base;

/// <summary>
/// 回显工具类 / Echo utility class
/// </summary>
/// <remarks>
/// 用于将消息转发到多个订阅者，通常用于广播重要信息
/// Used to forward messages to multiple subscribers, typically for broadcasting important information
/// </remarks>
public static class EchoUtil
{
    /// <summary>
    /// 消息转发器列表 / List of message forwarders
    /// </summary>
    /// <remarks>
    /// 所有注册的转发器都将收到回显的消息
    /// All registered forwarders will receive echoed messages
    /// </remarks>
    public static readonly List<Action<string>> Forwarders = [];

    /// <summary>
    /// 回显消息到所有转发器 / Echoes message to all forwarders
    /// </summary>
    /// <param name="message">要回显的消息 / Message to echo</param>
    /// <remarks>
    /// 即使某个转发器失败，也会继续尝试其他转发器
    /// Continues attempting other forwarders even if one fails
    /// </remarks>
    public static void Echo(string message)
    {
        // 尝试转发到所有订阅者 / Try forwarding to all subscribers
        foreach (var fwd in Forwarders)
        {
            try
            {
                fwd(message);
            }
            catch (Exception ex)
            {
                // 记录转发失败 / Log forwarding failure
                LogUtil.LogInfo($"Exception: {ex} occurred while trying to echo: {message} to the forwarder: {fwd}", "Echo");
                LogUtil.LogSafe(ex, "Echo");
            }
        }
        // 同时记录到日志 / Also log the message
        LogUtil.LogInfo(message, "Echo");
    }
}
