using System;
using System.Threading;
using System.Threading.Tasks;

namespace SysBot.Base;

/// <summary>
/// 例程执行器接口 / Routine executor interface
/// </summary>
/// <remarks>
/// 定义了Bot执行例程所需的基本方法
/// Defines basic methods required for bot routine execution
/// </remarks>
public interface IRoutineExecutor
{
    /// <summary>
    /// 最后记录的日志消息 / Last logged message
    /// </summary>
    string LastLogged { get; }

    /// <summary>
    /// 最后记录日志的时间 / Time of last log entry
    /// </summary>
    DateTime LastTime { get; }

    /// <summary>
    /// 获取Bot状态摘要 / Gets the bot status summary
    /// </summary>
    /// <returns>状态摘要字符串 / Status summary string</returns>
    string GetSummary();

    /// <summary>
    /// Bot启动时执行的初始化任务 / Initialization task executed when bot starts
    /// </summary>
    /// <param name="token">取消令牌 / Cancellation token</param>
    Task InitialStartup(CancellationToken token);

    /// <summary>
    /// 记录日志消息 / Logs a message
    /// </summary>
    /// <param name="message">日志消息 / Log message</param>
    void Log(string message);

    /// <summary>
    /// Bot的主循环逻辑 / Main loop logic of the bot
    /// </summary>
    /// <param name="token">取消令牌 / Cancellation token</param>
    Task MainLoop(CancellationToken token);

    /// <summary>
    /// 报告Bot状态 / Reports bot status
    /// </summary>
    void ReportStatus();

    /// <summary>
    /// 连接到控制台，然后运行Bot / Connects to the console, then runs the bot
    /// </summary>
    /// <param name="token">取消此令牌以停止Bot循环 / Cancel this token to have the bot stop looping</param>
    Task RunAsync(CancellationToken token);

    /// <summary>
    /// 软停止Bot（完成当前任务后停止） / Soft stops the bot (stops after completing current task)
    /// </summary>
    void SoftStop();
}
