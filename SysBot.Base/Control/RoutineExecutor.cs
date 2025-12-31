using System;
using System.Threading;
using System.Threading.Tasks;

namespace SysBot.Base
{
    /// <summary>
    /// 命令Bot异步执行例程 / Commands a Bot to perform a routine asynchronously
    /// </summary>
    /// <typeparam name="T">Bot配置类型 / Bot configuration type</typeparam>
    /// <remarks>
    /// 提供Bot例程执行的基础框架，包括连接管理、日志记录和生命周期控制
    /// Provides basic framework for bot routine execution, including connection management, logging, and lifecycle control
    /// </remarks>
    public abstract class RoutineExecutor<T> : IRoutineExecutor where T : class, IConsoleBotConfig
    {
        /// <summary>
        /// Bot配置对象 / Bot configuration object
        /// </summary>
        public readonly T Config;

        /// <summary>
        /// 异步连接对象 / Asynchronous connection object
        /// </summary>
        public readonly IConsoleConnectionAsync Connection;

        /// <summary>
        /// 初始化例程执行器 / Initializes routine executor
        /// </summary>
        /// <param name="cfg">控制台Bot管理配置 / Console bot managed configuration</param>
        protected RoutineExecutor(IConsoleBotManaged<IConsoleConnection, IConsoleConnectionAsync> cfg)
        {
            Config = (T)cfg;
            Connection = cfg.CreateAsynchronous();
        }

        /// <summary>
        /// 最后记录的日志消息 / Last logged message
        /// </summary>
        public string LastLogged { get; private set; } = "Not Started";

        /// <summary>
        /// 最后记录日志的时间 / Time of last log entry
        /// </summary>
        public DateTime LastTime { get; private set; } = DateTime.Now;

        /// <summary>
        /// 获取Bot状态摘要 / Gets bot status summary
        /// </summary>
        /// <returns>状态摘要字符串 / Status summary string</returns>
        public abstract string GetSummary();

        /// <summary>
        /// 硬停止Bot / Hard stops the bot
        /// </summary>
        /// <returns>异步任务 / Asynchronous task</returns>
        /// <remarks>
        /// 立即停止Bot，不等待当前任务完成
        /// Immediately stops the bot without waiting for current task to complete
        /// </remarks>
        public abstract Task HardStop();

        /// <summary>
        /// 初始启动时执行的任务 / Task executed on initial startup
        /// </summary>
        /// <param name="token">取消令牌 / Cancellation token</param>
        /// <returns>异步任务 / Asynchronous task</returns>
        public abstract Task InitialStartup(CancellationToken token);

        /// <summary>
        /// 记录日志消息 / Logs a message
        /// </summary>
        /// <param name="message">日志消息 / Log message</param>
        public void Log(string message)
        {
            Connection.Log(message);
            LastLogged = message;
            LastTime = DateTime.Now;
        }

        /// <summary>
        /// Bot的主循环逻辑 / Bot's main loop logic
        /// </summary>
        /// <param name="token">取消令牌 / Cancellation token</param>
        /// <returns>异步任务 / Asynchronous task</returns>
        public abstract Task MainLoop(CancellationToken token);

        /// <summary>
        /// 重启并停止Bot / Reboots and stops the bot
        /// </summary>
        /// <param name="token">取消令牌 / Cancellation token</param>
        /// <returns>异步任务 / Asynchronous task</returns>
        public abstract Task RebootAndStop(CancellationToken token);

        /// <summary>
        /// 重启并停止Bot的异步包装方法 / Async wrapper method for reboot and stop
        /// </summary>
        /// <param name="token">取消令牌 / Cancellation token</param>
        /// <returns>异步任务 / Asynchronous task</returns>
        public async Task RebootAndStopAsync(CancellationToken token)
        {
            Connection.Connect();
            await InitialStartup(token).ConfigureAwait(false);
            await RebootAndStop(token).ConfigureAwait(false);
            Connection.Disconnect();
        }

        /// <summary>
        /// 报告Bot状态 / Reports bot status
        /// </summary>
        public void ReportStatus() => LastTime = DateTime.Now;

        /// <summary>
        /// 连接到控制台，然后运行Bot / Connects to the console, then runs the bot
        /// </summary>
        /// <param name="token">取消此令牌以停止Bot循环 / Cancel this token to have the bot stop looping</param>
        /// <returns>异步任务 / Asynchronous task</returns>
        public async Task RunAsync(CancellationToken token)
        {
            Connection.Connect();
            Log("Initializing connection with console...");
            await InitialStartup(token).ConfigureAwait(false);
            await SetController(ControllerType.ProController, token);
            await MainLoop(token).ConfigureAwait(false);
            Connection.Disconnect();
        }

        /// <summary>
        /// 设置控制器类型 / Sets controller type
        /// </summary>
        /// <param name="Controller">控制器类型 / Controller type</param>
        /// <param name="token">取消令牌 / Cancellation token</param>
        /// <returns>异步任务 / Asynchronous task</returns>
        public abstract Task SetController(ControllerType Controller, CancellationToken token);

        /// <summary>
        /// 软停止Bot / Soft stops the bot
        /// </summary>
        /// <remarks>
        /// 等待当前任务完成后停止
        /// Stops after current task completes
        /// </remarks>
        public abstract void SoftStop();
    }
}
