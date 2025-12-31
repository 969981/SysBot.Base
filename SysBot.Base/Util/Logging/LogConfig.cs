namespace SysBot.Base;

/// <summary>
/// 日志系统配置类 / Configuration for the logging system
/// </summary>
/// <remarks>
/// 提供全局日志系统的配置选项，包括文件分割、归档和性能优化
/// Provides configuration options for the global logging system, including file splitting, archiving, and performance optimization
/// </remarks>
public static class LogConfig
{
    /// <summary>
    /// 启用或禁用所有日志记录 / Enable or disable all logging
    /// </summary>
    /// <remarks>
    /// 设置为false时完全禁用日志系统，提高性能
    /// Setting to false completely disables the logging system for improved performance
    /// </remarks>
    public static bool LoggingEnabled { get; set; } = true;

    /// <summary>
    /// 保留的归档日志文件数量（默认：14天） / Number of archived log files to keep (default: 14 days)
    /// </summary>
    public static int MaxArchiveFiles { get; set; } = 14;

    /// <summary>
    /// 启用每个Bot独立的日志文件 / Enable per-bot log files in addition to the master log
    /// </summary>
    /// <remarks>
    /// 启用后，每个Bot将拥有自己的日志文件：logs/{BotName}/SysBotLog.txt
    /// 默认：true - 每个IP获取自己的文件夹及所有相关日志
    /// When enabled, each bot will have its own log file: logs/{BotName}/SysBotLog.txt
    /// DEFAULT: true - each IP gets its own folder with all related logs
    /// </remarks>
    public static bool EnablePerBotLogging { get; set; } = true;

    /// <summary>
    /// 启用后，主日志文件仍将包含所有Bot日志 / When enabled, the master log file will still contain all bot logs
    /// </summary>
    /// <remarks>
    /// 禁用后，仅写入每个Bot的独立日志（节省磁盘空间并提高性能）
    /// 默认：true - 主日志包含所有内容以保持向后兼容性
    /// When disabled, only per-bot logs are written (saves disk space and improves performance)
    /// DEFAULT: true - master log contains everything for backward compatibility
    /// </remarks>
    public static bool EnableMasterLog { get; set; } = true;

    /// <summary>
    /// 在日志文件名中包含时间戳（用于调试特定会话） / Include timestamp in log file names (useful for debugging specific sessions)
    /// </summary>
    /// <remarks>
    /// 格式：logs/{BotName}/SysBotLog_{yyyy-MM-dd_HH-mm-ss}.txt
    /// Format: logs/{BotName}/SysBotLog_{yyyy-MM-dd_HH-mm-ss}.txt
    /// </remarks>
    public static bool IncludeTimestampInFilename { get; set; } = false;

    /// <summary>
    /// 单个日志文件归档前的最大大小（字节） / Maximum size for individual log files before archiving (in bytes)
    /// </summary>
    /// <remarks>
    /// 默认：50MB (52428800 字节)
    /// Default: 50MB (52428800 bytes)
    /// </remarks>
    public static long MaxLogFileSize { get; set; } = 52428800;

    /// <summary>
    /// 系统组件将记录到单个"System"文件夹而不是各自的文件夹 / System components will log to a single "System" folder instead of individual folders
    /// </summary>
    /// <remarks>
    /// 当您有许多系统服务运行时，减少混乱
    /// 默认：true - 将所有系统日志合并到一个文件夹中
    /// Reduces clutter when you have many system services running
    /// DEFAULT: true - consolidate all system logs into one folder
    /// </remarks>
    public static bool ConsolidateSystemLogs { get; set; } = true;

    /// <summary>
    /// 被视为"系统"组件的标识前缀列表 / List of identity prefixes that are considered "system" components
    /// </summary>
    /// <remarks>
    /// 如果启用ConsolidateSystemLogs，这些组件都将记录到"System"文件夹
    /// These will all log to the "System" folder if ConsolidateSystemLogs is enabled
    /// </remarks>
    public static readonly string[] SystemIdentities =
    [
        // 核心系统组件 / Core system components
        "System", "SysBot", "Bot", "Form", "Hub",

        // 恢复和监控 / Recovery and monitoring
        "Recovery", "RecoveryNotification",

        // Web服务 / Web services
        "WebServer", "WebTrade", "WebDump", "WebTradeNotifier", "TCP",

        // Discord集成 / Discord integration
        "Discord", "SysCord",

        // 队列和交易管理 / Queue and trade management
        "QueueHelper", "TradeQueueInfo", "BatchTracker", "Barrier",

        // 工具类 / Utilities
        "Echo", "Dump", "Tray", "Legalizer",

        // 服务 / Services
        "BotTaskService", "RestartManager", "PokemonPool"
    ];

    /// <summary>
    /// 启用旧归档日志文件的定期清理 / Enable periodic cleanup of old archived log files
    /// </summary>
    /// <remarks>
    /// 禁用时，日志保留仅由NLog的MaxArchiveFiles设置控制
    /// 默认：false - 依赖NLog的内置归档行为
    /// When disabled, log retention is controlled only by NLog's MaxArchiveFiles setting
    /// DEFAULT: false - rely on NLog's built-in archiving behavior
    /// </remarks>
    public static bool EnableLogFileCleanup { get; set; } = false;

    /// <summary>
    /// 启用EnableLogFileCleanup时，归档日志文件的保留天数 / Number of days to retain archived log files when EnableLogFileCleanup is true
    /// </summary>
    /// <remarks>
    /// 在定期清理期间，早于此天数的文件将被删除
    /// 默认：7天
    /// Files older than this will be deleted during periodic cleanup
    /// DEFAULT: 7 days
    /// </remarks>
    public static int LogFileRetentionDays { get; set; } = 7;
}
