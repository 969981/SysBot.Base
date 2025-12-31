namespace SysBot.Base;

/// <summary>
/// Nintendo Switch的有效配置请求类型，作为 <see cref="SwitchCommand"/> 发送 / Valid configuration request types for the Nintendo Switch to be sent as a <see cref="SwitchCommand"/>
/// </summary>
/// <remarks>
/// 这些参数用于配置sys-botbase的运行时行为
/// These parameters are used to configure the runtime behavior of sys-botbase
/// </remarks>
public enum SwitchConfigureParameter
{
    /// <summary>
    /// 系统模块在循环之间休眠的时间（毫秒） / Amount of time (milliseconds) the sysmodule sleeps between loops
    /// </summary>
    /// <remarks>
    /// 控制主循环的执行频率，值越大CPU占用越低
    /// Controls the execution frequency of the main loop, higher values result in lower CPU usage
    /// </remarks>
    mainLoopSleepTime,

    /// <summary>
    /// 请求 <see cref="SwitchCommand.Click"/> 时，系统模块按住按钮后再释放的时间（毫秒） / Amount of time (milliseconds) the sysmodule holds a button before releasing when <see cref="SwitchCommand.Click"/> is requested
    /// </summary>
    /// <remarks>
    /// 模拟物理按键的按下持续时间
    /// Simulates the duration of a physical key press
    /// </remarks>
    buttonClickSleepTime,

    /// <summary>
    /// 如果设置此项，sys-botbase会在处理命令后回显命令请求 / sys-botbase echoes the command request back after processing the command if this is set
    /// </summary>
    /// <remarks>
    /// 用于调试，可以确认命令是否被正确接收和处理
    /// Used for debugging, can confirm if commands are correctly received and processed
    /// </remarks>
    echoCommands,

    /// <summary>
    /// 控制器类型 / Controller type
    /// </summary>
    /// <remarks>
    /// 设置虚拟控制器的类型（如Pro手柄、JoyCon等）
    /// Sets the type of virtual controller (such as Pro Controller, JoyCon, etc.)
    /// </remarks>
    controllerType,

    /// <summary>
    /// HID虚拟功能的轮询速率（毫秒） / Amount of time (milliseconds) HID polling rate for virtual functions
    /// </summary>
    /// <remarks>
    /// 控制HID设备的更新频率
    /// Controls the update frequency of HID devices
    /// </remarks>
    pollRate,

    /// <summary>
    /// HID按键之间的休眠时间（毫秒） / Amount of time (milliseconds) to sleep between HID keypresses
    /// </summary>
    /// <remarks>
    /// 控制键盘按键操作之间的延迟
    /// Controls the delay between keyboard key operations
    /// </remarks>
    keySleepTime,
}
