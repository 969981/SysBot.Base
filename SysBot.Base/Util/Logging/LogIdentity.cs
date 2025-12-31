namespace SysBot.Base;

/// <summary>
/// 标准化的日志标识常量 / Standardized log identity constants
/// </summary>
/// <remarks>
/// 用于确保一致的日志文件夹结构，只使用这些常量进行日志记录，不要使用任意字符串
/// Used to ensure consistent folder structure. Only use these constants for logging - no arbitrary strings!
/// </remarks>
public static class LogIdentity
{
    /// <summary>
    /// 系统级操作：启动、关闭、恢复、配置等 / System-level operations: startup, shutdown, recovery, configuration, etc.
    /// </summary>
    /// <remarks>
    /// 所有系统日志都记录到 logs/System/ 目录
    /// All system logs go to logs/System/ directory
    /// </remarks>
    public const string System = "System";

    /// <summary>
    /// 用于Bot特定操作，使用Bot的Connection.Label（IP或USB标识符） / For bot-specific operations, use the bot's Connection.Label (IP or USB identifier)
    /// </summary>
    /// <param name="connectionLabel">连接标签，如"192.168.0.106"或"USB-1" / Connection label, e.g., "192.168.0.106" or "USB-1"</param>
    /// <returns>Bot标识字符串 / Bot identity string</returns>
    /// <remarks>
    /// 示例：Bot("192.168.0.106") 创建日志文件夹: logs/192.168.0.106/
    /// Example: Bot("192.168.0.106") creates log folder: logs/192.168.0.106/
    /// </remarks>
    public static string Bot(string connectionLabel) => connectionLabel;
}
