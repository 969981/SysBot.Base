using System;

namespace SysBot.Base;

/// <summary>
/// 跟踪Bot状态和下一步应执行的操作 / Tracks the state of the bot and what it should execute next
/// </summary>
/// <typeparam name="TEnum">例程类型枚举 / Routine type enumeration</typeparam>
/// <typeparam name="TConnection">连接配置类型 / Connection configuration type</typeparam>
/// <remarks>
/// 提供Bot状态管理功能，包括当前例程、下一个例程和连接配置
/// Provides bot state management functionality, including current routine, next routine, and connection configuration
/// </remarks>
[Serializable]
public abstract class BotState<TEnum, TConnection> : IConsoleBotManaged<IConsoleConnection, IConsoleConnectionAsync>
    where TEnum : struct, Enum
    where TConnection : IConsoleBotManaged<IConsoleConnection, IConsoleConnectionAsync>, new()
{
    /// <summary>
    /// 连接配置，应始终初始化 / Connection configuration; should always be initialized
    /// </summary>
    public TConnection Connection { get; set; } = new();

    /// <summary>
    /// 当前正在执行的例程类型 / Current routine being performed
    /// </summary>
    public TEnum CurrentRoutineType { get; protected set; }

    /// <summary>
    /// 启动时的初始例程 / Routine to start up with
    /// </summary>
    public TEnum InitialRoutine { get; set; }

    // we need to have the setter public for json serialization
    // ReSharper disable once MemberCanBePrivate.Global
    /// <summary> Next routine to perform. </summary>
    /// <summary>
    /// 下一个要执行的例程类型 / Next routine to perform
    /// </summary>
    /// <remarks>
    /// setter需要public以支持JSON序列化
    /// Setter needs to be public for JSON serialization
    /// </remarks>
    public TEnum NextRoutineType { get; protected set; }

    /// <summary>
    /// 创建异步连接 / Creates asynchronous connection
    /// </summary>
    /// <inheritdoc/>
    public IConsoleConnectionAsync CreateAsynchronous() => Connection.CreateAsynchronous();

    /// <summary>
    /// 创建同步连接 / Creates synchronous connection
    /// </summary>
    /// <inheritdoc/>
    public IConsoleConnection CreateSync() => Connection.CreateSync();

    /// <summary>
    /// 获取连接配置 / Gets connection configuration
    /// </summary>
    /// <returns>连接配置对象 / Connection configuration object</returns>
    public IConsoleBotConfig GetInnerConfig() => Connection;

    /// <summary>
    /// 首次启动Bot时调用的初始化方法 / Method called to first-start the bot
    /// </summary>
    public abstract void Initialize();

    /// <summary>
    /// 设置 <see cref="NextRoutineType"/> 以便下次迭代执行所需的操作，并更新 <see cref="InitialRoutine"/> 以便保存设置时使用 / Sets the <see cref="NextRoutineType"/> so that the next iteration will perform as desired, and updates the <see cref="InitialRoutine"/> in the event the settings are saved
    /// </summary>
    /// <param name="type">要设置的例程类型 / Routine type to set</param>
    public void Initialize(TEnum type)
    {
        NextRoutineType = type;
        InitialRoutine = type;
    }

    /// <summary>
    /// 验证配置是否有效 / Validates if configuration is valid
    /// </summary>
    /// <inheritdoc/>
    public bool IsValid() => Connection.IsValid();

    /// <summary>
    /// 推进内部迭代以开始下一个任务 / Advances the internal iteration to begin the next task
    /// </summary>
    public abstract void IterateNextRoutine();

    /// <summary>
    /// 检查配置是否匹配指定的魔法值 / Checks if configuration matches specified magic value
    /// </summary>
    /// <inheritdoc/>
    public bool Matches(string magic) => Connection.Matches(magic);

    /// <summary>
    /// 暂停Bot执行时调用的方法 / Method called to pause execution of the bot
    /// </summary>
    public abstract void Pause();

    /// <summary>
    /// 恢复Bot执行时调用的方法 / Method called to resume execution of the bot
    /// </summary>
    public abstract void Resume();
}
