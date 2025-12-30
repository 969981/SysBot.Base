using NLog;
using NLog.Config;
using NLog.Targets;
using System.IO;

namespace SysBot.Base;

/// <summary>
/// Generic utility class for recording type-specific logs to separate files.
/// 用于将特定类型的日志记录到单独文件的通用实用程序类。
/// </summary>
/// <typeparam name="T">The type to create a log file for. 要为其创建日志文件的类型。</typeparam>
public static class RecordUtil<T>
{
    /// <summary>
    /// Gets the logging configuration for this type.
    /// 获取此类型的日志记录配置。
    /// </summary>
    /// <returns>The logging configuration. 日志记录配置。</returns>
    private static LoggingConfiguration GetConfig()
    {
        var config = new LoggingConfiguration();
        const string dir = "records";
        Directory.CreateDirectory(dir);
        var name = typeof(T).Name;
        var record = new FileTarget("record")
        {
            FileName = Path.Combine(dir, $"{name}.txt"),
            ConcurrentWrites = true,

            ArchiveEvery = FileArchivePeriod.None,
            ArchiveNumbering = ArchiveNumberingMode.Sequence,
            ArchiveFileName = Path.Combine(dir, $"{name}.{{#}}.txt"),
            ArchiveAboveSize = 104857600, // 100MB (never)
            MaxArchiveFiles = 14,
        };
        config.AddRule(LogLevel.Debug, LogLevel.Fatal, record);
        return config;
    }

    // ReSharper disable once StaticMemberInGenericType
    private static readonly Logger Logger = new LogFactory { Configuration = GetConfig() }.GetCurrentClassLogger();

    /// <summary>
    /// Records a message to the type-specific log file.
    /// 将消息记录到特定类型的日志文件。
    /// </summary>
    /// <param name="message">The message to record. 要记录的消息。</param>
    public static void Record(string message) => Logger.Log(LogLevel.Info, message);
}
