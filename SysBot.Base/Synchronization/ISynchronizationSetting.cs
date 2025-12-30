namespace SysBot.Base;

/// <summary>
/// Settings for bot synchronization configuration.
/// Bot 同步配置的设置。
/// </summary>
public interface ISynchronizationSetting
{
    /// <summary>
    /// Gets or sets the synchronization option for coordinating multiple bots.
    /// 获取或设置用于协调多个 Bot 的同步选项。
    /// </summary>
    BotSyncOption SynchronizeBots { get; set; }

    /// <summary>
    /// Gets or sets the delay (in milliseconds) at synchronization barriers.
    /// 获取或设置同步屏障处的延迟(以毫秒为单位)。
    /// </summary>
    int SynchronizeDelayBarrier { get; set; }

    /// <summary>
    /// Gets or sets the timeout (in seconds) for synchronization operations.
    /// 获取或设置同步操作的超时时间(以秒为单位)。
    /// </summary>
    double SynchronizeTimeout { get; set; }
}
