using System;
using System.Threading;
using System.Threading.Tasks;

namespace SysBot.Base;

/// <summary>
/// 集成恢复服务以实现自动崩溃恢复的增强型BotSource / Enhanced BotSource that integrates with the recovery service for automatic crash recovery
/// </summary>
/// <typeparam name="T">Bot配置类型 / Bot configuration type</typeparam>
/// <remarks>
/// 此类扩展了基础BotSource功能，添加崩溃检测、监控和自动恢复支持
/// This class extends the base BotSource functionality, adding crash detection, monitoring, and automatic recovery support
/// </remarks>
public class RecoverableBotSource<T> : BotSource<T>, IDisposable where T : class, IConsoleBotConfig
{
    /// <summary>
    /// 恢复服务引用 / Recovery service reference
    /// </summary>
    private readonly BotRecoveryService<T>? _recoveryService;
    
    /// <summary>
    /// 是否有意停止 / Is intentionally stopped
    /// </summary>
    private volatile bool _isIntentionallyStopped;
    
    /// <summary>
    /// 最后崩溃时间 / Last crash time
    /// </summary>
    private DateTime _lastCrashTime;
    
    /// <summary>
    /// 最后崩溃异常 / Last crash exception
    /// </summary>
    private Exception? _lastCrashException;
    
    /// <summary>
    /// 监控取消令牌源 / Monitoring cancellation token source
    /// </summary>
    private CancellationTokenSource? _monitoringCts;
    
    /// <summary>
    /// 监控任务 / Monitoring task
    /// </summary>
    private Task? _monitoringTask;
    
    /// <summary>
    /// 是否已释放 / Whether disposed
    /// </summary>
    private bool _disposed;

    /// <summary>
    /// 初始化可恢复Bot源 / Initializes a recoverable bot source
    /// </summary>
    /// <param name="bot">Bot执行器 / Bot executor</param>
    /// <param name="recoveryService">恢复服务（可选） / Recovery service (optional)</param>
    public RecoverableBotSource(RoutineExecutor<T> bot, BotRecoveryService<T>? recoveryService = null) : base(bot)
    {
        _recoveryService = recoveryService;
        _recoveryService?.RegisterBot(this);
    }

    /// <summary>
    /// 获取Bot是否崩溃（非有意停止） / Gets whether the bot crashed (stopped unintentionally)
    /// </summary>
    public bool HasCrashed => !IsRunning && !_isIntentionallyStopped && _lastCrashException != null;

    /// <summary>
    /// 获取最后一次崩溃的异常（如果有） / Gets the last crash exception if any
    /// </summary>
    public Exception? LastCrashException => _lastCrashException;

    /// <summary>
    /// 获取最后一次崩溃的时间 / Gets the time of the last crash
    /// </summary>
    public DateTime LastCrashTime => _lastCrashTime;

    /// <summary>
    /// 启动Bot / Starts the bot
    /// </summary>
    /// <exception cref="ObjectDisposedException">当对象已释放时抛出 / Thrown when object is disposed</exception>
    public new void Start()
    {
        ObjectDisposedException.ThrowIf(_disposed, nameof(RecoverableBotSource<T>));
        
        _isIntentionallyStopped = false;
        _lastCrashException = null;
        
        // 取消任何现有的监控 / Cancel any existing monitoring
        StopMonitoring();
        
        // 清除恢复服务中的有意停止标志 / Clear the intentionally stopped flag in recovery service
        _recoveryService?.ClearIntentionallyStopped(Bot.Connection.Name);
        
        base.Start();
        
        // 开始监控Bot执行 / Start monitoring bot execution
        StartMonitoring();
    }

    /// <summary>
    /// 停止Bot / Stops the bot
    /// </summary>
    /// <exception cref="ObjectDisposedException">当对象已释放时抛出 / Thrown when object is disposed</exception>
    public new void Stop()
    {
        ObjectDisposedException.ThrowIf(_disposed, nameof(RecoverableBotSource<T>));
        
        _isIntentionallyStopped = true;
        
        // 在恢复服务中标记为有意停止 / Mark as intentionally stopped in recovery service
        _recoveryService?.MarkIntentionallyStopped(Bot.Connection.Name);
        
        StopMonitoring();
        base.Stop();
    }

    /// <summary>
    /// 暂停Bot / Pauses the bot
    /// </summary>
    /// <exception cref="ObjectDisposedException">当对象已释放时抛出 / Thrown when object is disposed</exception>
    public new void Pause()
    {
        ObjectDisposedException.ThrowIf(_disposed, nameof(RecoverableBotSource<T>));
        
        _isIntentionallyStopped = true;
        _recoveryService?.MarkIntentionallyStopped(Bot.Connection.Name);
        
        base.Pause();
    }

    /// <summary>
    /// 重启并停止Bot / Reboots and stops the bot
    /// </summary>
    /// <exception cref="ObjectDisposedException">当对象已释放时抛出 / Thrown when object is disposed</exception>
    public new void RebootAndStop()
    {
        ObjectDisposedException.ThrowIf(_disposed, nameof(RecoverableBotSource<T>));
        
        _isIntentionallyStopped = true;
        _recoveryService?.MarkIntentionallyStopped(Bot.Connection.Name);
        
        StopMonitoring();
        base.RebootAndStop();
    }

    /// <summary>
    /// 开始监控Bot执行 / Starts monitoring bot execution
    /// </summary>
    private void StartMonitoring()
    {
        _monitoringCts = new CancellationTokenSource();
        _monitoringTask = MonitorBotExecutionAsync(_monitoringCts.Token);
    }
    
    /// <summary>
    /// 停止监控Bot执行 / Stops monitoring bot execution
    /// </summary>
    private void StopMonitoring()
    {
        _monitoringCts?.Cancel();
        try
        {
            _monitoringTask?.Wait(TimeSpan.FromSeconds(2));
        }
        catch (AggregateException)
        {
            // 任务被取消，这是预期的 / Task was cancelled, this is expected
        }
        finally
        {
            _monitoringCts?.Dispose();
            _monitoringCts = null;
            _monitoringTask = null;
        }
    }
    
    /// <summary>
    /// 异步监控Bot执行 / Asynchronously monitors bot execution
    /// </summary>
    /// <param name="cancellationToken">取消令牌 / Cancellation token</param>
    /// <returns>监控任务 / Monitoring task</returns>
    private async Task MonitorBotExecutionAsync(CancellationToken cancellationToken)
    {
        try
        {
            // 等待一下确保Bot确实已启动 / Wait a bit to ensure the bot has actually started
            await Task.Delay(1000, cancellationToken).ConfigureAwait(false);
            
            while (IsRunning && !cancellationToken.IsCancellationRequested)
            {
                await Task.Delay(1000, cancellationToken).ConfigureAwait(false);
            }
            
            // Bot已停止，检查是否是有意停止 / Bot has stopped, check if it was intentional
            if (!_isIntentionallyStopped && !IsStopping && !cancellationToken.IsCancellationRequested)
            {
                _lastCrashTime = DateTime.UtcNow;
                LogUtil.LogError($"Bot {Bot.Connection.Name} has crashed unexpectedly!", "Recovery");
                
                // 如果启用，恢复服务将处理重启 / The recovery service will handle the restart if enabled
            }
        }
        catch (OperationCanceledException)
        {
            // 监控停止时的预期异常 / Expected when monitoring is stopped
        }
        catch (Exception ex)
        {
            LogUtil.LogError($"Error in bot monitoring for {Bot.Connection.Name}: {ex.Message}", "Recovery");
        }
    }

    /// <summary>
    /// 报告带有给定异常的崩溃 / Reports a crash with the given exception
    /// </summary>
    /// <param name="exception">崩溃异常 / Crash exception</param>
    internal void ReportCrash(Exception exception)
    {
        _lastCrashException = exception;
        _lastCrashTime = DateTime.UtcNow;
        _isIntentionallyStopped = false;
    }

    /// <summary>
    /// 从恢复服务获取恢复状态 / Gets the recovery state from the recovery service
    /// </summary>
    /// <returns>恢复状态，如果不存在则为null / Recovery state, or null if not found</returns>
    public BotRecoveryState? GetRecoveryState()
    {
        return _recoveryService?.GetRecoveryState(Bot.Connection.Name);
    }

    /// <summary>
    /// 重置此Bot的恢复状态 / Resets the recovery state for this bot
    /// </summary>
    public void ResetRecoveryState()
    {
        _recoveryService?.ResetRecoveryState(Bot.Connection.Name);
        _lastCrashException = null;
    }
    
    /// <summary>
    /// 释放资源 / Disposes resources
    /// </summary>
    public void Dispose()
    {
        Dispose(true);
        GC.SuppressFinalize(this);
    }
    
    /// <summary>
    /// 释放资源（受保护的虚方法） / Disposes resources (protected virtual method)
    /// </summary>
    /// <param name="disposing">是否释放托管资源 / Whether to dispose managed resources</param>
    protected virtual void Dispose(bool disposing)
    {
        if (_disposed)
            return;
            
        if (disposing)
        {
            StopMonitoring();
        }
        
        _disposed = true;
    }
}

/// <summary>
/// BotSource的扩展方法以支持恢复功能 / Extension methods for BotSource to support recovery features
/// </summary>
public static class BotSourceExtensions
{
    /// <summary>
    /// 将常规BotSource转换为RecoverableBotSource / Converts a regular BotSource to a RecoverableBotSource
    /// </summary>
    /// <typeparam name="T">Bot配置类型 / Bot configuration type</typeparam>
    /// <param name="source">Bot源 / Bot source</param>
    /// <param name="recoveryService">恢复服务（可选） / Recovery service (optional)</param>
    /// <returns>可恢复的Bot源 / Recoverable bot source</returns>
    public static RecoverableBotSource<T> ToRecoverable<T>(this BotSource<T> source, BotRecoveryService<T>? recoveryService = null) 
        where T : class, IConsoleBotConfig
    {
        return new RecoverableBotSource<T>(source.Bot, recoveryService);
    }
    
    /// <summary>
    /// 检查Bot源是否可恢复 / Checks if the bot source is recoverable
    /// </summary>
    /// <typeparam name="T">Bot配置类型 / Bot configuration type</typeparam>
    /// <param name="source">Bot源 / Bot source</param>
    /// <returns>如果可恢复返回true / Returns true if recoverable</returns>
    public static bool IsRecoverable<T>(this BotSource<T> source) where T : class, IConsoleBotConfig
    {
        return source is RecoverableBotSource<T>;
    }
    
    /// <summary>
    /// 获取恢复状态（如果是可恢复的Bot源） / Gets the recovery state if this is a recoverable bot source
    /// </summary>
    /// <typeparam name="T">Bot配置类型 / Bot configuration type</typeparam>
    /// <param name="source">Bot源 / Bot source</param>
    /// <returns>恢复状态，如果不是可恢复源则为null / Recovery state, or null if not a recoverable source</returns>
    public static BotRecoveryState? GetRecoveryState<T>(this BotSource<T> source) where T : class, IConsoleBotConfig
    {
        return (source as RecoverableBotSource<T>)?.GetRecoveryState();
    }
}