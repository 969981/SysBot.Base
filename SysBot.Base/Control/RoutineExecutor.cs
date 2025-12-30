using System;
using System.Threading;
using System.Threading.Tasks;

namespace SysBot.Base;

/// <summary>
/// Commands a Bot to a perform a routine asynchronously.
/// 命令 Bot 异步执行例程。
/// </summary>
/// <typeparam name="T">The console bot configuration type. 主机 Bot 配置类型。</typeparam>
/// <param name="Config">The bot configuration. Bot 配置。</param>
public abstract class RoutineExecutor<T>(IConsoleBotManaged<IConsoleConnection, IConsoleConnectionAsync> Config)
    : IRoutineExecutor
    where T : class, IConsoleBotConfig
{
    /// <summary>
    /// The asynchronous connection to the console.
    /// 与主机的异步连接。
    /// </summary>
    public readonly IConsoleConnectionAsync Connection = Config.CreateAsynchronous();

    /// <summary>
    /// The bot configuration.
    /// Bot 配置。
    /// </summary>
    public readonly T Config = (T)Config;

    /// <summary>
    /// Gets the last logged message.
    /// 获取最后记录的消息。
    /// </summary>
    public string LastLogged { get; private set; } = "Not Started";

    /// <summary>
    /// Gets the timestamp of the last activity.
    /// 获取最后活动的时间戳。
    /// </summary>
    public DateTime LastTime { get; private set; } = DateTime.Now;

    /// <summary>
    /// Reports the current status by updating the last activity time.
    /// 通过更新最后活动时间来报告当前状态。
    /// </summary>
    public void ReportStatus() => LastTime = DateTime.Now;

    /// <summary>
    /// Gets a summary of the bot's current state.
    /// 获取 Bot 当前状态的摘要。
    /// </summary>
    /// <returns>A string containing the summary. 包含摘要的字符串。</returns>
    public abstract string GetSummary();

    /// <summary>
    /// Logs a message and updates the last logged message and time.
    /// 记录消息并更新最后记录的消息和时间。
    /// </summary>
    /// <param name="message">The message to log. 要记录的消息。</param>
    public void Log(string message)
    {
        Connection.Log(message);
        LastLogged = message;
        LastTime = DateTime.Now;
    }

    /// <summary>
    /// Connects to the console, then runs the bot.
    /// 连接到主机,然后运行 Bot。
    /// </summary>
    /// <param name="token">Cancel this token to have the bot stop looping. 取消此令牌以停止 Bot 循环。</param>
    /// <returns>A task representing the asynchronous operation. 表示异步操作的任务。</returns>
    public async Task RunAsync(CancellationToken token)
    {
        Connection.Connect();
        Log("Initializing connection with console...");
        await InitialStartup(token).ConfigureAwait(false);
        await MainLoop(token).ConfigureAwait(false);
        Connection.Disconnect();
    }

    /// <summary>
    /// The main loop of the bot execution.
    /// Bot 执行的主循环。
    /// </summary>
    /// <param name="token">Cancellation token to stop the loop. 用于停止循环的取消令牌。</param>
    /// <returns>A task representing the asynchronous operation. 表示异步操作的任务。</returns>
    public abstract Task MainLoop(CancellationToken token);

    /// <summary>
    /// Performs initial startup operations.
    /// 执行初始启动操作。
    /// </summary>
    /// <param name="token">Cancellation token to cancel startup. 用于取消启动的取消令牌。</param>
    /// <returns>A task representing the asynchronous operation. 表示异步操作的任务。</returns>
    public abstract Task InitialStartup(CancellationToken token);

    /// <summary>
    /// Performs a soft stop of the bot.
    /// 执行 Bot 的软停止。
    /// </summary>
    public abstract void SoftStop();

    /// <summary>
    /// Performs a hard stop of the bot.
    /// 执行 Bot 的硬停止。
    /// </summary>
    /// <returns>A task representing the asynchronous operation. 表示异步操作的任务。</returns>
    public abstract Task HardStop();
}
