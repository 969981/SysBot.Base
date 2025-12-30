using System.Threading;
using System.Threading.Tasks;

namespace SysBot.Base;

/// <summary>
/// Manages the lifecycle and execution of a bot routine executor.
/// 管理 Bot 例程执行器的生命周期和执行。
/// </summary>
/// <typeparam name="T">The console bot configuration type. 主机 Bot 配置类型。</typeparam>
/// <param name="Bot">The routine executor instance. 例程执行器实例。</param>
public class BotSource<T>(RoutineExecutor<T> Bot)
    where T : class, IConsoleBotConfig
{
    /// <summary>
    /// The routine executor being managed.
    /// 正在管理的例程执行器。
    /// </summary>
    public readonly RoutineExecutor<T> Bot = Bot;

    private CancellationTokenSource Source = new();

    /// <summary>
    /// Indicates whether the bot is currently running.
    /// 指示 Bot 当前是否正在运行。
    /// </summary>
    public bool IsRunning { get; private set; }

    /// <summary>
    /// Indicates whether the bot is currently paused.
    /// 指示 Bot 当前是否已暂停。
    /// </summary>
    public bool IsPaused { get; private set; }

    private bool IsStopping { get; set; }

    /// <summary>
    /// Stops the bot execution.
    /// 停止 Bot 执行。
    /// </summary>
    public void Stop()
    {
        if (!IsRunning || IsStopping)
            return;

        IsStopping = true;
        Source.Cancel();
        Source = new CancellationTokenSource();

        Task.Run(async () => await Bot.HardStop()
            .ContinueWith(ReportFailure, TaskContinuationOptions.OnlyOnFaulted | TaskContinuationOptions.ExecuteSynchronously)
            .ContinueWith(_ => IsPaused = IsRunning = IsStopping = false));
    }

    /// <summary>
    /// Pauses the bot execution.
    /// 暂停 Bot 执行。
    /// </summary>
    public void Pause()
    {
        if (!IsRunning || IsStopping)
            return;

        IsPaused = true;
        Task.Run(Bot.SoftStop)
            .ContinueWith(ReportFailure, TaskContinuationOptions.OnlyOnFaulted | TaskContinuationOptions.ExecuteSynchronously)
            .ContinueWith(_ => IsPaused = false, TaskContinuationOptions.OnlyOnFaulted);
    }

    /// <summary>
    /// Starts the bot execution.
    /// 启动 Bot 执行。
    /// </summary>
    public void Start()
    {
        if (IsPaused)
            Stop(); // can't soft-resume; just re-launch

        if (IsRunning || IsStopping)
            return;

        IsRunning = true;
        Task.Run(async () => await Bot.RunAsync(Source.Token)
            .ContinueWith(ReportFailure, TaskContinuationOptions.OnlyOnFaulted | TaskContinuationOptions.ExecuteSynchronously)
            .ContinueWith(_ => IsRunning = false));
    }

    /// <summary>
    /// Restarts the bot by resetting the connection and starting again.
    /// 通过重置连接并重新启动来重启 Bot。
    /// </summary>
    public void Restart()
    {
        bool ok = true;
        Task.Run(Bot.Connection.Reset).ContinueWith(task =>
        {
            ok = false;
            ReportFailure(task);
        }, TaskContinuationOptions.OnlyOnFaulted | TaskContinuationOptions.ExecuteSynchronously)
        .ContinueWith(_ =>
        {
            if (ok)
                Start();
        }, TaskContinuationOptions.RunContinuationsAsynchronously | TaskContinuationOptions.NotOnFaulted);
    }

    /// <summary>
    /// Reports failure information when a task fails.
    /// 当任务失败时报告失败信息。
    /// </summary>
    /// <param name="finishedTask">The faulted task. 失败的任务。</param>
    private void ReportFailure(Task finishedTask)
    {
        var ident = Bot.Connection.Name;
        var ae = finishedTask.Exception;
        if (ae == null)
        {
            LogUtil.LogError("Bot has stopped without error.", ident);
            return;
        }

        LogUtil.LogError("Bot has crashed!", ident);

        if (!string.IsNullOrEmpty(ae.Message))
            LogUtil.LogError("Aggregate message: " + ae.Message, ident);

        var st = ae.StackTrace;
        if (!string.IsNullOrEmpty(st))
            LogUtil.LogError("Aggregate stacktrace: " + st, ident);

        foreach (var e in ae.InnerExceptions)
        {
            if (!string.IsNullOrEmpty(e.Message))
                LogUtil.LogError("Inner message: " + e.Message, ident);
            LogUtil.LogError("Inner stacktrace: " + e.StackTrace, ident);
        }
    }

    /// <summary>
    /// Resumes the bot execution.
    /// 恢复 Bot 执行。
    /// </summary>
    public void Resume()
    {
        Start();
    }
}
