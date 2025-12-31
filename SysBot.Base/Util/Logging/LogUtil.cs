using NLog;
using NLog.Config;
using NLog.Targets;
using System;
using System.Collections.Concurrent;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Text;

namespace SysBot.Base;

/// <summary>
/// 日志处理逻辑包装器（通过NLog实现） / Logic wrapper to handle logging (via NLog)
/// </summary>
/// <remarks>
/// 支持主日志（所有Bot）和每个Bot独立的日志文件，以实现更好的组织
/// Supports both master log (all bots) and per-bot log files for better organization
/// </remarks>
public static class LogUtil
{
    /// <summary>
    /// 日志转发器列表，如果需要将消息转发到其他地方可以在此挂钩 / List of log forwarders, hook in here if you want to forward the message elsewhere
    /// </summary>
    public static readonly List<ILogForwarder> Forwarders = [];

    /// <summary>
    /// NLog记录器实例 / NLog logger instance
    /// </summary>
    private static readonly Logger Logger = LogManager.GetCurrentClassLogger();

    /// <summary>
    /// 每个Bot的记录器缓存，避免重复创建 / Cache of per-bot loggers to avoid recreating them
    /// </summary>
    private static readonly ConcurrentDictionary<string, Logger> BotLoggers = new();

    /// <summary>
    /// 早期Bot日志缓冲区（在训练师识别之前） / Buffer for early bot logs before trainer identification
    /// </summary>
    /// <remarks>
    /// 键：连接IP/USB标识符，值：缓冲的日志条目列表
    /// Key: Connection IP/USB identifier, Value: List of buffered log entries
    /// </remarks>
    private static readonly ConcurrentDictionary<string, List<BufferedLogEntry>> LogBuffer = new();

    /// <summary>
    /// 工作目录路径 / Working directory path
    /// </summary>
    private static readonly string WorkingDirectory = Path.GetDirectoryName(Environment.ProcessPath)!;

    /// <summary>
    /// 缓冲日志条目记录 / Buffered log entry record
    /// </summary>
    /// <param name="Level">日志级别 / Log level</param>
    /// <param name="Message">日志消息 / Log message</param>
    /// <param name="Timestamp">时间戳 / Timestamp</param>
    private record BufferedLogEntry(LogLevel Level, string Message, DateTime Timestamp);

    /// <summary>
    /// 静态构造函数，初始化NLog配置 / Static constructor, initializes NLog configuration
    /// </summary>
    static LogUtil()
    {
        if (!LogConfig.LoggingEnabled)
            return;

        var config = new LoggingConfiguration();
        Directory.CreateDirectory("logs");

        // 主日志文件（所有Bot合并）- 仅在启用时 / Master log file (all bots combined) - only if enabled
        if (LogConfig.EnableMasterLog)
        {
            var masterLogFile = new FileTarget("masterlog")
            {
                FileName = Path.Combine(WorkingDirectory, "logs", "SysBotLog.txt"),
                ConcurrentWrites = true,

                ArchiveEvery = FileArchivePeriod.Day,
                ArchiveNumbering = ArchiveNumberingMode.Date,
                ArchiveFileName = Path.Combine(WorkingDirectory, "logs", "SysBotLog.{#}.txt"),
                ArchiveDateFormat = "yyyy-MM-dd",
                ArchiveAboveSize = LogConfig.MaxLogFileSize,
                MaxArchiveFiles = LogConfig.MaxArchiveFiles,
                Encoding = Encoding.Unicode,
                WriteBom = true,
            };
            config.AddRule(LogLevel.Debug, LogLevel.Fatal, masterLogFile);
        }

        LogManager.Configuration = config;
    }

    /// <summary>
    /// 最后一次记录日志的时间 / Last time a log was recorded
    /// </summary>
    public static DateTime LastLogged { get; private set; } = DateTime.Now;

    /// <summary>
    /// 获取或创建指定Bot标识的专用记录器 / Gets or creates a per-bot logger for the specified bot identity
    /// </summary>
    /// <param name="identity">Bot标识符（例如"USB-1"、"192.168.1.100"） / Bot identifier (e.g., "USB-1", "192.168.1.100")</param>
    /// <returns>Bot的记录器实例 / Logger instance for the bot</returns>
    private static Logger GetOrCreateBotLogger(string identity)
    {
        if (!LogConfig.EnablePerBotLogging || !LogConfig.LoggingEnabled)
            return Logger;

        return BotLoggers.GetOrAdd(identity, botName =>
        {
            // 清理Bot名称以符合文件系统要求 / Sanitize bot name for file system
            var safeBotName = SanitizeBotName(botName);
            var botLogDir = Path.Combine(WorkingDirectory, "logs", safeBotName);
            Directory.CreateDirectory(botLogDir);

            // 创建唯一的记录器名称以避免冲突 / Create a unique logger name to avoid conflicts
            var loggerName = $"BotLogger_{safeBotName}";
            var botLogger = LogManager.GetLogger(loggerName);

            // 配置每个Bot的日志目标 / Configure per-bot log target
            var config = LogManager.Configuration ?? new LoggingConfiguration();

            var fileName = LogConfig.IncludeTimestampInFilename
                ? $"SysBotLog_{DateTime.Now:yyyy-MM-dd_HH-mm-ss}.txt"
                : "SysBotLog.txt";

            var botLogTarget = new FileTarget($"botlog_{safeBotName}")
            {
                FileName = Path.Combine(botLogDir, fileName),
                ConcurrentWrites = true,

                ArchiveEvery = FileArchivePeriod.Day,
                ArchiveNumbering = ArchiveNumberingMode.Date,
                ArchiveFileName = Path.Combine(botLogDir, "SysBotLog.{#}.txt"),
                ArchiveDateFormat = "yyyy-MM-dd",
                ArchiveAboveSize = LogConfig.MaxLogFileSize,
                MaxArchiveFiles = LogConfig.MaxArchiveFiles,
                Encoding = Encoding.Unicode,
                WriteBom = true,
                Layout = "${longdate}|${level:uppercase=true}|${logger}|${message}${onexception:inner=${newline}${exception:format=tostring}}"
            };

            config.AddTarget(botLogTarget);
            config.AddRule(LogLevel.Debug, LogLevel.Fatal, botLogTarget, loggerName);

            LogManager.Configuration = config;

            return botLogger;
        });
    }

    /// <summary>
    /// Sanitizes bot name for use in file paths
    /// Creates folders like: logs/HeXbyt3-483256/, logs/A-Z-734959/, logs/System/
    /// 清理Bot名称以用于文件路径 / Sanitizes bot name for use in file paths
    /// </summary>
    /// <param name="botName">Bot名称 / Bot name</param>
    /// <returns>清理后的Bot名称 / Sanitized bot name</returns>
    /// <remarks>
    /// 创建如下文件夹：logs/HeXbyt3-483256/、logs/A-Z-734959/、logs/System/
    /// Creates folders like: logs/HeXbyt3-483256/, logs/A-Z-734959/, logs/System/
    /// </remarks>
    private static string SanitizeBotName(string botName)
    {
        if (string.IsNullOrWhiteSpace(botName))
            return "UnknownBot";

        // 检查是否是系统组件，应该合并到System文件夹 / Check if this is a system component and should be consolidated
        if (LogConfig.ConsolidateSystemLogs)
        {
            foreach (var systemIdentity in LogConfig.SystemIdentities)
            {
                if (botName.Equals(systemIdentity, StringComparison.OrdinalIgnoreCase) ||
                    botName.StartsWith(systemIdentity + " ", StringComparison.OrdinalIgnoreCase) ||
                    botName.StartsWith(systemIdentity + ":", StringComparison.OrdinalIgnoreCase))
                {
                    return "System";
                }
            }
        }

        // 保留完整标识符（例如"HeXbyt3-483256"、"USB-1"） / Keep the full identifier (e.g., "HeXbyt3-483256", "USB-1")
        // 仅清理无效的文件系统字符 / Just sanitize invalid file system characters
        var invalid = Path.GetInvalidFileNameChars();
        var sanitized = string.Join("_", botName.Split(invalid, StringSplitOptions.RemoveEmptyEntries));

        // 删除任何尾随/前导空格或下划线 / Remove any trailing/leading whitespace or underscores
        sanitized = sanitized.Trim('_', ' ');

        return string.IsNullOrWhiteSpace(sanitized) ? "UnknownBot" : sanitized;
    }

    /// <summary>
    /// 检查标识是否是训练师标识符（Name-XXXXXX格式） / Checks if an identity is a trainer identifier (Name-XXXXXX format)
    /// </summary>
    /// <param name="identity">标识字符串 / Identity string</param>
    /// <returns>是训练师标识符返回true / Returns true if trainer identifier</returns>
    private static bool IsTrainerIdentifier(string identity)
    {
        return identity.Contains('-') && System.Text.RegularExpressions.Regex.IsMatch(identity, @"-\d{6}$");
    }

    /// <summary>
    /// 检查标识是否应跳过每个Bot的日志记录（系统级服务） / Checks if identity should skip per-bot logging (system-wide services)
    /// </summary>
    /// <param name="identity">标识字符串 / Identity string</param>
    /// <returns>是全局标识返回true / Returns true if global identity</returns>
    private static bool IsGlobalIdentity(string identity)
    {
        return LogConfig.SystemIdentities.Any(prefix => identity.Equals(prefix, StringComparison.OrdinalIgnoreCase) ||
                                                         identity.StartsWith(prefix, StringComparison.OrdinalIgnoreCase));
    }

    /// <summary>
    /// 将早期标识符（IP/USB）的缓冲日志刷新到训练师文件夹 / Flushes buffered logs from early identifier (IP/USB) to trainer folder
    /// </summary>
    /// <param name="earlyIdentifier">早期标识符（IP或USB） / Early identifier (IP or USB)</param>
    /// <param name="trainerIdentifier">训练师标识符 / Trainer identifier</param>
    public static void FlushBufferedLogs(string earlyIdentifier, string trainerIdentifier)
    {
        if (LogBuffer.TryRemove(earlyIdentifier, out var bufferedLogs))
        {
            var botLogger = GetOrCreateBotLogger(trainerIdentifier);
            foreach (var entry in bufferedLogs)
            {
                botLogger.Log(entry.Level, entry.Message);
            }
        }
    }

    /// <summary>
    /// 记录错误消息 / Logs an error message
    /// </summary>
    /// <param name="message">错误消息 / Error message</param>
    /// <param name="identity">Bot标识 / Bot identity</param>
    public static void LogError(string message, string identity)
    {
        // 记录到主日志 / Log to master log
        if (LogConfig.EnableMasterLog)
            Logger.Log(LogLevel.Error, $"{identity} {message}");

        // 处理每个Bot的日志记录 / Handle per-bot logging
        if (LogConfig.EnablePerBotLogging && !IsGlobalIdentity(identity))
        {
            if (IsTrainerIdentifier(identity))
            {
                // 已识别的Bot - 直接记录到训练师文件夹 / Identified bot - log directly to trainer folder
                var botLogger = GetOrCreateBotLogger(identity);
                botLogger.Log(LogLevel.Error, message);
            }
            else
            {
                // 早期Bot标识符（IP/USB）- 缓冲以备后用 / Early bot identifier (IP/USB) - buffer for later
                LogBuffer.GetOrAdd(identity, _ => new List<BufferedLogEntry>())
                    .Add(new BufferedLogEntry(LogLevel.Error, message, DateTime.Now));
            }
        }

        // 转发到外部监听器（Discord等） / Forward to external listeners (Discord, etc.)
        foreach (var fwd in Forwarders)
        {
            try
            {
                fwd.Forward(message, identity);
            }
            catch { }
        }
    }

    /// <summary>
    /// 记录信息消息 / Logs an information message
    /// </summary>
    /// <param name="message">信息消息 / Information message</param>
    /// <param name="identity">Bot标识 / Bot identity</param>
    public static void LogInfo(string message, string identity)
    {
        // 记录到主日志 / Log to master log
        if (LogConfig.EnableMasterLog)
            Logger.Log(LogLevel.Info, $"{identity} {message}");

        // 处理每个Bot的日志记录 / Handle per-bot logging
        if (LogConfig.EnablePerBotLogging && !IsGlobalIdentity(identity))
        {
            if (IsTrainerIdentifier(identity))
            {
                // 已识别的Bot - 直接记录到训练师文件夹 / Identified bot - log directly to trainer folder
                var botLogger = GetOrCreateBotLogger(identity);
                botLogger.Log(LogLevel.Info, message);
            }
            else
            {
                // 早期Bot标识符（IP/USB）- 缓冲以备后用 / Early bot identifier (IP/USB) - buffer for later
                LogBuffer.GetOrAdd(identity, _ => new List<BufferedLogEntry>())
                    .Add(new BufferedLogEntry(LogLevel.Info, message, DateTime.Now));
            }
        }

        // 转发到外部监听器（Discord等） / Forward to external listeners (Discord, etc.)
        foreach (var fwd in Forwarders)
        {
            try
            {
                fwd.Forward(message, identity);
            }
            catch { }
        }
    }

    /// <summary>
    /// 记录可疑活动消息 / Logs a suspicious activity message
    /// </summary>
    /// <param name="message">可疑活动消息 / Suspicious activity message</param>
    /// <param name="identity">Bot标识 / Bot identity</param>
    public static void LogSuspicious(string message, string identity)
    {
        // 记录到主日志 / Log to master log
        if (LogConfig.EnableMasterLog)
            Logger.Log(LogLevel.Warn, $"[SECURITY] {identity} {message}");

        // 记录到每个Bot的日志 / Log to per-bot log
        if (LogConfig.EnablePerBotLogging)
        {
            var botLogger = GetOrCreateBotLogger(identity);
            botLogger.Log(LogLevel.Warn, $"[SECURITY] {message}");
        }

        // 转发到外部监听器（Discord等） / Forward to external listeners (Discord, etc.)
        foreach (var fwd in Forwarders)
        {
            try
            {
                fwd.Forward($"[SECURITY] {message}", identity);
            }
            catch { }
        }
    }

    /// <summary>
    /// 安全地记录异常 / Safely logs an exception
    /// </summary>
    /// <param name="exception">异常对象 / Exception object</param>
    /// <param name="identity">Bot标识 / Bot identity</param>
    public static void LogSafe(Exception exception, string identity)
    {
        // 记录到主日志 / Log to master log
        if (LogConfig.EnableMasterLog)
        {
            Logger.Log(LogLevel.Error, $"Exception from {identity}:");
            Logger.Log(LogLevel.Error, exception);
        }

        // 记录到每个Bot的日志 / Log to per-bot log
        if (LogConfig.EnablePerBotLogging)
        {
            var botLogger = GetOrCreateBotLogger(identity);
            botLogger.Log(LogLevel.Error, "Exception occurred:");
            botLogger.Log(LogLevel.Error, exception);
        }

        // 记录内部异常 / Log inner exceptions
        var err = exception.InnerException;
        while (err is not null)
        {
            if (LogConfig.EnableMasterLog)
                Logger.Log(LogLevel.Error, err);

            if (LogConfig.EnablePerBotLogging)
            {
                var botLogger = GetOrCreateBotLogger(identity);
                botLogger.Log(LogLevel.Error, err);
            }

            err = err.InnerException;
        }
    }

    /// <summary>
    /// 记录纯文本消息（不带标识） / Logs plain text message (without identity)
    /// </summary>
    /// <param name="message">文本消息 / Text message</param>
    public static void LogText(string message) => Logger.Log(LogLevel.Info, message);

    /// <summary>
    /// 清除特定Bot的记录器缓存（当Bot断开连接时很有用） / Clears the per-bot logger cache for a specific bot (useful when a bot disconnects)
    /// </summary>
    /// <param name="identity">Bot标识 / Bot identity</param>
    public static void ClearBotLogger(string identity)
    {
        BotLoggers.TryRemove(identity, out _);
    }

    /// <summary>
    /// 获取特定Bot的日志文件路径 / Gets the log file path for a specific bot
    /// </summary>
    /// <param name="identity">Bot标识 / Bot identity</param>
    /// <returns>日志文件的完整路径 / Full path to the log file</returns>
    public static string GetBotLogPath(string identity)
    {
        var safeBotName = SanitizeBotName(identity);
        var botLogDir = Path.Combine(WorkingDirectory, "logs", safeBotName);
        var fileName = LogConfig.IncludeTimestampInFilename
            ? $"SysBotLog_{DateTime.Now:yyyy-MM-dd_HH-mm-ss}.txt"
            : "SysBotLog.txt";
        return Path.Combine(botLogDir, fileName);
    }

    /// <summary>
    /// 内部日志方法，处理转发 / Internal log method, handles forwarding
    /// </summary>
    /// <param name="message">日志消息 / Log message</param>
    /// <param name="identity">Bot标识 / Bot identity</param>
    private static void Log(string message, string identity)
    {
        foreach (var fwd in Forwarders)
        {
            try
            {
                fwd.Forward(message, identity);
            }
            catch (Exception ex)
            {
                Logger.Log(LogLevel.Error, $"Failed to forward log from {identity} - {message}");
                Logger.Log(LogLevel.Error, ex);
            }
        }

        LastLogged = DateTime.Now;
    }
}
