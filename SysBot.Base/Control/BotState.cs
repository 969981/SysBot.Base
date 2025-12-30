using System;

namespace SysBot.Base;

/// <summary>
/// Tracks the state of the bot and what it should execute next.
/// 跟踪 Bot 的状态以及接下来应该执行的操作。
/// </summary>
/// <typeparam name="TEnum">The enum type for routine types. 例程类型的枚举类型。</typeparam>
/// <typeparam name="TConnection">The connection configuration type. 连接配置类型。</typeparam>
[Serializable]
public abstract class BotState<TEnum, TConnection> : IConsoleBotManaged<IConsoleConnection, IConsoleConnectionAsync>
    where TEnum : struct, Enum
    where TConnection : IConsoleBotManaged<IConsoleConnection, IConsoleConnectionAsync>, new()
{
    /// <summary>
    /// Connection Configuration; should always be initialized.
    /// 连接配置;应始终初始化。
    /// </summary>
    public TConnection Connection { get; set; } = new();

    /// <summary>
    /// Connection Configuration
    /// 连接配置
    /// </summary>
    /// <returns>The inner configuration. 内部配置。</returns>
    public IConsoleBotConfig GetInnerConfig() => Connection;

    /// <inheritdoc/>
    public bool IsValid() => Connection.IsValid();

    /// <inheritdoc/>
    public bool Matches(string magic) => Connection.Matches(magic);

    /// <inheritdoc/>
    public IConsoleConnection CreateSync() => Connection.CreateSync();

    /// <inheritdoc/>
    public IConsoleConnectionAsync CreateAsynchronous() => Connection.CreateAsynchronous();

    /// <summary>
    /// Advances the internal iteration to begin the next task.
    /// 推进内部迭代以开始下一个任务。
    /// </summary>
    public abstract void IterateNextRoutine();

    /// <summary>
    /// Method called to first-start the bot.
    /// 首次启动 Bot 时调用的方法。
    /// </summary>
    public abstract void Initialize();

    /// <summary>
    /// Method called to pause execution of the bot.
    /// 暂停 Bot 执行时调用的方法。
    /// </summary>
    public abstract void Pause();

    /// <summary>
    /// Method called to resume execution of the bot.
    /// 恢复 Bot 执行时调用的方法。
    /// </summary>
    public abstract void Resume();

    // we need to have the setter public for json serialization
    // ReSharper disable once MemberCanBePrivate.Global

    /// <summary>
    /// Routine to start up with.
    /// 启动时的例程。
    /// </summary>
    public TEnum InitialRoutine { get; set; }

    /// <summary>
    /// Current routine being performed.
    /// 当前正在执行的例程。
    /// </summary>
    public TEnum CurrentRoutineType { get; protected set; }

    /// <summary>
    /// Next routine to perform.
    /// 下一个要执行的例程。
    /// </summary>
    public TEnum NextRoutineType { get; protected set; }

    /// <summary>
    /// Sets the <see cref="NextRoutineType"/> so that the next iteration will perform as desired,
    /// and updates the <see cref="InitialRoutine"/> in the event the settings are saved.
    /// 设置 <see cref="NextRoutineType"/> 以便下一次迭代按预期执行,
    /// 并在保存设置时更新 <see cref="InitialRoutine"/>。
    /// </summary>
    /// <param name="type">The routine type to initialize. 要初始化的例程类型。</param>
    public void Initialize(TEnum type)
    {
        NextRoutineType = type;
        InitialRoutine = type;
    }
}
