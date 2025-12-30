namespace SysBot.Base;

/// <summary>
/// Configuration settings for logging.
/// 日志记录的配置设置。
/// </summary>
public static class LogConfig
{
    /// <summary>
    /// Gets or sets the maximum number of archive log files to keep.
    /// 获取或设置要保留的最大归档日志文件数。
    /// </summary>
    public static int MaxArchiveFiles { get; set; } = 14; // 2 weeks 两周

    /// <summary>
    /// Gets or sets whether logging is enabled.
    /// 获取或设置是否启用日志记录。
    /// </summary>
    public static bool LoggingEnabled { get; set; } = true;
}
