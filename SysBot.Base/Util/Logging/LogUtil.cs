using NLog;
using NLog.Config;
using NLog.Targets;
using System;
using System.Collections.Generic;
using System.IO;
using System.Text;

namespace SysBot.Base;

/// <summary>
/// Logic wrapper to handle logging (via NLog).
/// 处理日志记录的逻辑包装器(通过 NLog)。
/// </summary>
public static class LogUtil
{
    static LogUtil()
    {
        if (!LogConfig.LoggingEnabled)
            return;

        var config = new LoggingConfiguration();
        Directory.CreateDirectory("logs");
        var WorkingDirectory = Path.GetDirectoryName(Environment.ProcessPath)!;
        var logfile = new FileTarget("logfile")
        {
            FileName = Path.Combine(WorkingDirectory, "logs", "SysBotLog.txt"),
            ConcurrentWrites = true,

            ArchiveEvery = FileArchivePeriod.Day,
            ArchiveNumbering = ArchiveNumberingMode.Date,
            ArchiveFileName = Path.Combine(WorkingDirectory, "logs", "SysBotLog.{#}.txt"),
            ArchiveDateFormat = "yyyy-MM-dd",
            ArchiveAboveSize = 104857600, // 100MB (never)
            MaxArchiveFiles = LogConfig.MaxArchiveFiles,
            Encoding = Encoding.Unicode,
            WriteBom = true,
        };
        config.AddRule(LogLevel.Debug, LogLevel.Fatal, logfile);
        LogManager.Configuration = config;
    }

    private static readonly Logger Logger = LogManager.GetCurrentClassLogger();

    /// <summary>
    /// Logs a text message at Info level.
    /// 在 Info 级别记录文本消息。
    /// </summary>
    /// <param name="message">The message to log. 要记录的消息。</param>
    public static void LogText(string message) => Logger.Log(LogLevel.Info, message);

    /// <summary>
    /// List of log forwarders to forward messages to external destinations.
    /// 用于将消息转发到外部目标的日志转发器列表。
    /// </summary>
    public static readonly List<ILogForwarder> Forwarders = [];

    /// <summary>
    /// Gets the timestamp of the last logged message.
    /// 获取最后一条记录消息的时间戳。
    /// </summary>
    public static DateTime LastLogged { get; private set; } = DateTime.Now;

    /// <summary>
    /// Logs an error message with identity.
    /// 使用标识记录错误消息。
    /// </summary>
    /// <param name="message">The error message to log. 要记录的错误消息。</param>
    /// <param name="identity">The identity of the source. 源的标识。</param>
    public static void LogError(string message, string identity)
    {
        Logger.Log(LogLevel.Error, $"{identity} {message}");
        Log(message, identity);
    }

    /// <summary>
    /// Logs an informational message with identity.
    /// 使用标识记录信息消息。
    /// </summary>
    /// <param name="message">The info message to log. 要记录的信息消息。</param>
    /// <param name="identity">The identity of the source. 源的标识。</param>
    public static void LogInfo(string message, string identity)
    {
        Logger.Log(LogLevel.Info, $"{identity} {message}");
        Log(message, identity);
    }

    /// <summary>
    /// Forwards a log message to all registered forwarders.
    /// 将日志消息转发到所有已注册的转发器。
    /// </summary>
    /// <param name="message">The message to forward. 要转发的消息。</param>
    /// <param name="identity">The identity of the source. 源的标识。</param>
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

    /// <summary>
    /// Safely logs an exception with all inner exceptions.
    /// 安全地记录异常及其所有内部异常。
    /// </summary>
    /// <param name="exception">The exception to log. 要记录的异常。</param>
    /// <param name="identity">The identity of the source. 源的标识。</param>
    public static void LogSafe(Exception exception, string identity)
    {
        Logger.Log(LogLevel.Error, $"Exception from {identity}:");
        Logger.Log(LogLevel.Error, exception);

        var err = exception.InnerException;
        while (err is not null)
        {
            Logger.Log(LogLevel.Error, err);
            err = err.InnerException;
        }
    }
}
