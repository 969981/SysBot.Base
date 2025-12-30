namespace SysBot.Base;

/// <summary>
/// Synchronization options for coordinating multiple bots.
/// 用于协调多个 Bot 的同步选项。
/// </summary>
public enum BotSyncOption
{
    /// <summary>
    /// Bots will ignore any synchronization barriers and will continue without caring about the other bot states.
    /// Bot 将忽略任何同步屏障,并继续运行而不关心其他 Bot 的状态。
    /// </summary>
    NoSync,

    /// <summary>
    /// Local Synchronization managed by a Barrier; releases when all bots are at the same step.
    /// 由屏障管理的本地同步;当所有 Bot 处于相同步骤时释放。
    /// </summary>
    LocalSync,
}
