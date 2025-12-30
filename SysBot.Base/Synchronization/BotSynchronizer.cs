using System;
using System.Collections.Generic;
using System.Threading;

namespace SysBot.Base;

/// <summary>
/// Synchronizes bot execution to coordinate multiple bots at synchronization barriers.
/// 同步 Bot 执行,以在同步屏障处协调多个 Bot。
/// </summary>
public class BotSynchronizer
{
    private readonly ISynchronizationSetting Config;

    /// <summary>
    /// Initializes a new instance of the <see cref="BotSynchronizer"/> class.
    /// 初始化 <see cref="BotSynchronizer"/> 类的新实例。
    /// </summary>
    /// <param name="hub">The synchronization settings. 同步设置。</param>
    public BotSynchronizer(ISynchronizationSetting hub)
    {
        Config = hub;
        Barrier = new Barrier(0, ReleaseBarrier);
    }

    /// <summary>
    /// Blocks bots from proceeding until all participating bots are waiting at the same step.
    /// 阻止 Bot 继续执行,直到所有参与的 Bot 都在同一步骤等待。
    /// </summary>
    public readonly Barrier Barrier;

    /// <summary>
    /// List of actions to execute when the barrier is released.
    /// 屏障释放时要执行的操作列表。
    /// </summary>
    public readonly List<Action> BarrierReleasingActions = [];

    /// <summary>
    /// When the Barrier releases the bots, this method is executed before the bots continue execution.
    /// 当屏障释放 Bot 时,在 Bot 继续执行之前执行此方法。
    /// </summary>
    /// <param name="b">The barrier instance. 屏障实例。</param>
    private void ReleaseBarrier(Barrier b)
    {
        foreach (var action in BarrierReleasingActions)
            action();

        var ms = Config.SynchronizeDelayBarrier;
        if (ms != 0)
            Thread.Sleep(ms);
    }
}
