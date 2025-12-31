using System;
using System.Collections.Concurrent;
using System.Collections.Generic;
using System.Linq;
using System.Threading;
using System.Threading.Tasks;

namespace SysBot.Base;

/// <summary>
/// 监控Bot健康状况并自动尝试恢复崩溃Bot的服务 / Service that monitors bot health and automatically attempts to recover crashed bots
/// </summary>
/// <typeparam name="T">Bot配置类型 / Bot configuration type</typeparam>
/// <remarks>
/// 此服务提供自动崩溃检测、恢复重试、退避策略和崩溃历史跟踪
/// This service provides automatic crash detection, recovery retries, backoff strategies, and crash history tracking
/// </remarks>
public sealed class BotRecoveryService<T> : IDisposable where T : class, IConsoleBotConfig
{
    /// <summary>
    /// Bot运行器引用 / Bot runner reference
    /// </summary>
    private readonly BotRunner<T> _runner;
    
    /// <summary>
    /// 恢复配置 / Recovery configuration
    /// </summary>
    private readonly RecoveryConfiguration _config;
    
    /// <summary>
    /// Bot恢复状态字典 / Bot recovery state dictionary
    /// </summary>
    private readonly ConcurrentDictionary<string, BotRecoveryState> _recoveryStates = new();
    
    /// <summary>
    /// 周期性定时器 / Periodic timer
    /// </summary>
    private readonly PeriodicTimer _periodicTimer;
    
    /// <summary>
    /// 取消令牌源 / Cancellation token source
    /// </summary>
    private readonly CancellationTokenSource _cancellationTokenSource = new();
    
    /// <summary>
    /// 恢复操作锁 / Recovery operation lock
    /// </summary>
    private readonly SemaphoreSlim _recoveryLock = new(1, 1);
    
    /// <summary>
    /// 监控任务 / Monitor task
    /// </summary>
    private readonly Task _monitorTask;
    
    /// <summary>
    /// 是否已释放 / Whether disposed
    /// </summary>
    private bool _isDisposed;

    /// <summary>
    /// 尝试恢复事件 / Recovery attempted event
    /// </summary>
    public event EventHandler<BotRecoveryEventArgs>? RecoveryAttempted;
    
    /// <summary>
    /// 恢复成功事件 / Recovery succeeded event
    /// </summary>
    public event EventHandler<BotRecoveryEventArgs>? RecoverySucceeded;
    
    /// <summary>
    /// 恢复失败事件 / Recovery failed event
    /// </summary>
    public event EventHandler<BotRecoveryEventArgs>? RecoveryFailed;
    
    /// <summary>
    /// Bot崩溃事件 / Bot crashed event
    /// </summary>
    public event EventHandler<BotCrashEventArgs>? BotCrashed;

    /// <summary>
    /// 初始化Bot恢复服务 / Initializes the bot recovery service
    /// </summary>
    /// <param name="runner">Bot运行器 / Bot runner</param>
    /// <param name="config">恢复配置 / Recovery configuration</param>
    /// <exception cref="ArgumentNullException">当参数为null时抛出 / Thrown when parameters are null</exception>
    public BotRecoveryService(BotRunner<T> runner, RecoveryConfiguration config)
    {
        _runner = runner ?? throw new ArgumentNullException(nameof(runner));
        _config = config ?? throw new ArgumentNullException(nameof(config));
        ValidateConfiguration(_config);
        
        // 使用PeriodicTimer以获得更好的异步支持 / Use PeriodicTimer for better async support
        _periodicTimer = new PeriodicTimer(TimeSpan.FromSeconds(5));
        _monitorTask = MonitorBotsAsync(_cancellationTokenSource.Token);
    }

    /// <summary>
    /// 验证恢复配置的有效性 / Validates the recovery configuration
    /// </summary>
    /// <param name="config">要验证的配置 / Configuration to validate</param>
    /// <exception cref="ArgumentException">当配置无效时抛出 / Thrown when configuration is invalid</exception>
    private static void ValidateConfiguration(RecoveryConfiguration config)
    {
        if (config.MaxRecoveryAttempts < 1)
            throw new ArgumentException("MaxRecoveryAttempts must be at least 1", nameof(config));
        if (config.InitialRecoveryDelaySeconds < 0)
            throw new ArgumentException("InitialRecoveryDelaySeconds cannot be negative", nameof(config));
        if (config.BackoffMultiplier < 1.0)
            throw new ArgumentException("BackoffMultiplier must be at least 1.0", nameof(config));
    }

    /// <summary>
    /// 注册Bot以进行崩溃监控和恢复 / Registers a bot for crash monitoring and recovery
    /// </summary>
    /// <param name="bot">要注册的Bot源 / Bot source to register</param>
    public void RegisterBot(BotSource<T> bot)
    {
        var state = new BotRecoveryState
        {
            BotName = bot.Bot.Connection.Name,
            LastStartTime = DateTime.UtcNow,
            IsIntentionallyStopped = false
        };
        
        _recoveryStates.AddOrUpdate(bot.Bot.Connection.Name, state, (_, __) => state);
    }

    /// <summary>
    /// 将Bot标记为有意停止以防止恢复 / Marks a bot as intentionally stopped to prevent recovery
    /// </summary>
    /// <param name="botName">Bot名称 / Bot name</param>
    public void MarkIntentionallyStopped(string botName)
    {
        if (_recoveryStates.TryGetValue(botName, out var state))
        {
            state.IsIntentionallyStopped = true;
        }
    }

    /// <summary>
    /// 清除Bot的有意停止标志 / Clears the intentionally stopped flag for a bot
    /// </summary>
    /// <param name="botName">Bot名称 / Bot name</param>
    public void ClearIntentionallyStopped(string botName)
    {
        if (_recoveryStates.TryGetValue(botName, out var state))
        {
            state.IsIntentionallyStopped = false;
        }
    }

    /// <summary>
    /// 异步监控所有Bot的状态 / Asynchronously monitors all bots' status
    /// </summary>
    /// <param name="cancellationToken">取消令牌 / Cancellation token</param>
    /// <returns>监控任务 / Monitor task</returns>
    private async Task MonitorBotsAsync(CancellationToken cancellationToken)
    {
        while (!cancellationToken.IsCancellationRequested)
        {
            try
            {
                await _periodicTimer.WaitForNextTickAsync(cancellationToken).ConfigureAwait(false);
                
                if (!_config.EnableRecovery || _isDisposed)
                    continue;

                await MonitorAndRecoverBots(cancellationToken).ConfigureAwait(false);
            }
            catch (OperationCanceledException)
            {
                // 取消请求时的预期异常 / Expected when cancellation is requested
                break;
            }
            catch (Exception ex)
            {
                LogUtil.LogError($"Error in bot recovery monitor: {ex.Message}", "Recovery");
            }
        }
    }

    /// <summary>
    /// 监控并恢复需要恢复的Bot / Monitors and recovers bots that need recovery
    /// </summary>
    /// <param name="cancellationToken">取消令牌 / Cancellation token</param>
    /// <returns>异步任务 / Asynchronous task</returns>
    private async Task MonitorAndRecoverBots(CancellationToken cancellationToken)
    {
        var botsToRecover = new List<(BotSource<T> bot, BotRecoveryState state)>();

        await _recoveryLock.WaitAsync(cancellationToken).ConfigureAwait(false);
        try
        {
            foreach (var bot in _runner.Bots)
            {
                var botName = bot.Bot.Connection.Name;
                if (!_recoveryStates.TryGetValue(botName, out var state))
                    continue;

                // 检查Bot是否崩溃或停止 / Check if bot has crashed or stopped
                if (!bot.IsRunning && !bot.IsStopping && !state.IsRecovering)
                {
                    // 检查是否应尝试恢复 / Check if we should attempt recovery
                    if (ShouldAttemptRecovery(bot, state))
                    {
                        botsToRecover.Add((bot, state));
                        state.IsRecovering = true;
                    }
                }
                else if (bot.IsRunning && state.ConsecutiveFailures > 0)
                {
                    // Bot正在运行，检查是否已稳定足够长时间以重置尝试次数 / Bot is running, check if it's been stable long enough to reset attempts
                    var uptime = DateTime.UtcNow - state.LastStartTime;
                    if (uptime.TotalSeconds >= _config.MinimumStableUptimeSeconds)
                    {
                        state.ConsecutiveFailures = 0;
                        LogUtil.LogInfo("Recovery", $"Bot {botName} has been stable for {uptime.TotalMinutes:F1} minutes. Resetting recovery attempts.");
                    }
                }
            }
        }
        finally
        {
            _recoveryLock.Release();
        }

        // 尝试恢复崩溃的Bot / Attempt recovery for crashed bots
        foreach (var (bot, state) in botsToRecover)
        {
            if (cancellationToken.IsCancellationRequested)
                break;
                
            await AttemptRecovery(bot, state, cancellationToken).ConfigureAwait(false);
        }
    }

    /// <summary>
    /// 判断是否应该尝试恢复Bot / Determines if recovery should be attempted for a bot
    /// </summary>
    /// <param name="bot">Bot源 / Bot source</param>
    /// <param name="state">恢复状态 / Recovery state</param>
    /// <returns>如果应该尝试恢复则返回true / Returns true if recovery should be attempted</returns>
    private bool ShouldAttemptRecovery(BotSource<T> bot, BotRecoveryState state)
    {
        var botName = bot.Bot.Connection.Name;

        // 如果有意停止且配置不允许恢复，则不恢复 / Don't recover if intentionally stopped and config doesn't allow it
        if (state.IsIntentionallyStopped && !_config.RecoverIntentionalStops)
        {
            return false;
        }

        // 检查是否超过最大尝试次数 / Check if we've exceeded max attempts
        if (state.ConsecutiveFailures >= _config.MaxRecoveryAttempts)
        {
            LogUtil.LogError($"Bot {botName} has exceeded maximum recovery attempts ({_config.MaxRecoveryAttempts})", "Recovery");
            return false;
        }

        // 清理旧的崩溃历史 / Clean up old crash history
        state.RemoveOldCrashes(crash => 
            (DateTime.UtcNow - crash).TotalMinutes > _config.CrashHistoryWindowMinutes);

        // 检查崩溃频率 / Check crash frequency
        if (state.CrashHistory.Count >= _config.MaxCrashesInWindow)
        {
            LogUtil.LogError($"Bot {botName} has crashed {state.CrashHistory.Count} times in the last {_config.CrashHistoryWindowMinutes} minutes. Disabling recovery.", "Recovery");
            return false;
        }

        // 检查冷却期 / Check cooldown period
        if (state.LastRecoveryAttempt.HasValue)
        {
            var timeSinceLastAttempt = DateTime.UtcNow - state.LastRecoveryAttempt.Value;
            var requiredDelay = CalculateBackoffDelay(state.ConsecutiveFailures);
            
            if (timeSinceLastAttempt.TotalSeconds < requiredDelay)
            {
                return false;
            }
        }

        return true;
    }

    /// <summary>
    /// 计算退避延迟时间 / Calculates backoff delay time
    /// </summary>
    /// <param name="attemptNumber">尝试次数 / Attempt number</param>
    /// <returns>延迟秒数 / Delay in seconds</returns>
    private double CalculateBackoffDelay(int attemptNumber)
    {
        var delay = _config.InitialRecoveryDelaySeconds * Math.Pow(_config.BackoffMultiplier, attemptNumber);
        return Math.Min(delay, _config.MaxRecoveryDelaySeconds);
    }

    /// <summary>
    /// 尝试恢复Bot / Attempts to recover a bot
    /// </summary>
    /// <param name="bot">Bot源 / Bot source</param>
    /// <param name="state">恢复状态 / Recovery state</param>
    /// <param name="cancellationToken">取消令牌 / Cancellation token</param>
    /// <returns>异步任务 / Asynchronous task</returns>
    private async Task AttemptRecovery(BotSource<T> bot, BotRecoveryState state, CancellationToken cancellationToken)
    {
        var botName = bot.Bot.Connection.Name;
        state.LastRecoveryAttempt = DateTime.UtcNow;
        state.ConsecutiveFailures++;
        state.AddCrashTime(DateTime.UtcNow);

        try
        {
            // 通知崩溃事件 / Notify about crash
            BotCrashed?.Invoke(this, new BotCrashEventArgs 
            { 
                BotName = botName, 
                CrashTime = DateTime.UtcNow,
                AttemptNumber = state.ConsecutiveFailures 
            });

            LogUtil.LogInfo($"Attempting recovery for bot {botName} (attempt {state.ConsecutiveFailures}/{_config.MaxRecoveryAttempts})", "Recovery");

            if (_config.NotifyOnRecoveryAttempt)
            {
                RecoveryAttempted?.Invoke(this, new BotRecoveryEventArgs 
                { 
                    BotName = botName, 
                    AttemptNumber = state.ConsecutiveFailures,
                    IsSuccess = false 
                });
            }

            // 等待退避延迟 / Wait for backoff delay
            var delay = CalculateBackoffDelay(state.ConsecutiveFailures - 1);
            await Task.Delay(TimeSpan.FromSeconds(delay), cancellationToken).ConfigureAwait(false);

            // 尝试重启Bot / Attempt to restart the bot
            await Task.Run(() =>
            {
                try
                {
                    bot.Start();
                    state.LastStartTime = DateTime.UtcNow;
                    state.IsIntentionallyStopped = false;
                }
                catch (Exception ex)
                {
                    LogUtil.LogError($"Failed to start bot {botName}: {ex.Message}", "Recovery");
                    throw;
                }
            }).ConfigureAwait(false);

            // 等待一段时间看Bot是否保持运行 / Wait a bit to see if the bot stays running
            await Task.Delay(TimeSpan.FromSeconds(10), cancellationToken).ConfigureAwait(false);

            if (bot.IsRunning)
            {
                LogUtil.LogInfo($"Successfully recovered bot {botName}", "Recovery");
                RecoverySucceeded?.Invoke(this, new BotRecoveryEventArgs 
                { 
                    BotName = botName, 
                    AttemptNumber = state.ConsecutiveFailures,
                    IsSuccess = true 
                });
            }
            else
            {
                throw new Exception("Bot stopped immediately after restart");
            }
        }
        catch (Exception ex)
        {
            LogUtil.LogError($"Recovery failed for bot {botName}: {ex.Message}", "Recovery");
            
            if (state.ConsecutiveFailures >= _config.MaxRecoveryAttempts && _config.NotifyOnRecoveryFailure)
            {
                RecoveryFailed?.Invoke(this, new BotRecoveryEventArgs 
                { 
                    BotName = botName, 
                    AttemptNumber = state.ConsecutiveFailures,
                    IsSuccess = false,
                    FailureReason = ex.Message
                });
            }
        }
        finally
        {
            state.IsRecovering = false;
        }
    }

    /// <summary>
    /// 释放资源 / Disposes resources
    /// </summary>
    public void Dispose()
    {
        if (_isDisposed)
            return;

        _isDisposed = true;
        
        // 取消监控任务 / Cancel monitoring task
        _cancellationTokenSource.Cancel();
        
        try
        {
            // 等待监控任务完成 / Wait for monitor task to complete
            _monitorTask.Wait(TimeSpan.FromSeconds(5));
        }
        catch (AggregateException)
        {
            // 任务被取消，这是预期的 / Task was cancelled, this is expected
        }
        
        _periodicTimer.Dispose();
        _cancellationTokenSource.Dispose();
        _recoveryLock.Dispose();
    }

    /// <summary>
    /// 获取Bot的当前恢复状态 / Gets the current recovery state for a bot
    /// </summary>
    /// <param name="botName">Bot名称 / Bot name</param>
    /// <returns>恢复状态，如果不存在则为null / Recovery state, or null if not found</returns>
    public BotRecoveryState? GetRecoveryState(string botName)
    {
        return _recoveryStates.TryGetValue(botName, out var state) ? state : null;
    }

    /// <summary>
    /// 重置Bot的恢复状态 / Resets the recovery state for a bot
    /// </summary>
    /// <param name="botName">Bot名称 / Bot name</param>
    public void ResetRecoveryState(string botName)
    {
        if (_recoveryStates.TryGetValue(botName, out var state))
        {
            state.ConsecutiveFailures = 0;
            state.ClearCrashHistory();
            state.LastRecoveryAttempt = null;
            state.IsRecovering = false;
        }
    }
    
    /// <summary>
    /// 启用恢复服务 / Enables the recovery service
    /// </summary>
    public void EnableRecovery()
    {
        _config.EnableRecovery = true;
        LogUtil.LogInfo("Bot recovery service enabled", "Recovery");
    }
    
    /// <summary>
    /// 禁用恢复服务 / Disables the recovery service
    /// </summary>
    public void DisableRecovery()
    {
        _config.EnableRecovery = false;
        LogUtil.LogInfo("Bot recovery service disabled", "Recovery");
    }
}

/// <summary>
/// Configuration for the recovery service (simplified version of RecoverySettings).
/// 恢复服务配置类 / Configuration for the recovery service
/// </summary>
/// <remarks>
/// RecoverySettings的简化版本
/// Simplified version of RecoverySettings
/// </remarks>
public class RecoveryConfiguration
{
    /// <summary>启用恢复 / Enable recovery</summary>
    public bool EnableRecovery { get; set; } = true;
    
    /// <summary>最大恢复尝试次数 / Maximum recovery attempts</summary>
    public int MaxRecoveryAttempts { get; set; } = 3;
    
    /// <summary>初始恢复延迟（秒） / Initial recovery delay in seconds</summary>
    public int InitialRecoveryDelaySeconds { get; set; } = 5;
    
    /// <summary>最大恢复延迟（秒） / Maximum recovery delay in seconds</summary>
    public int MaxRecoveryDelaySeconds { get; set; } = 300;
    
    /// <summary>退避倍数 / Backoff multiplier</summary>
    public double BackoffMultiplier { get; set; } = 2.0;
    
    /// <summary>崩溃历史窗口（分钟） / Crash history window in minutes</summary>
    public int CrashHistoryWindowMinutes { get; set; } = 60;
    
    /// <summary>窗口内最大崩溃次数 / Maximum crashes in window</summary>
    public int MaxCrashesInWindow { get; set; } = 5;
    
    /// <summary>恢复有意停止的Bot / Recover intentional stops</summary>
    public bool RecoverIntentionalStops { get; set; } = false;
    
    /// <summary>最小稳定运行时间（秒） / Minimum stable uptime in seconds</summary>
    public int MinimumStableUptimeSeconds { get; set; } = 600;
    
    /// <summary>尝试恢复时通知 / Notify on recovery attempt</summary>
    public bool NotifyOnRecoveryAttempt { get; set; } = true;
    
    /// <summary>恢复失败时通知 / Notify on recovery failure</summary>
    public bool NotifyOnRecoveryFailure { get; set; } = true;
}

/// <summary>
/// 跟踪单个Bot的恢复状态 / Tracks the recovery state of an individual bot
/// </summary>
public class BotRecoveryState
{
    /// <summary>
    /// 崩溃历史记录 / Crash history
    /// </summary>
    private readonly ConcurrentBag<DateTime> _crashHistory = new();
    
    /// <summary>
    /// 连续失败次数 / Consecutive failures
    /// </summary>
    private int _consecutiveFailures;
    
    /// <summary>
    /// 是否正在恢复 / Is recovering
    /// </summary>
    private bool _isRecovering;
    
    /// <summary>Bot名称 / Bot name</summary>
    public string BotName { get; init; } = string.Empty;
    
    /// <summary>连续失败次数 / Consecutive failures</summary>
    public int ConsecutiveFailures 
    { 
        get => _consecutiveFailures;
        set => Interlocked.Exchange(ref _consecutiveFailures, value);
    }
    
    /// <summary>崩溃历史记录（只读） / Crash history (read-only)</summary>
    public IReadOnlyCollection<DateTime> CrashHistory => _crashHistory;
    
    /// <summary>最后一次恢复尝试时间 / Last recovery attempt time</summary>
    public DateTime? LastRecoveryAttempt { get; set; }
    
    /// <summary>最后启动时间 / Last start time</summary>
    public DateTime LastStartTime { get; set; }
    
    /// <summary>是否有意停止 / Is intentionally stopped</summary>
    public bool IsIntentionallyStopped { get; set; }
    
    /// <summary>是否正在恢复 / Is recovering</summary>
    public bool IsRecovering 
    { 
        get => _isRecovering;
        set => _isRecovering = value;
    }
    
    /// <summary>
    /// 添加崩溃时间 / Adds a crash time
    /// </summary>
    /// <param name="crashTime">崩溃时间 / Crash time</param>
    public void AddCrashTime(DateTime crashTime)
    {
        _crashHistory.Add(crashTime);
    }
    
    /// <summary>
    /// 清除崩溃历史 / Clears crash history
    /// </summary>
    public void ClearCrashHistory()
    {
        _crashHistory.Clear();
    }
    
    /// <summary>
    /// 移除满足条件的旧崩溃记录 / Removes old crashes that match the predicate
    /// </summary>
    /// <param name="predicate">判断条件 / Predicate condition</param>
    /// <returns>移除的记录数 / Number of records removed</returns>
    public int RemoveOldCrashes(Func<DateTime, bool> predicate)
    {
        var current = _crashHistory.ToList();
        var toKeep = current.Where(crash => !predicate(crash)).ToList();
        
        if (current.Count == toKeep.Count)
            return 0;
            
        _crashHistory.Clear();
        foreach (var crash in toKeep)
            _crashHistory.Add(crash);
            
        return current.Count - toKeep.Count;
    }
}

/// <summary>
/// Bot恢复事件参数 / Event arguments for bot recovery events
/// </summary>
public class BotRecoveryEventArgs : EventArgs
{
    /// <summary>Bot名称 / Bot name</summary>
    public string BotName { get; set; } = string.Empty;
    
    /// <summary>尝试次数 / Attempt number</summary>
    public int AttemptNumber { get; set; }
    
    /// <summary>是否成功 / Is success</summary>
    public bool IsSuccess { get; set; }
    
    /// <summary>失败原因 / Failure reason</summary>
    public string? FailureReason { get; set; }
}

/// <summary>
/// Bot崩溃事件参数 / Event arguments for bot crash events
/// </summary>
public class BotCrashEventArgs : EventArgs
{
    /// <summary>Bot名称 / Bot name</summary>
    public string BotName { get; set; } = string.Empty;
    
    /// <summary>崩溃时间 / Crash time</summary>
    public DateTime CrashTime { get; set; }
    
    /// <summary>尝试次数 / Attempt number</summary>
    public int AttemptNumber { get; set; }
}