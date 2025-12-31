using System.Collections.Generic;
using System.Diagnostics;
using System.Linq;
using System.Threading;
using System.Threading.Tasks;

namespace SysBot.Base
{
    /// <summary>
    /// 控制器类型枚举 / Controller type enumeration
    /// </summary>
    /// <remarks>
    /// 定义Switch支持的各种控制器类型，包括Joy-Con、Pro手柄和经典控制器
    /// Defines various controller types supported by Switch, including Joy-Con, Pro Controller, and classic controllers
    /// </remarks>
    public enum ControllerType
    {
        /// <summary>Joy-Con右手柄 / Joy-Con right controller</summary>
        JoyRight1 = 1,

        /// <summary>Joy-Con左手柄 / Joy-Con left controller</summary>
        JoyLeft2 = 2,

        /// <summary>Pro手柄和GC手柄 / Pro Controller and GC controller</summary>
        ProController = 3,

        /// <summary>Joy-Con左手柄（备用） / Joy-Con left controller (alternate)</summary>
        JoyLeft4 = 4,

        /// <summary>Joy-Con右手柄（备用） / Joy-Con right controller (alternate)</summary>
        JoyRight5 = 5,

        /// <summary>Pro手柄和GC手柄（备用2） / Pro Controller and GC Controller (alternate 2)</summary>
        ProController2 = 6,

        /// <summary>红白机左手柄 / Famicom left controller</summary>
        FamicomLeft = 7,

        /// <summary>红白机右手柄（带麦克风） / Famicom right controller (with microphone)</summary>
        FamicomRight = 8,

        /// <summary>NES左手柄 / NES left controller</summary>
        NESLeft = 9,

        /// <summary>NES右手柄 / NES right controller</summary>
        NESRight = 10,

        /// <summary>SNES手柄 / SNES controller</summary>
        SNES = 11,

        /// <summary>精灵球Plus手柄 / Poké Ball Plus controller</summary>
        PokeBallPlus = 12,

        /// <summary>Pro手柄和GC手柄（备用3） / Pro Controller and GC controller (alternate 3)</summary>
        ProController3 = 13,

        /// <summary>Pro手柄和GC手柄（备用4） / Pro Controller and GC controller (alternate 4)</summary>
        ProController4 = 15,

        /// <summary>调试手柄 / Debug pad</summary>
        DebugPad = 17,

        /// <summary>通用控制器类型19 / Generic controller type 19</summary>
        System19 = 19,

        /// <summary>通用控制器类型20 / Generic controller type 20</summary>
        System20 = 20,

        /// <summary>通用控制器类型21 / Generic controller type 21</summary>
        System21 = 21,

        /// <summary>N64手柄 / N64 controller</summary>
        N64 = 22,

        /// <summary>世嘉Genesis手柄 / Sega Genesis controller</summary>
        SegaGenesis = 28,
    }

    /// <summary>
    /// Switch例程执行器抽象基类 / Abstract base class for Switch routine executor
    /// </summary>
    /// <typeparam name="T">Bot配置类型 / Bot configuration type</typeparam>
    /// <remarks>
    /// 为Switch Bot提供专用的控制器操作和命令执行功能
    /// Provides dedicated controller operations and command execution functionality for Switch bots
    /// </remarks>
    public abstract class SwitchRoutineExecutor<T> : RoutineExecutor<T> where T : class, IConsoleBotConfig
    {
        /// <summary>
        /// 是否使用CRLF行结束符 / Whether to use CRLF line terminator
        /// </summary>
        public readonly bool UseCRLF;

        /// <summary>
        /// Switch异步连接对象 / Switch asynchronous connection object
        /// </summary>
        protected readonly ISwitchConnectionAsync SwitchConnection;

        /// <summary>
        /// 初始化Switch例程执行器 / Initializes Switch routine executor
        /// </summary>
        /// <param name="cfg">控制台Bot管理配置 / Console bot managed configuration</param>
        /// <exception cref="System.Exception">当连接不是有效的Switch连接时抛出 / Thrown when connection is not a valid Switch connection</exception>
        protected SwitchRoutineExecutor(IConsoleBotManaged<IConsoleConnection, IConsoleConnectionAsync> cfg) : base(cfg)
        {
            UseCRLF = cfg.GetInnerConfig() is ISwitchConnectionConfig { UseCRLF: true };
            if (Connection is not ISwitchConnectionAsync connect)
                throw new System.Exception("Not a valid switch connection");
            SwitchConnection = connect;
        }

        /// <summary>
        /// 点击按钮（按下并释放） / Clicks a button (press and release)
        /// </summary>
        /// <param name="b">要点击的按钮 / Button to click</param>
        /// <param name="delay">点击后的延迟时间（毫秒） / Delay after click (milliseconds)</param>
        /// <param name="token">取消令牌 / Cancellation token</param>
        public async Task Click(SwitchButton b, int delay, CancellationToken token)
        {
            await Connection.SendAsync(SwitchCommand.Click(b, UseCRLF), token).ConfigureAwait(false);
            await Task.Delay(delay, token).ConfigureAwait(false);
        }

        /// <summary>
        /// 链式执行多个按钮点击命令 / Executes multiple button click commands in a chain
        /// </summary>
        /// <param name="delay">每个命令之间的延迟（毫秒） / Delay between each command (milliseconds)</param>
        /// <param name="buttons">要点击的按钮序列 / Sequence of buttons to click</param>
        /// <param name="token">取消令牌 / Cancellation token</param>
        /// <remarks>
        /// 通过配置主循环休眠时间来优化命令执行速度
        /// Optimizes command execution speed by configuring main loop sleep time
        /// </remarks>
        public async Task DaisyChainCommands(int delay, IEnumerable<SwitchButton> buttons, CancellationToken token)
        {
            SwitchCommand.Configure(SwitchConfigureParameter.mainLoopSleepTime, delay, UseCRLF);
            var commands = buttons.Select(z => SwitchCommand.Click(z, UseCRLF)).ToArray();
            var chain = commands.SelectMany(x => x).ToArray();
            await Connection.SendAsync(chain, token).ConfigureAwait(false);
            SwitchCommand.Configure(SwitchConfigureParameter.mainLoopSleepTime, 0, UseCRLF);
        }

        /// <summary>
        /// 分离虚拟控制器 / Detaches the virtual controller
        /// </summary>
        /// <param name="token">取消令牌 / Cancellation token</param>
        /// <remarks>
        /// 分离后允许物理控制器手动控制
        /// After detaching, allows physical controllers to control manually
        /// </remarks>
        public async Task DetachController(CancellationToken token)
        {
            await Connection.SendAsync(SwitchCommand.DetachController(UseCRLF), token).ConfigureAwait(false);
        }

        /// <summary>
        /// 配置命令回显 / Configures command echo
        /// </summary>
        /// <param name="value">是否启用回显 / Whether to enable echo</param>
        /// <param name="token">取消令牌 / Cancellation token</param>
        /// <remarks>
        /// 启用后，sys-botbase会回显接收到的命令，用于调试
        /// When enabled, sys-botbase echoes received commands, useful for debugging
        /// </remarks>
        public async Task EchoCommands(bool value, CancellationToken token)
        {
            var cmd = SwitchCommand.Configure(SwitchConfigureParameter.echoCommands, value ? 1 : 0, UseCRLF);
            await Connection.SendAsync(cmd, token).ConfigureAwait(false);
        }

        /// <summary>
        /// 初始启动时执行的任务 / Task executed on initial startup
        /// </summary>
        /// <param name="token">取消令牌 / Cancellation token</param>
        /// <remarks>
        /// 默认禁用命令回显以提高性能
        /// Disables command echo by default for improved performance
        /// </remarks>
        public override async Task InitialStartup(CancellationToken token) => await EchoCommands(false, token).ConfigureAwait(false);

        /// <summary>
        /// 按住按钮一段时间后释放 / Presses and holds a button for a duration then releases
        /// </summary>
        /// <param name="b">要按住的按钮 / Button to hold</param>
        /// <param name="hold">按住的时间（毫秒） / Hold duration (milliseconds)</param>
        /// <param name="delay">释放后的延迟时间（毫秒） / Delay after release (milliseconds)</param>
        /// <param name="token">取消令牌 / Cancellation token</param>
        public async Task PressAndHold(SwitchButton b, int hold, int delay, CancellationToken token)
        {
            await Connection.SendAsync(SwitchCommand.Hold(b, UseCRLF), token).ConfigureAwait(false);
            await Task.Delay(hold, token).ConfigureAwait(false);
            await Connection.SendAsync(SwitchCommand.Release(b, UseCRLF), token).ConfigureAwait(false);
            await Task.Delay(delay, token).ConfigureAwait(false);
        }

        /// <summary>
        /// 读取偏移量直到值发生变化（堆相对） / Reads offset until value changes (heap-relative)
        /// </summary>
        /// <inheritdoc cref="ReadUntilChanged(ulong,byte[],int,int,bool,bool,CancellationToken)"/>
        public async Task<bool> ReadUntilChanged(uint offset, byte[] comparison, int waitms, int waitInterval, bool match, CancellationToken token) =>
            await ReadUntilChanged(offset, comparison, waitms, waitInterval, match, false, token).ConfigureAwait(false);

        /// <summary>
        /// 读取偏移量直到值匹配或不匹配比较值 / Reads an offset until it changes to either match or differ from the comparison value
        /// </summary>
        /// <param name="offset">要读取的偏移量 / Offset to read</param>
        /// <param name="comparison">用于比较的值 / Value to compare against</param>
        /// <param name="waitms">最大等待时间（毫秒） / Maximum wait time (milliseconds)</param>
        /// <param name="waitInterval">每次读取间隔（毫秒） / Interval between reads (milliseconds)</param>
        /// <param name="match">true表示等待匹配，false表示等待不匹配 / True to wait for match, false to wait for mismatch</param>
        /// <param name="absolute">是否使用绝对地址 / Whether to use absolute address</param>
        /// <param name="token">取消令牌 / Cancellation token</param>
        /// <returns>
        /// 如果 <paramref name="match"/> 为true，则在偏移量匹配给定值时返回true
        /// 否则，在偏移量不再匹配给定值时返回true
        /// If <paramref name="match"/> is true, returns true when offset matches the given value
        /// Otherwise, returns true when offset no longer matches the given value
        /// If <see cref="match"/> is set to true, then the function returns true when the offset matches the given value.<br>Otherwise, it returns true when the offset no longer matches the given value.</br>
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

        /// <summary>
        /// 设置虚拟控制器类型 / Sets virtual controller type
        /// </summary>
        /// <param name="ControllerType">控制器类型 / Controller type</param>
        /// <param name="token">取消令牌 / Cancellation token</param>
        public override async Task SetController(ControllerType ControllerType, CancellationToken token)
        {
            var cmd = SwitchCommand.Configure(SwitchConfigureParameter.controllerType, (int)ControllerType);
            await Connection.SendAsync(cmd, token).ConfigureAwait(false);
        }

        /// <summary>
        /// 设置屏幕开关状态 / Sets screen on/off state
        /// </summary>
        /// <param name="state">屏幕状态 / Screen state</param>
        /// <param name="token">取消令牌 / Cancellation token</param>
        /// <remarks>
        /// 关闭屏幕可以节省电量
        /// Turning off the screen saves power
        /// </remarks>
        public async Task SetScreen(ScreenState state, CancellationToken token)
        {
            await Connection.SendAsync(SwitchCommand.SetScreen(state, UseCRLF), token).ConfigureAwait(false);
        }

        /// <summary>
        /// 设置摇杆位置 / Sets stick position
        /// </summary>
        /// <param name="stick">摇杆（左或右） / Stick (left or right)</param>
        /// <param name="x">X轴位置（-32767到32767） / X-axis position (-32767 to 32767)</param>
        /// <param name="y">Y轴位置（-32767到32767） / Y-axis position (-32767 to 32767)</param>
        /// <param name="delay">设置后的延迟时间（毫秒） / Delay after setting (milliseconds)</param>
        /// <param name="token">取消令牌 / Cancellation token</param>
        /// <remarks>
        /// 0,0 表示摇杆居中位置
        /// 0,0 represents stick center position
        /// </remarks>
        public async Task SetStick(SwitchStick stick, short x, short y, int delay, CancellationToken token)
        {
            var cmd = SwitchCommand.SetStick(stick, x, y, UseCRLF);
            await Connection.SendAsync(cmd, token).ConfigureAwait(false);
            await Task.Delay(delay, token).ConfigureAwait(false);
        }
    }
}
