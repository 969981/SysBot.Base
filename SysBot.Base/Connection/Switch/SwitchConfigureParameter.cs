namespace SysBot.Base;

/// <summary>
/// Valid configuration request types for the Nintendo Switch to be sent as a <see cref="SwitchCommand"/>.
/// Nintendo Switch 的有效配置请求类型,作为 <see cref="SwitchCommand"/> 发送。
/// </summary>
public enum SwitchConfigureParameter
{
    /// <summary>
    /// Amount of time (milliseconds) the sysmodule sleeps between loops.
    /// sysmodule 在循环之间休眠的时间(毫秒)。
    /// </summary>
    mainLoopSleepTime,

    /// <summary>
    /// Amount of time (milliseconds) the sysmodule holds a button before releasing when <see cref="SwitchCommand.Click"/> is requested.
    /// 当请求 <see cref="SwitchCommand.Click"/> 时,sysmodule 在释放前按住按钮的时间(毫秒)。
    /// </summary>
    buttonClickSleepTime,

    /// <summary>
    /// sys-botbase Echoes the command request back after processing the command if this is set.
    /// 如果设置此选项,sys-botbase 在处理命令后会回显命令请求。
    /// </summary>
    echoCommands,

    /// <summary>
    /// Amount of time (milliseconds) Hid polling rate for virtual functions
    /// 虚拟功能的 HID 轮询速率(毫秒)
    /// </summary>
    pollRate,

    /// <summary>
    /// Amount of time (milliseconds) to sleep between Hid keypresses
    /// HID 按键之间的休眠时间(毫秒)
    /// </summary>
    keySleepTime,
}
