using System.Collections.Generic;
using System.Diagnostics;
using System.Linq;
using System.Threading;
using System.Threading.Tasks;

namespace SysBot.Base;

/// <summary>
/// Base class for Switch-specific routine executors with common controller and memory operations.
/// Switch 特定例程执行器的基类,具有常见的控制器和内存操作。
/// </summary>
/// <typeparam name="T">The console bot configuration type. 主机 Bot 配置类型。</typeparam>
public abstract class SwitchRoutineExecutor<T> : RoutineExecutor<T> where T : class, IConsoleBotConfig
{
    /// <summary>
    /// Indicates whether to use CRLF line terminators in commands.
    /// 指示是否在命令中使用 CRLF 行终止符。
    /// </summary>
    public readonly bool UseCRLF;

    /// <summary>
    /// The Switch-specific asynchronous connection.
    /// Switch 特定的异步连接。
    /// </summary>
    protected readonly ISwitchConnectionAsync SwitchConnection;

    /// <summary>
    /// Initializes a new instance of the <see cref="SwitchRoutineExecutor{T}"/> class.
    /// 初始化 <see cref="SwitchRoutineExecutor{T}"/> 类的新实例。
    /// </summary>
    /// <param name="Config">The bot configuration. Bot 配置。</param>
    protected SwitchRoutineExecutor(IConsoleBotManaged<IConsoleConnection, IConsoleConnectionAsync> Config) : base(Config)
    {
        UseCRLF = Config.GetInnerConfig() is ISwitchConnectionConfig { UseCRLF: true };
        if (Connection is not ISwitchConnectionAsync connect)
            throw new System.Exception("Not a valid switch connection");
        SwitchConnection = connect;
    }

    /// <inheritdoc/>
    public override Task InitialStartup(CancellationToken token) => EchoCommands(false, token);

    /// <summary>
    /// Clicks a button with a specified delay.
    /// 以指定的延迟点击按钮。
    /// </summary>
    /// <param name="b">The button to click. 要点击的按钮。</param>
    /// <param name="delay">Delay after clicking in milliseconds. 点击后的延迟(毫秒)。</param>
    /// <param name="token">Cancellation token. 取消令牌。</param>
    public async Task Click(SwitchButton b, int delay, CancellationToken token)
    {
        await Connection.SendAsync(SwitchCommand.Click(b, UseCRLF), token).ConfigureAwait(false);
        await Task.Delay(delay, token).ConfigureAwait(false);
    }

    /// <summary>
    /// Presses and holds a button for a specified duration.
    /// 按住按钮指定的持续时间。
    /// </summary>
    /// <param name="b">The button to press. 要按下的按钮。</param>
    /// <param name="hold">Duration to hold the button in milliseconds. 按住按钮的持续时间(毫秒)。</param>
    /// <param name="delay">Delay after releasing in milliseconds. 释放后的延迟(毫秒)。</param>
    /// <param name="token">Cancellation token. 取消令牌。</param>
    public async Task PressAndHold(SwitchButton b, int hold, int delay, CancellationToken token)
    {
        await Connection.SendAsync(SwitchCommand.Hold(b, UseCRLF), token).ConfigureAwait(false);
        await Task.Delay(hold, token).ConfigureAwait(false);
        await Connection.SendAsync(SwitchCommand.Release(b, UseCRLF), token).ConfigureAwait(false);
        await Task.Delay(delay, token).ConfigureAwait(false);
    }

    /// <summary>
    /// Executes a sequence of button commands in a daisy chain.
    /// 以菊花链方式执行一系列按钮命令。
    /// </summary>
    /// <param name="delay">Delay between commands in milliseconds. 命令之间的延迟(毫秒)。</param>
    /// <param name="buttons">The sequence of buttons to execute. 要执行的按钮序列。</param>
    /// <param name="token">Cancellation token. 取消令牌。</param>
    public async Task DaisyChainCommands(int delay, IEnumerable<SwitchButton> buttons, CancellationToken token)
    {
        SwitchCommand.Configure(SwitchConfigureParameter.mainLoopSleepTime, delay, UseCRLF);
        var commands = buttons.Select(z => SwitchCommand.Click(z, UseCRLF)).ToArray();
        var chain = commands.SelectMany(x => x).ToArray();
        await Connection.SendAsync(chain, token).ConfigureAwait(false);
        SwitchCommand.Configure(SwitchConfigureParameter.mainLoopSleepTime, 0, UseCRLF);
    }

    /// <summary>
    /// Sets an analog stick to a specific position.
    /// 将模拟摇杆设置到特定位置。
    /// </summary>
    /// <param name="stick">The stick to set. 要设置的摇杆。</param>
    /// <param name="x">X-axis position. X 轴位置。</param>
    /// <param name="y">Y-axis position. Y 轴位置。</param>
    /// <param name="delay">Delay after setting in milliseconds. 设置后的延迟(毫秒)。</param>
    /// <param name="token">Cancellation token. 取消令牌。</param>
    public async Task SetStick(SwitchStick stick, short x, short y, int delay, CancellationToken token)
    {
        var cmd = SwitchCommand.SetStick(stick, x, y, UseCRLF);
        await Connection.SendAsync(cmd, token).ConfigureAwait(false);
        await Task.Delay(delay, token).ConfigureAwait(false);
    }

    /// <summary>
    /// Detaches the virtual controller.
    /// 分离虚拟控制器。
    /// </summary>
    /// <param name="token">Cancellation token. 取消令牌。</param>
    public async Task DetachController(CancellationToken token)
    {
        await Connection.SendAsync(SwitchCommand.DetachController(UseCRLF), token).ConfigureAwait(false);
    }

    /// <summary>
    /// Sets the screen state (on/off).
    /// 设置屏幕状态(开/关)。
    /// </summary>
    /// <param name="state">The desired screen state. 所需的屏幕状态。</param>
    /// <param name="token">Cancellation token. 取消令牌。</param>
    public async Task SetScreen(ScreenState state, CancellationToken token)
    {
        await Connection.SendAsync(SwitchCommand.SetScreen(state, UseCRLF), token).ConfigureAwait(false);
    }

    /// <summary>
    /// Enables or disables command echoing.
    /// 启用或禁用命令回显。
    /// </summary>
    /// <param name="value">True to enable echoing, false to disable. true 启用回显,false 禁用。</param>
    /// <param name="token">Cancellation token. 取消令牌。</param>
    public async Task EchoCommands(bool value, CancellationToken token)
    {
        var cmd = SwitchCommand.Configure(SwitchConfigureParameter.echoCommands, value ? 1 : 0, UseCRLF);
        await Connection.SendAsync(cmd, token).ConfigureAwait(false);
    }

    /// <inheritdoc cref="ReadUntilChanged(ulong,byte[],int,int,bool,bool,CancellationToken)"/>
    public Task<bool> ReadUntilChanged(uint offset, byte[] comparison, int waitms, int waitInterval, bool match, CancellationToken token) =>
        ReadUntilChanged(offset, comparison, waitms, waitInterval, match, false, token);

    /// <summary>
    /// Reads an offset until it changes to either match or differ from the comparison value.
    /// 读取偏移量,直到它更改为匹配或不同于比较值。
    /// </summary>
    /// <param name="offset">The memory offset to read. 要读取的内存偏移量。</param>
    /// <param name="comparison">The value to compare against. 要比较的值。</param>
    /// <param name="waitms">Maximum time to wait in milliseconds. 最大等待时间(毫秒)。</param>
    /// <param name="waitInterval">Interval between reads in milliseconds. 读取之间的间隔(毫秒)。</param>
    /// <param name="match">If true, returns when values match; if false, returns when values differ. 如果为 true,则在值匹配时返回;如果为 false,则在值不同时返回。</param>
    /// <param name="absolute">If true, uses absolute addressing; otherwise uses relative. 如果为 true,则使用绝对寻址;否则使用相对寻址。</param>
    /// <param name="token">Cancellation token. 取消令牌。</param>
    /// <returns>
    /// If <paramref name="match"/> is set to true, then the function returns true when the offset matches the given value.<br>Otherwise, it returns true when the offset no longer matches the given value.</br>
    /// 如果 <paramref name="match"/> 设置为 true,则函数在偏移量匹配给定值时返回 true。<br>否则,它在偏移量不再匹配给定值时返回 true。</br>
    /// </returns>
    public async Task<bool> ReadUntilChanged(ulong offset, byte[] comparison, int waitms, int waitInterval, bool match, bool absolute, CancellationToken token)
    {
        var sw = new Stopwatch();
        sw.Start();
        do
        {
            var task = absolute
                ? SwitchConnection.ReadBytesAbsoluteAsync(offset, comparison.Length, token)
                : SwitchConnection.ReadBytesAsync((uint)offset, comparison.Length, token);
            var result = await task.ConfigureAwait(false);
            if (match == result.SequenceEqual(comparison))
                return true;

            await Task.Delay(waitInterval, token).ConfigureAwait(false);
        } while (sw.ElapsedMilliseconds < waitms);
        return false;
    }
}
