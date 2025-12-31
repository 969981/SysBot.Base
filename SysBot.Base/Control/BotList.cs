namespace SysBot.Base;

/// <summary>
/// 配置文件中保存的Bot列表 / List of bots saved in the config
/// </summary>
/// <typeparam name="T">实现了IConsoleBotConfig的Bot配置类型 / Bot configuration type that implements IConsoleBotConfig</typeparam>
/// <remarks>
/// 用于序列化和反序列化Bot配置列表
/// Used for serializing and deserializing bot configuration lists
/// </remarks>
public class BotList<T> where T : IConsoleBotConfig
{
    /// <summary>
    /// 已保存的Bot配置数组 / Array of saved bot configurations
    /// </summary>
    public T[] Bots { get; set; } = [];
}
