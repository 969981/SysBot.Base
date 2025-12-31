namespace SysBot.Base;

/// <summary>
/// Bot同步选项枚举 / Bot synchronization option enumeration
/// </summary>
/// <remarks>
/// 定义了多个Bot之间的同步行为方式
/// Defines synchronization behavior between multiple bots
/// </remarks>
public enum BotSyncOption
{
    /// <summary>
    /// 无同步 - Bot将忽略任何同步屏障，不关心其他Bot的状态继续运行 / No synchronization - Bots will ignore any synchronization barriers and will continue without caring about the other bot states
    /// </summary>
    NoSync,

    /// <summary>
    /// 本地同步 - 由Barrier管理的本地同步；当所有Bot都到达相同步骤时释放 / Local synchronization - Managed by a Barrier; releases when all bots are at the same step
    /// </summary>
    LocalSync,
}
