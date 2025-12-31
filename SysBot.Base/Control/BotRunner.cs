using System;
using System.Collections.Generic;
using System.Linq;

namespace SysBot.Base;

/// <summary>
/// Bot运行器 / Bot runner
/// </summary>
/// <typeparam name="T">Bot配置类型 / Bot configuration type</typeparam>
/// <remarks>
/// 管理多个Bot实例的运行状态和生命周期
/// Manages the running state and lifecycle of multiple bot instances
/// </remarks>
public class BotRunner<T> where T : class, IConsoleBotConfig
{
    /// <summary>
    /// Bot源列表 / List of bot sources
    /// </summary>
    public readonly List<BotSource<T>> Bots = [];

    /// <summary>
    /// 是否有Bot正在运行 / Whether any bot is running
    /// </summary>
    public bool IsRunning => Bots.Any(z => z.IsRunning);

    /// <summary>
    /// 是否只运行一次 / Whether to run only once
    /// </summary>
    public bool RunOnce { get; protected set; }

    /// <summary>
    /// 添加Bot到运行器 / Adds a bot to the runner
    /// </summary>
    /// <param name="bot">要添加的Bot执行器 / Bot executor to add</param>
    /// <exception cref="ArgumentException">当Bot连接已存在时抛出 / Thrown when bot connection already exists</exception>
    public virtual void Add(RoutineExecutor<T> bot)
    {
        if (Bots.Any(z => z.Bot.Connection.Equals(bot.Connection)))
            throw new ArgumentException($"{nameof(bot.Connection)} has already been added.");
        Bots.Add(new BotSource<T>(bot));
    }

    /// <summary>
    /// 根据配置获取Bot / Gets a bot by configuration
    /// </summary>
    /// <param name="config">Bot配置 / Bot configuration</param>
    /// <returns>找到的Bot源，未找到返回null / Bot source if found, null otherwise</returns>
    public BotSource<T>? GetBot(IConsoleBotConfig config) => Bots.Find(z => z.Bot.Config.Equals(config));

    /// <summary>
    /// 根据IP地址获取Bot / Gets a bot by IP address
    /// </summary>
    /// <param name="ip">IP地址或标识符 / IP address or identifier</param>
    /// <returns>找到的Bot源，未找到返回null / Bot source if found, null otherwise</returns>
    public BotSource<T>? GetBot(string ip) => Bots.Find(z => z.Bot.Config.Matches(ip));

    /// <summary>
    /// 初始化启动 / Initializes startup
    /// </summary>
    public virtual void InitializeStart()
    {
        RunOnce = true;
    }

    /// <summary>
    /// 暂停所有Bot / Pauses all bots
    /// </summary>
    /// <remarks>
    /// 告诉所有Bot在完成当前任务后进入空闲状态
    /// Tells all bots to go to Idle state after finishing current task
    /// </remarks>
    public virtual void PauseAll()
    {
        // Tell all the bots to go to Idle after finishing.
        foreach (var b in Bots)
            b.Pause();
    }

    /// <summary>
    /// 移除Bot / Removes a bot
    /// </summary>
    /// <param name="cfg">要移除的Bot配置 / Bot configuration to remove</param>
    /// <param name="callStop">是否调用Stop方法 / Whether to call Stop method</param>
    /// <returns>成功移除返回true / Returns true if successfully removed</returns>
    public virtual bool Remove(IConsoleBotConfig cfg, bool callStop)
    {
        var match = GetBot(cfg);
        if (match == null)
            return false;

        if (callStop)
            match.Stop();
        return Bots.Remove(match);
    }

    /// <summary>
    /// 恢复所有Bot / Resumes all bots
    /// </summary>
    public virtual void ResumeAll()
    {
        // Tell all the bots to go to Idle after finishing.
        foreach (var b in Bots)
            b.Resume();
    }

    /// <summary>
    /// 启动所有Bot / Starts all bots
    /// </summary>
    public virtual void StartAll()
    {
        foreach (var b in Bots)
            b.Start();
    }

    /// <summary>
    /// 停止所有Bot / Stops all bots
    /// </summary>
    public virtual void StopAll()
    {
        foreach (var b in Bots)
            b.Stop();
    }
}
