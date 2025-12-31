using System.Threading;
using System.Threading.Tasks;

namespace SysBot.Base;

/// <summary>
/// Bot源管理类 / Bot source management class
/// </summary>
/// <typeparam name="T">Bot配置类型 / Bot configuration type</typeparam>
/// <remarks>
/// 封装Bot执行器，提供启动、停止、暂停等生命周期管理功能
/// Encapsulates bot executor, providing lifecycle management features like start, stop, pause
/// </remarks>
public class BotSource<T>(RoutineExecutor<T> Bot)
    where T : class, IConsoleBotConfig
{
    /// <summary>
    /// Bot执行器实例 / Bot executor instance
    /// </summary>
    public readonly RoutineExecutor<T> Bot = Bot;

    /// <summary>
    /// 取消令牌源 / Cancellation token source
    /// </summary>
    private CancellationTokenSource Source = new();

    /// <summary>
    /// 是否已暂停 / Whether paused
    /// </summary>
    public bool IsPaused { get; private set; }

    /// <summary>
    /// 是否正在运行 / Whether running
    /// </summary>
    public bool IsRunning { get; private set; }

    /// <summary>
    /// 是否正在停止 / Whether stopping
    /// </summary>
    public bool IsStopping { get; private set; }

    /// <summary>
    /// 暂停Bot / Pauses the bot
    /// </summary>
    /// <remarks>
    /// 软停止Bot，等待当前任务完成后暂停
    /// Soft stops the bot, waits for current task to complete before pausing
    /// </remarks>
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
    /// 重启并停止Bot / Reboots and stops the bot
    /// </summary>
    /// <remarks>
    /// 重启Switch设备然后停止Bot
    /// Reboots the Switch device then stops the bot
    /// </remarks>
    public void RebootAndStop()
    {
        Stop();

        Task.Run(() => Bot.RebootAndStopAsync(Source.Token)
            .ContinueWith(ReportFailure, TaskContinuationOptions.OnlyOnFaulted | TaskContinuationOptions.ExecuteSynchronously)
            .ContinueWith(_ => IsRunning = false));

        IsRunning = true;
    }

    /// <summary>
    /// 重启Bot连接 / Restarts bot connection
    /// </summary>
    /// <remarks>
    /// 重置连接后重新启动Bot
    /// Resets connection then restarts the bot
    /// </remarks>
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
    /// 恢复Bot运行 / Resumes bot execution
    /// </summary>
    public void Resume()
    {
        Start();
    }

    /// <summary>
    /// 启动Bot / Starts the bot
    /// </summary>
    /// <remarks>
    /// 如果Bot已暂停，会先停止然后重新启动
    /// If bot is paused, stops first then restarts
    /// </remarks>
    public void Start()
    {
        if (IsPaused)
            Stop(); // 无法软恢复，直接重新启动 / can't soft-resume; just re-launch

        if (IsRunning || IsStopping)
            return;

        IsRunning = true;
        Task.Run(async () => await Bot.RunAsync(Source.Token)
            .ContinueWith(ReportFailure, TaskContinuationOptions.OnlyOnFaulted | TaskContinuationOptions.ExecuteSynchronously)
            .ContinueWith(_ => IsRunning = false));
    }

    /// <summary>
    /// 停止Bot / Stops the bot
    /// </summary>
    /// <remarks>
    /// 硬停止Bot，取消当前运行的任务
    /// Hard stops the bot, cancels currently running tasks
    /// </remarks>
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
    /// 报告任务失败 / Reports task failure
    /// </summary>
    /// <param name="finishedTask">完成的任务 / Finished task</param>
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
}
