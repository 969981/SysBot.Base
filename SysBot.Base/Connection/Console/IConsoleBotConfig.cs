namespace SysBot.Base;

/// <summary>
/// Bot配置的基本详细信息接口 / Bare minimum details for a saved configuration object
/// </summary>
/// <remarks>
/// 定义了保存的配置对象所需的最基本方法
/// Defines the minimum required methods for a saved configuration object
/// </remarks>
public interface IConsoleBotConfig
{
    /// <summary>
    /// 检查配置是否有效 / Checks if the <see cref="IConsoleBotConfig"/> is valid or not
    /// </summary>
    /// <returns>配置有效返回true，否则返回false / True if the configuration is valid, false otherwise</returns>
    bool IsValid();

    /// <summary>
    /// 检查配置是否匹配输入的魔法值 / Checks if the config matches the input <see cref="magic"/>
    /// </summary>
    /// <param name="magic">用于比较是否匹配的魔法值 / Magic value to be used by the comparison to see if it matches</param>
    /// <returns>匹配返回true，否则返回false / True if matches, false otherwise</returns>
    bool Matches(string magic);
}

/// <summary>
/// 公开获取与控制台交互的通信对象的方法 / Exposes methods to obtain the communication object that interacts with the console
/// </summary>
/// <typeparam name="TSync">同步连接类型 / Synchronous connection type</typeparam>
/// <typeparam name="TAsync">异步连接类型 / Asynchronous connection type</typeparam>
public interface IConsoleBotConnector<out TSync, out TAsync>
{
    /// <summary>
    /// 获取此控制台的异步通信实现 / Obtains the asynchronous communication implementation for this console
    /// </summary>
    /// <returns>异步通信实现对象 / Asynchronous communication implementation object</returns>
    TAsync CreateAsynchronous();

    /// <summary>
    /// 获取此控制台的同步通信实现 / Obtains the synchronous communication implementation for this console
    /// </summary>
    /// <returns>同步通信实现对象 / Synchronous communication implementation object</returns>
    TSync CreateSync();
}

/// <summary>
/// 组合接口，减少实现者的冗长代码 / Combined interface for less verbosity of implementers
/// </summary>
/// <typeparam name="TSync">同步连接类型 / Synchronous connection type</typeparam>
/// <typeparam name="TAsync">异步连接类型 / Asynchronous connection type</typeparam>
/// <remarks>
/// 将配置验证和连接创建功能组合到一个接口中
/// Combines configuration validation and connection creation functionality into a single interface
/// </remarks>
public interface IConsoleBotManaged<out TSync, out TAsync> : IConsoleBotConfig, IConsoleBotConnector<TSync, TAsync>
{
    /// <summary>
    /// 获取内部配置对象 / Gets the inner configuration object
    /// </summary>
    /// <returns>内部配置对象 / Inner configuration object</returns>
    IConsoleBotConfig GetInnerConfig();
}
