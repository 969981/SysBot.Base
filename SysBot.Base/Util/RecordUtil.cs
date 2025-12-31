using System.IO;
using System;

namespace SysBot.Base.Util
{
    /// <summary>
    /// 记录工具类 / Record utility class
    /// </summary>
    /// <typeparam name="T">记录类型，用于生成日志文件名 / Record type, used to generate log file name</typeparam>
    /// <remarks>
    /// 提供简单的文本记录功能，将消息追加到类型特定的日志文件
    /// Provides simple text recording functionality, appending messages to type-specific log files
    /// </remarks>
    public static class RecordUtil<T>
    {
        private static readonly string LogPath;

        /// <summary>
        /// 静态构造函数，初始化日志路径 / Static constructor, initializes log path
        /// </summary>
        /// <remarks>
        /// 在records目录下创建以类型名命名的日志文件
        /// Creates log file named after the type in the records directory
        /// </remarks>
        static RecordUtil()
        {
            const string dir = "records";
            Directory.CreateDirectory(dir);
            LogPath = Path.Combine(dir, $"{typeof(T).Name}.txt");
        }

        /// <summary>
        /// 记录消息到日志文件 / Records message to log file
        /// </summary>
        /// <param name="message">要记录的消息 / Message to record</param>
        /// <remarks>
        /// 每条消息前会自动添加时间戳
        /// Each message is automatically prefixed with a timestamp
        /// </remarks>
        public static void Record(string message)
        {
            try
            {
                // 追加消息到日志文件，包含时间戳 / Append message to log file with timestamp
                File.AppendAllText(LogPath, $"{DateTime.Now:yyyy-MM-dd HH:mm:ss}\t{message}{Environment.NewLine}");
            }
            catch (Exception ex)
            {
                // 写入失败时输出到控制台 / Output to console if write fails
                Console.WriteLine($"Failed to write to log: {ex.Message}");
            }
        }
    }
}
