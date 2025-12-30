namespace SysBot.Base;

/// <summary>
/// List of bots saved in the config.
/// 配置中保存的 Bot 列表。
/// </summary>
/// <typeparam name="T">The console bot configuration type. 主机 Bot 配置类型。</typeparam>
public class BotList<T> where T : IConsoleBotConfig
{
    /// <summary>
    /// Saved bots
    /// 已保存的 Bot
    /// </summary>
    public T[] Bots { get; set; } = [];
}
