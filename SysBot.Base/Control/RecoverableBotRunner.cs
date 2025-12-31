using System;
using System.Collections.Generic;
using System.Linq;

namespace SysBot.Base;

/// <summary>
/// 支持自动恢复崩溃Bot的增强型Bot运行器 / Enhanced BotRunner that supports automatic recovery of crashed bots
/// </summary>
/// <typeparam name="T">Bot配置类型 / Bot configuration type</typeparam>
/// <remarks>
/// 此类扩展了基础BotRunner功能，添加了崩溃检测和自动恢复机制
/// This class extends the basic BotRunner functionality, adding crash detection and automatic recovery mechanisms
/// </remarks>
public class RecoverableBotRunner<T> : BotRunner<T> where T : class, IConsoleBotConfig
{
    /// <summary>
    /// Bot恢复服务实例 / Bot recovery service instance
    /// </summary>
    private BotRecoveryService<T>? _recoveryService;
    
    /// <summary>
    /// 恢复配置 / Recovery configuration
    /// </summary>
    private RecoveryConfiguration? _recoveryConfig;

    /// <summary>
    /// 获取此运行器的恢复服务 / Gets the recovery service for this runner
    /// </summary>
    public BotRecoveryService<T>? RecoveryService => _recoveryService;

    /// <summary>
    /// 使用给定配置初始化恢复服务 / Initializes the recovery service with the given configuration
    /// </summary>
    /// <param name="config">恢复配置 / Recovery configuration</param>
    public void InitializeRecovery(RecoveryConfiguration config)
    {
        // 如果已存在恢复服务，先释放它 / Dispose existing recovery service if any
        if (_recoveryService != null)
        {
            _recoveryService.Dispose();
        }

        _recoveryConfig = config;
        _recoveryService = new BotRecoveryService<T>(this, config);
        
        // 订阅恢复事件以进行日志记录 / Subscribe to recovery events for logging
        _recoveryService.BotCrashed += OnBotCrashed;
        _recoveryService.RecoveryAttempted += OnRecoveryAttempted;
        _recoveryService.RecoverySucceeded += OnRecoverySucceeded;
        _recoveryService.RecoveryFailed += OnRecoveryFailed;
        
        LogUtil.LogInfo("Bot recovery service initialized", "Recovery");
    }

    /// <summary>
    /// 添加支持恢复的Bot / Adds a bot with recovery support
    /// </summary>
    /// <param name="bot">要添加的Bot执行器 / Bot executor to add</param>
    /// <exception cref="ArgumentException">当连接已存在时抛出 / Thrown when connection already exists</exception>
    public override void Add(RoutineExecutor<T> bot)
    {
        if (Bots.Any(z => z.Bot.Connection.Equals(bot.Connection)))
            throw new ArgumentException($"{nameof(bot.Connection)} has already been added.");
        
        // 如果启用了恢复，创建可恢复的Bot源 / Create a recoverable bot source if recovery is enabled
        if (_recoveryService != null)
        {
            var recoverableBot = new RecoverableBotSource<T>(bot, _recoveryService);
            Bots.Add(recoverableBot);
        }
        else
        {
            // 回退到常规Bot源 / Fallback to regular bot source
            Bots.Add(new BotSource<T>(bot));
        }
    }

    /// <summary>
    /// 将现有Bot转换为可恢复类型（如果稍后启用了恢复） / Converts existing bots to recoverable if recovery is enabled later
    /// </summary>
    public void ConvertToRecoverable()
    {
        if (_recoveryService == null)
            return;

        // 查找所有非可恢复的Bot / Find all non-recoverable bots
        var regularBots = Bots.Where(b => !(b is RecoverableBotSource<T>)).ToList();
        
        foreach (var bot in regularBots)
        {
            var index = Bots.IndexOf(bot);
            var recoverableBot = new RecoverableBotSource<T>(bot.Bot, _recoveryService);
            
            // 保留状态 / Preserve state
            if (bot.IsRunning)
            {
                bot.Stop();
                Bots[index] = recoverableBot;
                recoverableBot.Start();
            }
            else
            {
                Bots[index] = recoverableBot;
            }
        }
    }

    /// <summary>
    /// 停止所有Bot / Stops all bots
    /// </summary>
    /// <remarks>
    /// 在停止之前将所有Bot标记为有意停止，以防止恢复服务尝试重启它们
    /// Marks all bots as intentionally stopped before stopping to prevent recovery service from attempting to restart them
    /// </remarks>
    public override void StopAll()
    {
        // 在停止之前将所有Bot标记为有意停止 / Mark all bots as intentionally stopped before stopping
        foreach (var bot in Bots)
        {
            if (bot is RecoverableBotSource<T> recoverableBot)
            {
                _recoveryService?.MarkIntentionallyStopped(recoverableBot.Bot.Connection.Name);
            }
        }
        
        base.StopAll();
    }

    /// <summary>
    /// 释放恢复服务 / Disposes of the recovery service
    /// </summary>
    public void DisposeRecovery()
    {
        _recoveryService?.Dispose();
        _recoveryService = null;
    }

    // Event handlers for recovery events
    /*
     *
     * 恢复事件处理器 / Recovery Event Handlers
     *
     */

    /// <summary>
    /// Bot崩溃事件处理器 / Bot crashed event handler
    /// </summary>
    /// <param name="sender">事件发送者 / Event sender</param>
    /// <param name="e">崩溃事件参数 / Crash event arguments</param>
    private void OnBotCrashed(object? sender, BotCrashEventArgs e)
    {
        LogUtil.LogError($"Bot {e.BotName} crashed at {e.CrashTime:yyyy-MM-dd HH:mm:ss}", "Recovery");
    }

    /// <summary>
    /// 尝试恢复事件处理器 / Recovery attempted event handler
    /// </summary>
    /// <param name="sender">事件发送者 / Event sender</param>
    /// <param name="e">恢复事件参数 / Recovery event arguments</param>
    private void OnRecoveryAttempted(object? sender, BotRecoveryEventArgs e)
    {
        LogUtil.LogInfo($"Attempting recovery for {e.BotName} (attempt {e.AttemptNumber})", "Recovery");
    }

    /// <summary>
    /// 恢复成功事件处理器 / Recovery succeeded event handler
    /// </summary>
    /// <param name="sender">事件发送者 / Event sender</param>
    /// <param name="e">恢复事件参数 / Recovery event arguments</param>
    private void OnRecoverySucceeded(object? sender, BotRecoveryEventArgs e)
    {
        LogUtil.LogInfo($"Successfully recovered {e.BotName} after {e.AttemptNumber} attempt(s)", "Recovery");
    }

    /// <summary>
    /// 恢复失败事件处理器 / Recovery failed event handler
    /// </summary>
    /// <param name="sender">事件发送者 / Event sender</param>
    /// <param name="e">恢复事件参数 / Recovery event arguments</param>
    private void OnRecoveryFailed(object? sender, BotRecoveryEventArgs e)
    {
        LogUtil.LogError($"Failed to recover {e.BotName} after {e.AttemptNumber} attempts. Reason: {e.FailureReason}", "Recovery");
    }

    /*
     *
     * 恢复管理方法 / Recovery Management Methods
     *
     */

    /// <summary>
    /// 获取所有Bot的恢复统计信息 / Gets recovery statistics for all bots
    /// </summary>
    /// <returns>Bot名称到恢复状态的字典 / Dictionary of bot name to recovery state</returns>
    public Dictionary<string, BotRecoveryState?> GetRecoveryStatistics()
    {
        var stats = new Dictionary<string, BotRecoveryState?>();
        
        foreach (var bot in Bots)
        {
            var state = bot.GetRecoveryState();
            stats[bot.Bot.Connection.Name] = state;
        }
        
        return stats;
    }

    /// <summary>
    /// 重置特定Bot的恢复状态 / Resets recovery state for a specific bot
    /// </summary>
    /// <param name="botName">Bot名称 / Bot name</param>
    public void ResetBotRecovery(string botName)
    {
        _recoveryService?.ResetRecoveryState(botName);
    }

    /// <summary>
    /// 临时禁用恢复以进行维护或调试 / Temporarily disables recovery for maintenance or debugging
    /// </summary>
    public void DisableRecovery()
    {
        if (_recoveryConfig != null)
        {
            _recoveryConfig.EnableRecovery = false;
        }
    }

    /// <summary>
    /// 维护后重新启用恢复 / Re-enables recovery after maintenance
    /// </summary>
    public void EnableRecovery()
    {
        if (_recoveryConfig != null)
        {
            _recoveryConfig.EnableRecovery = true;
        }
    }
    
    /// <summary>
    /// 获取恢复服务实例 / Gets the recovery service instance
    /// </summary>
    /// <returns>恢复服务实例，如果未初始化则为null / Recovery service instance, or null if not initialized</returns>
    public BotRecoveryService<T>? GetRecoveryService() => _recoveryService;
}