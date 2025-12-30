using System;
using System.Collections.Generic;
using System.Linq;

namespace SysBot.Base;

/// <summary>
/// Manages a collection of bots and their execution lifecycle.
/// 管理 Bot 集合及其执行生命周期。
/// </summary>
/// <typeparam name="T">The console bot configuration type. 主机 Bot 配置类型。</typeparam>
public class BotRunner<T> where T : class, IConsoleBotConfig
{
    /// <summary>
    /// The list of bot sources being managed.
    /// 正在管理的 Bot 源列表。
    /// </summary>
    public readonly List<BotSource<T>> Bots = [];

    /// <summary>
    /// Gets a value indicating whether any bot is currently running.
    /// 获取一个值,该值指示是否有任何 Bot 当前正在运行。
    /// </summary>
    public bool IsRunning => Bots.Any(z => z.IsRunning);

    /// <summary>
    /// Gets a value indicating whether the runner was initialized to run once.
    /// 获取一个值,该值指示运行器是否已初始化为运行一次。
    /// </summary>
    public bool RunOnce { get; private set; }

    /// <summary>
    /// Adds a bot to the runner.
    /// 将 Bot 添加到运行器。
    /// </summary>
    /// <param name="bot">The bot routine executor to add. 要添加的 Bot 例程执行器。</param>
    /// <exception cref="ArgumentException">Thrown when a bot with the same connection already exists. 当具有相同连接的 Bot 已存在时抛出。</exception>
    public virtual void Add(RoutineExecutor<T> bot)
    {
        if (Bots.Any(z => z.Bot.Connection.Equals(bot.Connection)))
            throw new ArgumentException($"{nameof(bot.Connection)} has already been added.");
        Bots.Add(new BotSource<T>(bot));
    }

    /// <summary>
    /// Removes a bot from the runner.
    /// 从运行器中移除 Bot。
    /// </summary>
    /// <param name="cfg">The bot configuration to remove. 要移除的 Bot 配置。</param>
    /// <param name="callStop">If true, stops the bot before removing. 如果为 true,则在移除前停止 Bot。</param>
    /// <returns>True if the bot was found and removed; otherwise, false. 如果找到并移除了 Bot,则为 true;否则为 false。</returns>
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
    /// Initializes the runner to run once.
    /// 初始化运行器以运行一次。
    /// </summary>
    public virtual void InitializeStart()
    {
        RunOnce = true;
    }

    /// <summary>
    /// Starts all managed bots.
    /// 启动所有管理的 Bot。
    /// </summary>
    public virtual void StartAll()
    {
        foreach (var b in Bots)
            b.Start();
    }

    /// <summary>
    /// Stops all managed bots.
    /// 停止所有管理的 Bot。
    /// </summary>
    public virtual void StopAll()
    {
        foreach (var b in Bots)
            b.Stop();
    }

    /// <summary>
    /// Pauses all managed bots.
    /// 暂停所有管理的 Bot。
    /// </summary>
    public virtual void PauseAll()
    {
        // Tell all the bots to go to Idle after finishing.
        // 告诉所有 Bot 在完成后进入空闲状态。
        foreach (var b in Bots)
            b.Pause();
    }

    /// <summary>
    /// Resumes all paused bots.
    /// 恢复所有已暂停的 Bot。
    /// </summary>
    public virtual void ResumeAll()
    {
        // Tell all the bots to go to Idle after finishing.
        // 告诉所有 Bot 在完成后进入空闲状态。
        foreach (var b in Bots)
            b.Resume();
    }

    /// <summary>
    /// Gets a bot source by its configuration.
    /// 通过配置获取 Bot 源。
    /// </summary>
    /// <param name="config">The bot configuration. Bot 配置。</param>
    /// <returns>The matching bot source, or null if not found. 匹配的 Bot 源,如果未找到则为 null。</returns>
    public BotSource<T>? GetBot(IConsoleBotConfig config) => Bots.Find(z => z.Bot.Config.Equals(config));

    /// <summary>
    /// Gets a bot source by its IP address.
    /// 通过 IP 地址获取 Bot 源。
    /// </summary>
    /// <param name="ip">The IP address. IP 地址。</param>
    /// <returns>The matching bot source, or null if not found. 匹配的 Bot 源,如果未找到则为 null。</returns>
    public BotSource<T>? GetBot(string ip) => Bots.Find(z => z.Bot.Config.Matches(ip));
}
