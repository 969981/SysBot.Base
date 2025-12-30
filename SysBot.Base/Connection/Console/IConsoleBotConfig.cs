namespace SysBot.Base;

/// <summary>
/// Bare minimum details for a saved configuration object.
/// 保存的配置对象的最基本详细信息。
/// </summary>
public interface IConsoleBotConfig
{
    /// <summary>
    /// Checks if the <see cref="IConsoleBotConfig"/> is valid or not.
    /// 检查 <see cref="IConsoleBotConfig"/> 是否有效。
    /// </summary>
    /// <returns>True if valid; otherwise, false. 如果有效则为 true,否则为 false。</returns>
    bool IsValid();

    /// <summary>
    /// Checks if the config matches the input <see cref="magic"/>.
    /// 检查配置是否匹配输入的 <see cref="magic"/>。
    /// </summary>
    /// <param name="magic">Magic value to be used by the comparison to see if it matches. 用于比较的魔术值以查看是否匹配。</param>
    /// <returns>True if matches; otherwise, false. 如果匹配则为 true,否则为 false。</returns>
    bool Matches(string magic);
}

/// <summary>
/// Exposes methods to obtain the communication object that interacts with the console.
/// 公开获取与主机交互的通信对象的方法。
/// </summary>
/// <typeparam name="TSync">The synchronous connection type. 同步连接类型。</typeparam>
/// <typeparam name="TAsync">The asynchronous connection type. 异步连接类型。</typeparam>
public interface IConsoleBotConnector<out TSync, out TAsync>
{
    /// <summary>
    /// Obtains the synchronous communication implementation for this console.
    /// 获取此主机的同步通信实现。
    /// </summary>
    /// <returns>The synchronous connection instance. 同步连接实例。</returns>
    TSync CreateSync();

    /// <summary>
    /// Obtains the asynchronous communication implementation for this console.
    /// 获取此主机的异步通信实现。
    /// </summary>
    /// <returns>The asynchronous connection instance. 异步连接实例。</returns>
    TAsync CreateAsynchronous();
}

/// <summary>
/// Combined interface for less verbosity of implementers
/// 组合接口,减少实现者的冗余
/// </summary>
/// <typeparam name="TSync">The synchronous connection type. 同步连接类型。</typeparam>
/// <typeparam name="TAsync">The asynchronous connection type. 异步连接类型。</typeparam>
public interface IConsoleBotManaged<out TSync, out TAsync> : IConsoleBotConfig, IConsoleBotConnector<TSync, TAsync>
{
    /// <summary>
    /// Gets the inner configuration object.
    /// 获取内部配置对象。
    /// </summary>
    /// <returns>The inner console bot configuration. 内部主机 Bot 配置。</returns>
    IConsoleBotConfig GetInnerConfig();
}
