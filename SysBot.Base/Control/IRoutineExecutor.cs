using System;
using System.Threading;
using System.Threading.Tasks;

namespace SysBot.Base;

/// <summary>
/// Interface for executing bot routines.
/// 执行 Bot 例程的接口。
/// </summary>
public interface IRoutineExecutor
{
    /// <summary>
    /// Gets the last logged message.
    /// 获取最后记录的消息。
    /// </summary>
    string LastLogged { get; }

    /// <summary>
    /// Gets the timestamp of the last activity.
    /// 获取最后活动的时间戳。
    /// </summary>
    DateTime LastTime { get; }

    /// <summary>
    /// Reports the current status of the bot.
    /// 报告 Bot 的当前状态。
    /// </summary>
    void ReportStatus();

    /// <summary>
    /// Logs a message.
    /// 记录消息。
    /// </summary>
    /// <param name="message">The message to log. 要记录的消息。</param>
    void Log(string message);

    /// <summary>
    /// Gets a summary of the bot's current state.
    /// 获取 Bot 当前状态的摘要。
    /// </summary>
    /// <returns>A string containing the summary. 包含摘要的字符串。</returns>
    string GetSummary();

    /// <summary>
    /// Connects to the console, then runs the bot.
    /// 连接到主机,然后运行 Bot。
    /// </summary>
    /// <param name="token">Cancel this token to have the bot stop looping. 取消此令牌以停止 Bot 循环。</param>
    /// <returns>A task representing the asynchronous operation. 表示异步操作的任务。</returns>
    Task RunAsync(CancellationToken token);

    /// <summary>
    /// The main loop of the bot execution.
    /// Bot 执行的主循环。
    /// </summary>
    /// <param name="token">Cancellation token to stop the loop. 用于停止循环的取消令牌。</param>
    /// <returns>A task representing the asynchronous operation. 表示异步操作的任务。</returns>
    Task MainLoop(CancellationToken token);

    /// <summary>
    /// Performs initial startup operations.
    /// 执行初始启动操作。
    /// </summary>
    /// <param name="token">Cancellation token to cancel startup. 用于取消启动的取消令牌。</param>
    /// <returns>A task representing the asynchronous operation. 表示异步操作的任务。</returns>
    Task InitialStartup(CancellationToken token);

    /// <summary>
    /// Performs a soft stop of the bot.
    /// 执行 Bot 的软停止。
    /// </summary>
    void SoftStop();
}
