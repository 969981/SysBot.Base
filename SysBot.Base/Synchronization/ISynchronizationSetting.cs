namespace SysBot.Base;

/// <summary>
/// Bot同步设置接口 / Bot synchronization settings interface
/// </summary>
/// <remarks>
/// 定义了多Bot同步所需的配置参数
/// Defines configuration parameters required for multi-bot synchronization
/// </remarks>
public interface ISynchronizationSetting
{
    /// <summary>
    /// Bot同步模式 / Bot synchronization mode
    /// </summary>
    BotSyncOption SynchronizeBots { get; set; }

    /// <summary>
    /// 同步屏障释放后的延迟时间（毫秒） / Delay time after synchronization barrier release (milliseconds)
    /// </summary>
    /// <remarks>
    /// 在同步屏障释放后，所有Bot继续执行前等待的时间
    /// Time to wait before all bots continue execution after barrier release
    /// </remarks>
    int SynchronizeDelayBarrier { get; set; }

    /// <summary>
    /// 同步超时时间（秒） / Synchronization timeout (seconds)
    /// </summary>
    /// <remarks>
    /// Bot等待其他Bot到达同步点的最大时间
    /// Maximum time a bot waits for other bots to reach the synchronization point
    /// </remarks>
    double SynchronizeTimeout { get; set; }
}
