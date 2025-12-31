using System;
using System.Collections.Generic;
using System.Threading;

namespace SysBot.Base;

/// <summary>
/// Bot同步器 / Bot synchronizer
/// </summary>
/// <remarks>
/// 管理多个Bot之间的同步，确保它们在关键点一起等待
/// Manages synchronization between multiple bots, ensuring they wait together at critical points
/// </remarks>
public class BotSynchronizer
{
    /// <summary>
    /// 阻止Bot继续执行，直到所有参与的Bot都在同一步骤等待 / Blocks bots from proceeding until all participating bots are waiting at the same step
    /// </summary>
    public readonly Barrier Barrier;

    /// <summary>
    /// 屏障释放时执行的操作列表 / List of actions to execute when the barrier releases
    /// </summary>
    /// <remarks>
    /// 这些操作在所有Bot继续执行前被调用
    /// These actions are called before all bots continue execution
    /// </remarks>
    public readonly List<Action> BarrierReleasingActions = [];

    private readonly ISynchronizationSetting Config;

    /// <summary>
    /// 初始化Bot同步器 / Initializes the bot synchronizer
    /// </summary>
    /// <param name="hub">同步设置配置 / Synchronization settings configuration</param>
    public BotSynchronizer(ISynchronizationSetting hub)
    {
        Config = hub;
        Barrier = new Barrier(0, ReleaseBarrier);
    }

    /// <summary>
    /// 当屏障释放Bot时，此方法在Bot继续执行前被执行 / When the Barrier releases the bots, this method is executed before the bots continue execution
    /// </summary>
    /// <param name="b">屏障对象 / Barrier object</param>
    /// <remarks>
    /// 执行所有注册的释放操作，然后根据配置延迟指定时间
    /// Executes all registered release actions, then delays for the configured time
    /// </remarks>
    private void ReleaseBarrier(Barrier b)
    {
        // 执行所有屏障释放操作 / Execute all barrier release actions
        foreach (var action in BarrierReleasingActions)
            action();

        // 根据配置延迟 / Delay according to configuration
        var ms = Config.SynchronizeDelayBarrier;
        if (ms != 0)
            Thread.Sleep(ms);
    }
}
